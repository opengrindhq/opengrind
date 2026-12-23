using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// An open list, whoever made it and whether or not it is your goal: its questions under their headings, filters and tools over them, and
/// beside them how far along you are, topic by topic. Nothing is ranked or marked as next.
public sealed partial class ListDetailView : UserControl
{
    private const string RoundMemo = "listRound", HideDoneMemo = "hideDone", DifficultyMemo = "difficulty", CoreMemo = "coreOnly", LessonsMemo = "lessonsOnly";
    /// From a card's row to the edge of the page when it is brought into sight.
    private const double SightEdge = 8;
    /// The room over a heading the map scrolls to.
    private const double TopicTop = 14;
    private readonly AppModel app;
    private readonly string id;
    private bool hideDone, coreOnly;
    /// Only the questions that open Learn and Interview, on a list where some do and some don't.
    private bool lessonsOnly;
    private Difficulty? difficulty;
    private string? round;
    private bool isFinding;
    private ListPageLayout layout = new(1100, 1100, false);
    private bool showsCompanies = true;
    private double pageWidth = 1100, roomWidth = 1100;
    private string? lastRandom;

    private readonly ListHeader header;
    private readonly ScrollViewer scroller;
    private readonly ContentPresenter body = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ListSideColumn side;
    private readonly CardPanelSplit cards;

    // The page of a list with questions. Made once: a card or a field open on it stays while your progress changes.
    private readonly StackPanel page = new();
    private readonly TextBlock name;
    private readonly ContentPresenter about = new() { Margin = new Thickness(0, 4, 0, 0), HorizontalContentAlignment = HorizontalAlignment.Left };
    private readonly TextBlock totals;
    private readonly RoundTabs tabs;
    private readonly Border toolsRow;
    private readonly FilterPill corePill, hidePill, lessonsPill;
    private readonly FilterPill difficultyPill;
    private readonly StackPanel tools = new() { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
    private readonly ContentPresenter finder = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly LazyColumn rows = new() { Margin = new Thickness(-ListItemRow.Inset, 0, -ListItemRow.Inset, 0) };
    private OpenGrindButton? addButton;
    private CardPopover? menu;
    private QuestionFinderView? adding;
    private EmptyOwnList? empty;

    /// What is on the page: the tab's sections as the filters leave them, and where each question and heading stands in the rows.
    private List<ListOutline.Section> sections = [];
    private List<string> shown = [];
    private HashSet<string> stretch = [];
    /// Each question's place on a list with no headings, which a card opened here counts by.
    private Dictionary<string, int> numbers = [];
    /// The width of the chips only some lists have.
    private double chipsMore;
    private string drawn = "";
    private readonly Dictionary<string, ListItemRow> rowOf = [];
    private readonly Dictionary<string, double> placeOf = [];
    private readonly List<(string Title, double Y)> headings = [];
    private readonly List<(TextBlock Words, ListOutline.Section Section)> counts = [];
    /// The topic just gone to, which stays lit though a short last one can't reach the top.
    private (string Title, double Offset)? wentTo;

    public ListDetailView(AppModel app, string id)
    {
        this.app = app;
        this.id = id;
        IsTabStop = false;
        // Coming back to the list finds its filters as they were left.
        hideDone = app.Memo(HideDoneMemo) == "1";
        difficulty = Enum.TryParse<Difficulty>(app.Memo(DifficultyMemo), ignoreCase: true, out var level) ? level : null;
        coreOnly = app.Memo(CoreMemo) == "1";
        lessonsOnly = app.Memo(LessonsMemo) == "1";
        round = app.Memo(RoundMemo);

        header = new ListHeader(app, id);
        name = Title("");
        totals = Ui.Text("", 14, Palette.Label2);
        totals.Margin = new Thickness(0, 8, 0, 0);
        Typography.SetNumeralAlignment(totals, FontNumeralAlignment.Tabular);
        tabs = new RoundTabs(ChooseRound) { Margin = new Thickness(0, 14, 0, 0) };
        hidePill = new FilterPill("Hide done", () => { hideDone = !hideDone; Chose(HideDoneMemo, hideDone ? "1" : null); });
        corePill = new FilterPill("Core only", () => { coreOnly = !coreOnly; Chose(CoreMemo, coreOnly ? "1" : null); });
        lessonsPill = new FilterPill(ExploreText.WithLessons, () => { lessonsOnly = !lessonsOnly; Chose(LessonsMemo, lessonsOnly ? "1" : null); });
        lessonsPill.Help("Only the questions that open Learn and Interview");
        difficultyPill = new FilterPill("Difficulty", ChooseDifficulty, opensMenu: true);
        var toolsGrid = new Grid { Height = 32, ColumnSpacing = 8 };
        toolsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        toolsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        // Beside a card a list with every kind of filter has no room for them all: they scroll, and no button is cut.
        var pills = new ScrollViewer
        {
            Content = Ui.Row(8, corePill, hidePill, lessonsPill, difficultyPill), VerticalAlignment = VerticalAlignment.Center,
            HorizontalScrollMode = ScrollMode.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden,
            VerticalScrollMode = ScrollMode.Disabled, VerticalScrollBarVisibility = ScrollBarVisibility.Disabled, IsTabStop = false,
        };
        Grid.SetColumn(tools, 1);
        toolsGrid.Children.Add(pills);
        toolsGrid.Children.Add(tools);
        toolsRow = new Border { Padding = new Thickness(0, 0, 0, 12), BorderBrush = Palette.Line, BorderThickness = new Thickness(0, 0, 0, 1), Child = toolsGrid };
        foreach (var part in new UIElement[] { name, about, totals, tabs, toolsRow, finder, rows }) page.Children.Add(part);
        page.SizeChanged += (_, _) => Reach();

        scroller = new ScrollViewer
        {
            Content = body, HorizontalScrollMode = ScrollMode.Disabled, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        };
        side = new ListSideColumn(app, GoTo, turn => scroller.ChangeView(null, scroller.VerticalOffset - turn, null))
        {
            HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 14, Metrics.PageMargin - ListSideColumn.Overhang, 0),
        };
        var under = new Grid();
        under.Children.Add(scroller);
        under.Children.Add(side);
        cards = new CardPanelSplit(app, under, changed: CardMoved, rowOf: card => rowOf.GetValueOrDefault(card)?.Button);
        var all = new Grid();
        all.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        all.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        Grid.SetRow(cards, 1);
        all.Children.Add(header);
        all.Children.Add(cards);
        Content = all;

        SizeChanged += (_, e) => { pageWidth = Inside(e.NewSize.Width); Fit(); };
        under.SizeChanged += (_, e) => { roomWidth = Inside(e.NewSize.Width); Fit(); };
        scroller.ViewChanged += (_, _) => { Reach(); LightTopic(); };
        scroller.SizeChanged += (_, _) => Reach();
        scroller.Keeps(app, "scrollY");
        WhileShown.Attach(this, app, Changed);
        HomeTourRequest.Shared.Follow(this, box => { if (box is HomeTourRequest.BoxType.Add) SetFinding(true); });
        Show();
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppModel.CatalogRevision))
        {
            drawn = "";
            Show();
        }
        else if (e.PropertyName == nameof(AppModel.Progress)) Show();
    }

    public static TextBlock Title(string text)
    {
        var title = new TextBlock { Text = text, Foreground = Palette.Label, TextWrapping = TextWrapping.Wrap, MaxLines = 2, TextTrimming = TextTrimming.CharacterEllipsis };
        Font.Display(title, 26, FontWeights.Bold);
        title.LineHeight = 32;
        title.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
        AutomationProperties.SetHeadingLevel(title, AutomationHeadingLevel.Level1);
        return title;
    }

    private static double Inside(double width) => Math.Max(0, width - 2 * Metrics.PageMargin);

    private bool Lay()
    {
        var now = new ListPageLayout(pageWidth, roomWidth, app.List(id)?.IsMine == true, showsCompanies);
        if (now == layout) return false;
        layout = now;
        drawn = "";
        return true;
    }

    private void Fit() { if (Lay()) Show(); }

    // The page

    private void Show()
    {
        header.Update();
        var list = app.List(id);
        var isEmpty = list is null || app.Placements(list).Count == 0;
        side.Visibility = isEmpty || layout.Side == 0 ? Visibility.Collapsed : Visibility.Visible;
        side.Width = layout.Side + 2 * ListSideColumn.Overhang;
        body.Margin = new Thickness(Metrics.PageMargin, 14, Metrics.PageMargin + (isEmpty ? 0 : layout.Side + layout.Gap), Metrics.PageMargin);
        if (list is null) { body.Content = Gone(); return; }
        if (isEmpty)
        {
            if (!list.IsMine) { body.Content = new EmptyNote("square.stack.3d.up", "No questions in this list", EmptyCatalogListNote); return; }
            // While the catalog opens, a list of yours that has questions only looks empty.
            if (app.IsCatalogOpening && list.Items.Count > 0) { body.Content = null; return; }
            if (empty is null)
            {
                // The last question was taken out: what was typed to find more stays.
                empty = new EmptyOwnList(app, id, adding is { HasWords: true } ? adding : null);
                SetFinding(false);
            }
            empty.Update(NameOf(list), app.Progress.Goal?.List == id ? AboutLine(list) : null);
            if (!ReferenceEquals(body.Content, empty)) body.Content = empty;
            return;
        }
        if (empty is not null)
        {
            // The first question went in from the empty page: the box it came from goes on, over the list.
            var before = empty.Finder;
            empty = null;
            SetFinding(true, before);
        }
        if (!ReferenceEquals(body.Content, page)) body.Content = page;
        ShowList(list);
    }

    private string NameOf(ListView list) => app.Progress.Goal is { } goal && goal.List == list.Id ? app.GoalName(goal) : app.ShortName(list);

    private void ShowList(ListView list)
    {
        name.Text = NameOf(list);
        about.Content = AboutLine(list);
        var placements = app.Placements(list);
        numbers = ListOutline.Numbers(placements);
        var rounds = app.RoundsOfCatalog;
        var tallies = RoundTally.Of(placements.Select(p => p.Item.Id).Distinct(), q => rounds.GetValueOrDefault(q), app.IsDone);
        var hasTabs = tallies.Count > 1;
        tabs.Visibility = hasTabs ? Visibility.Visible : Visibility.Collapsed;
        toolsRow.Margin = new Thickness(0, hasTabs ? 12 : 18, 0, 0);
        if (hasTabs)
        {
            if (!tallies.Any(t => t.Round == round)) round = tallies[0].Round;
            tabs.Show([.. tallies.Select(t => new RoundTab(t.Round, HomeFile.Shared.RoundOf(t.Round)?.Name ?? t.Round, $"{t.Done:N0} of {t.Questions.Count:N0}"))], round!);
            // One whose round isn't known is with the first, so no question is on no tab.
            placements = [.. placements.Where(p => (rounds.GetValueOrDefault(p.Item.Id) ?? tallies[0].Round) == round)];
        }
        var whole = ListOutline.Sections(placements, hasTabs);
        var ids = ListOutline.Ids(whole);
        var showsDifficulty = ShowsDifficulty(ids.Select(app.WorkKindOf));
        if (showsDifficulty != showsCompanies)
        {
            showsCompanies = showsDifficulty;
            Lay();
        }
        // Nothing where the control isn't on screen, so a choice made on another tab can't empty this one.
        var wanted = showsDifficulty ? difficulty : null;
        stretch = [.. placements.Where(p => p.Item.ResolvedTier == CatalogLists.Tier.Stretch).Select(p => p.Item.Id)];
        var taught = ids.Count(app.OpensLessons);
        var mixesLessons = taught > 0 && taught < ids.Count;
        var lessons = lessonsOnly && mixesLessons;
        sections = [.. whole.Select(s => s with { Rows = [.. s.Rows.Where(r => IsVisible(r.Id, wanted, lessons))] }).Where(s => s.Rows.Count > 0)];
        shown = ListOutline.Ids(sections);
        static Visibility When(bool shows) => shows ? Visibility.Visible : Visibility.Collapsed;
        corePill.Show("Core only", coreOnly);
        corePill.Visibility = When(stretch.Count > 0);
        hidePill.Show("Hide done", hideDone);
        lessonsPill.Show(ExploreText.WithLessons, lessonsOnly);
        lessonsPill.Visibility = When(mixesLessons);
        chipsMore = (stretch.Count > 0 ? 87 : 0) + (mixesLessons ? 134 : 0);
        difficultyPill.Show(wanted?.ToString() ?? "Difficulty", wanted is not null);
        difficultyPill.Visibility = When(showsDifficulty);

        // The rows are made again only when other questions, another order or another width shows: a mark changes the rows it is on.
        var now = string.Join('\n', sections.Select(s => s.Title + "\t" + string.Join('\t', s.Rows.Select(r => r.Id + "/" + r.Topic)))) + $"\n{layout.Column}/{layout.TopicWidth}/{layout.CompanyWidth}";
        if (now != drawn)
        {
            drawn = now;
            ShowTools(list);
            ShowRows(list, ids, whole);
            app.SettleOpenCard(shown, NameOf(list), numbers);
        }
        else
        {
            foreach (var row in rowOf.Values) row.ShowStatus();
            foreach (var (words, section) in counts) words.Text = CountOf(whole, section);
            ShowTools(list);
        }
        var tally = app.Tally(list);
        totals.Text = $"{tally.Done:N0} of {tally.Total:N0} done" + (Tiers(list) is { } tiers ? $" · {tiers}" : "");
        totals.Visibility = When(layout.ShowsTotals);
        side.Show(tally.Done, tally.Total, Tiers(list), whole, [.. sections.Select(s => s.Title).OfType<string>()], showsDifficulty, layout);
        if (!isPutting) adding?.Follow();
        LightTopic();
    }

    /// A list with Stretch questions also counts Core apart.
    private string? Tiers(ListView list)
    {
        var (core, more) = (app.CatalogProgress(list, CatalogLists.Tier.Core), app.CatalogProgress(list, CatalogLists.Tier.Stretch));
        return more.Total > 0 ? $"Core {core.Solved}/{core.Total} · Stretch {more.Solved}/{more.Total}" : null;
    }

    private bool IsVisible(string question, Difficulty? wanted, bool lessons) =>
        !(coreOnly && stretch.Contains(question)) && !(hideDone && app.IsDone(question)) && !(lessons && !app.OpensLessons(question)) && Meets(wanted, app.WorkKindOf(question), () => app.RowDifficulty(question));

    /// How much of a heading's questions are done, whatever the filters hide.
    private string CountOf(List<ListOutline.Section> whole, ListOutline.Section section)
    {
        var all = whole.FirstOrDefault(s => s.Title == section.Title)?.Rows ?? section.Rows;
        return SectionCount(all.Count(r => app.IsDone(r.Id)), all.Count);
    }

    /// Under the name: how long until the goal's interview and where it is, whose list it is, or what a curated list is for.
    private FrameworkElement AboutLine(ListView list)
    {
        TextBlock Words(string text)
        {
            var words = Ui.Text(text, 14, Palette.Label2);
            words.TextWrapping = TextWrapping.Wrap;
            words.LineHeight = 19;
            return words;
        }
        if (app.Progress.Goal is { } goal && goal.List == list.Id && (goal.Date is not null || goal.Company is not null || app.GoalName(goal) != app.ShortName(list)))
        {
            var line = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 9 };
            void Dot() { if (line.Children.Count > 0) line.Children.Add(Ui.Text("·", 14, Palette.Glyph3)); }
            // The goal has a name of its own, so what it is worked through has to be said.
            if (app.GoalName(goal) != app.ShortName(list)) line.Children.Add(Words(app.ShortName(list)));
            if (goal.Date is { } date)
            {
                Dot();
                line.Children.Add(Words(GoalDays.Left(date)));
            }
            if (goal.Company is not { } company) return line;
            Dot();
            var role = goal.Family is { } family ? app.Repo?.Ladder(company).FirstOrDefault(l => l.Family.Id == family).Family?.Name : null;
            var said = HomeProgress.CompanyLink(role, app.CompanyName(company));
            var words = Ui.Text(said, 14, Palette.AccentText, FontWeights.Medium);
            words.LineHeight = 19;
            var link = new PlainButton { Content = words, HorizontalAlignment = HorizontalAlignment.Left };
            link.Click += (_, _) => app.OpenCompany(company, family: goal.Family, band: goal.Band);
            Hover.Track(link, (hovering, pressed) => words.Opacity = pressed ? 0.6 : hovering ? 0.85 : 1);
            AutomationProperties.SetName(link, said);
            line.Children.Add(link);
            return line;
        }
        if (!list.IsMine) return Words(About(HomeFile.Shared.Lists.GetValueOrDefault(list.Id), list.List.Description));
        return Words(app.RoundWords(list, app.RoundsOfCatalog) is { Length: > 0 } holds ? $"Your list · {holds}" : "Your list");
    }

    /// A goal can outlive its list: a calm way to choose another.
    private FrameworkElement? Gone()
    {
        if (app.IsCatalogOpening) return null;
        if (app.Progress.Goal?.List != id) return new EmptyNote("square.stack.3d.up", "This list is gone", "It may have been deleted, or OpenGrind no longer has it.");
        var choose = new OpenGrindButton(OpenGrindButton.Words("Choose a list", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Page), OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Page)
        {
            HorizontalAlignment = HorizontalAlignment.Center, IsEnabled = !app.ProgressIsReadOnly,
        };
        choose.Click += (_, _) => app.AskForGoalList();
        return new EmptyNote("square.stack.3d.up", "The list for this goal is gone", "Choose another. The goal keeps its name and date, and your progress stays.", choose);
    }

    // Filters and tools

    private void ChooseRound(string chosen)
    {
        if (chosen == round) return;
        round = chosen;
        Chose(RoundMemo, chosen);
        scroller.ChangeView(null, 0, null, disableAnimation: true);
    }

    private void ChooseDifficulty()
    {
        if (menu is { IsOpen: true }) { menu.Close(); return; }
        CardMenuItem Item(string title, Difficulty? level) => new(title, () =>
        {
            menu?.Close();
            difficulty = level;
            Chose(DifficultyMemo, level?.ToString().ToLowerInvariant());
        }, isChosen: difficulty == level);
        menu = CardPopover.Open(difficultyPill, new CardMenu([Item("Any", null), Item("Easy", Difficulty.Easy), Item("Medium", Difficulty.Medium), Item("Hard", Difficulty.Hard)], 160));
    }

    private void ClearFilters()
    {
        (coreOnly, hideDone, lessonsOnly, difficulty) = (false, false, false, null);
        foreach (var key in new[] { CoreMemo, HideDoneMemo, LessonsMemo, DifficultyMemo }) app.SetMemo(key, null);
        Show();
    }

    private void Chose(string key, string? value)
    {
        app.SetMemo(key, value);
        Show();
    }

    private void ShowTools(ListView list)
    {
        var interviews = app.AssessmentPool(shown).Count;
        var says = layout.Tools(chipsMore);
        var signature = $"{says}/{interviews > 0}";
        if (tools.Tag as string != signature)
        {
            tools.Tag = signature;
            tools.Children.Clear();
            OpenGrindButton Tool(string symbol, double size, string? words, string means, Action action, bool isBold = false)
            {
                var glyph = ListHeader.Glyph(symbol, size, isBold);
                UIElement label = words is null ? glyph : Ui.Row(7, glyph, OpenGrindButton.Words(words, size: OpenGrindButton.Size.Page));
                var button = new OpenGrindButton(label, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Page, words is null ? OpenGrindButton.GlyphInset : null) { HorizontalAlignment = HorizontalAlignment.Left };
                button.Click += (_, _) => RowClick.OnFirst(action);
                AutomationProperties.SetName(button, means);
                tools.Children.Add(button);
                return button;
            }
            string? Fits(string whole, string? less) => says switch { ListPageLayout.ToolsType.Whole => whole, ListPageLayout.ToolsType.Short => less, _ => null };
            addButton = list.IsMine ? Tool("plus", 11.5, Fits("Add questions", "Add"), "Add questions", () => SetFinding(!isFinding), isBold: true) : null;
            if (interviews > 0)
            {
                // The words go first on a list of yours, which has one tool more.
                var words = list.IsMine ? Fits("Assessment", null) : says == ListPageLayout.ToolsType.Glyphs ? null : "Assessment";
                Tool("timer", 13, words, "Assessment from this list", () => app.StartAssessment(shown)).Tag = "assessment";
            }
            Tool("shuffle", 13, Fits("Random question", "Random"), "Random question", OpenRandom).Help("Any question here you haven't done").Tag = "random";
        }
        foreach (var button in tools.Children.OfType<OpenGrindButton>())
        {
            if (button.Tag as string == "random") button.IsEnabled = shown.Count > 0;
            if (button.Tag as string != "assessment") continue;
            button.IsEnabled = app.CanStartSomethingNew;
            var which = interviews == 1 ? "the one unsolved question here that works" : $"one of the {interviews:N0} unsolved questions here that work";
            button.Help(app.CanStartSomethingNew ? $"A timed interview on {which} as an interview. Its name stays hidden until the report." : "Finish the session that's open first.");
        }
        if (addButton is not null)
        {
            addButton.IsEnabled = !app.ProgressIsReadOnly;
            addButton.Stands = isFinding ? OpenGrindButton.Standing.Held : OpenGrindButton.Standing.Rest;
        }
    }

    /// One you haven't done from what the page shows, never the one just shown while there is another.
    private void OpenRandom()
    {
        if (app.List(id) is not { } list || HomeFile.Random(shown, app.IsDone, app.OpenCardID ?? lastRandom) is not { } pick) return;
        lastRandom = pick;
        app.OpenListRow(pick, id, shown, NameOf(list), toggles: false, numbers);
    }

    private void SetFinding(bool finds, QuestionFinderView? before = null)
    {
        if (app.List(id) is not { IsMine: true } || finds == isFinding) return;
        isFinding = finds;
        adding = finds ? new QuestionFinderView(app, id, isAlone: false, () => tabs.Visibility == Visibility.Visible ? round : null, Put, GoToRow, CloseFinder, before) { Margin = new Thickness(0, 16, 0, 0) } : null;
        finder.Content = adding;
        if (addButton is not null) addButton.Stands = finds ? OpenGrindButton.Standing.Held : OpenGrindButton.Standing.Rest;
        if (adding is not { } box) return;
        box.Loaded += (_, _) => box.TakeKeyboard();
    }

    private void CloseFinder()
    {
        SetFinding(false);
        addButton?.Focus(FocusState.Programmatic);
    }

    /// A question is going in, and the finder's rows stay though the page goes to another tab.
    private bool isPutting;

    /// Adds what the finder found. It is first in its tab (`ListMaking.AddingQuestion`), right under the finder.
    private void Put(string question)
    {
        Uncover(question);
        isPutting = true;
        app.AddToMyList(id, question);
        isPutting = false;
        adding?.Stands();
    }

    /// A question the finder says is in the list already: its row, in the middle of the page.
    private void GoToRow(string question)
    {
        Uncover(question);
        isPutting = true;
        Show();
        isPutting = false;
        adding?.Stands();
        scroller.UpdateLayout();
        if (!placeOf.TryGetValue(question, out var y)) return;
        var offset = Math.Clamp(RowsTop + y - (scroller.ViewportHeight - ListItemRow.RowHeight) / 2, 0, scroller.ScrollableHeight);
        rows.Reach(offset - RowsTop, offset - RowsTop + scroller.ViewportHeight);
        scroller.ChangeView(null, offset, null);
    }

    /// The page goes to the question's tab, and a filter that would hide it goes off.
    private void Uncover(string question)
    {
        void Off(ref bool filter, string key)
        {
            filter = false;
            app.SetMemo(key, null);
        }
        if (coreOnly && app.List(id)?.Items.FirstOrDefault(i => i.Id == question)?.ResolvedTier == CatalogLists.Tier.Stretch) Off(ref coreOnly, CoreMemo);
        if (hideDone && app.IsDone(question)) Off(ref hideDone, HideDoneMemo);
        if (lessonsOnly && !app.OpensLessons(question)) Off(ref lessonsOnly, LessonsMemo);
        if (!Meets(difficulty, app.WorkKindOf(question), () => app.RowDifficulty(question)))
        {
            difficulty = null;
            app.SetMemo(DifficultyMemo, null);
        }
        if (app.RoundsOfCatalog.GetValueOrDefault(question) is not { } its) return;
        round = its;
        app.SetMemo(RoundMemo, its);
    }

    // Rows

    private void ShowRows(ListView list, List<string> ids, List<ListOutline.Section> whole)
    {
        rowOf.Clear();
        placeOf.Clear();
        headings.Clear();
        counts.Clear();
        wentTo = null;
        var views = new List<(double, Func<FrameworkElement>)>();
        double y = 0;
        void Add(double height, Func<FrameworkElement> make) { views.Add((height, make)); y += height; }
        var title = NameOf(list);
        Action? Removing(string question) => list.IsMine && !app.ProgressIsReadOnly ? () => app.RemoveFromMyList(id, question) : null;
        foreach (var section in sections)
        {
            if (section.Title is { } heading)
            {
                headings.Add((heading, y));
                Add(HeadingHeight, () => Heading(section, CountOf(whole, section)));
            }
            else Add(20, () => new Border());
            for (var i = 0; i < section.Rows.Count; i++)
            {
                var (row, isFirst) = (section.Rows[i], i == 0);
                placeOf.TryAdd(row.Id, y);
                Add(ListItemRow.RowHeight, () =>
                {
                    if (app.Entry(row.Id) is not { } entry) return new Border();
                    var topic = row.Topic ?? (entry.Topics.Count > 0 ? app.TopicName(entry.Topics[0]) : "");
                    if (string.Equals(topic, section.Title, StringComparison.OrdinalIgnoreCase)) topic = "";
                    var made = new ListItemRow(app, entry, topic, layout, isFirst, stretch.Contains(row.Id), toggles => app.OpenListRow(row.Id, id, shown, title, toggles, numbers), Removing(row.Id));
                    rowOf[row.Id] = made;
                    return made;
                });
            }
        }
        if (sections.Count == 0)
        {
            var isAllDone = hideDone && ids.All(app.IsDone);
            Add(60, () =>
            {
                var line = Ui.Row(12, Ui.Text(isAllDone ? "All done here." : "No questions match these filters.", 13, Palette.Label2),
                    isAllDone ? new HomeLink("Show done", () => { hideDone = false; Chose(HideDoneMemo, null); }) : new HomeLink("Clear filters", ClearFilters));
                line.Margin = new Thickness(ListItemRow.Inset, 20, 0, 0);
                line.VerticalAlignment = VerticalAlignment.Top;
                return line;
            });
        }
        rows.Show(views);
        Reach();
    }

    private const double HeadingHeight = 44;

    private Grid Heading(ListOutline.Section section, string count)
    {
        var title = Ui.Text(section.Title!, 15, Palette.Label, FontWeights.SemiBold);
        title.CharacterSpacing = Font.Tracking(-0.22, 15);
        AutomationProperties.SetHeadingLevel(title, AutomationHeadingLevel.Level2);
        var words = Ui.Text(count, 12.5, Palette.Label2);
        Typography.SetNumeralAlignment(words, FontNumeralAlignment.Tabular);
        // On the heading's baseline.
        words.Margin = new Thickness(0, 2, 0, 0);
        counts.Add((words, section));
        title.VerticalAlignment = words.VerticalAlignment = VerticalAlignment.Center;
        var row = Ui.Row(8, title, words);
        row.Margin = new Thickness(ListItemRow.Inset, 20, ListItemRow.Inset, 4);
        var holder = new Grid();
        holder.Children.Add(row);
        return holder;
    }

    /// Where the rows start in what the page scrolls.
    private double RowsTop => rows.IsLoaded && body.IsLoaded ? rows.TransformToVisual(body).TransformPoint(default).Y + body.Margin.Top : 200;

    /// Makes the rows on screen and those near it.
    private void Reach()
    {
        if (!ReferenceEquals(body.Content, page)) return;
        var top = scroller.VerticalOffset - RowsTop;
        rows.Reach(top, top + Math.Max(scroller.ViewportHeight, 600));
    }

    // The map

    private void GoTo(string title)
    {
        if (headings.FirstOrDefault(h => h.Title == title) is not { Title: not null } heading) return;
        // From the heading's words, whose own room above them the page's edge takes the place of.
        var offset = Math.Clamp(RowsTop + heading.Y + 20 - TopicTop, 0, scroller.ScrollableHeight);
        wentTo = (title, offset);
        side.Light(title);
        rows.Reach(offset - RowsTop, offset - RowsTop + scroller.ViewportHeight);
        scroller.ChangeView(null, offset, null);
    }

    /// Lights the topic at the top of the page; one just gone to stays lit until the page is scrolled away from it.
    private void LightTopic()
    {
        if (headings.Count == 0) { side.Light(null); return; }
        var offset = scroller.VerticalOffset;
        if (wentTo is { } there)
        {
            if (Math.Abs(offset - there.Offset) < 2) { arrived = true; return; }
            if (!arrived) return;
            wentTo = null;
        }
        arrived = false;
        var line = offset - RowsTop + 60;
        side.Light(headings.LastOrDefault(h => h.Y <= line).Title ?? headings[0].Title);
    }

    private bool arrived;

    // The card beside the list

    /// The card in the panel moved: its row stays in sight. A row just clicked is in sight already, so that doesn't scroll.
    private void CardMoved(string? card)
    {
        if (card is null) return;
        DispatcherQueue.TryEnqueue(() =>
        {
            if (!placeOf.TryGetValue(card, out var y) || !scroller.IsLoaded) return;
            var top = RowsTop + y;
            var offset = scroller.VerticalOffset;
            if (top - SightEdge < offset) offset = top - SightEdge;
            else if (top + ListItemRow.RowHeight + SightEdge > offset + scroller.ViewportHeight) offset = top + ListItemRow.RowHeight + SightEdge - scroller.ViewportHeight;
            else return;
            scroller.ChangeView(null, Math.Max(0, offset), null, disableAnimation: true);
        });
    }
}
