using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A company's page: What to expect (Loop page), Questions, and Posts.
public sealed class CompanyScreen : UserControl
{
    private readonly AppModel app;
    private readonly string id;

    public enum Tab { Expect, Questions, Posts }

    public static string TabTitle(Tab tab) => tab switch { Tab.Expect => "What to expect", Tab.Questions => "Questions", _ => "Posts" };
    public static Tab? TabNamed(string? title) => new[] { Tab.Expect, Tab.Questions, Tab.Posts }.Where(t => TabTitle(t) == title).Select(t => (Tab?)t).FirstOrDefault();

    private static string OffsetKey(Tab tab) => "scrollY." + TabTitle(tab);
    private string QuestionsKey(string section) => OffsetKey(Tab.Questions) + "." + string.Join(".", section, family ?? "", band ?? "");

    private Tab tab;
    private List<(CatalogRepository.Family Family, List<CatalogRepository.Rung> Rungs)> ladder = [];
    private string? family;
    private string? band;
    private CatalogRepository.LoopPage? page;
    private Dictionary<string, List<CatalogRepository.CompanyQuestion>> questions = [];
    private List<WorkKindSection> sections = [];
    private bool questionsAtLevel;
    private Dictionary<string, int> questionCounts = [];
    private string? kind;
    private List<CatalogRepository.Category> categories = [];
    private (List<Experience> Rows, int Total) posts = ([], 0);
    private int postLimit = PostPage;
    private const int PostPage = 100;

    private new string Name => app.CompanyName(id);
    private List<CatalogRepository.Rung> Rungs => ladder.FirstOrDefault(l => l.Family.Id == family).Rungs ?? [];
    private string FamilyName => ladder.FirstOrDefault(l => l.Family.Id == family).Family?.Name ?? "";
    private string LevelName => Rungs.FirstOrDefault(r => r.Band == band)?.Label ?? FamilyName;
    private bool HasQuestions => questionCounts.Values.Any(n => n > 0);
    private WorkKindSection? ShownSection => sections.FirstOrDefault(s => s.Id == kind) ?? sections.FirstOrDefault();

    private readonly ContentControl headerBar = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentControl top = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly Rectangle topLine = Hairline.Make();
    private readonly ContentControl tabHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };

    public CompanyScreen(AppModel app, string id)
    {
        this.app = app;
        this.id = id;
        tab = TabNamed(app.Memo("tab")) ?? Tab.Expect;
        family = app.Memo("family");
        band = app.Memo("band");
        kind = app.Memo("kind");

        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        grid.Children.Add(headerBar);
        var topHolder = new Grid();
        topHolder.Children.Add(top);
        topLine.VerticalAlignment = VerticalAlignment.Bottom;
        topLine.IsVisible = false;
        topHolder.Children.Add(topLine);
        Grid.SetRow(topHolder, 1);
        grid.Children.Add(topHolder);
        Grid.SetRow(tabHost, 2);
        grid.Children.Add(tabHost);
        Content = grid;
        Focusable = false;

        Load();
        app.PropertyChanged += Changed;
        CompanyTourRequest.Changed += TourAsked;
        DetachedFromVisualTree += (_, _) => { app.PropertyChanged -= Changed; CompanyTourRequest.Changed -= TourAsked; };
    }

    private void Load()
    {
        if (app.Repo is not { } repo) { Render(); return; }
        ladder = repo.Ladder(id);
        categories = repo.Categories();
        if (family is null || !ladder.Any(l => l.Family.Id == family))
        {
            family = ladder.FirstOrDefault().Family?.Id;
            band = null;
        }
        if (!Rungs.Any(r => r.Band == band)) band = Rungs.FirstOrDefault(r => r.Band == "mid")?.Band ?? Rungs.FirstOrDefault()?.Band;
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
            case nameof(AppModel.CatalogRevision): Load(); break;
            case nameof(AppModel.CompanyLandings):
                tab = TabNamed(app.Memo("tab")) ?? Tab.Expect;
                family = app.Memo("family");
                band = app.Memo("band");
                kind = app.Memo("kind");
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

    private string? GoalLevel(LocalProgress.GoalType goal) =>
        ladder.FirstOrDefault(l => l.Family.Id == goal.Family).Rungs?.FirstOrDefault(r => r.Band == goal.Band)?.Label;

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

    public static Tab TabShowingGoal(Tab from) => from == Tab.Posts ? Tab.Questions : from;

    private void OpenSheet(bool makeGoal)
    {
        if (app.CompanyListDraft(id, family, band, makeGoal) is { } draft) app.ListSheet = new ListSheet.Company(draft);
    }

    private void Render()
    {
        RenderHeaderRow();
        RenderTop();
        RenderTab();
    }

    private void RenderHeaderRow() =>
        headerBar.Content = new PageHeader(app, actions: new PinButton(app.IsPinned(id), Name, () => app.TogglePin(id), flushTrailing: true));

    private Control Header()
    {
        var name = Ui.Text(Name, 24, Palette.Label, FontWeight.SemiBold);
        name.LetterSpacing = Font.Tracking(-0.5, 24);
        name.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 14, Margin = new Thickness(0, 4, 0, 14) };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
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

    private void RenderTop()
    {
        var column = new StackPanel();
        column.Children.Add(Header());
        if (app.Progress.Goal is { } goal && goal.Company == id && !app.ShareNotices.Any(n => n.IsGoalAsk(id)))
            column.Children.Add(new ShareGoalCard(Name, () => app.ShareInterview(id, goal.Family, goal.Band)) { Margin = new Thickness(0, 0, 0, 14) });
        var controls = new StackPanel { Spacing = 12 };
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
        topLine.IsVisible = false;
    }

    private Control Tabs()
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 22 };
        foreach (var item in new[] { Tab.Expect, Tab.Questions, Tab.Posts })
        {
            var on = item == tab;
            var words = Ui.Text(TabTitle(item), 13, on ? Palette.Label : Palette.Label3, on ? FontWeight.SemiBold : FontWeight.Medium);
            words.Margin = new Thickness(0, 8, 0, 8);
            var underline = new Rectangle { Height = 2, Fill = on ? Palette.AccentColor : Brushes.Transparent, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 0, -1) };
            var face = new Grid();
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

    private Control ScopeRow()
    {
        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        var actions = ScopeActions();
        Grid.SetColumn(actions, 1);
        if (ladder.Count > 0) row.Children.Add(Picker(row, actions));
        row.Children.Add(actions);
        return row;
    }

    private Control Picker(Grid row, Control actions)
    {
        var line = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12, VerticalAlignment = VerticalAlignment.Center };
        Control role;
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
            var words = Ui.Text(FamilyName, 13, Palette.Label, FontWeight.SemiBold);
            words.VerticalAlignment = VerticalAlignment.Center;
            role = words;
        }
        line.Children.Add(role);
        var track = ChoiceTrack.Make(Rungs.Select(r => r.Band).ToList(), band ?? "", to => { band = to; ScopeChanged(); }, value => Rungs.FirstOrDefault(r => r.Band == value)?.Label ?? value, compact: true);
        var menu = new FilterMenu("Level", LevelName, () => [.. Rungs.Select(rung => new FilterMenu.Choice(rung.Label, rung.Band == band, () => { band = rung.Band; ScopeChanged(); }))]);
        var level = new ContentControl { Content = track, VerticalAlignment = VerticalAlignment.Center };
        line.Children.Add(level);
        void Fit()
        {
            track.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            role.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            var room = row.Bounds.Width - actions.Bounds.Width - 12 - role.DesiredSize.Width - 12;
            level.Content = track.DesiredSize.Width <= room || room <= 0 ? track : menu;
        }
        row.SizeChanged += (_, _) => Fit();
        row.AttachedToVisualTree += (_, _) => Fit();
        return line;
    }

    private Control ScopeActions()
    {
        var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right };
        if (app.IsGoal(id, family, band) && app.GoalList is { } list)
        {
            var flag = Ui.Row(5, Ui.Image("flag", 12, Palette.AccentText), Ui.Text("Your goal", 12.5, Palette.AccentText, FontWeight.SemiBold));
            actions.Children.Add(new Border { Height = 26, Padding = new Thickness(10, 0, 10, 0), CornerRadius = new CornerRadius(7), Background = Palette.AccentTint, Child = flag });
            var open = new OpenGrindButton(OpenGrindButton.Words("Open goal"));
            open.Click += (_, _) => app.Open(new AppModel.Route.List(list.Id));
            actions.Children.Add(open);
        }
        else if (HasQuestions)
        {
            var create = new OpenGrindButton(OpenGrindButton.Label("plus", "Create a list"));
            create.Click += (_, _) => OpenSheet(makeGoal: false);
            create.IsEnabled = !app.ProgressIsReadOnly;
            var btnKind = app.GoalForCompany(id) is null ? OpenGrindButton.Kind.Primary : OpenGrindButton.Kind.Secondary;
            var make = new OpenGrindButton(OpenGrindButton.Label("flag", "Make this my goal", btnKind), btnKind);
            make.Click += (_, _) => OpenSheet(makeGoal: true);
            make.IsEnabled = !app.ProgressIsReadOnly;
            actions.Children.Add(create);
            actions.Children.Add(make);
        }
        return actions;
    }

    private Control KindTiles()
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
            for (var c = 0; c < columns; c++) tiles.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            for (var r = 0; r < (sections.Count + columns - 1) / columns; r++) tiles.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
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
        Build(Math.Max(0, Bounds.Width - 2 * Metrics.PageMargin));
        return tiles;
    }

    private void RenderTab()
    {
        Control? empty = null;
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
                    Margin = new Thickness(Metrics.PageMargin, 40, Metrics.PageMargin, 0),
                    VerticalAlignment = VerticalAlignment.Top,
                };
                break;
            default:
                scroller = Scroller(PostsTab(), OffsetKey(Tab.Posts));
                break;
        }
        tabHost.Content = (Control?)scroller ?? empty;
    }

    private ScrollViewer Scroller(Control content, string key)
    {
        content.Margin = new Thickness(Metrics.PageMargin, 8, Metrics.PageMargin, 28);
        var scroller = new ScrollViewer
        {
            Content = content,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
        };
        scroller.Keeps(app, key);
        scroller.ScrollChanged += (_, _) => topLine.IsVisible = scroller.Offset.Y > 0.5;
        return scroller;
    }

    private Control ExpectTab()
    {
        if (page is not { } p)
        {
            var share = new OpenGrindButton(OpenGrindButton.Words("Share your interview"));
            share.Click += (_, _) => app.Show(AppModel.Section.Share);
            var empty = new EmptyNote("building.2", LevelName.Length == 0 ? $"No page yet for {Name}" : $"No page yet for {LevelName} at {Name}", "Yours could be the first.", share);
            empty.Margin = new Thickness(0, 40, 0, 0);
            return empty;
        }
        var column = new StackPanel { Spacing = 16 };
        column.Children.Add(Provenance(p));
        if (p.IsWider) column.Children.Add(new NoticeBar(NoticeBar.ToneKind.Warning, WiderText(p)));
        var main = new StackPanel { Spacing = 18 };
        main.Children.Add(Hero(p));
        var stages = new StackPanel();
        for (var index = 0; index < p.Stages.Count; index++) stages.Children.Add(StageView(p.Stages[index], index + 1, index == p.Stages.Count - 1));
        main.Children.Add(stages);
        column.Children.Add(main);
        return column;
    }

    private static Control Provenance(CatalogRepository.LoopPage page)
    {
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        if (page.Basis == CatalogRepository.LoopPage.BasisType.Contributed)
        {
            var tag = Ui.Text("Contributed", 11.5, Palette.AccentText, FontWeight.SemiBold);
            tag.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(new Border { Height = 20, Padding = new Thickness(8, 0, 8, 0), CornerRadius = new CornerRadius(5), Background = Palette.AccentTint, Child = tag });
            row.Children.Add(Ui.Text("Written by people who went through this loop.", 12.5, Palette.Label2));
        }
        else row.Children.Add(Ui.Text("Built from people's reports", 12.5, Palette.Label2));
        return row;
    }

    private string WiderText(CatalogRepository.LoopPage page)
    {
        var familyWords = FamilyName.Length == 0 ? "engineers" : FamilyName.ToLowerInvariant();
        var shows = page.Scope == CatalogRepository.LoopPage.ScopeType.Company || page.Family is null ? $"everyone who interviewed at {Name}" : $"every level of {familyWords} at {Name}";
        return $"Not enough interviews at {LevelName} yet. This page shows {shows}.";
    }

    private Control Hero(CatalogRepository.LoopPage page)
    {
        var loopRounds = (page.Stages.FirstOrDefault(s => s.Id == "loop")?.Rounds ?? []).Where(r => r.Kind != "other").ToList();
        var mix = loopRounds.Where(r => r.PerLoop is not null).Select(r => (Name: r.KindName, PerLoop: r.PerLoop!.Value)).ToList();
        var inside = LoopWords.InsideKinds([.. loopRounds.Where(r => r.PerLoop is not null).Select(r => (r.KindName, r.PerLoop!.Value, r.Also))]);
        var insideFloor = new Dictionary<string, double>();
        foreach (var item in inside) insideFloor[item.Name] = insideFloor.TryGetValue(item.Name, out var was) ? Math.Max(was, item.PerLoop) : item.PerLoop;
        var lead = LoopWords.Headline(mix);
        var headline = lead
            ?? (page.Rounds is { } rounds ? $"Usually {LoopWords.RoundsText(rounds)} {(LoopWords.RoundsText(rounds) == "1" ? "round" : "rounds")}" : null)
            ?? StageLine(page.Stages);
        var detail = LoopWords.Detail(lead is null ? null : page.Rounds, mix, inside);
        var column = new StackPanel();
        var big = Ui.Text(headline, 24, Palette.Label, FontWeight.SemiBold);
        big.LetterSpacing = Font.Tracking(-0.6, 24);
        big.TextWrapping = TextWrapping.Wrap;
        big.MaxWidth = Metrics.ReadingWidth;
        big.HorizontalAlignment = HorizontalAlignment.Left;
        column.Children.Add(big);
        if (detail is not null)
        {
            var small = Ui.Text(detail, 13, Palette.Label2);
            small.TextWrapping = TextWrapping.Wrap;
            small.MaxWidth = Metrics.ReadingWidth;
            small.HorizontalAlignment = HorizontalAlignment.Left;
            small.Margin = new Thickness(0, 6, 0, 0);
            column.Children.Add(small);
        }
        if (mix.Count > 0)
        {
            var grid = new AdaptiveGrid(170, 16, 8) { Margin = new Thickness(0, 16, 0, 0) };
            foreach (var part in mix)
            {
                var cell = Ui.Row(7, Ui.Text(part.Name, 12.5, Palette.Label, FontWeight.SemiBold), Ui.Text(LoopWords.Legend(part.PerLoop, insideFloor.TryGetValue(part.Name, out var floor) ? floor : null), 12.5, Palette.Label2));
                grid.Children.Add(cell);
            }
            column.Children.Add(grid);
        }
        var box = Card.Make(column, 0, 12);
        box.Padding = new Thickness(20, 18, 20, 18);
        box.HorizontalAlignment = HorizontalAlignment.Stretch;
        return box;
    }

    public static string StageLine(List<CatalogRepository.LoopPage.Stage> stages)
    {
        if (stages.Count == 0) return "No stages described yet";
        return string.Join(", then ", new[] { stages[0].Name }.Concat(stages.Skip(1).Select(s => char.ToLowerInvariant(s.Name[0]) + s.Name[1..])));
    }

    private Control StageView(CatalogRepository.LoopPage.Stage stage, int number, bool last)
    {
        var linked = stage.Rounds.Where(r => r.Questions.Count > 0).ToList();
        var isStep = linked.Count == 0;
        var isLoop = stage.Id == "loop";

        var digit = Ui.Text(number.ToString(), 11, isLoop ? Palette.AccentText : Palette.Label2, isLoop ? FontWeight.Bold : FontWeight.Medium, mono: true);
        digit.HorizontalAlignment = HorizontalAlignment.Center;
        digit.VerticalAlignment = VerticalAlignment.Center;
        var circle = new Border
        {
            Width = 24,
            Height = 24,
            CornerRadius = new CornerRadius(12),
            Background = isLoop ? Palette.AccentTint : Palette.Raised2,
            Child = digit,
            VerticalAlignment = VerticalAlignment.Top,
            BorderBrush = isLoop ? null : Palette.Line2,
            BorderThickness = new Thickness(isLoop ? 0 : 1),
        };
        var rail = new Grid { Width = 26 };
        rail.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        rail.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        rail.Children.Add(circle);
        if (!last)
        {
            var line = new Rectangle { Width = 1, Fill = Palette.Line2, HorizontalAlignment = HorizontalAlignment.Center };
            Grid.SetRow(line, 1);
            rail.Children.Add(line);
        }
        var body = new StackPanel { Spacing = 10, Margin = new Thickness(0, 0, 0, last ? 0 : isStep ? 10 : 20) };
        if (isStep)
        {
            var step = Ui.Text(stage.Name, 13.5, Palette.Label2, FontWeight.Medium);
            step.MinHeight = 24;
            step.VerticalAlignment = VerticalAlignment.Center;
            body.Children.Add(step);
        }
        else
        {
            var heading = Ui.Text(stage.Name, 15, Palette.Label, FontWeight.SemiBold);
            heading.LetterSpacing = Font.Tracking(-0.2, 15);
            body.Children.Add(heading);
            var rows = new StackPanel();
            for (var index = 0; index < linked.Count; index++)
            {
                if (index > 0) rows.Children.Add(Hairline.Make());
                rows.Children.Add(RoundRow(stage, linked[index]));
            }
            body.Children.Add(new Border { Background = Palette.Panel, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Child = rows });
        }
        var grid = new Grid { ColumnSpacing = 12 };
        grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        grid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        Grid.SetColumn(body, 1);
        grid.Children.Add(rail);
        grid.Children.Add(body);
        return grid;
    }

    private Control RoundRow(CatalogRepository.LoopPage.Stage stage, CatalogRepository.LoopPage.Round round)
    {
        var left = new StackPanel { Spacing = 3, Width = 184, Margin = new Thickness(0, 5, 0, 0) };
        left.Children.Add(Ui.Text(round.KindName, 13, Palette.Label, FontWeight.SemiBold));
        if (LoopWords.AlsoAsks(round.Also) is { } also)
        {
            var words = Ui.Text(also, 11.5, Palette.Label2);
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
            var title = Ui.Text(question.Title, 12.5, Palette.Label, FontWeight.Medium);
            title.MaxLines = 1;
            title.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(title);
            var face = new Border
            {
                Height = 26,
                Padding = new Thickness(9, 0, 9, 0),
                CornerRadius = new CornerRadius(5),
                Background = Palette.Sunken,
                BorderBrush = Palette.Line2,
                BorderThickness = new Thickness(1),
                Child = row,
            };
            var button = new PlainButton { Content = face, HorizontalAlignment = HorizontalAlignment.Left };
            button.Lift();
            button.Click += (_, _) => app.OpenCompanyQuestion(asked.Id, deck, deckTitle, inRound: true);
            button.Help(question.Title);
            AutomationProperties.SetName(button, question.Title);
            if (QuestionContextMenu.Make(app, question.Id, () => app.OpenCompanyQuestion(asked.Id, deck, deckTitle, inRound: true)) is { } menu) button.ContextMenu = menu;
            chips.Children.Add(button);
        }
        var grid = new Grid { ColumnSpacing = 16, Margin = new Thickness(14) };
        grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        grid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(chips, 1);
        grid.Children.Add(left);
        grid.Children.Add(chips);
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
            Content = grid,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
        };
        scroller.Keeps(app, QuestionsKey(section.Id));
        return scroller;
    }

    private Control PostsTab()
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
                HorizontalAlignment = HorizontalAlignment.Left,
                Margin = new Thickness(-OpenGrindButton.Inset(OpenGrindButton.Size.Small), 4, 0, 0),
            };
            more.Click += (_, _) =>
            {
                postLimit += PostPage;
                ReadPosts();
                var keep = (tabHost.Content as ScrollViewer)?.Offset.Y ?? 0;
                RenderTab();
                if (tabHost.Content is ScrollViewer scroller)
                    Dispatcher.UIThread.Post(() => scroller.Offset = new Vector(scroller.Offset.X, keep));
            };
            column.Children.Add(more);
        }
        return column;
    }
}

public sealed class CompanyQuestionsHeading : StackPanel
{
    public CompanyQuestionsHeading(AppModel app, string company, string levelName, bool atLevel, List<CatalogRepository.CompanyQuestion> rows)
    {
        var state = rows.Select(q => app.RoomStateOf(q.Id, q.Domain)).FirstOrDefault(s => s is not null);
        var last = rows.Any(q => q.LastOn is not null) ? "Last asked" : "";
        var caption = Ui.Text(CompanyPageWords.QuestionsCaption(company, levelName, atLevel), 12.5, Palette.Label2);
        caption.TextWrapping = TextWrapping.Wrap;
        Children.Add(caption);
        var labels = new Grid { ColumnSpacing = 12, Margin = new Thickness(0, 12, 0, 8) };
        labels.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        labels.ColumnDefinitions.Add(new ColumnDefinition(Metrics.DifficultyColumn, GridUnitType.Pixel));
        labels.ColumnDefinitions.Add(new ColumnDefinition(CompanyQuestionRow.LastAskedWidth, GridUnitType.Pixel));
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

public sealed class CompanyQuestionRow : UserControl
{
    public const double LastAskedWidth = 104;
    public const double Glyph = 16;
    public const double Inset = 9;
    public const double RowHeight = 39;

    private readonly Border face;

    public CompanyQuestionRow(AppModel app, CatalogRepository.CompanyQuestion row, List<string> shown, string listTitle)
    {
        var title = Ui.Text(row.Title, 13, Palette.Label, FontWeight.Medium);
        title.MaxLines = 1;
        title.TextTrimming = TextTrimming.CharacterEllipsis;
        title.VerticalAlignment = VerticalAlignment.Center;
        title.Help(row.Title);
        Control middle = app.RoomStateOf(row.Id, row.Domain) is { } state ? new RoomStateLabel(state) : new DifficultyPill(row.Level);
        middle.HorizontalAlignment = HorizontalAlignment.Left;
        middle.VerticalAlignment = VerticalAlignment.Center;
        var last = Ui.Text(ExploreText.Month(row.LastOn) ?? "", 12.5, Palette.Label2);
        last.MaxLines = 1;
        last.VerticalAlignment = VerticalAlignment.Center;
        var glyph = new QuestionGlyph(app, row.Id, row.Domain, row.Status) { VerticalAlignment = VerticalAlignment.Center };

        var line = new Grid { ColumnSpacing = 12, Margin = new Thickness(Inset, 0, Inset, 0) };
        line.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        line.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        line.ColumnDefinitions.Add(new ColumnDefinition(Metrics.DifficultyColumn, GridUnitType.Pixel));
        line.ColumnDefinitions.Add(new ColumnDefinition(LastAskedWidth, GridUnitType.Pixel));
        Grid.SetColumn(title, 1);
        Grid.SetColumn(middle, 2);
        Grid.SetColumn(last, 3);
        line.Children.Add(glyph);
        line.Children.Add(title);
        line.Children.Add(middle);
        line.Children.Add(last);
        face = new Border { Child = line };
        var hit = new Border { Background = Brushes.Transparent, Child = face };
        Content = hit;
        Focusable = true;
        void Open() => app.OpenCompanyQuestion(row.Id, shown, listTitle);
        Hover.Track(hit, (hovering, _) => face.Background = hovering ? Palette.Raised : Brushes.Transparent);
        hit.PointerPressed += (_, e) =>
        {
            if (e.GetCurrentPoint(hit).Properties.IsLeftButtonPressed) Open();
        };
        KeyDown += (_, e) =>
        {
            if (e.Key is Key.Enter or Key.Space) { Open(); e.Handled = true; }
        };
        if (QuestionContextMenu.Make(app, row.Id, Open) is { } menu) ContextMenu = menu;
        AutomationProperties.SetName(this, row.Title);
    }
}

public static class CompanyPageWords
{
    public static string GoalElsewhere(string? level) => level is null ? "Open goal" : $"Open goal: {level}";

    public static string GoalElsewhereHelp(string company, string? level) =>
        level is null ? $"Your goal is for {company} at another level. This opens its list." : $"Your goal is for {level} at {company}. This page shows a different level.";

    public static string MiddleColumn(RoomState? state) => state switch { RoomState.Story => "Story", RoomState.Card => "Mark", _ => "Difficulty" };

    public static string QuestionsCaption(string company, string level, bool atLevel)
    {
        if (level.Length == 0) return $"These are all of {company}'s questions, the likeliest to come up first.";
        return atLevel ? $"The ones likeliest to come up at {level} first." : $"No report names {level} at {company} yet, so these are all its questions.";
    }
}

public static class CompanyTourRequest
{
    private static CompanyScreen.Tab? tab;
    private static string? band;
    public static int Revision { get; private set; }
    public static event Action? Changed;
    public static CompanyScreen.Tab? Asked { get => tab; set { tab = value; Revision += 1; Changed?.Invoke(); } }
    public static string? BandAsked { get => band; set { band = value; Revision += 1; Changed?.Invoke(); } }
    public static string? SeeAll { get; set; }
}
