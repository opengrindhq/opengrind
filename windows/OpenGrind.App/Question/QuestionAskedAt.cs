using System.Globalization;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using OpenGrind.Core;
using OpenGrind.Session;
using Windows.Foundation;

namespace OpenGrind.App;

/// When and where the question was asked: the figures, then one table of every company's months, with all of them on top. Counts come
/// from the evidence summary; the months from the question's sightings; the rows from its own sightings file. This tab is the one place
/// the evidence numbers are shown.
public sealed partial class QuestionAskedAtTab : UserControl
{
    private readonly AppModel app;
    private readonly string id;
    /// Null while loading.
    private readonly List<Sighting>? sightings;
    private readonly Action addSighting;
    private readonly HashSet<string> expanded = [];
    private readonly HashSet<string> showingAll = [];
    private bool showingAllCompanies;
    private double width = 1000;
    private QuestionEvidence? current;
    private readonly ContentPresenter tableHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    /// How many companies show before "Show all".
    public const int ShortCompanies = 15;

    /// The windows every figure here has a count for. The company counts (`qc`) go back six months at the least, so there is no 3-month
    /// choice: it would show six months' companies under it.
    public static readonly List<EvidenceWindow> Windows = [EvidenceWindow.Months6, EvidenceWindow.Months12, EvidenceWindow.Ever];

    /// The window shown: the one chosen, unless it was a window no longer offered.
    public static EvidenceWindow ShownWindow(EvidenceWindow stored) => Windows.Contains(stored) ? stored : EvidenceWindow.Months12;

    /// The number on this tab's button: what the tab itself shows at the window chosen, so the two always agree.
    public static int TabCount(QuestionEvidence? evidence, EvidenceWindow stored) => evidence?.Times(ShownWindow(stored)) ?? 0;

    /// The window kept in the settings (`question.evidenceWindow`), 12 months at first.
    public static EvidenceWindow StoredWindow(AppModel app) => RawEnum.Parse<EvidenceWindow>(app.Defaults.EvidenceWindow ?? "") ?? EvidenceWindow.Months12;

    private EvidenceWindow Window => ShownWindow(StoredWindow(app));

    public QuestionAskedAtTab(AppModel app, string id, List<Sighting>? sightings, Action addSighting)
    {
        this.app = app;
        this.id = id;
        this.sightings = sightings;
        this.addSighting = addSighting;
        IsTabStop = false;
        tableHost.SizeChanged += (_, e) =>
        {
            if (Math.Abs(e.NewSize.Width - width) < 1 || current is not { } evidence) return;
            width = e.NewSize.Width;
            tableHost.Content = Table(evidence);
        };
        Build();
        // What you add here shows once the outbox has it. Only while on screen: a tab made for a page that was replaced before it showed
        // would otherwise redraw for every saved session for as long as the app runs.
        WhileShown.Attach(this, app, (_, e) =>
        {
            if (e.PropertyName == nameof(AppModel.Progress)) Build();
        });
    }

    private void Build()
    {
        // The table's host is kept across builds (its width redraws the table); the column it was in lets go of it first, or adding it
        // to the new one throws.
        if (tableHost.Parent is Panel holder) holder.Children.Remove(tableHost);
        if (app.QuestionEvidenceFor(id) is { Total: > 0 } evidence)
        {
            // The company that asked it most opens with its times showing, so the rows read as something that opens.
            if (expanded.Count == 0 && evidence.CompaniesIn(Window).FirstOrDefault().Id is { } top) expanded.Add(top);
            tableHost.Content = Table(evidence);
            var column = Ui.Column(18, Stats(evidence));
            if (YourTaps() is { } yours) column.Children.Add(yours);
            column.Children.Add(Ui.Column(12, Heading(), tableHost));
            if (KnownAt.Make(app, id) is { } known) column.Children.Add(known);
            current = evidence;
            Content = column;
        }
        else
        {
            var yours = app.Progress.Taps.Any(t => t.Question == id);
            var column = Ui.Column(0);
            if (YourTaps() is { } added) column.Children.Add(added);
            if (KnownAt.Make(app, id) is { } known) column.Children.Add(known);
            column.Children.Add(new EmptyNote("building.2", yours ? "Only you so far" : "No reports yet",
                yours ? "Add another if you were asked it again."
                      : "Nobody has said a company asked them this yet. Be the first: if you were asked it in an interview, add it.", AddButton())
            {
                Margin = new Thickness(0, 30, 0, 0),
            });
            Content = column;
        }
    }

    public static string Title(EvidenceWindow window) => window switch
    {
        EvidenceWindow.Days30 => "1 mo",
        EvidenceWindow.Days90 => "3 mo",
        EvidenceWindow.Months6 => "6 mo",
        EvidenceWindow.Months12 => "12 mo",
        _ => "All",
    };

    private UIElement AddButton()
    {
        var plus = Ui.Image("plus", 11, Palette.AccentText);
        plus.FontWeight = FontWeights.Bold;
        var button = new TintButton(Ui.Row(5, plus, TintButton.Words("I was asked this too")), addSighting);
        button.Help("Add a time a company asked you this");
        return button;
    }

    /// "You added Google, last month": a month's date reads as every other time on this page does.
    public static string AddedLine(string company, string month, DateTimeOffset? now = null) =>
        $"You added {company}, {ExploreText.Month(month, now)?.ToLowerInvariant() ?? MonthName.Title(month)}";

    /// What you added here.
    private UIElement? YourTaps()
    {
        var taps = app.Progress.Taps.Where(t => t.Question == id).ToList();
        if (taps.Count == 0) return null;
        var last = taps[^1];
        List<string> parts = [AddedLine(app.CompanyName(last.Company), last.Month), .. taps.Count > 1 ? [$"{taps.Count} in all"] : Array.Empty<string>()];
        var check = Ui.Image("checkmark.circle.fill", 12, Palette.Positive);
        check.VerticalAlignment = VerticalAlignment.Center;
        return Ui.Row(7, check, new MiddotFlow(parts, Palette.Label2, 12));
    }

    /// The three figures and the button on one row, or the button under them when the column is too narrow for both: a figure never wraps
    /// and the button is never cut.
    private UIElement Stats(QuestionEvidence evidence)
    {
        var window = Window;
        var figures = Ui.Row(32,
            new Stat(window == EvidenceWindow.Ever ? "Times · all time" : $"Times · {Title(window)}", evidence.Times(window).ToString(CultureInfo.InvariantCulture)),
            new Stat("Companies", evidence.CompaniesIn(window).Count.ToString(CultureInfo.InvariantCulture)),
            new Stat("Last asked", Ago.Month(evidence.Last)));
        figures.VerticalAlignment = VerticalAlignment.Bottom;
        var button = AddButton();
        var grid = new Grid { ColumnSpacing = 12 };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.Children.Add(figures);
        var holder = new ContentPresenter { Content = button, VerticalAlignment = VerticalAlignment.Bottom, HorizontalAlignment = HorizontalAlignment.Right };
        Grid.SetColumn(holder, 1);
        grid.Children.Add(holder);
        grid.SizeChanged += (_, e) =>
        {
            figures.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            ((FrameworkElement)button).Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            var fits = e.NewSize.Width >= figures.DesiredSize.Width + 24 + ((FrameworkElement)button).DesiredSize.Width;
            Grid.SetColumn(holder, fits ? 1 : 0);
            Grid.SetRow(holder, fits ? 0 : 1);
            holder.HorizontalAlignment = fits ? HorizontalAlignment.Right : HorizontalAlignment.Left;
            holder.Margin = new Thickness(0, fits ? 0 : 14, 0, 0);
        };
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        return grid;
    }

    // The table

    private static UIElement StillCounting()
    {
        var box = new Rectangle { Width = 12, Height = 12, RadiusX = 3, RadiusY = 3, Stroke = Palette.Label3, StrokeThickness = 1, StrokeDashArray = [3, 2] };
        var words = Ui.Text("Still counting", 12, Palette.Label3);
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = Ui.Row(5, box, words);
        row.VerticalAlignment = VerticalAlignment.Center;
        ToolTipService.SetToolTip(row, "The current month is not over, so its count is not final");
        return row;
    }

    private UIElement Heading()
    {
        var grid = new Grid { ColumnSpacing = 14 };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var label = new SectionLabel("By month and company") { VerticalAlignment = VerticalAlignment.Center };
        grid.Children.Add(label);
        var still = StillCounting();
        Grid.SetColumn((FrameworkElement)still, 2);
        grid.Children.Add(still);
        var choice = ChoiceTrack.Make(Windows, Window, chosen =>
        {
            app.Defaults.EvidenceWindow = RawEnum.Of(chosen);
            if (!app.Options.IsTour) app.Defaults.Save();
            expanded.Clear();
            Build();
        }, Title, compact: true);
        Grid.SetColumn(choice, 3);
        grid.Children.Add(choice);
        return grid;
    }

    /// The window's months, oldest first; for All, back to the first one asked (a year at least).
    private List<string> ChartMonths(QuestionEvidence evidence)
    {
        if (Window.Months is { } months) return EvidenceDate.RecentMonths(months);
        var first = evidence.Months.Keys.DefaultIfEmpty(EvidenceDate.Month(DateTimeOffset.Now)).Min(StringComparer.Ordinal)!;
        var all = EvidenceDate.RecentMonths(120);
        var start = all.FindIndex(m => string.CompareOrdinal(m, first) >= 0);
        if (start < 0) start = all.Count - 12;
        return all[Math.Min(start, all.Count - 12)..];
    }

    private UIElement Table(QuestionEvidence evidence)
    {
        var window = Window;
        var rows = evidence.CompaniesIn(window);
        if (rows.Count == 0)
        {
            var words = Ui.Text($"Not asked in the last {window.Title.ToLowerInvariant()}. Choose All to see every time it was.", 12.5, Palette.Label2);
            words.TextWrapping = TextWrapping.Wrap;
            words.Margin = new Thickness(0, 4, 0, 0);
            return words;
        }
        var levels = app.Repo?.LevelBandNames() ?? [];
        var months = ChartMonths(evidence);
        var columns = new AskedAtColumns(width, months.Count);
        var cells = AskedAtMonths.Cells(months.Count, columns.Grid);
        var splits = rows.ToDictionary(r => r.Id, r => r.Count.MonthSplit(window));
        var shown = months.ToHashSet();
        var peak = Math.Max(1, splits.Values.Select(split => split?.Where(p => shown.Contains(p.Key)).Select(p => p.Value).DefaultIfEmpty(0).Max() ?? 0).DefaultIfEmpty(1).Max());
        var column = new StackPanel();
        var all = new AllCompaniesRow(columns, months, evidence.Months, cells.Cell, cells.Gap, rows.Count, evidence.Last, evidence.Times(window))
        {
            Margin = new Thickness(0, 5, 0, 8),
        };
        column.Children.Add(all);
        column.Children.Add(Hairline.Make());
        // The companies that asked it most; the rest on request. Shading still compares against every company's busiest month, so showing
        // the rest changes no mark.
        var shownRows = showingAllCompanies ? rows : rows.Take(ShortList.Count(rows.Count, ShortCompanies)).ToList();
        foreach (var row in shownRows)
        {
            var company = row.Id;
            var seen = CompanySightings(company);
            var isOpen = expanded.Contains(company);
            column.Children.Add(new CompanyEvidenceRow(app, company, row.Times, row.Count.Last, seen, levels, columns, months, splits.GetValueOrDefault(company), peak,
                cells.Cell, cells.Gap, isOpen, () =>
                {
                    if (!expanded.Remove(company)) expanded.Add(company);
                    tableHost.Content = Table(evidence);
                }));
            if (isOpen) column.Children.Add(SightingRows(company, seen, levels, columns, evidence));
            if (company != shownRows[^1].Id) column.Children.Add(Hairline.Make());
        }
        if (shownRows.Count < rows.Count)
        {
            column.Children.Add(Hairline.Make());
            var more = new PlainButton
            {
                Content = Ui.Text($"Show all {rows.Count} companies", 12, Palette.AccentText, FontWeights.Medium),
                HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(4, 10, 0, 10),
            };
            more.Click += (_, _) =>
            {
                showingAllCompanies = true;
                tableHost.Content = Table(evidence);
            };
            column.Children.Add(more);
        }
        return column;
    }

    private List<Sighting>? CompanySightings(string company) =>
        sightings?.Where(s => s.Company == company && Window.Includes(s.Date)).OrderByDescending(s => s.Date).ToList();

    private UIElement SightingRows(string company, List<Sighting>? seen, Dictionary<string, string> levels, AskedAtColumns columns, QuestionEvidence evidence)
    {
        var column = new StackPanel
        {
            Margin = new Thickness(columns.HoldsSightings ? columns.WhenX : 4 + AskedAtColumns.Tile + AskedAtColumns.Gap, 0, 0, 10),
        };
        if (seen is null)
        {
            column.Children.Add(new LoadingSkeleton(LoadingSkeleton.ShapeType.Text, inset: false) { Height = 40, Margin = new Thickness(0, 6, 0, 6) });
            return column;
        }
        var limit = showingAll.Contains(company) ? seen.Count : ShortList.Count(seen.Count, 4);
        if (seen.Count > 0 && columns.HoldsSightings) column.Children.Add(new SightingHeader());
        foreach (var sighting in seen.Take(limit)) column.Children.Add(new SightingRow(app, sighting, levels, columns.HoldsSightings));
        if (seen.Count > limit)
        {
            var more = new PlainButton
            {
                Content = Ui.Text($"Show {seen.Count - limit} more", 12, Palette.AccentText, FontWeights.Medium),
                HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 6, 0, 6),
            };
            more.Click += (_, _) =>
            {
                showingAll.Add(company);
                tableHost.Content = Table(evidence);
            };
            column.Children.Add(more);
        }
        if (seen.Count == 0)
        {
            var none = Ui.Text("No details for these times yet.", 12, Palette.Label3);
            none.Margin = new Thickness(0, 6, 0, 6);
            column.Children.Add(none);
        }
        return column;
    }
}

/// The columns a company's row and its times share, so a time's date sits under "last asked" and its round under the rounds.
public sealed record AskedAtColumns(double Width, int MonthCount)
{
    public const double Tile = 28;
    public const double Gap = 12;
    public const double When = 112;
    public const double CountWidth = 44;
    public const double Round = 150;
    public const double Level = 80;
    /// The room the rounds and levels need beside the figures, before they take a line of their own.
    public const double Shape = 140;

    public double Name => Math.Min(190, Math.Max(140, Width * 0.17));
    private double Inset => 4 + Tile + Gap;

    /// The width the months would have beside everything else.
    private double WideGrid => AskedAtMonths.GridWidth(MonthCount, Width);

    /// Narrow, a company's marks take a line of their own under its name.
    public bool IsCompact => Width < Inset + Name + Gap + WideGrid + Gap + When + Gap + CountWidth + Gap + Shape;

    /// The width of the months' strip: its own column, or the row's width under the name.
    public double Grid => IsCompact ? Math.Max(120, Math.Min(WideGrid, Width - Inset - 8)) : WideGrid;

    /// Where the When column starts, from the rows' edge.
    public double WhenX => Inset + Name + Gap + Grid + Gap;

    /// Enough room for a time's four columns and the link to its post; narrower, a time reads as a line.
    public bool HoldsSightings => !IsCompact && Width >= WhenX + When + Gap + CountWidth + Gap + Round + Gap + Level + Gap + Shape;
}

/// The top row: every company together. Bars for the months, the newest report and the times, and under them the axis.
public sealed partial class AllCompaniesRow : UserControl
{
    public AllCompaniesRow(AskedAtColumns columns, List<string> months, Dictionary<string, int> counts, double cell, double gap, int companies,
        DateTimeOffset? last, int times)
    {
        var label = Ui.Text($"All {companies} {(companies == 1 ? "company" : "companies")}", 13, Palette.Label, FontWeights.SemiBold);
        label.MaxLines = 1;
        var asked = Ui.Text(Ago.Month(last), 12, Palette.Label);
        asked.MaxLines = 1;
        var count = Ui.Text($"{times}×", 12, Palette.Label2, FontWeights.Medium, mono: true);
        var strip = Ui.Column(2, new AskedAtBars(months, counts, cell, gap), new AskedAtAxis(months, cell, gap));
        strip.Width = AskedAtMonths.StripWidth(months.Count, cell, gap);
        strip.HorizontalAlignment = HorizontalAlignment.Left;
        if (columns.IsCompact)
        {
            var top = new Grid { ColumnSpacing = AskedAtColumns.Gap };
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto, MinWidth = 30 });
            label.Margin = new Thickness(4, 0, 0, 0);
            top.Children.Add(label);
            Microsoft.UI.Xaml.Controls.Grid.SetColumn(asked, 1);
            top.Children.Add(asked);
            count.HorizontalAlignment = HorizontalAlignment.Right;
            Microsoft.UI.Xaml.Controls.Grid.SetColumn(count, 2);
            top.Children.Add(count);
            strip.Margin = new Thickness(4 + AskedAtColumns.Tile + AskedAtColumns.Gap, 0, 0, 0);
            Content = Ui.Column(8, top, strip);
        }
        else
        {
            label.Width = AskedAtColumns.Tile + AskedAtColumns.Gap + columns.Name;
            label.Margin = new Thickness(4, AskedAtBars.BarsHeight - 20, 0, 0);
            var stripBox = new Grid { Width = columns.Grid, Children = { strip } };
            asked.Width = AskedAtColumns.When;
            asked.Margin = new Thickness(0, AskedAtBars.BarsHeight - 18, 0, 0);
            count.Width = AskedAtColumns.CountWidth;
            count.Margin = new Thickness(0, AskedAtBars.BarsHeight - 18, 0, 0);
            var row = Ui.Row(AskedAtColumns.Gap, label, stripBox, asked, count);
            foreach (FrameworkElement child in row.Children) child.VerticalAlignment = VerticalAlignment.Top;
            Content = row;
        }
        IsTabStop = false;
    }
}

/// A company that asked it: tile, name (opens the company), its months as marks, when last, how many times, and the rounds and levels it
/// was seen in. Clicking the row shows the times.
public sealed partial class CompanyEvidenceRow : UserControl
{
    public CompanyEvidenceRow(AppModel app, string company, int times, DateTimeOffset? last, List<Sighting>? sightings, Dictionary<string, string> levels,
        AskedAtColumns columns, List<string> months, Dictionary<string, int>? split, int peak, double cell, double gap, bool expanded, Action toggle)
    {
        var name = app.CompanyName(company);
        var chevron = Ui.Image("chevron.right", 9.5, Palette.Label3);
        chevron.FontWeight = FontWeights.Bold;
        chevron.RenderTransformOrigin = new Point(0.5, 0.5);
        chevron.RenderTransform = new RotateTransform { Angle = expanded ? 90 : 0 };
        var nameRow = Ui.Row(7, new CompanyNameButton(name, () => app.OpenCompany(company)), chevron);
        var asked = Ui.Text(Ago.Month(last), 12, Palette.Label);
        asked.MaxLines = 1;
        asked.VerticalAlignment = VerticalAlignment.Center;
        var count = Ui.Text($"{times}×", 12, Palette.Label2, FontWeights.Medium, mono: true);
        count.VerticalAlignment = VerticalAlignment.Center;
        var marks = new AskedAtMarks(months, split, peak, cell, gap);
        var (rounds, levelNames) = ShapeParts(sightings, levels);
        var tries = AskedAtShape.Tries(rounds, levelNames);
        var shape = tries[0];
        FrameworkElement body;
        if (columns.IsCompact)
        {
            // Narrow, the marks and the rounds and levels take a line of their own under the name.
            var top = new Grid { ColumnSpacing = AskedAtColumns.Gap };
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto, MinWidth = 30 });
            top.Children.Add(new CompanyTile(name, AskedAtColumns.Tile));
            nameRow.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(nameRow, 1);
            top.Children.Add(nameRow);
            Grid.SetColumn(asked, 2);
            top.Children.Add(asked);
            count.HorizontalAlignment = HorizontalAlignment.Right;
            Grid.SetColumn(count, 3);
            top.Children.Add(count);
            marks.Margin = new Thickness(AskedAtColumns.Tile + AskedAtColumns.Gap, 0, 0, 0);
            var column = Ui.Column(7, top, marks);
            if (shape.Length > 0)
            {
                var words = Ui.Text(shape, 12, Palette.Label2);
                words.MaxLines = 2;
                words.TextWrapping = TextWrapping.Wrap;
                words.Margin = new Thickness(AskedAtColumns.Tile + AskedAtColumns.Gap, 0, 0, 0);
                column.Children.Add(words);
            }
            body = column;
        }
        else
        {
            var row = new Grid { ColumnSpacing = AskedAtColumns.Gap };
            foreach (var w in new[] { AskedAtColumns.Tile, columns.Name, columns.Grid, AskedAtColumns.When, AskedAtColumns.CountWidth })
            {
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(w) });
            }
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.Children.Add(new CompanyTile(name, AskedAtColumns.Tile));
            nameRow.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(nameRow, 1);
            row.Children.Add(nameRow);
            marks.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(marks, 2);
            row.Children.Add(marks);
            Grid.SetColumn(asked, 3);
            row.Children.Add(asked);
            Grid.SetColumn(count, 4);
            row.Children.Add(count);
            // The longest of the lines that fits, as SwiftUI's ViewThatFits picks it.
            var line = Ui.Text(shape, 12, Palette.Label2);
            line.MaxLines = 1;
            line.VerticalAlignment = VerticalAlignment.Center;
            line.SizeChanged += (_, _) => { };
            var holder = new Grid();
            holder.SizeChanged += (_, e) =>
            {
                foreach (var attempt in tries)
                {
                    line.Text = attempt;
                    line.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                    if (line.DesiredSize.Width <= e.NewSize.Width) return;
                }
                line.TextTrimming = TextTrimming.CharacterEllipsis;
            };
            holder.Children.Add(line);
            ToolTipService.SetToolTip(holder, shape);
            Grid.SetColumn(holder, 5);
            row.Children.Add(holder);
            body = row;
        }
        var face = new Border { Padding = new Thickness(4, 10, 4, 10), Child = body, Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        Content = face;
        face.Tapped += (_, _) => toggle();
        Hover.Track(face, (hovering, _) => face.Background = hovering ? Palette.Fill2 : new SolidColorBrush(Microsoft.UI.Colors.Transparent));
        AutomationProperties.SetName(this, $"{name}, {times} times, {Ago.Month(last)}");
        AutomationProperties.SetHelpText(this, expanded ? "Hides the times" : "Shows each time");
        IsTabStop = false;
    }

    /// "The loop, phone screen  ·  Mid level, Senior": the stages by how often, then the levels.
    private static (List<string> Rounds, List<string> Levels) ShapeParts(List<Sighting>? sightings, Dictionary<string, string> levels)
    {
        if (sightings is null) return ([], []);
        static List<string> ByCount(IEnumerable<string> values)
        {
            var counts = values.GroupBy(v => v).ToDictionary(g => g.Key, g => g.Count());
            return [.. counts.Keys.OrderByDescending(k => counts[k]).ThenBy(k => k, StringComparer.Ordinal)];
        }
        var rounds = ByCount(sightings.Select(s => s.Round).OfType<string>()).Select((raw, index) =>
        {
            var title = RoundWords.TitleOfStage(raw);
            return index == 0 ? title : title.ToLowerInvariant();
        }).ToList();
        return (rounds, [.. ByCount(sightings.Select(s => s.Level).OfType<string>()).Select(l => RoundWords.TitleOfLevel(l, levels))]);
    }
}

/// The stages and levels a company asked a question at, on one line.
public static class AskedAtShape
{
    /// The line at each width, longest first. Whole names give way from the end of the longer list, each list keeping one, and last the
    /// levels go.
    public static List<string> Tries(List<string> rounds, List<string> levels)
    {
        static string Part(List<string> names, int shown) =>
            string.Join(", ", names.Take(shown)) + (names.Count > shown ? $" +{names.Count - shown}" : "");
        string Line(int shownRounds, int shownLevels) =>
            string.Join("  ·  ", new[] { Part(rounds, shownRounds), Part(levels, shownLevels) }.Where(p => p.Length > 0));
        var (r, l) = (rounds.Count, levels.Count);
        var tries = new List<string> { Line(r, l) };
        while (r > 1 || l > 1)
        {
            if (l > 1 && (l >= r || r <= 1)) l -= 1; else r -= 1;
            tries.Add(Line(r, l));
        }
        if (rounds.Count > 0 && levels.Count > 0) tries.Add(Part(rounds, 1));
        return tries;
    }
}

/// A company's name that opens its page, underlined under the pointer.
public sealed partial class CompanyNameButton : PlainButton
{
    public CompanyNameButton(string name, Action action)
    {
        var words = Ui.Text(name, 13, Palette.Label, FontWeights.SemiBold);
        words.MaxLines = 1;
        Content = words;
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;
        Click += (_, _) => action();
        this.Help($"Open {name}");
        Hover.Track(this, (hovering, _) =>
        {
            words.Foreground = hovering ? Palette.AccentText : Palette.Label;
            words.TextDecorations = hovering ? Windows.UI.Text.TextDecorations.Underline : Windows.UI.Text.TextDecorations.None;
        });
    }
}

/// What the times' columns are, above the first of them.
public sealed partial class SightingHeader : Grid
{
    public SightingHeader()
    {
        ColumnSpacing = AskedAtColumns.Gap;
        Padding = new Thickness(0, 4, 0, 4);
        foreach (var w in new[] { AskedAtColumns.When, AskedAtColumns.CountWidth, AskedAtColumns.Round, AskedAtColumns.Level })
        {
            ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(w) });
        }
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        void Add(string text, int column)
        {
            var label = new SectionLabel(text);
            SetColumn(label, column);
            Children.Add(label);
        }
        Add("When", 0);
        Add("Round", 2);
        Add("Level", 3);
        Add("Place", 4);
    }
}

/// One time: the date at its precision, the round, level, place, a variant, and the post it came from when it came from one.
public sealed partial class SightingRow : UserControl
{
    public SightingRow(AppModel app, Sighting sighting, Dictionary<string, string> levels, bool inColumns)
    {
        var date = Ui.Text(Ago.At(sighting.Date, sighting.Precision), 11.5, Palette.Label);
        date.Help(Ago.Dated(sighting.Date, sighting.Precision));
        var level = sighting.Level is { } l ? RoundWords.TitleOfLevel(l, levels) : "";
        var round = "";
        if (sighting.Round is { } raw)
        {
            var title = RoundWords.TitleOfStage(raw);
            round = sighting.RoundPosition is { } position ? $"{title} · round {position}" : title;
        }
        TextBlock? Variant()
        {
            if (sighting.Variant is not { Length: > 0 } variant) return null;
            var text = Ui.Text("", 12, Palette.Label2);
            text.Inlines.Add(new Run { Text = "Variant", FontWeight = Typefaces.Weight(FontWeights.SemiBold), Foreground = Palette.Warning });
            text.Inlines.Add(new Run { Text = "  " + variant });
            text.TextWrapping = TextWrapping.Wrap;
            return text;
        }
        UIElement? Post()
        {
            if (sighting.Experience is not { } experience) return null;
            var button = new PlainButton { Content = Ui.Text("Post ›", 12, Palette.AccentText, FontWeights.Medium), HorizontalAlignment = HorizontalAlignment.Left };
            button.Click += (_, _) => app.Open(new AppModel.Route.Experience(experience));
            button.Help("Open the post this came from");
            return button;
        }
        TextBlock Plain(string text, double? width = null)
        {
            var block = Ui.Text(text, 12, Palette.Label2);
            block.MaxLines = 1;
            block.TextTrimming = TextTrimming.CharacterEllipsis;
            if (width is { } w) block.Width = w;
            return block;
        }
        FrameworkElement body;
        if (!inColumns)
        {
            var first = new Grid { ColumnSpacing = 10 };
            first.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            first.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            first.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            first.Children.Add(date);
            var middle = Plain(string.Join(" · ", new[] { round, level }.Where(p => p.Length > 0)));
            Grid.SetColumn(middle, 1);
            first.Children.Add(middle);
            if (Post() is FrameworkElement post) { Grid.SetColumn(post, 2); first.Children.Add(post); }
            var column = Ui.Column(2, first);
            if (sighting.Location is not null || sighting.Variant is { Length: > 0 })
            {
                var second = Ui.Row(10);
                if (sighting.Location is { } location) second.Children.Add(Plain(location));
                if (Variant() is { } variant) second.Children.Add(variant);
                column.Children.Add(second);
            }
            body = column;
        }
        else
        {
            var row = new Grid { ColumnSpacing = AskedAtColumns.Gap };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(AskedAtColumns.When) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(AskedAtColumns.CountWidth) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.Children.Add(date);
            var inner = new Grid { ColumnSpacing = AskedAtColumns.Gap };
            inner.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(AskedAtColumns.Round) });
            inner.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(AskedAtColumns.Level) });
            inner.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            inner.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            inner.Children.Add(Plain(round));
            var levelText = Plain(level);
            Grid.SetColumn(levelText, 1);
            inner.Children.Add(levelText);
            var place = Plain(sighting.Location ?? "");
            Grid.SetColumn(place, 2);
            inner.Children.Add(place);
            if (Post() is FrameworkElement post) { Grid.SetColumn(post, 3); inner.Children.Add(post); }
            var right = Ui.Column(2, inner);
            if (Variant() is { } variant) right.Children.Add(variant);
            Grid.SetColumn(right, 2);
            row.Children.Add(right);
            body = row;
        }
        body.Margin = new Thickness(0, 6, 0, 6);
        Content = body;
        IsTabStop = false;
    }
}

/// `2026-10` as "Oct" or "Oct 2026".
public static partial class MonthName
{
    /// The room a month's name needs on a chart, "May" or "2026" in 10 pt mono and a gap.
    public const double LabelRoom = 30;

    /// Every how many months a chart names one, for `count` months across `width` points: every month when they fit, else every second,
    /// third, sixth or twelfth. Before the chart is measured, every third on a long chart.
    public static int LabelStride(int count, double width, double room = LabelRoom)
    {
        if (count <= 0 || width <= 0) return count > 18 ? 3 : 1;
        var perMonth = width / count;
        foreach (var stride in new[] { 1, 2, 3, 6, 12 }) if (perMonth * stride >= room) return stride;
        return 12;
    }

    public static string Short(string month)
    {
        var parts = month.Split('-');
        if (parts.Length < 2 || !int.TryParse(parts[1], out var number) || number is < 1 or > 12) return month;
        return CultureInfo.InvariantCulture.DateTimeFormat.AbbreviatedMonthNames[number - 1];
    }

    public static string Title(string month) => $"{Short(month)} {month.Split('-')[0]}";
}

/// The companies known to ask this question, beside the reports and never added to them. A tag says how often the company
/// asks it, only when it is known: nothing is filled in.
public static class KnownAt
{
    public static FrameworkElement? Make(AppModel app, string id)
    {
        var tagged = (app.Repo?.Facts(id)?.Companies ?? []).Where(c => c.Tagged).ToList();
        if (tagged.Count == 0) return null;
        var flow = new ChipFlow(6);
        foreach (var fact in tagged)
        {
            var check = Ui.Image("checkmark", 9.5, Palette.Label3);
            check.FontWeight = FontWeights.Bold;
            var row = Ui.Row(5, check, Ui.Text(fact.Name, 12, Palette.Label));
            if (Detail(fact.TagBand) is { } detail) row.Children.Add(Ui.Text(detail, 12, Palette.Label3));
            foreach (FrameworkElement child in row.Children) child.VerticalAlignment = VerticalAlignment.Center;
            var face = new Border { Height = 26, Padding = new Thickness(9, 0, 9, 0), CornerRadius = new CornerRadius(6), Background = Palette.Raised2, Child = row };
            var button = new PlainButton { Content = face, HorizontalAlignment = HorizontalAlignment.Left };
            var company = fact.Id;
            button.Click += (_, _) => app.OpenCompany(company);
            button.Help($"Open {fact.Name}");
            Hover.Track(button, (hovering, _) => Motion.SpringScale(button, hovering ? 1.02f : 1f));
            flow.Children.Add(button);
        }
        return Ui.Column(10, new SectionLabel("Known at"), flow);
    }

    /// "often": what is known, in a word; null when it isn't known.
    public static string? Detail(string? band) => band switch
    {
        "high" => "often",
        "medium" => "sometimes",
        "low" => "rarely",
        _ => null,
    };
}

/// Lays chips out in rows, wrapping at the width it is given. A child wider than a whole row is held to the row.
public partial class ChipFlow : Panel
{
    private readonly double spacing;

    public ChipFlow(double spacing = 6) => this.spacing = spacing;

    private (List<Rect> Frames, Size Total) Flow(double width)
    {
        double x = 0, y = 0, line = 0, widest = 0;
        var frames = new List<Rect>();
        foreach (var child in Children.Cast<FrameworkElement>())
        {
            // A child wider than a whole row is held to the row. One measure per width: measuring unbounded and then again at the
            // row's width, in the arrange pass too, changed a wide child's size on every pass, and XAML stopped on a layout cycle.
            child.Measure(new Size(double.IsFinite(width) ? width : double.PositiveInfinity, double.PositiveInfinity));
            var size = child.DesiredSize;
            if (x > 0 && x + size.Width > width) { x = 0; y += line + spacing; line = 0; }
            frames.Add(new Rect(x, y, size.Width, size.Height));
            x += size.Width + spacing;
            line = Math.Max(line, size.Height);
            widest = Math.Max(widest, x - spacing);
        }
        return (frames, new Size(Math.Min(widest, width), y + line));
    }

    protected override Size MeasureOverride(Size availableSize) => Flow(availableSize.Width).Total;

    protected override Size ArrangeOverride(Size finalSize)
    {
        var (frames, _) = Flow(finalSize.Width);
        var children = Children.Cast<FrameworkElement>().ToList();
        for (var i = 0; i < children.Count; i++) children[i].Arrange(frames[i]);
        return finalSize;
    }
}
