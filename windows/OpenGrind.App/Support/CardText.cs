#if !OG_PURE
using System.Text;
using Microsoft.UI.Text;
using Windows.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
#endif

namespace OpenGrind.App;

#if !OG_PURE
/// A card's and a prompt's text as written: inline code, emphasis and links' words, with the line breaks kept.
public static class InlineMarkdown
{
    /// The inline pieces of `source` as runs: **strong**, *emphasis*, `code`, and a link's words without its address. With `onLink`, a
    /// link whose address it gives an action for is a hyperlink in `linkColor` that runs it when clicked; any other link is its words.
    public static List<Inline> Runs(string source, Brush? color = null, Func<string, Action?>? onLink = null, Brush? linkColor = null)
    {
        var inlines = new List<Inline>();
        var plain = new StringBuilder();
        void Flush(bool bold = false, bool italic = false)
        {
            if (plain.Length == 0) return;
            AddText(inlines, plain.ToString(), bold, italic, false);
            plain.Clear();
        }
        var i = 0;
        while (i < source.Length)
        {
            var c = source[i];
            if (c == '\\' && i + 1 < source.Length && "\\`*_[]()#+-.!".Contains(source[i + 1])) { plain.Append(source[i + 1]); i += 2; continue; }
            if (c == '`')
            {
                var end = source.IndexOf('`', i + 1);
                if (end > i + 1)
                {
                    Flush();
                    AddText(inlines, source[(i + 1)..end], false, false, true);
                    i = end + 1;
                    continue;
                }
            }
            if ((c == '*' || c == '_') && i + 1 < source.Length && source[i + 1] == c)
            {
                var end = source.IndexOf(new string(c, 2), i + 2, StringComparison.Ordinal);
                if (end > i + 2 && Opens(source, i, 2))
                {
                    Flush();
                    Styled(inlines, Runs(source[(i + 2)..end], color, onLink, linkColor), bold: true);
                    i = end + 2;
                    continue;
                }
            }
            if ((c == '*' || c == '_') && Opens(source, i, 1))
            {
                var end = ClosingEmphasis(source, i, c);
                if (end > i + 1)
                {
                    Flush();
                    Styled(inlines, Runs(source[(i + 1)..end], color, onLink, linkColor), bold: false);
                    i = end + 1;
                    continue;
                }
            }
            if (c == '[')
            {
                var close = LinkTextEnd(source, i + 1);
                if (close > i && close + 1 < source.Length && source[close + 1] == '(' && source.IndexOf(')', close + 2) is var paren and > 0)
                {
                    Flush();
                    if (onLink?.Invoke(source[(close + 2)..paren]) is { } action)
                    {
                        var link = new Hyperlink { UnderlineStyle = UnderlineStyle.None };
                        foreach (var inner in Runs(source[(i + 1)..close], linkColor ?? color)) link.Inlines.Add(inner);
                        link.Click += (_, _) => action();
                        inlines.Add(link);
                    }
                    else
                    {
                        AddText(inlines, source[(i + 1)..close], false, false, false);
                    }
                    i = paren + 1;
                    continue;
                }
            }
            plain.Append(c);
            i++;
        }
        Flush();
        if (color is not null) foreach (var inline in inlines) if (inline is not Hyperlink) inline.Foreground = color;
        return inlines;
    }

    /// Emphasis over runs made from its own text, so a link or code inside it is drawn as one.
    private static void Styled(List<Inline> into, List<Inline> runs, bool bold)
    {
        foreach (var inline in runs)
        {
            if (bold) inline.FontWeight = FontWeights.SemiBold;
            else inline.FontStyle = Windows.UI.Text.FontStyle.Italic;
            into.Add(inline);
        }
    }

    /// `_` inside a word (snake_case) isn't emphasis, and a mark followed by a space doesn't open one.
    private static bool Opens(string text, int at, int length)
    {
        var before = at > 0 ? text[at - 1] : ' ';
        var after = at + length < text.Length ? text[at + length] : ' ';
        if (char.IsWhiteSpace(after)) return false;
        return text[at] != '_' || !char.IsLetterOrDigit(before);
    }

    private static int ClosingEmphasis(string text, int open, char mark)
    {
        for (var j = open + 1; j < text.Length; j++)
        {
            if (text[j] == '\n') return -1;
            if (text[j] != mark || char.IsWhiteSpace(text[j - 1])) continue;
            if (mark == '_' && j + 1 < text.Length && char.IsLetterOrDigit(text[j + 1])) continue;
            if (j + 1 < text.Length && text[j + 1] == mark) { j++; continue; }
            return j;
        }
        return -1;
    }

    /// Where a link's words end: the first `]` after `from` that isn't escaped or inside a code span, so a pattern like `[a-z]+` can be
    /// a link's words. -1 when there is none.
    private static int LinkTextEnd(string source, int from)
    {
        for (var i = from; i < source.Length; i++)
        {
            var c = source[i];
            if (c == '\\') { i++; continue; }
            if (c == '`')
            {
                var end = source.IndexOf('`', i + 1);
                if (end > i) i = end;
                continue;
            }
            if (c == ']') return i;
        }
        return -1;
    }

    private static void AddText(List<Inline> into, string text, bool bold, bool italic, bool code)
    {
        var lines = text.Split('\n');
        for (var n = 0; n < lines.Length; n++)
        {
            if (n > 0) into.Add(new LineBreak());
            if (lines[n].Length == 0) continue;
            var run = new Run { Text = lines[n] };
            if (bold) run.FontWeight = FontWeights.SemiBold;
            if (italic) run.FontStyle = Windows.UI.Text.FontStyle.Italic;
            if (code) run.FontFamily = Typefaces.Mono;
            into.Add(run);
        }
    }

    /// The same text with the marks taken out, for a tooltip or a screen reader.
    public static string Plain(string source) => string.Concat(Runs(source).OfType<Run>().Select(r => r.Text));
}
#endif

/// Card and story text is paragraphs and flat lists, nothing more. This splits it into those. Pure, so it is tested without a window.
public static class CardText
{
    public sealed record NumberedItem(string Number, string Text);

    public abstract record Block
    {
        public sealed record Paragraph(string Text) : Block;
        public sealed record Bullets(List<string> Items) : Block
        {
            public bool Equals(Bullets? other) => other is not null && Items.SequenceEqual(other.Items);
            public override int GetHashCode() => Items.Count;
        }
        public sealed record Numbered(List<NumberedItem> Items) : Block
        {
            public bool Equals(Numbered? other) => other is not null && Items.SequenceEqual(other.Items);
            public override int GetHashCode() => Items.Count;
        }
    }

    /// A blank line ends a paragraph, not a list: items with blank lines between them are one list. A list can start right under a paragraph. A
    /// line with no marker right under an item belongs to that item.
    private static readonly string[] Newlines = ["\r\n", "\n", "\r", "\u2028", "\u2029", "\u0085"];

    public static List<Block> Blocks(string source)
    {
        var output = new List<Block>();
        var paragraph = new List<string>();
        var afterBlank = false;

        void EndParagraph()
        {
            if (paragraph.Count > 0) output.Add(new Block.Paragraph(string.Join("\n", paragraph)));
            paragraph = [];
        }

        foreach (var raw in source.Split(Newlines, StringSplitOptions.None))
        {
            var line = raw.Trim(' ', '\t');
            if (line.Length == 0)
            {
                EndParagraph();
                afterBlank = true;
                continue;
            }
            if (Bullet(line) is { } text)
            {
                EndParagraph();
                if (output.Count > 0 && output[^1] is Block.Bullets bullets) bullets.Items.Add(text);
                else output.Add(new Block.Bullets([text]));
            }
            else if (Numbered(line) is { } item)
            {
                EndParagraph();
                if (output.Count > 0 && output[^1] is Block.Numbered numbered) numbered.Items.Add(item);
                else output.Add(new Block.Numbered([item]));
            }
            else if (!afterBlank && paragraph.Count == 0 && Continuing(output.Count > 0 ? output[^1] : null, line) is { } joined)
            {
                output[^1] = joined;
            }
            else
            {
                paragraph.Add(line);
            }
            afterBlank = false;
        }
        EndParagraph();
        return output;
    }

    private static string? Bullet(string line) =>
        line.StartsWith("- ", StringComparison.Ordinal) || line.StartsWith("* ", StringComparison.Ordinal) ? line[2..].Trim(' ', '\t') : null;

    /// "12. Text" or "12) Text". A sentence that starts with a year or a figure ("1.5 seconds…") has no space after the mark, or too many digits.
    private static NumberedItem? Numbered(string line)
    {
        var digits = 0;
        while (digits < line.Length && line[digits] is >= '0' and <= '9') digits++;
        if (digits is < 1 or > 3) return null;
        var rest = line[digits..];
        if (!rest.StartsWith(". ", StringComparison.Ordinal) && !rest.StartsWith(") ", StringComparison.Ordinal)) return null;
        return new NumberedItem(line[..digits], rest[2..].Trim(' ', '\t'));
    }

    private static Block? Continuing(Block? block, string line)
    {
        switch (block)
        {
            case Block.Bullets bullets:
                bullets.Items[^1] += " " + line;
                return bullets;
            case Block.Numbered numbered:
                numbered.Items[^1] = numbered.Items[^1] with { Text = numbered.Items[^1].Text + " " + line };
                return numbered;
            default:
                return null;
        }
    }
}

#if !OG_PURE
/// Card or story text with its paragraphs and real lists, wherever it is shown.
public sealed partial class CardTextView : UserControl
{
    private readonly double size;
    private readonly FontWeight? weight;
    private readonly Brush color;
    private readonly double lineSpacing;

    public CardTextView(string source, double size = 14.5, FontWeight? weight = null, Brush? color = null, double spacing = 10, double lineSpacing = 4, double tracking = 0)
    {
        this.size = size;
        this.weight = weight;
        this.color = color ?? Palette.Label;
        this.lineSpacing = lineSpacing;
        var column = new StackPanel { Spacing = spacing };
        foreach (var block in CardText.Blocks(source))
        {
            switch (block)
            {
                case CardText.Block.Paragraph paragraph:
                    column.Children.Add(Line(paragraph.Text, tracking));
                    break;
                case CardText.Block.Bullets bullets:
                    column.Children.Add(List(bullets.Items.Select(t => ((string?)null, t)).ToList(), tracking));
                    break;
                case CardText.Block.Numbered numbered:
                    column.Children.Add(List(numbered.Items.Select(i => ((string?)i.Number, i.Text)).ToList(), tracking));
                    break;
            }
        }
        Content = column;
        IsTabStop = false;
    }

    private TextBlock Line(string text, double tracking)
    {
        var block = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = color, IsTextSelectionEnabled = true, TextLineBounds = TextLineBounds.Full };
        Font.Ui(block, size, weight);
        // SwiftUI's `lineSpacing` is added to the font's own line; the Mac's line is 1.19 of the size.
        block.LineHeight = Math.Round(size * 1.19) + lineSpacing;
        if (tracking != 0) block.CharacterSpacing = Font.Tracking(tracking, size);
        foreach (var inline in InlineMarkdown.Runs(text)) block.Inlines.Add(inline);
        return block;
    }

    /// The text hangs clear of its bullet or number, and a wrapped line starts under the first.
    private StackPanel List(List<(string? Number, string Text)> items, double tracking)
    {
        var list = new StackPanel { Spacing = 6 };
        foreach (var (number, text) in items)
        {
            var row = new Grid { ColumnSpacing = 8 };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            FrameworkElement marker;
            if (number is not null)
            {
                var digits = Ui.Text(number + ".", size, Palette.Label3, mono: false);
                digits.MinWidth = 18;
                digits.TextAlignment = TextAlignment.Right;
                Typography.SetNumeralAlignment(digits, FontNumeralAlignment.Tabular);
                marker = digits;
            }
            else
            {
                // A 4 point dot at the first line's middle.
                marker = new Microsoft.UI.Xaml.Shapes.Ellipse { Width = 4, Height = 4, Fill = Palette.Label3, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, Math.Round(size * 1.19) / 2 + lineSpacing / 2 - 2, 0, 0) };
            }
            var line = Line(text, tracking);
            Grid.SetColumn(line, 1);
            row.Children.Add(marker);
            row.Children.Add(line);
            list.Children.Add(row);
        }
        return list;
    }
}
#endif
