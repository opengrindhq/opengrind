namespace OpenGrind.Core;

/// Which lines of the editor are the candidate's own: what remains of their code once the starter
/// it opened with is taken away, both read the same way. Nothing here knows a language: no comment
/// marks, keywords, braces or the signature's names, so it reads every language, and any language
/// added later, alike.
///
/// Both texts are split into lines, each trimmed, blank lines dropped, and the headers a Build
/// project's text puts between its files (`BuildProjectText`) dropped, as the app's own marker
/// rather than anything written. Then each starter line takes away at most one equal line of the
/// code: a multiset difference, not a line-by-line diff, so starter lines moved, pasted again or
/// reordered stay the starter's, and a starter line they changed is theirs. The starter is always
/// given: an editor that opened empty passes an empty one, and then every line counts.
public static class OwnCode
{
    public static List<string> Lines(string code, string starter)
    {
        var left = new Dictionary<string, int>();
        foreach (var line in Rendered(starter)) left[line] = left.GetValueOrDefault(line) + 1;
        return Rendered(code).Where(line =>
        {
            if (!left.TryGetValue(line, out var n) || n <= 0) return true;
            left[line] = n - 1;
            return false;
        }).ToList();
    }

    public static int Count(string code, string starter) => Lines(code, starter).Count;

    /// A text as both sides are compared: trimmed lines, with no blank line and no project header.
    internal static List<string> Rendered(string text) =>
        Split(text)
            .Where(line => BuildProjectText.PathInHeader(line) is null)
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .ToList();

    /// Swift's `split(separator: "\n", omittingEmptySubsequences: true)`: the separator is the one Character "\n", so the "\r\n"
    /// of a Windows file is no separator and its line keeps the "\r\n" inside (trimmed away at the ends).
    private static List<string> Split(string text)
    {
        var pieces = new List<string>();
        var start = 0;
        for (var i = 0; i < text.Length; i++)
        {
            if (text[i] != '\n' || (i > 0 && text[i - 1] == '\r')) continue;
            if (i > start) pieces.Add(text[start..i]);
            start = i + 1;
        }
        if (text.Length > start) pieces.Add(text[start..]);
        return pieces;
    }
}
