using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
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
/// your status, its lists and the variants asked. Asked at is always there, as on every question. A tab with nothing else to show isn't:
/// no solution, no Solutions tab; no Learn or Interview, so no attempts to list (practice isn't recorded).
public sealed class SystemDesignQuestionView : UserControl
{
    private readonly AppModel app;
    private readonly string id;
    private QuestionTabRequest.Tab tab;
    private readonly SystemDesignQuestionPage page = new();
    /// The solution once shown stays shown for this question: leaving the tab, or the page and coming Back, doesn't hide it.
    private bool revealed;
    /// Where the solution is being read, in the tab and across the window.
    private readonly SolutionPlace solutionPlace;
    /// Who asked it, for the Asked at tab and the variants beside the page. Null while loading.
    private List<Sighting>? sightings;
    private QuestionTabBar? tabBar;

    private readonly ContentControl header = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentControl head = new() { Margin = new Thickness(26, 6, 26, 16), HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentControl tabBarHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentControl body = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly ContentControl over = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };

    public SystemDesignQuestionView(AppModel app, string id)
    {
        this.app = app;
        this.id = id;
        Focusable = false;

        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        grid.Children.Add(header);
        Grid.SetRow(head, 1);
        grid.Children.Add(head);
        Grid.SetRow(tabBarHost, 2);
        grid.Children.Add(tabBarHost);
        Grid.SetRow(body, 3);
        grid.Children.Add(body);
        Grid.SetRowSpan(over, 4);
        grid.Children.Add(over);
        Content = grid;

        tab = QuestionTabRequest.Parse(app.Memo("tab")) ?? QuestionTabRequest.Tab.Problem;
        revealed = app.Memo("revealed") == "1";
        solutionPlace = new SolutionPlace(app);
        if (QuestionTabRequest.Shared.TabValue is { } requested) tab = requested;
        if (QuestionTabRequest.Shared.RevealsSolutions) revealed = true;
        Build();
        AttachedToVisualTree += (_, _) =>
        {
            page.PropertyChanged -= PageChanged;
            page.PropertyChanged += PageChanged;
            app.PropertyChanged -= Changed;
            app.PropertyChanged += Changed;
            app.SystemDesign.PropertyChanged -= Listed;
            app.SystemDesign.PropertyChanged += Listed;
            QuestionTabRequest.Shared.PropertyChanged -= Requested;
            QuestionTabRequest.Shared.PropertyChanged += Requested;
            Build();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            page.PropertyChanged -= PageChanged;
            app.PropertyChanged -= Changed;
            app.SystemDesign.PropertyChanged -= Listed;
            QuestionTabRequest.Shared.PropertyChanged -= Requested;
        };
        _ = LoadPage();
        _ = LoadSightings();
    }

    private void PageChanged(object? sender, PropertyChangedEventArgs e) => Refresh();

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
        if (e.PropertyName == nameof(AppModel.CatalogRevision)) _ = LoadPage();
        else if (AppModel.FlagStateMayHaveChanged(e.PropertyName) && app.SystemDesign.Listing(id) is { } listing && head.Content is SystemDesignQuestionHeader)
            head.Content = new SystemDesignQuestionHeader(app, listing);
        else if (this.IsAttachedToVisualTree() && e.PropertyName == nameof(AppModel.History) && app.SystemDesign.Listing(id) is { } listed && head.Content is SystemDesignQuestionHeader)
        {
            head.Content = new SystemDesignQuestionHeader(app, listed);
            tabBar = new QuestionTabBar(ShownTab(listed), Counts(), Choose, Tabs(listed));
            tabBarHost.Content = tabBar;
            if (ShownTab(listed) == QuestionTabRequest.Tab.Attempts) Refresh();
        }
        else if (this.IsAttachedToVisualTree() && e.PropertyName == nameof(AppModel.FullSolution) && app.FullSolution is null && tab == QuestionTabRequest.Tab.Solutions)
            Refresh();
    }

    private void Listed(object? sender, PropertyChangedEventArgs e) => Build();

    private void Requested(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(QuestionTabRequest.TabValue) && QuestionTabRequest.Shared.TabValue is { } requested) Choose(requested);
        if (e.PropertyName == nameof(QuestionTabRequest.RevealsSolutions) && QuestionTabRequest.Shared.RevealsSolutions) Reveal();
        if (e.PropertyName == nameof(QuestionTabRequest.ShowsTapSheet) && QuestionTabRequest.Shared.ShowsTapSheet) PresentTapSheet();
    }

    private void Build()
    {
        header.Content = new PageHeader(app, actions: new DeckBar(app, id));
        if (app.SystemDesign.Listing(id) is not { } listing)
        {
            head.Content = null;
            tabBarHost.Content = null;
            body.Content = new EmptyNote("questionmark.square.dashed", "This question isn't here", "It may have been renamed or removed since this page was opened.")
            {
                Margin = new Thickness(0, 60, 0, 0),
                VerticalAlignment = VerticalAlignment.Top,
            };
            return;
        }
        head.Content = new SystemDesignQuestionHeader(app, listing);
        tabBar = new QuestionTabBar(ShownTab(listing), Counts(), Choose, Tabs(listing));
        tabBarHost.Content = tabBar;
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
        if (listing.HasSolution) tabs.Add(QuestionTabRequest.Tab.Solutions);
        if (listing.HasRooms || Attempts.Count > 0) tabs.Add(QuestionTabRequest.Tab.Attempts);
        return tabs;
    }

    private QuestionTabRequest.Tab ShownTab(SystemDesignListing listing) => Tabs(listing).Contains(tab) ? tab : QuestionTabRequest.Tab.Problem;

    private void Choose(QuestionTabRequest.Tab chosen)
    {
        tab = chosen;
        app.SetMemo("tab", QuestionTabRequest.RawValue(tab));
        if (tabBar is not null) tabBar.Selected = chosen;
        Refresh();
    }

    private void Reveal()
    {
        revealed = true;
        app.SetMemo("revealed", "1");
        Refresh();
    }

    private void Refresh()
    {
        if (app.SystemDesign.Listing(id) is not { } listing) return;
        tabBar?.Count(Counts());
        var shown = ShownTab(listing);
        var main = TabContent(listing, shown);
        if (app.Entry(id) is { } entry)
        {
            var width = shown is QuestionTabRequest.Tab.AskedAt or QuestionTabRequest.Tab.Attempts ? SidePanelWidth.QuestionSide : SidePanelWidth.QuestionSideOfReading;
            var panel = new QuestionSidePanel(app, entry, sightings) { Margin = new Thickness(20, 22, 20, 22) };
            var side = new ScrollViewer
            {
                Content = panel,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            };
            body.Content = new ResizableSplit(width, main, side, () => app.Defaults.QuestionSideWidth, w =>
            {
                app.Defaults.QuestionSideWidth = w;
                if (!app.Options.IsTour) app.Defaults.Save();
            }, name: "the side panel", trailing: true, hairline: true) { ShowsSide = shown != QuestionTabRequest.Tab.Solutions };
        }
        else
        {
            body.Content = main;
        }
    }

    private Control TabContent(SystemDesignListing listing, QuestionTabRequest.Tab shown)
    {
        switch (shown)
        {
            case QuestionTabRequest.Tab.Attempts:
                var rows = Attempts;
                Control attempts = rows.Count == 0
                    ? new EmptyNote("clock.arrow.circlepath", "No attempts yet", "Your Learn and Interview sessions on this question will be listed here.")
                    {
                        Margin = new Thickness(0, 20, 0, 0),
                        VerticalAlignment = VerticalAlignment.Top,
                    }
                    : new QuestionAttemptsList(app, rows);
                attempts.Margin = new Thickness(26, rows.Count == 0 ? 42 : 22, 26, 32);
                return new ScrollViewer
                {
                    Content = attempts,
                    HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                    VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                };
            case QuestionTabRequest.Tab.Solutions:
                return WhenLoaded(question =>
                {
                    if (!revealed)
                    {
                        var show = new OpenGrindButton(OpenGrindButton.Words("Show solution"));
                        show.Click += (_, _) => Reveal();
                        return new EmptyNote("eye.slash", "The solution is hidden", "Draw it first, then compare.", show)
                        {
                            Margin = new Thickness(0, 60, 0, 0),
                            VerticalAlignment = VerticalAlignment.Top,
                        };
                    }
                    if (question.Chapter is not { } chapter) return new Grid();
                    return new PageSolutionReader(app, new PageSolution(question.Title, new PageSolution.Kind.SystemDesign(chapter), solutionPlace), false, Expand);
                });
            case QuestionTabRequest.Tab.AskedAt:
                var askedAt = new QuestionAskedAtTab(app, id, sightings, PresentTapSheet) { Margin = new Thickness(26, 22, 26, 32) };
                return new ScrollViewer
                {
                    Content = askedAt,
                    HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                    VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                };
            default:
                return WhenLoaded(question => new SystemDesignPageView(page.Cached("question", () => SystemDesignChapter.QuestionPage(question)), onExpand: Expand));
        }
    }

    private Control WhenLoaded(Func<SystemDesignQuestion, Control> show)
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
                    Margin = new Thickness(0, 60, 0, 0),
                    VerticalAlignment = VerticalAlignment.Top,
                };
            default:
                return new LoadingSkeleton(LoadingSkeleton.ShapeType.Text, inset: false) { Margin = new Thickness(26, 22, 26, 0) };
        }
    }

    private void Expand(ExpandedFigure figure) => over.Content = new ExpandedFigureView(figure, () => over.Content = null);

    private readonly TapDraft tapDraft = new();

    private async void PresentTapSheet()
    {
        try
        {
            if (app.SheetHost is not { } host) return;
            await QuestionTapSheet.Show(app, id, tapDraft, host);
            QuestionTabRequest.Shared.ShowsTapSheet = false;
        }
        catch (Exception ex) { Log.Error($"Tap sheet failed: {ex.Message}"); }
    }
}

/// What the page reads once it opens, from the catalog on this machine.
public sealed class SystemDesignQuestionPage : Observable
{
    public abstract record Content
    {
        public sealed record Loading : Content;
        public sealed record Ready(SystemDesignQuestion Question) : Content;
        public sealed record Failed(string Message) : Content;
    }

    public Content ContentValue { get; private set; } = new Content.Loading();
    private Dictionary<string, string> pages = [];

    public async Task Load(string id, CatalogRepository? repo)
    {
        try
        {
            if (repo is null) throw new ProblemLibraryError.NotFound(id);
            var question = await Task.Run(() => repo.SystemDesignQuestionFor(id));
            if (ContentValue is Content.Ready shown && shown.Question != question) pages = [];
            ContentValue = new Content.Ready(question);
        }
        catch (Exception e)
        {
            ContentValue = new Content.Failed(e.Message);
        }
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

/// The difficulty pill, the track and the category; the title; Learn, Practice and Interview as a strip of tiles.
public sealed class SystemDesignQuestionHeader : UserControl
{
    public SystemDesignQuestionHeader(AppModel app, SystemDesignListing listing)
    {
        var flagSubject = QuestionFlagSubject.Of(listing);
        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        var tags = Ui.Row(8, new DifficultyPill(listing.Difficulty), new Tag(app.SystemDesign.ShownTrackName(listing.Track)), new Tag(app.SystemDesign.CategoryName(listing)));
        foreach (var child in tags.Children) child.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(tags);
        var flag = new QuestionFlagButton(app, flagSubject, flushTrailing: true) { VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(flag, 2);
        row.Children.Add(flag);

        var title = new SelectableTextBlock { Text = listing.Title, Foreground = Palette.Label, TextWrapping = TextWrapping.Wrap };
        Font.Display(title, 30, FontWeight.Bold);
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
        var strip = StartStrip(app, listing);
        strip.Margin = new Thickness(0, 4, 0, 0);
        Content = Ui.Column(12, row, block, strip);
        Focusable = false;
    }

    private static Control StartStrip(AppModel app, SystemDesignListing listing)
    {
        var kinds = SessionKind.AllCases.Where(k => k == SessionKind.Practice || listing.HasRooms).ToList();
        var rows = QuestionAttempts.Rows(app.History, listing.Id).Select(e => e.Record.Kind).ToList();
        var nudge = StartNudge.NextOnDesign(rows, _ => listing.HasRooms);
        string Reason(string help) => app.CanStartSomethingNew ? help : "Finish the session that's open first";
        return new SessionStartStrip(kinds, app.InterviewerName, kind =>
        {
            if (kind == SessionKind.Practice) app.OpenSystemDesign(listing.Id); else app.StartSystemDesignSession(listing.Id, kind);
        }, design: true, nudge: nudge, help: kind => kind switch
        {
            SessionKind.Practice => Reason("Draw it on a board and compare with the solution. Nothing is graded."),
            SessionKind.Learn => Reason("Learn it with a mentor, at the board"),
            _ => Reason("A mock interview on it"),
        }, isEnabled: app.CanStartSomethingNew);
    }
}
