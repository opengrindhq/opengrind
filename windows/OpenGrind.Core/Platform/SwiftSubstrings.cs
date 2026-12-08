using System.Globalization;
using System.Text;

namespace OpenGrind.Core;

/// Foundation's `enumerateSubstrings(in:options:)` with `.bySentences` and `.byWords`, which .NET has no twin of. The sentence rules
/// are Unicode's (UAX #29, the sentence boundary rules SB3 to SB11) and the word rules its word boundary rules (WB5 to WB13b), read
/// from the character categories of the runtime, so a text with a "." followed by a lowercase word, a decimal number or an
/// abbreviation is cut where Apple's break iterator cuts it. What it doesn't have is the dictionary Apple's iterator uses for
/// Chinese, Japanese and Thai: each character of those is a word of its own here (hiragana and han), a katakana run is one word.
///
/// A range is `(Start, End)` in UTF-16 units of the string, always on a text element (a Swift `Character`).
internal static class SwiftSubstrings
{
    /// Swift's `trimmingCharacters(in: .whitespaces)`: the spaces and tabs at both ends, not line breaks.
    public static string TrimmingWhitespaces(string text)
    {
        var start = 0;
        var end = text.Length;
        while (start < end && IsSpace(text[start])) start++;
        while (end > start && IsSpace(text[end - 1])) end--;
        return text[start..end];
    }

    private static bool IsSpace(char c) => c == '\t' || char.GetUnicodeCategory(c) == UnicodeCategory.SpaceSeparator;

    /// Swift's `trimmingCharacters(in: .newlines)`: the line breaks at both ends.
    public static string TrimmingNewlines(string text) => text.Trim('\n', '\r', '\v', '\f', '\u0085', '\u2028', '\u2029');

    /// The sentences of `text[start..<end]`, each running through the white space after it, as Foundation gives them.
    public static List<(int Start, int End)> Sentences(string text, int start, int end)
    {
        var (elements, offsets) = Elements(text, start, end);
        var n = elements.Count;
        var result = new List<(int, int)>();
        if (n == 0) return result;
        var cls = elements.Select(SentenceClassOf).ToList();
        var from = 0;
        for (var k = 1; k <= n; k++)
        {
            if (k == n || SentenceBreakBefore(cls, k))
            {
                result.Add((offsets[from], offsets[k]));
                from = k;
            }
        }
        return result;
    }

    /// The words of `text[start..<end]`: runs of letters and digits, with the apostrophes and points inside them.
    public static List<(int Start, int End)> Words(string text, int start, int end)
    {
        var (elements, offsets) = Elements(text, start, end);
        var n = elements.Count;
        var result = new List<(int, int)>();
        var cls = elements.Select(WordClassOf).ToList();
        var from = 0;
        for (var k = 1; k <= n; k++)
        {
            if (k < n && !WordBreakBefore(cls, k)) continue;
            // Only runs with a letter or a digit in them are words (a run of punctuation or spaces is not).
            for (var i = from; i < k; i++)
            {
                if (cls[i] is WordClass.ALetter or WordClass.Numeric or WordClass.Katakana or WordClass.Ideographic)
                {
                    result.Add((offsets[from], offsets[k]));
                    break;
                }
            }
            from = k;
        }
        return result;
    }

    /// The text elements of `text[start..<end]`, and the UTF-16 offset each starts at (one more, for the end).
    private static (List<string> Elements, List<int> Offsets) Elements(string text, int start, int end)
    {
        var elements = new List<string>();
        var offsets = new List<int>();
        var e = StringInfo.GetTextElementEnumerator(text[start..end]);
        var at = start;
        while (e.MoveNext())
        {
            var element = e.GetTextElement();
            elements.Add(element);
            offsets.Add(at);
            at += element.Length;
        }
        offsets.Add(at);
        return (elements, offsets);
    }

    private static Rune First(string element) => Rune.GetRuneAt(element, 0);

    // MARK: - Sentences

    private enum SentenceClass { Other, CR, LF, Sep, Sp, Lower, Upper, OLetter, Numeric, ATerm, STerm, Close, SContinue }

    private static SentenceClass SentenceClassOf(string element)
    {
        var r = First(element);
        var v = r.Value;
        // "\r\n" is one text element: a line break whole, as SB3 keeps it.
        if (v == '\r') return SentenceClass.CR;
        if (v == '\n') return SentenceClass.LF;
        if (v is 0x85 or 0x2028 or 0x2029) return SentenceClass.Sep;
        if (v is '.' or 0x2024 or 0xFE52 or 0xFF0E) return SentenceClass.ATerm;
        if (v is '!' or '?' or 0x0589 or 0x061F or 0x06D4 or 0x0964 or 0x0965 or 0x203C or 0x203D or 0x2047 or 0x2048 or 0x2049
            or 0x3002 or 0xFF01 or 0xFF1F or 0xFF61) return SentenceClass.STerm;
        if (v is ',' or '-' or ':' or ';' or 0x2013 or 0x2014 or 0x3001 or 0xFF0C or 0xFF1A or 0xFF1B) return SentenceClass.SContinue;
        if (Rune.IsWhiteSpace(r)) return SentenceClass.Sp;
        var category = Rune.GetUnicodeCategory(r);
        if (category is UnicodeCategory.OpenPunctuation or UnicodeCategory.ClosePunctuation or UnicodeCategory.InitialQuotePunctuation
            or UnicodeCategory.FinalQuotePunctuation || v is '"' or '\'') return SentenceClass.Close;
        if (category == UnicodeCategory.DecimalDigitNumber) return SentenceClass.Numeric;
        if (category == UnicodeCategory.LowercaseLetter) return SentenceClass.Lower;
        if (category is UnicodeCategory.UppercaseLetter or UnicodeCategory.TitlecaseLetter) return SentenceClass.Upper;
        if (category is UnicodeCategory.OtherLetter or UnicodeCategory.ModifierLetter or UnicodeCategory.LetterNumber) return SentenceClass.OLetter;
        return SentenceClass.Other;
    }

    private static bool IsParaSep(SentenceClass c) => c is SentenceClass.CR or SentenceClass.LF or SentenceClass.Sep;
    private static bool IsSATerm(SentenceClass c) => c is SentenceClass.ATerm or SentenceClass.STerm;

    /// Whether a sentence ends between element `k - 1` and element `k`.
    private static bool SentenceBreakBefore(List<SentenceClass> cls, int k)
    {
        var previous = cls[k - 1];
        var next = cls[k];
        // SB3, SB4
        if (previous == SentenceClass.CR && next == SentenceClass.LF) return false;
        if (IsParaSep(previous)) return true;
        // The terminator before the position: SATerm Close* Sp*.
        var j = k - 1;
        while (j >= 0 && cls[j] == SentenceClass.Sp) j--;
        var spaces = j < k - 1;
        while (j >= 0 && cls[j] == SentenceClass.Close) j--;
        if (j < 0 || !IsSATerm(cls[j])) return false;
        var term = cls[j];
        // SB6, SB7
        if (term == SentenceClass.ATerm && j == k - 1)
        {
            if (next == SentenceClass.Numeric) return false;
            if (j >= 1 && cls[j - 1] is SentenceClass.Upper or SentenceClass.Lower && next == SentenceClass.Upper) return false;
        }
        // SB8: ATerm Close* Sp* × ( ¬(OLetter | Upper | Lower | ParaSep | SATerm) )* Lower
        if (term == SentenceClass.ATerm)
        {
            var m = k;
            while (m < cls.Count && cls[m] is not (SentenceClass.OLetter or SentenceClass.Upper or SentenceClass.Lower)
                   && !IsParaSep(cls[m]) && !IsSATerm(cls[m])) m++;
            if (m < cls.Count && cls[m] == SentenceClass.Lower) return false;
        }
        // SB8a
        if (next == SentenceClass.SContinue || IsSATerm(next)) return false;
        // SB9
        if (!spaces && (next is SentenceClass.Close or SentenceClass.Sp || IsParaSep(next))) return false;
        // SB10
        if (next == SentenceClass.Sp || IsParaSep(next)) return false;
        // SB11
        return true;
    }

    // MARK: - Words

    private enum WordClass { Other, ALetter, Katakana, Ideographic, Numeric, ExtendNumLet, MidLetter, MidNumLet, MidNum, SingleQuote }

    private static WordClass WordClassOf(string element)
    {
        var r = First(element);
        var v = r.Value;
        if (v == '\'') return WordClass.SingleQuote;
        if (v is '.' or 0x2018 or 0x2019 or 0x2024 or 0xFE52 or 0xFF07 or 0xFF0E) return WordClass.MidNumLet;
        if (v is 0x00B7 or 0x0387 or 0x055F or 0x05F4 or 0x2027 or 0xFE13 or 0xFE55 or 0xFF1A) return WordClass.MidLetter;
        if (v is ',' or ';' or 0x037E or 0x0589 or 0x060C or 0x060D or 0x066C or 0x07F8 or 0x2044 or 0xFE10 or 0xFE14 or 0xFE50 or 0xFE54
            or 0xFF0C or 0xFF1B) return WordClass.MidNum;
        var category = Rune.GetUnicodeCategory(r);
        if (category == UnicodeCategory.ConnectorPunctuation) return WordClass.ExtendNumLet;
        if (category == UnicodeCategory.DecimalDigitNumber) return WordClass.Numeric;
        // Katakana, and the prolonged sound mark that joins it.
        if (v is >= 0x30A0 and <= 0x30FF or >= 0x31F0 and <= 0x31FF or >= 0xFF66 and <= 0xFF9F) return WordClass.Katakana;
        // Hiragana, han, and the scripts a dictionary cuts: one character each here.
        if (v is >= 0x3040 and <= 0x309F or >= 0x3400 and <= 0x4DBF or >= 0x4E00 and <= 0x9FFF or >= 0xF900 and <= 0xFAFF
            or >= 0x20000 and <= 0x2FA1F or >= 0x0E00 and <= 0x0E7F) return WordClass.Ideographic;
        if (Rune.IsLetter(r) || category == UnicodeCategory.LetterNumber) return WordClass.ALetter;
        return WordClass.Other;
    }

    private static bool IsAHLetter(WordClass c) => c == WordClass.ALetter;

    /// Whether a word ends between element `k - 1` and element `k`.
    private static bool WordBreakBefore(List<WordClass> cls, int k)
    {
        var previous = cls[k - 1];
        var next = cls[k];
        if (previous == WordClass.Ideographic || next == WordClass.Ideographic) return true;
        // WB5, WB8, WB9, WB10, WB13
        if (IsAHLetter(previous) && IsAHLetter(next)) return false;
        if (previous == WordClass.Numeric && next == WordClass.Numeric) return false;
        if (IsAHLetter(previous) && next == WordClass.Numeric) return false;
        if (previous == WordClass.Numeric && IsAHLetter(next)) return false;
        if (previous == WordClass.Katakana && next == WordClass.Katakana) return false;
        // WB13a, WB13b
        if (previous is WordClass.ALetter or WordClass.Numeric or WordClass.Katakana or WordClass.ExtendNumLet && next == WordClass.ExtendNumLet) return false;
        if (previous == WordClass.ExtendNumLet && next is WordClass.ALetter or WordClass.Numeric or WordClass.Katakana) return false;
        // WB6, WB7: AHLetter × (MidLetter | MidNumLetQ) AHLetter, and AHLetter (MidLetter | MidNumLetQ) × AHLetter
        var midLetterQ = (WordClass c) => c is WordClass.MidLetter or WordClass.MidNumLet or WordClass.SingleQuote;
        if (IsAHLetter(previous) && midLetterQ(next) && k + 1 < cls.Count && IsAHLetter(cls[k + 1])) return false;
        if (midLetterQ(previous) && IsAHLetter(next) && k - 2 >= 0 && IsAHLetter(cls[k - 2])) return false;
        // WB11, WB12: Numeric (MidNum | MidNumLetQ) × Numeric, and Numeric × (MidNum | MidNumLetQ) Numeric
        var midNumQ = (WordClass c) => c is WordClass.MidNum or WordClass.MidNumLet or WordClass.SingleQuote;
        if (previous == WordClass.Numeric && midNumQ(next) && k + 1 < cls.Count && cls[k + 1] == WordClass.Numeric) return false;
        if (midNumQ(previous) && next == WordClass.Numeric && k - 2 >= 0 && cls[k - 2] == WordClass.Numeric) return false;
        return true;
    }
}
