using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using OpenGrind.Core;

namespace OpenGrind.Runner;

/// Decides whether a returned value matches the expected one. `custom` is handled by
/// `CustomChecker`, which needs a subprocess.
internal static class Comparator
{
    /// Relative tolerance for doubles in `exact` mode. Harnesses print doubles in their
    /// shortest round-trip form, but `0.1 + 0.2` in the candidate's code and `0.3` in the
    /// dossier should still agree.
    internal const double ExactRelativeTolerance = 1e-9;

    internal static bool Matches(JSONValue expected, JSONValue actual, CompareMode mode)
    {
        if (Fingerprint.Of(expected) is { } print) return print.Matches(actual, mode);
        return mode switch
        {
            CompareMode.Exact => Equal(expected, actual, absoluteTolerance: null),
            CompareMode.Float f => Equal(expected, actual, absoluteTolerance: f.Tolerance),
            CompareMode.UnorderedList => Unordered(expected, actual, nested: false),
            CompareMode.UnorderedNested => Unordered(expected, actual, nested: true),
            CompareMode.Custom => false,
            _ => throw new InvalidOperationException(),
        };
    }

    /// Structural equality where integers and doubles compare by value (`2` equals `2.0`).
    internal static bool Equal(JSONValue a, JSONValue b, double? absoluteTolerance)
    {
        switch (a, b)
        {
            case (JSONValue.Int x, JSONValue.Int y) when absoluteTolerance is null:
                return x.Value == y.Value;
            case (JSONValue.Int or JSONValue.Double, JSONValue.Int or JSONValue.Double):
            {
                if (a.DoubleValue is not { } x || b.DoubleValue is not { } y) return false;
                if (absoluteTolerance is { } tolerance) return Math.Abs(x - y) <= tolerance;
                return x == y || Math.Abs(x - y) <= ExactRelativeTolerance * Math.Max(1, Math.Max(Math.Abs(x), Math.Abs(y)));
            }
            case (JSONValue.Array xs, JSONValue.Array ys):
                return xs.Value.Count == ys.Value.Count
                    && xs.Value.Zip(ys.Value).All(pair => Equal(pair.First, pair.Second, absoluteTolerance));
            case (JSONValue.Object xs, JSONValue.Object ys):
                return xs.Value.Count == ys.Value.Count
                    && xs.Value.All(pair => ys.Value.TryGetValue(pair.Key, out var y) && Equal(pair.Value, y, absoluteTolerance));
            default:
                return a.Equals(b);
        }
    }

    /// Top-level order ignored; with `nested`, the order inside each element list too.
    /// Both sides are sorted by a canonical key and then compared pairwise, which is
    /// O(n log n) rather than the O(n²) of matching elements one by one.
    internal static bool Unordered(JSONValue expected, JSONValue actual, bool nested)
    {
        if (expected is not JSONValue.Array expectedArray || actual is not JSONValue.Array actualArray
            || expectedArray.Value.Count != actualArray.Value.Count)
            return Equal(expected, actual, absoluteTolerance: null);
        var xs = expectedArray.Value;
        var ys = actualArray.Value;
        List<JSONValue> Prepare(List<JSONValue> items)
        {
            var inner = nested
                ? items.Select(item => item is JSONValue.Array elements ? new JSONValue.Array(SortedCanonically(elements.Value)) : item).ToList()
                : items;
            return SortedCanonically(inner);
        }
        return Prepare(xs).Zip(Prepare(ys)).All(pair => Equal(pair.First, pair.Second, absoluteTolerance: null));
    }

    private static List<JSONValue> SortedCanonically(List<JSONValue> items) =>
        items.Select(item => (Key: CanonicalKey(item), Value: item)).OrderBy(pair => pair.Key, StringComparer.Ordinal)
            .Select(pair => pair.Value).ToList();

    /// A text form in which equal values look equal: integral doubles print as integers,
    /// other doubles with 12 significant digits.
    internal static string CanonicalKey(JSONValue value)
    {
        switch (value)
        {
            case JSONValue.Null: return "null";
            case JSONValue.Bool b: return b.Value ? "true" : "false";
            case JSONValue.Int i: return i.Value.ToString(CultureInfo.InvariantCulture);
            case JSONValue.Double d:
                if (Math.Floor(d.Value) == d.Value && Math.Abs(d.Value) < 9.007199254740992e15)
                    return ((long)d.Value).ToString(CultureInfo.InvariantCulture);
                return Fingerprint.FormatG12(d.Value);
            case JSONValue.String s: return new JSONValue.String(s.Value).CompactText;
            case JSONValue.Array a: return "[" + string.Join(",", a.Value.Select(CanonicalKey)) + "]";
            case JSONValue.Object o:
                return "{" + string.Join(",", o.Value.Keys.Order(StringComparer.Ordinal).Select(key => $"{key}:{CanonicalKey(o.Value[key])}")) + "}";
            default: throw new InvalidOperationException();
        }
    }
}

/// A large test's expected answer stored as `{"sha256", "bytes"}` instead of the value, so a question
/// stays small. The returned value is written as compact JSON with sorted keys and integral doubles as
/// integers and other doubles to 12 significant digits (lists sorted first in the unordered modes),
/// then hashed. jobs/verify/runner.py writes the same text. Float mode is never stored this way.
internal sealed record Fingerprint
{
    internal string Sha256 { get; set; }
    internal long Bytes { get; set; }

    private Fingerprint(string sha256, long bytes)
    {
        Sha256 = sha256; Bytes = bytes;
    }

    /// `init?(_ value:)`: the fingerprint a stored answer is, or null for any other value.
    internal static Fingerprint? Of(JSONValue value)
    {
        if (value is JSONValue.Object { Value: var fields } && fields.Count == 2
            && fields.TryGetValue("sha256", out var hash) && hash is JSONValue.String { Value: var sha }
            && fields.TryGetValue("bytes", out var size) && size is JSONValue.Int { Value: var count })
            return new Fingerprint(sha, count);
        return null;
    }

    /// `init?(of:mode:)`: the fingerprint of a returned value, or null in float and custom mode and for a non-finite double.
    internal static Fingerprint? Of(JSONValue value, CompareMode mode)
    {
        JSONValue arranged;
        switch (mode)
        {
            case CompareMode.Exact: arranged = value; break;
            case CompareMode.UnorderedList: arranged = Arranged(value, nested: false); break;
            case CompareMode.UnorderedNested: arranged = Arranged(value, nested: true); break;
            default: return null;
        }
        if (Canonical(arranged) is not { } text) return null;
        var data = Encoding.UTF8.GetBytes(text);
        return new Fingerprint(Convert.ToHexStringLower(SHA256.HashData(data)), data.Length);
    }

    internal bool Matches(JSONValue actual, CompareMode mode) => Equals(Of(actual, mode));

    private static JSONValue Arranged(JSONValue value, bool nested)
    {
        if (value is not JSONValue.Array { Value: var items }) return value;
        var inner = nested
            ? items.Select(item => item is JSONValue.Array elements ? new JSONValue.Array(Sorted(elements.Value)) : item).ToList()
            : items;
        return new JSONValue.Array(Sorted(inner));
    }

    /// Sorted by canonical text, byte by byte (Python sorts the same text by code point: the same order).
    private static List<JSONValue> Sorted(List<JSONValue> items) =>
        items.Select(item => (Key: Encoding.UTF8.GetBytes(Canonical(item) ?? ""), Value: item))
            .OrderBy(pair => pair.Key, BytewiseComparer.Instance).Select(pair => pair.Value).ToList();

    /// Byte-by-byte order, a shorter prefix first.
    private sealed class BytewiseComparer : IComparer<byte[]>
    {
        internal static readonly BytewiseComparer Instance = new();

        public int Compare(byte[]? x, byte[]? y) => x.AsSpan().SequenceCompareTo(y.AsSpan());
    }

    /// What jobs/verify/runner.py's `canonical` writes: compact JSON with sorted keys, a whole double
    /// as an integer and any other with 12 significant digits. Null only for a non-finite double.
    internal static string? Canonical(JSONValue value)
    {
        switch (value)
        {
            case JSONValue.Null: return "null";
            case JSONValue.Bool b: return b.Value ? "true" : "false";
            case JSONValue.Int i: return i.Value.ToString(CultureInfo.InvariantCulture);
            case JSONValue.Double d:
                if (!double.IsFinite(d.Value)) return null;
                if (Math.Floor(d.Value) == d.Value && Math.Abs(d.Value) < 9.007199254740992e15)
                    return ((long)d.Value).ToString(CultureInfo.InvariantCulture);
                return FormatG12(d.Value);
            case JSONValue.String s: return Quoted(s.Value);
            case JSONValue.Array a:
            {
                var parts = new List<string>();
                foreach (var item in a.Value)
                {
                    if (Canonical(item) is not { } text) return null;
                    parts.Add(text);
                }
                return "[" + string.Join(",", parts) + "]";
            }
            case JSONValue.Object o:
            {
                var parts = new List<string>();
                var keys = o.Value.Keys.Select(key => (Key: key, Bytes: Encoding.UTF8.GetBytes(key)))
                    .OrderBy(pair => pair.Bytes, BytewiseComparer.Instance).Select(pair => pair.Key);
                foreach (var key in keys)
                {
                    if (Canonical(o.Value[key]) is not { } text) return null;
                    parts.Add(Quoted(key) + ":" + text);
                }
                return "{" + string.Join(",", parts) + "}";
            }
            default: throw new InvalidOperationException();
        }
    }

    private static string Quoted(string s)
    {
        var sb = new StringBuilder("\"");
        foreach (var scalar in s.EnumerateRunes())
        {
            switch (scalar.Value)
            {
                case '"': sb.Append("\\\""); break;
                case '\\': sb.Append("\\\\"); break;
                case '\n': sb.Append("\\n"); break;
                case '\r': sb.Append("\\r"); break;
                case '\t': sb.Append("\\t"); break;
                case 0x08: sb.Append("\\b"); break;
                case 0x0C: sb.Append("\\f"); break;
                default:
                    if (scalar.Value < 0x20) sb.Append("\\u").Append(scalar.Value.ToString("x4", CultureInfo.InvariantCulture));
                    else sb.Append(scalar);
                    break;
            }
        }
        return sb.Append('"').ToString();
    }

    /// C's `%.12g`: 12 significant digits, trailing zeros dropped, an exponent (`e-05`, `e+12`) below 1e-4 and from 1e12.
    internal static string FormatG12(double d)
    {
        if (double.IsNaN(d)) return "nan";
        if (double.IsInfinity(d)) return d < 0 ? "-inf" : "inf";
        if (d == 0) return double.IsNegative(d) ? "-0" : "0";
        // "-1.23456789012E+005": twelve digits, correctly rounded, and the exponent after the rounding.
        var text = d.ToString("E11", CultureInfo.InvariantCulture);
        var negative = text[0] == '-';
        if (negative) text = text[1..];
        var e = text.IndexOf('E');
        var digits = text[..e].Replace(".", "");
        var exponent = int.Parse(text[(e + 1)..], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
        var sb = new StringBuilder();
        if (negative) sb.Append('-');
        if (exponent < -4 || exponent >= 12)
        {
            var fraction = digits[1..].TrimEnd('0');
            sb.Append(digits[0]);
            if (fraction.Length > 0) sb.Append('.').Append(fraction);
            sb.Append('e').Append(exponent < 0 ? '-' : '+');
            var magnitude = Math.Abs(exponent).ToString(CultureInfo.InvariantCulture);
            if (magnitude.Length < 2) sb.Append('0');
            return sb.Append(magnitude).ToString();
        }
        if (exponent < 0)
        {
            sb.Append("0.").Append('0', -exponent - 1).Append(digits.TrimEnd('0'));
            return sb.ToString();
        }
        sb.Append(digits, 0, exponent + 1);
        var rest = digits[(exponent + 1)..].TrimEnd('0');
        if (rest.Length > 0) sb.Append('.').Append(rest);
        return sb.ToString();
    }
}
