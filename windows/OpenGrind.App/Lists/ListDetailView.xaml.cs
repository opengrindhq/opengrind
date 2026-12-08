// Ported in part: the page, its filters, folds, Next, every row, and the open card beside the list (`CardPanelSplit`). Left out: the line kept at
// the top when the page is left (`topLine`), a company list's members and dropped questions (company lists aren't shown) and the row's question
// menu (`QuestionContextMenu`, with Open and Remove).
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// A list: its progress, filters, and its tree (0, 1 or 2 levels).
public sealed partial class ListDetailView : UserControl
{
    /// The line under a list's name. A curated list says what it is; a list of yours is what you named it. Text saved on older lists of yours
    /// stays saved and isn't shown.
    public static string? ShownDescription(ListView list) => list.IsMine || list.List.Description.Length == 0 ? null : list.List.Description;

    private readonly AppModel app;
    private readonly string id;
    private bool coreOnly, hideDone;
    /// Only the questions that open Learn and Interview, on a list where some do and some don't.
    private bool lessonsOnly;
    private DifficultyFilter difficulty;
    /// The sections the person folded or opened.
    private ListFolding folding;
    /// The sections around the next question, fixed when the page appears and when a filter changes. Marking a question done must not fold the
    /// section under the pointer. A held section that has gone from the page holds nothing, so it is worked out again.
    private HashSet<string>? heldNext;
    /// The sections a card in the panel has been in on this visit.
    private readonly HashSet<string> openCardSections = [];
    /// The card's panel beside the page, and what sits above the rows, which keeps its height as the panel opens.
    private readonly CardPanelSplit cards;
    private KeepsHeightBesidePanel keepsTop = new();
    /// The row of each question on the page, for keeping the open card's row in sight.
    private readonly Dictionary<string, FrameworkElement> rowOf = [];
    private List<string>? settledShown;
    /// How many questions go on a line: one.
    private const int Columns = 1;
    /// Set when the Goal page is drawing this list. The goal's heading then takes the list's header's place, and the Goal
    /// page draws the top row.
    private readonly AsGoal? asGoal;
    private double pageWidth;

    /// How the Goal page draws the goal's list.
    public sealed record AsGoal(LocalProgress.GoalType Goal, WorkKind? Only, string Title, Action<WorkKind?> Choose);

    public ListDetailView(AppModel app, string id, AsGoal? asGoal = null)
    {
        this.app = app;
        this.id = id;
        this.asGoal = asGoal;
        // Coming back to the list finds its filters as they were left. A list's page, the Goal page too, is a place of its own, so a plain name is enough.
        coreOnly = app.Memo("coreOnly") == "1";
        hideDone = app.Memo("hideDone") == "1";
        lessonsOnly = app.Memo("lessonsOnly") == "1";
        difficulty = app.Memo("difficulty") is { } word && Enum.TryParse<DifficultyFilter>(word, ignoreCase: true, out var d) ? d : DifficultyFilter.All;
        folding = new ListFolding(ListFoldMemory.List(id, app.Defaults).Load(), app.Memo("foldAll") is { } all ? all == "open" : null);
        InitializeComponent();
        Root.Children.Remove(Scroller);
        cards = new CardPanelSplit(app, Scroller, changed: CardMoved);
        Grid.SetRow(cards, 1);
        Root.Children.Add(cards);
        cards.Beside += Beside;
        ForgetFoldsOfAListWithNoSections();
        HoldNext();
        Build();
        app.PropertyChanged += Changed;
        Unloaded += (_, _) => app.PropertyChanged -= Changed;
        SizeChanged += (_, e) =>
        {
            if (Math.Abs(e.NewSize.Width - pageWidth) < 0.5) return;
            pageWidth = e.NewSize.Width;
            BuildBody();
        };
        Scroller.ViewChanged += (_, _) => KeepBar();
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.CatalogRevision) or nameof(AppModel.Progress)) Build();
        else if (e.PropertyName is nameof(AppModel.OpenCardID))
        {
            try { NextChanged(); }
            catch (Exception error) { Log.Error($"list next: {error}"); throw; }
        }
    }

    /// Next is off while the question it would open is the card that is open.
    private void NextChanged()
    {
        if (app.List(id) is not { } list || Bar.Content is null) return;
        Bar.Content = BarOf(list, ShapeOf(list));
        KeepBar();
    }

    /// The panel opened, closed or changed the room beside the page: what is above the rows keeps its height.
    private void Beside()
    {
        keepsTop.Page = cards.WidthBesidePanel;
        keepsTop.InvalidateMeasure();
    }

    /// The card in the panel moved: its section opens, and its row stays in sight. A row just clicked is in sight already, so that doesn't scroll.
    /// Closing the panel folds nothing back: the list stays where it is.
    private void CardMoved(string? card)
    {
        if (card is null || app.List(id) is not { } view) return;
        var groups = app.Placements(view).FirstOrDefault(p => p.Item.Id == card)?.Groups ?? [];
        var sections = ListOutline.Path(groups);
        if (!sections.IsSubsetOf(openCardSections))
        {
            openCardSections.UnionWith(sections);
            try { BuildBody(); }
            catch (Exception error) { Log.Error($"list body: {error}"); throw; }
        }
        DispatcherQueue.TryEnqueue(() =>
        {
            try { KeepInSight(card); }
            catch (Exception error) { Log.Error($"list card in sight: {error}"); }
        });
    }

    private void KeepInSight(string card)
    {
        if (!rowOf.TryGetValue(card, out var row) || row.XamlRoot is null) return;
        double at;
        try { at = row.TransformToVisual(Scroller).TransformPoint(new Point(0, 0)).Y; }
        catch (Exception error) { Log.Error($"list card in sight: {error.Message}"); return; }
        var bar = Bar.ActualHeight;
        var top = bar + 8;
        var bottom = Scroller.ViewportHeight - row.ActualHeight - 8;
        if (at >= top && at <= bottom) return;
        var offset = Scroller.VerticalOffset + (at < top ? at - top : at - bottom);
        Scroller.ChangeView(null, Math.Max(0, offset), null, disableAnimation: true);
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

    /// What the body draws from, worked out once for each drawing.
    private sealed record Shape(
        List<ListPlacement> Placements, ListOutline.Node Tree, ListPlacement? Next, List<string> Shown, bool ShowsDifficulty, Difficulty? Wanted,
        bool MixesLessons, bool Lessons, bool HasTiers, int Interviews, Dictionary<string, int> Numbers, int NumberDigits)
    {
        /// A question that shows a difficulty can name companies. A list of only stories and cards has no such column to keep.
        public bool ShowsCompanies => ShowsDifficulty;
        public bool IsEmpty => Placements.Count == 0;
    }

    private Shape ShapeOf(ListView list)
    {
        // Before the tree, so section counts, what is empty, Next and every filter all follow the tile.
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

    // The page

    private void Build()
    {
        var list = app.List(id);
        Top.Content = null;
        Bar.Content = null;
        Rows.Children.Clear();
        rowOf.Clear();
        if (list is null)
        {
            HeaderRow.Content = new PageHeader(app);
            Rows.Children.Add(new EmptyNote("square.stack.3d.up", "This list is gone", "It may have been deleted, or OpenGrind no longer has it."));
            return;
        }
        if (asGoal is null) HeaderRow.Content = new PageHeader(app, null, Ui.Row(10, Actions(list)));
        BuildBody();
    }

    /// The part under the top row: the header, the bar and the rows, drawn again for a filter, a fold or a new width.
    private void BuildBody()
    {
        if (app.List(id) is not { } list) return;
        var shape = ShapeOf(list);
        Rows.Children.Clear();
        rowOf.Clear();
        keepsTop = new KeepsHeightBesidePanel { Child = TopOf(list, shape) };
        keepsTop.Page = cards.WidthBesidePanel;
        Top.Content = Margins(keepsTop, asGoal is null ? new Thickness(0, 6, 0, 4) : new Thickness(0, GoalHeading.Top, 0, GoalHeading.Bottom));
        if (shape.IsEmpty)
        {
            Bar.Content = null;
            Rows.Children.Add(Margins(NoQuestions(list), new Thickness(0, 11, 0, 26)));
            return;
        }
        Bar.Content = BarOf(list, shape);
        Canvas.SetZIndex(Bar, 1);
        BuildRows(list, shape);
        KeepBar();
        // The rows on screen changed under an open card: it closes if its row has gone, and otherwise steps through the new order.
        if (settledShown is null || !settledShown.SequenceEqual(shape.Shown))
        {
            settledShown = shape.Shown;
            app.SettleOpenCard(shape.Shown, DeckTitle(list), shape.Numbers);
        }
    }

    /// The bar of filters stays at the top while the questions scroll under it.
    private void KeepBar()
    {
        if (Bar.Content is null) return;
        var top = Top.ActualHeight;
        Bar.Translation = new System.Numerics.Vector3(0, (float)Math.Max(0, Scroller.VerticalOffset - top), 0);
    }

    /// The page's side margins, the same on the Goal page as on the list's own page.
    private static FrameworkElement Margins(FrameworkElement content, Thickness extra = default)
    {
        var holder = new Grid { Margin = new Thickness(Metrics.PageMargin + extra.Left, extra.Top, Metrics.PageMargin + extra.Right, extra.Bottom) };
        holder.Children.Add(content);
        return holder;
    }

    private FrameworkElement TopOf(ListView list, Shape shape) =>
        asGoal is { } goal ? new GoalHeading(app, goal.Goal, goal.Only, goal.Choose) : Header(list, shape);

    /// The name a card or a story opened from this page says it is stepping through.
    private string DeckTitle(ListView list) => asGoal?.Title ?? app.ShortName(list);

    private bool IsGoal(ListView list) => app.Progress.Goal?.List == list.Id;

    // Header

    /// Beside Back: Pin, Make this my goal and a More menu with the rest. Never the goal's list: that draws as the Goal page, which has its own.
    private FrameworkElement[] Actions(ListView list)
    {
        var actions = new List<FrameworkElement> { new PinButton(app.IsPinnedList(list.Id), app.ShortName(list), () => app.TogglePinnedList(list.Id)) };
        if (app.CanBeGoal(list))
        {
            var make = new OpenGrindButton(OpenGrindButton.Words("Make this my goal", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small)
            {
                HorizontalAlignment = HorizontalAlignment.Left, IsEnabled = !app.ProgressIsReadOnly,
            };
            make.Click += (_, _) => app.ListSheet = new ListSheet.SetGoal(list.Id);
            TopRow.Register(make);
            actions.Add(make);
        }
        actions.Add(new ListMoreMenu(app, list));
        return [.. actions];
    }

    private FrameworkElement Header(ListView list, Shape shape)
    {
        var tally = app.Tally(list);
        var core = app.CatalogProgress(list, CatalogLists.Tier.Core);
        var stretch = app.CatalogProgress(list, CatalogLists.Tier.Stretch);
        var name = new TextBlock { Text = app.ShortName(list), Foreground = Palette.Label, TextTrimming = TextTrimming.CharacterEllipsis, MaxLines = 1 };
        Font.Display(name, 26, FontWeights.Bold);
        var words = Ui.Column(8, new SectionLabel(app.ListLabel(list)), name);
        if (!shape.IsEmpty && ShownDescription(list) is { } description)
        {
            var line = Ui.Text(description, 13, Palette.Label2);
            line.TextWrapping = TextWrapping.Wrap;
            line.MaxWidth = 760;
            line.HorizontalAlignment = HorizontalAlignment.Left;
            words.Children.Add(line);
        }
        var header = new Grid { ColumnSpacing = 24, Padding = new Thickness(0, 0, 0, 14) };
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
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

    // Bar

    /// The filter bar's layouts, roomiest first. Each step down gives up the fewest words it can and never a control, and the last fits the
    /// narrowest column the panel leaves. The Difficulty track is the widest thing in the bar, so it goes first, while both of the words that say
    /// what a control is stay. Fold all has an icon that says as much as its words; a bare "Any" says nothing about difficulty, so that is the very
    /// last thing given up.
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

    /// The bar under the header, which stays while the list scrolls: Next (the one primary button; not on the goal's list, where the app
    /// suggests no order), the filters, folding, and the assessment.
    private FrameworkElement BarOf(ListView list, Shape shape)
    {
        var next = IsGoal(list) ? null : shape.Next?.Item.Id;
        var fits = new OneOfFits();
        foreach (var step in BarStep.All) fits.Children.Add(BarRow(list, shape, step, next));
        var inner = Margins(fits, new Thickness(0, 14, 0, 11));
        var rule = Margins(Hairline.Make());
        var bar = new StackPanel { Background = Palette.Panel };
        bar.Children.Add(inner);
        bar.Children.Add(rule);
        return bar;
    }

    private FrameworkElement BarRow(ListView list, Shape shape, BarStep step, string? next)
    {
        // The 6 points between the parts are the choices' and the right side's own margins, so an empty leading part takes no place at all.
        var row = new Grid { VerticalAlignment = VerticalAlignment.Center };
        for (var i = 0; i < 4; i++) row.ColumnDefinitions.Add(new ColumnDefinition { Width = i == 2 ? new GridLength(1, GridUnitType.Star) : GridLength.Auto });
        row.ColumnDefinitions[2].MinWidth = 12;
        // On the goal's list, where this holds nothing, it takes no place in the row and the filters start on the margin.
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

    /// A filter changed: remembered for the visit, the next question held again, the page drawn again.
    private void Chose(string key, string? value)
    {
        app.SetMemo(key, value);
        HoldNext();
        BuildBody();
    }

    private PlainButton NextButton(ListView list, Shape shape, string? next)
    {
        var arrow = Ui.Image("arrow.right", 11, Palette.OnAccent);
        arrow.ClearValue(TextBlock.ForegroundProperty);
        arrow.FontWeight = FontWeights.Bold;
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

    /// The timed interview from the rows on show; not there when none of them can be an interview. With no words it is its icon alone.
    private FrameworkElement? AssessmentButton(Shape shape, int interviews, string? words)
    {
        if (interviews == 0) return null;
        var glyph = Ui.Image("timer", 12, Palette.Label);
        glyph.ClearValue(TextBlock.ForegroundProperty);
        UIElement label = words is null ? glyph : Ui.Row(6, glyph, OpenGrindButton.Words(words, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small));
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

    /// The sections the filters leave showing, at every depth.
    private List<string> VisibleSections(ListOutline.Node node, Difficulty? wanted, bool lessons) =>
        [.. node.Children.SelectMany(child => child.AllItems.Any(p => IsVisible(p, wanted, lessons)) ? [child.Id, .. VisibleSections(child, wanted, lessons)] : (IEnumerable<string>)[])];

    /// Folds or opens every section, for this visit. Sized for the longer word, so the bar doesn't move when it changes. Last in the
    /// bar, its words end on the rows' right edge. With `icon` it is a symbol alone, for the narrowest column.
    private FrameworkElement? FoldAllButton(Shape shape, bool icon)
    {
        var ids = VisibleSections(shape.Tree, shape.Wanted, shape.Lessons);
        if (ids.Count == 0) return null;
        var holding = HeldOrLive(shape);
        var allOpen = folding.AllOpen(ids, holding.Contains, openCardSections.Contains);
        UIElement label;
        if (icon)
        {
            var glyph = Ui.Image(allOpen ? "rectangle.compress.vertical" : "rectangle.expand.vertical", 12, Palette.Label2);
            glyph.ClearValue(TextBlock.ForegroundProperty);
            label = glyph;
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

    /// What a change of folds leaves behind: the clicks, as a difference from the rule, and Expand all or Collapse all for the visit.
    private void FoldingChanged()
    {
        ListFoldMemory.List(id, app.Defaults).Save(folding.Remembered);
        app.SetMemo("foldAll", folding.All is { } open ? (open ? "open" : "closed") : null);
    }

    /// Over the whole list, not the Goal page's tile, or one tile would forget the folds of the others.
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

    // Tree

    /// What a list with nothing to show says.
    private FrameworkElement NoQuestions(ListView list)
    {
        if (list.IsMine)
        {
            var explore = new OpenGrindButton(OpenGrindButton.Words("Explore questions", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small) { HorizontalAlignment = HorizontalAlignment.Left };
            explore.Click += (_, _) => app.Show(AppModel.Section.Explore);
            var add = new OpenGrindButton(OpenGrindButton.Words("Add more lists", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small)
            {
                HorizontalAlignment = HorizontalAlignment.Left, IsEnabled = !app.ProgressIsReadOnly,
            };
            add.Click += (_, _) => app.ListSheet = new ListSheet.AddTo(list.Id);
            return new EmptyNote("text.badge.plus", "No questions yet", "Open any question and use Add to list on its page to put it here, or bring in another list.", Ui.Row(8, explore, add));
        }
        return new EmptyNote("square.stack.3d.up", "No questions in this list", EmptyCatalogListNote);
    }


    /// What the page draws, in its order, with the folds and filters as they are.
    private List<ListOutline.Line> LinesOf(Shape shape)
    {
        var holding = HeldOrLive(shape);
        return ListOutline.Lines(shape.Tree, p => IsVisible(p, shape.Wanted, shape.Lessons), node => folding.IsOpen(node.Id, holding.Contains(node.Id), openCardSections.Contains(node.Id)));
    }

    /// The list's lines, one after another.
    private void BuildRows(ListView list, Shape shape)
    {
        Rows.Children.Add(new Border { Height = 11 });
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
        Rows.Children.Add(content);
        Rows.Children.Add(new Border { Height = 26 });
    }

    private bool IsVisible(ListPlacement placement, Difficulty? wanted, bool lessons)
    {
        if (coreOnly && placement.Item.ResolvedTier != CatalogLists.Tier.Core) return false;
        if (hideDone && app.IsDone(placement.Item.Id)) return false;
        if (lessons && !app.OpensLessons(placement.Item.Id)) return false;
        return Meets(wanted, app.WorkKindOf(placement.Item.Id), () => app.RowDifficulty(placement.Item.Id));
    }

    /// Every section at every depth follows one rule: it starts closed unless it holds the next question, and a click is remembered.
    private FrameworkElement LineOf(ListOutline.Row line, ListView list, bool showTiers, string? upNext, HashSet<string> holding, Shape shape)
    {
        switch (line.Lines[0].Content)
        {
            case ListOutline.SectionContent section:
                var node = section.Node;
                var top = node.Depth == 1;
                var row = new ListSectionRow(node.Name, node.AllItems.Count(p => app.IsDone(p.Item.Id)), node.AllItems.Count, section.Open, top, () =>
                {
                    openCardSections.Remove(node.Id);
                    folding.Set(node.Id, !section.Open, holding.Contains(node.Id));
                    FoldingChanged();
                    BuildBody();
                });
                row.Margin = new Thickness(top ? 0 : 18, 0, 0, 2);
                return row;
            case ListOutline.QuestionContent { Section: { } inSection }:
                // Each row draws its piece of the rule beside the section's questions, and the pieces join.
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

    /// A row's questions, in their places.
    private FrameworkElement Questions(ListOutline.Row line, ListView list, bool showTiers, string? upNext, Shape shape)
    {
        var grid = new Grid { ColumnSpacing = TableColumns.ColumnGap };
        var index = 0;
        foreach (var question in line.Lines)
        {
            if (question.Content is not ListOutline.QuestionContent { Placement: var placement }) continue;
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var row = Row(placement, list, showTiers, upNext, shape);
            rowOf[placement.Item.Id] = row;
            Grid.SetColumn(row, index++);
            grid.Children.Add(row);
        }
        return grid;
    }

    private FrameworkElement Row(ListPlacement placement, ListView list, bool showTiers, string? upNext, Shape shape) =>
        new ListItemRow(
            app, placement.Item.Id, showTiers ? placement.Item.ResolvedTier : null, placement.Item.Id == upNext, list.Id, shape.ShowsCompanies, placement.Groups, shape.Shown,
            DeckTitle(list), shape.Numbers, shape.NumberDigits, list.IsMine && !app.ProgressIsReadOnly ? () => app.RemoveFromMyList(list.Id, placement.Item.Id) : null, pageWidth);
}

/// A question in a list: your status, title, tier, difficulty and who asks it.
public sealed partial class ListItemRow : PlainButton
{
    private readonly AppModel app;
    private readonly string id;
    private readonly Border face;
    private readonly bool isUpNext;
    private readonly string? listID;
    private readonly List<string> shown;
    private readonly string? listTitle;
    private readonly Dictionary<string, int> places;
    private FrameworkElement? wideColumn;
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
        if (entry is null) { Visibility = Visibility.Collapsed; return; }
        var state = app.RoomStateOf(id, entry.Domain);

        var row = new Grid { ColumnSpacing = 10 };
        void Column(GridLength width) => row.ColumnDefinitions.Add(new ColumnDefinition { Width = width });
        var at = 0;
        void Add(FrameworkElement element)
        {
            Grid.SetColumn(element, at - 1);
            row.Children.Add(element);
        }
        if (places.TryGetValue(id, out var number))
        {
            // A place, not an amount: no thousands separator, so every digit is one digit wide.
            var digits = number.ToString();
            var place = Ui.Text(digits, 11.5, Palette.Label3, mono: true);
            place.HorizontalAlignment = HorizontalAlignment.Right;
            place.VerticalAlignment = VerticalAlignment.Center;
            place.Width = Math.Ceiling(DigitWidth * Math.Max(numberDigits, digits.Length));
            Column(GridLength.Auto); at++; Add(place);
        }
        var glyph = new QuestionGlyph(app, id, entry.Domain, reported: !entry.IsPlayable) { VerticalAlignment = VerticalAlignment.Center };
        Column(GridLength.Auto); at++; Add(glyph);

        var title = Ui.Text(entry.Title, 13, Palette.Label, FontWeights.Medium);
        title.MaxLines = 1;
        title.TextTrimming = TextTrimming.CharacterEllipsis;
        title.Help(entry.Title);
        var titles = new AdjacentRow { Spacing = 10 };
        titles.Children.Add(title);
        // Core is what most questions are; only a Stretch one is marked.
        if (tier == CatalogLists.Tier.Stretch) titles.Children.Add(TierTag.Make(CatalogLists.Tier.Stretch));
        if (entry.OffersAI) titles.Children.Add(new WithAIMark(compact: true));
        if (!entry.IsPlayable && QuestionStatusTag.Make(entry.Status) is { } statusTag) titles.Children.Add(statusTag);
        if (isUpNext) titles.Children.Add(new Tag("Up next", OpenGrind.App.Tag.ToneKind.Accent));
        titles.VerticalAlignment = VerticalAlignment.Center;
        Column(new GridLength(1, GridUnitType.Star)); at++; Add(titles);

        FrameworkElement ShortColumn(bool leading)
        {
            FrameworkElement content = state is not null ? new RoomStateLabel(state) : new DifficultyPill(entry.Difficulty);
            content.HorizontalAlignment = leading ? HorizontalAlignment.Left : HorizontalAlignment.Right;
            content.VerticalAlignment = VerticalAlignment.Center;
            var column = new Grid { Width = Metrics.DifficultyColumn };
            column.Children.Add(content);
            return column;
        }
        FrameworkElement WideColumn(string text, string help)
        {
            // Beside a card's panel the title needs the room more than this column does. Closed to nothing, not taken away: a row made again is
            // measured again, and the page's height, and every row under the pointer, would move as the panel opens.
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
            // As Explore's table of the same questions: what it is about, and last where you stand, on the page's right edge under the sections' bars.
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
        Loaded += (_, _) =>
        {
            app.PropertyChanged += AppChanged;
            Paint();
            Besides();
        };
        Unloaded += (_, _) => app.PropertyChanged -= AppChanged;

        var menu = new MenuFlyout();
        var open = new MenuFlyoutItem { Text = "Open" };
        open.Click += (_, _) => Open(toggles: false);
        menu.Items.Add(open);
        if (onRemove is not null)
        {
            menu.Items.Add(new MenuFlyoutSeparator());
            var remove = new MenuFlyoutItem { Text = "Remove from this list" };
            remove.Click += (_, _) => onRemove();
            menu.Items.Add(remove);
        }
        ContextFlyout = menu;
    }

    /// `toggles`: a click on the open card's row closes it. A menu's Open only ever opens.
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

    /// The row's background: the open card's row is lit, and while none is open the next question is; any other under the pointer takes the quiet fill.
    private void Paint() => face.Background = CardRowLight.Tint(app, id, isUpNext, hovering ? Palette.Fill : null);

    private void Besides()
    {
        if (wideColumn is not { } column) return;
        var beside = app.OpenCardID is not null;
        column.Width = beside ? 0 : wideWidth;
        column.Opacity = beside ? 0 : 1;
        // The row's own spacing.
        column.Margin = new Thickness(beside ? -10 : 0, 0, 0, 0);
    }

    /// A row with no companies names its topic, except where a heading already says it.
    public static bool ShowsTopic(string topic, List<string> headings) => !headings.Any(h => string.Equals(h, topic, StringComparison.OrdinalIgnoreCase));

    /// Where the page scrolls to for this row.
    public static string Anchor(string id) => "row-" + id;

    private static readonly TextBlock ruler = Ui.Text("", 11.5, Palette.Label3);

    private static double WidthOf(string text)
    {
        ruler.Text = text;
        ruler.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        return Math.Ceiling(ruler.DesiredSize.Width);
    }

    /// As many whole names as `room` holds, written as Explore writes them: none is cut in the middle.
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

    /// One digit of a row's number. The font is monospaced, so every digit is this wide.
    private static readonly double DigitWidth = MeasureDigit();

    private static double MeasureDigit()
    {
        var digit = Ui.Text("0", 11.5, Palette.Label3, mono: true);
        digit.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        return digit.DesiredSize.Width;
    }
}

/// Views side by side with the first giving way: the others take what they need and the first takes the rest, so a long title is cut and its
/// tags stay beside it.
public sealed partial class AdjacentRow : Panel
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

/// SwiftUI's `ViewThatFits`: the first of its children whose natural width fits is drawn, the last if none does. The others take no place and
/// are never seen or clicked.
public sealed partial class OneOfFits : Panel
{
    private int chosen;

    protected override Size MeasureOverride(Size availableSize)
    {
        var infinite = new Size(double.PositiveInfinity, availableSize.Height);
        if (Children.Count == 0) return new Size(0, 0);
        foreach (var child in Children) child.Measure(infinite);
        // The first that fits, else the last.
        chosen = Children.Count - 1;
        for (var i = 0; i < Children.Count; i++)
        {
            if (Children[i].DesiredSize.Width <= availableSize.Width + 0.5) { chosen = i; break; }
        }
        Children[chosen].Measure(new Size(availableSize.Width, availableSize.Height));
        // With no width on offer (in a row that sizes to its content) it is as wide as what it chose.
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
public sealed partial class DifficultyMenu : UserControl
{
    public DifficultyMenu(string title, string value, bool showsTitle, bool active, List<(string Title, Action Action)> choices)
    {
        var words = Ui.Text(showsTitle ? $"{title}: " : "", 12.5, Palette.Label2, FontWeights.Medium);
        words.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = value, Foreground = active ? Palette.AccentText : Palette.Label });
        words.MaxLines = 1;
        words.VerticalAlignment = VerticalAlignment.Center;
        var chevron = Ui.Image("chevron.down", 9, Palette.Label3);
        chevron.FontWeight = FontWeights.Bold;
        var face = new Border
        {
            Height = Metrics.FilterHeight, Padding = new Thickness(11, 0, 11, 0), CornerRadius = new CornerRadius(8), Background = active ? Palette.AccentTint : Palette.Raised,
            BorderBrush = Palette.Line2, BorderThickness = new Thickness(active ? 0 : 1), Child = Ui.Row(6, words, chevron),
        };
        var menu = new MenuFlyout();
        foreach (var (text, action) in choices)
        {
            var item = new MenuFlyoutItem { Text = text };
            item.Click += (_, _) => action();
            menu.Items.Add(item);
        }
        var button = new PlainButton { Content = face, Flyout = menu };
        button.Help(showsTitle ? "" : title);
        AutomationProperties.SetName(button, $"{title}: {value}");
        Hover.Track(button, (hovering, _) => face.Background = active ? Palette.AccentTint : hovering ? Palette.Raised2 : Palette.Raised);
        Content = button;
        IsTabStop = false;
    }
}
