using System.Text;
using System.Text.RegularExpressions;
using OpenGrind.Core;

namespace OpenGrind.App;

/// A Build question's solution as one page to read: a format's parts in order, in the system design chapter's web view and
/// stylesheet. The build wrote the HTML and drew the figures; this picks the format, names the code language on the body (the stylesheet
/// shows only that language's `pre.code`) and adds headings the build left out.
public static partial class BuildChapterPage
{
    /// The format's parts as a page. `reference`, when given, is the reference project in the shown language, set at the foot so a page
    /// with no side panel still has the whole code. `entry` is the reference's entry file, set first.
    public static string Page(List<BuildChapter.Part> parts, string language, Dictionary<string, string>? reference = null, string? entry = null)
    {
        var body = string.Concat(parts.Select(p => $"<section class=\"part\" data-part=\"{Escape(p.PartName)}\">{BoxTables(Html(p))}</section>"));
        if (reference is { Count: > 0 }) body += ReferenceSection(reference, entry);
        var code = BuildChapter.CodeLanguage(language);
        body = KeepNamesTogether(WrapCode(ColourCode(body, code)));
        return SystemDesignChapter.Page(body, attributes: $"data-lang=\"{Escape(code)}\"", article: "build");
    }

    /// A part's HTML with its title as a heading, unless the build already began it with one.
    public static string Html(BuildChapter.Part part)
    {
        var head = part.Html.Length > 600 ? part.Html[..600] : part.Html;
        var titled = head.Contains("<h2") || head.Contains("<h3") || (part.PartName == "checks" && head.Contains("<h4"));
        if (titled) return part.Html;
        var title = Escape(part.Title);
        if (part.PartName == "checks") return $"<div class=\"checks\"><h4>{title}</h4>{part.Html}</div>";
        return $"<h3>{title}</h3>{part.Html}";
    }

    /// Each table in a box of its own, so a table wider than a narrow panel scrolls there rather than past the page's edge. A table with a
    /// header of three or more columns also names each cell's column, so a narrow panel can set its rows one under another, each cell
    /// under its column's name, instead of squeezing the columns.
    public static string BoxTables(string html) => Replacing(@"<table\b.*?</table>", html, table =>
    {
        var head = Matches(@"<th\b[^>]*>(.*?)</th>", FirstMatch(@"<thead\b.*?</thead>", table) ?? "").Select(PlainText).ToList();
        var start = table.IndexOf("</thead>", StringComparison.Ordinal);
        if (head.Count < 3 || start < 0) return $"<div class=\"tablewrap\">{table}</div>";
        var end = start + "</thead>".Length;
        var rows = Replacing(@"<tr\b.*?</tr>", table[end..], row =>
        {
            if (row.Contains("colspan")) return row;
            var column = 0;
            return Replacing(@"<td\b", row, cell =>
            {
                var labelled = column > 0 && column < head.Count ? $"{cell} data-label=\"{Escape(head[column])}\"" : cell;
                column++;
                return labelled;
            });
        });
        return $"<div class=\"tablewrap stack\">{table[..end]}{rows}</div>";
    });

    /// The chapter's code blocks in the editor's colours. A block's own `data-lang` names its language, else `language` does. A block that
    /// already holds markup is left as it is.
    public static string ColourCode(string html, string language) => ReplacingGroups("(<pre class=\"code\"([^>]*)><code>)(.*?)(</code></pre>)", html, g =>
    {
        if (g[3].Contains('<')) return g[0];
        var own = FirstMatch("data-lang=\"([^\"]*)\"", g[2]) is { } found ? found.Replace("data-lang=\"", "")[..^1] : null;
        return g[1] + CodeColours.Html(Unescape(g[3]), own ?? language) + g[4];
    });

    private static string Unescape(string text) =>
        text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&quot;", "\"").Replace("&#39;", "'").Replace("&#x27;", "'").Replace("&amp;", "&");

    /// Code set one line to a span, so a line too long for the panel wraps with its continuation indented past the line's own indent, and
    /// nothing is hidden off the right edge. The indent can't wrap, so no row is only spaces, and a last piece of three letters or fewer
    /// stays with the word before it (`<= 0:`), so it never sits alone on a row. The spaces are real ones, so copied code is as written.
    public static string WrapCode(string html) =>
        ReplacingGroups("(<pre class=\"(?:code|refcode)\"[^>]*><code>)(.*?)(</code></pre>)", html, g => g[1] + WrapLines(g[2]) + g[3]);

    /// One block's code (escaped, maybe coloured) as `WrapCode` sets it: a span a line. A solution page's code blocks use it too.
    public static string WrapLines(string code) => string.Concat(code.Split('\n').Select(line =>
    {
        var leadLength = line.Length - line.TrimStart(' ', '\t').Length;
        var lead = line[..leadLength];
        var indent = lead.Sum(c => c == '\t' ? 4 : 1);
        if (line.Length == 0) return "<span class=\"ln\" style=\"--i:0\"> </span>";
        var text = KeepTailTogether(line[leadLength..]);
        return $"<span class=\"ln\" style=\"--i:{Math.Min(indent, 40)}\">{(lead.Length == 0 ? "" : $"<span class=\"ind\">{lead}</span>")}{text}</span>";
    }));

    /// A line of escaped code with the places it shouldn't wrap held together: the last two words when the last is three letters or
    /// fewer, and an operator with the word after it, so a wrapped line breaks before `- self.window`, never after its `-`. A long run with
    /// no space may break after its brackets.
    public static string KeepTailTogether(string line)
    {
        // Colour marks are tags with spaces in them; each stands as one invisible character while the line is worked on.
        var tags = new List<string>();
        var text = line;
        if (line.Contains('<'))
        {
            var plain = new StringBuilder();
            var at = 0;
            foreach (Match m in Tag().Matches(line))
            {
                plain.Append(line, at, m.Index - at).Append('');
                tags.Add(m.Value);
                at = m.Index + m.Length;
            }
            text = plain.Append(line, at, line.Length - at).ToString();
        }
        var out_ = KeepTailTogetherPlain(text);
        if (tags.Count > 0)
        {
            var next = 0;
            var rebuilt = new StringBuilder();
            foreach (var c in out_) rebuilt.Append(c == '' ? (next < tags.Count ? tags[next++] : "") : c.ToString());
            out_ = rebuilt.ToString();
        }
        return out_;
    }

    private static string KeepTailTogetherPlain(string text)
    {
        var (head, tail) = (text, "");
        var space = text.LastIndexOf(' ');
        if (space >= 0 && space + 1 < text.Length && ShownLength(text[(space + 1)..]) <= 3)
        {
            var before = text[..space].LastIndexOf(' ');
            if (before >= 0 && ShownLength(text[(before + 1)..]) <= 16)
            {
                head = text[..(before + 1)];
                tail = $"<span class=\"tail\">{text[(before + 1)..]}</span>";
            }
        }
        var glued = Operator().Replace(head, "<span class=\"tail\">$1 $2</span>");
        // A run with no space too long for a narrow row may break after a "(", rather than mid-name.
        var breakable = LongRun().Replace(glued, m => m.Value.Replace("(", "(<wbr>"));
        return breakable + tail;
    }

    /// Characters a reader sees, counting an entity like `&lt;` as one.
    private static int ShownLength(string text) =>
        new System.Globalization.StringInfo(Entity().Replace(text, "_").Replace("", "")).LengthInTextElements;

    /// A short name with a number, like S-1 or M-2, kept on one line in running text. Code, figures and tags are left alone.
    public static string KeepNamesTogether(string html)
    {
        var out_ = new StringBuilder();
        var at = 0;
        var inside = 0;
        void Text(int start, int length)
        {
            var piece = html.Substring(start, length);
            out_.Append(inside > 0 ? piece : Name().Replace(piece, "<span class=\"nb\">$0</span>"));
        }
        foreach (Match m in AnyTag().Matches(html))
        {
            Text(at, m.Index - at);
            var closing = m.Groups[1].Value == "/";
            if (m.Groups[2].Value.ToLowerInvariant() is "pre" or "code" or "svg" or "style" or "script") inside = Math.Max(0, inside + (closing ? -1 : 1));
            out_.Append(m.Value);
            at = m.Index + m.Length;
        }
        Text(at, html.Length - at);
        return out_.ToString();
    }

    private static string PlainText(string html) =>
        AnyMarkup().Replace(html, "").Replace("&amp;", "&").Replace("&quot;", "\"").Replace("&#x27;", "'").Replace("&#39;", "'");

    private static string? FirstMatch(string pattern, string text) =>
        Regex.Match(text, pattern, RegexOptions.Singleline) is { Success: true } m ? m.Value : null;

    /// The first group of each match.
    private static IEnumerable<string> Matches(string pattern, string text) =>
        Regex.Matches(text, pattern, RegexOptions.Singleline).Select(m => m.Groups[1].Value);

    private static string Replacing(string pattern, string text, Func<string, string> change) => ReplacingGroups(pattern, text, g => change(g[0]));

    /// Each match replaced by what `change` makes of its groups (0 is the whole match).
    private static string ReplacingGroups(string pattern, string text, Func<List<string>, string> change) =>
        Regex.Replace(text, pattern, m => change([.. m.Groups.Cast<Group>().Select(g => g.Success ? g.Value : "")]), RegexOptions.Singleline);

    public static string ReferenceSection(Dictionary<string, string> files, string? entry = null) =>
        $"<section class=\"part\" data-part=\"reference\"><h3>The reference code</h3>{ReferenceFiles(files, entry)}</section>";

    /// The files in a stable order: the entry file first, then the files at the top, then the rest, by path.
    public static string ReferenceFiles(Dictionary<string, string> files, string? entry = null)
    {
        var blocks = Ordered([.. files.Keys], entry).Select(path =>
            $"<h4><code>{Escape(path)}</code></h4><pre class=\"refcode\"><code>{CodeColours.Html(files[path].Trim('\n', '\r'), System.IO.Path.GetExtension(path).TrimStart('.'))}</code></pre>");
        return $"<p>The project the tests were run on, file by file.</p>{string.Concat(blocks)}";
    }

    /// The entry file first, the one holding the class the tests call; then the files at the top, then the rest, by path.
    public static List<string> Ordered(List<string> paths, string? entry)
    {
        paths.Sort((a, b) =>
        {
            if ((a == entry) != (b == entry)) return a == entry ? -1 : 1;
            bool aTop = !a.Contains('/'), bTop = !b.Contains('/');
            return aTop != bTop ? (aTop ? -1 : 1) : string.CompareOrdinal(a, b);
        });
        return paths;
    }

    public static string Escape(string text) =>
        text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex Tag();

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex AnyMarkup();

    [GeneratedRegex("<(/?)([a-zA-Z0-9]+)[^>]*>")]
    private static partial Regex AnyTag();

    [GeneratedRegex(@"(?<![\w-])[A-Za-z]{1,3}-\d+(?![\w-])")]
    private static partial Regex Name();

    [GeneratedRegex(@"(?<= )(*(?:&lt;=|&gt;=|&lt;|&gt;|==|!=|[-+*/%]=?|and|or|&amp;&amp;|\|\|)*) ([^ ]{1,14})(?= |$)")]
    private static partial Regex Operator();

    [GeneratedRegex("[^ <>]{24,}")]
    private static partial Regex LongRun();

    [GeneratedRegex("&[a-z]+;|&#x?[0-9a-f]+;")]
    private static partial Regex Entity();

    /// The Build chapter's own classes: the class and state figures, the time plan, the twist strips, the
    /// checks at the head and the code in two languages. Part of `SystemDesignChapter.Css`, so the expanded figure gets it too. Colours are
    /// the chapter's tokens only.
    public static readonly string Css = $$"""
        article.build > section + section { margin-top: 52px; padding-top: 36px; }
        article.build > section[data-part="checks"] + section { margin-top: 30px; padding-top: 0; border-top: none; }
        article.build > section > h3:first-child, article.build > section > h2:first-child { margin-top: 0; }
        @media (max-width: 640px) { article.build > section + section { margin-top: 40px; padding-top: 28px; }
            article.build > section[data-part="checks"] + section { margin-top: 24px; padding-top: 0; } }

        article.build figure, article.build figure.table { margin: 24px 0 28px; }
        article.build figure.sketch { margin-left: 50%; margin-right: 0; }
        article.build figcaption { padding: 0; }
        article.build .plate { padding: 16px; }
        @media (min-width: 560px) { article.build .plate > svg.sd { min-width: 0 !important; } }
        article.build p, article.build li { text-wrap: wrap; }
        .nb { white-space: nowrap; }

        article.build .tablewrap { overflow-x: auto; margin: 4px 0 22px; }
        article.build figure:not(.table) > .plate, article.build pre {
            background: linear-gradient(to right, var(--plate) 40%, transparent) left / 28px 100% no-repeat local,
                        linear-gradient(to left, var(--plate) 40%, transparent) right / 28px 100% no-repeat local,
                        linear-gradient(to right, var(--rule2), transparent) left / 12px 100% no-repeat scroll,
                        linear-gradient(to left, var(--rule2), transparent) right / 12px 100% no-repeat scroll, var(--plate); }
        article.build .tablewrap table { min-width: 340px; }
        article.build table.compare { table-layout: auto; }
        article.build td code { white-space: nowrap; overflow-wrap: normal; }
        article.build .compare td.picked { background: none; padding-left: 0; padding-right: 12px; font-weight: 600; color: var(--ink); }
        article.build .compare .picked + td { padding-left: 0; }
        @media (max-width: 640px) { article.build table { font-size: 13.5px; } article.build th, article.build td { padding-right: 10px; } }
        @media (max-width: 520px) {
            .stack table, .stack tbody, .stack tr, .stack td { display: block; width: auto; min-width: 0 !important; }
            .stack thead { display: none; }
            .stack tbody { border-top: 1.5px solid var(--rule2); }
            .stack tr { padding: 11px 0 9px; border-bottom: 1px solid var(--rule); }
            .stack tbody tr:last-child { border-bottom: 1.5px solid var(--rule2); }
            article.build .stack td, article.build .stack tbody tr:last-child td { border: none; padding: 0 0 6px; background: none; box-shadow: none; }
            article.build .stack td:first-child { font-weight: 600; color: var(--ink); padding-bottom: 6px; }
            .stack td[data-label]::before { content: attr(data-label); display: block; font-size: 11.5px; font-weight: 500; line-height: 1.4; color: var(--ink3); } }

        article.build pre, article.build .plate, article.build .tablewrap { scrollbar-width: thin; scrollbar-color: var(--rule2) transparent; }
        article.build pre::-webkit-scrollbar, article.build .plate::-webkit-scrollbar, article.build .tablewrap::-webkit-scrollbar { height: 7px; }
        article.build pre::-webkit-scrollbar-thumb, article.build .plate::-webkit-scrollbar-thumb, article.build .tablewrap::-webkit-scrollbar-thumb { background: var(--rule2); border-radius: 4px; }
        article.build pre::-webkit-scrollbar-track, article.build .plate::-webkit-scrollbar-track, article.build .tablewrap::-webkit-scrollbar-track { background: transparent; }
        article.build .plate:not(:hover)::-webkit-scrollbar-thumb { background: transparent; }

        .strips .strip { display: block; margin: 0; }
        article.build .strip-cells { flex-wrap: wrap; }
        article.build .cell { min-width: auto; padding: 9px 8px; }
        article.build .cell span { white-space: nowrap; overflow-wrap: normal; font-feature-settings: "tnum"; }
        article.build .cell.t-muted { opacity: 0.8; }
        article.build .cell.t-muted span { color: var(--ink2); }

        .checks { background: var(--plate); border: 1px solid var(--rule); border-radius: 10px; padding: 14px 18px 4px; margin: 0; }
        .checks h4 { font-size: 14px; margin: 0 0 6px; }
        .checks p, .checks li { font-size: 14.5px; line-height: 1.55; }
        .checks ul, .checks ol { margin-bottom: 10px; }
        .checks .lead { margin: 0 0 4px; padding: 0; border: none; color: var(--ink); }
        .checks .checks { background: none; border: none; border-radius: 0; padding: 0; margin: 0; }
        ul.checks, ol.checks { padding-left: 36px; }

        .strip { display: flex; flex-wrap: wrap; gap: 8px; margin: 10px 0 18px; }
        .cls { display: flex; flex-direction: column; gap: 1px; font: 600 13px/1.3 {{WebFonts.Ui}}; color: var(--ink);
               background: var(--node); border: 1px solid var(--rule2); border-radius: 6px; padding: 6px 10px; }
        .cls small, .cls span { font-weight: 400; font-size: 11.5px; color: var(--ink3); }
        .cls.changed { background: var(--accent-soft); border-color: var(--accent); }
        .cls.changed small, .cls.changed span { color: var(--accent); }
        .cls.new { border-style: dashed; border-color: var(--accent); }
        .cls.new small, .cls.new span { color: var(--accent); }

        body[data-lang] pre[data-lang] { display: none; }
        body[data-lang="java"] pre[data-lang="java"], body[data-lang="python"] pre[data-lang="python"] { display: block; }
        pre.refcode { font-size: 12.5px; }
        pre.code, pre.refcode { white-space: pre-wrap; overflow-x: visible; }
        pre .ln { display: block; padding-left: calc(var(--i) * 1ch + 4ch); text-indent: calc(var(--i) * -1ch - 4ch); overflow-wrap: anywhere; }
        pre .ln .ind, pre .ln .tail { white-space: pre; }
        @media (max-width: 520px) { pre.code, pre.refcode { font-size: 12px; padding: 11px 13px; } }

        svg.uml .box { fill: var(--node); stroke: var(--rule2); stroke-width: 1; }
        svg.uml .box.cls-added { stroke: var(--accent); stroke-width: 1.5; }
        .cls-head { fill: var(--fill); stroke: none; }
        svg.uml .name { fill: var(--ink); font-size: 12.5px; font-weight: 650; text-anchor: middle; }
        .cls-stereo { fill: var(--ink3); font-size: 10.5px; font-style: italic; text-anchor: middle; }
        .cls-member { fill: var(--ink2); font-size: 11.5px; font-family: {{WebFonts.Mono}}; }
        .cls-member.t-accent { fill: var(--accent); }
        .cls-rule { stroke: var(--rule2); stroke-width: 1; }
        .rel { fill: none; stroke: var(--ink2); stroke-width: 1.2; }
        .rel.dash { stroke-dasharray: 5 4; }
        .rel-filled { fill: var(--ink2); stroke: var(--ink2); stroke-width: 1; stroke-linejoin: round; }
        .rel-hollow { fill: var(--node); stroke: var(--ink2); stroke-width: 1.2; stroke-linejoin: round; }
        .rel-open { fill: none; stroke: var(--ink2); stroke-width: 1.2; stroke-linejoin: round; stroke-linecap: round; }
        svg.uml .edge, svg.states .edge { font-size: 11.5px; }

        svg.states .box.state { fill: var(--node); stroke: var(--ink2); stroke-width: 1.2; }
        svg.states .name { font-size: 12.5px; font-weight: 650; }
        .dot { fill: var(--ink2); }

        .tp-bar { fill: var(--accent-soft); stroke: var(--accent); stroke-opacity: 0.4; stroke-width: 1; }
        .tp-bar.tp-rest { fill: var(--fill); stroke: var(--rule2); stroke-opacity: 1; }
        .tp-text { fill: var(--accent); font-size: 11.5px; font-weight: 600; text-anchor: middle; }
        .tp-rest + .tp-text { fill: var(--ink2); font-weight: 500; }
        .tp-tick { fill: var(--ink3); font-size: 11px; text-anchor: middle; font-feature-settings: "tnum"; }
        svg.sd.tp-tall { display: none; }
        @media (max-width: 600px) { svg.sd.tp-wide { display: none; } svg.sd.tp-tall { display: block; } }
        .tp-label { fill: var(--accent); font-size: 12px; font-weight: 600; text-anchor: start; }
        .tp-label.tp-quiet { fill: var(--ink2); font-weight: 500; }
        .tp-min { fill: var(--ink3); font-size: 11.5px; text-anchor: end; font-feature-settings: "tnum"; }
        .tp-grid { stroke: var(--rule); stroke-width: 1; }
        """;
}
