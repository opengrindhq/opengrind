using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A question's page: header with Learn/Practice/Interview strip, tabs (Problem, Asked at, Solutions, Attempts),
/// and a resizable side panel with status, lists, variants, and related questions.
public sealed class QuestionView : UserControl
{
    private readonly AppModel app;
    private readonly string id;
    private QuestionTabRequest.Tab tab;
    private readonly QuestionPageData page = new();
    private bool solutionsRevealed;
    private readonly SolutionPlace solutionPlace;
    private ResizableSplit? split;
    private Task<CodebaseHeldBack>? heldBack;

    private readonly ContentControl header = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentControl head = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(Metrics.PageMargin, 8, Metrics.PageMargin, 18) };
    private readonly ContentControl tabBarHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentControl body = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly ContentControl over = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly ContentControl main = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly ContentControl side = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private QuestionTabBar? tabBar;
    private readonly TapDraft tapDraft = new();

    public QuestionView(AppModel app, string id)
    {
        this.app = app;
        this.id = id;
        Focusable = false;

        tab = QuestionTabRequest.Parse(app.Memo("tab")) ?? QuestionTabRequest.Tab.Problem;
        solutionsRevealed = app.Memo("revealed") == "1";
        solutionPlace = new SolutionPlace(app);
        if (QuestionTabRequest.Shared.TabValue is { } requested) tab = requested;

        var layout = new Grid();
        layout.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        layout.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        layout.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        layout.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        layout.Children.Add(header);
        Grid.SetRow(head, 1);
        layout.Children.Add(head);
        Grid.SetRow(tabBarHost, 2);
        layout.Children.Add(tabBarHost);
        Grid.SetRow(body, 3);
        layout.Children.Add(body);
        Grid.SetRowSpan(over, 4);
        layout.Children.Add(over);
        Content = layout;

        Build();
        AttachedToVisualTree += (_, _) =>
        {
            page.PropertyChanged -= OnPageChanged;
            page.PropertyChanged += OnPageChanged;
            QuestionTabRequest.Shared.PropertyChanged -= Requested;
            QuestionTabRequest.Shared.PropertyChanged += Requested;
            app.PropertyChanged -= Changed;
            app.PropertyChanged += Changed;
            Refresh();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            page.PropertyChanged -= OnPageChanged;
            QuestionTabRequest.Shared.PropertyChanged -= Requested;
            app.PropertyChanged -= Changed;
        };
        _ = page.Load(app, id);
    }

    private void OnPageChanged(object? sender, PropertyChangedEventArgs e) => Dispatcher.UIThread.Post(Refresh);

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppModel.CatalogRevision)) Build();
        else if (AppModel.FlagStateMayHaveChanged(e.PropertyName) && app.Entry(id) is { } entry && head.Content is QuestionHeader) head.Content = new QuestionHeader(app, entry);
        else if (this.IsAttachedToVisualTree() && e.PropertyName == nameof(AppModel.History) && app.Entry(id) is { } listed && head.Content is QuestionHeader)
        {
            head.Content = new QuestionHeader(app, listed);
            if (tab == QuestionTabRequest.Tab.Attempts) Refresh();
            else
            {
                tabBar?.Count(Counts());
                RefreshSide(listed);
            }
        }
        else if (this.IsAttachedToVisualTree() && e.PropertyName == nameof(AppModel.FullSolution) && app.FullSolution is null && tab == QuestionTabRequest.Tab.Solutions) Refresh();
        if (e.PropertyName == nameof(AppModel.Settings) && page.Codebase is { } codebase && app.CodebaseLanguage(codebase) != page.CodebaseLanguage)
            page.CodebaseLanguage = app.CodebaseLanguage(codebase);
    }

    private void Requested(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(QuestionTabRequest.TabValue) && QuestionTabRequest.Shared.TabValue is { } requested) Choose(requested);
        if (e.PropertyName == nameof(QuestionTabRequest.ShowsTapSheet) && QuestionTabRequest.Shared.ShowsTapSheet) PresentTapSheet();
    }

    private void Build()
    {
        header.Content = new PageHeader(app, actions: new DeckBar(app, id));
        if (app.Entry(id) is not { } entry)
        {
            head.Content = null;
            tabBarHost.Content = null;
            split = null;
            body.Content = new EmptyNote("questionmark.square.dashed", "This question isn't here", "It may have been renamed or removed since this page was opened.")
            {
                Margin = new Thickness(0, 60, 0, 0),
                VerticalAlignment = VerticalAlignment.Top,
            };
            return;
        }
        head.Content = new QuestionHeader(app, entry);
        tabBar = new QuestionTabBar(tab, Counts(), Choose);
        tabBarHost.Content = tabBar;
        split = new ResizableSplit(SidePanelWidth.QuestionSide, main, side, () => app.Defaults.QuestionSideWidth, width =>
        {
            app.Defaults.QuestionSideWidth = width;
            if (!app.Options.IsTour) app.Defaults.Save();
        }, name: "the side panel", trailing: true, hairline: true);
        body.Content = split;
        Refresh();
    }

    private void Choose(QuestionTabRequest.Tab chosen)
    {
        tab = chosen;
        app.SetMemo("tab", QuestionTabRequest.RawValue(tab));
        if (tabBar is not null) tabBar.Selected = tab;
        Refresh();
    }

    private void Refresh()
    {
        if (app.Entry(id) is not { } entry || split is null) return;
        tabBar?.Count(Counts());
        split.ShowsSide = tab != QuestionTabRequest.Tab.Solutions;
        if (tab == QuestionTabRequest.Tab.Solutions && entry.IsCodebase)
        {
            main.Content = new CodebaseSolutionsTab(app, entry, solutionPlace, solutionsRevealed, Reveal, Expand, LoadHeldBack);
        }
        else if (tab == QuestionTabRequest.Tab.Solutions && page.Question?.Chapter is { } chapter && chapter.Offered.Count > 0 && page.Question is { } question)
        {
            main.Content = new BuildSolutionsTab(app, entry, question, chapter, solutionPlace, solutionsRevealed, Reveal, Expand);
        }
        else if (tab == QuestionTabRequest.Tab.Solutions)
        {
            main.Content = new QuestionSolutionsTab(app, entry, page, Retry, solutionsRevealed, Reveal);
        }
        else
        {
            var content = TabContent(entry);
            content.Margin = new Thickness(26, 22, 26, 32);
            main.Content = new ScrollViewer
            {
                Content = content,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            };
        }
        RefreshSide(entry);
    }

    private void RefreshSide(CatalogEntry entry)
    {
        var panel = new QuestionSidePanel(app, entry, page.Sightings) { Margin = new Thickness(20, 22, 20, 22) };
        side.Content = new ScrollViewer { Content = panel, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
    }

    private void Reveal()
    {
        solutionsRevealed = true;
        app.SetMemo("revealed", "1");
        Refresh();
    }

    private void Expand(ExpandedFigure figure) => over.Content = new ExpandedFigureView(figure, () => over.Content = null);

    private void Retry() => _ = page.Load(app, id);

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

    private Control TabContent(CatalogEntry entry) => tab switch
    {
        QuestionTabRequest.Tab.Problem => new ProblemAndAskedAt(new QuestionProblemTab(entry, page, Retry), new QuestionAskedAtTab(app, id, page.Sightings, PresentTapSheet)),
        QuestionTabRequest.Tab.AskedAt => new QuestionAskedAtTab(app, id, page.Sightings, PresentTapSheet),
        QuestionTabRequest.Tab.Attempts => new QuestionAttemptsTab(app, entry),
        _ => new Grid(),
    };

    private async void PresentTapSheet()
    {
        if (app.SheetHost is not { } host) return;
        await QuestionTapSheet.Show(app, id, tapDraft, host);
        QuestionTabRequest.Shared.ShowsTapSheet = false;
    }
}

public sealed class QuestionPageData : Observable
{
    public abstract record Failure
    {
        public sealed record NotDownloaded : Failure;
        public sealed record Other(string Message) : Failure;
        public static Failure Of(Exception error) => error is ProblemLibraryError.NotDownloaded ? new NotDownloaded() : new Other(error.Message);
    }

    public List<Sighting>? Sightings { get; private set; }
    public CatalogQuestion? Question { get; private set; }
    public ProblemDossier? Dossier { get; private set; }
    public CodebaseQuestion? Codebase { get; private set; }
    private CodeLanguage? codebaseLanguage;
    public CodeLanguage? CodebaseLanguage { get => codebaseLanguage; set => Set(ref codebaseLanguage, value); }
    public Failure? FailureValue { get; private set; }
    public bool IsLoading { get; private set; } = true;

    public async Task Load(AppModel app, string id)
    {
        IsLoading = true;
        FailureValue = null;
        Changed(nameof(IsLoading));
        if (app.LoadingHold == LoadingHold.Content) return;
        var isListed = app.Entry(id) is not null;
        try { await app.EnsureQuestion(id); }
        catch (Exception e) { FailureValue = Failure.Of(e); }
        Sightings = await app.Sightings(id, fetch: false);
        if (FailureValue is null && QuestionPageSource.Of(app.Entry(id)) == QuestionPageSource.Codebase)
        {
            try
            {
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

    public StatementContent? Statement
    {
        get
        {
            if (Codebase is { } codebase)
                return new StatementContent(markdown: (CodebaseLanguage is { } language ? codebase.Rendered(language) : codebase).Statement);
            if (Dossier is { } dossier) return dossier.IsBuild ? new StatementContent(markdown: dossier.Statement) : new StatementContent(dossier);
            if (Question?.Statement is { Length: > 0 } text) return new StatementContent(markdown: text);
            return null;
        }
    }
}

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

public static class QuestionOverview
{
    public static Border Make(string text)
    {
        var words = Ui.Text(text, 15.5, Palette.Label, FontWeight.Medium);
        words.TextWrapping = TextWrapping.Wrap;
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

public sealed class QuestionHeader : UserControl
{
    private readonly AppModel app;
    private readonly CatalogEntry entry;
    private readonly StackPanel topics = new() { Orientation = Orientation.Horizontal, Spacing = 8 };

    public QuestionHeader(AppModel app, CatalogEntry entry)
    {
        this.app = app;
        this.entry = entry;
        var flagSubject = app.FlagSubject(entry.Id);
        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        var tags = Ui.Row(8, new DifficultyPill(entry.Difficulty));
        if (QuestionStatusTag.Make(entry.Status) is { } status) tags.Children.Add(status);
        if (entry.OffersAI) tags.Children.Add(new WithAIMark());
        tags.Children.Add(topics);
        foreach (var child in tags.Children) child.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(tags);
        var actions = Ui.Row(0);
        actions.VerticalAlignment = VerticalAlignment.Center;
        if (flagSubject is not null) actions.Children.Add(new QuestionFlagButton(app, flagSubject, flushTrailing: entry.Topics.Count == 0));
        if (entry.Topics.Count > 0) actions.Children.Add(TopicsButton());
        Grid.SetColumn(actions, 2);
        row.Children.Add(actions);
        ShowTopics();

        var title = TitleBlock(flagSubject);
        title.MaxWidth = 720;
        title.HorizontalAlignment = HorizontalAlignment.Left;
        title.Margin = new Thickness(0, 12, 0, 0);
        var strip = StartStrip();
        strip.Margin = new Thickness(0, 16, 0, 0);
        Content = Ui.Column(0, row, title, strip);
        Focusable = false;
    }

    private Control TopicsButton()
    {
        var glyph = Ui.Image(app.Defaults.ShowTopics ? "eye.slash" : "eye", 11, Palette.Label2);
        var words = OpenGrindButton.Words(app.Defaults.ShowTopics ? "Hide topics" : "Show topics", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
        var button = new OpenGrindButton(Ui.Row(5, glyph, words), OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)
        {
            Margin = new Thickness(0, 0, -OpenGrindButton.Inset(OpenGrindButton.Size.Small), 0),
        };
        button.Help("Topics can give the approach away");
        button.Click += (_, _) =>
        {
            app.Defaults.ShowTopics = !app.Defaults.ShowTopics;
            if (!app.Options.IsTour) app.Defaults.Save();
            glyph.Text = Symbols.Glyph(app.Defaults.ShowTopics ? "eye.slash" : "eye");
            words.Text = app.Defaults.ShowTopics ? "Hide topics" : "Show topics";
            ShowTopics();
        };
        return button;
    }

    private void ShowTopics()
    {
        topics.Children.Clear();
        if (!app.Defaults.ShowTopics) return;
        foreach (var topic in entry.Topics)
        {
            var tag = new Tag(app.TopicName(topic)) { VerticalAlignment = VerticalAlignment.Center };
            tag.Help(app.TopicGroupName(topic));
            topics.Children.Add(tag);
        }
    }

    private StackPanel TitleBlock(QuestionFlagSubject? flagSubject)
    {
        var title = new TextBlock { Text = entry.Title, Foreground = Palette.Label, TextWrapping = TextWrapping.Wrap };
        Font.Display(title, 30, FontWeight.Bold);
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

    private Control StartStrip()
    {
        var kinds = SessionKind.AllCases.Where(kind => kind == SessionKind.Practice || (kind != SessionKind.Help && entry.Supports(kind))).ToList();
        var rows = QuestionAttempts.Rows(app.History, entry.Id).Select(e => e.Kind).ToList();
        var nudge = entry.IsPlayable ? StartNudge.Next(app.Status(entry.Id), rows, entry.Supports) : null;
        return new SessionStartStrip(
            kinds, app.InterviewerName, kind => app.StartSession(entry.Id, kind),
            practiceTitle: "Practice",
            practiceDetail: entry.IsCodebase ? (entry.OffersAI ? "With an AI assistant, or on your own" : "Just you and the tests, no AI") : null,
            practiceIsOpening: app.PracticeOpening == entry.Id, nudge: nudge,
            help: _ => !entry.IsPlayable ? "Not written up yet, so it can't be practiced" : !app.CanStartSomethingNew ? "Finish the session that's open first" : null,
            isEnabled: entry.IsPlayable && app.CanStartSomethingNew && app.PracticeOpening is null);
    }
}

public sealed class QuestionTabBar : Grid
{
    private readonly Dictionary<QuestionTabRequest.Tab, UnderlineTabButton> buttons = [];
    private readonly StackPanel row = new() { Orientation = Orientation.Horizontal, Spacing = 22, Margin = new Thickness(26, 0, 26, 0) };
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
            var line = new Border
            {
                Height = 2,
                CornerRadius = new CornerRadius(1),
                Background = Palette.AccentColor,
                VerticalAlignment = VerticalAlignment.Bottom,
                Opacity = item == selected ? 1 : 0,
                IsHitTestVisible = false,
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
            QuestionTabRequest.Tab.Solutions => "Solutions",
            _ => "Attempts",
        };
    }
}

public sealed class QuestionProblemTab : UserControl
{
    public QuestionProblemTab(CatalogEntry entry, QuestionPageData page, Action retry)
    {
        if (page.Statement is { } statement)
        {
            var column = new Grid();
            column.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star) { MaxWidth = Metrics.ReadingWidth });
            column.ColumnDefinitions.Add(new ColumnDefinition(0.001, GridUnitType.Star));
            column.Children.Add(new StatementView(statement, size: StatementHTML.Size.Reading));
            Content = column;
            HorizontalContentAlignment = HorizontalAlignment.Stretch;
        }
        else if (page.IsLoading)
        {
            Content = new LoadingSkeleton(LoadingSkeleton.ShapeType.Text, inset: false);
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
        Focusable = false;
    }
}

public sealed class ProblemAndAskedAt : Grid
{
    private readonly Control problem;
    private readonly Control askedAt;

    public ProblemAndAskedAt(Control problem, Control askedAt)
    {
        this.problem = problem;
        this.askedAt = askedAt;
        ColumnSpacing = QuestionColumns.Gap;
        ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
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
        askedAt.IsVisible = beside;
    }
}

public static class QuestionColumns
{
    public const double Gap = 40;
    public const double BesideMinimum = 400;
    public static bool ShowsAskedAtBeside(double width) => width >= Metrics.ReadingWidth + Gap + BesideMinimum;
}

public static class QuestionUnavailableNote
{
    public static Control Make(QuestionPageData.Failure failure, Action retry)
    {
        var again = new OpenGrindButton(OpenGrindButton.Words("Try again"));
        again.Click += (_, _) => retry();
        return failure switch
        {
            QuestionPageData.Failure.NotDownloaded => new EmptyNote("arrow.down.circle", "This question hasn't been downloaded yet", "Connect to the internet to open it.", again),
            QuestionPageData.Failure.Other other => new EmptyNote("exclamationmark.triangle", "Couldn't open this question", other.Message, again),
            _ => new Grid(),
        };
    }
}

public sealed class TintButton : PlainButton
{
    public TintButton(Control label, Action action)
    {
        var shape = new CornerRadius(8);
        var hover = new Border { CornerRadius = shape };
        label.VerticalAlignment = VerticalAlignment.Center;
        label.HorizontalAlignment = HorizontalAlignment.Center;
        var face = new Grid { Height = 30 };
        face.Children.Add(new Border { CornerRadius = shape, Background = Palette.AccentTint });
        face.Children.Add(hover);
        face.Children.Add(new Border { CornerRadius = shape, BorderBrush = Palette.AccentRing, BorderThickness = new Thickness(1) });
        label.Margin = new Thickness(12, 0, 12, 0);
        face.Children.Add(label);
        Content = face;
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;
        Click += (_, _) => action();
        Hover.Track(this, (hovering, pressed) =>
        {
            hover.Background = hovering && IsEnabled ? Palette.Faded(Palette.AccentColor, 0.06) : Brushes.Transparent;
            Motion.SpringScale(this, pressed ? 0.97f : 1f);
        });
        PropertyChanged += (_, e) => { if (e.Property == IsEnabledProperty) Opacity = IsEnabled ? 1 : 0.45; };
    }

    public static TextBlock Words(string text)
    {
        var words = Ui.Text(text, 12.5, Palette.AccentText, FontWeight.SemiBold);
        words.MaxLines = 1;
        return words;
    }
}
