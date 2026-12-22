using ZeroDrop.Core;

var failures = 0;
var total = 0;
void Check(bool ok, string what)
{
    total++;
    if (!ok) { failures++; Console.WriteLine("FAIL " + what); }
}

var today = new DateOnly(2026, 12, 22);
Subscription Sub(string name, decimal price, BillingCycle cycle = BillingCycle.Monthly) =>
    new() { Name = name, Price = price, Cycle = cycle, FirstCharge = today };

// money is exact decimal arithmetic
Check(Rules.MonthlyCost([Sub("a", 0.10m), Sub("b", 0.20m)]) == 0.30m, "decimal sum");
Check(Rules.MonthlyCost([Sub("w", 10m, BillingCycle.Weekly)]) == 43.33m, "weekly to monthly");
Check(Rules.MonthlyCost([Sub("q", 30m, BillingCycle.Quarterly), Sub("y", 120m, BillingCycle.Yearly)]) == 20m, "quarterly and yearly");

// dates
var end = new Subscription { Name = "m", Price = 1, FirstCharge = new DateOnly(2026, 1, 31) };
Check(Rules.NextCharge(end, new DateOnly(2026, 2, 1)) == new DateOnly(2026, 2, 28), "month end clamps");
Check(Rules.NextCharge(end, new DateOnly(2026, 3, 1)) == new DateOnly(2026, 3, 31), "month end does not drift");
var leap = end with { FirstCharge = new DateOnly(2024, 2, 29), Cycle = BillingCycle.Yearly };
Check(Rules.NextCharge(leap, today) == new DateOnly(2027, 2, 28), "leap day yearly");
var week = end with { FirstCharge = new DateOnly(2026, 12, 1), Cycle = BillingCycle.Weekly };
Check(Rules.NextCharge(week, today) == today, "weekly lands on today");
foreach (var cycle in Enum.GetValues<BillingCycle>())
    for (var first = new DateOnly(2024, 1, 1); first < new DateOnly(2027, 3, 1); first = first.AddDays(1))
    {
        var next = Rules.NextCharge(end with { FirstCharge = first, Cycle = cycle }, today);
        if (next < today && first < today || next.DayNumber - Math.Max(today.DayNumber, first.DayNumber) > 366) { Check(false, $"next charge {cycle} {first}"); break; }
    }

// alerts and leak
var items = new List<Subscription>
{
    Sub("trial", 20m) with { Trial = true, FirstCharge = today.AddDays(5) },
    Sub("raised", 15m) with { PreviousPrice = 10m, FirstCharge = today.AddDays(20) },
    Sub("unused", 8m) with { InUse = false, FirstCharge = today.AddDays(20) },
    Sub("soon", 8m) with { FirstCharge = today.AddDays(2) },
};
var alerts = Rules.Alerts(items, today);
Check(string.Join(",", alerts.Select(a => a.Kind)) == "TrialEnding,PriceRaised,Unused,DueSoon", "alert kinds");
Check(Rules.YearlyLeak(items) == 60m + 96m, "yearly leak");

// input validation
foreach (var good in new[] { "12", "12.5", "12,50", " 0.01 ", "1000000" })
    Check(Rules.TryPrice(good, out _), "price accepted " + good);
foreach (var bad in new[] { "", "0", "-1", "1,234.50", "1.234", "12.", "1e3", "NaN", "１２", "1000000.01", "99999999999999999999" })
    Check(!Rules.TryPrice(bad, out _), "price rejected " + bad);
foreach (var bad in new[] { "", "   ", new string('x', 61), "a\nb", "a\u202eb" })
    Check(!Rules.TryName(bad, out _), "name rejected");

// backup and CSV
var json = Exchange.ToJson(items);
Check(Exchange.TryFromJson(json, out var back) && back.SequenceEqual(items), "json round trip");
foreach (var bad in new[] { null, "", "{", "{}", "5", new string('[', 100_000), new string(' ', 300_000) })
    Check(!Exchange.TryFromJson(bad, out _), "bad backup rejected");
Check(Exchange.TryFromJson("[null]", out var none) && none.Count == 0, "null row dropped");
Check(Exchange.TryFromJson("""[{"Id":"a","Name":"x","Price":-5,"FirstCharge":"2026-01-01"},{"Id":"<img>","Name":"x","Price":5,"FirstCharge":"2026-01-01"},{"Id":"c","Name":"x","Price":5,"Cycle":"99","FirstCharge":"2026-01-01"}]""", out var junk) ? junk.Count == 0 : true, "hostile rows dropped");
Check(Exchange.TryFromJson("[" + json[1..^1] + "," + json[1..^1] + "]", out var twice) && twice.Count == items.Count, "duplicate ids dropped");
Check(Exchange.ToCsv([Sub("=HYPERLINK(\"x\")", 1m)], today).Contains("\"'=HYPERLINK(\"\"x\"\")\""), "csv formula neutralised");

// formatting and languages
Check(Money.Format(1234.5m, "USD") == "$1,234.50", "usd");
Check(Money.Format(1234.5m, "BRL") == "R$ 1.234,50", "brl");
Check(Money.Format(1234.5m, "EUR") == "1\u202f234,50\u00a0€", "eur");
Check(Text.All.Values.All(row => row.Length == Text.Languages.Length && row.All(v => v.Length > 0)), "every string translated");
Check(Text.Detect("pt-BR") == "pt" && Text.Detect("fr-CA") == "fr" && Text.Detect("de") == "en" && Text.Detect(null) == "en", "language detection");

Console.WriteLine($"{total - failures}/{total} checks passed");
return failures == 0 ? 0 : 1;
