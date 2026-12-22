using System.Globalization;

namespace ZeroDrop.Core;

public static class Rules
{
    public const int MaxItems = 500;
    public const int MaxNameLength = 60;
    public const decimal MaxPrice = 1_000_000m;

    public static int ChargesPerYear(BillingCycle cycle) => cycle switch
    {
        BillingCycle.Weekly => 52,
        BillingCycle.Monthly => 12,
        BillingCycle.Quarterly => 4,
        BillingCycle.Yearly => 1,
        _ => throw new ArgumentOutOfRangeException(nameof(cycle)),
    };

    public static decimal YearlyCost(Subscription s) => s.Price * ChargesPerYear(s.Cycle);

    public static decimal MonthlyCost(IEnumerable<Subscription> items) =>
        decimal.Round(items.Sum(YearlyCost) / 12m, 2, MidpointRounding.AwayFromZero);

    public static DateOnly NextCharge(Subscription s, DateOnly today)
    {
        if (s.FirstCharge >= today) return s.FirstCharge;
        if (s.Cycle == BillingCycle.Weekly)
        {
            var late = today.DayNumber - s.FirstCharge.DayNumber;
            return s.FirstCharge.AddDays((late + 6) / 7 * 7);
        }
        var step = 12 / ChargesPerYear(s.Cycle);
        var months = (today.Year - s.FirstCharge.Year) * 12 + today.Month - s.FirstCharge.Month;
        var periods = months / step;
        var date = s.FirstCharge.AddMonths(periods * step);
        return date >= today ? date : s.FirstCharge.AddMonths((periods + 1) * step);
    }

    public static IReadOnlyList<Alert> Alerts(IEnumerable<Subscription> items, DateOnly today)
    {
        var alerts = new List<Alert>();
        foreach (var s in items)
        {
            var days = NextCharge(s, today).DayNumber - today.DayNumber;
            if (s.Trial && s.FirstCharge >= today && days <= 7)
                alerts.Add(new Alert(AlertKind.TrialEnding, s, days, YearlyCost(s)));
            else if (!s.Trial && days <= 3)
                alerts.Add(new Alert(AlertKind.DueSoon, s, days, 0m));
            if (s.PreviousPrice is { } before && before < s.Price)
                alerts.Add(new Alert(AlertKind.PriceRaised, s, days, (s.Price - before) * ChargesPerYear(s.Cycle)));
            if (!s.InUse)
                alerts.Add(new Alert(AlertKind.Unused, s, days, YearlyCost(s)));
        }
        return alerts.OrderBy(a => a.Kind).ThenBy(a => a.Days).ToList();
    }

    /// <summary>Yearly money that can be stopped: unused items in full, otherwise only the price rise.</summary>
    public static decimal YearlyLeak(IEnumerable<Subscription> items) => items.Sum(s =>
        !s.InUse ? YearlyCost(s)
        : s.PreviousPrice is { } before && before < s.Price ? (s.Price - before) * ChargesPerYear(s.Cycle)
        : 0m);

    public static bool TryName(string? raw, out string name)
    {
        name = (raw ?? "").Trim();
        return name.Length is > 0 and <= MaxNameLength && !name.Any(c =>
            char.IsControl(c) || char.GetUnicodeCategory(c) == UnicodeCategory.Format);
    }

    /// <summary>Accepts "12", "12.5" or "12,50". Grouping separators are rejected as ambiguous.</summary>
    public static bool TryPrice(string? raw, out decimal price)
    {
        price = 0m;
        var text = (raw ?? "").Trim().Replace(',', '.');
        if (text.Length is 0 or > 12 || text.Count(c => c == '.') > 1) return false;
        if (!text.All(c => c == '.' || c is >= '0' and <= '9')) return false;
        var dot = text.IndexOf('.');
        if (dot >= 0 && (text.Length - dot - 1 is 0 or > 2)) return false;
        if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out price)) return false;
        return IsPrice(price);
    }

    public static bool IsPrice(decimal price) => price > 0 && price <= MaxPrice && decimal.Round(price, 2) == price;

    public static bool IsValid(Subscription s) =>
        s.Id is { Length: > 0 and <= 40 } && s.Id.All(char.IsAsciiLetterOrDigit)
        && TryName(s.Name, out var name) && name == s.Name
        && IsPrice(s.Price) && (s.PreviousPrice is not { } before || IsPrice(before))
        && Enum.IsDefined(s.Cycle)
        && s.FirstCharge.Year is >= 2000 and <= 2100;
}
