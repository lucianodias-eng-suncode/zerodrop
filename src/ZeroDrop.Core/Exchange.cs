using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ZeroDrop.Core;

[JsonSourceGenerationOptions(WriteIndented = false, UseStringEnumConverter = true)]
[JsonSerializable(typeof(List<Subscription>))]
internal sealed partial class Json : JsonSerializerContext;

public static class Exchange
{
    public const int MaxImportLength = 200_000;

    public static string ToJson(IEnumerable<Subscription> items) =>
        JsonSerializer.Serialize(items.ToList(), Json.Default.ListSubscription);

    /// <summary>Returns only valid rows; false when the text is not a ZeroDrop list at all.</summary>
    public static bool TryFromJson(string? text, out List<Subscription> items)
    {
        items = [];
        if (string.IsNullOrWhiteSpace(text) || text.Length > MaxImportLength) return false;
        try
        {
            var parsed = JsonSerializer.Deserialize(text, Json.Default.ListSubscription);
            if (parsed is null) return false;
            var seen = new HashSet<string>(StringComparer.Ordinal);
            items = parsed.Where(s => s is not null && Rules.IsValid(s) && seen.Add(s.Id)).Take(Rules.MaxItems).ToList();
            return true;
        }
        catch (JsonException) { return false; }
    }

    public static string ToCsv(IEnumerable<Subscription> items, DateOnly today)
    {
        var csv = new StringBuilder("name,price,previous_price,cycle,next_charge,trial,in_use\r\n");
        foreach (var s in items)
        {
            csv.AppendJoin(',',
                Cell(s.Name),
                s.Price.ToString("0.00", CultureInfo.InvariantCulture),
                s.PreviousPrice?.ToString("0.00", CultureInfo.InvariantCulture) ?? "",
                s.Cycle.ToString(),
                Rules.NextCharge(s, today).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                s.Trial ? "yes" : "no",
                s.InUse ? "yes" : "no").Append("\r\n");
        }
        return csv.ToString();
    }

    private static string Cell(string value)
    {
        // Spreadsheets run cells that start with these characters as formulas.
        if (value.Length > 0 && "=+-@\t\r".Contains(value[0])) value = "'" + value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}
