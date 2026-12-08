// Ported in part: a file's name is cut at its end ("…") where the Mac cuts the middle (WinUI has no middle truncation); the diff shows every row it
// draws in a plain stack (the Mac's lazy one scrolls them in), so "Show all" on a very long diff takes a moment; the chevron turns at once.
using OpenGrind.Core;
#if !OG_PURE
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.UI;
using Windows.UI.Text;
#endif

namespace OpenGrind.App;

/// A stretch of code in one colour: `Kind` is the editor's token class ("k" keyword, "s" string, "n" number, "c" comment, "t" type, "f" function
/// name, "p" preprocessor line or annotation), null for plain text. Swift's `AttributedString` with a colour; the colour is read when it is
/// drawn, so a change of appearance reaches it.
public sealed record CodeRun(string Text, string? Kind = null)
{
    public bool Bold => Kind == "k";
}

/// One row of a drawn diff: a band of left-out lines, or a line with its colours.
public sealed record DiffItem
{
    public abstract record KindType
    {
        public sealed record Gap(int Count) : KindType;
        public sealed record Line(LineDiff.Line Value, List<CodeRun> Text) : KindType;
    }

    public int Id { get; set; }
    public KindType Kind { get; set; }

    public DiffItem(int id, KindType kind)
    {
        Id = id; Kind = kind;
    }

    /// A file's hunks as rows. Each hunk is coloured as one text, so a comment or a docstring over several lines reads as one.
    public static List<DiffItem> Items(ProjectChanges.File file, string language)
    {
        var output = new List<DiffItem>();
        void Add(KindType kind) => output.Add(new DiffItem(output.Count, kind));
        foreach (var hunk in file.Hunks())
        {
            if (hunk.SkippedBefore > 0) Add(new KindType.Gap(hunk.SkippedBefore));
            var coloured = CodeColours.Lines(hunk.Lines.Select(l => l.Text).ToList(), language);
            for (var i = 0; i < hunk.Lines.Count; i++) Add(new KindType.Line(hunk.Lines[i], coloured[i]));
            if (hunk.SkippedAfter > 0) Add(new KindType.Gap(hunk.SkippedAfter));
        }
        return output;
    }
}

public static class WhatYouChangedExtensions
{
    extension(CodeColours)
    {
        /// Lines coloured as one text and given back one by one, so a comment or string over several lines is coloured throughout.
        public static List<List<CodeRun>> Lines(List<string> lines, string language)
        {
            var whole = CodeColours.Attributed(string.Join("\n", lines), language);
            var output = new List<List<CodeRun>> { new() };
            foreach (var run in whole)
            {
                var parts = run.Text.Split('\n');
                for (var i = 0; i < parts.Length; i++)
                {
                    if (i > 0) output.Add([]);
                    if (parts[i].Length > 0) output[^1].Add(run with { Text = parts[i] });
                }
            }
            // Never fewer than the lines given (a language that drops a character would be a bug, not a reason to lose rows).
            if (output.Count == lines.Count)
            {
                return output.Select(line => line.Count == 0 ? new List<CodeRun> { new(" ") } : line).ToList();
            }
            return lines.Select(l => new List<CodeRun> { new(l.Length == 0 ? " " : l) }).ToList();
        }

        /// Code in the editor's colours as runs: the same marks `Html(code, language)` gives a page, as colours.
        public static List<CodeRun> Attributed(string code, string language)
        {
            if (!CodeColours.Knows(language)) return [new CodeRun(code)];
            var html = CodeColours.Html(code, language);
            var output = new List<CodeRun>();
            string? current = null;
            var run = new System.Text.StringBuilder();
            void Flush()
            {
                if (run.Length == 0) return;
                output.Add(new CodeRun(run.ToString(), current));
                run.Clear();
            }
            const string open = "<span class=\"tok-";
            var index = 0;
            while (index < html.Length)
            {
                if (string.CompareOrdinal(html, index, open, 0, open.Length) == 0 && html.IndexOf('>', index) is var close and >= 0)
                {
                    Flush();
                    current = html.Substring(index + open.Length, close - 1 - (index + open.Length));
                    index = close + 1;
                }
                else if (string.CompareOrdinal(html, index, "</span>", 0, 7) == 0)
                {
                    Flush();
                    current = null;
                    index += 7;
                }
                else if (html[index] == '&' && html.IndexOf(';', index) is var semi and >= 0 && semi - index <= 6)
                {
                    switch (html.Substring(index, semi - index + 1))
                    {
                        case "&amp;": run.Append('&'); break;
                        case "&lt;": run.Append('<'); break;
                        case "&gt;": run.Append('>'); break;
                        case "&quot;": run.Append('"'); break;
                        case "&#39;": run.Append('\''); break;
                        default: run.Append(html, index, semi - index + 1); break;
                    }
                    index = semi + 1;
                }
                else
                {
                    run.Append(html[index]);
                    index += 1;
                }
            }
            Flush();
            return output;
        }
    }
}

/// The change bar's shares, kept out of the drawing so they are tested without a window.
internal sealed partial class ChangeBar
{
    public const double BarWidth = 120;

    /// The three parts' shares of the bar, adding up to 1 (0 each when nothing changed). A side that changed keeps at least a
    /// sliver: +1000 −1 still shows something was removed.
    public static (double Assistant, double Added, double Removed) Shares(int added, int removed, int fromAssistant)
    {
        if (added + removed <= 0) return (0, 0, 0);
        const double least = 0.06;
        var red = (double)removed / (added + removed);
        if (removed > 0 && added > 0) red = Math.Min(Math.Max(red, least), 1 - least);
        var green = 1 - red;
        var violet = added == 0 ? 0 : green * Math.Min(1, (double)fromAssistant / added);
        return (violet, green - violet, red);
    }
}

#if !OG_PURE
/// The editor's token colours (`CodeColours.Css`), light and dark: one brush each, recoloured with the appearance.
internal static class CodeTokenBrushes
{
    private static readonly Dictionary<string, (uint Light, uint Dark)> tones = new()
    {
        ["k"] = (0x6A3FD8, 0xB3A8FF),
        ["s"] = (0xA6470F, 0xF0A868),
        ["n"] = (0xA6470F, 0xF0A868),
        ["c"] = (0x6E7384, 0x7F8396),
        ["t"] = (0x9C3584, 0xF08BD0),
        ["f"] = (0x0B7FA8, 0x5CC8F2),
        ["p"] = (0x7A5200, 0xF2B65A),
    };

    private static readonly Dictionary<string, SolidColorBrush> brushes = Start();

    private static Dictionary<string, SolidColorBrush> Start()
    {
        var made = tones.ToDictionary(t => t.Key, t => new SolidColorBrush(Palette.Hex(Palette.IsDark ? t.Value.Dark : t.Value.Light)));
        Palette.Changed += () =>
        {
            foreach (var (kind, brush) in made) brush.Color = Palette.Hex(Palette.IsDark ? tones[kind].Dark : tones[kind].Light);
        };
        return made;
    }

    public static SolidColorBrush? Of(string? kind) => kind is not null && brushes.TryGetValue(kind, out var brush) ? brush : null;
}

public static class WhatYouChangedPalette
{
    extension(Palette)
    {
        /// The editor's token colours (`CodeColours.Css`), light and dark.
        public static SolidColorBrush? Code(string kind) => CodeTokenBrushes.Of(kind);
    }
}

/// "What you changed": the work of a session that spans files, as the files it changed with their lines added
/// and removed as a bar, each opening to its diff against the start when clicked. Lines that came from the assistant's pastes carry With AI's violet.
/// The files left as they were are counted, not listed.
public sealed partial class WhatYouChanged : UserControl
{
    private readonly ProjectChanges changes;
    private readonly string language;
    private readonly bool withAI;

    public WhatYouChanged(ProjectChanges changes, string language = "", bool withAI = false)
    {
        this.changes = changes;
        this.language = language;
        this.withAI = withAI;
        IsTabStop = false;

        var heading = Ui.Row(12, new SectionLabel("What you changed"), Ui.Text(Summary, 12.5, Palette.Label2));
        foreach (var child in heading.Children.OfType<FrameworkElement>()) child.VerticalAlignment = VerticalAlignment.Center;
        var column = new StackPanel { Spacing = 12 };
        column.Children.Add(heading);
        if (changes.Files.Count == 0)
        {
            column.Children.Add(Ui.Text("Every file is as it was at the start.", 13, Palette.Label2));
        }
        else
        {
            // Every file starts closed: the bars give the shape of the work, and a click opens its diff.
            var list = new StackPanel();
            for (var i = 0; i < changes.Files.Count; i++)
            {
                if (i > 0) list.Children.Add(Hairline.Make());
                list.Children.Add(new FileRow(changes.Files[i], isOpen: false, language));
            }
            column.Children.Add(new Border
            {
                Child = list, Background = Palette.Raised, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12),
            });
            if (withAI && changes.FromAssistant > 0)
            {
                var swatch = new Border { Width = 12, Height = 10, CornerRadius = new CornerRadius(2), Background = Palette.VioletFill, BorderBrush = Palette.Faded(Palette.Violet, 0.6), BorderThickness = new Thickness(1) };
                var legend = Ui.Row(6, swatch, Ui.Text("Lines that match the assistant's code you pasted", 11.5, Palette.Label3));
                swatch.VerticalAlignment = VerticalAlignment.Center;
                column.Children.Add(legend);
            }
        }
        Content = column;
    }

    private string Summary
    {
        get
        {
            var parts = new List<string> { $"{changes.Files.Count} file{(changes.Files.Count == 1 ? "" : "s")} changed", $"+{changes.Added} −{changes.Removed}" };
            if (withAI && changes.FromAssistant > 0) parts.Add($"{changes.FromAssistant} of the added lines match the assistant's code");
            if (changes.Unchanged > 0) parts.Add($"{changes.Unchanged} left as they were");
            return string.Join(" · ", parts);
        }
    }
}

internal sealed partial class FileRow : UserControl
{
    private readonly ProjectChanges.File file;
    private readonly string language;
    private readonly Grid header = new() { Height = 38, Padding = new Thickness(14, 0, 14, 0) };
    private readonly RotateTransform turn = new();
    private readonly Border detail = new() { Padding = new Thickness(10, 0, 10, 10), Visibility = Visibility.Collapsed };
    private bool isOpen;

    public FileRow(ProjectChanges.File file, bool isOpen, string language)
    {
        this.file = file;
        this.language = language;
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;

        var chevron = Ui.Image("chevron.right", 9.5, Palette.Label3);
        chevron.RenderTransformOrigin = new Windows.Foundation.Point(0.5, 0.5);
        chevron.RenderTransform = turn;
        header.ColumnSpacing = 10;
        foreach (var width in new[] { GridLength.Auto, GridLength.Auto, GridLength.Auto, new GridLength(1, GridUnitType.Star), GridLength.Auto, GridLength.Auto })
        {
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = width });
        }
        void At(FrameworkElement element, int column)
        {
            Grid.SetColumn(element, column);
            header.Children.Add(element);
        }
        At(chevron, 0);
        // The name takes what the stats leave it and is cut at its end.
        var name = Ui.Text(file.Path, 12.5, Palette.Label, FontWeights.Medium, mono: true);
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        name.MaxLines = 1;
        name.VerticalAlignment = VerticalAlignment.Center;
        At(name, 1);
        if (file.Status != ProjectChanges.File.StatusType.Changed)
        {
            var status = Ui.Text(file.Status == ProjectChanges.File.StatusType.Added ? "new" : "deleted", 11, Palette.Label3);
            status.VerticalAlignment = VerticalAlignment.Center;
            At(status, 2);
        }
        if (file.Compared)
        {
            var bar = new ChangeBar(file) { VerticalAlignment = VerticalAlignment.Center };
            At(bar, 4);
            var counts = new TextBlock { MinWidth = 70, TextAlignment = TextAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
            Font.Mono(counts, 11.5, FontWeights.SemiBold);
            counts.Inlines.Add(new Run { Text = $"+{file.Added}", Foreground = Palette.Positive });
            counts.Inlines.Add(new Run { Text = " " });
            counts.Inlines.Add(new Run { Text = $"−{file.Removed}", Foreground = Palette.Negative });
            At(counts, 5);
        }
        else
        {
            var large = Ui.Text("too large to compare", 11.5, Palette.Label3);
            large.VerticalAlignment = VerticalAlignment.Center;
            At(large, 4);
        }

        var button = new PlainButton { Content = header };
        header.Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
        Hover.Track(button, (hovering, _) => header.Background = hovering ? Palette.Fill2 : new SolidColorBrush(Microsoft.UI.Colors.Transparent));
        button.Click += (_, _) => Toggle(!this.isOpen);
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(button, file.Compared
            ? $"{file.Path}, {file.Added} added, {file.Removed} removed" : $"{file.Path}, too large to compare line by line");
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetHelpText(button, "Shows or hides the changes");

        Content = new StackPanel { Children = { button, detail } };
        Toggle(isOpen);
    }

    private void Toggle(bool open)
    {
        isOpen = open;
        turn.Angle = open ? 90 : 0;
        detail.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
        if (open && detail.Child is null)
        {
            detail.Child = new DiffView(file, language.Length == 0 ? System.IO.Path.GetExtension(file.Path).TrimStart('.') : language);
        }
    }
}

/// One bar split in proportion: violet for the assistant's share of the added lines, green for the rest added, red for
/// removed, as a diff's summary reads at a glance.
internal sealed partial class ChangeBar : Grid
{
    public ChangeBar(ProjectChanges.File file)
    {
        var s = Shares(file.Added, file.Removed, file.FromAssistant);
        Width = BarWidth;
        Height = 7;
        CornerRadius = new CornerRadius(3.5);
        Background = Palette.FillStrong;
        // A Grid's corner doesn't clip what it holds, so the first and last parts round their own outer ends.
        var parts = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Left };
        var shown = new[] { (s.Assistant, Palette.Violet), (s.Added, Palette.Positive), (s.Removed, Palette.Negative) }.Where(p => p.Item1 > 0).ToList();
        for (var i = 0; i < shown.Count; i++)
        {
            double left = i == 0 ? 3.5 : 0, right = i == shown.Count - 1 ? 3.5 : 0;
            parts.Children.Add(new Border { Width = BarWidth * shown[i].Item1, Background = shown[i].Item2, CornerRadius = new CornerRadius(left, right, right, left) });
        }
        Children.Add(parts);
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetAccessibilityView(this, Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
    }
}

/// A file's changed parts with a few lines around each, as in a diff: removed lines red, added green or the assistant's violet,
/// with the old and new line numbers in the margin and how many unchanged lines lie between. The parts and their colours are
/// worked out once, off the main thread, and the rows drawn as they scroll in; a long diff shows its first rows and a button.
internal sealed partial class DiffView : UserControl
{
    /// Rows drawn before "Show all".
    public const int RowsShown = 400;

    private readonly ProjectChanges.File file;
    private readonly string language;
    private readonly Border frame = new()
    {
        Background = Palette.Sunken, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10),
    };
    private List<DiffItem>? items;
    private bool showAll;

    public DiffView(ProjectChanges.File file, string language)
    {
        this.file = file;
        this.language = language;
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        Content = frame;
        if (!file.Compared)
        {
            var words = Ui.Text($"This file is too large to compare line by line: {file.Removed} lines at the start, {file.Added} at the end.", 12.5, Palette.Label2);
            words.TextWrapping = TextWrapping.Wrap;
            words.Margin = new Thickness(12);
            frame.Child = words;
            return;
        }
        frame.Child = new LoadingSkeleton(LoadingSkeleton.ShapeType.Text, inset: false) { Height = 70, Margin = new Thickness(12) };
        Loaded += async (_, _) =>
        {
            if (items is not null) return;
            var (f, l) = (this.file, this.language);
            items = await Task.Run(() => DiffItem.Items(f, l));
            Rebuild();
        };
    }

    private void Rebuild()
    {
        if (items is null) return;
        var rows = new StackPanel { Margin = new Thickness(0, 6, 0, 6) };
        foreach (var item in showAll ? items : items.Take(RowsShown))
        {
            switch (item.Kind)
            {
                case DiffItem.KindType.Gap gap: rows.Children.Add(Gap(gap.Count)); break;
                case DiffItem.KindType.Line line: rows.Children.Add(Row(line.Value, line.Text)); break;
            }
        }
        if (!showAll && items.Count > RowsShown)
        {
            var more = new OpenGrindButton(OpenGrindButton.Words($"Show all {items.Count} lines", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small),
                OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small) { HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(84, 6, 0, 6) };
            more.Click += (_, _) => { showAll = true; Rebuild(); };
            rows.Children.Add(more);
        }
        frame.Child = rows;
    }

    private static UIElement Gap(int count)
    {
        var words = Ui.Text($"{count} unchanged line{(count == 1 ? "" : "s")}", 11, Palette.Label3);
        words.VerticalAlignment = VerticalAlignment.Center;
        words.Margin = new Thickness(84, 0, 0, 0);
        return new Border { MinHeight = 22, Background = Palette.Fill2, Child = words };
    }

    private static UIElement Row(LineDiff.Line line, List<CodeRun> text)
    {
        Brush? fill = line.Kind switch
        {
            LineDiff.KindType.Same => null,
            LineDiff.KindType.Removed => Palette.NegativeFill,
            _ => line.FromAssistant ? Palette.VioletFill : Palette.PositiveFill,
        };
        var mark = line.Kind switch { LineDiff.KindType.Same => " ", LineDiff.KindType.Removed => "−", _ => "+" };
        var markColour = line.Kind == LineDiff.KindType.Removed ? Palette.Negative : line.FromAssistant ? Palette.Violet : Palette.Positive;

        TextBlock Cell(string value, Brush colour, double width, TextAlignment alignment)
        {
            var cell = new TextBlock { Width = width, TextAlignment = alignment, VerticalAlignment = VerticalAlignment.Top, Foreground = colour };
            Font.Mono(cell, 12);
            cell.Text = value;
            return cell;
        }
        var grid = new Grid { Padding = new Thickness(0, 1.5, 10, 1.5), Background = fill };
        foreach (var width in new[] { 34.0, 34, 16 }) grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(width) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var old = Cell(line.Old?.ToString() ?? "", Palette.Label3, 34, TextAlignment.Right);
        var @new = Cell(line.New?.ToString() ?? "", Palette.Label3, 34, TextAlignment.Right);
        var sign = Cell(mark, markColour, 16, TextAlignment.Center);
        var code = new TextBlock { TextWrapping = TextWrapping.Wrap, IsTextSelectionEnabled = true, Foreground = Palette.Label3 };
        Font.Mono(code, 12);
        foreach (var run in text)
        {
            code.Inlines.Add(new Run
            {
                Text = run.Text, Foreground = CodeTokenBrushes.Of(run.Kind) ?? Palette.Label3,
                FontWeight = run.Bold ? Typefaces.Weight(FontWeights.SemiBold) : FontWeights.Normal,
            });
        }
        Grid.SetColumn(@new, 1);
        Grid.SetColumn(sign, 2);
        Grid.SetColumn(code, 3);
        foreach (var cell in new UIElement[] { old, @new, sign, code }) grid.Children.Add(cell);
        if (line.FromAssistant) ToolTipService.SetToolTip(grid, "Matches a line of the assistant's code you pasted");
        var kind = line.Kind == LineDiff.KindType.Removed ? "Removed" : line.Kind == LineDiff.KindType.Added ? "Added" : "Line";
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(grid, $"{kind} {line.New ?? line.Old ?? 0}: {line.Text}");
        return grid;
    }
}
#endif
