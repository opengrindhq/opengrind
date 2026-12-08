using System.Globalization;
using System.Text;

namespace OpenGrind.Core;

/// A `Double` as Swift writes it: `"\(d)"` (`description`) and what `JSONEncoder` puts in JSON. Both use the shortest digits
/// that read back to the same number, switching to an exponent below 1e-4 and from 1e16 (`1e-05`, `1e+16`). `description`
/// keeps `.0` on a whole number (`100.0`); JSON drops it (`100`).
internal static class SwiftDouble
{
    /// `"\(d)"`.
    public static string Description(double d) => Format(d, json: false);

    /// The number as Swift's `JSONEncoder` writes it.
    public static string Json(double d) => Format(d, json: true);

    private static string Format(double d, bool json)
    {
        if (double.IsNaN(d)) return "nan";
        if (double.IsPositiveInfinity(d)) return "inf";
        if (double.IsNegativeInfinity(d)) return "-inf";
        var negative = d < 0 || (d == 0 && double.IsNegative(d));
        if (d == 0) return negative ? (json ? "-0" : "-0.0") : (json ? "0" : "0.0");
        var (digits, exponent) = Shortest(Math.Abs(d));
        var sb = new StringBuilder();
        if (negative) sb.Append('-');
        if (exponent < -4 || exponent >= 16)
        {
            sb.Append(digits[0]);
            if (digits.Length > 1) sb.Append('.').Append(digits, 1, digits.Length - 1);
            sb.Append('e').Append(exponent < 0 ? '-' : '+');
            var e = Math.Abs(exponent).ToString(CultureInfo.InvariantCulture);
            if (e.Length < 2) sb.Append('0');
            sb.Append(e);
            return sb.ToString();
        }
        if (exponent < 0)
        {
            sb.Append("0.").Append('0', -exponent - 1).Append(digits);
            return sb.ToString();
        }
        if (digits.Length <= exponent + 1)
        {
            sb.Append(digits).Append('0', exponent + 1 - digits.Length);
            if (!json) sb.Append(".0");
            return sb.ToString();
        }
        sb.Append(digits, 0, exponent + 1).Append('.').Append(digits, exponent + 1, digits.Length - exponent - 1);
        return sb.ToString();
    }

    /// The shortest round-trip digits of a positive number, without leading or trailing zeros, and the power of ten of the
    /// first digit: 123.45 is ("12345", 2).
    private static (string Digits, int Exponent) Shortest(double d)
    {
        var text = d.ToString("R", CultureInfo.InvariantCulture);
        var e = text.IndexOfAny(['E', 'e']);
        var exponent = 0;
        var mantissa = text;
        if (e >= 0)
        {
            exponent = int.Parse(text[(e + 1)..], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
            mantissa = text[..e];
        }
        var point = mantissa.IndexOf('.');
        var whole = point >= 0 ? mantissa[..point] : mantissa;
        var fraction = point >= 0 ? mantissa[(point + 1)..] : "";
        var all = whole + fraction;
        var leading = 0;
        while (leading < all.Length - 1 && all[leading] == '0') leading++;
        var digits = all[leading..].TrimEnd('0');
        if (digits.Length == 0) digits = "0";
        return (digits, exponent + whole.Length - 1 - leading);
    }
}
