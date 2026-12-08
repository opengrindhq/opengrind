using System.Globalization;

namespace OpenGrind.Core;

/// `String(format: "%.1f", x)` as Swift writes it. .NET's "F1" rounds a value that is exactly half way (0.25, 1.75) away from
/// zero; the C library Swift calls rounds it to the even digit (`0.2`, `1.8`). Every other value is the same in both.
internal static class SwiftFormat
{
    /// `x` with one digit after the point.
    public static string Fixed1(double x)
    {
        var text = x.ToString("F1", CultureInfo.InvariantCulture);
        if (double.IsNaN(x) || double.IsInfinity(x)) return text;
        // The exact value, digit by digit (.NET writes a double exactly at any length).
        var exact = x.ToString("F40", CultureInfo.InvariantCulture);
        var point = exact.IndexOf('.');
        if (exact[point + 2] != '5' || exact.AsSpan(point + 3).ContainsAnyExcept('0')) return text;
        var kept = exact[..(point + 2)];
        return (exact[point + 1] - '0') % 2 == 0 ? kept : text;
    }
}
