using System.Text;
using System.Text.RegularExpressions;

namespace OpenGrind.Core;

/// A place in the project an assistant reply points at: a file, and the line or lines when it gives them. The room draws each as a
/// link that opens the file with those lines marked.
///
/// A reply cites code as `path:12`, `path:12-40` (an en dash too), `path#L12-L40`, `path line 12`, `path, lines 12–40` or
/// `path (lines 12–40)`, or names the file alone, in plain text or inside backticks. The path is the project's, or a part of it that
/// ends one file's path only, down to a bare file name; a name no file has, or that two files share, stays plain text.
public sealed record CodebaseCitation
{
    /// The project's path for the file.
    public string Path { get; init; }
    /// The cited lines, 1-based and inclusive; null when the reply names the file alone.
    public int? First { get; init; }
    public int? Last { get; init; }
    /// The citation as the reply wrote it, backticks and all.
    public string Written { get; init; }

    public CodebaseCitation(string path, int? first = null, int? last = null, string written = "")
    {
        Path = path;
        if (first is { } f)
        {
            var l = last ?? f;
            First = Math.Min(f, l);
            Last = Math.Max(f, l);
        }
        Written = written;
    }

    /// The cited lines, when there are some.
    public CodebaseLines? Lines => First is { } f ? new CodebaseLines(Path, f, Last ?? f) : null;

    // MARK: - Links

    /// The scheme of a citation's link.
    public const string Scheme = "opengrind-cite";

    /// The link the room draws it with: `opengrind-cite:src/a.py#L12-40`, the path's other characters percent-encoded.
    public string Link
    {
        get
        {
            var out_ = Scheme + ":" + Encoded(Path);
            if (First is { } first && Last is { } last) out_ += first == last ? $"#L{first}" : $"#L{first}-{last}";
            return out_;
        }
    }

    /// The citation a link stands for; null for any other link.
    public static CodebaseCitation? Of(string link)
    {
        if (!link.StartsWith(Scheme + ":", StringComparison.Ordinal)) return null;
        var rest = link[(Scheme.Length + 1)..];
        var hash = rest.IndexOf('#');
        string path;
        try { path = Uri.UnescapeDataString(hash < 0 ? rest : rest[..hash]); }
        catch (UriFormatException) { return null; }
        if (path.Length == 0) return null;
        if (hash < 0) return new CodebaseCitation(path);
        var fragment = rest[(hash + 1)..];
        if (!fragment.StartsWith('L')) return null;
        var numbers = fragment[1..].Split('-').Select(s => int.TryParse(s, System.Globalization.NumberStyles.None, null, out var n) ? n : (int?)null).ToList();
        if (numbers.Count is < 1 or > 2 || numbers[0] is not { } first || first <= 0) return null;
        if (numbers.Count == 2 && numbers[1] is not > 0) return null;
        return new CodebaseCitation(path, first, numbers.Count == 2 ? numbers[1] : first);
    }

    internal static string Encoded(string path)
    {
        var out_ = new StringBuilder();
        foreach (var b in Encoding.UTF8.GetBytes(path))
        {
            var c = (char)b;
            if (b < 128 && (char.IsAsciiLetterOrDigit(c) || "-._~/".Contains(c))) out_.Append(c);
            else out_.Append('%').Append(b.ToString("X2"));
        }
        return out_.ToString();
    }

    // MARK: - Finding them

    // 1: an opening backtick; 2: the path; 3, 4: `:12-40` or `#L12-L40`; 5: the closing backtick; 6, 7: ` (lines 12–40)`;
    // 8, 9: ` lines 12–40`.
    private static readonly Regex pattern = Make();

    private static Regex Make()
    {
        const string range = @"[ \t]?[-–—][ \t]?";
        const string lines = @"(?:lines?|L)[ \t]?";
        const string path = @"(?:[\w.-]+/)*[\w-]+(?:\.[\w-]+)*";
        const string inner = @"(?:(?::|#L)([0-9]+)(?:" + range + @"L?([0-9]+))?)?";
        const string after = @"(?:,?[ \t]+(?:\(" + lines + @"([0-9]+)(?:" + range + @"([0-9]+))?\)|" + lines + @"([0-9]+)(?:" + range + @"([0-9]+))?))?";
        return new Regex(@"(?<![\w./`-])(`?)(" + path + ")" + inner + @"(\1)(?![\w`])" + after + @"(?![0-9])", RegexOptions.CultureInvariant);
    }

    private static readonly Regex codeSpan = new(@"`[^`\n]+`", RegexOptions.CultureInvariant);
    private static readonly Regex markdownLink = new(@"\[[^\]\n]*\]\([^)\n]*\)", RegexOptions.CultureInvariant);

    /// The citations in a reply's prose, in order, each time it is written. Lines inside fenced code blocks are left alone, and so
    /// are links the reply wrote itself and code spans that hold more than a citation.
    public static List<CodebaseCitation> Find(string text, IEnumerable<string> files)
    {
        var out_ = new List<CodebaseCitation>();
        var project = files.ToHashSet();
        ForEachProseLine(text, line =>
        {
            out_.AddRange(Matches(line, project).Select(m => m.Citation));
            return line;
        });
        return out_;
    }

    /// The reply with each citation in its prose made a Markdown link to it, the words kept as written.
    public static string Linked(string text, IEnumerable<string> files)
    {
        var project = files.ToHashSet();
        return ForEachProseLine(text, line =>
        {
            var found = Matches(line, project);
            if (found.Count == 0) return line;
            var out_ = new StringBuilder();
            var at = 0;
            foreach (var (index, length, citation) in found)
            {
                out_.Append(line, at, index - at);
                out_.Append('[').Append(LinkText(citation.Written)).Append("](").Append(citation.Link).Append(')');
                at = index + length;
            }
            return out_.Append(line, at, line.Length - at).ToString();
        });
    }

    /// A citation's words as a link's text: outside a code span, the characters Markdown would read as emphasis, a link or an escape
    /// are escaped, so `src/__init__.py:3` reads as written.
    internal static string LinkText(string written)
    {
        var out_ = new StringBuilder();
        var inCode = false;
        foreach (var c in written)
        {
            if (c == '`') inCode = !inCode;
            if (!inCode && "\\_*[]".Contains(c)) out_.Append('\\');
            out_.Append(c);
        }
        return out_.ToString();
    }

    /// Each line outside fenced code blocks through `body`; the lines joined again.
    private static string ForEachProseLine(string text, Func<string, string> body)
    {
        string? fence = null;
        var out_ = new List<string>();
        foreach (var line in text.Split('\n'))
        {
            var trimmed = line.TrimStart(' ');
            if (fence is { } open)
            {
                if (trimmed.StartsWith(open, StringComparison.Ordinal)) fence = null;
                out_.Add(line);
            }
            else if (trimmed.StartsWith("```", StringComparison.Ordinal) || trimmed.StartsWith("~~~", StringComparison.Ordinal))
            {
                fence = trimmed[..3];
                out_.Add(line);
            }
            else
            {
                out_.Add(body(line));
            }
        }
        return string.Join("\n", out_);
    }

    private static List<(int Index, int Length, CodebaseCitation Citation)> Matches(string line, HashSet<string> project)
    {
        var spans = codeSpan.Matches(line).Select(m => (m.Index, m.Length)).ToList();
        var links = markdownLink.Matches(line).Select(m => (m.Index, m.Length)).ToList();
        static bool Overlaps((int Index, int Length) a, (int Index, int Length) b) => a.Index < b.Index + b.Length && b.Index < a.Index + a.Length;
        // A number too large for an int is no number.
        static int? Number(Match match, int group) =>
            match.Groups[group].Success && int.TryParse(match.Groups[group].Value, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var n)
                ? n : null;
        var out_ = new List<(int, int, CodebaseCitation)>();
        foreach (Match match in pattern.Matches(line))
        {
            var written = match.Groups[2].Value;
            if (!(written.Contains('.') || written.Contains('/')) || Resolve(written, project) is not { } path) continue;
            var whole = (match.Index, match.Length);
            if (links.Any(l => Overlaps(l, whole))) continue;
            var open = match.Groups[1];
            var close = match.Groups[5];
            var quoted = (open.Index, close.Index + close.Length - open.Index);
            if (open.Length > 0)
            {
                // In backticks: the code span must be the citation itself.
                if (!spans.Contains(quoted)) continue;
            }
            else if (spans.Any(s => Overlaps(s, whole)))
            {
                continue;
            }
            (int From, int? To)? lines = null;
            foreach (var (a, b) in new[] { (3, 4), (6, 7), (8, 9) })
            {
                if (Number(match, a) is { } from) { lines = (from, Number(match, b)); break; }
            }
            if (lines is not { } found)
            {
                out_.Add((match.Index, match.Length, new CodebaseCitation(path, written: match.Value)));
                continue;
            }
            if (found.From <= 0 || (found.To ?? found.From) <= 0) continue;
            out_.Add((match.Index, match.Length, new CodebaseCitation(path, found.From, found.To ?? found.From, match.Value)));
        }
        return out_;
    }

    /// The project's path for a path as a reply writes it: itself, or the one file whose path ends with it.
    public static string? Resolve(string written, HashSet<string> files)
    {
        var path = written;
        while (path.StartsWith("./", StringComparison.Ordinal)) path = path[2..];
        while (path.StartsWith('/')) path = path[1..];
        if (files.Contains(path)) return path;
        var ending = files.Where(f => f.EndsWith("/" + path, StringComparison.Ordinal)).ToList();
        return ending.Count == 1 ? ending[0] : null;
    }

    // MARK: - Lookups

    /// What a read lookup gave back, as a citation: null for a search, or a read that gave nothing.
    public static CodebaseCitation? Of(CodebaseLookup lookup, IEnumerable<string> files)
    {
        if (lookup.Request is not CodebaseLookup.RequestType.Read read || lookup.Problem is not null || lookup.From is not { } from || lookup.To is not { } to
            || Resolve(read.Path, files.ToHashSet()) is not { } path) return null;
        return new CodebaseCitation(path, from, to, lookup.Summary);
    }

    /// The lookup's line as the chat shows it, a read's file and lines made a link to them, and a search's pattern a link that
    /// searches for it: "Read [Counter.java, lines 215–260](…)", "Searched for [`total`](…) in `*.py` · 15 results".
    public static string LinkedSummary(CodebaseLookup lookup, IEnumerable<string> files)
    {
        var summary = lookup.Summary;
        if (lookup.Request is CodebaseLookup.RequestType.Search search && SearchLink(lookup) is { } link)
        {
            var head = $"Searched for `{search.Pattern}`" + (search.Glob is { } glob ? $" in `{glob}`" : "");
            if (!summary.StartsWith(head, StringComparison.Ordinal)) return summary;
            var pattern = $"Searched for `{search.Pattern}`";
            return $"Searched for [`{search.Pattern}`]({link})" + summary[pattern.Length..];
        }
        if (Of(lookup, files) is not { } citation || !summary.StartsWith("Read ", StringComparison.Ordinal)) return summary;
        return $"Read [{summary[5..]}]({citation.Link})";
    }

    // MARK: - Search lookups

    /// The scheme of a search lookup's link.
    public const string SearchScheme = "opengrind-search";

    /// The link a search lookup's pattern is drawn with: `opengrind-search:total`, the pattern's other characters percent-encoded.
    /// Null for a lookup that isn't a search, and for a pattern that can't sit in a code span (a backtick or a line break in it).
    public static string? SearchLink(CodebaseLookup lookup)
    {
        if (lookup.Request is not CodebaseLookup.RequestType.Search search) return null;
        static bool Plain(string word) => !word.Contains('`') && !word.Contains('\n') && !word.Contains('\r');
        if (search.Pattern.Length == 0 || !Plain(search.Pattern) || (search.Glob is { } glob && !Plain(glob))) return null;
        return SearchScheme + ":" + Encoded(search.Pattern);
    }

    /// The pattern a search lookup's link stands for; null for any other link.
    public static string? SearchPattern(string link)
    {
        if (!link.StartsWith(SearchScheme + ":", StringComparison.Ordinal)) return null;
        try
        {
            var pattern = Uri.UnescapeDataString(link[(SearchScheme.Length + 1)..]);
            return pattern.Length == 0 ? null : pattern;
        }
        catch (UriFormatException) { return null; }
    }
}
