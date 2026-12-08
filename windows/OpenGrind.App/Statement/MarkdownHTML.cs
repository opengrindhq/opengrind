using System.Text;
using Markdig;
using Markdig.Extensions.Tables;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace OpenGrind.App;

/// CommonMark (with GitHub's tables and strikethrough) to HTML, for the statement page.
///
/// Markdig parses it (the Mac uses Foundation's cmark-gfm), and the tree is written out here, block by block, the way the Mac's walk
/// writes it, so a page reads the same on both. Everything is escaped; raw HTML in the Markdown comes out as text, images as their alt
/// text, and links only for http, https and mailto (the page opens them in the browser).
public static class MarkdownHTML
{
    private static readonly MarkdownPipeline pipeline = new MarkdownPipelineBuilder().UsePipeTables().UseEmphasisExtras(Markdig.Extensions.EmphasisExtras.EmphasisExtraOptions.Strikethrough).Build();

    public static string Render(string markdown)
    {
        MarkdownDocument document;
        try { document = Markdown.Parse(markdown, pipeline); }
        catch { return "<p>" + Escape(markdown) + "</p>"; }
        var writer = new Writer();
        foreach (var block in document) writer.Block(block);
        return writer.Out.ToString();
    }

    private sealed class Writer
    {
        public StringBuilder Out { get; } = new();

        public void Block(Block block)
        {
            switch (block)
            {
                case HeadingBlock heading:
                    var level = Math.Min(heading.Level + 1, 5);
                    Out.Append($"<h{level}>");
                    Inlines(heading.Inline);
                    Out.Append($"</h{level}>");
                    break;
                case ParagraphBlock paragraph:
                    Out.Append("<p>");
                    Inlines(paragraph.Inline);
                    Out.Append("</p>");
                    break;
                case ListBlock list:
                    if (list.IsOrdered)
                    {
                        var start = int.TryParse(list.OrderedStart, out var n) ? n : 1;
                        Out.Append(start != 1 ? $"<ol start=\"{start}\">" : "<ol>");
                    }
                    else
                    {
                        Out.Append("<ul>");
                    }
                    foreach (var item in list) Block(item);
                    Out.Append(list.IsOrdered ? "</ol>" : "</ul>");
                    break;
                case ListItemBlock item:
                    Out.Append("<li>");
                    foreach (var inner in item) Block(inner);
                    Out.Append("</li>");
                    break;
                case FencedCodeBlock fenced:
                    Code(fenced, fenced.Info);
                    break;
                case Markdig.Syntax.CodeBlock code:
                    Code(code, null);
                    break;
                case QuoteBlock quote:
                    Out.Append("<blockquote>");
                    foreach (var inner in quote) Block(inner);
                    Out.Append("</blockquote>");
                    break;
                case ThematicBreakBlock:
                    Out.Append("<hr>");
                    break;
                case Table table:
                    TableBlock(table);
                    break;
                case HtmlBlock html:
                    // Raw HTML is text.
                    Out.Append("<p>").Append(Escape(Lines(html))).Append("</p>");
                    break;
                case ContainerBlock container:
                    foreach (var inner in container) Block(inner);
                    break;
                case LeafBlock leaf when leaf.Inline is not null:
                    Out.Append("<p>");
                    Inlines(leaf.Inline);
                    Out.Append("</p>");
                    break;
            }
        }

        private void Code(LeafBlock block, string? language)
        {
            var name = new string((language ?? "").Where(c => char.IsLetter(c) || char.IsDigit(c) || c == '-').ToArray());
            Out.Append(name.Length == 0 ? "<pre><code>" : $"<pre><code class=\"language-{name}\">");
            var code = Lines(block);
            Out.Append(!string.IsNullOrEmpty(language) && CodeColours.Knows(language) ? CodeColours.Html(code, language) : Escape(code));
            Out.Append("</code></pre>");
        }

        private static string Lines(LeafBlock block)
        {
            var lines = block.Lines.Lines;
            var parts = new List<string>();
            for (var i = 0; i < block.Lines.Count; i++) parts.Add(lines[i].Slice.ToString());
            return string.Join("\n", parts);
        }

        private void TableBlock(Table table)
        {
            var columns = table.ColumnDefinitions;
            // The header row's cells, as GitHub counts them: Markdig keeps a column definition past the last pipe, which drew an empty column.
            var width = table.OfType<TableRow>().FirstOrDefault(r => r.IsHeader)?.Count ?? columns.Count;
            Out.Append("<div class=\"table\"><table>");
            foreach (var row in table.OfType<TableRow>())
            {
                Out.Append(row.IsHeader ? "<thead><tr>" : "<tr>");
                var tag = row.IsHeader ? "th" : "td";
                var written = 0;
                foreach (var cell in row.OfType<TableCell>())
                {
                    var column = cell.ColumnIndex >= 0 ? cell.ColumnIndex : written;
                    var alignment = column < columns.Count ? columns[column].Alignment : null;
                    var css = alignment switch { TableColumnAlign.Center => " class=\"center\"", TableColumnAlign.Right => " class=\"right\"", _ => "" };
                    Out.Append($"<{tag}{css}>");
                    foreach (var inner in cell)
                    {
                        if (inner is ParagraphBlock p) Inlines(p.Inline); else Block(inner);
                    }
                    Out.Append($"</{tag}>");
                    written++;
                }
                // An empty cell has no text, so a short row is padded to the table's width.
                for (; written < width; written++) Out.Append(row.IsHeader ? "<th></th>" : "<td></td>");
                Out.Append(row.IsHeader ? "</tr></thead>" : "</tr>");
            }
            Out.Append("</table></div>");
        }

        private void Inlines(ContainerInline? container)
        {
            if (container is null) return;
            foreach (var inline in container) Inline(inline);
        }

        private void Inline(Inline inline)
        {
            switch (inline)
            {
                case LiteralInline literal:
                    Out.Append(Escape(literal.Content.ToString()));
                    break;
                case CodeInline code:
                    Out.Append("<code>").Append(Escape(code.Content)).Append("</code>");
                    break;
                case LineBreakInline line:
                    Out.Append(line.IsHard ? "<br>" : " ");
                    break;
                case EmphasisInline emphasis:
                    var tag = emphasis.DelimiterChar == '~' ? "del" : emphasis.DelimiterCount >= 2 ? "strong" : "em";
                    Out.Append($"<{tag}>");
                    Inlines(emphasis);
                    Out.Append($"</{tag}>");
                    break;
                case LinkInline link when link.IsImage:
                    // An image is its alt text.
                    Inlines(link);
                    break;
                case LinkInline link:
                    if (Allowed(link.GetDynamicUrl?.Invoke() ?? link.Url) is { } href)
                    {
                        Out.Append($"<a href=\"{Escape(href, attribute: true)}\">");
                        Inlines(link);
                        Out.Append("</a>");
                    }
                    else
                    {
                        Inlines(link);
                    }
                    break;
                case AutolinkInline auto:
                    var url = auto.IsEmail ? "mailto:" + auto.Url : auto.Url;
                    if (Allowed(url) is { } target) Out.Append($"<a href=\"{Escape(target, attribute: true)}\">{Escape(auto.Url)}</a>");
                    else Out.Append(Escape(auto.Url));
                    break;
                case HtmlEntityInline entity:
                    Out.Append(Escape(entity.Transcoded.ToString()));
                    break;
                case HtmlInline html:
                    Out.Append(Escape(html.Tag));
                    break;
                case ContainerInline inner:
                    Inlines(inner);
                    break;
            }
        }

        private static string? Allowed(string? url)
        {
            if (url is null || !Uri.TryCreate(url, UriKind.Absolute, out var parsed)) return null;
            return parsed.Scheme is "http" or "https" or "mailto" ? parsed.OriginalString : null;
        }
    }

    public static string Escape(string text, bool attribute = false)
    {
        var out_ = new StringBuilder(text.Length);
        foreach (var c in text)
        {
            switch (c)
            {
                case '&': out_.Append("&amp;"); break;
                case '<': out_.Append("&lt;"); break;
                case '>': out_.Append("&gt;"); break;
                case '"' when attribute: out_.Append("&quot;"); break;
                default: out_.Append(c); break;
            }
        }
        return out_.ToString();
    }
}
