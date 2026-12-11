using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// One past report's scores.
public sealed record SkillTrendPoint
{
    public DateTimeOffset Date { get; set; }
    public Dictionary<RubricDimension, int> Scores { get; set; }

    /// Fewer reports than this show no trend: two points are a coincidence.
    public const int MinimumReports = 3;
    /// The most reports a trend looks back over.
    public const int Window = 12;

    /// The ids of the last `window` interview reports in this format started before `before` (any time when null), newest first.
    public static List<string> ReportIDs(SessionFormat format, DesignRound round, DateTimeOffset? before, int window, IEnumerable<SessionHistoryEntry> history) =>
        history
            .Where(e => e.Overall is not null && !e.IsLearn && !e.IsPractice && e.Problem.SessionFormat == format && e.Problem.DesignRound == round
                && (before is not { } date || e.Date < date))
            .OrderByDescending(e => e.Date)
            .Take(window).Select(e => e.Id).ToList();

    /// Where a score sits up a sparkline, 0 (the bottom, a 1) to 1 (the top, `maxScore`), kept within it.
    public static double Height(int value, int maxScore) => maxScore <= 1 ? 0 : Math.Clamp((value - 1) / (double)(maxScore - 1), 0, 1);

    public SkillTrendPoint(DateTimeOffset date, Dictionary<RubricDimension, int> scores)
    {
        Date = date;
        Scores = scores;
    }
}

/// The scores of the last attempt at the same question before this one, for the radar's dashed outline.
public sealed record EarlierScores
{
    public DateTimeOffset Date { get; set; }
    /// By skill id: a rubric dimension's or a Codebase dimension's raw value.
    public Dictionary<string, int> Scores { get; set; }
    /// That report's verdict, for the verdict scale's dashed step; null for a Codebase report with none.
    public Report.HireSignal? Overall { get; set; }

    public EarlierScores(DateTimeOffset date, Dictionary<string, int> scores, Report.HireSignal? overall = null)
    {
        Date = date;
        Scores = scores;
        Overall = overall;
    }

    public bool Same(EarlierScores? other) =>
        other is not null && Date == other.Date && Overall == other.Overall && Scores.Count == other.Scores.Count
        && Scores.All(p => other.Scores.TryGetValue(p.Key, out var v) && v == p.Value);

    public static EarlierScores? Interview(string sessionID, DateTimeOffset date, string problemID, List<SessionHistoryEntry> history, SessionStore store)
    {
        var candidates = history
            .Where(e => e.Id != sessionID && e.Problem.Id == problemID && e.Overall is not null && !e.IsLearn && !e.IsPractice && e.Date < date)
            .OrderByDescending(e => e.Date).ToList();
        foreach (var entry in candidates)
        {
            Report? report;
            try { report = store.Load(entry.Id).Report; } catch { report = null; }
            if (report is null) continue;
            var scores = new Dictionary<string, int>();
            foreach (var d in report.Dimensions) scores.TryAdd(RawEnum.Of(d.Dimension), d.Score);
            return new EarlierScores(entry.Date, scores, report.Overall);
        }
        return null;
    }

    public static EarlierScores? Codebase(string sessionID, bool interview, List<SessionHistoryEntry> history)
    {
        if (history.FirstOrDefault(e => e.Id == sessionID) is not { } current) return null;
        var scale = ReadCodebaseReport(current.Directory)?.MaxScore;
        var candidates = history
            .Where(e => e.Id != sessionID && e.Problem.Id == current.Problem.Id && e.Record.CodebaseFormat is not null && e.Date < current.Date
                && (e.Practice?.CodebaseInterview == true) == interview && e.Record.CodebaseFormat == current.Record.CodebaseFormat)
            .OrderByDescending(e => e.Date).ToList();
        foreach (var entry in candidates)
        {
            if (ReadCodebaseReport(entry.Directory) is not { } report || (scale is not null && report.MaxScore != scale)) continue;
            var scores = new Dictionary<string, int>();
            foreach (var d in report.Dimensions)
            {
                if (d.Score is { } score) scores.TryAdd(RawEnum.Of(d.Dimension), score);
            }
            if (scores.Count == 0) continue;
            return new EarlierScores(entry.Date, scores, report.Overall);
        }
        return null;
    }

    public static List<EarlierScores> CodebaseHistory(bool interview, CodebaseFormat format, int scale, List<SessionHistoryEntry> history,
        DateTimeOffset? before = null, int window = SkillTrendPoint.Window)
    {
        var points = new List<EarlierScores>();
        foreach (var entry in history.OrderByDescending(e => e.Date))
        {
            if (entry.Record.CodebaseFormat != format || (entry.Practice?.CodebaseInterview == true) != interview) continue;
            if (before is { } date && entry.Date >= date) continue;
            if (points.Count >= window) break;
            if (ReadCodebaseReport(entry.Directory) is not { } report || report.MaxScore != scale) continue;
            var scores = new Dictionary<string, int>();
            foreach (var d in report.Dimensions)
            {
                if (d.Score is { } score) scores.TryAdd(RawEnum.Of(d.Dimension), score);
            }
            if (scores.Count == 0) continue;
            points.Add(new EarlierScores(entry.Date, scores, report.Overall));
        }
        points.Reverse();
        return points;
    }

    private static CodebaseReport? ReadCodebaseReport(string directory)
    {
        try
        {
            var path = System.IO.Path.Combine(directory, "codebase-report.json");
            return System.Text.Json.JsonSerializer.Deserialize(File.ReadAllBytes(path), CoreJson.Default.CodebaseReport);
        }
        catch
        {
            return null;
        }
    }
}

public sealed partial class AppModel
{
    public async Task<List<SkillTrendPoint>> SkillHistory(SessionFormat format, DesignRound round = DesignRound.Hld, DateTimeOffset? before = null,
        int window = SkillTrendPoint.Window)
    {
        var store = Store;
        return await Task.Run(() =>
        {
            var ids = SkillTrendPoint.ReportIDs(format, round, before, window, store.History());
            var points = new List<SkillTrendPoint>();
            foreach (var id in ids)
            {
                SavedSession saved;
                try { saved = store.Load(id); } catch { continue; }
                if (saved.Report is not { } report) continue;
                var scores = new Dictionary<RubricDimension, int>();
                foreach (var d in report.Dimensions) scores.TryAdd(d.Dimension, d.Score);
                points.Add(new SkillTrendPoint(saved.Entry.Date, scores));
            }
            return points.OrderBy(p => p.Date).ToList();
        });
    }

    public async Task<EarlierScores?> EarlierInterviewScores(string sessionID, DateTimeOffset date, string problemID)
    {
        var history = History;
        var store = Store;
        return await Task.Run(() => EarlierScores.Interview(sessionID, date, problemID, history, store));
    }

    public async Task<List<EarlierScores>> CodebaseSkillHistory(bool interview, CodebaseFormat format, int scale, DateTimeOffset? before = null,
        int window = SkillTrendPoint.Window)
    {
        var history = History;
        return await Task.Run(() => EarlierScores.CodebaseHistory(interview, format, scale, history, before, window));
    }

    public async Task<EarlierScores?> EarlierCodebaseScores(string sessionID, bool interview)
    {
        var history = History;
        return await Task.Run(() => EarlierScores.Codebase(sessionID, interview, history));
    }
}

/// Each skill over the person's past reports, once there are enough of them to mean something.
public sealed class SkillTrends : UserControl
{
    /// The cards row by row: three at most and never one alone, so every row reaches the column's right edge.
    public static List<List<T>> Rows<T>(List<T> cards)
    {
        var rows = new List<List<T>>();
        var rest = cards.ToList();
        while (rest.Count > 0)
        {
            var size = rest.Count == 4 || rest.Count == 2 ? 2 : Math.Min(rest.Count, 3);
            rows.Add(rest.GetRange(0, size));
            rest.RemoveRange(0, size);
        }
        return rows;
    }

    private readonly Func<Task<List<SkillTrendPoint>>>? load;
    private readonly SessionFormat format;
    private readonly DesignRound round;
    private List<SkillTrendPoint> points = [];
    private bool loaded;

    private const double Gap = 14;

    public SkillTrends(Func<Task<List<SkillTrendPoint>>>? load, SessionFormat format, DesignRound round = DesignRound.Hld)
    {
        this.load = load;
        this.format = format;
        this.round = round;
        Focusable = false;
        AttachedToVisualTree += async (_, _) =>
        {
            if (loaded || this.load is null) return;
            loaded = true;
            try { points = await this.load(); } catch { points = []; }
            Rebuild();
        };
    }

    private List<(RubricDimension Dimension, List<int> Values)> Cards()
    {
        var cards = new List<(RubricDimension, List<int>)>();
        foreach (var dimension in RubricDimension.Dimensions(format, round))
        {
            var values = points.Where(p => p.Scores.ContainsKey(dimension)).Select(p => p.Scores[dimension]).ToList();
            if (values.Count >= 2) cards.Add((dimension, values));
        }
        return cards;
    }

    private void Rebuild()
    {
        if (points.Count < SkillTrendPoint.MinimumReports) { Content = null; return; }
        var heading = Ui.Row(12, new SectionLabel("Over time"), Ui.Text($"Your last {points.Count} reports", 12.5, Palette.Label2));
        foreach (var child in heading.Children) child.VerticalAlignment = VerticalAlignment.Center;
        var rows = new StackPanel { Spacing = Gap };
        foreach (var row in Rows(Cards()))
        {
            var grid = new Grid { ColumnSpacing = Gap };
            for (var i = 0; i < row.Count; i++)
            {
                grid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
                var card = new TrendCard(row[i].Dimension, row[i].Values);
                Grid.SetColumn(card, i);
                grid.Children.Add(card);
            }
            rows.Children.Add(grid);
        }
        Content = new StackPanel { Spacing = 12, Margin = new Thickness(0, 40, 0, 0), Children = { heading, rows } };
    }
}

/// One skill's line over past reports, in a card: its name, how far it moved from first to last, and the line.
internal sealed class TrendCard : UserControl
{
    public TrendCard(RubricDimension dimension, List<int> values, int maxScore = 5) : this(Format.RubricDimension(dimension), values, maxScore) { }

    public TrendCard(string title, List<int> values, int maxScore = 5)
    {
        var change = values[^1] - values[0];
        var name = Ui.Text(title, 12.5, Palette.Label, FontWeight.SemiBold);
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        name.MaxLines = 1;
        var delta = Ui.Text(change == 0 ? "steady" : change > 0 ? $"up {change}" : $"down {-change}", 11.5,
            change == 0 ? Palette.Label3 : change > 0 ? Palette.Positive : Palette.Negative, FontWeight.Medium);
        delta.HorizontalAlignment = HorizontalAlignment.Right;
        var header = new Grid { ColumnSpacing = 6 };
        header.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        header.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        header.Children.Add(name);
        Grid.SetColumn(delta, 1);
        header.Children.Add(delta);
        var spark = new Sparkline(values, maxScore) { Height = 38 };
        Content = new Border
        {
            Child = new StackPanel { Spacing = 8, Children = { header, spark } },
            Padding = new Thickness(12),
            Background = Palette.Raised,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10),
        };
        Focusable = false;
        HorizontalAlignment = HorizontalAlignment.Stretch;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        AutomationProperties.SetName(this, title);
        AutomationProperties.SetHelpText(this, string.Join(", ", values));
    }
}

/// Scores 1 to `maxScore` as a line, the last one marked.
internal sealed class Sparkline : Canvas
{
    public enum Style { Card, Row }

    private readonly List<int> values;
    private readonly int maxScore;
    private readonly Style style;
    private readonly Polyline line = new() { StrokeThickness = 2, StrokeJoin = PenLineJoin.Round, StrokeLineCap = PenLineCap.Round };
    private readonly Polygon area = new();
    private readonly Ellipse dot = new() { Width = 7, Height = 7, Fill = Palette.Panel, StrokeThickness = 2 };
    private readonly LinearGradientBrush areaBrush = new()
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
        GradientStops = new GradientStops { new GradientStop(Colors.Transparent, 0), new GradientStop(Colors.Transparent, 1) },
    };
    private readonly LinearGradientBrush lineBrush = new()
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
        GradientStops = new GradientStops { new GradientStop(Colors.Transparent, 0), new GradientStop(Colors.Transparent, 1) },
    };

    public Sparkline(List<int> values, int maxScore = 5, Style style = Style.Card)
    {
        this.values = values;
        this.maxScore = maxScore;
        this.style = style;
        area.Fill = areaBrush;
        line.Stroke = lineBrush;
        dot.Stroke = Palette.AccentStroke;
        if (style == Style.Row)
        {
            line.StrokeThickness = 1.6;
            dot.Width = dot.Height = 5.2;
            dot.StrokeThickness = 0;
            area.IsVisible = false;
        }
        Children.Add(area);
        Children.Add(line);
        Children.Add(dot);
        HorizontalAlignment = HorizontalAlignment.Stretch;
        Paint();
        SizeChanged += (_, _) => Draw();
        AttachedToVisualTree += (_, _) => { Palette.Changed -= Paint; Palette.Changed += Paint; Paint(); Draw(); };
        DetachedFromVisualTree += (_, _) => Palette.Changed -= Paint;
    }

    private void Paint()
    {
        var accent = Palette.AccentColor.Color;
        areaBrush.GradientStops[0].Color = Palette.WithAlpha(accent, 0.22);
        areaBrush.GradientStops[1].Color = Palette.WithAlpha(accent, 0);
        lineBrush.GradientStops[0].Color = accent;
        lineBrush.GradientStops[1].Color = style == Style.Row ? accent : Palette.Accent2.Color;
        if (style == Style.Row) dot.Fill = Palette.AccentColor;
    }

    private void Draw()
    {
        double width = Bounds.Width, height = Bounds.Height;
        if (width <= 0 || height <= 0 || values.Count == 0) return;
        var inset = style == Style.Row ? 3.0 : 5.0;
        Point At(int index) => new(
            inset + (width - 2 * inset) * index / Math.Max(values.Count - 1, 1),
            height - inset - (height - 2 * inset) * SkillTrendPoint.Height(values[index], maxScore));
        var pts = new List<Point>(values.Count);
        for (var i = 0; i < values.Count; i++) pts.Add(At(i));
        line.Points = pts;
        var shape = new List<Point>(values.Count + 2);
        shape.AddRange(pts);
        shape.Add(new Point(pts[^1].X, height));
        shape.Add(new Point(pts[0].X, height));
        area.Points = shape;
        var last = pts[^1];
        SetLeft(dot, last.X - dot.Width / 2);
        SetTop(dot, last.Y - dot.Height / 2);
    }
}
