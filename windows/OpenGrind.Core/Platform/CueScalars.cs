using System.Globalization;
using System.Text;

namespace OpenGrind.Core;

/// Swift's `unicodeScalars` for the board code that walks text by code point: a string as an array of scalar values, and back,
/// with the Unicode properties the cue reader asks of one (`Unicode.Scalar.Properties`). Offsets in a scalar array are what
/// Swift's `distance(from:to:)` over a string's `unicodeScalars` gives; a C# string's own are UTF-16 units.
internal static class CueScalars
{
    /// `Array(text.unicodeScalars)`, as scalar values. A lone surrogate (Swift text has none) stays as itself.
    public static int[] Of(string text)
    {
        var list = new List<int>(text.Length);
        for (var i = 0; i < text.Length; i++)
        {
            if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
            {
                list.Add(char.ConvertToUtf32(text[i], text[i + 1]));
                i++;
            }
            else
            {
                list.Add(text[i]);
            }
        }
        return [.. list];
    }

    /// `String(String.UnicodeScalarView(text[start..<end]))`.
    public static string String(IReadOnlyList<int> text, int start, int end)
    {
        var sb = new StringBuilder(Math.Max(0, end - start));
        for (var i = start; i < end; i++) Append(sb, text[i]);
        return sb.ToString();
    }

    public static string String(IReadOnlyList<int> text) => String(text, 0, text.Count);

    /// One scalar as a string.
    public static string String(int scalar)
    {
        var sb = new StringBuilder(2);
        Append(sb, scalar);
        return sb.ToString();
    }

    private static void Append(StringBuilder sb, int scalar)
    {
        if (scalar < 0x10000) sb.Append((char)scalar);
        else sb.Append(char.ConvertFromUtf32(scalar));
    }

    /// `text.unicodeScalars.count`.
    public static int Count(string text)
    {
        var n = 0;
        for (var i = 0; i < text.Length; i++)
        {
            if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1])) i++;
            n++;
        }
        return n;
    }

    /// `String(String.UnicodeScalarView(text.unicodeScalars.prefix(n)))`.
    public static string Prefix(string text, int n)
    {
        var scalars = Of(text);
        return String(scalars, 0, Math.Min(n, scalars.Length));
    }

    /// For each UTF-16 index of `text` (0 through its length), the scalar index it falls at: what `distance` over `unicodeScalars`
    /// gives for a match found at a UTF-16 offset.
    public static int[] Offsets(string text)
    {
        var offsets = new int[text.Length + 1];
        var n = 0;
        for (var i = 0; i < text.Length; i++)
        {
            offsets[i] = n;
            if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
            {
                offsets[i + 1] = n;
                i++;
            }
            n++;
        }
        offsets[text.Length] = n;
        return offsets;
    }

    private static UnicodeCategory? Category(int scalar) => Rune.IsValid(scalar) ? Rune.GetUnicodeCategory(new Rune(scalar)) : null;

    /// `scalar.properties.numericType == .decimal`: a decimal digit of any script.
    public static bool IsDecimal(int scalar) => Category(scalar) == UnicodeCategory.DecimalDigitNumber;

    /// `numericType == .decimal || numericType == .digit`: a decimal digit, or a digit that is no decimal one (a superscript, a circled one).
    public static bool IsDigit(int scalar) => Rune.IsValid(scalar) && CharUnicodeInfo.GetDigitValue(String(scalar), 0) >= 0;

    /// `numericType != nil`: any character with a numeric value (decimal, digit or other).
    public static bool HasNumericType(int scalar) => Rune.IsValid(scalar) && CharUnicodeInfo.GetNumericValue(String(scalar), 0) >= 0;

    /// The value 0 through 9 of a decimal digit.
    public static int DigitValue(int scalar) => CharUnicodeInfo.GetDecimalDigitValue(String(scalar), 0);

    /// `scalar.properties.isWhitespace`.
    public static bool IsWhitespace(int scalar) => Rune.IsValid(scalar) && Rune.IsWhiteSpace(new Rune(scalar));

    /// `scalar.properties.isAlphabetic`: a letter or a letter-like number. (Unicode's Other_Alphabetic marks are not in it.)
    public static bool IsAlphabetic(int scalar) =>
        Rune.IsValid(scalar) && (Rune.IsLetter(new Rune(scalar)) || Category(scalar) == UnicodeCategory.LetterNumber);

    /// `scalar.properties.generalCategory == .currencySymbol`.
    public static bool IsCurrencySymbol(int scalar) => Category(scalar) == UnicodeCategory.CurrencySymbol;
}
