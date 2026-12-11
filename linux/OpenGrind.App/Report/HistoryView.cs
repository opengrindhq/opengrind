using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// History's filter: every session, or one kind, in the order Learn, Practice, Interview.
public enum HistoryFilter { All, Learn, Practice, Interview }

public static class HistoryFilterWords
{
    extension(HistoryFilter filter)
    {
        public string Raw => filter switch
        {
            HistoryFilter.All => "all",
            HistoryFilter.Learn => "learn",
            HistoryFilter.Practice => "practice",
            _ => "interview",
        };

        public SessionKind? Kind => filter switch
        {
            HistoryFilter.Learn => SessionKind.Learn,
            HistoryFilter.Practice => SessionKind.Practice,
            HistoryFilter.Interview => SessionKind.Interview,
            _ => null,
        };

        public string Title => filter switch
        {
            HistoryFilter.All => "All",
            HistoryFilter.Learn => "Learn",
            HistoryFilter.Practice => "Practice",
            _ => "Interview",
        };

        public bool Matches(SessionHistoryEntry entry) => !entry.HasOwnRow ? false : filter.Kind is not { } kind ? true : entry.Kind == kind;
    }

    extension(HistoryFilter)
    {
        public static HistoryFilter[] AllCases => [HistoryFilter.All, HistoryFilter.Learn, HistoryFilter.Practice, HistoryFilter.Interview];

        public static HistoryFilter? FromRaw(string? raw) => HistoryFilter.AllCases.Where(f => f.Raw == raw).Select(f => (HistoryFilter?)f).FirstOrDefault();
    }
}

/// History: the list of past interviews, or the report that was opened from it (the last id in `HistoryPath`; or a page's token, `HistoryPage`).
public sealed class HistoryStack : UserControl
{
    private readonly AppModel app;
    private string? shownKey;

    public HistoryStack(AppModel app)
    {
        this.app = app;
        Focusable = false;
        Show();
        AttachedToVisualTree += (_, _) => { app.PropertyChanged -= Changed; app.PropertyChanged += Changed; Show(); };
        DetachedFromVisualTree += (_, _) => app.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.HistoryPath) or nameof(AppModel.History)) Show();
    }

    private void Show()
    {
        var id = app.HistoryPath.LastOrDefault();
        var page = id is null ? null : HistoryPage.FromToken(id);
        var entry = id is null ? null : app.History.FirstOrDefault(e => e.Id == id);
        if (entry is null && id is not null && page is null)
        {
            try { entry = app.Store.Load(id).Entry; } catch { }
        }
        var key = id is null ? "list" : page is not null ? $"page:{id}" : entry is null ? $"wait:{id}" : $"{(entry.IsPractice ? "attempt" : "report")}:{id}";
        if (key == shownKey) return;
        shownKey = key;
        if (id is null) Content = new HistoryListPage(app);
        else if (page is not null) Content = page.Run is { } runID ? new AssessmentRunPage(app, runID) : new ProgressPage(app);
        else if (entry is null) Content = new LoadingSkeleton(LoadingSkeleton.ShapeType.Page);
        else if (entry.IsPractice) Content = new PracticeAttemptView(app, id);
        else Content = new HistoryDetailView(app, id);
    }
}

/// Past sessions, newest first, as a page.
internal sealed class HistoryListPage : UserControl
{
    private readonly AppModel app;
    private HistoryFilter filter;

    public HistoryListPage(AppModel app)
    {
        this.app = app;
        filter = HistoryFilter.FromRaw(app.Memo("filter")) ?? HistoryFilter.All;
        Focusable = false;
        Build();
        AttachedToVisualTree += (_, _) =>
        {
            app.PropertyChanged -= Changed;
            app.PropertyChanged += Changed;
            app.ReloadHistory();
            Build();
        };
        DetachedFromVisualTree += (_, _) => app.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.History) or nameof(AppModel.CatalogRevision) or nameof(AppModel.LoadingHold)) Build();
    }

    private List<SessionHistoryEntry> Entries => [.. app.History.Where(e => e.HasOwnRow)];

    private void Build()
    {
        if (!app.HistoryRead || app.LoadingHold == LoadingHold.Content)
        {
            if (Content is not LoadingSkeleton) Content = new LoadingSkeleton(LoadingSkeleton.ShapeType.Rows);
            return;
        }
        var entries = Entries;
        Content = entries.Count == 0 ? NothingYet() : Sessions(entries);
    }

    private static Control NothingYet()
    {
        var title = new ScreenTitle("History") { Margin = new Thickness(Metrics.PageMargin, Metrics.PageTop, Metrics.PageMargin, 0), HorizontalAlignment = HorizontalAlignment.Left };
        var note = new EmptyNote("clock.arrow.circlepath", "No sessions yet", "Finished sessions are kept here: Learn summaries, practice attempts and interview reports.")
        {
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(2, GridUnitType.Star));
        Grid.SetRow(note, 2);
        grid.Children.Add(title);
        grid.Children.Add(note);
        return grid;
    }

    private Control Sessions(List<SessionHistoryEntry> entries)
    {
        var rows = entries.Where(e => filter.Matches(e)).ToList();
        var page = new StackPanel { Margin = new Thickness(Metrics.PageMargin, Metrics.PageTop, Metrics.PageMargin, 40) };
        var title = new ScreenTitle("History") { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
        var showsProgress = HistoryPage.ShowsProgress;
        if (showsProgress)
        {
            var heading = new Grid { Margin = new Thickness(0, 0, 0, 18) };
            heading.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            heading.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            var progress = new OpenGrindButton(OpenGrindButton.Label(PageKind.Progress.Symbol, "Your progress"), OpenGrindButton.Kind.Secondary) { VerticalAlignment = VerticalAlignment.Center };
            progress.Click += (_, _) => app.OpenHistoryPage(HistoryPage.Progress);
            progress.Help("Your skills and verdicts over time");
            TopRow.Register(progress);
            CaptionArea.KeepClear(progress);
            Grid.SetColumn(progress, 1);
            heading.Children.Add(title);
            heading.Children.Add(progress);
            page.Children.Add(heading);
        }
        else
        {
            title.Margin = new Thickness(0, 0, 0, 18);
            page.Children.Add(title);
        }
        var track = ChoiceTrack.Make(HistoryFilter.AllCases, filter, to =>
        {
            filter = to;
            app.SetMemo("filter", to == HistoryFilter.All ? null : to.Raw);
            Build();
        }, f => f.Title, compact: true);
        track.HorizontalAlignment = HorizontalAlignment.Left;
        track.Margin = new Thickness(0, 0, 0, 16);
        TopRow.Register(track);
        page.Children.Add(track);
        if (FilteredCount.Line(rows.Count, entries.Count, "session") is { } count)
            page.Children.Add(new ContentControl { Content = Ui.Text(count, 12, Palette.Label3), Margin = new Thickness(0, 0, 0, 10) });
        if (rows.Count == 0)
        {
            var none = Ui.Text($"No {filter.Title.ToLowerInvariant()} sessions yet.", 13, Palette.Label2);
            none.Margin = new Thickness(0, 8, 0, 0);
            page.Children.Add(none);
        }
        else
        {
            var listed = AssessmentRunRows.Rows(rows);
            var grid = new RowGrid(listed.Count, i => listed[i] switch
            {
                AssessmentRunRows.Row.Run run => new AssessmentRunHistoryRow(run.Part1, run.Part2, e => app.OpenReport(e.Id), e => _ = AskDeleteAsync(e),
                    HistoryPage.OpensRunPage ? () => app.OpenHistoryPage(HistoryPage.RunPage(run.RunId)) : null),
                AssessmentRunRows.Row.Session one => Row(one.Entry),
                _ => new Grid(),
            }, maxColumns: 1);
            page.Children.Add(new Border
            {
                Padding = new Thickness(4),
                CornerRadius = new CornerRadius(12),
                Background = Palette.Card,
                BorderBrush = Palette.Line,
                BorderThickness = new Thickness(1),
                Child = grid,
            });
        }
        var scroller = new ScrollViewer
        {
            Content = page,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
        };
        scroller.Keeps(app, "scrollY.history");
        return scroller;
    }

    private Control Row(SessionHistoryEntry entry)
    {
        var isGone = app.IsGone(entry.Problem.Id);
        var id = entry.Id;
        Control row = entry.IsPractice
            ? new PracticeHistoryRow(entry, isGone, () => app.OpenReport(id), () => _ = AskDeleteAsync(entry))
            : new HistoryRow(entry, isGone, () => app.OpenReport(id), () => _ = AskDeleteAsync(entry));
        var openItem = new MenuItem { Header = entry.OpenLabel };
        openItem.Click += (_, _) => app.OpenReport(id);
        var showItem = new MenuItem { Header = "Show in Files" };
        showItem.Click += (_, _) => PageActions.OpenFolder(entry.Directory);
        var deleteItem = new MenuItem { Header = "Delete…" };
        deleteItem.Click += (_, _) => _ = AskDeleteAsync(entry);
        row.ContextMenu = new ContextMenu { Items = { openItem, showItem, new Separator(), deleteItem } };
        return row;
    }

    private async Task AskDeleteAsync(SessionHistoryEntry entry)
    {
        if (app.SheetHost is not { } host) return;
        try
        {
            var confirmed = await AccountSheets.ConfirmDialog(
                host,
                "Delete this session?",
                $"{entry.Problem.Title}, {Format.DateTime(entry.Date)}. The transcript, code and {(entry.IsLearn ? "summary" : "report")} are removed from disk.",
                "Delete",
                "Cancel",
                primaryIsDefault: false);
            if (confirmed) app.DeleteSession(entry.Id);
        }
        catch (Exception ex)
        {
            Log.Error($"Delete session dialog failed: {ex.Message}");
        }
    }
}

internal sealed class HistoryRow : UserControl
{
    public HistoryRow(SessionHistoryEntry entry, bool isGone, Action open, Action delete)
    {
        var title = Ui.Text(entry.Problem.Title, 14, Palette.Label, FontWeight.SemiBold);
        title.MaxLines = 1;
        title.TextTrimming = TextTrimming.CharacterEllipsis;
        title.Help(entry.Problem.Title);
        var heading = Ui.Row(6, title);
        if (entry.IsLearn) heading.Children.Add(new KindTag(SessionKind.Learn) { VerticalAlignment = VerticalAlignment.Center });
        if (isGone)
        {
            var gone = Ui.Text("No longer in Explore", 11, Palette.Label3, FontWeight.Medium);
            gone.VerticalAlignment = VerticalAlignment.Center;
            heading.Children.Add(gone);
        }
        if (entry.Record.IsRandom)
        {
            var dice = Ui.Image("dice", 12, Palette.Label2);
            dice.VerticalAlignment = VerticalAlignment.Center;
            dice.Help("Random interview");
            AutomationProperties.SetName(dice, "Random interview");
            heading.Children.Add(dice);
        }
        var facts = Ui.Text(Details(entry), 12, Palette.Label3);
        facts.MaxLines = 1;
        facts.TextTrimming = TextTrimming.CharacterEllipsis;
        facts.Help(Format.DateTime(entry.Date));
        var left = Ui.Column(4, heading, facts);
        left.VerticalAlignment = VerticalAlignment.Center;

        Control result;
        if (entry.IsLearn && entry.Outcome?.Pattern is { } pattern)
        {
            var words = Ui.Text(pattern, 12.5, Palette.Label, FontWeight.Medium);
            words.MaxLines = 1;
            words.TextTrimming = TextTrimming.CharacterEllipsis;
            words.Help($"The pattern: {pattern}");
            result = words;
        }
        else if (entry.Overall is { } overall) result = new SignalLabel(overall);
        else result = Ui.Text(entry.IsComplete ? (entry.Record.Kind.SpeaksWithTeacher ? "No summary" : "No report") : "Interrupted", 12.5, Palette.Label3);
        result.Width = 120;
        result.HorizontalAlignment = HorizontalAlignment.Left;
        result.VerticalAlignment = VerticalAlignment.Center;

        var chevron = Ui.Image("chevron.right", 11, Palette.Label3);
        chevron.FontWeight = FontWeight.SemiBold;
        chevron.Width = 10;
        chevron.VerticalAlignment = VerticalAlignment.Center;

        var line = new Grid { ColumnSpacing = 16 };
        line.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        var slot = RowDeleteButton.Slot();
        Grid.SetColumn(result, 1);
        Grid.SetColumn(slot, 2);
        Grid.SetColumn(chevron, 3);
        line.Children.Add(left);
        line.Children.Add(result);
        line.Children.Add(slot);
        line.Children.Add(chevron);
        Content = HistoryRowFace.Make(line, open, delete, entry.OpenLabel);
        Focusable = false;
    }

    private static string Details(SessionHistoryEntry entry)
    {
        var parts = new List<string> { Ago.Day(entry.Date) };
        if (entry.Duration is { } elapsed)
            parts.Add(entry.Record.Kind.SpeaksWithTeacher ? Format.Duration(elapsed) : Format.MinutesUsed(elapsed, entry.Record.DurationMinutes));
        if (entry.Problem.SessionFormat != SessionFormat.SystemDesign) parts.Add(entry.LanguageLabel);
        parts.Add(Format.Mode(entry.Record.Mode));
        return string.Join(" · ", parts);
    }
}

internal sealed class AssessmentRunHistoryRow : UserControl
{
    public const string TitleText = "Coding, then App task";
    public new const string Tag = "ONLINE ASSESSMENT";

    public AssessmentRunHistoryRow(SessionHistoryEntry? part1, SessionHistoryEntry? part2, Action<SessionHistoryEntry> open, Action<SessionHistoryEntry> delete,
        Action? openRun = null)
    {
        Control title = Ui.Text(TitleText, 14, Palette.Label, FontWeight.SemiBold);
        if (openRun is not null)
        {
            var chevron = Ui.Image("chevron.right", 10.5, Palette.Label3);
            chevron.FontWeight = FontWeight.SemiBold;
            chevron.VerticalAlignment = VerticalAlignment.Center;
            var link = new PlainButton { Content = Ui.Row(6, title, chevron) };
            link.Click += (_, _) => openRun();
            link.Help("Open this assessment");
            title = link;
        }
        var symbol = Ui.Image("timer", 9, Palette.Label2);
        symbol.FontWeight = FontWeight.SemiBold;
        var tagWords = Ui.Text(Tag, 9.5, Palette.Label2, FontWeight.SemiBold);
        tagWords.LetterSpacing = 0.6;
        tagWords.VerticalAlignment = VerticalAlignment.Center;
        var tag = new Border
        {
            Padding = new Thickness(6, 0, 6, 0),
            Height = 18,
            CornerRadius = new CornerRadius(5),
            Background = Palette.Sunken,
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1),
            Child = Ui.Row(4, symbol, tagWords),
            VerticalAlignment = VerticalAlignment.Center,
        };
        var column = Ui.Column(6, Ui.Row(8, title, tag));
        if ((part1 ?? part2)?.Date is { } date)
        {
            var when = Ui.Text(Ago.Day(date), 12, Palette.Label3);
            when.Help(Format.DateTime(date));
            column.Children.Add(when);
        }
        column.Children.Add(Line(1, part1, open, delete));
        column.Children.Add(Line(2, part2, open, delete));
        Content = new Border { Padding = new Thickness(14, 12, 6, 12), Child = column };
        Focusable = false;
    }

    private static Control Line(int part, SessionHistoryEntry? entry, Action<SessionHistoryEntry> open, Action<SessionHistoryEntry> delete)
    {
        var text = $"Part {part}: " + AssessmentRunRows.Line(entry);
        if (entry is null)
        {
            var quiet = Ui.Text(text, 12.5, Palette.Label3);
            quiet.Margin = new Thickness(8, 4, 8, 4);
            return quiet;
        }
        var words = Ui.Text(text, 12.5, Palette.Label);
        words.MaxLines = 1;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        var chevron = Ui.Image("chevron.right", 10.5, Palette.Label3);
        chevron.VerticalAlignment = VerticalAlignment.Center;
        var line = new Grid { ColumnSpacing = 8 };
        line.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(chevron, 1);
        line.Children.Add(words);
        line.Children.Add(chevron);
        var face = new Border { Padding = new Thickness(8, 4, 8, 4), CornerRadius = new CornerRadius(8), Child = line };
        var button = new PlainButton
        {
            Content = face,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
        };
        Hover.Track(button, (hovering, _) => RowBackground.Paint(face, false, hovering));
        button.Click += (_, _) => open(entry);
        var openItem = new MenuItem { Header = entry.OpenLabel };
        openItem.Click += (_, _) => open(entry);
        var deleteItem = new MenuItem { Header = "Delete…" };
        deleteItem.Click += (_, _) => delete(entry);
        button.ContextMenu = new ContextMenu { Items = { openItem, new Separator(), deleteItem } };
        return button;
    }
}

internal static class HistoryRowFace
{
    public static Control Make(Control line, Action open, Action delete, string name)
    {
        var face = new Border { Padding = new Thickness(14, 12, 14, 12), CornerRadius = new CornerRadius(10), Child = line };
        var button = new PlainButton
        {
            Content = face,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
        };
        var remove = new RowDeleteButton(delete);
        Hover.Track(button, (hovering, _) =>
        {
            RowBackground.Paint(face, false, hovering);
            remove.RowHovered = hovering;
        });
        button.Click += (_, _) => open();
        AutomationProperties.SetName(button, name);
        var layers = new Grid();
        layers.Children.Add(button);
        layers.Children.Add(remove);
        return layers;
    }
}

/// One saved session's report, read from disk.
public sealed class HistoryDetailView : UserControl
{
    private readonly AppModel app;
    private readonly string sessionID;
    private ReportDocument? document;
    private string? loadProblem;
    private bool isWriting;
    private string? writeProblem;
    private ReportCostEstimate? estimate;
    private bool started;

    public HistoryDetailView(AppModel app, string sessionID)
    {
        this.app = app;
        this.sessionID = sessionID;
        Focusable = false;
        Render();
        AttachedToVisualTree += (_, _) =>
        {
            if (started) return;
            started = true;
            _ = Load();
        };
    }

    private void Render()
    {
        if (document is { } doc)
        {
            Content = new ReportView(doc, new ReportActions(
                BackTitle: app.BackTitle, Back: app.Back,
                PractiseAgain: doc.IsDesign ? (app.SystemDesign.Listing(doc.Problem.Id) is null ? null : () => app.OpenSystemDesign(doc.Problem.Id))
                    : app.Entry(doc.Problem.Id) is null ? null
                    : doc.IsLearn ? () => app.PractiseNow(doc.Problem.Id, doc.Language)
                    : () => app.PractiseAgain(doc.Problem.Id, doc.SessionID),
                InterviewOnThis: !doc.IsLearn ? null
                    : doc.IsDesign ? (app.SystemDesign.Listing(doc.Problem.Id) is null ? null : () => app.StartSystemDesignSession(doc.Problem.Id, SessionKind.Interview))
                    : app.Entry(doc.Problem.Id) is null ? null
                    : () => app.InterviewOn(doc.Problem.Id),
                WriteReport: Write, IsWritingReport: isWriting, WriteProblem: writeProblem,
                FailureCard: doc.Outcome?.ReportFailure is { } failure
                    ? new ReportFailureCard(
                        failure, app, app.Settings.Models.Report, isWriting, writeProblem, () => _ = Write(),
                        switched => _ = Write(), app.UsesPlan)
                    : null,
                Estimate: doc.Report is null ? app.Planned(estimate, doc.IsLearn) : null,
                SkillHistory: () => app.SkillHistory(doc.Format, doc.DesignRound, before: doc.StartedAt),
                EarlierScores: () => app.EarlierInterviewScores(doc.SessionID, doc.StartedAt, doc.Problem.Id),
                ReferenceFigure: () => app.ReferenceFigure(doc)));
        }
        else if (loadProblem is not null)
        {
            var bar = new Grid { Height = 48, Margin = new Thickness(14, 0, 14, 0) };
            bar.Children.Add(new BackButton(app) { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center });
            var column = new Grid();
            column.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            column.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            column.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
            var empty = new EmptyDetail("Couldn't open this session", "exclamationmark.triangle", loadProblem);
            var line = Hairline.Make();
            Grid.SetRow(line, 1);
            Grid.SetRow(empty, 2);
            column.Children.Add(bar);
            column.Children.Add(line);
            column.Children.Add(empty);
            Content = column;
        }
        else
        {
            Content = new LoadingSkeleton(LoadingSkeleton.ShapeType.Page);
        }
    }

    private async Task Load()
    {
        var store = app.Store;
        var id = sessionID;
        try
        {
            var (saved, built) = await Task.Run(() =>
            {
                var s = store.Load(id);
                return (s, new ReportDocument(s));
            });
            document = built;
            if (saved.Report is null && saved.Summary is null && saved.ReportInput is { } input)
            {
                estimate = app.EstimateReport(input);
                if (estimate?.Price is ReportCostEstimate.PriceType.OnPlan) await app.RefreshPlan();
            }
        }
        catch (Exception error)
        {
            loadProblem = error.Message;
        }
        Render();
    }

    private async Task Write()
    {
        if (isWriting) return;
        isWriting = true;
        writeProblem = null;
        Render();
        try
        {
            await app.WriteReport(sessionID);
            await Load();
            app.ReloadHistory();
        }
        catch (Exception error)
        {
            await Load();
            writeProblem = document?.Outcome?.ReportFailure is null ? error.Message : null;
        }
        isWriting = false;
        Render();
    }
}

/// The report in the room's window, once the interview has finished: what was saved, or the result kept in memory when it couldn't be.
public sealed class FinishedInterviewView : UserControl
{
    private readonly InterviewModel model;
    private readonly AppModel app;
    private readonly ContentControl banner = new() { HorizontalAlignment = HorizontalAlignment.Center, MaxWidth = 720 };
    private readonly ContentControl body = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private bool? wasAsking;

    public FinishedInterviewView(InterviewModel model, AppModel app)
    {
        this.model = model;
        this.app = app;
        Focusable = false;
        var column = new Grid { Margin = new Thickness(0, Metrics.ToolbarHeight, 0, 0) };
        column.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        column.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        column.Children.Add(banner);
        var panel = PanelLook.Panel(body);
        panel.Margin = new Thickness(Metrics.Gutter, 0, Metrics.Gutter, Metrics.Gutter);
        Grid.SetRow(panel, 1);
        column.Children.Add(panel);
        var title = Ui.Text(model.State.Problem.Title, 12.5, Palette.Label2, FontWeight.Medium);
        title.MaxLines = 1;
        title.TextTrimming = TextTrimming.CharacterEllipsis;
        title.VerticalAlignment = VerticalAlignment.Center;
        var mark = Ui.Row(8, new BrandMark(15) { VerticalAlignment = VerticalAlignment.Center }, title);
        mark.Height = Metrics.ToolbarHeight;
        mark.Margin = new Thickness(18, 0, 0, 0);
        mark.HorizontalAlignment = HorizontalAlignment.Left;
        mark.VerticalAlignment = VerticalAlignment.Top;
        mark.IsHitTestVisible = false;
        var root = new Grid { Background = Palette.Base };
        root.Children.Add(column);
        root.Children.Add(mark);
        Content = root;
        Render();
        AttachedToVisualTree += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            model.PropertyChanged += Changed;
            app.PropertyChanged -= AppChanged;
            app.PropertyChanged += AppChanged;
            Render();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            app.PropertyChanged -= AppChanged;
        };
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(InterviewModel.State):
            case nameof(InterviewModel.SavedSession):
            case nameof(InterviewModel.SavedDocument):
            case nameof(InterviewModel.ReportLoadProblem):
            case nameof(InterviewModel.ReportRetryProblem):
            case nameof(InterviewModel.IsRetryingReport):
            case nameof(InterviewModel.ReportWrittenAgain):
            case nameof(InterviewModel.ReportChoice):
            case nameof(InterviewModel.Failures):
                Render();
                break;
        }
    }

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.Plan) or nameof(AppModel.Settings)) Render();
    }

    private void Render()
    {
        var problems = new List<string>(model.State.SaveProblems);
        if (model.ReportLoadProblem is { } loadProblem) problems.Add(loadProblem);
        banner.Content = problems.Count == 0 ? null : Banner(string.Join("\n", problems) + "\nShowing the report kept in memory; it isn't in History.");
        if (model.ReportDocument is { } document)
        {
            var estimate = app.Planned(model.ReportEstimate, model.IsLearn);
            var id = document.Problem.Id;
            Action? practiseAgain = document.IsDesign ? () =>
                {
                    app.LeaveRoomQuietly();
                    app.OpenSystemDesign(id);
                }
                : document.IsLearn && !document.IsRandom ? () => app.PractiseNow(id, document.Language) : null;
            Action? interviewOnThis = document.IsLearn && document.IsDesign ? () =>
                {
                    app.LeaveRoomQuietly();
                    app.StartSystemDesignSession(id, SessionKind.Interview);
                }
                : document.IsLearn && !document.IsRandom ? () => app.InterviewOn(id) : null;
            body.Content = new ReportView(document, new ReportActions(
                BackTitle: "History", Back: () => app.LeaveRoom(),
                PractiseAgain: practiseAgain,
                InterviewOnThis: interviewOnThis,
                WriteReport: model.RetryReport, IsWritingReport: model.IsRetryingReport, WriteProblem: model.ReportRetryProblem,
                FailureCard: model.ReportFailure is { } failure
                    ? new ReportFailureCard(
                        failure, app, model.Failures.Models[ModelRole.Report], model.IsRetryingReport || model.Failures.IsSwitching, model.Failures.Problem,
                        () => _ = model.RetryReport(), choice => model.SwitchModel(ModelRole.Report, choice), model.RunsOnPlan && app.UsesPlan)
                    : null,
                ChoiceCard: model.IsAskingForReport
                    ? new ReportChoiceCard(model.Setup.InterviewerName, estimate, () => _ = model.ChooseWriteReport(), model.ChooseSkipReport, learn: model.IsLearn)
                    : null,
                Estimate: estimate, MissingReason: model.MissingReportReason,
                SkillHistory: () => app.SkillHistory(document.Format, document.DesignRound, before: document.StartedAt),
                EarlierScores: () => app.EarlierInterviewScores(document.SessionID, document.StartedAt, document.Problem.Id),
                ReferenceFigure: () => app.ReferenceFigure(document)));
        }
        else
        {
            var orb = new SamOrb(SamOrb.MoodType.Thinking, 56) { HorizontalAlignment = HorizontalAlignment.Center };
            var words = Ui.Text(model.Setup.IsLearn ? "Opening the summary…" : "Opening the report…", 13, Palette.Label2);
            words.HorizontalAlignment = HorizontalAlignment.Center;
            var waiting = Ui.Column(18, orb, words);
            waiting.HorizontalAlignment = HorizontalAlignment.Center;
            waiting.VerticalAlignment = VerticalAlignment.Center;
            body.Content = waiting;
        }
        var asking = model.IsAskingForReport;
        if (asking == wasAsking) return;
        wasAsking = asking;
        if (asking && model.ReportEstimate?.Price is ReportCostEstimate.PriceType.OnPlan) _ = app.RefreshPlan();
    }

    private static Control Banner(string text)
    {
        var glyph = Ui.Image("exclamationmark.triangle.fill", 12.5, Palette.Warning);
        glyph.VerticalAlignment = VerticalAlignment.Top;
        var words = ReportText.Wrapped(text, 12.5, Palette.Label, selectable: true);
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.Children.Add(glyph);
        Grid.SetColumn(words, 1);
        row.Children.Add(words);
        return new Border
        {
            Padding = new Thickness(14, 10, 14, 10),
            CornerRadius = new CornerRadius(10),
            Background = Palette.Raised,
            BorderBrush = Palette.Faded(Palette.Warning, 0.35),
            BorderThickness = new Thickness(1),
            Child = row,
            Margin = new Thickness(12, 8, 12, 8),
        };
    }
}
