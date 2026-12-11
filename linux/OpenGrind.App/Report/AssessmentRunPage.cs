using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Session;

namespace OpenGrind.App;

/// An online assessment's own page: both parts together, opened from its row's title in History ("run-<uuid>" in `HistoryPath`).
public sealed class AssessmentRunPage : UserControl
{
    private readonly AppModel app;
    private readonly StackPanel page = new();
    private readonly Guid runID;
    private AssessmentRunData? data;
    private bool? narrow;
    private bool loading;

    public AssessmentRunPage(AppModel app, Guid runID)
    {
        this.app = app;
        this.runID = runID;
        Focusable = false;
        var parts = app.History.Where(e => e.Record.Run?.Id == runID).OrderBy(e => e.Record.Run?.Part ?? 0).ToList();
        page.Margin = new Thickness(Metrics.PageMargin, 28, Metrics.PageMargin, 56);
        page.Children.Add(new ReportHeader(PageKind.Assessment, AssessmentRunData.Title, parts.FirstOrDefault()?.Date));
        page.Children.Add(new LoadingSkeleton(LoadingSkeleton.ShapeType.Page) { Margin = new Thickness(0, 24, 0, 0) });
        var again = new OpenGrindButton(OpenGrindButton.Label(PageKind.Assessment.Symbol, "Take another assessment", OpenGrindButton.Kind.Primary), OpenGrindButton.Kind.Primary)
        {
            IsEnabled = app.CanStartAssessmentRun(),
        };
        again.Click += (_, _) => app.StartAssessmentRun();
        again.Help("A new run: a coding question, then an app task");
        Content = Frame(app, page, [again]);
        page.SizeChanged += (_, e) =>
        {
            var now = e.NewSize.Width < 720;
            if (narrow == now) return;
            narrow = now;
            Build();
        };
        TryLoad();
        AttachedToVisualTree += (_, _) => { app.PropertyChanged -= Changed; app.PropertyChanged += Changed; TryLoad(); };
        DetachedFromVisualTree += (_, _) => app.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.HistoryRead) or nameof(AppModel.History)) TryLoad();
    }

    private void TryLoad()
    {
        if (loading || data is not null) return;
        var parts = app.History.Where(e => e.Record.Run?.Id == runID).OrderBy(e => e.Record.Run?.Part ?? 0).ToList();
        if (!app.HistoryRead || parts.Count == 0) return;
        loading = true;
        _ = Load(parts);
    }

    private async Task Load(List<SessionHistoryEntry> parts)
    {
        try
        {
            var part1 = parts.FirstOrDefault(e => e.Record.Run?.Part == 1);
            var part2 = parts.FirstOrDefault(e => e.Record.Run?.Part == 2);
            data = await Task.Run(() =>
            {
                var directory = part2 is null ? null : new SessionDirectory(part2.Directory);
                return AssessmentRunData.Make(part1, part2, directory?.ReadCodebase(), directory?.ReadCodebaseReport() is not null);
            });
            Build();
        }
        catch (Exception ex)
        {
            Log.Error($"Loading assessment run failed: {ex.Message}");
        }
    }

    private void Build()
    {
        if (data is not { } run) return;
        page.Children.Clear();
        page.Children.Add(new ReportHeader(PageKind.Assessment, AssessmentRunData.Title, run.Date, difficulty: run.Difficulty, facts: run.Facts));
        var headline = ReportText.Display(run.Headline, 34, Palette.Label);
        var sentence = Ui.Text(run.Line, 16, Palette.Label2);
        sentence.TextWrapping = TextWrapping.Wrap;
        var top = narrow == true ? (Panel)Ui.Column(6, headline, sentence) : Ui.Row(14, headline, sentence);
        if (top is StackPanel { Orientation: Orientation.Horizontal }) sentence.VerticalAlignment = VerticalAlignment.Bottom;
        top.Margin = new Thickness(0, 20, 0, 0);
        page.Children.Add(top);
        Panel cards = narrow == true ? Ui.Column(14) : new EqualColumns(2, 14);
        foreach (var part in run.Parts) cards.Children.Add(PartCard(part));
        cards.Margin = new Thickness(0, 16, 0, 0);
        page.Children.Add(cards);
        var timeline = Ui.Column(10, new SectionLabel("How the run went"), new RunTimeline(run));
        timeline.Margin = new Thickness(0, 26, 0, 0);
        page.Children.Add(timeline);
        var missed = Ui.Column(12, new SectionLabel("What didn't pass"));
        foreach (var part in run.Parts)
        {
            var block = Ui.Column(4, Ui.Text($"Part {part.Number} · {part.Kind}", 13, Palette.Label, FontWeight.SemiBold));
            if (part.Missed.Count == 0)
            {
                block.Children.Add(Ui.Row(6, Ui.Image("checkmark.circle.fill", 13, Palette.Positive), Ui.Text("Every test passed.", 13, Palette.Positive)));
            }
            foreach (var line in part.Missed)
            {
                var text = Ui.Text(line, 13, Palette.Label2);
                text.TextWrapping = TextWrapping.Wrap;
                block.Children.Add(text);
            }
            missed.Children.Add(block);
        }
        missed.MaxWidth = Metrics.ReadingWidth;
        missed.HorizontalAlignment = HorizontalAlignment.Left;
        missed.Margin = new Thickness(0, 26, 0, 0);
        page.Children.Add(missed);
    }

    private Control PartCard(AssessmentRunData.Part part)
    {
        var heading = new Grid();
        heading.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        heading.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        heading.Children.Add(new SectionLabel($"Part {part.Number} · {part.Kind}") { VerticalAlignment = VerticalAlignment.Center });
        if (part.Id is { } id)
        {
            var open = new OpenGrindButton(Ui.Row(4, Ui.Text("Open", 13, Palette.Label), Ui.Image("chevron.right", 10, Palette.Label2)), OpenGrindButton.Kind.Secondary);
            open.Click += (_, _) => app.OpenReport(id);
            open.Help("This part's own page");
            Grid.SetColumn(open, 1);
            heading.Children.Add(open);
        }
        var title = Ui.Text(part.Title, 16, part.Started ? Palette.Label : Palette.Label3, FontWeight.Bold);
        title.TextWrapping = TextWrapping.Wrap;
        title.MaxLines = 2;
        title.Margin = new Thickness(0, 4, 0, 0);
        var tests = part.Tests;
        var figures = new EqualColumns(2, 16) { Margin = new Thickness(0, 10, 0, 0) };
        figures.Children.Add(Figure("Tests at Submit", tests is null ? "None" : $"{tests.Passed}/{tests.Total}", null,
            tests is null ? null : tests.Passed == tests.Total && tests.Total > 0 ? Palette.Positive : Palette.Warning,
            tests is null ? null : tests.Total > 0 ? tests.Passed / (double)tests.Total : 0, Palette.Positive, tests is null ? Palette.Line : Palette.NegativeFill));
        figures.Children.Add(Figure("Time used", part.MinutesUsed?.ToString() ?? "—", $"of {part.MinutesAllowed} min", null,
            part.MinutesUsed is { } used ? Math.Min(1, used / (double)Math.Max(part.MinutesAllowed, 1)) : null, Palette.AccentColor, Palette.Line));
        var detail = Ui.Text(part.Detail, 12, Palette.Label2);
        detail.TextWrapping = TextWrapping.Wrap;
        detail.Margin = new Thickness(0, 10, 0, 0);
        return new Border
        {
            Padding = new Thickness(16, 14, 16, 14),
            CornerRadius = new CornerRadius(12),
            Background = Palette.Card,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = Ui.Column(0, heading, title, figures, detail),
        };
    }

    private static Control Figure(string label, string value, string? unit, IBrush? tone, double? fraction, IBrush bar, IBrush track)
    {
        var number = ReportText.Display(value, 24, tone ?? Palette.Label);
        number.FontWeight = FontWeight.Black;
        var line = Ui.Row(5, number);
        if (unit is not null)
        {
            var words = Ui.Text(unit, 13, Palette.Label2);
            words.VerticalAlignment = VerticalAlignment.Bottom;
            words.Margin = new Thickness(0, 0, 0, 4);
            line.Children.Add(words);
        }
        var share = Math.Clamp(fraction ?? 0, 0, 1);
        var meter = new Grid { Height = 6 };
        meter.ColumnDefinitions.Add(new ColumnDefinition(Math.Max(0.0001, share), GridUnitType.Star));
        meter.ColumnDefinitions.Add(new ColumnDefinition(Math.Max(0.0001, 1 - share), GridUnitType.Star));
        var back = new Border { CornerRadius = new CornerRadius(3), Background = track };
        Grid.SetColumnSpan(back, 2);
        meter.Children.Add(back);
        if (share > 0)
        {
            var fill = new Border { CornerRadius = new CornerRadius(3), Background = bar };
            if (share >= 1) Grid.SetColumnSpan(fill, 2);
            meter.Children.Add(fill);
        }
        var column = Ui.Column(4, Ui.Text(label, 11, Palette.Label2), line, meter);
        AutomationProperties.SetName(column, label);
        AutomationProperties.SetHelpText(column, value + (unit is null ? "" : " " + unit));
        return column;
    }

    /// The bar with Back and the page's own buttons, a hairline, and the page scrolling under them.
    internal static Grid Frame(AppModel app, Control page, IReadOnlyList<Control>? trailing = null)
    {
        var bar = new PageActions(app.BackTitle, app.Back, trailing: trailing);
        var rule = Hairline.Make();
        rule.Margin = new Thickness(Metrics.PageMargin, 0, Metrics.PageMargin, 0);
        var scroller = new ScrollViewer
        {
            Content = page,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
        };
        var root = new Grid();
        root.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        root.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        root.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        Grid.SetRow(rule, 1);
        Grid.SetRow(scroller, 2);
        root.Children.Add(bar);
        root.Children.Add(rule);
        root.Children.Add(scroller);
        return root;
    }

    private sealed class RunTimeline : UserControl
    {
        private const double LabelWidth = 70;
        private const int Step = 15;
        private readonly AssessmentRunData data;
        private readonly Canvas axis = new() { Height = 14 }, bands = new() { Height = 26 }, runs = new() { Height = 22 };

        public RunTimeline(AssessmentRunData data)
        {
            this.data = data;
            Focusable = false;
            var rows = Ui.Column(8, Lane("", axis), Lane("Parts", bands), Lane("Runs", runs));
            Content = new Border
            {
                Padding = new Thickness(14),
                CornerRadius = new CornerRadius(12),
                Background = Palette.Card,
                BorderBrush = Palette.Line,
                BorderThickness = new Thickness(1),
                Child = rows,
            };
            runs.SizeChanged += (_, e) => Draw(e.NewSize.Width);
            AutomationProperties.SetName(this, "The run's timeline");
            AutomationProperties.SetHelpText(this, string.Join(", ", data.Parts.Select(p => $"Part {p.Number}, {p.Marks.Count} runs")));
        }

        private static Grid Lane(string name, Canvas track)
        {
            var grid = new Grid { ColumnSpacing = 10 };
            grid.ColumnDefinitions.Add(new ColumnDefinition(LabelWidth, GridUnitType.Pixel));
            grid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            var label = Ui.Text(name, 11.5, Palette.Label3);
            label.VerticalAlignment = VerticalAlignment.Center;
            grid.Children.Add(label);
            track.Margin = new Thickness(8, 0, 8, 0);
            Grid.SetColumn(track, 1);
            grid.Children.Add(track);
            return grid;
        }

        private void Draw(double width)
        {
            axis.Children.Clear();
            bands.Children.Clear();
            runs.Children.Clear();
            if (width <= 0) return;
            var total = (double)Math.Max(data.AllowedMinutes, 1);
            for (var minute = 0; minute <= data.AllowedMinutes; minute += Step)
            {
                var tick = Ui.Text($"{minute}", 10, Palette.Label3, mono: true);
                tick.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                Canvas.SetLeft(tick, width * minute / total - tick.DesiredSize.Width / 2);
                axis.Children.Add(tick);
            }
            foreach (var (part, offset) in data.Parts.Zip(data.Offsets))
            {
                var x = width * offset / total;
                var w = width * part.MinutesAllowed / total;
                var words = Ui.Text($"Part {part.Number} · {part.Kind.ToLowerInvariant()}", 11.5, part.Started ? Palette.AccentText : Palette.Label3, FontWeight.Medium);
                words.MaxLines = 1;
                words.TextTrimming = TextTrimming.CharacterEllipsis;
                words.VerticalAlignment = VerticalAlignment.Center;
                var band = new Border
                {
                    Width = Math.Max(w - 2, 0),
                    Height = 26,
                    CornerRadius = new CornerRadius(6),
                    Background = part.Started ? Palette.AccentTint : Palette.Fill,
                    Padding = new Thickness(8, 0, 8, 0),
                    Child = words,
                };
                Canvas.SetLeft(band, x + 1);
                bands.Children.Add(band);
                foreach (var mark in part.Marks)
                {
                    var at = width * (offset + Math.Min(mark.Minute, part.MinutesAllowed)) / total;
                    var passed = mark.Total > 0 && mark.Passed == mark.Total;
                    if (mark.Submit)
                    {
                        var chip = new Border
                        {
                            Height = 18,
                            Padding = new Thickness(5, 0, 5, 0),
                            CornerRadius = new CornerRadius(9),
                            Background = passed ? Palette.PositiveFill : Palette.WarningFill,
                            Child = Ui.Text($"{mark.Passed}/{mark.Total}", 10.5, passed ? Palette.Positive : Palette.Warning, FontWeight.Medium, mono: true),
                        };
                        chip.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                        var half = chip.DesiredSize.Width / 2;
                        Canvas.SetLeft(chip, Math.Clamp(at, half, Math.Max(half, width - half)) - half);
                        Canvas.SetTop(chip, 2);
                        chip.Help($"Submit: {mark.Passed} of {mark.Total} tests");
                        runs.Children.Add(chip);
                    }
                    else
                    {
                        var dot = new Ellipse { Width = 7, Height = 7, Fill = passed ? Palette.Positive : Palette.Label3 };
                        Canvas.SetLeft(dot, at - 3.5);
                        Canvas.SetTop(dot, 7.5);
                        dot.Help($"Run: {mark.Passed} of {mark.Total} tests");
                        runs.Children.Add(dot);
                    }
                }
            }
        }
    }
}
