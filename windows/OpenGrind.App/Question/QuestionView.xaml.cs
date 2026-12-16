// Ported whole. Under OG_PURE (OpenGrind.App.Tests) only `QuestionPageSource` is compiled.
#if !OG_PURE
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using OpenGrind.Core;
using OpenGrind.Dossier;
#endif
using OpenGrind.Session;

namespace OpenGrind.App;

#if !OG_PURE

/// A question's page: what it is and the ways into it, its solution among them, then its tabs (the statement, who asked it and when, your
/// attempts), and beside them your status, its lists, the variants asked and related questions.
///
/// The header and the tabs stay put; each tab and the side panel scroll on their own, so the rule between them runs the panel's full
/// height.
public sealed partial class QuestionView : UserControl
{
    private readonly AppModel app;
    private readonly string id;
    private QuestionTabRequest.Tab tab;
    private readonly QuestionPageData page = new();
    /// Opens the solution across the window, at the place it was left: the Solution tile offers to continue there.
    private readonly SolutionOpener opener;
    private ResizableSplit? split;
    /// The split, made once: it holds `main` and `side`, which a second split couldn't take while the first still has them (a catalog
    /// fill finishing under an open page builds it again).
    private ResizableSplit? made;
    /// A Codebase question's held-back file, read once Solution is pressed and kept while the page is open: pressed again, it opens
    /// at once.
    private Task<CodebaseHeldBack>? heldBack;
    private readonly ContentPresenter main = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly ContentPresenter side = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private QuestionTabBar? tabBar;
    /// Each tab has its own scroll view, kept once it has been shown, so it stays where it was left.
    private readonly Grid tabPages = new();
    private readonly Dictionary<QuestionTabRequest.Tab, ScrollViewer> scrollers = [];
    /// The Asked at window each kept tab was drawn with: one chosen on another tab draws it again when it shows.
    private readonly Dictionary<QuestionTabRequest.Tab, EvidenceWindow> drawnWindow = [];

    public QuestionView(AppModel app, string id)
    {
        this.app = app;
        this.id = id;
        InitializeComponent();
        tab = QuestionTabRequest.Parse(app.Memo("tab")) ?? QuestionTabRequest.Tab.Problem;
        opener = new SolutionOpener(new SolutionPlace(app));
        // The tour picks a tab; otherwise the page keeps the one you chose.
        if (QuestionTabRequest.Shared.TabValue is { } requested) tab = requested;
        Build();
        page.PropertyChanged += (_, _) =>
        {
            Refresh();
            // Asked for before the question was read: it opens now.
            if (app.Entry(id) is not { } entry) return;
            opener.Proceed(Source(entry), app);
            ShowSolutionTile(entry);
        };
        opener.PropertyChanged += (_, _) => { if (app.Entry(id) is { } entry) ShowSolutionTile(entry); };
        SolutionRequests.Attach(this, app, opener, ReadSolution);
        QuestionTabRequest.Shared.PropertyChanged += Requested;
        app.PropertyChanged += Changed;
        Unloaded += (_, _) =>
        {
            QuestionTabRequest.Shared.PropertyChanged -= Requested;
            app.PropertyChanged -= Changed;
        };
        _ = page.Load(app, id);
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppModel.CatalogRevision)) Build();
        // Flag's button and the line under the summary say where a flag stands.
        else if (AppModel.FlagStateMayHaveChanged(e.PropertyName) && app.Entry(id) is { } entry && Head.Content is QuestionHeader) Head.Content = MakeHeader(entry);
        // A session saved or deleted: the attempts, their count, the status line and the start strip's nudge read History.
        else if (IsLoaded && e.PropertyName == nameof(AppModel.History) && app.Entry(id) is { } listed && Head.Content is QuestionHeader)
        {
            Head.Content = MakeHeader(listed);
            // Only the Attempts tab lists them: any other tab's page stays as it is drawn.
            if (scrollers.ContainsKey(QuestionTabRequest.Tab.Attempts)) Draw(listed, QuestionTabRequest.Tab.Attempts);
            tabBar?.Count(Counts());
            RefreshSide(listed);
        }
        // A room opens or closes over the page, or Practice is opening: what can start changes, and what Practice says with it (Continue, while
        // a Build question's work waits there).
        else if (IsLoaded && StartTile.MayHaveChanged(e.PropertyName) && app.Entry(id) is { } left) ShowSolutionTile(left);
        // Back from the whole window: the Solution tile offers to continue from the step the window was on.
        else if (IsLoaded && e.PropertyName == nameof(AppModel.FullSolution) && app.FullSolution is null && app.Entry(id) is { } read) ShowSolutionTile(read);
        // The brief names files and methods, so it follows the language the room would open in.
        if (e.PropertyName == nameof(AppModel.Settings) && page.Codebase is { } codebase && app.CodebaseLanguage(codebase) != page.CodebaseLanguage)
        {
            page.CodebaseLanguage = app.CodebaseLanguage(codebase);
        }
    }

    private void Requested(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(QuestionTabRequest.TabValue) && QuestionTabRequest.Shared.TabValue is { } requested) Choose(requested);
        if (e.PropertyName == nameof(QuestionTabRequest.ShowsTapSheet) && QuestionTabRequest.Shared.ShowsTapSheet) PresentTapSheet();
    }

    private void Build()
    {
        Header.Content = new PageHeader(app, actions: new DeckBar(app, id));
        if (app.Entry(id) is not { } entry)
        {
            Head.Content = null;
            TabBar.Content = null;
            split = null;
            Body.Content = new EmptyNote("questionmark.square.dashed", "This question isn't here", "It may have been renamed or removed since this page was opened.")
            {
                Margin = new Thickness(0, 60, 0, 0), VerticalAlignment = VerticalAlignment.Top,
            };
            return;
        }
        Head.Content = MakeHeader(entry);
        tabBar = new QuestionTabBar(tab, Counts(), Choose);
        TabBar.Content = tabBar;
        made ??= new ResizableSplit(SidePanelWidth.QuestionSide, main, side, () => app.Defaults.QuestionSideWidth, width =>
        {
            app.Defaults.QuestionSideWidth = width;
            if (!app.Options.IsTour) app.Defaults.Save();
        }, name: "the side panel", trailing: true, hairline: true);
        split = made;
        Body.Content = split;
        Refresh();
    }

    private void Choose(QuestionTabRequest.Tab chosen)
    {
        tab = chosen;
        app.SetMemo("tab", QuestionTabRequest.RawValue(tab));
        if (tabBar is not null) tabBar.Selected = tab;
        if (app.Entry(id) is not { } entry || split is null) return;
        tabBar?.Count(Counts());
        Show(entry);
    }

    /// The tab's content and the side panel, as the page's data stands.
    private void Refresh()
    {
        if (app.Entry(id) is not { } entry || split is null) return;
        tabBar?.Count(Counts());
        // Every kept tab is drawn again as the page's data stands.
        foreach (var item in scrollers.Keys) Draw(entry, item);
        Show(entry);
        RefreshSide(entry);
    }

    /// The chosen tab's scroll view, made the first time it is shown. The others are Collapsed, never removed, so each keeps its place.
    private void Show(CatalogEntry entry)
    {
        if (!scrollers.ContainsKey(tab))
        {
            scrollers[tab] = new ScrollViewer
            {
                HorizontalScrollMode = ScrollMode.Disabled, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            };
            tabPages.Children.Add(scrollers[tab]);
            Draw(entry, tab);
        }
        else if (drawnWindow[tab] != QuestionAskedAtTab.StoredWindow(app)) Draw(entry, tab);
        foreach (var (item, scroller) in scrollers) scroller.Visibility = item == tab ? Visibility.Visible : Visibility.Collapsed;
        main.Content = tabPages;
    }

    private void Draw(CatalogEntry entry, QuestionTabRequest.Tab item)
    {
        var content = TabContent(entry, item);
        content.Margin = new Thickness(26, 22, 26, 32);
        scrollers[item].Content = content;
        drawnWindow[item] = QuestionAskedAtTab.StoredWindow(app);
    }

    /// Your status, the lists, the variants asked and related questions beside the tab.
    private void RefreshSide(CatalogEntry entry)
    {
        var panel = new QuestionSidePanel(app, entry, page.Sightings) { Margin = new Thickness(20, 22, 20, 22) };
        side.Content = new ScrollViewer { Content = panel, HorizontalScrollMode = ScrollMode.Disabled, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
    }

    private QuestionHeader MakeHeader(CatalogEntry entry)
    {
        var header = new QuestionHeader(app, entry, !entry.IsBuild && !entry.IsCodebase);
        header.ShowSolution(SolutionTile(entry), ResumesAt(entry));
        return header;
    }

    private void ShowSolutionTile(CatalogEntry entry) => (Head.Content as QuestionHeader)?.ShowSolution(SolutionTile(entry), ResumesAt(entry));

    /// The step the Solution tile offers to continue at, in the format it would open in now.
    private string? ResumesAt(CatalogEntry entry) => opener.Place.ResumesAt is null ? null : opener.Place.Resumes(app.SolutionFormat(entry));

    private void ReadSolution()
    {
        if (app.Entry(id) is not { } entry) return;
        // A question that didn't open is tried again: the tile is how it is asked for.
        if (Source(entry) is SolutionOpener.Source.Failed && !app.IsPageCovered) Retry();
        opener.Place.StartAgain(app.SolutionFormat(entry));
        opener.Open(Source(entry), app);
    }

    private SolutionOpener.Source Source(CatalogEntry entry) => QuestionSolutions.Source(app, entry, page, opener.Place, LoadHeldBack);

    /// The strip's Solution tile; null where there is nothing to read.
    private SolutionTile? SolutionTile(CatalogEntry entry) => Source(entry) switch
    {
        SolutionOpener.Source.None => null,
        // Already asked for, it shows its spinner while the question is read. One that didn't open can be asked for again, and Ctrl+R is the
        // tile's.
        var source => new SolutionTile(ReadSolution, source is SolutionOpener.Source.Reading && !opener.IsOpening, opener.IsOpening, opener.Failure),
    };

    private void Retry() => _ = page.Load(app, id);

    /// What the Codebase question holds back, read the first time it is asked for, and again only after a read that failed.
    private Task<CodebaseHeldBack> LoadHeldBack()
    {
        if (heldBack is null || heldBack.IsFaulted || heldBack.IsCanceled) heldBack = app.CodebaseHeldBackLoader(id)();
        return heldBack;
    }

    private Dictionary<QuestionTabRequest.Tab, int> Counts() => new()
    {
        [QuestionTabRequest.Tab.AskedAt] = QuestionAskedAtTab.TabCount(app.QuestionEvidenceFor(id), QuestionAskedAtTab.StoredWindow(app)),
        [QuestionTabRequest.Tab.Attempts] = QuestionAttempts.Rows(app.History, id).Count,
    };

    private FrameworkElement TabContent(CatalogEntry entry, QuestionTabRequest.Tab tab) => tab switch
    {
        QuestionTabRequest.Tab.Problem => new ProblemAndAskedAt(new QuestionProblemTab(entry, page, Retry), new QuestionAskedAtTab(app, id, page.Sightings, PresentTapSheet)),
        QuestionTabRequest.Tab.AskedAt => new QuestionAskedAtTab(app, id, page.Sightings, PresentTapSheet),
        QuestionTabRequest.Tab.Attempts => new QuestionAttemptsTab(app, entry),
        _ => new Grid(),
    };

    /// What "I was asked this too" has been given, kept while the page is open.
    private readonly TapDraft tapDraft = new();

    private async void PresentTapSheet()
    {
        var sheet = new QuestionTapSheet(app, id, tapDraft) { XamlRoot = XamlRoot };
        await sheet.ShowAsync();
        QuestionTabRequest.Shared.ShowsTapSheet = false;
    }
}

/// What the page reads once it opens: the sightings, the question as published, the dossier (statement with its examples, figures and
/// constraints). If the question can't be read the page says why and offers to try again.
public sealed class QuestionPageData : Observable
{
    /// Why the question couldn't be opened.
    /// `Message`: what went wrong, or what to do about it, in a sentence.
    public abstract record Failure(string Message)
    {
        /// Not on this PC, and the server couldn't be reached.
        public sealed record NotDownloaded() : Failure("Connect to the internet to open it.");
        public sealed record Other(string Message) : Failure(Message);

        public static Failure Of(Exception error) => error is ProblemLibraryError.NotDownloaded ? new NotDownloaded() : new Other(error.Message);
    }

    public List<Sighting>? Sightings { get; private set; }
    public CatalogQuestion? Question { get; private set; }
    public ProblemDossier? Dossier { get; private set; }
    /// A Codebase question as the room may read it: its brief for the page, with its names not yet filled in.
    public CodebaseQuestion? Codebase { get; private set; }
    /// The language the brief reads in: the one the room would open in, which follows the last language chosen in a room.
    private CodeLanguage? codebaseLanguage;
    public CodeLanguage? CodebaseLanguage { get => codebaseLanguage; set => Set(ref codebaseLanguage, value); }
    public Failure? FailureValue { get; private set; }
    public bool IsLoading { get; private set; } = true;
    /// When the page last began to load: its statement's skeleton keeps the one wait before it shows, through both steps.
    private DateTimeOffset loadStarted = DateTimeOffset.Now;

    public async Task Load(AppModel app, string id)
    {
        loadStarted = DateTimeOffset.Now;
        // The page opens loading: only a retry has anything to put back. Each change draws the tab and the side panel again.
        if (!IsLoading || FailureValue is not null)
        {
            IsLoading = true;
            FailureValue = null;
            Changed(nameof(IsLoading));
        }
        // A tour's picture of the page as a slow machine shows it.
        if (app.LoadingHold == LoadingHold.Content) return;
        var isListed = app.Entry(id) is not null;
        try { await app.EnsureQuestion(id); }
        catch (Exception e) { FailureValue = Failure.Of(e); }
        Sightings = await app.Sightings(id, fetch: false);
        if (FailureValue is null && QuestionPageSource.Of(app.Entry(id)) == QuestionPageSource.Codebase)
        {
            try
            {
                // The brief names files and methods, so the page reads it in the language the room would open in.
                var read = await app.LoadCodebaseQuestion(id);
                Codebase = read;
                codebaseLanguage = app.CodebaseLanguage(read);
            }
            catch (Exception e) { FailureValue = Failure.Of(e); }
        }
        else if (FailureValue is null)
        {
            try { Question = await app.LoadCatalogQuestion(id, fetch: false); }
            catch (Exception e)
            {
                // A question the catalog lists must have its page.
                Question = null;
                if (isListed) FailureValue = Failure.Of(e);
            }
            if (FailureValue is null && app.Entry(id)?.IsPlayable == true)
            {
                try { Dossier = await app.LoadDossier(id, fetch: false); } catch { Dossier = null; }
            }
        }
        if (FailureValue is not null)
        {
            Question = null;
            Dossier = null;
            Codebase = null;
        }
        IsLoading = false;
        Changed(nameof(IsLoading));
    }

    /// How long the statement's skeleton still waits before it shows (`LoadingTiming.AppearsAfter`, counted from the load's start), so a page
    /// that reads its question and draws its statement quickly never flashes one.
    public double SkeletonDelay => Math.Max(0, LoadingTiming.AppearsAfter - (DateTimeOffset.Now - loadStarted).TotalSeconds);

    /// The statement as the setup's peek draws it, from the dossier when there is one.
    public StatementContent? Statement
    {
        get
        {
            // A Build question's examples belong to its stages, which the page mustn't show ahead of the room.
            if (Codebase is { } codebase)
            {
                return new StatementContent(markdown: (CodebaseLanguage is { } language ? codebase.Rendered(language) : codebase).Statement);
            }
            if (Dossier is { } dossier) return dossier.IsBuild ? new StatementContent(markdown: dossier.Statement) : new StatementContent(dossier);
            if (Question?.Statement is { Length: > 0 } text) return new StatementContent(markdown: text);
            return null;
        }
    }
}
#endif

/// Which file a question's page reads: a Codebase question's own, or the catalog question every other kind is. A Codebase app task's tests
/// aren't a catalog question's, so it can't be read as one. Pure, so a test loads every listed question the way its page does.
public enum QuestionPageSource
{
    Codebase,
    CatalogQuestion,
}

public static class QuestionPageSources
{
    extension(QuestionPageSource)
    {
        public static QuestionPageSource Of(CatalogEntry? entry) => entry?.IsCodebase == true ? QuestionPageSource.Codebase : QuestionPageSource.CatalogQuestion;
    }
}

#if !OG_PURE
/// The question's Overview: what is asked, in one sentence, read before the tiles and the statement. The rooms show the same sentence at
/// the top of their statement (`StatementHTML`).
public static class QuestionOverview
{
    public static Border Make(string text)
    {
        var words = Ui.Text(text, 15.5, Palette.Label, FontWeights.Medium);
        words.TextWrapping = TextWrapping.Wrap;
        words.IsTextSelectionEnabled = true;
        return new Border
        {
            Child = Ui.Column(5, new SectionLabel("Overview", Palette.AccentText), words),
            Padding = new Thickness(16, 11, 16, 12),
            CornerRadius = new CornerRadius(10),
            Background = Palette.AccentTint,
            BorderBrush = Palette.AccentTint,
            BorderThickness = new Thickness(1),
        };
    }
}

/// Difficulty, catalog status and (on request) topics; the title and the Overview (or the summary); Practice, Solution, Learn and
/// Interview as a strip of tiles.
public sealed partial class QuestionHeader : UserControl
{
    private readonly AppModel app;
    private readonly CatalogEntry entry;
    private readonly bool hintsFirst;
    private readonly StackPanel topics = new() { Orientation = Orientation.Horizontal, Spacing = 8 };
    private readonly ContentPresenter strip = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(0, 16, 0, 0) };
    /// What the strip on screen says of the solution, of Practice and of what can start. The same again draws nothing.
    private (bool, bool, bool, string?, string?, string, bool, string?)? shown;

    public QuestionHeader(AppModel app, CatalogEntry entry, bool hintsFirst)
    {
        this.hintsFirst = hintsFirst;
        this.app = app;
        this.entry = entry;
        var flagSubject = app.FlagSubject(entry.Id);
        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var tags = Ui.Row(8, new DifficultyPill(entry.Difficulty));
        if (QuestionStatusTag.Make(entry.Status) is { } status) tags.Children.Add(status);
        if (entry.OffersAI) tags.Children.Add(new WithAIMark());
        tags.Children.Add(topics);
        foreach (FrameworkElement child in tags.Children) child.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(tags);
        var actions = Ui.Row(0);
        actions.VerticalAlignment = VerticalAlignment.Center;
        if (flagSubject is not null) actions.Children.Add(new QuestionFlagButton(app, flagSubject, flushTrailing: entry.Topics.Count == 0));
        if (entry.Topics.Count > 0) actions.Children.Add(TopicsButton());
        Grid.SetColumn(actions, 2);
        row.Children.Add(actions);
        ShowTopics();

        // The formats are chosen on the start sheet, beside the session they run as.
        var title = TitleBlock(flagSubject);
        title.MaxWidth = 720;
        title.HorizontalAlignment = HorizontalAlignment.Left;
        title.Margin = new Thickness(0, 12, 0, 0);
        Content = Ui.Column(0, row, title, strip);
        IsTabStop = false;
    }

    /// The strip of tiles with the solution as it stands: still being read, there to open, loading, or none.
    public void ShowSolution(SolutionTile? solution, string? resumesAt)
    {
        var now = (solution is not null, solution?.IsReading == true, solution?.IsOpening == true, solution?.Failure, resumesAt, PracticeTitle,
            app.CanStartSomethingNew, app.PracticeOpening);
        if (now == shown) return;
        shown = now;
        var next = StartStrip(solution, resumesAt);
        next.TakeKeyboard(strip.Content as SessionStartStrip);
        strip.Content = next;
    }

    private UIElement TopicsButton()
    {
        var glyph = Ui.Image(app.Defaults.ShowTopics ? "eye.slash" : "eye", 11, Palette.Label2);
        var words = OpenGrindButton.Words(app.Defaults.ShowTopics ? "Hide topics" : "Show topics", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
        var button = new OpenGrindButton(Ui.Row(5, glyph, words), OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)
        {
            // Flush at the trailing edge: the words stop on the page's margin.
            Margin = new Thickness(0, 0, -OpenGrindButton.Inset(OpenGrindButton.Size.Small), 0),
        };
        button.Help("Topics can give the approach away");
        button.Click += (_, _) => app.ToggleShowTopics();
        // The button and Ctrl+Alt+T (the Mac's View → Show topics, ⌥⌘T) both flip it; the page follows either.
        WhileShown.Attach(this, app, (_, e) =>
        {
            if (e.PropertyName != nameof(AppModel.ShowTopics)) return;
            glyph.Text = Symbols.Glyph(app.Defaults.ShowTopics ? "eye.slash" : "eye");
            words.Text = app.Defaults.ShowTopics ? "Hide topics" : "Show topics";
            ShowTopics();
        });
        return button;
    }

    private void ShowTopics()
    {
        topics.Children.Clear();
        if (!app.Defaults.ShowTopics) return;
        foreach (var topic in entry.Topics)
        {
            var tag = new Tag(app.TopicName(topic)) { VerticalAlignment = VerticalAlignment.Center, Opacity = 0 };
            tag.Help(app.TopicGroupName(topic));
            Motion.Ease(tag, TimeSpan.FromMilliseconds(150));
            topics.Children.Add(tag);
            tag.Opacity = 1;
        }
    }

    private StackPanel TitleBlock(QuestionFlagSubject? flagSubject)
    {
        var title = new TextBlock { Text = entry.Title, Foreground = Palette.Label, TextWrapping = TextWrapping.Wrap, IsTextSelectionEnabled = true };
        Font.Display(title, 30, FontWeights.Bold);
        var column = Ui.Column(7, title);
        if (entry.Overview is { } overview)
        {
            var card = QuestionOverview.Make(overview);
            card.Margin = new Thickness(0, 7, 0, 0);
            column.Children.Add(card);
        }
        else if (entry.Summary.Length > 0)
        {
            var summary = Ui.Text(entry.Summary, 13.5, Palette.Label2);
            summary.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(summary);
        }
        if (flagSubject is not null && QuestionFlagLine.Make(app, flagSubject) is { } line) column.Children.Add(line);
        if (!entry.IsPlayable)
        {
            var info = Ui.Image("info.circle", 12, Palette.Warning);
            var words = Ui.Text("Seen in interviews, not written up yet.", 12, Palette.Label2);
            words.TextWrapping = TextWrapping.Wrap;
            var note = Ui.Row(6, info, words);
            note.Margin = new Thickness(0, 2, 0, 0);
            column.Children.Add(note);
        }
        return column;
    }

    /// "Continue" while the format a Build question opens on has unfinished work.
    private string PracticeTitle =>
        app.BuildFormatFor(entry.Id, entry.Formats) is { } format && app.HasBuildDraft(entry.Id, format) ? "Continue" : "Practice";

    /// Practice, Solution, Learn, Interview. Practice is always there, greyed with its reason when the question isn't written up. A
    /// session's tile opens the start sheet with that session chosen; Solution opens the reader.
    private SessionStartStrip StartStrip(SolutionTile? solution, string? resumesAt)
    {
        var kinds = SessionKind.AllCases.Where(kind => kind == SessionKind.Practice || (kind != SessionKind.Help && entry.Supports(kind))).ToList();
        var rows = QuestionAttempts.Rows(app.History, entry.Id).Select(e => e.Kind).ToList();
        var nudge = entry.IsPlayable ? StartNudge.Next(app.Status(entry.Id), rows, entry.Supports) : null;
        return new SessionStartStrip(
            kinds, new StartTileFacts { Interviewer = app.InterviewerName, OffersAI = entry.OffersAI, HintsFirst = hintsFirst, ResumesAt = resumesAt },
            solution, kind => app.StartSession(entry.Id, kind), PracticeTitle, practiceIsOpening: app.PracticeOpening == entry.Id,
            canStart: entry.IsPlayable && app.CanStartSomethingNew && app.PracticeOpening is null, nudge: nudge,
            help: _ => !entry.IsPlayable ? "Not written up yet, so it can't be practiced" : !app.CanStartSomethingNew ? "Finish the session that's open first" : null);
    }
}

/// The page's tabs, the one chosen underlined, with the counts that say what is behind them.
public sealed partial class QuestionTabBar : Grid
{
    private readonly Dictionary<QuestionTabRequest.Tab, UnderlineTabButton> buttons = [];
    private readonly StackPanel row = new() { Orientation = Orientation.Horizontal, Spacing = 22, Padding = new Thickness(26, 0, 26, 0) };
    private readonly Dictionary<QuestionTabRequest.Tab, Border> lines = [];
    private readonly List<QuestionTabRequest.Tab> tabs;
    private readonly Action<QuestionTabRequest.Tab> choose;
    private QuestionTabRequest.Tab selected;

    public QuestionTabBar(QuestionTabRequest.Tab tab, Dictionary<QuestionTabRequest.Tab, int> counts, Action<QuestionTabRequest.Tab> choose, List<QuestionTabRequest.Tab>? tabs = null)
    {
        selected = tab;
        this.choose = choose;
        this.tabs = tabs ?? QuestionTabRequest.AllCases;
        Children.Add(row);
        // It stops where the page's content stops, as every other rule does.
        var rule = Hairline.Make();
        rule.VerticalAlignment = VerticalAlignment.Bottom;
        rule.Margin = new Thickness(Metrics.PageMargin, 0, Metrics.PageMargin, 0);
        Children.Add(rule);
        Count(counts);
    }

    public QuestionTabRequest.Tab Selected
    {
        get => selected;
        set
        {
            selected = value;
            foreach (var (tab, button) in buttons) button.Selected = tab == value;
            foreach (var (tab, line) in lines) line.Opacity = tab == value ? 1 : 0;
        }
    }

    /// The tabs again, with these counts.
    public void Count(Dictionary<QuestionTabRequest.Tab, int> counts)
    {
        row.Children.Clear();
        buttons.Clear();
        lines.Clear();
        foreach (var item in tabs)
        {
            var button = new UnderlineTabButton(item.Title(), item == selected, () =>
            {
                Selected = item;
                choose(item);
            }, counts.TryGetValue(item, out var n) ? n : null);
            // The accent line under the chosen tab is the row's: the button is the label.
            var line = new Border
            {
                Height = 2, CornerRadius = new CornerRadius(1), Background = Palette.AccentColor, VerticalAlignment = VerticalAlignment.Bottom,
                Opacity = item == selected ? 1 : 0, IsHitTestVisible = false,
            };
            var cell = new Grid();
            cell.Children.Add(button);
            cell.Children.Add(line);
            buttons[item] = button;
            lines[item] = line;
            row.Children.Add(cell);
        }
    }
}

public static class QuestionTabTitles
{
    extension(QuestionTabRequest.Tab tab)
    {
        public string Title() => tab switch
        {
            QuestionTabRequest.Tab.Problem => "Problem",
            QuestionTabRequest.Tab.AskedAt => "Asked at",
            _ => "Attempts",
        };
    }
}

/// The statement, or why it can't be shown.
public sealed partial class QuestionProblemTab : UserControl
{
    public QuestionProblemTab(CatalogEntry entry, QuestionPageData page, Action retry)
    {
        if (page.Statement is { } statement)
        {
            // A web view has no width of its own: it takes the column's, up to the reading width, from the left.
            var column = new Grid();
            column.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MaxWidth = Metrics.ReadingWidth });
            column.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.001, GridUnitType.Star) });
            var view = new StatementView(statement, size: StatementHTML.Size.Reading);
            column.Children.Add(view);
            // The web view stays hidden until its page has drawn, which can take a second or more on a slow PC: the skeleton stays over it
            // until then, picking up the wait where the one while reading left off.
            var skeleton = new LoadingSkeleton(LoadingSkeleton.ShapeType.Text, inset: false, delay: page.SkeletonDelay) { VerticalAlignment = VerticalAlignment.Top };
            column.Children.Add(skeleton);
            view.Drawn += () => column.Children.Remove(skeleton);
            Content = column;
            HorizontalContentAlignment = HorizontalAlignment.Stretch;
        }
        else if (page.IsLoading)
        {
            Content = new LoadingSkeleton(LoadingSkeleton.ShapeType.Text, inset: false, delay: page.SkeletonDelay);
            HorizontalContentAlignment = HorizontalAlignment.Stretch;
        }
        else if (page.FailureValue is { } failure)
        {
            Content = QuestionUnavailableNote.Make(failure, retry);
        }
        else if (!entry.IsPlayable)
        {
            Content = new EmptyNote("doc.text.magnifyingglass", "No statement yet",
                "This question was seen in interviews but hasn't been written up. The Asked at tab shows what is known about it.");
        }
        else
        {
            var again = new OpenGrindButton(OpenGrindButton.Words("Try again"));
            again.Click += (_, _) => retry();
            Content = new EmptyNote("exclamationmark.triangle", "Couldn't open the statement", "The question's file on this PC has no statement that can be shown.", again);
        }
        IsTabStop = false;
    }
}

/// The statement keeps its reading width. Where the page has room for a second column, who asked it stands beside it, so a wide window
/// has something to show and nobody has to switch tabs to see it.
public sealed partial class ProblemAndAskedAt : Grid
{
    private readonly FrameworkElement problem;
    private readonly FrameworkElement askedAt;

    public ProblemAndAskedAt(FrameworkElement problem, FrameworkElement askedAt)
    {
        this.problem = problem;
        this.askedAt = askedAt;
        ColumnSpacing = QuestionColumns.Gap;
        ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        problem.VerticalAlignment = VerticalAlignment.Top;
        askedAt.VerticalAlignment = VerticalAlignment.Top;
        SetColumn(askedAt, 1);
        Children.Add(problem);
        Children.Add(askedAt);
        SizeChanged += (_, e) => Lay(e.NewSize.Width);
        Lay(0);
    }

    private void Lay(double width)
    {
        var beside = QuestionColumns.ShowsAskedAtBeside(width);
        ColumnDefinitions[0].Width = beside ? new GridLength(Metrics.ReadingWidth) : new GridLength(1, GridUnitType.Star);
        ColumnDefinitions[1].Width = beside ? new GridLength(1, GridUnitType.Star) : new GridLength(0);
        ColumnSpacing = beside ? QuestionColumns.Gap : 0;
        askedAt.Visibility = beside ? Visibility.Visible : Visibility.Collapsed;
    }
}

/// What a question's page does with a wide main column. Pure, so the rule is tested without a window.
public static class QuestionColumns
{
    public const double Gap = 40;
    /// A table of who asked it is usable from here.
    public const double BesideMinimum = 400;

    public static bool ShowsAskedAtBeside(double width) => width >= Metrics.ReadingWidth + Gap + BesideMinimum;
}

/// The question couldn't be opened: not downloaded and offline, or its file couldn't be read.
public static class QuestionUnavailableNote
{
    public static FrameworkElement Make(QuestionPageData.Failure failure, Action retry)
    {
        var again = new OpenGrindButton(OpenGrindButton.Words("Try again"));
        again.Click += (_, _) => retry();
        return failure switch
        {
            // ProblemLibraryError.NotDownloaded's sentence, split into a title and a line.
            QuestionPageData.Failure.NotDownloaded => new EmptyNote("arrow.down.circle", "This question hasn't been downloaded yet", failure.Message, again),
            QuestionPageData.Failure.Other => new EmptyNote("exclamationmark.triangle", "Couldn't open this question", failure.Message, again),
            _ => new Grid(),
        };
    }
}

/// A button on the accent's tint with its ring: a contribution, quieter than the page's one primary action ("+ I was asked this too").
public sealed partial class TintButton : PlainButton
{
    public TintButton(UIElement label, Action action)
    {
        var shape = new CornerRadius(8);
        var hover = new Border { CornerRadius = shape };
        if (label is FrameworkElement l) { l.VerticalAlignment = VerticalAlignment.Center; l.HorizontalAlignment = HorizontalAlignment.Center; }
        var face = new Grid { Height = 30, Padding = new Thickness(12, 0, 12, 0) };
        face.Children.Add(new Border { CornerRadius = shape, Background = Palette.AccentTint, Margin = new Thickness(-12, 0, -12, 0) });
        face.Children.Add(hover);
        hover.Margin = new Thickness(-12, 0, -12, 0);
        face.Children.Add(new Border { CornerRadius = shape, BorderBrush = Palette.AccentRing, BorderThickness = new Thickness(1), Margin = new Thickness(-12, 0, -12, 0) });
        face.Children.Add(label);
        Content = face;
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;
        Click += (_, _) => action();
        Hover.Track(this, (hovering, pressed) =>
        {
            hover.Background = hovering && IsEnabled ? Palette.Faded(Palette.AccentColor, 0.06) : null;
            Motion.SpringScale(this, pressed ? 0.97f : 1f);
        });
        IsEnabledChanged += (_, _) => Opacity = IsEnabled ? 1 : 0.45;
    }

    /// The words, in the tint button's face.
    public static TextBlock Words(string text)
    {
        var words = Ui.Text(text, 12.5, Palette.AccentText, FontWeights.SemiBold);
        words.MaxLines = 1;
        return words;
    }
}
#endif
