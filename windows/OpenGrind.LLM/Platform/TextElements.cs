using System.Globalization;
using System.Text;

namespace OpenGrind.LLM;

/// Swift counts and cuts a `String` by characters (text elements); these are the few places the LLM clients do. Core has the same
/// helpers (`Characters`), internal to it.
internal static class TextElements
{
    /// `String(text.prefix(n))`.
    public static string Prefix(string text, int n)
    {
        if (n <= 0) return "";
        var info = new StringInfo(text);
        return n >= info.LengthInTextElements ? text : info.SubstringByTextElements(0, n);
    }

    /// `text.drop(while: \.isWhitespace)`.
    public static string DropWhileWhitespace(string text)
    {
        var elements = StringInfo.GetTextElementEnumerator(text);
        while (elements.MoveNext())
        {
            if (!Rune.IsWhiteSpace(Rune.GetRuneAt((string)elements.Current, 0))) return text[elements.ElementIndex..];
        }
        return "";
    }

    /// The text elements of `text`, in order.
    public static List<string> Of(string text)
    {
        var list = new List<string>(text.Length);
        var e = StringInfo.GetTextElementEnumerator(text);
        while (e.MoveNext()) list.Add(e.GetTextElement());
        return list;
    }

    /// `character.isWhitespace`.
    public static bool IsWhitespace(string element) => element.Length > 0 && Rune.IsWhiteSpace(Rune.GetRuneAt(element, 0));
}
