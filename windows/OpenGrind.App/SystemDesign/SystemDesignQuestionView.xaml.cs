// Ported whole.
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The line under a question's title when it has fewer ways in than most.
public static class SystemDesignPageWords
{
    public static string? Note(bool hasRooms, bool hasSolution) => (hasRooms, hasSolution) switch
    {
        (true, true) => null,
        (false, true) => "You can draw this on a board and compare it with the solution. It has no Learn or Interview.",
        (false, false) => "You can draw this on a board. It has no solution, Learn or Interview.",
        (true, false) => "It has no written solution.",
    };
}

/// A System Design question's page, the same shape as a DSA question's: what it is and the ways into it, then its tabs, and beside them
/// your status, its lists and the variants asked. Asked at is always there, as on every question. A tab with nothing to show isn't:
/// no Learn or Interview, so no attempts to list (practice isn't recorded). A question with fewer ways in says so under its title, instead of offering
/// controls that do nothing.
public sealed partial class SystemDesignQuestionView : UserControl
{
    private readonly AppModel app;
    private readonly string id;
    private QuestionTabRequest.Tab tab;
    private readonly SystemDesignQuestionPage page = new();
    /// Opens the solution across the window, at the place it was left: the Solution tile offers to continue there.
    private readonly SolutionOpener opener;
    /// Who asked it, for the Asked at tab and the variants beside the page. Null while loading.
    private List<Sighting>? sightings;
    private QuestionTabBar? tabBar;

    public SystemDesignQuestionView(AppModel app, string id)
    {
        this.app = app;
        this.id = id;
        InitializeComponent();
        tab = QuestionTabRequest.Parse(app.Memo("tab")) ?? QuestionTabRequest.Tab.Problem;
        opener = new SolutionOpener(new SolutionPlace(app));
        // The tour picks a tab; otherwise the page keeps your choice.
        if (QuestionTabRequest.Shared.TabValue is { } requested) tab = requested;
        Build();
        page.PropertyChanged += (_, _) =>
        {
            Refresh();
            // Asked for before the question was read: it opens now.
            opener.Proceed(Source(), app);
            ShowSolutionTile();
        };
        opener.PropertyChanged += (_, _) => ShowSolutionTile();
        SolutionRequests.Attach(this, app, opener, ReadSolution);
        app.PropertyChanged += Changed;
        app.SystemDesign.PropertyChanged += Listed;
        QuestionTabRequest.Shared.PropertyChanged += Requested;
        Unloaded += (_, _) =>
        {
            app.PropertyChanged -= Changed;
            app.SystemDesign.PropertyChanged -= Listed;
            QuestionTabRequest.Shared.PropertyChanged -= Requested;
        };
        _ = LoadPage();
        _ = LoadSightings();
    }

    /// The question, once the pages a first launch adds after its first screen are in.
    private async Task LoadPage()
    {
        await app.PagesReady();
        await page.Load(id, app.Repo);
    }

    private async Task LoadSightings()
    {
        sightings = await app.Sightings(id, fetch: false);
        Refresh();
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        // Again when the catalog is replaced: an update to this question shows without leaving the page.
        if (e.PropertyName == nameof(AppModel.CatalogRevision)) _ = LoadPage();
        // Flag's button and the line under the summary say where a flag stands.
        else if (AppModel.FlagStateMayHaveChanged(e.PropertyName) && app.SystemDesign.Listing(id) is { } listing && Head.Content is SystemDesignQuestionHeader)
            Head.Content = MakeHeader(listing);
        // A session saved or deleted: the attempts, their count and the start strip's nudge read History.
        else if (IsLoaded && e.PropertyName == nameof(AppModel.History) && app.SystemDesign.Listing(id) is { } listed && Head.Content is SystemDesignQuestionHeader)
        {
            Head.Content = MakeHeader(listed);
            tabBar = new QuestionTabBar(ShownTab(listed), Counts(), Choose, Tabs(listed));
            TabBar.Content = tabBar;
            // Only the Attempts tab lists them: any other tab's page stays as it is drawn.
            if (ShownTab(listed) == QuestionTabRequest.Tab.Attempts) Refresh();
        }
        // A room opens or closes over the page: what can start changes.
        else if (IsLoaded && StartTile.MayHaveChanged(e.PropertyName)) ShowSolutionTile();
        // Back from the whole window: the Solution tile offers to continue from the step the window was on.
        else if (IsLoaded && e.PropertyName == nameof(AppModel.FullSolution) && app.FullSolution is null) ShowSolutionTile();
    }

    private void Listed(object? sender, PropertyChangedEventArgs e) => Build();

    private void Requested(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(QuestionTabRequest.TabValue) && QuestionTabRequest.Shared.TabValue is { } requested) Choose(requested);
        if (e.PropertyName == nameof(QuestionTabRequest.ShowsTapSheet) && QuestionTabRequest.Shared.ShowsTapSheet) PresentTapSheet();
    }

    private void Build()
    {
        Header.Content = new PageHeader(app, actions: new DeckBar(app, id));
        if (app.SystemDesign.Listing(id) is not { } listing)
        {
            Head.Content = null;
            TabBar.Content = null;
            Body.Content = new EmptyNote("questionmark.square.dashed", "This question isn't here", "It may have been renamed or removed since this page was opened.")
            {
                Margin = new Thickness(0, 60, 0, 0), VerticalAlignment = VerticalAlignment.Top,
            };
            return;
        }
        Head.Content = MakeHeader(listing);
        tabBar = new QuestionTabBar(ShownTab(listing), Counts(), Choose, Tabs(listing));
        TabBar.Content = tabBar;
        Refresh();
    }

    private Dictionary<QuestionTabRequest.Tab, int> Counts() => new()
    {
        [QuestionTabRequest.Tab.AskedAt] = QuestionAskedAtTab.TabCount(app.QuestionEvidenceFor(id), QuestionAskedAtTab.StoredWindow(app)),
        [QuestionTabRequest.Tab.Attempts] = Attempts.Count,
    };

    private List<SessionHistoryEntry> Attempts => QuestionAttempts.Rows(app.History, id);

    private List<QuestionTabRequest.Tab> Tabs(SystemDesignListing listing)
    {
        var tabs = new List<QuestionTabRequest.Tab> { QuestionTabRequest.Tab.Problem, QuestionTabRequest.Tab.AskedAt };
        if (listing.HasRooms || Attempts.Count > 0) tabs.Add(QuestionTabRequest.Tab.Attempts);
        return tabs;
    }

    /// The tab on screen: the one chosen, or Problem when this question doesn't offer it (a remembered or requested Attempts on one with
    /// none).
    private QuestionTabRequest.Tab ShownTab(SystemDesignListing listing) => Tabs(listing).Contains(tab) ? tab : QuestionTabRequest.Tab.Problem;

    private void Choose(QuestionTabRequest.Tab chosen)
    {
        tab = chosen;
        app.SetMemo("tab", QuestionTabRequest.RawValue(tab));
        if (tabBar is not null) tabBar.Selected = chosen;
        Refresh();
    }

    private SystemDesignQuestionHeader MakeHeader(SystemDesignListing listing)
    {
        var header = new SystemDesignQuestionHeader(app, listing);
        header.ShowSolution(SolutionTile(), opener.Place.ResumesAt);
        return header;
    }

    private void ShowSolutionTile() => (Head.Content as SystemDesignQuestionHeader)?.ShowSolution(SolutionTile(), opener.Place.ResumesAt);

    private void ReadSolution()
    {
        // A question that didn't open is tried again: the tile is how it is asked for.
        if (page.ContentValue is SystemDesignQuestionPage.Content.Failed)
        {
            page.StartAgain();
            _ = page.Load(id, app.Repo);
        }
        opener.Open(Source(), app);
    }

    private SolutionOpener.Source Source()
    {
        if (app.SystemDesign.Listing(id)?.HasSolution != true) return new SolutionOpener.Source.None();
        switch (page.ContentValue)
        {
            case SystemDesignQuestionPage.Content.Failed failed:
                return new SolutionOpener.Source.Failed(failed.Message);
            case SystemDesignQuestionPage.Content.Ready { Question: var question }:
                if (question.SolutionKind is not { } kind) return new SolutionOpener.Source.None();
                return new SolutionOpener.Source.Ready(new PageSolution(question.Title, "System design", kind, opener.Place)
                {
                    Practice = () =>
                    {
                        if (!app.CanStartSomethingNew) return;
                        app.FullSolution = null;
                        app.OpenSystemDesign(id);
                    },
                });
            default:
                return new SolutionOpener.Source.Reading();
        }
    }

    /// The strip's Solution tile. The list already says whether there is one, so it is there from the start, and pressed while the question is
    /// still being read it opens as soon as it is.
    private SolutionTile? SolutionTile() =>
        app.SystemDesign.Listing(id)?.HasSolution == true ? new SolutionTile(ReadSolution, IsOpening: opener.IsOpening, Failure: opener.Failure) : null;

    private void Refresh()
    {
        if (app.SystemDesign.Listing(id) is not { } listing) return;
        tabBar?.Count(Counts());
        var shown = ShownTab(listing);
        var main = TabContent(shown);
        if (app.Entry(id) is { } entry)
        {
            // The problem is one written page; a table or a list of attempts has a use for the width.
            var width = shown is QuestionTabRequest.Tab.AskedAt or QuestionTabRequest.Tab.Attempts ? SidePanelWidth.QuestionSide : SidePanelWidth.QuestionSideOfReading;
            var panel = new QuestionSidePanel(app, entry, sightings) { Margin = new Thickness(20, 22, 20, 22) };
            var side = new ScrollViewer { Content = panel, HorizontalScrollMode = ScrollMode.Disabled, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            Body.Content = new ResizableSplit(width, main, side, () => app.Defaults.QuestionSideWidth, w =>
            {
                app.Defaults.QuestionSideWidth = w;
                if (!app.Options.IsTour) app.Defaults.Save();
            }, name: "the side panel", trailing: true, hairline: true);
        }
        else
        {
            Body.Content = main;
        }
    }

    private FrameworkElement TabContent(QuestionTabRequest.Tab shown)
    {
        switch (shown)
        {
            case QuestionTabRequest.Tab.Attempts:
                var rows = Attempts;
                FrameworkElement attempts = rows.Count == 0
                    ? new EmptyNote("clock.arrow.circlepath", "No attempts yet", "Your Learn and Interview sessions on this question will be listed here.")
                    {
                        Margin = new Thickness(0, 20, 0, 0), VerticalAlignment = VerticalAlignment.Top,
                    }
                    : new QuestionAttemptsList(app, rows);
                attempts.Margin = new Thickness(26, rows.Count == 0 ? 42 : 22, 26, 32);
                return new ScrollViewer
                {
                    Content = attempts, HorizontalScrollMode = ScrollMode.Disabled, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                    VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                };
            case QuestionTabRequest.Tab.AskedAt:
                var askedAt = new QuestionAskedAtTab(app, id, sightings, PresentTapSheet) { Margin = new Thickness(26, 22, 26, 32) };
                return new ScrollViewer { Content = askedAt, HorizontalScrollMode = ScrollMode.Disabled, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            default:
                return WhenLoaded(question => new SystemDesignPageView(page.Cached("question", () => SystemDesignChapter.QuestionPage(question)), onExpand: Expand));
        }
    }

    private FrameworkElement WhenLoaded(Func<SystemDesignQuestion, FrameworkElement> show)
    {
        switch (page.ContentValue)
        {
            case SystemDesignQuestionPage.Content.Ready ready:
                return show(ready.Question);
            case SystemDesignQuestionPage.Content.Failed failed:
                var again = new OpenGrindButton(OpenGrindButton.Words("Try again"));
                again.Click += (_, _) => _ = page.Load(id, app.Repo);
                return new EmptyNote("exclamationmark.triangle", "This question didn't open", failed.Message, again)
                {
                    Margin = new Thickness(0, 60, 0, 0), VerticalAlignment = VerticalAlignment.Top,
                };
            default:
                return new LoadingSkeleton(LoadingSkeleton.ShapeType.Text, inset: false) { Margin = new Thickness(26, 22, 26, 0) };
        }
    }

    private void Expand(ExpandedFigure figure) => Over.Content = new ExpandedFigureView(figure, () => Over.Content = null);

    /// What "I was asked this too" has been given, kept while the page is open.
    private readonly TapDraft tapDraft = new();

    private async void PresentTapSheet()
    {
        var sheet = new QuestionTapSheet(app, id, tapDraft) { XamlRoot = XamlRoot };
        await sheet.ShowAsync();
        QuestionTabRequest.Shared.ShowsTapSheet = false;
    }
}

/// What the page reads once it opens, from the catalog on this PC.
public sealed class SystemDesignQuestionPage : Observable
{
    public abstract record Content
    {
        public sealed record Loading : Content;
        public sealed record Ready(SystemDesignQuestion Question) : Content;
        public sealed record Failed(string Message) : Content;
    }

    public Content ContentValue { get; private set; } = new Content.Loading();
    /// The pages already written for the question shown: a tab switched back to doesn't write its page again. Emptied when a load brings
    /// a different question (another id, or this one updated by the catalog).
    private Dictionary<string, string> pages = [];

    public async Task Load(string id, CatalogRepository? repo)
    {
        try
        {
            if (repo is null) throw new ProblemLibraryError.NotFound(id);
            var question = await Task.Run(() => repo.SystemDesignQuestionFor(id));
            // The pages were written from what was read before; a changed question writes them again.
            if (ContentValue is Content.Ready shown && shown.Question != question) pages = [];
            ContentValue = new Content.Ready(question);
        }
        catch (Exception e)
        {
            ContentValue = new Content.Failed(e.Message);
        }
        Changed(nameof(ContentValue));
    }

    /// Reading once more, after it failed.
    public void StartAgain()
    {
        ContentValue = new Content.Loading();
        Changed(nameof(ContentValue));
    }

    public string Cached(string key, Func<string> make)
    {
        if (pages.TryGetValue(key, out var page)) return page;
        page = make();
        pages[key] = page;
        return page;
    }
}

/// The difficulty pill, the track and the category; the title; Practice, Solution, Learn and Interview as a strip of tiles.
public sealed partial class SystemDesignQuestionHeader : UserControl
{
    private readonly AppModel app;
    private readonly SystemDesignListing listing;
    private readonly ContentPresenter strip = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(0, 4, 0, 0) };
    /// What the strip on screen says of the solution and of what can start. The same again draws nothing.
    private (bool, bool, bool, string?, string?, bool)? shown;

    public SystemDesignQuestionHeader(AppModel app, SystemDesignListing listing)
    {
        this.app = app;
        this.listing = listing;
        var flagSubject = QuestionFlagSubject.Of(listing);
        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var tags = Ui.Row(8, new DifficultyPill(listing.Difficulty), new Tag(app.SystemDesign.ShownTrackName(listing.Track)), new Tag(app.SystemDesign.CategoryName(listing)));
        foreach (FrameworkElement child in tags.Children) child.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(tags);
        var flag = new QuestionFlagButton(app, flagSubject, flushTrailing: true) { VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(flag, 2);
        row.Children.Add(flag);

        var title = new TextBlock { Text = listing.Title, Foreground = Palette.Label, TextWrapping = TextWrapping.Wrap, IsTextSelectionEnabled = true };
        Font.Display(title, 30, FontWeights.Bold);
        var block = Ui.Column(7, title);
        if (QuestionFlagLine.Make(app, flagSubject) is { } line) block.Children.Add(line);
        if (SystemDesignPageWords.Note(listing.HasRooms, listing.HasSolution) is { } note)
        {
            var words = Ui.Text(note, 12.5, Palette.Label2);
            words.TextWrapping = TextWrapping.Wrap;
            block.Children.Add(Ui.Row(6, Ui.Image("info.circle", 12.5, Palette.Label3), words));
        }
        block.MaxWidth = 720;
        block.HorizontalAlignment = HorizontalAlignment.Left;
        Content = Ui.Column(12, row, block, strip);
        IsTabStop = false;
    }

    /// The strip of tiles with the solution as it stands: still being read, there to open, or none.
    public void ShowSolution(SolutionTile? solution, string? resumesAt)
    {
        var now = (solution is not null, solution?.IsReading == true, solution?.IsOpening == true, solution?.Failure, resumesAt, app.CanStartSomethingNew);
        if (now == shown) return;
        shown = now;
        var next = StartStrip(solution, resumesAt);
        next.TakeKeyboard(strip.Content as SessionStartStrip);
        strip.Content = next;
    }

    /// Practice, Solution, Learn, Interview; Learn and Interview only where the question has rooms.
    private SessionStartStrip StartStrip(SolutionTile? solution, string? resumesAt)
    {
        var kinds = SessionKind.AllCases.Where(k => k == SessionKind.Practice || listing.HasRooms).ToList();
        var rows = QuestionAttempts.Rows(app.History, listing.Id).Select(e => e.Record.Kind).ToList();
        var nudge = StartNudge.NextOnDesign(rows, _ => listing.HasRooms);
        string Reason(string help) => app.CanStartSomethingNew ? help : "Finish the session that's open first";
        var facts = new StartTileFacts { Interviewer = app.InterviewerName, Design = true, ResumesAt = resumesAt };
        return new SessionStartStrip(kinds, facts, solution, kind =>
        {
            if (kind == SessionKind.Practice) app.OpenSystemDesign(listing.Id); else app.StartSystemDesignSession(listing.Id, kind);
        }, canStart: app.CanStartSomethingNew, nudge: nudge, help: kind => kind switch
        {
            SessionKind.Practice => Reason("Draw it on a board and compare with the solution. Nothing is graded."),
            SessionKind.Learn => Reason("Learn it with a mentor, at the board"),
            _ => Reason("A mock interview on it"),
        });
    }
}
