using System.Text;
using System.Text.RegularExpressions;

namespace OpenGrind.Core;

/// The figures a cue's own text names, makes or clears (`formats/cues.json` reading.shown), read from its args alone. Only what
/// the text says: an address with no figure before a colon is the page's to read, so it names none here.
internal static class CueFigures
{
    internal abstract record ClearedType
    {
        private ClearedType() { }

        public sealed record All : ClearedType;
        public sealed record One(string Figure) : ClearedType;
    }

    private static readonly Regex DrawNamedPattern = Rx.Make("\"\\s+named\\s+([a-z][a-z0-9]*(?:-[a-z0-9]+)*)$");
    private static readonly Regex IDPattern = Rx.Make("\\A(?:[a-z][a-z0-9]*(?:-[a-z0-9]+)*)\\z");
    private static readonly Regex NotIDCharacters = Rx.Make("[^a-z0-9-]");
    private static readonly Regex Dashes = Rx.Make("-+");

    /// The figure a cue shows or puts up, when its text names it: show and add name it; put and see are named after their data
    /// (or named); draw, note and picture only with named. A draw cue has no args (`formats/board.schema.json` cue): its named
    /// is read from its text, as the page reads it.
    public static string? Made(Cue cue)
    {
        switch (cue.Verb)
        {
            case "draw":
                return DrawNamed(cue.Text);
            case "show":
            case "add":
                return cue.Args.GetValueOrDefault("figure")?.StringValue;
            case "see":
                return cue.Args.GetValueOrDefault("named")?.StringValue
                    ?? (cue.Args.GetValueOrDefault("name")?.StringValue is { } name ? IdFromName(name) : null);
            case "put":
                {
                    if (cue.Args.GetValueOrDefault("sets") is not JSONValue.Array sets || sets.Value.FirstOrDefault()?["name"]?.StringValue is not { } first) return null;
                    return IdFromName(first);
                }
            case "note":
            case "picture":
                return cue.Args.GetValueOrDefault("named")?.StringValue;
            default:
                return null;
        }
    }

    /// The figures a mark, a point or an unmark names before a colon in its addresses.
    public static List<string> Named(Cue cue)
    {
        List<string> addresses;
        switch (cue.Verb)
        {
            case "point":
            case "highlight":
            case "cross":
                addresses = (cue.Args.GetValueOrDefault("where")?.ArrayValue ?? []).Select(v => v.StringValue).OfType<string>().ToList();
                break;
            case "pointer":
            case "callout":
                addresses = new[] { cue.Args.GetValueOrDefault("where")?.StringValue }.OfType<string>().ToList();
                break;
            case "bracket":
            case "arrow":
                addresses = new[] { cue.Args.GetValueOrDefault("from")?.StringValue, cue.Args.GetValueOrDefault("to")?.StringValue }.OfType<string>().ToList();
                break;
            case "unmark":
                return new[] { cue.Args.GetValueOrDefault("figure")?.StringValue }.OfType<string>().ToList();
            default:
                return [];
        }
        var output = new List<string>();
        foreach (var address in addresses)
        {
            if (Figure(address) is not { } id || output.Contains(id)) continue;
            output.Add(id);
        }
        return output;
    }

    /// A draw cue's named, read from its text as the page's `drawNamed` reads it: the id after the request's closing quote.
    public static string? DrawNamed(string text)
    {
        var m = DrawNamedPattern.Match(text);
        return m.Success ? m.Groups[1].Value : null;
    }

    /// A draw cue's request: the words inside its quotes, as the reader kept them.
    public static string DrawRequest(string text)
    {
        var open = text.IndexOf('"');
        var close = text.LastIndexOf('"');
        if (open < 0 || close < 0 || open >= close) return "";
        return text.Substring(open + 1, close - open - 1);
    }

    /// The figures a cue reaches by id: what it names before a colon, and the figure a show, an add, a clear or an unmark names.
    public static List<string> Addressed(Cue cue)
    {
        var output = Named(cue);
        if (new[] { "show", "add", "clear" }.Contains(cue.Verb) && cue.Args.GetValueOrDefault("figure")?.StringValue is { } id && !output.Contains(id)) output.Add(id);
        return output;
    }

    /// clear names one figure, or with no name every figure.
    public static ClearedType? Cleared(Cue cue)
    {
        if (cue.Verb != "clear") return null;
        return cue.Args.GetValueOrDefault("figure")?.StringValue is { } figure ? new ClearedType.One(figure) : new ClearedType.All();
    }

    /// The figure before an address's colon: an id, then a colon, outside any quotes.
    public static string? Figure(string address)
    {
        var colon = address.IndexOf(':');
        if (colon < 0 || address.AsSpan(0, colon).Contains('"')) return null;
        var id = address[..colon];
        return IDPattern.IsMatch(id) ? id : null;
    }

    /// A figure named after its data (`formats/cues.json` reading.named): lowered, with _ as -; a name that is then no id, or a
    /// kept word, takes f-. The page's own rule, so both name a made figure alike.
    public static string IdFromName(string name)
    {
        var s = name.ToLowerInvariant().Replace('_', '-');
        s = Dashes.Replace(NotIDCharacters.Replace(s, "-"), "-");
        while (s.StartsWith('-')) s = s[1..];
        while (s.EndsWith('-')) s = s[..^1];
        if (!IDPattern.IsMatch(s) || new[] { "as", "to", "all", "named" }.Contains(s))
        {
            s = "f-" + s;
            while (s.EndsWith('-')) s = s[..^1];
        }
        return s;
    }
}

/// The card put up under a draw's id while its figure is still on the way (`formats/sheet.json` session.sketching):
/// a note of the request's words and a mark that it is being drawn, made by code from the formats' words. The drawer's figure
/// takes its place under the same id when it lands.
internal static class DrawPlaceholder
{
    private sealed record WordsType(List<string> Lines, int Most, List<string> Ids);

    private static readonly WordsType Words = LoadWords();

    private static WordsType LoadWords()
    {
        try
        {
            var sheet = JSONValue.Parse(BoardFormats.Data("sheet"));
            var session = sheet["session"];
            var sketching = session?["sketching"];
            var lines = sketching?["lines"]?.ArrayValue?.Select(v => v.StringValue).ToList();
            var ids = session?["sketches"]?.ArrayValue?.Select(v => v.StringValue).ToList();
            if (lines is null || lines.Any(l => l is null) || sketching?["most"]?.IntValue is not { } most || ids is null || ids.Any(i => i is null))
                throw new InvalidDataException();
            return new WordsType(lines.Select(l => l!).ToList(), (int)most, ids.Select(i => i!).ToList());
        }
        catch (Exception)
        {
            throw new InvalidOperationException("the bundled Formats/sheet.json has no session.sketching or session.sketches");
        }
    }

    /// The first of the formats' sketch ids that `taken` doesn't hold, for a draw written with no named.
    public static string? FreeID(HashSet<string> taken) => Words.Ids.FirstOrDefault(id => !taken.Contains(id));

    /// The request as the card shows it: line breaks as spaces, every number typed in digits left out, and cut at a space to
    /// the formats' most, with an ellipsis where it was cut. A number left out beside other words would leave a hole that reads
    /// garbled, so then the card shows none of the request: empty, and the card is its mark alone (sheet.json session.sketching).
    public static string Shown(string request)
    {
        var lines = request.Replace("\\x0a", " ").Replace("\n", " ").Replace("\"", "\\x22");
        var removed = 0;
        var text = CueGrammar.Shared.Number.Replace(lines, _ => { removed++; return " "; });
        if (removed > 0 && Characters.Of(text).Any(c => !Characters.IsWhitespace(c))) return "";
        var kept = new List<string>();
        var length = 0;
        var all = SplitWhitespace(text);
        foreach (var word in all)
        {
            var more = (kept.Count == 0 ? 0 : 1) + Characters.Count(word);
            if (length + more > Words.Most) break;
            kept.Add(word);
            length += more;
        }
        var output = string.Join(" ", kept);
        if (kept.Count < all.Count && output.Length > 0) output += " …";
        return output;
    }

    /// `split(whereSeparator: \.isWhitespace)`: the runs of characters that are no whitespace.
    private static List<string> SplitWhitespace(string text)
    {
        var words = new List<string>();
        var current = new StringBuilder();
        foreach (var c in Characters.Of(text))
        {
            if (Characters.IsWhitespace(c))
            {
                if (current.Length > 0) words.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }
        if (current.Length > 0) words.Add(current.ToString());
        return words;
    }

    /// `trimmingCharacters(in: .whitespaces)` leaving nothing: a line of spaces and tabs alone.
    private static bool IsBlank(string line) => line.All(c => c == '\t' || char.GetUnicodeCategory(c) == System.Globalization.UnicodeCategory.SpaceSeparator);

    /// The placeholder's note cue under `named`, its lines from the formats with the request filled in; a line left empty is
    /// left out.
    public static Cue Note(string request, string named)
    {
        var shown = Shown(request);
        var lines = Words.Lines.Select(line => line.Replace("{request}", shown)).Where(line => !IsBlank(line)).ToList();
        var text = "note " + string.Join(" ", lines.Select(line => $"\"{line}\"")) + $" named {named}";
        return new Cue("note", text, CueReader.Args("note", text));
    }
}
