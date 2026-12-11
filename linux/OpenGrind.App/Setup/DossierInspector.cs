using System.Globalization;
using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Core;

namespace OpenGrind.App;

/// The dossier, read-only, behind a button because it spoils the problem.
public sealed class DossierInspector : UserControl, ISheetView
{
    public static string Minutes(double value) =>
        value == Math.Round(value) ? $"{(long)value} min" : $"{value.ToString("0.0", CultureInfo.InvariantCulture)} min";

    private readonly ProblemDossier dossier;
    private readonly Action dismiss;
    private readonly TextBlock copyWords = OpenGrindButton.Words("Copy all");

    public DossierInspector(ProblemDossier dossier, Action dismiss)
    {
        this.dossier = dossier;
        this.dismiss = dismiss;
        var copy = new OpenGrindButton(copyWords, OpenGrindButton.Kind.Secondary);
        copy.Click += (_, _) => _ = CopyJSON();
        var done = new OpenGrindButton(OpenGrindButton.Words("Done", OpenGrindButton.Kind.Primary), OpenGrindButton.Kind.Primary);
        done.Click += (_, _) => dismiss();
        var header = new SheetHeader(dossier.Title, "The interviewer's notes: solutions, hints, tests. Spoilers.", Ui.Row(8, copy, done));

        var column = new StackPanel { Spacing = 28, Margin = new Thickness(24), HorizontalAlignment = HorizontalAlignment.Stretch };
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
            Content = column,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Background = Palette.Sunken,
        };

        var grid = new Grid { Width = 780, Height = 680, Background = Palette.Panel };
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        var rule = Hairline.Make();
        Grid.SetRow(rule, 1);
        Grid.SetRow(scroll, 2);
        grid.Children.Add(header);
        grid.Children.Add(rule);
        grid.Children.Add(scroll);
        Content = grid;
        Focusable = false;
    }

    public void Cancel() => dismiss();
    public void Confirm() => dismiss();
    public void Opened() { }

    private Control Statement =>
        new Group_("Statement", null, [new DossierCard([new StatementView(new StatementContent(dossier), size: StatementHTML.Size.Reading)])]);

    private Control Solutions
    {
        get
        {
            var cards = new List<Control>();
            foreach (var step in dossier.SolutionLadder)
            {
                var name = Ui.Text(step.Name, 14, Palette.Label, FontWeight.SemiBold);
                name.VerticalAlignment = VerticalAlignment.Center;
                var complexity = Ui.Text($"{step.TimeComplexity} time · {step.SpaceComplexity} space", 11.5, Palette.Label2, mono: true);
                complexity.TextWrapping = TextWrapping.Wrap;
                complexity.TextAlignment = TextAlignment.Right;
                complexity.HorizontalAlignment = HorizontalAlignment.Right;
                complexity.VerticalAlignment = VerticalAlignment.Center;
                complexity.Margin = new Thickness(8, 0, 0, 0);
                var head = new Grid { ColumnSpacing = 8 };
                head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
                head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
                head.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
                head.Children.Add(name);
                if (step.Optimal)
                {
                    var optimal = new Badge("Optimal", Palette.Positive, Palette.PositiveFill);
                    Grid.SetColumn(optimal, 1);
                    head.Children.Add(optimal);
                }
                Grid.SetColumn(complexity, 2);
                head.Children.Add(complexity);
                var parts = new List<Control> { head, new Prose(step.Idea), new Labelled("Key insight", step.KeyInsight) };
                if (step.CommonBugs.Count > 0) parts.Add(new Bullets("Common bugs", step.CommonBugs));
                if (step.ReferencePython is { } code && !code.IsBlank) parts.Add(new DossierCode(code));
                cards.Add(new DossierCard(parts));
            }
            return new Group_("Solutions", dossier.SolutionLadder.Count, cards);
        }
    }

    private Control WrongApproaches
    {
        get
        {
            var cards = dossier.WrongApproaches.Select(wrong => (Control)new DossierCard([
                Wrapped(wrong.Idea, 13.5, Palette.Label, FontWeight.SemiBold),
                new Labelled("Why it fails", wrong.WhyWrong),
                new Labelled("Counterexample", wrong.Counterexample, mono: true),
                new Labelled("Probe", wrong.Probe),
            ])).ToList();
            return new Group_("Wrong approaches", dossier.WrongApproaches.Count, cards);
        }
    }

    private Control Hints
    {
        get
        {
            var cards = new List<Control>();
            foreach (var hint in dossier.Hints)
            {
                var head = Ui.Row(8, new Badge($"Level {hint.Level}", Palette.AccentText, Palette.AccentTint));
                if (!hint.When.IsBlank) head.Children.Add(Wrapped(hint.When, 12, Palette.Label2, centered: true));
                cards.Add(new DossierCard([head, new Prose(hint.Text)]));
            }
            return new Group_("Hints", dossier.Hints.Count, cards);
        }
    }

    private Control Clarifications
    {
        get
        {
            var cards = new List<Control>();
            foreach (var item in dossier.Clarifications)
            {
                var head = new Grid { ColumnSpacing = 8 };
                head.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
                head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
                head.Children.Add(Wrapped(item.Question, 13, Palette.Label, FontWeight.SemiBold));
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

    private Control FollowUps
    {
        get
        {
            var cards = dossier.FollowUps.Select(item => (Control)new DossierCard([
                Wrapped(item.Question, 13, Palette.Label, FontWeight.SemiBold),
                new Prose(item.GoodAnswer),
            ])).ToList();
            return new Group_("Follow-ups", dossier.FollowUps.Count, cards);
        }
    }

    private Control Tests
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

    private Control TimePlan
    {
        get
        {
            var plan = dossier.TimePlan;
            (string, double)[] rows =
            [
                ("Intro", plan.Intro), ("Clarify", plan.Clarify), ("Approach", plan.Approach), ("Coding", plan.Coding),
                ("Testing", plan.Testing), ("Follow-ups", plan.FollowUps), ("Wrap-up", plan.WrapUp),
            ];
            var lines = new List<Control>();
            foreach (var (name, minutes) in rows)
            {
                var line = new Grid();
                line.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
                line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
                line.Children.Add(Ui.Text(name, 12.5, Palette.Label));
                var value = Ui.Text(Minutes(minutes), 12, Palette.Label2, mono: true);
                Grid.SetColumn(value, 1);
                line.Children.Add(value);
                lines.Add(line);
            }
            return new Group_("Time plan, 45 minutes", null, [new DossierCard(lines)]);
        }
    }

    private Control Rubric
    {
        get
        {
            var cards = dossier.Rubric.Select(item => (Control)new DossierCard([
                Wrapped(Format.RubricDimension(item.Dimension), 13, Palette.Label, FontWeight.SemiBold),
                new Labelled("Strong", item.Strong),
                new Labelled("Weak", item.Weak),
            ])).ToList();
            return new Group_("Rubric", dossier.Rubric.Count, cards);
        }
    }

    private IEnumerable<Control> Words
    {
        get
        {
            if (dossier.NeverReveal.Count > 0) yield return new Group_("Never said before its hint", dossier.NeverReveal.Count, [new Tags(dossier.NeverReveal)]);
            if (dossier.Vocabulary.Count > 0) yield return new Group_("Vocabulary", dossier.Vocabulary.Count, [new Tags(dossier.Vocabulary)]);
        }
    }

    private static TextBlock Wrapped(string text, double size, IBrush color, FontWeight? weight = null, bool centered = false)
    {
        var block = Ui.Text(text, size, color, weight);
        block.TextWrapping = TextWrapping.Wrap;
        if (centered) block.VerticalAlignment = VerticalAlignment.Center;
        return block;
    }

    private async Task CopyJSON()
    {
        string text;
        try { text = PrettyJSON.Of(JsonSerializer.SerializeToUtf8Bytes(dossier, CoreJson.Default.ProblemDossier)); }
        catch { return; }
        if (TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard)
        {
            try { await clipboard.SetTextAsync(text); } catch { }
        }
        copyWords.Text = "Copied";
    }
}

public sealed class TestRow : UserControl
{
    public TestRow(TestCase test)
    {
        var head = new Grid { ColumnSpacing = 8 };
        for (var i = 0; i < 3; i++) head.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        head.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        var id = Ui.Text(test.Id, 11.5, Palette.Label, FontWeight.Medium, mono: true);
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
        Focusable = false;
    }

    private static SelectableTextBlock Line(string text) => new()
    {
        Text = text,
        FontSize = 11.5,
        Foreground = Palette.Label2,
        FontFamily = Typefaces.Mono,
        MaxLines = 2,
        TextWrapping = TextWrapping.Wrap,
        TextTrimming = TextTrimming.CharacterEllipsis,
    };
}

public static class TestValuePreview
{
    public const int Items = 8;
    public const int Characters = 60;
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

    private static string Number(int n) => n.ToString("N0", CultureInfo.InvariantCulture);
    private static int Count(string text) => new StringInfo(text).LengthInTextElements;
    private static string Prefix(string text, int n) => new StringInfo(text).SubstringByTextElements(0, Math.Min(n, Count(text)));
}

public static class DossierInspectorExtensions
{
    extension(string text)
    {
        public bool IsBlank => string.IsNullOrWhiteSpace(text);
    }
}

file sealed class Group_ : UserControl
{
    public Group_(string title, int? count, IEnumerable<Control> content)
    {
        var label = Ui.Row(6, new SectionLabel(title));
        if (count is { } n) label.Children.Add(Ui.Text(n.ToString(CultureInfo.InvariantCulture), 10.5, Palette.Label3, mono: true));
        foreach (var child in label.Children.OfType<Control>()) child.VerticalAlignment = VerticalAlignment.Center;
        var column = Ui.Column(10, label);
        foreach (var part in content) column.Children.Add(part);
        Content = column;
        Focusable = false;
    }
}

file sealed class DossierCard : UserControl
{
    public DossierCard(IEnumerable<Control> content) : this(8, content) { }

    public DossierCard(double spacing, IEnumerable<Control> content)
    {
        var column = Ui.Column(spacing);
        foreach (var part in content) column.Children.Add(part);
        Content = new Border
        {
            Background = Palette.Card,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(14),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Child = column,
        };
        Focusable = false;
    }
}

file sealed class Prose : UserControl
{
    public Prose(string text)
    {
        Content = new SelectableTextBlock
        {
            Text = text,
            FontSize = 12.5,
            Foreground = Palette.Label,
            FontFamily = Typefaces.Ui(12.5),
            LineHeight = Math.Round(12.5 * 1.19) + 2,
            TextWrapping = TextWrapping.Wrap,
        };
        Focusable = false;
    }
}

file sealed class Labelled : UserControl
{
    public Labelled(string label, string text, bool mono = false)
    {
        if (text.IsBlank)
        {
            IsVisible = false;
            return;
        }
        var size = mono ? 12.0 : 12.5;
        var body = new SelectableTextBlock
        {
            Text = text,
            FontSize = size,
            Foreground = Palette.Label,
            FontFamily = mono ? Typefaces.Mono : Typefaces.Ui(size),
            LineHeight = Math.Round(size * 1.19) + 2,
            TextWrapping = TextWrapping.Wrap,
        };
        Content = Ui.Column(2, Ui.Text(label, 11, Palette.Label3, FontWeight.SemiBold), body);
        Focusable = false;
    }
}

file sealed class Bullets : UserControl
{
    public Bullets(string title, IEnumerable<string> items)
    {
        var column = Ui.Column(3, Ui.Text(title, 11, Palette.Label3, FontWeight.SemiBold));
        foreach (var item in items)
        {
            var row = new Grid { ColumnSpacing = 6 };
            row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            row.Children.Add(Ui.Text("•", 12.5, Palette.Glyph3));
            var words = Ui.Text(item, 12.5, Palette.Label);
            words.TextWrapping = TextWrapping.Wrap;
            Grid.SetColumn(words, 1);
            row.Children.Add(words);
            column.Children.Add(row);
        }
        Content = column;
        Focusable = false;
    }
}

file sealed class DossierCode : UserControl
{
    public DossierCode(string code)
    {
        var block = new SelectableTextBlock
        {
            Text = code.Trim('\n', '\r'),
            FontSize = 11.5,
            Foreground = Palette.Label,
            FontFamily = Typefaces.Mono,
            LineHeight = Math.Round(11.5 * 1.19) + 2,
            TextWrapping = TextWrapping.Wrap,
        };
        Content = new Border
        {
            Background = Palette.Sunken,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(12),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Child = block,
        };
        Focusable = false;
    }
}

file sealed class Badge : UserControl
{
    public Badge(string text, IBrush color, IBrush fill)
    {
        Content = new Border
        {
            Background = fill,
            CornerRadius = new CornerRadius(4),
            Padding = new Thickness(6, 2, 6, 2),
            Child = Ui.Text(text, 10.5, color, FontWeight.SemiBold),
        };
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;
        Focusable = false;
    }
}

file sealed class Tags : UserControl
{
    public Tags(IEnumerable<string> items)
    {
        var flow = new ChipFlow(6);
        foreach (var item in items)
        {
            flow.Children.Add(new Border
            {
                Background = Palette.Card,
                BorderBrush = Palette.Line,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(8, 3, 8, 3),
                Child = Ui.Text(item, 12, Palette.Label),
            });
        }
        Content = flow;
        Focusable = false;
    }
}
