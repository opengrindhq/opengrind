// Ported in full.
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using OpenGrind.Core;

namespace OpenGrind.App;

/// The reference design a Design or Build interview's report shows beside your board, found in the question's published page: the board's
/// main figure (`board.figures[]`, id `diagram` for a system or ML design, `classes` for Build) names its caption (its title when it has none), and
/// the chapter draws a figure captioned "Figure N. <caption>". That figure's drawing is the reference. When the page has no such figure, or no caption matches the title
/// exactly, there is no reference: never a guess.
///
///     ReferenceFigure.Svg(page, SessionFormat.SystemDesign)  // "<svg class=\"sd\" …>…</svg>" or null
public static partial class ReferenceFigure
{
    /// The board figure that is the whole design, by the session's format; null for a format with no design.
    public static string? BoardFigureID(SessionFormat format) => format switch
    {
        SessionFormat.SystemDesign => "diagram",
        SessionFormat.Build => "classes",
        _ => null,
    };

    /// The reference drawing for a session in `format`, from its question's page; null when there is none.
    public static string? Svg(byte[] page, SessionFormat format)
    {
        if (BoardFigureID(format) is not { } id) return null;
        try
        {
            using var document = JsonDocument.Parse(page);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object || BoardFigureTitle(id, root) is not { } title) return null;
            return Figure(title, ChapterHTML(root)) is { } figure ? SvgInFigure(figure) : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// What the chapter captions board figure `id` with, as the chapter writer does: its caption, else its title; null when the
    /// page's board has no such figure or it has neither.
    public static string? BoardFigureTitle(string id, JsonElement page)
    {
        if (!page.TryGetProperty("board", out var board) || board.ValueKind != JsonValueKind.Object
            || !board.TryGetProperty("figures", out var figures) || figures.ValueKind != JsonValueKind.Array) return null;
        foreach (var figure in figures.EnumerateArray())
        {
            if (figure.ValueKind != JsonValueKind.Object || !figure.TryGetProperty("id", out var fid) || fid.ValueKind != JsonValueKind.String
                || fid.GetString() != id) continue;
            foreach (var key in new[] { "caption", "title" })
            {
                if (figure.TryGetProperty(key, out var text) && text.ValueKind == JsonValueKind.String && text.GetString()!.Trim() is { Length: > 0 } trimmed)
                    return trimmed;
            }
            return null;
        }
        return null;
    }

    /// The chapter's HTML in reading order: a design chapter's `steps`, or every part of each of a Build chapter's formats.
    public static List<string> ChapterHTML(JsonElement page)
    {
        var out_ = new List<string>();
        if (!page.TryGetProperty("chapter", out var chapter) || chapter.ValueKind != JsonValueKind.Object) return out_;
        if (chapter.TryGetProperty("steps", out var steps) && steps.ValueKind == JsonValueKind.Array)
        {
            out_.AddRange(Htmls(steps));
            return out_;
        }
        foreach (var format in chapter.EnumerateObject().OrderBy(p => p.Name, StringComparer.Ordinal))
        {
            if (format.Value.ValueKind == JsonValueKind.Object && format.Value.TryGetProperty("parts", out var parts) && parts.ValueKind == JsonValueKind.Array)
                out_.AddRange(Htmls(parts));
        }
        return out_;
    }

    private static IEnumerable<string> Htmls(JsonElement list) =>
        list.EnumerateArray().Where(e => e.ValueKind == JsonValueKind.Object && e.TryGetProperty("html", out var h) && h.ValueKind == JsonValueKind.String)
            .Select(e => e.GetProperty("html").GetString()!);

    /// The first `<figure>…</figure>` whose caption, past its "Figure N." label, reads `title` exactly; null when none does.
    public static string? Figure(string title, IEnumerable<string> html)
    {
        foreach (var text in html)
        {
            var from = 0;
            while (true)
            {
                var open = text.IndexOf("<figcaption", from, StringComparison.Ordinal);
                if (open < 0) break;
                var close = text.IndexOf("</figcaption>", open, StringComparison.Ordinal);
                if (close < 0) break;
                from = close + "</figcaption>".Length;
                var tagEnd = text.IndexOf('>', open, close - open);
                if (tagEnd < 0 || Caption(text[(tagEnd + 1)..close]) != title) continue;
                var start = FigureStart(text, open);
                var end = text.IndexOf("</figure>", from, StringComparison.Ordinal);
                if (start < 0 || end < 0) continue;
                return text[start..(end + "</figure>".Length)];
            }
        }
        return null;
    }

    /// The drawing in a figure: from its first `<svg` to its last `</svg>`.
    public static string? SvgInFigure(string figure)
    {
        var start = figure.IndexOf("<svg", StringComparison.Ordinal);
        var end = figure.LastIndexOf("</svg>", StringComparison.Ordinal);
        return start < 0 || end < start ? null : figure[start..(end + "</svg>".Length)];
    }

    /// A caption's words: its tags dropped, its entities read, the "Figure N." label and the spaces around it gone.
    public static string Caption(string html)
    {
        var text = Unescape(TagPattern().Replace(html, "")).Trim();
        text = LabelPattern().Replace(text, "", 1);
        return text.Trim();
    }

    /// The HTML entities a published caption uses: the five named ones and numeric ones.
    public static string Unescape(string text)
    {
        if (!text.Contains('&')) return text;
        var out_ = new StringBuilder();
        var index = 0;
        while (index < text.Length)
        {
            var amp = text.IndexOf('&', index);
            if (amp < 0) { out_.Append(text, index, text.Length - index); break; }
            out_.Append(text, index, amp - index);
            var semi = text.IndexOf(';', amp);
            if (semi < 0 || semi - amp > 10)
            {
                out_.Append('&');
                index = amp + 1;
                continue;
            }
            var name = text[(amp + 1)..semi];
            if (Entity(name) is { } value) out_.Append(value);
            else out_.Append(text, amp, semi - amp + 1);
            index = semi + 1;
        }
        return out_.ToString();
    }

    private static string? Entity(string name)
    {
        switch (name)
        {
            case "amp": return "&";
            case "lt": return "<";
            case "gt": return ">";
            case "quot": return "\"";
            case "apos": return "'";
        }
        uint number;
        if ((name.StartsWith("#x", StringComparison.Ordinal) || name.StartsWith("#X", StringComparison.Ordinal))
            && uint.TryParse(name[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out number)) { }
        else if (name.StartsWith('#') && uint.TryParse(name[1..], NumberStyles.None, CultureInfo.InvariantCulture, out number)) { }
        else return null;
        return number <= 0x10FFFF && (number < 0xD800 || number > 0xDFFF) ? char.ConvertFromUtf32((int)number) : null;
    }

    /// Where the figure holding a caption opens: the last `<figure` (a tag of its own, not `<figcaption`) before it.
    private static int FigureStart(string text, int before)
    {
        var search = before;
        while (search > 0)
        {
            var found = text.LastIndexOf("<figure", search - 1, StringComparison.Ordinal);
            if (found < 0) return -1;
            var after = found + "<figure".Length;
            var next = after < text.Length ? text[after] : ' ';
            if (next is '>' or ' ' or '\n' or '\t') return found;
            search = found;
        }
        return -1;
    }

    [GeneratedRegex("<[^>]*>")]
    private static partial Regex TagPattern();

    [GeneratedRegex(@"^Figure\s+\d+\.\s*")]
    private static partial Regex LabelPattern();
}
