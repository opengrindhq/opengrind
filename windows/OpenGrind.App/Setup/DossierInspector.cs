// Ported whole: the sheet that shows the dossier, section by section. Its start (a Start sheet's "read the notes" link and `inspectedDossier`) comes with
// the rest of the Start sheet. The Mac's own `NSPasteboard` is the clipboard's `DataPackage`, and its JSON the `PrettyJSON` writer in Platform.
#if !OG_PURE
using System.Text.Json;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.ApplicationModel.DataTransfer;
using Windows.Foundation;
using Windows.UI.Text;
#endif
using System.Globalization;
using OpenGrind.Core;

namespace OpenGrind.App;

/// The dossier, read-only, for anyone curious. Behind a button because it spoils the problem.
/// It opens with the statement as the candidate sees it, figures included.
///
/// Laid out by section, not shown as JSON: the hidden tests hold arrays of up to 20,000 values,
/// and the pretty-printed JSON (one value a line) made a text ~1.3 million points tall that
/// AppKit drew blank. Long test values are cut to a preview with their size; Copy all keeps the
/// whole file a click away.
#if OG_PURE
public sealed partial class DossierInspector
#else
public sealed partial class DossierInspector : UserControl, ISheetView
#endif
{
    public static string Minutes(double value) =>
        value == Math.Round(value) ? $"{(long)value} min" : $"{value.ToString("0.0", CultureInfo.InvariantCulture)} min";
}

#if !OG_PURE
public sealed partial class DossierInspector
{
    private readonly ProblemDossier dossier;
    private readonly Action dismiss;
    private readonly TextBlock copyWords = OpenGrindButton.Words("Copy all");
    private bool copied;

    public DossierInspector(ProblemDossier dossier, Action dismiss)
    {
        this.dossier = dossier;
        this.dismiss = dismiss;
        var copy = new OpenGrindButton(copyWords, OpenGrindButton.Kind.Secondary);
        copy.Click += (_, _) => CopyJSON();
        var done = new OpenGrindButton(OpenGrindButton.Words("Done", OpenGrindButton.Kind.Primary), OpenGrindButton.Kind.Primary);
        done.Click += (_, _) => dismiss();
        var header = new SheetHeader(dossier.Title, "The interviewer's notes: solutions, hints, tests. Spoilers.", Ui.Row(8, copy, done));

        var column = new StackPanel { Spacing = 28, Padding = new Thickness(24), HorizontalAlignment = HorizontalAlignment.Stretch };
        column.Children.Add(Statement);
        column.Children.Add(Solutions);
        column.Children.Add(WrongApproaches);
        column.Children.Add(Hints);
        column.Children.Add(Clarifications);
        column.Children.Add(FollowUps);
        column.Children.Add(Tests);
        column.Children.Add(TimePlan);
        column.Children.Add(Rubric);
        foreach (var group in Words) column.Children.Add(group);
        if (!dossier.InterviewerNotes.IsBlank) column.Children.Add(new Group_("Interviewer notes", null, [new Prose(dossier.InterviewerNotes)]));
        var scroll = new ScrollViewer
        {
            Content = column, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Background = Palette.Sunken,
        };

        // minWidth 680, idealWidth 780, minHeight 520, idealHeight 680 on the Mac: the ideal sizes are the sheet's.
        var grid = new Grid { Width = 780, Height = 680, Background = Palette.Panel };
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        var rule = Hairline.Make();
        Grid.SetRow(rule, 1);
        Grid.SetRow(scroll, 2);
        grid.Children.Add(header);
        grid.Children.Add(rule);
        grid.Children.Add(scroll);
        Content = grid;
        IsTabStop = false;
    }

    // ISheetView

    public void Cancel() => dismiss();

    /// Return is the Done button.
    public void Confirm() => dismiss();

    public void Opened() { }

    // MARK: - Sections

    /// What the candidate sees, drawn as the room draws it (figures included).
    private UIElement Statement =>
        new Group_("Statement", null, [new DossierCard([new StatementView(new StatementContent(dossier), size: StatementHTML.Size.Reading)])]);

    private UIElement Solutions
    {
        get
        {
            var cards = new List<UIElement>();
            foreach (var step in dossier.SolutionLadder)
            {
                var name = Ui.Text(step.Name, 14, Palette.Label, FontWeights.SemiBold);
                name.VerticalAlignment = VerticalAlignment.Center;
                var complexity = Ui.Text($"{step.TimeComplexity} time · {step.SpaceComplexity} space", 11.5, Palette.Label2, mono: true);
                complexity.TextWrapping = TextWrapping.Wrap;
                complexity.TextAlignment = TextAlignment.Right;
                complexity.HorizontalAlignment = HorizontalAlignment.Right;
                complexity.VerticalAlignment = VerticalAlignment.Center;
                complexity.Margin = new Thickness(8, 0, 0, 0);
                var head = new Grid { ColumnSpacing = 8 };
                head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                head.Children.Add(name);
                if (step.Optimal)
                {
                    var optimal = new Badge("Optimal", Palette.Positive, Palette.PositiveFill);
                    Grid.SetColumn(optimal, 1);
                    head.Children.Add(optimal);
                }
                Grid.SetColumn(complexity, 2);
                head.Children.Add(complexity);
                var parts = new List<UIElement> { head, new Prose(step.Idea), new Labelled("Key insight", step.KeyInsight) };
                if (step.CommonBugs.Count > 0) parts.Add(new Bullets("Common bugs", step.CommonBugs));
                if (step.ReferencePython is { } code && !code.IsBlank) parts.Add(new DossierCode(code));
                cards.Add(new DossierCard(parts));
            }
            return new Group_("Solutions", dossier.SolutionLadder.Count, cards);
        }
    }

    private UIElement WrongApproaches
    {
        get
        {
            var cards = dossier.WrongApproaches.Select(wrong => (UIElement)new DossierCard([
                Wrapped(wrong.Idea, 13.5, Palette.Label, FontWeights.SemiBold),
                new Labelled("Why it fails", wrong.WhyWrong),
                new Labelled("Counterexample", wrong.Counterexample, mono: true),
                new Labelled("Probe", wrong.Probe),
            ])).ToList();
            return new Group_("Wrong approaches", dossier.WrongApproaches.Count, cards);
        }
    }

    private UIElement Hints
    {
        get
        {
            var cards = new List<UIElement>();
            foreach (var hint in dossier.Hints)
            {
                var head = Ui.Row(8, new Badge($"Level {hint.Level}", Palette.AccentText, Palette.AccentTint));
                if (!hint.When.IsBlank) head.Children.Add(Wrapped(hint.When, 12, Palette.Label2, centered: true));
                cards.Add(new DossierCard([head, new Prose(hint.Text)]));
            }
            return new Group_("Hints", dossier.Hints.Count, cards);
        }
    }

    private UIElement Clarifications
    {
        get
        {
            var cards = new List<UIElement>();
            foreach (var item in dossier.Clarifications)
            {
                var head = new Grid { ColumnSpacing = 8 };
                head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                head.Children.Add(Wrapped(item.Question, 13, Palette.Label, FontWeights.SemiBold));
                if (item.Volunteer)
                {
                    var badge = new Badge("Volunteered", Palette.Label2, Palette.Fill);
                    Grid.SetColumn(badge, 1);
                    head.Children.Add(badge);
                }
                cards.Add(new DossierCard([head, new Prose(item.Answer)]));
            }
            return new Group_("Clarifications", dossier.Clarifications.Count, cards);
        }
    }

    private UIElement FollowUps
    {
        get
        {
            var cards = dossier.FollowUps.Select(item => (UIElement)new DossierCard([
                Wrapped(item.Question, 13, Palette.Label, FontWeights.SemiBold),
                new Prose(item.GoodAnswer),
            ])).ToList();
            return new Group_("Follow-ups", dossier.FollowUps.Count, cards);
        }
    }

    private UIElement Tests
    {
        get
        {
            var visible = dossier.Tests.Count(test => test.Visible);
            var byCategory = new[] { TestCase.CategoryType.Basic, TestCase.CategoryType.Edge, TestCase.CategoryType.Large }
                .Select(category =>
                {
                    var n = dossier.Tests.Count(test => test.Category == category);
                    return n == 0 ? null : $"{n} {RawEnum.Of(category)}";
                })
                .OfType<string>();
            var rows = new StackPanel();
            for (var index = 0; index < dossier.Tests.Count; index++)
            {
                if (index > 0)
                {
                    var rule = Hairline.Make();
                    rule.Margin = new Thickness(0, 8, 0, 8);
                    rows.Children.Add(rule);
                }
                rows.Children.Add(new TestRow(dossier.Tests[index]));
            }
            return new Group_("Tests", dossier.Tests.Count, [
                Wrapped($"{visible} shown to you, {dossier.Tests.Count - visible} hidden · {string.Join(", ", byCategory)}", 12, Palette.Label2),
                new DossierCard(0, [rows]),
            ]);
        }
    }

    private UIElement TimePlan
    {
        get
        {
            var plan = dossier.TimePlan;
            (string, double)[] rows =
            [
                ("Intro", plan.Intro), ("Clarify", plan.Clarify), ("Approach", plan.Approach), ("Coding", plan.Coding),
                ("Testing", plan.Testing), ("Follow-ups", plan.FollowUps), ("Wrap-up", plan.WrapUp),
            ];
            var lines = new List<UIElement>();
            foreach (var (name, minutes) in rows)
            {
                var line = new Grid();
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                line.Children.Add(Ui.Text(name, 12.5, Palette.Label));
                var value = Ui.Text(Minutes(minutes), 12, Palette.Label2, mono: true);
                Grid.SetColumn(value, 1);
                line.Children.Add(value);
                lines.Add(line);
            }
            return new Group_("Time plan, 45 minutes", null, [new DossierCard(lines)]);
        }
    }

    private UIElement Rubric
    {
        get
        {
            var cards = dossier.Rubric.Select(item => (UIElement)new DossierCard([
                Wrapped(Format.RubricDimension(item.Dimension), 13, Palette.Label, FontWeights.SemiBold),
                new Labelled("Strong", item.Strong),
                new Labelled("Weak", item.Weak),
            ])).ToList();
            return new Group_("Rubric", dossier.Rubric.Count, cards);
        }
    }

    private IEnumerable<UIElement> Words
    {
        get
        {
            if (dossier.NeverReveal.Count > 0) yield return new Group_("Never said before its hint", dossier.NeverReveal.Count, [new Tags(dossier.NeverReveal)]);
            if (dossier.Vocabulary.Count > 0) yield return new Group_("Vocabulary", dossier.Vocabulary.Count, [new Tags(dossier.Vocabulary)]);
        }
    }

    // MARK: - Helpers

    private static TextBlock Wrapped(string text, double size, Brush color, FontWeight? weight = null, bool centered = false)
    {
        var block = Ui.Text(text, size, color, weight);
        block.TextWrapping = TextWrapping.Wrap;
        if (centered) block.VerticalAlignment = VerticalAlignment.Center;
        return block;
    }

    private void CopyJSON()
    {
        string text;
        try { text = PrettyJSON.Of(JsonSerializer.SerializeToUtf8Bytes(dossier, CoreJson.Default.ProblemDossier)); }
        catch { return; }
        var package = new DataPackage();
        package.SetText(text);
        Clipboard.SetContent(package);
        copied = true;
        copyWords.Text = "Copied";
    }
}

// MARK: - Test values

/// A test's arguments and expected value as one line each, long arrays and strings cut to a
/// preview with their size.
public sealed partial class TestRow : UserControl
{
    public TestRow(TestCase test)
    {
        var head = new Grid { ColumnSpacing = 8 };
        for (var i = 0; i < 3; i++) head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var id = Ui.Text(test.Id, 11.5, Palette.Label, FontWeights.Medium, mono: true);
        id.VerticalAlignment = VerticalAlignment.Center;
        head.Children.Add(id);
        var kind = new Badge(test.Visible ? "Example" : "Hidden", Palette.Label2, Palette.Fill);
        Grid.SetColumn(kind, 1);
        head.Children.Add(kind);
        var raw = RawEnum.Of(test.Category);
        var category = new Badge(char.ToUpperInvariant(raw[0]) + raw[1..], Palette.Label2, Palette.Fill);
        Grid.SetColumn(category, 2);
        head.Children.Add(category);
        if (test.Note is { } note && !note.IsBlank)
        {
            var words = Ui.Text(note, 11.5, Palette.Label3);
            words.MaxLines = 1;
            words.TextTrimming = TextTrimming.CharacterEllipsis;
            words.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(words, 3);
            head.Children.Add(words);
        }
        Content = Ui.Column(4, head,
            Line("in   " + string.Join(", ", test.Args.Select(TestValuePreview.Text))),
            Line("out  " + TestValuePreview.Text(test.Expected)));
        IsTabStop = false;
    }

    private static TextBlock Line(string text)
    {
        var block = Ui.Text(text, 11.5, Palette.Label2, mono: true);
        block.MaxLines = 2;
        block.TextWrapping = TextWrapping.Wrap;
        block.TextTrimming = TextTrimming.CharacterEllipsis;
        block.IsTextSelectionEnabled = true;
        return block;
    }
}
#endif

public static class TestValuePreview
{
    /// At most this many items of an array are written out.
    public const int Items = 8;
    /// Strings longer than this are cut.
    public const int Characters = 60;
    /// The whole preview is cut here: nested arrays of 8 items each (a quad tree, a nested list) would
    /// otherwise multiply to tens of thousands of characters.
    public const int Total = 400;

    public static string Text(JSONValue value)
    {
        var whole = Write(value);
        return Count(whole) > Total ? Prefix(whole, Total) + "…" : whole;
    }

    private static string Write(JSONValue value)
    {
        switch (value)
        {
            case JSONValue.Array array:
                var values = array.Value;
                if (values.Count <= Items) return "[" + string.Join(", ", values.Select(Write)) + "]";
                var head = string.Join(", ", values.Take(Items).Select(Write));
                return $"[{head}, …] ({Number(values.Count)} values)";
            case JSONValue.String text:
                if (Count(text.Value) <= Characters) return value.CompactText;
                return $"\"{Prefix(text.Value, Characters)}…\" ({Number(Count(text.Value))} characters)";
            case JSONValue.Object obj:
                var fields = obj.Value;
                var inner = string.Join(", ", fields.Keys.Order(StringComparer.Ordinal).Take(Items).Select(key => $"{key}: {Write(fields[key])}"));
                return "{" + inner + (fields.Count > Items ? ", …" : "") + "}";
            default:
                return value.CompactText;
        }
    }

    /// `Int.formatted()`: digits in groups of three.
    private static string Number(int n) => n.ToString("N0", CultureInfo.InvariantCulture);

    /// Swift counts and cuts a `String` by characters: text elements here, so an emoji or an accent is never split.
    private static int Count(string text) => new StringInfo(text).LengthInTextElements;

    private static string Prefix(string text, int n) => new StringInfo(text).SubstringByTextElements(0, Math.Min(n, Count(text)));
}

#if !OG_PURE
// MARK: - Building blocks

public static class DossierInspectorExtensions
{
    extension(string text)
    {
        public bool IsBlank => string.IsNullOrWhiteSpace(text);
    }
}

/// A titled group of cards. (Named with a trailing underscore to stay clear of the Mac's `Group`.)
file sealed partial class Group_ : UserControl
{
    public Group_(string title, int? count, IEnumerable<UIElement> content)
    {
        var label = Ui.Row(6, new SectionLabel(title));
        if (count is { } n) label.Children.Add(Ui.Text(n.ToString(CultureInfo.InvariantCulture), 10.5, Palette.Label3, mono: true));
        foreach (var child in label.Children.OfType<FrameworkElement>()) child.VerticalAlignment = VerticalAlignment.Center;
        var column = Ui.Column(10, label);
        foreach (var part in content) column.Children.Add(part);
        Content = column;
        IsTabStop = false;
    }
}

file sealed partial class DossierCard : UserControl
{
    public DossierCard(IEnumerable<UIElement> content) : this(8, content) { }

    public DossierCard(double spacing, IEnumerable<UIElement> content)
    {
        var column = Ui.Column(spacing);
        foreach (var part in content) column.Children.Add(part);
        Content = new Border
        {
            Background = Palette.Card, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10),
            Padding = new Thickness(14), HorizontalAlignment = HorizontalAlignment.Stretch, Child = column,
        };
        IsTabStop = false;
    }
}

file sealed partial class Prose : UserControl
{
    public Prose(string text)
    {
        var block = Ui.Text(text, 12.5, Palette.Label);
        block.LineHeight = Math.Round(12.5 * 1.19) + 2;
        block.TextWrapping = TextWrapping.Wrap;
        block.IsTextSelectionEnabled = true;
        Content = block;
        IsTabStop = false;
    }
}

file sealed partial class Labelled : UserControl
{
    public Labelled(string label, string text, bool mono = false)
    {
        if (text.IsBlank)
        {
            Visibility = Visibility.Collapsed;
            return;
        }
        var body = Ui.Text(text, mono ? 12 : 12.5, Palette.Label, mono: mono);
        body.LineHeight = Math.Round((mono ? 12 : 12.5) * 1.19) + 2;
        body.TextWrapping = TextWrapping.Wrap;
        body.IsTextSelectionEnabled = true;
        Content = Ui.Column(2, Ui.Text(label, 11, Palette.Label3, FontWeights.SemiBold), body);
        IsTabStop = false;
    }
}

file sealed partial class Bullets : UserControl
{
    public Bullets(string title, IEnumerable<string> items)
    {
        var column = Ui.Column(3, Ui.Text(title, 11, Palette.Label3, FontWeights.SemiBold));
        foreach (var item in items)
        {
            var row = new Grid { ColumnSpacing = 6 };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.Children.Add(Ui.Text("•", 12.5, Palette.Glyph3));
            var words = Ui.Text(item, 12.5, Palette.Label);
            words.TextWrapping = TextWrapping.Wrap;
            Grid.SetColumn(words, 1);
            row.Children.Add(words);
            column.Children.Add(row);
        }
        Content = column;
        IsTabStop = false;
    }
}

file sealed partial class DossierCode : UserControl
{
    public DossierCode(string code)
    {
        var block = Ui.Text(code.Trim('\n', '\r'), 11.5, Palette.Label, mono: true);
        block.LineHeight = Math.Round(11.5 * 1.19) + 2;
        block.TextWrapping = TextWrapping.Wrap;
        block.IsTextSelectionEnabled = true;
        Content = new Border
        {
            Background = Palette.Sunken, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(8),
            Padding = new Thickness(12), HorizontalAlignment = HorizontalAlignment.Stretch, Child = block,
        };
        IsTabStop = false;
    }
}

file sealed partial class Badge : UserControl
{
    public Badge(string text, Brush color, Brush fill)
    {
        Content = new Border
        {
            Background = fill, CornerRadius = new CornerRadius(4), Padding = new Thickness(6, 2, 6, 2),
            Child = Ui.Text(text, 10.5, color, FontWeights.SemiBold),
        };
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;
        IsTabStop = false;
    }
}

file sealed partial class Tags : UserControl
{
    public Tags(IEnumerable<string> items)
    {
        var flow = new FlowLayout(6);
        foreach (var item in items)
        {
            flow.Children.Add(new Border
            {
                Background = Palette.Card, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(6),
                Padding = new Thickness(8, 3, 8, 3), Child = Ui.Text(item, 12, Palette.Label),
            });
        }
        Content = flow;
        IsTabStop = false;
    }
}

/// Wraps its children onto as many rows as the width needs.
file sealed partial class FlowLayout(double spacing) : Panel
{
    protected override Size MeasureOverride(Size availableSize)
    {
        double x = 0, y = 0, rowHeight = 0, widest = 0;
        foreach (var child in Children)
        {
            child.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            var size = child.DesiredSize;
            if (x > 0 && x + size.Width > availableSize.Width)
            {
                y += rowHeight + spacing;
                x = 0;
                rowHeight = 0;
            }
            x += size.Width + spacing;
            widest = Math.Max(widest, x - spacing);
            rowHeight = Math.Max(rowHeight, size.Height);
        }
        return new Size(double.IsInfinity(availableSize.Width) ? widest : availableSize.Width, y + rowHeight);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        double x = 0, y = 0, rowHeight = 0;
        foreach (var child in Children)
        {
            var size = child.DesiredSize;
            if (x > 0 && x + size.Width > finalSize.Width)
            {
                y += rowHeight + spacing;
                x = 0;
                rowHeight = 0;
            }
            child.Arrange(new Rect(x, y, size.Width, size.Height));
            x += size.Width + spacing;
            rowHeight = Math.Max(rowHeight, size.Height);
        }
        return finalSize;
    }
}
#endif
