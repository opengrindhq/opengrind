using System.Globalization;
using System.Text.RegularExpressions;

namespace OpenGrind.Core;

/// The lines a teacher points at in a walkthrough's code step: a `[CODE path:12-18]` tag in the reply. It travels with the sentence it sits in,
/// as a board tag does (`BoardDrawing.CodeCase`), and the room shows the file and marks the lines as the voice reaches it. A single file has no
/// path (`[CODE 12-18]`); one line is `[CODE path:12]`; a path alone shows the file.
public sealed record CodeLines
{
    /// The tag as the reply held it, brackets included.
    public string Text { get; init; }
    /// The file, as the teacher wrote it; null for the one file of a function or a query.
    public string? Path { get; init; }
    /// The first and last line, from 1; null when the tag names a file only.
    public int? First { get; init; }
    public int? Last { get; init; }

    /// The word that opens the tag, in any case.
    public const string TagWord = "CODE";

    public CodeLines(string text, string? path, int? first, int? last)
    {
        Text = text; Path = path; First = first; Last = last;
    }

    /// Whether a bracket group's contents are a code tag: "CODE", in any case, then a space, a colon or nothing.
    public static bool IsTag(string inner)
    {
        var trimmed = inner.TrimStart(' ', '\t');
        if (trimmed.Length < TagWord.Length || trimmed[..TagWord.Length].ToUpperInvariant() != TagWord) return false;
        if (trimmed.Length == TagWord.Length) return true;
        var next = trimmed[TagWord.Length];
        return next == ' ' || next == ':' || next == '\t' || next == '\n';
    }

    /// Reads a tag's contents ("CODE Board.java:12-18", "code: 4", "CODE lines 4 to 9", "CODE Board.java"). Null when it isn't a code tag or
    /// names neither a file nor a line (Swift's `init?(tag:)`).
    public static CodeLines? Of(string tag)
    {
        if (!IsTag(tag)) return null;
        var body = tag.TrimStart(' ', '\t')[TagWord.Length..];
        var rest = body.Trim(':', ' ', '\t', '\n');
        var path = rest;
        (int First, int Last)? lines = null;
        var match = LinesPattern.Match(rest);
        if (match.Success && int.TryParse(match.Groups[2].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var one))
        {
            var other = match.Groups[3].Success && int.TryParse(match.Groups[3].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var two) ? two : one;
            path = match.Groups[1].Value;
            lines = (Math.Min(one, other), Math.Max(one, other));
        }
        if ((lines?.First ?? 1) < 1 || (path.Length == 0 && lines is null)) return null;
        return new CodeLines("[" + tag + "]", path.Length == 0 ? null : path, lines?.First, lines?.Last);
    }

    /// Lines at the end of a tag: "12-18", "12 – 18", "lines 12 to 18", "12", after the path and a colon, a comma or a space. A number glued
    /// to a name ("v2", "1.5") is the name's.
    private static readonly Regex LinesPattern = new(
        @"^(.*?)[\s:,]*(?:lines?\s*)?(?<![\w.])([0-9]{1,5})(?:\s*(?:-|–|—|to)\s*([0-9]{1,5}))?$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Singleline);

    /// The file of `paths` the tag names: the same path, else the same in another case, else the one file with that name. Null for a name no
    /// file has, or that several have.
    public string? File(IEnumerable<string> among)
    {
        if (Path is not { } path) return null;
        var all = among.ToList();
        if (all.Contains(path)) return path;
        var lower = path.ToLowerInvariant();
        if (all.FirstOrDefault(p => p.ToLowerInvariant() == lower) is { } same) return same;
        var name = FileName(lower);
        var named = all.Where(p => FileName(p.ToLowerInvariant()) == name).ToList();
        return named.Count == 1 ? named[0] : null;
    }

    private static string FileName(string path) => path.Split('/', StringSplitOptions.RemoveEmptyEntries) is { Length: > 0 } parts ? parts[^1] : path;
}
