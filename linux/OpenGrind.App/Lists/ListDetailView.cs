using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A list: its progress, filters, and its tree (0, 1 or 2 levels), with the open card panel beside it.
public sealed partial class ListDetailView : UserControl
{
    public static string? ShownDescription(ListView list) => list.IsMine || list.List.Description.Length == 0 ? null : list.List.Description;

    private readonly AppModel app;
    private readonly string id;
    private bool coreOnly, hideDone, lessonsOnly;
    private DifficultyFilter difficulty;
    private ListFolding folding;
    private HashSet<string>? heldNext;
    private readonly HashSet<string> openCardSections = [];
    private readonly CardPanelSplit cards;
    private KeepsHeightBesidePanel keepsTop = new();
    private readonly Dictionary<string, Control> rowOf = [];
    private List<string>? settledShown;
    private const int Columns = 1;
    private readonly AsGoal? asGoal;
    private double pageWidth;

    private readonly Grid root = new();
    private readonly ContentControl headerRow = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ScrollViewer scroller = new() { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
    private readonly ContentControl top = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentControl bar = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, ZIndex = 1 };
    private readonly StackPanel rows = new();
    private readonly TranslateTransform barTransform = new();

    public sealed record AsGoal(LocalProgress.GoalType Goal, WorkKind? Only, string Title, Action<WorkKind?> Choose);

    public ListDetailView(AppModel app, string id, AsGoal? asGoal = null)
    {
        this.app = app;
        this.id = id;
        this.asGoal = asGoal;
        Focusable = false;

        coreOnly = app.Memo("coreOnly") == "1";
        hideDone = app.Memo("hideDone") == "1";
        lessonsOnly = app.Memo("lessonsOnly") == "1";
        difficulty = app.Memo("difficulty") is { } word && Enum.TryParse<DifficultyFilter>(word, ignoreCase: true, out var d) ? d : DifficultyFilter.All;
        folding = new ListFolding(ListFoldMemory.List(id, app.Defaults).Load(), app.Memo("foldAll") is { } all ? all == "open" : null);

        bar.RenderTransform = barTransform;
        var scrollerBody = new StackPanel();
        scrollerBody.Children.Add(top);
        scrollerBody.Children.Add(bar);
        scrollerBody.Children.Add(rows);
        scroller.Content = scrollerBody;

        cards = new CardPanelSplit(app, scroller, changed: CardMoved);
        root.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        root.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        root.Children.Add(headerRow);
        Grid.SetRow(cards, 1);
        root.Children.Add(cards);
        Content = root;

        cards.Beside += Beside;
        ForgetFoldsOfAListWithNoSections();
        HoldNext();
        Build();
        app.PropertyChanged += Changed;
        DetachedFromVisualTree += (_, _) => app.PropertyChanged -= Changed;
        SizeChanged += (_, e) =>
        {
            if (Math.Abs(e.NewSize.Width - pageWidth) < 0.5) return;
            pageWidth = e.NewSize.Width;
            BuildBody();
        };
        scroller.ScrollChanged += (_, _) => KeepBar();
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.CatalogRevision) or nameof(AppModel.Progress)) Build();
        else if (e.PropertyName is nameof(AppModel.OpenCardID)) NextChanged();
    }

    private void NextChanged()
    {
        if (app.List(id) is not { } list || bar.Content is null) return;
        bar.Content = BarOf(list, ShapeOf(list));
        KeepBar();
    }

    private void Beside()
    {
        keepsTop.Page = cards.WidthBesidePanel;
        keepsTop.InvalidateMeasure();
    }

    private void CardMoved(string? card)
    {
        if (card is null || app.List(id) is not { } view) return;
        var groups = app.Placements(view).FirstOrDefault(p => p.Item.Id == card)?.Groups ?? [];
        var sections = ListOutline.Path(groups);
        if (!sections.IsSubsetOf(openCardSections))
        {
            openCardSections.UnionWith(sections);
            BuildBody();
        }
        Dispatcher.UIThread.Post(() => KeepInSight(card));
    }

    private void KeepInSight(string card)
    {
        if (!rowOf.TryGetValue(card, out var row) || !row.IsAttachedToVisualTree()) return;
        var pos = row.TranslatePoint(new Point(0, 0), scroller);
        if (pos is not { } pt) return;
        var barH = bar.Bounds.Height;
        var topBound = barH + 8;
        var bottomBound = scroller.Viewport.Height - row.Bounds.Height - 8;
        if (pt.Y >= topBound && pt.Y <= bottomBound) return;
        var offset = scroller.Offset.Y + (pt.Y < topBound ? pt.Y - topBound : pt.Y - bottomBound);
        scroller.Offset = new Vector(scroller.Offset.X, Math.Max(0, offset));
    }

    public enum DifficultyFilter { All, Easy, Medium, Hard }

    private static string Word(DifficultyFilter filter) => filter == DifficultyFilter.All ? "Any difficulty" : filter.ToString();

    private static Difficulty? DifficultyOf(DifficultyFilter filter) => filter switch
    {
        DifficultyFilter.Easy => Difficulty.Easy,
        DifficultyFilter.Medium => Difficulty.Medium,
        DifficultyFilter.Hard => Difficulty.Hard,
        _ => null,
    };

    private sealed record Shape(
        List<ListPlacement> Placements, ListOutline.Node Tree, ListPlacement? Next, List<string> Shown, bool ShowsDifficulty, Difficulty? Wanted,
        bool MixesLessons, bool Lessons, bool HasTiers, int Interviews, Dictionary<string, int> Numbers, int NumberDigits)
    {
        public bool ShowsCompanies => ShowsDifficulty;
        public bool IsEmpty => Placements.Count == 0;
    }

    private Shape ShapeOf(ListView list)
    {
        var all = app.Placements(list);
        var placements = all.Where(IsOfChosenKind).ToList();
        var tree = ListOutline.Tree(placements, asGoal?.Only is { } only ? only.Title() : null);
        var showsDifficulty = ShowsDifficulty(placements.Select(p => app.WorkKindOf(p.Item.Id)));
        var wanted = showsDifficulty ? DifficultyOf(difficulty) : null;
        var taught = placements.Count(p => app.OpensLessons(p.Item.Id));
        var mixesLessons = taught > 0 && taught < placements.Count;
        var lessons = lessonsOnly && mixesLessons;
        var visible = ShownRows(tree, p => IsVisible(p, wanted, lessons));
        var numbers = ListOutline.Numbers(all);
        return new Shape(
            placements, tree, visible.FirstOrDefault(p => !app.IsDone(p.Item.Id)), [.. visible.Select(p => p.Item.Id)], showsDifficulty, wanted, mixesLessons, lessons,
            placements.Any(p => p.Item.TierValue == CatalogLists.Tier.Stretch), app.AssessmentPool(visible.Select(p => p.Item.Id)).Count, numbers,
            numbers.Count == 0 ? 0 : numbers.Values.Max().ToString().Length);
    }

    private bool IsOfChosenKind(ListPlacement placement) => asGoal?.Only is null || app.WorkKindOf(placement.Item.Id) == asGoal.Only;

    private void Build()
    {
        var list = app.List(id);
        top.Content = null;
        bar.Content = null;
        rows.Children.Clear();
        rowOf.Clear();
        if (list is null)
        {
            headerRow.Content = new PageHeader(app);
            rows.Children.Add(new EmptyNote("square.stack.3d.up", "This list is gone", "It may have been deleted, or OpenGrind no longer has it."));
            return;
        }
        if (asGoal is null) headerRow.Content = new PageHeader(app, null, Ui.Row(10, Actions(list)));
        BuildBody();
    }

    private void BuildBody()
    {
        if (app.List(id) is not { } list) return;
        var shape = ShapeOf(list);
        rows.Children.Clear();
        rowOf.Clear();
        keepsTop = new KeepsHeightBesidePanel { Child = TopOf(list, shape), Page = cards.WidthBesidePanel };
        top.Content = Margins(keepsTop, asGoal is null ? new Thickness(0, 6, 0, 4) : new Thickness(0, GoalHeading.Top, 0, GoalHeading.Bottom));
        if (shape.IsEmpty)
        {
            bar.Content = null;
            rows.Children.Add(Margins(NoQuestions(list), new Thickness(0, 11, 0, 26)));
            return;
        }
        bar.Content = BarOf(list, shape);
        BuildRows(list, shape);
        KeepBar();
        if (settledShown is null || !settledShown.SequenceEqual(shape.Shown))
        {
            settledShown = shape.Shown;
            app.SettleOpenCard(shape.Shown, DeckTitle(list), shape.Numbers);
        }
    }

    private void KeepBar()
    {
        if (bar.Content is null) return;
        barTransform.Y = Math.Max(0, scroller.Offset.Y - top.Bounds.Height);
    }

    private static Control Margins(Control content, Thickness extra = default) =>
        new Border { Margin = new Thickness(Metrics.PageMargin + extra.Left, extra.Top, Metrics.PageMargin + extra.Right, extra.Bottom), Child = content };

    private Control TopOf(ListView list, Shape shape) =>
        asGoal is { } goal ? new GoalHeading(app, goal.Goal, goal.Only, goal.Choose) : Header(list, shape);

    private string DeckTitle(ListView list) => asGoal?.Title ?? app.ShortName(list);

    private bool IsGoal(ListView list) => app.Progress.Goal?.List == list.Id;

    private Control[] Actions(ListView list)
    {
        var actions = new List<Control> { new PinButton(app.IsPinnedList(list.Id), app.ShortName(list), () => app.TogglePinnedList(list.Id)) };
        if (app.CanBeGoal(list))
        {
            var make = new OpenGrindButton(OpenGrindButton.Words("Make this my goal", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small)
            {
                HorizontalAlignment = HorizontalAlignment.Left,
                IsEnabled = !app.ProgressIsReadOnly,
            };
            make.Click += (_, _) => app.ListSheet = new ListSheet.SetGoal(list.Id);
            TopRow.Register(make);
            actions.Add(make);
        }
        actions.Add(new ListMoreMenu(app, list));
        return [.. actions];
    }

    private Control Header(ListView list, Shape shape)
    {
        var tally = app.Tally(list);
        var core = app.CatalogProgress(list, CatalogLists.Tier.Core);
        var stretch = app.CatalogProgress(list, CatalogLists.Tier.Stretch);
        var name = new TextBlock { Text = app.ShortName(list), Foreground = Palette.Label, TextTrimming = TextTrimming.CharacterEllipsis, MaxLines = 1, HorizontalAlignment = HorizontalAlignment.Left };
        Font.Display(name, 26, FontWeight.Bold);
        var words = Ui.Column(8, new SectionLabel(app.ListLabel(list)), name);
        if (!shape.IsEmpty && ShownDescription(list) is { } description)
        {
            var line = Ui.Text(description, 13, Palette.Label2);
            line.TextWrapping = TextWrapping.Wrap;
            line.MaxWidth = 760;
            line.HorizontalAlignment = HorizontalAlignment.Left;
            words.Children.Add(line);
        }
        var header = new Grid { ColumnSpacing = 24, Margin = new Thickness(0, 0, 0, 14) };
        header.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        header.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        header.Children.Add(words);
        if (!shape.IsEmpty)
        {
            var progress = Ui.Column(5, new ProgressSummary(tally.Done, tally.Total));
            if (stretch.Total > 0)
                progress.Children.Add(Ui.Text($"Core {core.Solved}/{core.Total} · Stretch {stretch.Solved}/{stretch.Total}", 11, Palette.Label3, mono: true));
            progress.Margin = new Thickness(0, 4, 0, 0);
            progress.VerticalAlignment = VerticalAlignment.Top;
            Grid.SetColumn(progress, 1);
            header.Children.Add(progress);
        }
        return header;
    }

    private sealed record BarStep(string? Assessment, BarStep.DifficultyLook Difficulty, bool FoldIcon = false)
    {
        public enum DifficultyLook { Track, TitledMenu, BareMenu }

        public static readonly BarStep[] All =
        [
            new("Assessment from this list", DifficultyLook.Track),
            new("Assessment", DifficultyLook.Track),
            new("Assessment", DifficultyLook.TitledMenu),
            new(null, DifficultyLook.TitledMenu),
            new(null, DifficultyLook.TitledMenu, true),
            new(null, DifficultyLook.BareMenu, true),
        ];
    }

    private Control BarOf(ListView list, Shape shape)
    {
        var next = IsGoal(list) ? null : shape.Next?.Item.Id;
        var fits = new OneOfFits();
        foreach (var step in BarStep.All) fits.Children.Add(BarRow(list, shape, step, next));
        var inner = Margins(fits, new Thickness(0, 14, 0, 11));
        var rule = Margins(Hairline.Make());
        var panel = new StackPanel { Background = Palette.Panel };
        panel.Children.Add(inner);
        panel.Children.Add(rule);
        return panel;
    }

    private Control BarRow(ListView list, Shape shape, BarStep step, string? next)
    {
        var row = new Grid { VerticalAlignment = VerticalAlignment.Center };
        for (var i = 0; i < 4; i++) row.ColumnDefinitions.Add(new ColumnDefinition(i == 2 ? new GridLength(1, GridUnitType.Star) : GridLength.Auto));
        row.ColumnDefinitions[2].MinWidth = 12;
        if (!IsGoal(list))
        {
            var rule = new Rectangle { Width = 1, Height = 20, Fill = Palette.Line2, Margin = new Thickness(6, 0, 6, 0), VerticalAlignment = VerticalAlignment.Center };
            var leading = Ui.Row(10, NextButton(list, shape, next), rule);
            leading.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(leading);
        }
        var choices = Choices(shape, step.Difficulty);
        if (!IsGoal(list)) choices.Margin = new Thickness(6, 0, 0, 0);
        Grid.SetColumn(choices, 1);
        row.Children.Add(choices);
        var interviews = shape.Interviews;
        var right = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, VerticalAlignment = VerticalAlignment.Center };
        if (FoldAllButton(shape, step.FoldIcon) is { } fold) right.Children.Add(fold);
        if (AssessmentButton(shape, interviews, step.Assessment) is { } assessment) right.Children.Add(assessment);
        Grid.SetColumn(right, 3);
        row.Children.Add(right);
        return row;
    }

    private StackPanel Choices(Shape shape, BarStep.DifficultyLook look)
    {
        var choices = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6, VerticalAlignment = VerticalAlignment.Center };
        PlainButton Toggle(string text, bool on, Action flip, string? help = null)
        {
            var button = new PlainButton { Content = new Chip(text, on, Metrics.FilterHeight) };
            button.Click += (_, _) => flip();
            AutomationProperties.SetName(button, text);
            if (help is not null) button.Help(help);
            return button;
        }
        if (shape.HasTiers) choices.Children.Add(Toggle("Core only", coreOnly, () => { coreOnly = !coreOnly; Chose("coreOnly", coreOnly ? "1" : null); }));
        choices.Children.Add(Toggle("Hide done", hideDone, () => { hideDone = !hideDone; Chose("hideDone", hideDone ? "1" : null); }));
        if (shape.MixesLessons)
            choices.Children.Add(Toggle("Learn & Interview", lessonsOnly, () => { lessonsOnly = !lessonsOnly; Chose("lessonsOnly", lessonsOnly ? "1" : null); }, "Only the questions that open Learn and Interview"));
        if (shape.ShowsDifficulty)
        {
            var all = Enum.GetValues<DifficultyFilter>().ToList();
            string Said(DifficultyFilter f) => f == DifficultyFilter.All ? "Any" : Word(f);
            if (look == BarStep.DifficultyLook.Track)
            {
                var track = ChoiceTrack.Make(all, difficulty, f => { difficulty = f; Chose("difficulty", f.ToString().ToLowerInvariant()); }, Said, compact: true);
                track.Margin = new Thickness(4, 0, 0, 0);
                choices.Children.Add(track);
            }
            else
            {
                choices.Children.Add(new DifficultyMenu("Difficulty", Said(difficulty), look == BarStep.DifficultyLook.TitledMenu, difficulty != DifficultyFilter.All,
                    all.Select(f => (Said(f), (Action)(() => { difficulty = f; Chose("difficulty", f.ToString().ToLowerInvariant()); }))).ToList()));
            }
        }
        return choices;
    }

    private void Chose(string key, string? value)
    {
        app.SetMemo(key, value);
        HoldNext();
        BuildBody();
    }

    private PlainButton NextButton(ListView list, Shape shape, string? next)
    {
        var arrow = Ui.Image("arrow.right", 11, Palette.OnAccent);
        arrow.FontWeight = FontWeight.Bold;
        var button = new OpenGrindButton(Ui.Row(9, OpenGrindButton.Words("Next", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium), arrow), OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium)
        {
            HorizontalAlignment = HorizontalAlignment.Left,
        };
        var open = app.OpenCardID;
        button.IsEnabled = next is not null && next != open;
        button.Click += (_, _) => RowClick.OnFirst(() =>
        {
            if (next is not null) app.OpenListRow(next, list.Id, shape.Shown, DeckTitle(list), toggles: false, shape.Numbers);
        });
        button.Help(next is null ? "Nothing left to do here" : next == open ? "It's open beside the list" : "Open the first question you haven't done");
        AutomationProperties.SetName(button, "Next");
        return button;
    }

    private Control? AssessmentButton(Shape shape, int interviews, string? words)
    {
        if (interviews == 0) return null;
        var glyph = Ui.Image("timer", 12, Palette.Label);
        Control label = words is null ? glyph : Ui.Row(6, glyph, OpenGrindButton.Words(words, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small));
        var button = new OpenGrindButton(label, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small) { HorizontalAlignment = HorizontalAlignment.Left };
        button.Click += (_, _) => RowClick.OnFirst(() => app.StartAssessment(shape.Shown));
        button.IsEnabled = app.CanStartSomethingNew;
        button.Help(app.CanStartSomethingNew ? AssessmentHelp(interviews) : "Finish the session that's open first.");
        AutomationProperties.SetName(button, "Assessment from this list");
        return button;
    }

    public static string AssessmentHelp(int count)
    {
        var which = count == 1 ? "the one unsolved question here that works" : $"one of the {count:N0} unsolved questions here that work";
        return $"A timed interview on {which} as an interview. Its name stays hidden until the report.";
    }

    private List<string> VisibleSections(ListOutline.Node node, Difficulty? wanted, bool lessons) =>
        [.. node.Children.SelectMany(child => child.AllItems.Any(p => IsVisible(p, wanted, lessons)) ? [child.Id, .. VisibleSections(child, wanted, lessons)] : (IEnumerable<string>)[])];

    private Control? FoldAllButton(Shape shape, bool icon)
    {
        var ids = VisibleSections(shape.Tree, shape.Wanted, shape.Lessons);
        if (ids.Count == 0) return null;
        var holding = HeldOrLive(shape);
        var allOpen = folding.AllOpen(ids, holding.Contains, openCardSections.Contains);
        Control label;
        if (icon)
        {
            label = Ui.Image(allOpen ? "rectangle.compress.vertical" : "rectangle.expand.vertical", 12, Palette.Label2);
        }
        else
        {
            var grid = new Grid();
            foreach (var hidden in new[] { "Expand all", "Collapse all" })
            {
                var sizing = OpenGrindButton.Words(hidden, OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
                sizing.Opacity = 0;
                grid.Children.Add(sizing);
            }
            var shown = OpenGrindButton.Words(allOpen ? "Collapse all" : "Expand all", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
            shown.HorizontalAlignment = HorizontalAlignment.Right;
            grid.Children.Add(shown);
            label = grid;
        }
        var button = new OpenGrindButton(label, OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small) { HorizontalAlignment = HorizontalAlignment.Left };
        button.Click += (_, _) =>
        {
            if (allOpen) openCardSections.Clear();
            folding.FoldAll(!allOpen);
            FoldingChanged();
            BuildBody();
        };
        button.Help(allOpen ? "Collapse all" : "Expand all");
        AutomationProperties.SetName(button, allOpen ? "Collapse all" : "Expand all");
        return button;
    }

    private HashSet<string> HeldOrLive(Shape shape) => heldNext ?? ListOutline.Path(shape.Next?.Groups ?? []);

    private void FoldingChanged()
    {
        ListFoldMemory.List(id, app.Defaults).Save(folding.Remembered);
        app.SetMemo("foldAll", folding.All is { } open ? (open ? "open" : "closed") : null);
    }

    private void ForgetFoldsOfAListWithNoSections()
    {
        if (app.List(id) is not { } list || !ListOutline.ForgetsFolds(folding, app.Placements(list))) return;
        folding = new ListFolding(new ListFolds(), null);
        ListFoldMemory.List(id, app.Defaults).Forget();
        app.SetMemo("foldAll", null);
    }

    private void HoldNext()
    {
        if (app.List(id) is not { } list) { heldNext = []; return; }
        var shape = ShapeOf(list);
        var held = ListOutline.Path(shape.Next?.Groups ?? []);
        if (shape.Tree.Skipped is { } skipped) held.Remove(skipped);
        heldNext = held;
    }

    private Control NoQuestions(ListView list)
    {
        if (list.IsMine)
        {
            var explore = new OpenGrindButton(OpenGrindButton.Words("Explore questions", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small) { HorizontalAlignment = HorizontalAlignment.Left };
            explore.Click += (_, _) => app.Show(AppModel.Section.Explore);
            var add = new OpenGrindButton(OpenGrindButton.Words("Add more lists", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small)
            {
                HorizontalAlignment = HorizontalAlignment.Left,
                IsEnabled = !app.ProgressIsReadOnly,
            };
            add.Click += (_, _) => app.ListSheet = new ListSheet.AddTo(list.Id);
            return new EmptyNote("text.badge.plus", "No questions yet", "Open any question and use Add to list on its page to put it here, or bring in another list.", Ui.Row(8, explore, add));
        }
        return new EmptyNote("square.stack.3d.up", "No questions in this list", EmptyCatalogListNote);
    }

    private List<ListOutline.Line> LinesOf(Shape shape)
    {
        var holding = HeldOrLive(shape);
        return ListOutline.Lines(shape.Tree, p => IsVisible(p, shape.Wanted, shape.Lessons), node => folding.IsOpen(node.Id, holding.Contains(node.Id), openCardSections.Contains(node.Id)));
    }

    private void BuildRows(ListView list, Shape shape)
    {
        rows.Children.Add(new Border { Height = 11 });
        var showTiers = list.List.MixesTiers;
        var upNext = IsGoal(list) ? null : shape.Next?.Item.Id;
        var holding = HeldOrLive(shape);
        var content = new StackPanel { Margin = new Thickness(Metrics.PageMargin, 0, Metrics.PageMargin, 0) };
        foreach (var row in ListOutline.Rows(LinesOf(shape), Columns)) content.Children.Add(LineOf(row, list, showTiers, upNext, holding, shape));
        if (!shape.Tree.AllItems.Any(p => IsVisible(p, shape.Wanted, shape.Lessons)))
        {
            var text = hideDone && shape.Tree.AllItems.All(p => app.IsDone(p.Item.Id)) ? "All done here." : "No questions match these filters.";
            content.Children.Add(new Border { Padding = new Thickness(12), Child = Ui.Text(text, 13, Palette.Label2) });
        }
        rows.Children.Add(content);
        rows.Children.Add(new Border { Height = 26 });
    }

    private new bool IsVisible(ListPlacement placement, Difficulty? wanted, bool lessons)
    {
        if (coreOnly && placement.Item.ResolvedTier != CatalogLists.Tier.Core) return false;
        if (hideDone && app.IsDone(placement.Item.Id)) return false;
        if (lessons && !app.OpensLessons(placement.Item.Id)) return false;
        return Meets(wanted, app.WorkKindOf(placement.Item.Id), () => app.RowDifficulty(placement.Item.Id));
    }

    private Control LineOf(ListOutline.Row line, ListView list, bool showTiers, string? upNext, HashSet<string> holding, Shape shape)
    {
        switch (line.Lines[0].Content)
        {
            case ListOutline.SectionContent section:
                var node = section.Node;
                var topLevel = node.Depth == 1;
                var row = new ListSectionRow(node.Name, node.AllItems.Count(p => app.IsDone(p.Item.Id)), node.AllItems.Count, section.Open, topLevel, () =>
                {
                    openCardSections.Remove(node.Id);
                    folding.Set(node.Id, !section.Open, holding.Contains(node.Id));
                    FoldingChanged();
                    BuildBody();
                });
                row.Margin = new Thickness(topLevel ? 0 : 18, 0, 0, 2);
                return row;
            case ListOutline.QuestionContent { Section: { } inSection }:
                var holder = new Grid { Margin = new Thickness(inSection.Depth == 1 ? 24 : 42, 0, 0, line.EndsRun ? 8 : 0) };
                holder.Children.Add(new Rectangle { Width = 1, Fill = Palette.Line2, HorizontalAlignment = HorizontalAlignment.Left });
                var questions = Questions(line, list, showTiers, upNext, shape);
                questions.Margin = new Thickness(10, 0, 0, 0);
                holder.Children.Add(questions);
                return holder;
            default:
                var plain = Questions(line, list, showTiers, upNext, shape);
                plain.Margin = new Thickness(0, 0, 0, 2);
                return plain;
        }
    }

    private Control Questions(ListOutline.Row line, ListView list, bool showTiers, string? upNext, Shape shape)
    {
        var grid = new Grid { ColumnSpacing = TableColumns.ColumnGap };
        var index = 0;
        foreach (var question in line.Lines)
        {
            if (question.Content is not ListOutline.QuestionContent { Placement: var placement }) continue;
            grid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            var row = Row(placement, list, showTiers, upNext, shape);
            rowOf[placement.Item.Id] = row;
            Grid.SetColumn(row, index++);
            grid.Children.Add(row);
        }
        return grid;
    }

    private Control Row(ListPlacement placement, ListView list, bool showTiers, string? upNext, Shape shape) =>
        new ListItemRow(
            app, placement.Item.Id, showTiers ? placement.Item.ResolvedTier : null, placement.Item.Id == upNext, list.Id, shape.ShowsCompanies, placement.Groups, shape.Shown,
            DeckTitle(list), shape.Numbers, shape.NumberDigits, list.IsMine && !app.ProgressIsReadOnly ? () => app.RemoveFromMyList(list.Id, placement.Item.Id) : null, pageWidth);
}

/// A question in a list: your status, title, tier, difficulty and who asks it.
public sealed class ListItemRow : PlainButton
{
    private readonly AppModel app;
    private readonly string id;
    private readonly Border face;
    private readonly bool isUpNext;
    private readonly string? listID;
    private readonly List<string> shown;
    private readonly string? listTitle;
    private readonly Dictionary<string, int> places;
    private Control? wideColumn;
    private double wideWidth;
    private bool hovering;

    public ListItemRow(
        AppModel app, string id, CatalogLists.Tier? tier, bool isUpNext, string? listID, bool showsCompanies, List<string> headings, List<string> shown, string? listTitle,
        Dictionary<string, int> places, int numberDigits, Action? onRemove, double pageWidth)
    {
        this.app = app;
        this.id = id;
        this.isUpNext = isUpNext;
        this.listID = listID;
        this.shown = shown;
        this.listTitle = listTitle;
        this.places = places;
        var rowWidth = TableColumns.Cell(Math.Max(0, pageWidth - 2 * Metrics.PageMargin));
        var companiesWidth = TableColumns.ListCompanies(rowWidth);
        var entry = app.Entry(id);
        face = new Border { CornerRadius = new CornerRadius(7), Padding = new Thickness(10, 8, 10, 8) };
        Content = face;
        if (entry is null) { IsVisible = false; return; }
        var state = app.RoomStateOf(id, entry.Domain);

        var row = new Grid { ColumnSpacing = 10 };
        void Column(GridLength width) => row.ColumnDefinitions.Add(new ColumnDefinition(width));
        var at = 0;
        void Add(Control element)
        {
            Grid.SetColumn(element, at - 1);
            row.Children.Add(element);
        }
        if (places.TryGetValue(id, out var number))
        {
            var digits = number.ToString();
            var place = Ui.Text(digits, 11.5, Palette.Label3, mono: true);
            place.HorizontalAlignment = HorizontalAlignment.Right;
            place.VerticalAlignment = VerticalAlignment.Center;
            place.Width = Math.Ceiling(DigitWidth * Math.Max(numberDigits, digits.Length));
            Column(GridLength.Auto); at++; Add(place);
        }
        var glyph = new QuestionGlyph(app, id, entry.Domain, reported: !entry.IsPlayable) { VerticalAlignment = VerticalAlignment.Center };
        Column(GridLength.Auto); at++; Add(glyph);

        var title = Ui.Text(entry.Title, 13, Palette.Label, FontWeight.Medium);
        title.MaxLines = 1;
        title.TextTrimming = TextTrimming.CharacterEllipsis;
        title.Help(entry.Title);
        var titles = new AdjacentRow { Spacing = 10, VerticalAlignment = VerticalAlignment.Center };
        titles.Children.Add(title);
        if (tier == CatalogLists.Tier.Stretch) titles.Children.Add(TierTag.Make(CatalogLists.Tier.Stretch));
        if (entry.OffersAI) titles.Children.Add(new WithAIMark(compact: true));
        if (!entry.IsPlayable && QuestionStatusTag.Make(entry.Status) is { } statusTag) titles.Children.Add(statusTag);
        if (isUpNext) titles.Children.Add(new Tag("Up next", OpenGrind.App.Tag.ToneKind.Accent));
        Column(new GridLength(1, GridUnitType.Star)); at++; Add(titles);

        Control ShortColumn(bool leading)
        {
            Control content = state is not null ? new RoomStateLabel(state) : new DifficultyPill(entry.Difficulty);
            content.HorizontalAlignment = leading ? HorizontalAlignment.Left : HorizontalAlignment.Right;
            content.VerticalAlignment = VerticalAlignment.Center;
            var column = new Grid { Width = Metrics.DifficultyColumn };
            column.Children.Add(content);
            return column;
        }
        Control WideColumn(string text, string help)
        {
            wideWidth = companiesWidth;
            var words = Ui.Text(text, 11.5, Palette.Label3);
            words.MaxLines = 1;
            words.TextTrimming = TextTrimming.CharacterEllipsis;
            words.Width = companiesWidth;
            words.VerticalAlignment = VerticalAlignment.Center;
            if (help.Length > 0) words.Help(help);
            wideColumn = words;
            return words;
        }
        if (showsCompanies)
        {
            Column(GridLength.Auto); at++; Add(ShortColumn(true));
            var names = app.TopCompanies(id) ?? "";
            Column(GridLength.Auto); at++; Add(WideColumn(Companies(names, companiesWidth), names));
        }
        else
        {
            var topic = entry.Topics.Count > 0 ? app.TopicName(entry.Topics[0]) : "";
            if (ShowsTopic(topic, headings)) { Column(GridLength.Auto); at++; Add(WideColumn(topic, topic)); }
            Column(GridLength.Auto); at++; Add(ShortColumn(false));
        }
        face.Child = row;
        Click += (_, _) => RowClick.OnFirst(() => Open(toggles: true));
        AutomationProperties.SetName(this, entry.Title);
        Hover.Track(this, (h, _) => { hovering = h; Paint(); });
        Paint();
        Besides();
        AttachedToVisualTree += (_, _) =>
        {
            app.PropertyChanged += AppChanged;
            Paint();
            Besides();
        };
        DetachedFromVisualTree += (_, _) => app.PropertyChanged -= AppChanged;

        var menu = new ContextMenu();
        var open = new MenuItem { Header = "Open" };
        open.Click += (_, _) => Open(toggles: false);
        menu.Items.Add(open);
        if (onRemove is not null)
        {
            menu.Items.Add(new Separator());
            var remove = new MenuItem { Header = "Remove from this list" };
            remove.Click += (_, _) => onRemove();
            menu.Items.Add(remove);
        }
        ContextMenu = menu;
    }

    private void Open(bool toggles)
    {
        if (listID is not null) app.OpenListRow(id, listID, shown, listTitle, toggles, places); else app.OpenQuestion(id);
    }

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(AppModel.OpenCardID)) return;
        Paint();
        Besides();
    }

    private void Paint() => face.Background = CardRowLight.Tint(app, id, isUpNext, hovering ? Palette.Fill : Brushes.Transparent);

    private void Besides()
    {
        if (wideColumn is not { } column) return;
        var beside = app.OpenCardID is not null;
        column.Width = beside ? 0 : wideWidth;
        column.Opacity = beside ? 0 : 1;
        column.Margin = new Thickness(beside ? -10 : 0, 0, 0, 0);
    }

    public static bool ShowsTopic(string topic, List<string> headings) => !headings.Any(h => string.Equals(h, topic, StringComparison.OrdinalIgnoreCase));

    public static string Anchor(string id) => "row-" + id;

    private static double WidthOf(string text)
    {
        var ruler = Ui.Text(text, 11.5, Palette.Label3);
        ruler.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        return Math.Ceiling(ruler.DesiredSize.Width);
    }

    public static string Companies(string names, double room)
    {
        if (WidthOf(names) <= room) return names;
        var all = names.Split(", ");
        for (var count = all.Length - 1; count > 0; count--)
        {
            var shorter = string.Join(", ", all.Take(count));
            if (WidthOf(shorter) <= room) return shorter;
        }
        return all[0];
    }

    private static readonly double DigitWidth = MeasureDigit();

    private static double MeasureDigit()
    {
        var digit = Ui.Text("0", 11.5, Palette.Label3, mono: true);
        digit.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        return Math.Max(7, digit.DesiredSize.Width);
    }
}

/// Views side by side with the first giving way so a long title is ellipsized while its tags stay beside it.
public sealed class AdjacentRow : Panel
{
    public double Spacing { get; set; } = 10;

    protected override Size MeasureOverride(Size availableSize)
    {
        double others = 0, height = 0;
        for (var i = 1; i < Children.Count; i++)
        {
            Children[i].Measure(new Size(double.PositiveInfinity, availableSize.Height));
            others += Children[i].DesiredSize.Width + Spacing;
            height = Math.Max(height, Children[i].DesiredSize.Height);
        }
        if (Children.Count > 0)
        {
            Children[0].Measure(new Size(Math.Max(0, availableSize.Width - others), availableSize.Height));
            others += Children[0].DesiredSize.Width;
            height = Math.Max(height, Children[0].DesiredSize.Height);
        }
        return new Size(Math.Min(availableSize.Width, others), height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        double x = 0;
        foreach (var child in Children)
        {
            var size = child.DesiredSize;
            child.Arrange(new Rect(x, (finalSize.Height - size.Height) / 2, size.Width, size.Height));
            x += size.Width + Spacing;
        }
        return finalSize;
    }
}

/// The first child whose natural width fits is drawn; the last if none does.
public sealed class OneOfFits : Panel
{
    private int chosen;

    protected override Size MeasureOverride(Size availableSize)
    {
        var infinite = new Size(double.PositiveInfinity, availableSize.Height);
        if (Children.Count == 0) return new Size(0, 0);
        foreach (var child in Children) child.Measure(infinite);
        chosen = Children.Count - 1;
        for (var i = 0; i < Children.Count; i++)
        {
            if (Children[i].DesiredSize.Width <= availableSize.Width + 0.5) { chosen = i; break; }
        }
        Children[chosen].Measure(new Size(availableSize.Width, availableSize.Height));
        return new Size(double.IsInfinity(availableSize.Width) ? Children[chosen].DesiredSize.Width : availableSize.Width, Children[chosen].DesiredSize.Height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        for (var i = 0; i < Children.Count; i++)
        {
            var on = i == chosen;
            Children[i].Opacity = on ? 1 : 0;
            Children[i].IsHitTestVisible = on;
            Children[i].Arrange(on ? new Rect(0, 0, finalSize.Width, finalSize.Height) : new Rect(0, 0, 0, 0));
        }
        return finalSize;
    }
}

/// "Difficulty: Any ▾": a menu dressed as a filter chip.
public sealed class DifficultyMenu : UserControl
{
    public DifficultyMenu(string title, string value, bool showsTitle, bool active, List<(string Title, Action Action)> choices)
    {
        var words = Ui.Text(showsTitle ? $"{title}: " : "", 12.5, Palette.Label2, FontWeight.Medium);
        words.Inlines?.Add(new Run(value) { Foreground = active ? Palette.AccentText : Palette.Label });
        words.MaxLines = 1;
        words.VerticalAlignment = VerticalAlignment.Center;
        var chevron = Ui.Image("chevron.down", 9, Palette.Label3);
        chevron.FontWeight = FontWeight.Bold;
        var face = new Border
        {
            Height = Metrics.FilterHeight,
            Padding = new Thickness(11, 0, 11, 0),
            CornerRadius = new CornerRadius(8),
            Background = active ? Palette.AccentTint : Palette.Raised,
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(active ? 0 : 1),
            Child = Ui.Row(6, words, chevron),
        };
        var menu = new MenuFlyout();
        foreach (var (text, action) in choices)
        {
            var item = new MenuItem { Header = text };
            item.Click += (_, _) => action();
            menu.Items.Add(item);
        }
        var button = new PlainButton { Content = face, Flyout = menu };
        if (!showsTitle) button.Help(title);
        AutomationProperties.SetName(button, $"{title}: {value}");
        Hover.Track(button, (hovering, _) => face.Background = active ? Palette.AccentTint : hovering ? Palette.Raised2 : Palette.Raised);
        Content = button;
        Focusable = false;
    }
}
