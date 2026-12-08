using System.Globalization;
using System.Text;

namespace OpenGrind.Core;

/// Swift's `Character`: a text element (a grapheme cluster: "e" with its accent, an emoji with its modifiers, "\r\n"), held as
/// a string. Code that walks a Swift `String` character by character walks `Characters.Of(text)`, so counts and cuts land
/// where Swift's do. The tests on one ask about its first scalar, as Swift's do for the common cases.
internal static class Characters
{
    /// The text elements of `text`, in order.
    public static List<string> Of(string text)
    {
        var list = new List<string>(text.Length);
        var e = StringInfo.GetTextElementEnumerator(text);
        while (e.MoveNext()) list.Add(e.GetTextElement());
        return list;
    }

    /// `text.count`.
    public static int Count(string text) => new StringInfo(text).LengthInTextElements;

    /// `String(text.prefix(n))`.
    public static string Prefix(string text, int n)
    {
        if (n <= 0) return "";
        var info = new StringInfo(text);
        return n >= info.LengthInTextElements ? text : info.SubstringByTextElements(0, n);
    }

    private static Rune First(string c) => Rune.GetRuneAt(c, 0);

    public static bool IsLetter(string c) => c.Length > 0 && Rune.IsLetter(First(c));
    public static bool IsNumber(string c) => c.Length > 0 && Rune.IsNumber(First(c));
    public static bool IsWhitespace(string c) => c.Length > 0 && Rune.IsWhiteSpace(First(c));
    public static bool IsUppercase(string c) => c.Length > 0 && Rune.IsUpper(First(c));
    public static bool IsLowercase(string c) => c.Length > 0 && Rune.IsLower(First(c));
    public static bool IsASCII(string c) => c.All(ch => ch < 128);
}
