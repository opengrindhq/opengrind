// Ported in full, as code-built controls. The Mac's `focused` binding is `SkillFocus` here, as the report's other parts share it.
using OpenGrind.Core;
#if !OG_PURE
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
#endif

namespace OpenGrind.App;

/// A moment a score rests on, for a report whose evidence is the work log rather than quotes (Codebase): the number its pin has on the
/// timeline, a small caption (time and what happened) and the comment.
public sealed record SkillMoment(int? Number, string Caption, string Text);

/// One skill's row: what `SkillScoreRows` draws, ready to show.
public sealed record SkillScoreRow
{
    /// The skill's id: a rubric dimension's or a Codebase dimension's raw value, as the radar's focus uses.
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    /// null: not scored ("Not scored" in place of the bar).
    public int? Score { get; init; }
    public string Summary { get; init; } = "";
    public List<Report.EvidenceQuote> Quotes { get; init; } = [];
    public List<SkillMoment> Moments { get; init; } = [];
    /// The report's quotes were looked up and none backs this score: say so under the summary.
    public bool NoQuote { get; init; }
    /// Since the last report on this same question (`EarlierScores`); null when there is none.
    public int? Change { get; init; }
    /// This skill over the last reports in this format, oldest first, this one last; fewer than two draw no line.
    public List<int> Trend { get; init; } = [];

    public bool Opens => Quotes.Count > 0 || Moments.Count > 0;

    /// An interview report's rows in rubric order: the change since `earlier`, and the line from `history` up to this report (started at `date`),
    /// with this report's score as its last point. Give it `AppModel.SkillHistory(format, round, before: date)`: the reports before this one, so
    /// an old report's line isn't cut off by newer ones.
    public static List<SkillScoreRow> Rows(Report report, SessionFormat format, DesignRound round, DateTimeOffset date, EarlierScores? earlier,
        List<SkillTrendPoint> history)
    {
        var before = history.Where(p => p.Date < date.AddSeconds(-1)).ToList();
        before = before.Skip(Math.Max(0, before.Count - (SkillTrendPoint.Window - 1))).ToList();
        return report.DimensionsInRubricOrder(format, round).Select(row =>
        {
            var raw = RawEnum.Of(row.Dimension);
            int? change = earlier is not null && earlier.Scores.TryGetValue(raw, out var last) ? row.Score - last : null;
            return new SkillScoreRow
            {
                Id = raw, Name = Format.RubricDimension(row.Dimension), Score = row.Score, Summary = row.Summary, Quotes = row.ShownEvidence,
                NoQuote = report.LacksQuote(row), Change = change,
                Trend = [.. before.Where(p => p.Scores.ContainsKey(row.Dimension)).Select(p => p.Scores[row.Dimension]), row.Score],
            };
        }).ToList();
    }
}

/// The skills as rows: name, a bar of segments (one per point of the scale), "s/N", the change since last time on this question, the line over
/// the last reports in this format, and a chevron that opens the summary and the quotes or moments behind the score. Hovering a row picks the
/// skill out on the radar, through the shared `SkillFocus`.
///
///     new SkillScoreRows(SkillScoreRow.Rows(report, format, round, date, earlier, points), maxScore: 5, focused: focus, jump: Jump)
///
/// `maxScore` is 5, or 4 for a Codebase review. `jump` opens the transcript at a quote's minute.
internal sealed partial class SkillScoreRows
#if !OG_PURE
    : UserControl
#endif
{
    public const double NameWidth = 150, BarWidth = 150, ScoreWidth = 40, ChangeWidth = 46, TrendWidth = 90, Gap = 12;

    /// How many segments a score fills, kept within the bar.
    public static int Filled(int? score, int maxScore) => Math.Min(Math.Max(score ?? 0, 0), maxScore);

    /// "▲ 1", "▼ 2", "—" for no change; null when there was no earlier report.
    public static string? ChangeText(int? change) => change switch
    {
        null => null,
        > 0 => $"▲ {change}",
        < 0 => $"▼ {-change}",
        _ => "—",
    };

    public static string SpokenScore(int score, int maxScore) => $"{score} out of {maxScore}";

    /// A row's id, to scroll the page to it (`RowFor`).
    public static string RowID(string id) => $"skill-row-{id}";

    /// The trend column's heading: "Last 4" for the longest line shown; null when no row has a line.
    public static string? TrendHeading(IReadOnlyList<SkillScoreRow> rows)
    {
        var longest = rows.Count == 0 ? 0 : rows.Max(r => r.Trend.Count);
        return longest >= 2 ? $"Last {longest}" : null;
    }

#if !OG_PURE
    private readonly SkillFocus focused;
    private readonly List<SkillScoreLine> lines = [];
    private string? open;

    public SkillScoreRows(IReadOnlyList<SkillScoreRow> rows, int maxScore = 5, string title = "Your skills", SkillFocus? focused = null, Action<double>? jump = null)
    {
        this.focused = focused ?? new SkillFocus();
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        var column = Ui.Column(0, new SectionLabel(title));
        var header = Header(rows);
        header.Margin = new Thickness(6, 8, 6, 4);
        column.Children.Add(header);
        foreach (var row in rows)
        {
            column.Children.Add(Hairline.Make());
            var line = new SkillScoreLine(row, maxScore, jump ?? (_ => { }));
            var id = row.Id;
            line.Toggle = () =>
            {
                open = open == id ? null : id;
                foreach (var l in lines) l.IsOpen = open == l.Id;
            };
            line.PointerEntered += (_, _) => this.focused.Set(id);
            line.PointerExited += (_, _) => { if (this.focused.Value == id) this.focused.Set(null); };
            lines.Add(line);
            column.Children.Add(line);
        }
        column.Children.Add(Hairline.Make());
        Content = column;
        this.focused.Changed += Sync;
        Unloaded += (_, _) => this.focused.Changed -= Sync;
        Loaded += (_, _) => { this.focused.Changed -= Sync; this.focused.Changed += Sync; Sync(); };
    }

    private void Sync()
    {
        foreach (var line in lines) line.Focused = focused.Value == line.Id;
    }

    /// Opens a row from outside, as a timeline pin's "Show under its score" does.
    public void Open(string id)
    {
        open = id;
        foreach (var l in lines) l.IsOpen = open == l.Id;
    }

    /// The row of a skill, for the page to scroll to.
    public FrameworkElement? RowFor(string id) => lines.FirstOrDefault(l => RowID(l.Id) == id || l.Id == id);

    private static Grid Header(IReadOnlyList<SkillScoreRow> rows)
    {
        var grid = Columns();
        TextBlock Heading(string text, int column, string? help)
        {
            var block = Ui.Text(text, 10.5, Palette.Label3);
            block.MaxLines = 1;
            if (help is not null) block.Help(help);
            Grid.SetColumn(block, column);
            grid.Children.Add(block);
            return block;
        }
        Heading("Score", 2, null);
        Heading(rows.Any(r => r.Change is not null) ? "Change" : "", 3, "Since your last report on this question");
        Heading(TrendHeading(rows) ?? "", 4, "Your last reports in this format");
        return grid;
    }

    /// The row's columns: name, bar, score, change, line, chevron.
    internal static Grid Columns()
    {
        var grid = new Grid { ColumnSpacing = Gap };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(BarWidth) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(ScoreWidth) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(ChangeWidth) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(TrendWidth) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
        return grid;
    }
#endif
}

#if !OG_PURE
/// One row of `SkillScoreRows`.
internal sealed partial class SkillScoreLine : UserControl
{
    private readonly SkillScoreRow row;
    private readonly Border back = new() { CornerRadius = new CornerRadius(8) };
    private readonly StackPanel detail = Ui.Column(10);
    private readonly RotateTransform turn;
    private bool focused, isOpen;

    public Action Toggle { get; set; } = () => { };
    public string Id => row.Id;

    public SkillScoreLine(SkillScoreRow row, int maxScore, Action<double> jump)
    {
        this.row = row;
        IsTabStop = false;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        var grid = SkillScoreRows.Columns();
        grid.Padding = new Thickness(6, 9, 6, 9);
        var name = Ui.Text(row.Name, 13, Palette.Label, FontWeights.SemiBold);
        name.MaxLines = 1;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        name.VerticalAlignment = VerticalAlignment.Center;
        name.Help(row.Name);
        grid.Children.Add(name);
        if (row.Score is { } score)
        {
            var bar = new ScoreSegments(score, maxScore) { VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(bar, 1);
            grid.Children.Add(bar);
            var text = Ui.Text($"{score}/{maxScore}", 12, Palette.Label, FontWeights.SemiBold, mono: true);
            text.VerticalAlignment = VerticalAlignment.Center;
            AutomationProperties.SetName(text, SkillScoreRows.SpokenScore(score, maxScore));
            Grid.SetColumn(text, 2);
            grid.Children.Add(text);
        }
        else
        {
            var none = Ui.Text("Not scored", 11.5, Palette.Label3);
            none.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(none, 1);
            Grid.SetColumnSpan(none, 2);
            grid.Children.Add(none);
        }
        if (SkillScoreRows.ChangeText(row.Change) is { } changeText && row.Change is { } change)
        {
            var moved = Ui.Text(changeText, 12, change > 0 ? Palette.Positive : change < 0 ? Palette.Negative : Palette.Label3,
                change == 0 ? FontWeights.Normal : FontWeights.Bold);
            moved.VerticalAlignment = VerticalAlignment.Center;
            moved.Help("Since your last report on this question");
            AutomationProperties.SetName(moved, change == 0 ? "No change since last time" : change > 0 ? $"Up {change} since last time" : $"Down {-change} since last time");
            Grid.SetColumn(moved, 3);
            grid.Children.Add(moved);
        }
        if (row.Trend.Count >= 2)
        {
            var spark = new Sparkline(row.Trend, maxScore, Sparkline.Style.Row) { Width = 88, Height = 24, HorizontalAlignment = HorizontalAlignment.Left };
            AutomationProperties.SetName(spark, $"Last {row.Trend.Count} reports");
            AutomationProperties.SetFullDescription(spark, string.Join(", ", row.Trend));
            Grid.SetColumn(spark, 4);
            grid.Children.Add(spark);
        }
        var (glyph, rotation) = ReportText.Chevron(9.5, row.Opens || row.Summary.Length > 0 ? Palette.Label3 : new SolidColorBrush(Microsoft.UI.Colors.Transparent));
        turn = rotation;
        glyph.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(glyph, 5);
        grid.Children.Add(glyph);
        var button = new PlainButton { Content = new Border { Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent), Child = grid }, HorizontalContentAlignment = HorizontalAlignment.Stretch };
        button.Click += (_, _) => Toggle();
        AutomationProperties.SetName(button, row.Name);
        AutomationProperties.SetHelpText(button, row.Opens ? "Shows what this score rests on" : "Shows the summary");

        if (row.Summary.Length > 0)
        {
            var summary = ReportText.Wrapped(row.Summary, 12.5, Palette.Label2, lineSpacing: 3, selectable: true);
            summary.MaxWidth = Metrics.ReadingWidth;
            detail.Children.Add(summary);
        }
        if (row.NoQuote) detail.Children.Add(ReportText.Wrapped(Report.NoQuoteLine, 12, Palette.Label3));
        foreach (var quote in row.Quotes) detail.Children.Add(new SkillQuote(quote, jump));
        foreach (var moment in row.Moments) detail.Children.Add(new SkillMomentLine(moment));
        detail.Margin = new Thickness(6, 0, 6, 12);
        back.Child = Ui.Column(8, button, detail);
        Content = back;
        Paint();
    }

    public bool Focused
    {
        get => focused;
        set { if (focused == value) return; focused = value; Paint(); }
    }

    public bool IsOpen
    {
        get => isOpen;
        set { if (isOpen == value) return; isOpen = value; Paint(); }
    }

    private void Paint()
    {
        back.Background = focused ? Palette.Faded(Palette.AccentTint, 0.7) : null;
        turn.Angle = isOpen ? 90 : 0;
        detail.Visibility = isOpen ? Visibility.Visible : Visibility.Collapsed;
    }
}

/// A score as a bar of segments, one per point of the scale: filled in the score's colour, the rest the line colour.
public sealed partial class ScoreSegments : UserControl
{
    public ScoreSegments(int score, int maxScore = 5)
    {
        IsTabStop = false;
        var filled = SkillScoreRows.Filled(score, maxScore);
        var grid = new Grid { ColumnSpacing = 3 };
        for (var index = 0; index < Math.Max(maxScore, 1); index++)
        {
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var segment = new Border { Height = 8, CornerRadius = new CornerRadius(2), Background = index < filled ? Palette.Skill(score, maxScore) : Palette.Line };
            Grid.SetColumn(segment, index);
            grid.Children.Add(segment);
        }
        Content = grid;
        AutomationProperties.SetAccessibilityView(this, Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
    }
}

/// A quote behind a score, its time (which opens the transcript there) and why it matters.
internal sealed partial class SkillQuote : UserControl
{
    public SkillQuote(Report.EvidenceQuote quote, Action<double> jump)
    {
        IsTabStop = false;
        Content = new QuoteLine(quote, jump);
    }
}

/// A work log moment behind a score, with its pin's number.
internal sealed partial class SkillMomentLine : UserControl
{
    public SkillMomentLine(SkillMoment moment)
    {
        IsTabStop = false;
        var column = Ui.Column(2);
        if (moment.Caption.Length > 0) column.Children.Add(Ui.Text(moment.Caption, 12, Palette.Label3));
        column.Children.Add(ReportText.Wrapped(moment.Text, 13, Palette.Label, selectable: true));
        column.MaxWidth = Metrics.ReadingWidth;
        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        if (moment.Number is { } number)
        {
            var badge = new Border
            {
                Width = 18, Height = 18, CornerRadius = new CornerRadius(9), Background = Palette.AccentTint, VerticalAlignment = VerticalAlignment.Top,
                Child = new TextBlock
                {
                    Text = $"{number}", FontSize = 10.5, FontWeight = FontWeights.Bold, Foreground = Palette.AccentText,
                    HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
                },
            };
            row.Children.Add(badge);
        }
        Grid.SetColumn(column, 1);
        row.Children.Add(column);
        Content = row;
    }
}
#endif
