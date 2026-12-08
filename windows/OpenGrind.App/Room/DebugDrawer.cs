using System.ComponentModel;
using System.Globalization;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Shapes;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// What a real interviewer's screen would never show (Ctrl+Shift+D): the thinker's notebook and playbook, per-turn latency, what the ears made
/// of the room, and token usage and cost so far.
public sealed partial class DebugDrawer : UserControl
{
    private readonly InterviewModel model;
    private Tab tab;
    private readonly ContentPresenter page = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, Padding = new Thickness(20, 10, 20, 10) };
    /// What the open tab was last drawn from, so a snapshot that changed nothing it shows draws nothing.
    private object?[]? drawnFrom;
    private bool observing;

    public DebugDrawer(InterviewModel model)
    {
        this.model = model;
        // The snapshot tour opens it on Hearing when it previews what the ears heard.
        tab = model.IsDemo && model.PreviewHearing is not null ? Tab.Hearing : Tab.Notebook;
        var tabs = ChoiceTrack.Make(Enum.GetValues<Tab>(), tab, t => { tab = t; Draw(); }, t => t.ToString(), compact: true);
        tabs.HorizontalAlignment = HorizontalAlignment.Left;
        var label = new SectionLabel("Debug drawer · not part of the interview") { VerticalAlignment = VerticalAlignment.Center };
        var key = new KeyHint(KeyHint.Windows("⇧⌘D")) { VerticalAlignment = VerticalAlignment.Center };
        var bar = new Grid { ColumnSpacing = 12, Padding = new Thickness(20, 8, 20, 8) };
        bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        bar.Children.Add(tabs);
        Grid.SetColumn(label, 2);
        bar.Children.Add(label);
        Grid.SetColumn(key, 3);
        bar.Children.Add(key);
        var scroller = new ScrollViewer
        {
            Content = page, HorizontalScrollMode = ScrollMode.Disabled, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto, IsTabStop = false,
        };
        var grid = new Grid { Background = Palette.Sunken };
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.Children.Add(bar);
        Grid.SetRow(scroller, 1);
        grid.Children.Add(scroller);
        Content = grid;
        IsTabStop = false;
        Draw();
        Observe(true);
        Loaded += (_, _) => { Observe(true); Draw(); };
        Unloaded += (_, _) => Observe(false);
    }

    /// The tabs, in the Mac's order; each one's name is its title.
    public enum Tab { Notebook, Playbook, Latency, Hearing, Usage }

    private void Observe(bool on)
    {
        if (on == observing) return;
        observing = on;
        if (on) model.PropertyChanged += Changed; else model.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e) => Draw(onlyIfChanged: true);

    private void Draw(bool onlyIfChanged = false)
    {
        var snapshot = model.Snapshot;
        object?[] from = tab switch
        {
            Tab.Notebook => [tab, snapshot.Notebook, snapshot.HintLevelGiven],
            Tab.Playbook => [tab, snapshot.Notebook],
            Tab.Latency => [tab, snapshot.LatestLatency, model.LatencySummary],
            Tab.Hearing => [tab, model.RoomMeasurement, model.DroppedFragments.Count, model.UsesMicrophone],
            _ => [tab, model.CostSummary, model.RunsOnPlan],
        };
        if (onlyIfChanged && drawnFrom is { } drawn && drawn.SequenceEqual(from)) return;
        drawnFrom = from;
        page.Content = tab switch
        {
            Tab.Notebook => new NotebookView(snapshot.Notebook, snapshot.HintLevelGiven),
            Tab.Playbook => new PlaybookView(snapshot.Notebook?.Playbook ?? []),
            Tab.Latency => new LatencyView(snapshot.LatestLatency, model.LatencySummary),
            Tab.Hearing => new HearingView(model.RoomMeasurement, model.DroppedFragments, model.UsesMicrophone),
            _ => new UsageView(model.CostSummary, model.RunsOnPlan),
        };
    }
}

/// The drawer's type: the Mac's `.font(.ui(12.5))` with its primary, secondary and tertiary colours, `.headline` and `.caption`.
internal static class DrawerText
{
    public static TextBlock Primary(string text) => Wrapped(Ui.Text(text, 12.5, Palette.Label));
    public static TextBlock Secondary(string text) => Wrapped(Ui.Text(text, 12.5, Palette.Label2));
    public static TextBlock Headline(string text) => Wrapped(Ui.Text(text, 13, Palette.Label, FontWeights.Bold));
    public static TextBlock Caption(string text, bool tertiary = false) => Wrapped(Ui.Text(text, 10, tertiary ? Palette.Label3 : Palette.Label2));

    /// `.monospacedDigit()`.
    public static TextBlock Digits(TextBlock block)
    {
        Typography.SetNumeralAlignment(block, FontNumeralAlignment.Tabular);
        return block;
    }

    private static TextBlock Wrapped(TextBlock block)
    {
        block.TextWrapping = TextWrapping.Wrap;
        block.IsTextSelectionEnabled = true;
        return block;
    }

    public static void Place(Grid grid, FrameworkElement element, int row, int column)
    {
        Grid.SetRow(element, row);
        Grid.SetColumn(element, column);
        grid.Children.Add(element);
    }

    /// A two-column grid of labels and values, as the Mac's `Grid(alignment: .topLeading, horizontalSpacing: 14, verticalSpacing: 6)`.
    public static Grid Pairs(IEnumerable<(FrameworkElement Label, FrameworkElement Value)> rows)
    {
        var grid = new Grid { ColumnSpacing = 14, RowSpacing = 6 };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var row = 0;
        foreach (var (label, value) in rows)
        {
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Place(grid, label, row, 0);
            Place(grid, value, row, 1);
            row++;
        }
        return grid;
    }
}

internal sealed partial class NotebookView : UserControl
{
    public NotebookView(Notebook? notebook, int hintLevel)
    {
        IsTabStop = false;
        if (notebook is null)
        {
            Content = DrawerText.Secondary("The thinker hasn't run yet. It runs in the background after each turn.");
            return;
        }
        var hint = $"given level {hintLevel}"
            + (notebook.Hint.Due ? $"; due: level {notebook.Hint.NextLevel?.ToString(CultureInfo.InvariantCulture) ?? "?"} “{notebook.Hint.Wording ?? ""}”" : "");
        Content = DrawerText.Pairs([
            Row("Summary", notebook.Summary),
            Row("Understanding", $"{RawEnum.Of(notebook.Understanding.Level)}: {notebook.Understanding.Evidence}"),
            Row("Approach", Approach(notebook.Approach)),
            Row("Code", CodeReview(notebook.CodeReview)),
            (DrawerText.Secondary("Flags"), new FlagsView(notebook.Flags)),
            Row("Cut-in", notebook.CutIn.Should
                ? $"{RawEnum.Of(notebook.CutIn.Reason)} ({Percent(notebook.CutIn.Confidence)}): {notebook.CutIn.Line ?? ""}"
                : "no"),
            Row("Hint", hint),
            Row("Phase", notebook.PhaseAdvice.MoveTo is { } phase ? $"move to {phase.DisplayName}: {notebook.PhaseAdvice.Reason}" : $"stay ({notebook.PhaseAdvice.Reason})"),
        ]);
    }

    private static (FrameworkElement, FrameworkElement) Row(string label, string value) =>
        (DrawerText.Secondary(label), DrawerText.Primary(value.Length == 0 ? "n/a" : value));

    private static string Approach(Notebook.ApproachAssessment a)
    {
        List<string> parts = [$"{a.Current} ({RawEnum.Of(a.Correctness)})"];
        if (a.Description.Length > 0) parts.Add(a.Description);
        if (a.TimeComplexity is { } time) parts.Add($"time {time}");
        if (a.SpaceComplexity is { } space) parts.Add($"space {space}");
        if (a.Concerns.Count > 0) parts.Add("concerns: " + string.Join("; ", a.Concerns));
        return string.Join(" · ", parts);
    }

    private static string CodeReview(Notebook.CodeReviewType review)
    {
        List<string> parts = [RawEnum.Of(review.Status)];
        parts.AddRange(review.Bugs.Select(bug =>
            $"{RawEnum.Of(bug.Severity)} bug{(bug.Line is { } line ? $" on line {line}" : "")}: {bug.Description}"));
        if (review.MissingEdgeCases.Count > 0) parts.Add("missing: " + string.Join(", ", review.MissingEdgeCases));
        return string.Join(" · ", parts);
    }

    private static string Percent(double value) => $"{(int)Math.Round(value * 100, MidpointRounding.AwayFromZero)}%";
}

internal sealed partial class FlagsView : UserControl
{
    public FlagsView(Notebook.FlagsType flags)
    {
        Content = Ui.Row(12,
            Flag("misunderstanding", flags.Misunderstanding),
            Flag("wrong approach", flags.WrongApproach),
            Flag("stuck", flags.Stuck),
            Flag("rambling", flags.Rambling),
            Flag("off track", flags.OffTrack));
        IsTabStop = false;
    }

    private static StackPanel Flag(string name, double value)
    {
        var label = Ui.Text(name, 10, Palette.Label2);
        label.MaxLines = 1;
        var track = new Grid { Width = 80, Height = 4 };
        track.Children.Add(new Rectangle { RadiusX = 2, RadiusY = 2, Fill = Palette.FillStrong });
        track.Children.Add(new Rectangle
        {
            RadiusX = 2, RadiusY = 2, HorizontalAlignment = HorizontalAlignment.Left, Width = 80 * Math.Min(Math.Max(value, 0), 1),
            Fill = value >= 0.7 ? Palette.Negative : value >= 0.4 ? Palette.Warning : Palette.Label2,
        });
        track.Margin = new Thickness(0, 3, 0, 0);
        return Ui.Column(2, label, track);
    }
}

internal sealed partial class PlaybookView : UserControl
{
    public PlaybookView(List<Notebook.PlaybookLine> lines)
    {
        IsTabStop = false;
        Content = lines.Count == 0
            ? DrawerText.Secondary("No playbook yet.")
            : DrawerText.Pairs(lines.Select(line => ((FrameworkElement)DrawerText.Secondary($"If {line.Condition}"), (FrameworkElement)DrawerText.Primary($"“{line.Say}”"))));
    }
}

/// The latest reply's stages as a waterfall, and the medians so far.
internal sealed partial class LatencyView : UserControl
{
    public LatencyView(TurnLatency? latest, LatencySummary summary)
    {
        var column = Ui.Column(12);
        if (latest is not null)
        {
            var bars = LatencyBar.Bars(latest);
            var total = Math.Max(bars.Count > 0 ? bars[^1].Start + bars[^1].Duration : 0, 0.001);
            column.Children.Add(DrawerText.Headline(
                $"Latest turn ({latest.Trigger}{(latest.Speculative ? ", speculative" : "")}): {(latest.Total is { } t ? Format.Latency(t) : "not measured")}"));
            foreach (var bar in bars)
            {
                var name = DrawerText.Secondary(bar.Name);
                name.Width = 110;
                name.TextAlignment = TextAlignment.Right;
                name.TextWrapping = TextWrapping.NoWrap;
                var lane = new Grid { Height = 12 };
                var fill = new Rectangle { Height = 10, RadiusX = 2, RadiusY = 2, Fill = Palette.BrandGradient, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
                lane.Children.Add(fill);
                lane.SizeChanged += (_, e) =>
                {
                    var width = e.NewSize.Width;
                    fill.Width = Math.Max(2, width * bar.Duration / total);
                    fill.Margin = new Thickness(width * bar.Start / total, 0, 0, 0);
                };
                var time = DrawerText.Digits(DrawerText.Caption(Format.Latency(bar.Duration)));
                time.Width = 64;
                time.TextAlignment = TextAlignment.Right;
                var row = new Grid { ColumnSpacing = 8 };
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                name.VerticalAlignment = VerticalAlignment.Center;
                lane.VerticalAlignment = VerticalAlignment.Center;
                time.VerticalAlignment = VerticalAlignment.Center;
                DrawerText.Place(row, name, 0, 0);
                DrawerText.Place(row, lane, 0, 1);
                DrawerText.Place(row, time, 0, 2);
                column.Children.Add(row);
            }
        }
        else
        {
            column.Children.Add(DrawerText.Secondary("No reply has been timed yet."));
        }
        column.Children.Add(Hairline.Make());
        column.Children.Add(Ui.Row(18,
            Stat("Replies timed", summary.MeasuredTurns.ToString(CultureInfo.InvariantCulture)),
            Stat("Median", summary.MedianTotal is { } median ? Format.Latency(median) : "n/a"),
            Stat("p90", summary.P90Total is { } p90 ? Format.Latency(p90) : "n/a"),
            Stat("Worst", summary.WorstTotal is { } worst ? Format.Latency(worst) : "n/a"),
            Stat("To first token", summary.MedianTimeToFirstToken is { } first ? Format.Latency(first) : "n/a"),
            Stat("Network baseline", summary.ConnectionRoundTrip is { } trip ? Format.Latency(trip) : "n/a")));
        Content = column;
        IsTabStop = false;
    }

    private static StackPanel Stat(string label, string value) =>
        Ui.Column(2, DrawerText.Caption(label), DrawerText.Digits(DrawerText.Primary(value)));
}

public sealed partial class UsageView : UserControl
{
    /// On the plan no amount is shown, of money or of tokens, not even a zero: the plan's use is a percentage and nothing else.
    public UsageView(CostSummary cost, bool onPlan = false)
    {
        string[] headings = onPlan ? ["Purpose", "Calls"] : ["Purpose", "Calls", "Input", "Cache read", "Cache write", "Output", "Cost"];
        var grid = new Grid { ColumnSpacing = 16, RowSpacing = 4, HorizontalAlignment = HorizontalAlignment.Left };
        foreach (var _ in headings) grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        for (var i = 0; i < headings.Length; i++) DrawerText.Place(grid, DrawerText.Caption(headings[i]), 0, i);
        var row = 1;
        foreach (var line in cost.Lines)
        {
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            List<FrameworkElement> cells = [DrawerText.Primary(RawEnum.Of(line.Purpose)), DrawerText.Digits(DrawerText.Primary(line.Calls.ToString(CultureInfo.InvariantCulture)))];
            if (!onPlan)
            {
                cells.Add(DrawerText.Digits(DrawerText.Primary(Format.Tokens(line.Usage.InputTokens))));
                cells.Add(DrawerText.Digits(DrawerText.Primary(Format.Tokens(line.Usage.CacheReadTokens))));
                cells.Add(DrawerText.Digits(DrawerText.Primary(Format.Tokens(line.Usage.CacheWriteTokens))));
                cells.Add(DrawerText.Digits(DrawerText.Primary(Format.Tokens(line.Usage.OutputTokens))));
                cells.Add(DrawerText.Digits(DrawerText.Primary(Format.Cost(line.CostUSD))));
            }
            for (var i = 0; i < cells.Count; i++) DrawerText.Place(grid, cells[i], row, i);
            row++;
        }
        var column = Ui.Column(8, grid);
        if (onPlan)
        {
            column.Children.Add(DrawerText.Caption("This session runs on your plan."));
        }
        else
        {
            column.Children.Add(DrawerText.Headline($"Total {Format.Cost(cost.TotalUSD)}"));
            if (cost.UnpricedModels.Count > 0)
                column.Children.Add(DrawerText.Caption($"Not priced (counted as free): {string.Join(", ", cost.UnpricedModels)}"));
            column.Children.Add(DrawerText.Caption(CostSummary.Caveat, tertiary: true));
        }
        Content = column;
        IsTabStop = false;
    }
}
