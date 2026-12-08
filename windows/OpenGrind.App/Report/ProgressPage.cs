// Ported in full, as code-built controls. The Mac's page redraws from its state; this one rebuilds its body when the tab or the width's layout
// changes.
#if !OG_PURE
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
#endif

namespace OpenGrind.App;

#if !OG_PURE
/// Your progress: each kind of interview's skills and verdicts over time, opened from History's "Your progress" ("progress" in `HistoryPath`).
/// A tab per kind that has a report (`ProgressData`): the radar of the latest report over the one four weeks before it, each skill's line, the
/// weakest skill, the one that rose most, and the last verdicts, each opening its report.
public sealed partial class ProgressPage : UserControl
{
    private readonly AppModel app;
    private readonly StackPanel page = new();
    private List<ProgressData>? tabs;
    private ProgressTrack track = ProgressTrack.Coding;
    private double width;
    private (bool Stacked, bool Narrow)? layout;
    private SkillRadar? radar;

    public ProgressPage(AppModel app)
    {
        this.app = app;
        IsTabStop = false;
        page.Margin = new Thickness(Metrics.PageMargin, 28, Metrics.PageMargin, 56);
        page.Children.Add(new ReportHeader(PageKind.Progress, "Your progress"));
        page.Children.Add(new LoadingSkeleton(LoadingSkeleton.ShapeType.Page) { Margin = new Thickness(0, 24, 0, 0) });
        Content = AssessmentRunPage.Frame(app, page);
        page.SizeChanged += (_, e) =>
        {
            width = e.NewSize.Width;
            var now = (width < RadarRoom + 560, width < 760);
            if (layout == now) return;
            layout = now;
            Build();
        };
        _ = Load();
    }

    /// The tab on screen, kept with the page's place on the trail: Back from a verdict's report comes back to it.
    public const string TrackMemo = "progressTrack";

    private async Task Load()
    {
        if (Enum.TryParse<ProgressTrack>(app.Memo(TrackMemo), out var kept)) track = kept;
        tabs = await app.ProgressTabs();
        if (!tabs.Any(t => t.Track == track) && tabs.FirstOrDefault() is { } first) track = first.Track;
        Build();
    }

    private void Build()
    {
        if (tabs is null || layout is null) return;
        page.Children.Clear();
        var shown = tabs.FirstOrDefault(t => t.Track == track) ?? tabs.FirstOrDefault();
        page.Children.Add(new ReportHeader(PageKind.Progress, "Your progress", facts: shown is null ? null : [shown.Summary]));
        if (shown is null)
        {
            page.Children.Add(new EmptyNote(PageKind.Progress.Symbol, "No interview reports yet",
                "Your skills and verdicts over time show here once an interview has its report.")
            {
                HorizontalAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(0, 60, 0, 0),
            });
            return;
        }
        if (tabs.Count > 1)
        {
            var choice = new ChoiceTrack(tabs.Select(t => (object)t.Track).ToList(), shown.Track, value =>
            {
                track = (ProgressTrack)value;
                app.SetMemo(TrackMemo, track.ToString());
                Build();
            }, value => ((ProgressTrack)value).Title, compact: true)
            {
                HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 14, 0, 0),
            };
            page.Children.Add(choice);
        }
        var (stacked, narrow) = layout.Value;
        var top = new Grid { Margin = new Thickness(0, 18, 0, 0), ColumnSpacing = 32, RowSpacing = 24 };
        var left = Radar(shown);
        var right = Lines(shown, LineColumns(stacked || left is null ? width : width - RadarRoom - 32));
        if (stacked || left is null)
        {
            top.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            top.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            if (left is not null) top.Children.Add(left);
            Grid.SetRow(right, left is null ? 0 : 1);
        }
        else
        {
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            top.Children.Add(left);
            Grid.SetColumn(right, 1);
        }
        top.Children.Add(right);
        page.Children.Add(top);
        var highlights = Highlights(shown, narrow);
        highlights.Margin = new Thickness(0, 24, 0, 0);
        page.Children.Add(highlights);
    }

    private FrameworkElement? Radar(ProgressData data)
    {
        var skills = data.Radar.Select(p => new SkillScore(p.Skill.Id, p.Skill.Name, p.Score)).ToList();
        radar = null;
        if (skills.Count < 3) return null;
        radar = new SkillRadar(skills, null, ProgressData.MaxScore, data.Compared?.Scores) { Margin = new Thickness(0, 6, 0, 0) };
        var column = Ui.Column(6, new SectionLabel(data.Compared is null ? "Now" : "Now and before"));
        // What the dashed outline is, as the chart's key: right with it, not under the chart's empty corners.
        if (data.Compared is { } compared && data.Latest is { } latest)
        {
            var dash = new Line { X1 = 0, Y1 = 1, X2 = 16, Y2 = 1, Stroke = Palette.Label3, StrokeThickness = 1.5, StrokeDashArray = [2.7, 2], VerticalAlignment = VerticalAlignment.Center };
            column.Children.Add(Ui.Row(6, dash, Ui.Text($"Your report of {ProgressData.Day(compared.Date)}; the filled one is {ProgressData.Day(latest.Date)}'s", 11.5, Palette.Label3)));
        }
        column.Children.Add(radar);
        return column;
    }

    /// The width the radar takes beside the skill cards: its chart with five skills' names, and a little over.
    public const double RadarRoom = 300;

    /// How many skill cards go across: three where each still holds a long skill's name and its change, two below that.
    public static int LineColumns(double width) => width >= 540 ? 3 : 2;

    /// The skill cards in rows of `columns`, every card the same width, a short last row left open on the right.
    public static List<List<T>> LineRows<T>(List<T> cards, int columns) => cards.Chunk(Math.Max(columns, 1)).Select(row => row.ToList()).ToList();

    private FrameworkElement Lines(ProgressData data, int columns)
    {
        var cards = data.Lines;
        var heading = Ui.Row(12, new SectionLabel("Each skill over time"),
            Ui.Text(cards.Count == 0 ? "One report so far" : $"Your last {Math.Min(data.Reports.Count, SkillTrendPoint.Window)} reports", 12.5, Palette.Label2));
        var column = Ui.Column(12, heading);
        if (cards.Count == 0)
        {
            var note = Ui.Text("A line needs two reports. Each skill's shows here after your next interview of this kind.", 13, Palette.Label2);
            note.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(note);
            return column;
        }
        var grid = Ui.Column(12);
        foreach (var row in LineRows(cards, columns))
        {
            var line = new EqualColumns(columns, 12);
            foreach (var card in row)
            {
                var trend = new TrendCard(card.Skill.Name, card.Values, ProgressData.MaxScore);
                var id = card.Skill.Id;
                trend.PointerEntered += (_, _) => { if (radar is not null) radar.Focused = id; };
                trend.PointerExited += (_, _) => { if (radar?.Focused == id) radar.Focused = null; };
                line.Children.Add(trend);
            }
            grid.Children.Add(line);
        }
        column.Children.Add(grid);
        return column;
    }

    private Panel Highlights(ProgressData data, bool narrow)
    {
        var cards = new List<FrameworkElement>();
        if (data.Weakest is { } weakest)
        {
            cards.Add(Card("Weakest skill", Palette.Warning, Palette.WarningFill,
                Ui.Text($"{weakest.Skill.Name} · {weakest.Score}/{ProgressData.MaxScore}", 17, Palette.Label, FontWeights.Bold),
                Wrapped(data.WeakestNote ?? "Your lowest score in the latest report.")));
        }
        if (data.MostImproved is { } improved)
        {
            cards.Add(Card("Most improved", Palette.Positive, null,
                Ui.Text($"{improved.Skill.Name} · ▲ {improved.Change}", 17, Palette.Label, FontWeights.Bold),
                Wrapped($"{improved.From} → {improved.To} since {ProgressData.Day(improved.Since)}.")));
        }
        var chips = new ChipFlow(6);
        foreach (var report in data.Verdicts) chips.Children.Add(Chip(report));
        chips.Margin = new Thickness(0, 2, 0, 2);
        var verdicts = new List<UIElement> { chips };
        if (data.VerdictNote is { } note) verdicts.Add(Wrapped(note));
        cards.Add(Card("Verdicts", Palette.Label2, null, [.. verdicts]));
        Panel panel = narrow ? Ui.Column(12) : new EqualColumns(cards.Count, 14);
        foreach (var card in cards) panel.Children.Add(card);
        return panel;
    }

    private static TextBlock Wrapped(string text)
    {
        var block = Ui.Text(text, 12.5, Palette.Label2);
        block.TextWrapping = TextWrapping.Wrap;
        return block;
    }

    /// One of the three cards under the radar and the lines: a coloured label, then what it says.
    private static Border Card(string title, Brush tint, Brush? fill, params UIElement[] content)
    {
        var column = Ui.Column(6, new SectionLabel(title, tint));
        foreach (var element in content) column.Children.Add(element);
        return new Border
        {
            Padding = new Thickness(16, 12, 16, 12), CornerRadius = new CornerRadius(12), Background = fill ?? Palette.Raised, BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1), Child = column,
        };
    }

    /// One report's verdict as five small steps, the verdict's lit; it opens the report.
    private PlainButton Chip(ProgressReport report)
    {
        var step = report.Overall is { } overall ? VerdictScale.Step(overall) : 0;
        var steps = Ui.Column(2);
        for (var index = VerdictScale.Names.Length - 1; index >= 0; index--)
        {
            steps.Children.Add(new Border
            {
                Height = 4, CornerRadius = new CornerRadius(1.5),
                Background = index == step ? Palette.AccentColor : index < step ? Palette.Faded(Palette.AccentColor, 0.28) : Palette.Line,
            });
        }
        var face = new Border { Width = 26, Padding = new Thickness(4), CornerRadius = new CornerRadius(6), Child = steps, Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        var button = new PlainButton { Content = face };
        button.PointerEntered += (_, _) => face.Background = Palette.Fill;
        button.PointerExited += (_, _) => face.Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
        button.Click += (_, _) => app.OpenReport(report.Id);
        var words = $"{VerdictScale.Names[step]}, {ProgressData.Day(report.Date)}";
        button.Help($"{words}. Open the report");
        AutomationProperties.SetName(button, words);
        return button;
    }
}
#endif
