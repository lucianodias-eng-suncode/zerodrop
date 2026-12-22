using System.Globalization;

namespace ZeroDrop.Core;

/// <summary>Formats amounts without culture data, so the app can ship with invariant globalization.</summary>
public static class Money
{
    public static readonly string[] Currencies = ["USD", "BRL", "EUR"];

    public static string Format(decimal amount, string currency)
    {
        var (symbol, group, point, after) = currency switch
        {
            "BRL" => ("R$ ", ".", ",", false),
            "EUR" => ("\u00a0€", "\u202f", ",", true),
            _ => ("$", ",", ".", false),
        };
        var format = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
        format.NumberGroupSeparator = group;
        format.NumberDecimalSeparator = point;
        var number = Math.Abs(amount).ToString("N2", format);
        var sign = amount < 0 ? "-" : "";
        return after ? sign + number + symbol : sign + symbol + number;
    }
}
