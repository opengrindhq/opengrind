// Ported in part: everything but a card or a story opened from a round, which open as a question's page.
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using OpenGrind.Session;
using Windows.Foundation;

namespace OpenGrind.App;

/// A company's page: what its interviews look like for a role and level (the Loop page), the questions it asks, and what people
/// shared. Read from catalog.db when the page opens and when the role or level changes.
///
/// The name, the tabs and the role and level stay at the top; under them each tab scrolls on its own. Questions shows one kind of
/// question at a time, picked with a tile for each kind, as one list of rows that are all the same height, so its scroll bar knows the
/// list's whole length from the start.
public sealed partial class CompanyScreen : UserControl
{
    private readonly AppModel app;
    private readonly string id;

    public enum Tab { Expect, Questions, Posts }

    public static string TabTitle(Tab tab) => tab switch { Tab.Expect => "What to expect", Tab.Questions => "Questions", _ => "Posts" };
    public static Tab? TabNamed(string? title) => new[] { Tab.Expect, Tab.Questions, Tab.Posts }.Where(t => TabTitle(t) == title).Select(t => (Tab?)t).FirstOrDefault();

    /// How far a tab was scrolled is kept for each tab, and on Questions for each kind at each role and level.
    private static string OffsetKey(Tab tab) => "scrollY." + TabTitle(tab);
    private string QuestionsKey(string section) => OffsetKey(Tab.Questions) + "." + string.Join(".", section, family ?? "", band ?? "");

    private Tab tab;
    private List<(CatalogRepository.Family Family, List<CatalogRepository.Rung> Rungs)> ladder = [];
    private string? family;
    private string? band;
    private CatalogRepository.LoopPage? page;
    /// The questions at this role and level by kind, all of them.
    private Dictionary<string, List<CatalogRepository.CompanyQuestion>> questions = [];
    private List<WorkKindSection> sections = [];
    private bool questionsAtLevel;
    private Dictionary<string, int> questionCounts = [];
    /// The kind of question the Questions tab shows. Null, or one this level doesn't have, is the first.
    private string? kind;
    private List<CatalogRepository.Category> categories = [];
    private (List<Experience> Rows, int Total) posts = ([], 0);
    private int postLimit = PostPage;
    private const int PostPage = 100;

    private string Name => app.CompanyName(id);
    private List<CatalogRepository.Rung> Rungs => ladder.FirstOrDefault(l => l.Family.Id == family).Rungs ?? [];
    private string FamilyName => ladder.FirstOrDefault(l => l.Family.Id == family).Family?.Name ?? "";
    private string LevelName => Rungs.FirstOrDefault(r => r.Band == band)?.Label ?? FamilyName;
    private bool HasQuestions => questionCounts.Values.Any(n => n > 0);
    private WorkKindSection? ShownSection => sections.FirstOrDefault(s => s.Id == kind) ?? sections.FirstOrDefault();

    // The page's pieces
    private readonly ContentPresenter headerBar = new();
    /// What stays at the top: the name, the tabs, the role and level, and on Questions the kinds and the list's column labels.
    private readonly ContentPresenter top = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly Microsoft.UI.Xaml.Shapes.Rectangle topLine = Hairline.Make();
    /// Under the top, the tab's own scroll viewer.
    private readonly ContentPresenter tabHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };

    public CompanyScreen(AppModel app, string id)
    {
        this.app = app;
        this.id = id;
        // Coming back to the page finds the tab, role, level and kind it was left on.
        tab = TabNamed(app.Memo("tab")) ?? Tab.Expect;
        family = app.Memo("family");
        band = app.Memo("band");
        kind = app.Memo("kind");

        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.Children.Add(headerBar);
        var topHolder = new Grid();
        topHolder.Children.Add(top);
        topLine.VerticalAlignment = VerticalAlignment.Bottom;
        topLine.Visibility = Visibility.Collapsed;
        topHolder.Children.Add(topLine);
        Grid.SetRow(topHolder, 1);
        grid.Children.Add(topHolder);
        Grid.SetRow(tabHost, 2);
        grid.Children.Add(tabHost);
        Content = grid;
        IsTabStop = false;

        Load();
        app.PropertyChanged += Changed;
        CompanyTourRequest.Changed += TourAsked;
        Unloaded += (_, _) => { app.PropertyChanged -= Changed; CompanyTourRequest.Changed -= TourAsked; };
    }

    // Reading

    private void Load()
    {
        if (app.Repo is not { } repo) { Render(); return; }
        ladder = repo.Ladder(id);
        categories = repo.Categories();
        // The role and level someone said they are preparing for, where this company has them.
        var start = HomeFile.Shared.CompanyStart(app.Settings.Preparing);
        if (family is null || !ladder.Any(l => l.Family.Id == family))
        {
            family = start.Families.FirstOrDefault(f => ladder.Any(l => l.Family.Id == f)) ?? ladder.FirstOrDefault().Family?.Id;
            band = null;
        }
        // Else mid level when the ladder has it: the level most people ask about.
        if (!Rungs.Any(r => r.Band == band))
            band = new[] { start.Band, "mid" }.OfType<string>().FirstOrDefault(b => Rungs.Any(r => r.Band == b)) ?? Rungs.FirstOrDefault()?.Band;
        ReadPage();
        ReadQuestions();
        ReadPosts();
        Render();
    }

    private void ReadPosts() => posts = app.Posts(id, postLimit);

    private void ReadPage() => page = app.Repo?.LoopPageFor(id, family, band);

    private void ScopeChanged()
    {
        app.SetMemo("family", family);
        app.SetMemo("band", band);
        ReadPage();
        ReadQuestions();
        Render();
    }

    /// Each kind's questions at the chosen level, or the company's when no report names it. All of them: a kind's tile says how many
    /// are done, and its list holds every one.
    private void ReadQuestions()
    {
        if (app.Repo is not { } repo) return;
        var read = new Dictionary<string, List<CatalogRepository.CompanyQuestion>>();
        var atLevel = false;
        questionCounts = repo.CompanyQuestionCounts(id, family, band);
        sections = WorkKindWords.Sections(categories, questionCounts);
        foreach (var section in sections)
        {
            foreach (var category in section.Categories)
            {
                var result = repo.CompanyQuestions(id, category, family, band, limit: null);
                if (!read.TryGetValue(section.Id, out var list)) read[section.Id] = list = [];
                list.AddRange(result.Rows);
                atLevel = atLevel || result.AtLevel;
            }
        }
        questions = read;
        questionsAtLevel = atLevel;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(AppModel.CatalogRevision):
                Load();
                break;
            case nameof(AppModel.CompanyLandings):
                tab = TabNamed(app.Memo("tab")) ?? Tab.Expect;
                family = app.Memo("family");
                band = app.Memo("band");
                kind = app.Memo("kind");
                // Opened afresh: every tab starts again at its top.
                foreach (var key in new[] { OffsetKey(Tab.Expect), OffsetKey(Tab.Posts) }.Concat(sections.Select(s => QuestionsKey(s.Id)))) app.SetMemo(key, null);
                Load();
                break;
            case nameof(AppModel.Progress):
                ReadPosts();
                Render();
                break;
            case nameof(AppModel.ShareNotices):
                RenderTop();
                break;
        }
    }

    private void TourAsked()
    {
        tab = CompanyTourRequest.Asked ?? Tab.Expect;
        app.SetMemo("tab", TabTitle(tab));
        if (CompanyTourRequest.BandAsked is { } asked) { band = asked; ScopeChanged(); }
        else Render();
    }

    private void SetTab(Tab to)
    {
        if (tab == to) return;
        tab = to;
        app.SetMemo("tab", TabTitle(tab));
        Render();
    }

    private void SetKind(string to)
    {
        if (kind == to) return;
        kind = to;
        app.SetMemo("kind", kind);
        Render();
    }

    /// A round's way to the questions: the Questions tab, on that round's kind.
    private void SeeAll(string? category)
    {
        if (sections.FirstOrDefault(s => s.Categories.Contains(category ?? "")) is { } section)
        {
            kind = section.Id;
            app.SetMemo("kind", kind);
        }
        tab = Tab.Questions;
        app.SetMemo("tab", TabTitle(tab));
        Render();
    }

    /// The goal's level in this company's own words, when this page can show it.
    private string? GoalLevel(LocalProgress.GoalType goal) =>
        ladder.FirstOrDefault(l => l.Family.Id == goal.Family).Rungs?.FirstOrDefault(r => r.Band == goal.Band)?.Label;

    /// To the goal's role and level when this page has them, otherwise to the goal's list.
    private void ShowGoal(LocalProgress.GoalType goal)
    {
        if (GoalLevel(goal) is not null)
        {
            family = goal.Family;
            band = goal.Band;
            tab = TabShowingGoal(tab);
            app.SetMemo("tab", TabTitle(tab));
            ScopeChanged();
        }
        else if (app.GoalList is { } list) app.Open(new AppModel.Route.List(list.Id));
    }

    /// Posts don't depend on the level, so going to the goal from there would change nothing you can see.
    public static Tab TabShowingGoal(Tab from) => from == Tab.Posts ? Tab.Questions : from;

    private void OpenSheet(bool makeGoal)
    {
        if (app.CompanyListDraft(id, family, band, makeGoal) is { } draft) app.ListSheet = new ListSheet.Company(draft);
    }

    // Drawing

    private void Render()
    {
        RenderHeaderRow();
        RenderTop();
        RenderTab();
    }

    /// The top row: the way back, and the pin.
    private void RenderHeaderRow() =>
        headerBar.Content = new PageHeader(app, actions: new PinButton(app.IsPinned(id), Name, () => app.TogglePin(id), flushTrailing: true));

    private FrameworkElement Header()
    {
        var name = Ui.Text(Name, 24, Palette.Label, FontWeights.Bold);
        name.CharacterSpacing = Font.Tracking(-0.84, 24);
        name.VerticalAlignment = VerticalAlignment.Center;
        AutomationProperties.SetHeadingLevel(name, AutomationHeadingLevel.Level1);
        var row = new Grid { ColumnSpacing = 14, Margin = new Thickness(0, 4, 0, 10) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.Children.Add(new CompanyTile(Name, 42));
        Grid.SetColumn(name, 1);
        row.Children.Add(name);
        if (app.GoalForCompany(id) is { } goal && !app.IsGoal(id, family, band))
        {
            var level = GoalLevel(goal);
            var button = new OpenGrindButton(OpenGrindButton.Label("flag.fill", CompanyPageWords.GoalElsewhere(level)), OpenGrindButton.Kind.Secondary);
            button.Click += (_, _) => ShowGoal(goal);
            button.Help(CompanyPageWords.GoalElsewhereHelp(Name, level));
            Grid.SetColumn(button, 2);
            row.Children.Add(button);
        }
        return row;
    }

    /// The name, the tabs, the role and level with what you can do with them, and on Questions the kinds and the list's column labels.
    private void RenderTop()
    {
        var column = new StackPanel();
        column.Children.Add(Header());
        // While the goal's notice for this company shows, it asks the same thing: the card waits.
        if (app.Progress.Goal is { } goal && goal.Company == id && !app.ShareNotices.Any(n => n.IsGoalAsk(id)))
            column.Children.Add(new ShareGoalCard(Name, () => app.ShareInterview(id, goal.Family, goal.Band)) { Margin = new Thickness(0, 0, 0, 14) });
        var controls = new StackPanel { Spacing = 14 };
        controls.Children.Add(Tabs());
        if (ladder.Count > 0 || HasQuestions) controls.Children.Add(ScopeRow());
        if (tab == Tab.Questions && sections.Count > 0) controls.Children.Add(KindTiles());
        column.Children.Add(controls);
        var listed = tab == Tab.Questions && ShownSection is not null;
        if (listed && ShownSection is { } section)
        {
            var heading = new CompanyQuestionsHeading(app, Name, ladder.Count == 0 ? "" : LevelName, questionsAtLevel, questions.GetValueOrDefault(section.Id) ?? [])
            {
                Margin = new Thickness(0, 14, 0, 0),
            };
            column.Children.Add(heading);
        }
        column.Margin = new Thickness(Metrics.PageMargin, 0, Metrics.PageMargin, listed ? 0 : 12);
        top.Content = column;
        topLine.Visibility = Visibility.Collapsed;
    }

    private FrameworkElement Tabs()
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 22 };
        foreach (var item in new[] { Tab.Expect, Tab.Questions, Tab.Posts })
        {
            var on = item == tab;
            var words = Ui.Text(TabTitle(item), 13, on ? Palette.Label : Palette.Label3, on ? FontWeights.SemiBold : FontWeights.Medium);
            words.VerticalAlignment = VerticalAlignment.Center;
            var underline = new Border { Height = 2, CornerRadius = new CornerRadius(1), Background = on ? Palette.AccentColor : null, VerticalAlignment = VerticalAlignment.Bottom };
            var face = new Grid { Height = 44, Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) };
            face.Children.Add(words);
            face.Children.Add(underline);
            var button = new PlainButton { Content = face, HorizontalAlignment = HorizontalAlignment.Left };
            button.Lift();
            var target = item;
            button.Click += (_, _) => SetTab(target);
            AutomationProperties.SetName(button, TabTitle(item));
            row.Children.Add(button);
        }
        var holder = new Grid();
        var line = Hairline.Make();
        line.VerticalAlignment = VerticalAlignment.Bottom;
        holder.Children.Add(line);
        holder.Children.Add(row);
        return holder;
    }

    /// The role and level, and at the right end what you can make of them. The level strip gives way; the buttons never do.
    private FrameworkElement ScopeRow()
    {
        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var actions = ScopeActions();
        Grid.SetColumn(actions, 1);
        if (ladder.Count > 0) row.Children.Add(Picker(row, actions));
        row.Children.Add(actions);
        return row;
    }

    /// The role, then the level in the company's own words.
    private FrameworkElement Picker(Grid row, FrameworkElement actions)
    {
        var line = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12, VerticalAlignment = VerticalAlignment.Center };
        FrameworkElement role;
        if (ladder.Count > 1)
        {
            role = new FilterMenu("Role", FamilyName, () => [.. ladder.Select(entry => new FilterMenu.Choice(entry.Family.Name, entry.Family.Id == family, () =>
            {
                family = entry.Family.Id;
                band = Rungs.FirstOrDefault(r => r.Band == band)?.Band ?? entry.Rungs.FirstOrDefault()?.Band;
                ScopeChanged();
            }))]);
        }
        else
        {
            var words = Ui.Text(FamilyName, 13, Palette.Label, FontWeights.SemiBold);
            words.VerticalAlignment = VerticalAlignment.Center;
            role = words;
        }
        line.Children.Add(role);
        // The whole ladder when it fits, a menu when it doesn't: a level's name is never cut.
        var track = ChoiceTrack.Make(Rungs.Select(r => r.Band).ToList(), band ?? "", to => { band = to; ScopeChanged(); }, value => Rungs.FirstOrDefault(r => r.Band == value)?.Label ?? value, compact: true);
        var menu = new FilterMenu("Level", LevelName, () => [.. Rungs.Select(rung => new FilterMenu.Choice(rung.Label, rung.Band == band, () => { band = rung.Band; ScopeChanged(); }))]);
        var level = new ContentPresenter { Content = track, VerticalAlignment = VerticalAlignment.Center };
        line.Children.Add(level);
        void Fit()
        {
            track.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            role.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            var room = row.ActualWidth - actions.ActualWidth - 12 - role.DesiredSize.Width - 12;
            level.Content = track.DesiredSize.Width <= room || room <= 0 ? track : menu;
        }
        row.SizeChanged += (_, _) => Fit();
        row.Loaded += (_, _) => Fit();
        return line;
    }

    /// Make a list or a goal of what's on screen; once this level is the goal, a way to it instead.
    private FrameworkElement ScopeActions()
    {
        var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right };
        if (app.IsGoal(id, family, band) && app.GoalList is { } list)
        {
            var flag = Ui.Row(7, Ui.Image("flag", 12, Palette.AccentText), Ui.Text("Your goal", 13, Palette.AccentText, FontWeights.SemiBold));
            foreach (var part in flag.Children.OfType<FrameworkElement>()) part.VerticalAlignment = VerticalAlignment.Center;
            actions.Children.Add(new Border { Height = 32, Padding = new Thickness(13, 0, 13, 0), CornerRadius = new CornerRadius(9), Background = Palette.AccentTint, Child = flag });
            var open = new OpenGrindButton(OpenGrindButton.Words("Open goal", size: OpenGrindButton.Size.Page), size: OpenGrindButton.Size.Page);
            open.Click += (_, _) => app.Open(new AppModel.Route.List(list.Id));
            actions.Children.Add(open);
        }
        else if (HasQuestions)
        {
            var create = new OpenGrindButton(Ui.Row(7, Ui.Image("plus", 12, Palette.AccentText), OpenGrindButton.Words("Create a list", size: OpenGrindButton.Size.Page)), size: OpenGrindButton.Size.Page);
            create.Click += (_, _) => OpenSheet(makeGoal: false);
            create.IsEnabled = !app.ProgressIsReadOnly;
            // With a goal for this company elsewhere, moving it here is an option, not the thing to do next.
            var kind = app.GoalForCompany(id) is null ? OpenGrindButton.Kind.Primary : OpenGrindButton.Kind.Secondary;
            var make = new OpenGrindButton(OpenGrindButton.Label("flag", "Make this my goal", kind, OpenGrindButton.Size.Page), kind, OpenGrindButton.Size.Page);
            make.Click += (_, _) => OpenSheet(makeGoal: true);
            make.IsEnabled = !app.ProgressIsReadOnly;
            actions.Children.Add(create);
            actions.Children.Add(make);
        }
        return actions;
    }

    /// A tile for each kind of question at this role and level, with how many are done: the Goal page's tiles. One is chosen.
    private FrameworkElement KindTiles()
    {
        var facts = app.WorkFacts;
        var tiles = new Grid { ColumnSpacing = 10, RowSpacing = 10, Margin = new Thickness(0, 4, 0, 0) };
        var built = (Columns: 0, Compact: false);
        void Build(double width)
        {
            var columns = HomeProgress.TileColumns(sections.Count, width);
            var compact = HomeProgress.TilesAreCompactInColumns(columns, width);
            if (built == (columns, compact)) return;
            built = (columns, compact);
            tiles.Children.Clear();
            tiles.RowDefinitions.Clear();
            tiles.ColumnDefinitions.Clear();
            for (var c = 0; c < columns; c++) tiles.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            for (var r = 0; r < (sections.Count + columns - 1) / columns; r++) tiles.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            for (var i = 0; i < sections.Count; i++)
            {
                var section = sections[i];
                var rows = questions.GetValueOrDefault(section.Id) ?? [];
                var tile = new KindTile(section.Name, (rows.Count(q => facts.IsDone(q.Id)), rows.Count), section.Id == ShownSection?.Id, compact, () => SetKind(section.Id));
                Grid.SetRow(tile, i / columns);
                Grid.SetColumn(tile, i % columns);
                tiles.Children.Add(tile);
            }
        }
        tiles.SizeChanged += (_, e) => Build(e.NewSize.Width);
        Build(Math.Max(0, ActualWidth - 2 * Metrics.PageMargin));
        return tiles;
    }

    /// Under the top, the tab's own scroll viewer. Each keeps how far it was scrolled.
    private void RenderTab()
    {
        FrameworkElement? empty = null;
        ScrollViewer? scroller;
        switch (tab)
        {
            case Tab.Expect:
                scroller = Scroller(ExpectTab(), OffsetKey(Tab.Expect));
                break;
            case Tab.Questions when ShownSection is { } section:
                scroller = QuestionList(section);
                break;
            case Tab.Questions:
                scroller = null;
                empty = new EmptyNote("doc.text.magnifyingglass", $"No questions for {Name} yet", "They appear here as people share them.")
                {
                    Margin = new Thickness(Metrics.PageMargin, 40, Metrics.PageMargin, 0), VerticalAlignment = VerticalAlignment.Top,
                };
                break;
            default:
                scroller = Scroller(PostsTab(), OffsetKey(Tab.Posts));
                break;
        }
        tabHost.Content = (FrameworkElement?)scroller ?? empty;
    }

    /// A tab's scroll viewer, with a hairline under the top once it has scrolled.
    private ScrollViewer Scroller(FrameworkElement content, string key)
    {
        content.Margin = new Thickness(Metrics.PageMargin, 4, Metrics.PageMargin, 28);
        var scroller = new ScrollViewer
        {
            Content = content, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, HorizontalScrollMode = ScrollMode.Disabled,
        };
        scroller.Keeps(app, key);
        scroller.ViewChanged += (_, _) => topLine.Visibility = scroller.VerticalOffset > 0.5 ? Visibility.Visible : Visibility.Collapsed;
        return scroller;
    }

    // What to expect

    private FrameworkElement ExpectTab()
    {
        if (page is not { } p)
        {
            var share = new OpenGrindButton(OpenGrindButton.Words("Share your interview"));
            share.Click += (_, _) => app.Show(AppModel.Section.Share);
            var empty = new EmptyNote("building.2", LevelName.Length == 0 ? $"No page yet for {Name}" : $"No page yet for {LevelName} at {Name}", "Yours could be the first.", share);
            empty.Margin = new Thickness(0, 40, 0, 0);
            return empty;
        }
        var column = new StackPanel();
        column.Children.Add(Provenance(p));
        if (p.IsWider) column.Children.Add(WiderNote(p));
        var hero = Hero(p);
        hero.Margin = new Thickness(0, 14, 0, 0);
        column.Children.Add(hero);
        for (var index = 0; index < p.Stages.Count; index++) column.Children.Add(StageView(p.Stages[index], index + 1));
        return column;
    }

    /// The page shows more than the level picked: said once, over what it is about.
    private FrameworkElement WiderNote(CatalogRepository.LoopPage page)
    {
        var words = Ui.Text(WiderText(page), 13, Palette.Warning, FontWeights.Medium);
        words.TextWrapping = TextWrapping.Wrap;
        words.LineHeight = 17.5;
        return new Border { Background = Palette.WarningFill, CornerRadius = new CornerRadius(9), Padding = new Thickness(13, 9, 13, 9), Margin = new Thickness(0, 12, 0, 0), Child = words };
    }

    private static FrameworkElement Provenance(CatalogRepository.LoopPage page)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        if (page.Basis == CatalogRepository.LoopPage.BasisType.Contributed)
        {
            var tag = Ui.Text("Contributed", 11.5, Palette.AccentText, FontWeights.SemiBold);
            tag.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(new Border { Height = 20, Padding = new Thickness(8, 0, 8, 0), CornerRadius = new CornerRadius(5), Background = Palette.AccentTint, Child = tag });
            row.Children.Add(Ui.Text("Written by people who went through this loop.", 13, Palette.Label2));
        }
        else row.Children.Add(Ui.Text("Built from people's reports", 13, Palette.Label2));
        return row;
    }

    private string WiderText(CatalogRepository.LoopPage page)
    {
        var familyWords = FamilyName.Length == 0 ? "engineers" : FamilyName.ToLowerInvariant();
        var shows = page.Scope == CatalogRepository.LoopPage.ScopeType.Company || page.Family is null ? $"everyone who interviewed at {Name}" : $"every level of {familyWords} at {Name}";
        return $"Not enough interviews at this level yet. This page shows {shows}.";
    }

    /// The loop at a glance: what an average loop holds, in words, then each kind of round and how often it comes up.
    private FrameworkElement Hero(CatalogRepository.LoopPage page)
    {
        // "Other" says nothing to prepare for.
        var loopRounds = (page.Stages.FirstOrDefault(s => s.Id == "loop")?.Rounds ?? []).Where(r => r.Kind != "other").ToList();
        var mix = loopRounds.Where(r => r.PerLoop is not null).Select(r => (Name: r.KindName, PerLoop: r.PerLoop!.Value)).ToList();
        // Questions asked inside other rounds count too: Amazon's leadership questions come in the coding and design rounds.
        var inside = LoopWords.InsideKinds([.. loopRounds.Where(r => r.PerLoop is not null).Select(r => (r.KindName, r.PerLoop!.Value, r.Also))]);
        var insideFloor = new Dictionary<string, double>();
        foreach (var item in inside) insideFloor[item.Name] = insideFloor.TryGetValue(item.Name, out var was) ? Math.Max(was, item.PerLoop) : item.PerLoop;
        var lead = LoopWords.Headline(mix);
        var headline = lead
            ?? (page.Rounds is { } rounds ? $"Usually {LoopWords.RoundsText(rounds)} {(LoopWords.RoundsText(rounds) == "1" ? "round" : "rounds")}" : null)
            ?? StageLine(page.Stages);
        var detail = LoopWords.Detail(lead is null ? null : page.Rounds, mix, inside);
        var column = new StackPanel();
        var big = Ui.Text(headline, 22, Palette.Label, FontWeights.Bold);
        big.CharacterSpacing = Font.Tracking(-0.66, 22);
        big.LineHeight = 30;
        big.TextWrapping = TextWrapping.Wrap;
        big.MaxWidth = Metrics.ReadingWidth;
        big.HorizontalAlignment = HorizontalAlignment.Left;
        column.Children.Add(big);
        if (detail is not null)
        {
            var small = Ui.Text(detail, 13, Palette.Label2);
            small.TextWrapping = TextWrapping.Wrap;
            small.LineHeight = 17.5;
            small.Margin = new Thickness(0, 5, 0, 0);
            column.Children.Add(small);
        }
        if (mix.Count > 0)
        {
            var cells = mix.Select(part => Ui.Row(7, Ui.Text(part.Name, 13, Palette.Label, FontWeights.SemiBold),
                Ui.Text(LoopWords.Legend(part.PerLoop, insideFloor.TryGetValue(part.Name, out var floor) ? floor : null), 13, Palette.Label2))).ToList();
            foreach (var cell in cells) cell.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            // Columns of one width from the left, and a grid, so no entry is left alone on a line at any width. A long entry may run a little
            // into the gap after it: each is on a canvas, which cuts nothing off.
            const double gap = 28;
            var each = Math.Max(172, cells.Max(c => c.DesiredSize.Width) - gap + 10);
            var grid = new AdaptiveGrid(each, gap, 8) { Margin = new Thickness(0, 16, 0, 0), HorizontalAlignment = HorizontalAlignment.Left, MaxWidth = cells.Count * (each + gap) - gap };
            foreach (var cell in cells) grid.Children.Add(new Canvas { Height = Math.Ceiling(cell.DesiredSize.Height), Children = { cell } });
            column.Children.Add(grid);
        }
        var box = Card.Make(column, 0, 14);
        // The card's hairline takes the last point of each.
        box.Padding = new Thickness(20, 19, 20, 19);
        box.HorizontalAlignment = HorizontalAlignment.Stretch;
        return box;
    }

    /// "Phone screen, then the loop": the stages in order, when there is no count of rounds to lead with.
    public static string StageLine(List<CatalogRepository.LoopPage.Stage> stages)
    {
        if (stages.Count == 0) return "No stages described yet";
        return string.Join(", then ", new[] { stages[0].Name }.Concat(stages.Skip(1).Select(s => char.ToLowerInvariant(s.Name[0]) + s.Name[1..])));
    }

    /// One stage of the loop: a numbered pin, then its rounds.
    private FrameworkElement StageView(CatalogRepository.LoopPage.Stage stage, int number)
    {
        // Only the kinds of round that have questions to open are rows.
        var linked = stage.Rounds.Where(r => r.Questions.Count > 0).ToList();
        // Nothing to open under it: a short step beside its number, not a section with nothing in it.
        var isStep = linked.Count == 0;

        var digit = Ui.Text(number.ToString(), 11, Palette.Label2, FontWeights.SemiBold, mono: true);
        digit.HorizontalAlignment = HorizontalAlignment.Center;
        digit.VerticalAlignment = VerticalAlignment.Center;
        var circle = new Border { Width = 24, Height = 24, CornerRadius = new CornerRadius(12), Background = Palette.Raised2, Child = digit, VerticalAlignment = VerticalAlignment.Top };
        var heading = isStep ? Ui.Text(stage.Name, 13.5, Palette.Label2, FontWeights.Medium) : Ui.Text(stage.Name, 15, Palette.Label, FontWeights.SemiBold);
        if (!isStep) heading.CharacterSpacing = Font.Tracking(-0.22, 15);
        heading.VerticalAlignment = VerticalAlignment.Center;
        AutomationProperties.SetHeadingLevel(heading, AutomationHeadingLevel.Level2);
        var body = new StackPanel { Spacing = 8 };
        // As tall as the pin beside it, and centred on it.
        body.Children.Add(new Grid { MinHeight = 24, Children = { heading } });
        if (!isStep)
        {
            var rows = new StackPanel();
            for (var index = 0; index < linked.Count; index++)
            {
                if (index > 0) rows.Children.Add(Hairline.Make());
                rows.Children.Add(RoundRow(stage, linked[index]));
            }
            body.Children.Add(new Border { Background = Palette.Panel, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Child = rows });
        }
        var grid = new Grid { ColumnSpacing = 14, Margin = new Thickness(0, 18, 0, 0) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(body, 1);
        grid.Children.Add(circle);
        grid.Children.Add(body);
        return grid;
    }

    /// A kind of round in a stage: its name, the questions it asked, and the way to the rest of them.
    private FrameworkElement RoundRow(CatalogRepository.LoopPage.Stage stage, CatalogRepository.LoopPage.Round round)
    {
        var left = new StackPanel { Width = 186 };
        var kindName = Ui.Text(round.KindName, 13, Palette.Label, FontWeights.SemiBold);
        kindName.VerticalAlignment = VerticalAlignment.Center;
        // On the line of the first row of chips.
        left.Children.Add(new Grid { MinHeight = 26, Children = { kindName } });
        if (LoopWords.AlsoAsks(round.Also) is { } also)
        {
            var words = Ui.Text(also, 12, Palette.Label2);
            words.TextWrapping = TextWrapping.Wrap;
            left.Children.Add(words);
        }
        var chips = new ChipFlow(6);
        var deck = round.Questions.Select(q => q.Id).ToList();
        var deckTitle = stage.Id == "loop" ? round.KindName : $"{stage.Name}, {LoopWords.Lowered(round.KindName)}";
        foreach (var question in round.Questions)
        {
            var asked = question;
            var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 5 };
            if (app.IsDone(question.Id)) row.Children.Add(new QuestionGlyph(app, question.Id, app.Entry(question.Id)?.Domain, size: 13));
            var title = Ui.Text(question.Title, 12.5, Palette.Label, FontWeights.Medium);
            title.MaxLines = 1;
            title.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(title);
            var face = new Border
            {
                Height = 26, Padding = new Thickness(10, 0, 10, 0), CornerRadius = new CornerRadius(7), Background = Palette.Raised, BorderBrush = Palette.Line2,
                BorderThickness = new Thickness(1), Child = row,
            };
            var button = new PlainButton { Content = face, HorizontalAlignment = HorizontalAlignment.Left };
            button.Lift();
            button.Click += (_, _) => app.OpenCompanyQuestion(asked.Id, deck, deckTitle, inRound: true);
            button.Help(question.Title);
            AutomationProperties.SetName(button, question.Title);
            if (QuestionContextMenu.Make(app, question.Id, () => app.OpenCompanyQuestion(asked.Id, deck, deckTitle, inRound: true)) is { } menu) button.ContextFlyout = menu;
            chips.Children.Add(button);
        }
        var grid = new Grid { ColumnSpacing = 14, Padding = new Thickness(13) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(chips, 1);
        grid.Children.Add(left);
        grid.Children.Add(chips);
        // Only where the Questions tab has a section for this kind at this role and level.
        if (round.Questions.Count > 0 && round.Category is { } category && questionCounts.GetValueOrDefault(category) > 0)
        {
            var see = new OpenGrindButton(OpenGrindButton.Words("See all questions", size: OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small) { VerticalAlignment = VerticalAlignment.Top };
            see.Click += (_, _) => SeeAll(round.Category);
            see.Help("Open the Questions tab at this kind of round");
            Grid.SetColumn(see, 2);
            grid.Children.Add(see);
        }
        return grid;
    }

    // Questions

    /// One kind's questions, every one, likeliest first: rows of one height alone in their scroll viewer, so it knows the list's whole length
    /// from the start and draws only the rows near the screen.
    private ScrollViewer QuestionList(WorkKindSection section)
    {
        var rows = questions.GetValueOrDefault(section.Id) ?? [];
        var shown = rows.Select(r => r.Id).ToList();
        var listTitle = $"{Name}, {section.Name}";
        var grid = new RowGrid(rows.Count, i => new CompanyQuestionRow(app, rows[i], shown, listTitle), RowRule.BelowIn(CompanyQuestionRow.Inset), maxColumns: 1,
            rowHeight: CompanyQuestionRow.RowHeight)
        {
            Margin = new Thickness(Metrics.PageMargin - CompanyQuestionRow.Inset, 0, Metrics.PageMargin - CompanyQuestionRow.Inset, 28),
        };
        var scroller = new ScrollViewer
        {
            Content = grid, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, HorizontalScrollMode = ScrollMode.Disabled,
        };
        scroller.Keeps(app, QuestionsKey(section.Id));
        return scroller;
    }

    // Posts

    private FrameworkElement PostsTab()
    {
        if (posts.Rows.Count == 0)
        {
            var share = new OpenGrindButton(OpenGrindButton.Words("Share your interview"));
            share.Click += (_, _) => app.Show(AppModel.Section.Share);
            var empty = new EmptyNote("text.bubble", $"No posts about {Name} yet", "Yours could be the first.", share);
            empty.Margin = new Thickness(0, 40, 0, 0);
            return empty;
        }
        var column = new StackPanel { Spacing = 6 };
        // Laid out at once, 100 at a time: a post's height is its own.
        var rows = new RowGrid(posts.Rows.Count, i =>
        {
            var post = posts.Rows[i];
            return new FeedRow(app, post, showsCompany: false, action: () => app.Open(new AppModel.Route.Experience(post.Id))) { Margin = new Thickness(-FeedRow.Inset, 0, -FeedRow.Inset, 0) };
        }, RowRule.None, rowSpacing: 6);
        column.Children.Add(rows);
        if (posts.Total > posts.Rows.Count)
        {
            var more = new OpenGrindButton(OpenGrindButton.Words($"Show more, {posts.Rows.Count:N0} of {posts.Total:N0} so far", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small)
            {
                HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(-OpenGrindButton.Inset(OpenGrindButton.Size.Small), 4, 0, 0),
            };
            more.Click += (_, _) =>
            {
                postLimit += PostPage;
                ReadPosts();
                var keep = (tabHost.Content as ScrollViewer)?.VerticalOffset ?? 0;
                RenderTab();
                if (tabHost.Content is ScrollViewer scroller) scroller.Loaded += (_, _) => scroller.ChangeView(null, keep, null, disableAnimation: true);
            };
            column.Children.Add(more);
        }
        return column;
    }
}

/// The caption over a kind's list, and its column labels over the rows' columns.
public sealed partial class CompanyQuestionsHeading : StackPanel
{
    public CompanyQuestionsHeading(AppModel app, string company, string levelName, bool atLevel, List<CatalogRepository.CompanyQuestion> rows)
    {
        var state = rows.Select(q => app.RoomStateOf(q.Id, q.Domain)).FirstOrDefault(s => s is not null);
        var last = rows.Any(q => q.LastOn is not null) ? "Last asked" : "";
        var caption = Ui.Text(CompanyPageWords.QuestionsCaption(company, levelName, atLevel), 12.5, Palette.Label2);
        caption.TextWrapping = TextWrapping.Wrap;
        Children.Add(caption);
        // Over the row's columns: the title starts past the row's glyph.
        var labels = new Grid { ColumnSpacing = 12, Margin = new Thickness(0, 12, 0, 8) };
        labels.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        labels.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Metrics.DifficultyColumn) });
        labels.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(CompanyQuestionRow.LastAskedWidth) });
        var question = new SectionLabel("Question") { Margin = new Thickness(CompanyQuestionRow.Glyph + 12, 0, 0, 0), HorizontalAlignment = HorizontalAlignment.Left };
        var middle = new SectionLabel(CompanyPageWords.MiddleColumn(state)) { HorizontalAlignment = HorizontalAlignment.Left };
        var lastLabel = new SectionLabel(last) { HorizontalAlignment = HorizontalAlignment.Left };
        Grid.SetColumn(middle, 1);
        Grid.SetColumn(lastLabel, 2);
        labels.Children.Add(question);
        labels.Children.Add(middle);
        labels.Children.Add(lastLabel);
        Children.Add(labels);
        Children.Add(Hairline.Make());
    }
}

public sealed partial class CompanyQuestionRow : UserControl
{
    /// The last column, which the list's heading names.
    public const double LastAskedWidth = 104;
    /// The glyph at the row's start, which the heading's first label starts past.
    public const double Glyph = 16;
    /// The hover's reach past the page's column on each side, so the glyphs start on the page's margin.
    public const double Inset = 9;
    public const double RowHeight = 39;

    private readonly Border face;

    public CompanyQuestionRow(AppModel app, CatalogRepository.CompanyQuestion row, List<string> shown, string listTitle)
    {
        var title = Ui.Text(row.Title, 13, Palette.Label, FontWeights.Medium);
        title.MaxLines = 1;
        title.TextTrimming = TextTrimming.CharacterEllipsis;
        title.VerticalAlignment = VerticalAlignment.Center;
        title.Help(row.Title);
        FrameworkElement middle = app.RoomStateOf(row.Id, row.Domain) is { } state ? new RoomStateLabel(state) : new DifficultyPill(row.Level);
        middle.HorizontalAlignment = HorizontalAlignment.Left;
        middle.VerticalAlignment = VerticalAlignment.Center;
        var last = Ui.Text(ExploreText.Month(row.LastOn) ?? "", 12.5, Palette.Label2);
        last.MaxLines = 1;
        last.VerticalAlignment = VerticalAlignment.Center;
        var glyph = new QuestionGlyph(app, row.Id, row.Domain) { VerticalAlignment = VerticalAlignment.Center };

        var line = new Grid { ColumnSpacing = 12, Padding = new Thickness(Inset, 0, Inset, 0) };
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Metrics.DifficultyColumn) });
        line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(LastAskedWidth) });
        Grid.SetColumn(title, 1);
        Grid.SetColumn(middle, 2);
        Grid.SetColumn(last, 3);
        line.Children.Add(glyph);
        line.Children.Add(title);
        line.Children.Add(middle);
        line.Children.Add(last);
        face = new Border { Child = line };
        var hit = new Grid { Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        hit.Children.Add(face);
        Content = hit;
        IsTabStop = true;
        UseSystemFocusVisuals = true;
        void Open() => app.OpenCompanyQuestion(row.Id, shown, listTitle);
        Hover.Track(hit, (hovering, _) => face.Background = hovering ? Palette.Raised : null);
        hit.Tapped += (_, _) => Open();
        KeyDown += (_, e) =>
        {
            if (e.Key is Windows.System.VirtualKey.Enter or Windows.System.VirtualKey.Space) { Open(); e.Handled = true; }
        };
        if (QuestionContextMenu.Make(app, row.Id, Open) is { } menu) ContextFlyout = menu;
        AutomationProperties.SetName(this, row.Title);
    }
}

/// What a company's Questions tab says about the questions under it.
public static class CompanyPageWords
{
    /// The button on a company's page whose goal is at another role or level. It says where it goes: to that level on this page, or, when the
    /// page can't show it (`level` null), to the goal's list.
    public static string GoalElsewhere(string? level) => level is null ? "Open goal" : $"Open goal: {level}";

    public static string GoalElsewhereHelp(string company, string? level) =>
        level is null ? $"Your goal is for {company} at another level. This opens its list." : $"Your goal is for {level} at {company}. This page shows a different level.";

    /// The heading of the column after the title, in Explore's words for it.
    public static string MiddleColumn(RoomState? state) => state switch { RoomState.Story => "Story", RoomState.Card => "Mark", _ => "Difficulty" };

    public static string QuestionsCaption(string company, string level, bool atLevel)
    {
        if (level.Length == 0) return $"These are all of {company}'s questions, the likeliest to come up first.";
        return atLevel ? $"The ones likeliest to come up at {level} first." : $"No report names {level} at {company} yet, so these are all its questions.";
    }
}

/// The shell tour's way to show a tab or a level of the page on screen. Nothing else sets it.
public static class CompanyTourRequest
{
    private static CompanyScreen.Tab? tab;
    private static string? band;
    public static int Revision { get; private set; }
    public static event Action? Changed;
    public static CompanyScreen.Tab? Asked { get => tab; set { tab = value; Revision += 1; Changed?.Invoke(); } }
    public static string? BandAsked { get => band; set { band = value; Revision += 1; Changed?.Invoke(); } }
    /// A round's "See all questions", for this category.
    public static string? SeeAll { get; set; }
}
