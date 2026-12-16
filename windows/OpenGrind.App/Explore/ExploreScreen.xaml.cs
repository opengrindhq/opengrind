// Ported in part: the whole page, with the card panel beside the list (`CardPanelSplit`). Missing: the fade at the ends of the
// column of subjects (its scroll bar is hidden, and a column cut on a row's edge shows the same as the Mac's does before the fade).
using System.ComponentModel;
using System.Numerics;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.System;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Explore: one library, a tab for each category. System Design and Fundamentals are read a subject at a time from a column beside the
/// table; the other categories narrow by chips. Filters and a search do the rest. The list is read from catalog.db and drawn by the table
/// (`ExploreTable`).
public sealed partial class ExploreScreen : UserControl
{
    private readonly AppModel app;
    private readonly ExploreModel model;
    private ExploreLibrary? library;
    private CardPanelSplit? cards;
    private bool pending;

    public ExploreScreen(AppModel app)
    {
        this.app = app;
        model = app.ExploreScreenModel();
        InitializeComponent();
        model.Updated += OnUpdated;
        app.PropertyChanged += AppChanged;
        Unloaded += (_, _) =>
        {
            model.Updated -= OnUpdated;
            app.PropertyChanged -= AppChanged;
        };
        // Review is put in its new order when you come back to it.
        if (model.IsReview) model.Reload(resetScroll: true);
        model.RefreshIfNeeded();
        Build();
    }

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.CatalogRevision) or nameof(AppModel.Marks) or nameof(AppModel.Progress)) model.RefreshIfNeeded();
        // After the change that raised it is done: a card's mark opens the next card by the list as it was when you marked it.
        else if (e.PropertyName is nameof(AppModel.StatusRevision)) DispatcherQueue.TryEnqueue(model.RefreshIfNeeded);
    }

    /// Reads the model again once, however many changes a click made.
    private void OnUpdated()
    {
        if (pending) return;
        pending = true;
        DispatcherQueue.TryEnqueue(() =>
        {
            pending = false;
            Build();
        });
    }

    private void Build()
    {
        if (model.HasNoQuestions)
        {
            library = null;
            cards = null;
            var column = new StackPanel { Margin = new Thickness(Metrics.PageMargin, Metrics.PageTop, Metrics.PageMargin, 0) };
            column.Children.Add(new ScreenTitle("Explore"));
            column.Children.Add(NoQuestionsYet.Make());
            Host.Children.Clear();
            Host.Children.Add(column);
            return;
        }
        if (library is null)
        {
            library = new ExploreLibrary(app, model);
            // The card runs the page's whole height, as on a list's page.
            cards = new CardPanelSplit(app, library, ruleAboveCard: false, eyebrow: CardEyebrow.Subject, cardSet: model.CardSet, changed: model.PanelMoved,
                rowOf: _ => model.Table.View);
            cards.Beside += () => library?.Beside(cards.PageWidth, app.OpenCardID is not null);
            Host.Children.Clear();
            Host.Children.Add(cards);
        }
        library.Update();
    }
}

/// The page: the title, the search and Random, the tabs, and under them the columns.
public sealed partial class ExploreLibrary : Grid
{
    private readonly AppModel app;
    private readonly ExploreModel model;
    private readonly ExploreTabs tabs;
    private readonly SearchWell search;
    private readonly ExploreColumns columns;
    private readonly RandomMenu random;

    public ExploreLibrary(AppModel app, ExploreModel model)
    {
        this.app = app;
        this.model = model;
        RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

        var title = new ScreenTitle("Explore") { VerticalAlignment = VerticalAlignment.Center };
        search = new SearchWell(app, model.Search, text => { if (model.Search != text) model.Search = text; }) { Width = 260, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(16, 0, 6, 0) };
        random = new RandomMenu(app, model);
        var top = new Grid();
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(search, 1);
        Grid.SetColumn(random, 2);
        top.Children.Add(title);
        top.Children.Add(search);
        top.Children.Add(random);
        tabs = new ExploreTabs(model);
        var header = new StackPanel { Spacing = 14, Margin = new Thickness(Metrics.PageMargin, Metrics.PageTop, Metrics.PageMargin, 0) };
        header.Children.Add(top);
        header.Children.Add(tabs);
        Children.Add(header);
        // 140 to 260 wide, as much as the title and Random leave.
        CaptionArea.KeepClear(top);
        top.SizeChanged += (_, _) => search.Width = Math.Min(260, Math.Max(140, top.ActualWidth - title.ActualWidth - random.ActualWidth - 22));

        columns = new ExploreColumns(app, model) { Margin = new Thickness(0, 22, 0, 0) };
        SetRow(columns, 1);
        Children.Add(columns);
    }

    /// The whole page's width, and whether a card has taken part of it: the tabs are spaced for the room beside a card, card or no card, so opening
    /// one moves no tab, and the column of subjects gives way when the table would be too narrow.
    public void Beside(double page, bool cardOpen)
    {
        columns.SetPageWidth(page, cardOpen);
        tabs.Reserve = cardOpen || page <= 0 ? 0 : SidePanelWidth.CardPanel.Resolve(app.Defaults.CardPanelWidth ?? SidePanelWidth.CardPanel.Ideal, page) + 1;
    }

    public void Update()
    {
        search.Show(model.Search);
        tabs.Update();
        columns.Update();
        random.Update();
    }
}

/// What sits under the tabs: the column of subjects, when the category has one, and beside it the heading or chips, the filters and the
/// table. One tree for every category, so the table, the filters and the scroll are never rebuilt when the column comes or goes.
public sealed partial class ExploreColumns : Grid
{
    private readonly AppModel app;
    private readonly ExploreModel model;
    private readonly SubjectColumn subjects;
    private readonly Grid main = new();
    private readonly Grid bar = new() { Height = 28, Margin = new Thickness(ExploreLayout.Inset, 3, Metrics.PageMargin, 13) };
    private readonly ContentPresenter headingOrChips = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Center };
    private readonly TextBlock heading;
    private readonly TrackChips chips;
    private readonly StackPanel filters = new() { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 0, -FilterFace.QuietMargin, 0) };
    private readonly CompanyFilter companyFilter;
    private readonly FilterMenu format, difficulty, includes, statusMenu;
    private readonly ExploreHeader header;
    private readonly Grid tableHost = new();
    private readonly Grid listing = new();
    private readonly Grid tableArea = new();
    private readonly FrameworkElement emptyState;
    private readonly TextBlock emptyTitle, emptyLine;
    private readonly Border reviewNote;
    private double pageWidth;
    private bool cardOpen;
    private bool hasColumn;

    public ExploreColumns(AppModel app, ExploreModel model)
    {
        this.app = app;
        this.model = model;
        ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        subjects = new SubjectColumn(model);
        Children.Add(subjects);

        // The bar: one line, always as tall, so changing category moves no row.
        heading = Ui.Text("", 18, Palette.Label, FontWeights.SemiBold);
        heading.CharacterSpacing = Font.Tracking(-0.3, 18);
        heading.TextTrimming = TextTrimming.CharacterEllipsis;
        heading.VerticalAlignment = VerticalAlignment.Center;
        AutomationProperties.SetHeadingLevel(heading, AutomationHeadingLevel.Level2);
        chips = new TrackChips(model);
        companyFilter = new CompanyFilter(app, company => model.Company = company);
        format = new FilterMenu("Format", FillFormat, quiet: true, sizedFor: ["Any", "With AI"]);
        difficulty = new FilterMenu("Difficulty", FillDifficulty, quiet: true);
        includes = new FilterMenu("Includes", FillIncludes, quiet: true, sizedFor: ["Any", ExploreText.WithLessons]);
        statusMenu = new FilterMenu("Status", FillStatus, quiet: true);
        bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        bar.Children.Add(headingOrChips);
        Grid.SetColumn(filters, 1);
        bar.Children.Add(filters);

        header = new ExploreHeader(model);
        var headerRule = Hairline.Make();
        headerRule.Margin = new Thickness(ExploreLayout.Inset, 0, Metrics.PageMargin, 0);
        headerRule.VerticalAlignment = VerticalAlignment.Top;

        emptyTitle = Ui.Text("Nothing matches", 15, Palette.Label, FontWeights.SemiBold);
        emptyLine = Ui.Text("", 13, Palette.Label2);
        var clear = new OpenGrindButton(OpenGrindButton.Words("Clear filters", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small)
        {
            HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, 0),
        };
        clear.Click += (_, _) => model.ClearFilters();
        var emptyColumn = Ui.Column(10, emptyTitle, emptyLine, clear);
        emptyColumn.HorizontalAlignment = HorizontalAlignment.Center;
        emptyColumn.VerticalAlignment = VerticalAlignment.Center;
        emptyTitle.HorizontalAlignment = emptyLine.HorizontalAlignment = HorizontalAlignment.Center;
        emptyState = new Grid { Background = Palette.Panel, Children = { emptyColumn } };

        var reviewWords = Ui.Text("Nothing to review yet. Cards you mark come back here, with Didn't know first.", 14, Palette.Label2);
        reviewWords.TextWrapping = TextWrapping.Wrap;
        reviewWords.LineHeight = 14 * 1.19 + 3;
        reviewNote = new Border
        {
            Background = Palette.Panel, Padding = new Thickness(ExploreLayout.Inset + 10, 44, Metrics.PageMargin + 10, 44), Child = reviewWords, VerticalAlignment = VerticalAlignment.Stretch,
        };

        // The table is the controller's, which outlives this page.
        model.Table.View.VerticalAlignment = VerticalAlignment.Top;
        model.Table.AttachTo(tableHost);
        tableArea.Children.Add(tableHost);
        tableArea.Children.Add(emptyState);
        listing.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        listing.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        listing.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        listing.Children.Add(header);
        Grid.SetRow(headerRule, 1);
        listing.Children.Add(headerRule);
        Grid.SetRow(tableArea, 2);
        listing.Children.Add(tableArea);
        // Over the table rather than instead of it, so the table is the same one when a card is marked and Review fills up.
        Grid.SetRow(reviewNote, 1);
        Grid.SetRowSpan(reviewNote, 2);
        listing.Children.Add(reviewNote);

        main.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        main.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        main.Children.Add(bar);
        Grid.SetRow(listing, 1);
        main.Children.Add(listing);
        SetColumn(main, 1);
        Children.Add(main);

        tableArea.SizeChanged += (_, _) => FitTable();
        SizeChanged += (_, _) => Update();
    }

    /// The whole page's width, which the column of subjects is sized from.
    public void SetPageWidth(double width, bool open)
    {
        if (Math.Abs(width - pageWidth) < 0.5 && open == cardOpen) return;
        pageWidth = width;
        cardOpen = open;
        Update();
    }

    /// A whole number of rows, so nothing cuts one. What's left over is empty page at the foot.
    private void FitTable()
    {
        var room = tableArea.ActualHeight;
        model.Table.View.Height = model.Count == 0 ? room : ExploreLayout.TableHeight(room);
        model.Table.Realize();
    }

    private void FillFormat(MenuFlyout menu)
    {
        Add(menu, "Any", () => model.WithAIOnly = false);
        menu.Items.Add(new MenuFlyoutSeparator());
        Add(menu, "With AI", () => model.WithAIOnly = true);
    }

    private void FillDifficulty(MenuFlyout menu)
    {
        Add(menu, "Any", () => model.Level = null);
        menu.Items.Add(new MenuFlyoutSeparator());
        for (var level = 1; level <= 3; level++)
        {
            var chosen = level;
            Add(menu, ExploreText.LevelFilter(level), () => model.Level = chosen);
        }
    }

    private void FillIncludes(MenuFlyout menu)
    {
        Add(menu, "Any", () => model.WithLessonsOnly = false);
        menu.Items.Add(new MenuFlyoutSeparator());
        Add(menu, ExploreText.WithLessons, () => model.WithLessonsOnly = true);
    }

    private void FillStatus(MenuFlyout menu)
    {
        foreach (var status in ExploreText.StatusFilters(model.Kind))
        {
            var chosen = status;
            Add(menu, ExploreText.StatusFilter(status), () => model.Status = chosen);
            if (status is CatalogRepository.ExploreQuery.StatusType.Any) menu.Items.Add(new MenuFlyoutSeparator());
        }
    }

    private static void Add(MenuFlyout menu, string title, Action run)
    {
        var item = new MenuFlyoutItem { Text = title };
        item.Click += (_, _) => run();
        menu.Items.Add(item);
    }

    private string StatusTitle => model.Kind switch
    {
        ExploreLayout.KindType.Questions => "Status",
        ExploreLayout.KindType.Stories => "Story",
        _ => "Your mark",
    };

    public void Update()
    {
        var columnWidth = ExploreLayout.SubjectColumnWidth(Math.Max(0, pageWidth - 2 * Metrics.PageMargin), model.Kind);
        hasColumn = model.ShowsSubjectColumn && ExploreLayout.SubjectColumnFits(ActualWidth, columnWidth, cardOpen);
        subjects.Visibility = hasColumn ? Visibility.Visible : Visibility.Collapsed;
        subjects.Width = columnWidth;
        subjects.Margin = new Thickness(Metrics.PageMargin, 0, ExploreLayout.SubjectColumnGap - ExploreLayout.Inset, 0);
        main.Margin = new Thickness(hasColumn ? 0 : Metrics.PageMargin - ExploreLayout.Inset, 0, 0, 0);
        subjects.Update();

        if (model.UsesSubjectColumn)
        {
            heading.Text = model.Heading;
            headingOrChips.Content = heading;
        }
        else if (model.ShowsTrackChips)
        {
            headingOrChips.Content = chips;
            chips.Update();
        }
        else
        {
            headingOrChips.Content = null;
        }

        List<UIElement> offered = [companyFilter];
        companyFilter.Show(model.Company);
        if (model.HasFormatFilter)
        {
            format.Show(model.WithAIOnly ? "With AI" : "Any");
            offered.Add(format);
        }
        if (model.Kind != ExploreLayout.KindType.Stories)
        {
            difficulty.Show(model.Level is { } level ? ExploreText.LevelFilter(level) : "Any");
            offered.Add(difficulty);
        }
        if (model.OffersLessonFilter)
        {
            includes.Show(model.WithLessonsOnly ? ExploreText.WithLessons : "Any");
            offered.Add(includes);
        }
        statusMenu.Retitle(StatusTitle);
        statusMenu.Show(ExploreText.StatusFilter(model.Status));
        offered.Add(statusMenu);
        // Only a category with other filters changes the row: a filter taken out and put back loses the keyboard, which goes on to the table's titles.
        if (!filters.Children.SequenceEqual(offered))
        {
            filters.Children.Clear();
            foreach (var filter in offered) filters.Children.Add(filter);
        }

        header.Update();
        emptyState.Visibility = model.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        emptyTitle.Text = model.SearchMatchesElsewhere ? $"Nothing matches in {model.Heading}" : "Nothing matches";
        emptyLine.Text = model.SearchMatchesElsewhere ? "Other subjects have matches: the numbers beside them say how many."
            : ExploreModel.IsBlank(model.Search) ? "Try fewer filters." : "Try other words, or fewer filters.";
        reviewNote.Visibility = model.IsReviewUnused ? Visibility.Visible : Visibility.Collapsed;
        FitTable();
    }
}

/// The subjects of System Design or Fundamentals, one of them lit. Taller than a short window, so it scrolls, and the lit one is brought into sight.
public sealed partial class SubjectColumn : UserControl
{
    private readonly ExploreModel model;
    private readonly ScrollViewer scroller = new();
    private readonly StackPanel list = new() { Spacing = 2, Padding = new Thickness(0, 0, 0, 16) };
    private string drawn = "";
    private readonly Dictionary<string, SubjectRow> rows = [];

    public SubjectColumn(ExploreModel model)
    {
        this.model = model;
        scroller.VerticalScrollBarVisibility = ScrollBarVisibility.Hidden;
        scroller.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
        scroller.HorizontalScrollMode = ScrollMode.Disabled;
        scroller.IsTabStop = false;
        scroller.Content = list;
        Content = scroller;
        IsTabStop = false;
        VerticalAlignment = VerticalAlignment.Top;
        AutomationProperties.SetName(this, "Subjects");
    }

    public void Update()
    {
        if (!model.ShowsSubjectColumn) return;
        var signature = model.Category + "|" + string.Join(",", model.SubjectGroups.SelectMany(g => g.Subjects).Select(s => $"{s.Id}:{model.ShownCount(s)}")) + (model.Kind == ExploreLayout.KindType.Cards ? "|review" : "");
        if (signature != drawn)
        {
            drawn = signature;
            list.Children.Clear();
            rows.Clear();
            var padding = model.Kind == ExploreLayout.KindType.Cards ? 7 : 8;
            if (model.Kind == ExploreLayout.KindType.Cards) Row(ExploreModel.ReviewTrack, "Review", null, padding);
            foreach (var group in model.SubjectGroups)
            {
                if (group.Name is { } name)
                {
                    var label = Ui.Text(name, 10.5, Palette.Label3, mono: true);
                    label.CharacterSpacing = Font.Tracking(0.8, 10.5);
                    label.Margin = new Thickness(10, 14, 10, 5);
                    AutomationProperties.SetHeadingLevel(label, AutomationHeadingLevel.Level3);
                    list.Children.Add(label);
                }
                foreach (var subject in group.Subjects) Row(subject.Id, subject.Name, model.ShownCount(subject), padding);
            }
        }
        foreach (var (id, row) in rows) row.Selected = model.SelectedSubject == id;
        if (model.SelectedSubject is { } lit && rows.TryGetValue(lit, out var chosen)) DispatcherQueue.TryEnqueue(() => chosen.StartBringIntoView());
    }

    private void Row(string id, string name, int? count, double padding)
    {
        var row = new SubjectRow(name, count, model.SelectedSubject == id, padding, () => model.ChooseSubject(id));
        rows[id] = row;
        list.Children.Add(row);
    }
}

/// A subject's name wraps rather than being cut, as drawn: the column is narrow at a small window, and the names are how you move on.
public sealed partial class SubjectRow : PlainButton
{
    private readonly TextBlock words;
    private readonly Border face;
    private bool selected, hovering;

    public SubjectRow(string name, int? count, bool selected, double padding, Action action)
    {
        this.selected = selected;
        words = Ui.Text(name, 13.5, Palette.Label2, FontWeights.Medium);
        words.TextWrapping = TextWrapping.Wrap;
        words.MaxLines = 2;
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.Children.Add(words);
        if (count is { } n)
        {
            var number = Ui.Text(n.ToString("N0", System.Globalization.CultureInfo.InvariantCulture), 11.5, Palette.Label3, mono: true);
            number.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(number, 1);
            row.Children.Add(number);
        }
        face = new Border { CornerRadius = new CornerRadius(7), Padding = new Thickness(10, padding, 10, padding), Child = row };
        Content = face;
        Click += (_, _) => action();
        Hover.Track(this, (h, _) => { hovering = h; Paint(); });
        AutomationProperties.SetName(this, count is { } c ? $"{name}, {Format.Count(c, "question")}" : name);
        Paint();
    }

    public bool Selected
    {
        get => selected;
        set { selected = value; Paint(); }
    }

    private void Paint()
    {
        words.Foreground = selected ? Palette.AccentText : Palette.Label2;
        words.FontWeight = Typefaces.Weight(selected ? FontWeights.SemiBold : FontWeights.Medium);
        face.Background = selected ? Palette.AccentTint : hovering ? Palette.Raised : null;
    }
}

/// The categories that have questions, as plain tabs over a rule. They never scroll: the gaps close up before anything would have to.
public sealed partial class ExploreTabs : Grid
{
    private readonly ExploreModel model;
    private readonly SpreadRow row = new() { Widest = 28, Tightest = 10 };

    /// What a card would take from the row's width: none while one is open and has taken it already, else the card at the width it would open at,
    /// with its rule.
    public double Reserve
    {
        set
        {
            if (row.Reserve == value) return;
            row.Reserve = value;
            row.InvalidateArrange();
        }
    }
    private readonly Border underline = new() { Height = 2, CornerRadius = new CornerRadius(1), Background = Palette.AccentColor, VerticalAlignment = VerticalAlignment.Bottom, HorizontalAlignment = HorizontalAlignment.Left };
    private readonly Dictionary<string, UnderlineTabButton> buttons = [];
    private string drawn = "";
    private string? lit;
    private bool placed;
    private double lastX = -1, lastWidth = -1;

    public ExploreTabs(ExploreModel model)
    {
        this.model = model;
        var rule = Hairline.Make();
        rule.VerticalAlignment = VerticalAlignment.Bottom;
        Children.Add(rule);
        Children.Add(row);
        Children.Add(underline);
        // A change of width moves the lit tab under the line: it follows at once, with no spring.
        row.LayoutUpdated += (_, _) => { if (Moved()) Slide(animated: false); };
        AutomationProperties.SetName(this, "Category");
    }

    public void Update()
    {
        var signature = string.Join(",", model.Categories.Select(c => c.Id));
        if (signature != drawn)
        {
            drawn = signature;
            row.Children.Clear();
            buttons.Clear();
            foreach (var category in model.Categories)
            {
                var id = category.Id;
                var tab = new UnderlineTabButton(category.Name, category.Id == model.Category, () => model.Category = id, fontSize: 14, topPadding: 4);
                buttons[id] = tab;
                row.Children.Add(tab);
            }
        }
        // Only the line animates: the page below changes all at once, and a table must not be laid out on every frame of a slide.
        foreach (var (id, tab) in buttons) tab.Selected = id == model.Category;
        if (lit != model.Category) { lit = model.Category; Slide(animated: placed); }
    }

    private bool Moved()
    {
        if (lit is null || !buttons.TryGetValue(lit, out var tab) || tab.ActualWidth <= 0) return false;
        var x = tab.TransformToVisual(this).TransformPoint(new Point(0, 0)).X;
        return Math.Abs(x - lastX) > 0.5 || Math.Abs(tab.ActualWidth - lastWidth) > 0.5;
    }

    /// The accent line under the lit tab: it slides between tabs on a spring.
    private void Slide(bool animated)
    {
        if (lit is null || !buttons.TryGetValue(lit, out var tab) || tab.ActualWidth <= 0) return;
        var x = tab.TransformToVisual(this).TransformPoint(new Point(0, 0)).X;
        lastX = x;
        lastWidth = tab.ActualWidth;
        underline.Width = tab.ActualWidth;
        var target = new Vector3((float)x, 0, 0);
        if (animated) Motion.SpringTranslate(underline, target, 0.28, 0.1); else Motion.Place(underline, target);
        placed = true;
    }
}

/// A row of fixed items whose gaps go from `Widest` down to `Tightest` as the room runs out. It takes the whole width it is offered, so the
/// gaps are worked out from that and not from the row's own natural width.
public sealed partial class SpreadRow : Panel
{
    public double Widest { get; set; }
    public double Tightest { get; set; }
    /// Width the gaps are worked out without, though the row is drawn in it.
    public double Reserve { get; set; }

    public static double Gap(double widest, double tightest, double items, int count, double room) =>
        count > 1 ? Math.Min(widest, Math.Max(tightest, (room - items) / (count - 1))) : 0;

    protected override Size MeasureOverride(Size available)
    {
        double items = 0, height = 0;
        foreach (var child in Children)
        {
            child.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            items += child.DesiredSize.Width;
            height = Math.Max(height, child.DesiredSize.Height);
        }
        var natural = items + Widest * Math.Max(0, Children.Count - 1);
        return new Size(double.IsFinite(available.Width) ? available.Width : natural, height);
    }

    protected override Size ArrangeOverride(Size final)
    {
        var items = Children.Sum(c => c.DesiredSize.Width);
        var gap = Gap(Widest, Tightest, items, Children.Count, final.Width - Reserve);
        double x = 0;
        foreach (var child in Children)
        {
            child.Arrange(new Rect(x, 0, child.DesiredSize.Width, child.DesiredSize.Height));
            x += child.DesiredSize.Width + gap;
        }
        return final;
    }
}

/// A plain button that dims a little while it is pressed (SwiftUI's `HoverLift`: it also brightens by 3% under the pointer, which a flat
/// fill can't show here).
public static class HoverLift
{
    public static T Lift<T>(this T button) where T : Button
    {
        Hover.Track(button, (hovering, pressed) => button.Opacity = pressed && button.IsEnabled ? 0.7 : 1);
        return button;
    }
}

/// The category's tracks as chips: All, then each track with its count. A new category's row starts at All; the chosen chip is scrolled into
/// sight when the page comes up and when something other than a click here chooses it.
public sealed partial class TrackChips : Grid
{
    private const string AllID = "all";
    private readonly ExploreModel model;
    private readonly ScrollViewer scroll = new()
    {
        HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden, VerticalScrollBarVisibility = ScrollBarVisibility.Disabled, HorizontalScrollMode = ScrollMode.Auto,
        VerticalScrollMode = ScrollMode.Disabled, IsTabStop = false,
    };
    private readonly StackPanel row = new() { Orientation = Orientation.Horizontal, Spacing = 6, Padding = new Thickness(0, 1, 0, 1) };
    private readonly Dictionary<string, PlainButton> chips = [];
    private readonly Border leading, trailing;
    private readonly Rectangle fadeLeft = new() { Width = 28, HorizontalAlignment = HorizontalAlignment.Left, IsHitTestVisible = false };
    private readonly Rectangle fadeRight = new() { Width = 28, HorizontalAlignment = HorizontalAlignment.Right, IsHitTestVisible = false };
    private string drawn = "";
    private string? shownCategory;
    private string shownTrack = AllID;
    /// Set by a click on a chip: the chip clicked is in sight already, so nothing scrolls.
    private bool chosenHere;
    private const double ButtonLane = 24;

    public TrackChips(ExploreModel model)
    {
        this.model = model;
        HorizontalAlignment = HorizontalAlignment.Stretch;
        scroll.Content = row;
        Children.Add(scroll);
        Children.Add(fadeLeft);
        Children.Add(fadeRight);
        leading = More("chevron.left", -0.7, HorizontalAlignment.Left);
        trailing = More("chevron.right", 0.7, HorizontalAlignment.Right);
        Children.Add(leading);
        Children.Add(trailing);
        scroll.ViewChanged += (_, _) => Fit();
        scroll.SizeChanged += (_, _) => Fit();
        SizeChanged += (_, _) => Fit();
        Palette.Changed += Recolour;
        Recolour();
    }

    private void Recolour()
    {
        fadeLeft.Fill = Fade(true);
        fadeRight.Fill = Fade(false);
    }

    /// The panel's own colour fading out, so a chip cut by the edge doesn't end on a hard line.
    private static Brush Fade(bool fromLeft)
    {
        var solid = Palette.Panel.Color;
        var clear = Windows.UI.Color.FromArgb(0, solid.R, solid.G, solid.B);
        var brush = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 0) };
        brush.GradientStops.Add(new GradientStop { Color = fromLeft ? solid : clear, Offset = 0 });
        brush.GradientStops.Add(new GradientStop { Color = fromLeft ? clear : solid, Offset = 1 });
        return brush;
    }

    /// The arrow button for the edge with more beyond it: a mouse with no sideways scroll has no other way along the row.
    private Border More(string symbol, double share, HorizontalAlignment side)
    {
        var button = new PlainButton { HorizontalAlignment = HorizontalAlignment.Stretch };
        var face = new Border
        {
            Width = 22, Height = 22, CornerRadius = new CornerRadius(11), Background = Palette.Raised, BorderBrush = Palette.Line2, BorderThickness = new Thickness(1),
            Child = Ui.Image(symbol, 10, Palette.Label2),
        };
        button.Content = face;
        button.Click += (_, _) =>
        {
            var target = Math.Min(Math.Max(0, scroll.HorizontalOffset + scroll.ViewportWidth * share), Math.Max(0, scroll.ExtentWidth - scroll.ViewportWidth));
            scroll.ChangeView(target, null, null, false);
        };
        button.Lift();
        button.Help("Show more");
        AutomationProperties.SetName(button, "Show more");
        return new Border { Width = 22, Height = 22, HorizontalAlignment = side, VerticalAlignment = VerticalAlignment.Center, Child = button, Visibility = Visibility.Collapsed };
    }

    /// Whether the content reaches past each end of the part of it that is shown.
    private void Fit()
    {
        var (before, after) = ScrollOverflow.Reaches(scroll.HorizontalOffset, scroll.ViewportWidth, scroll.ExtentWidth);
        leading.Visibility = fadeLeft.Visibility = before ? Visibility.Visible : Visibility.Collapsed;
        trailing.Visibility = fadeRight.Visibility = after ? Visibility.Visible : Visibility.Collapsed;
        // The row stops short of a button rather than running under it, so a chip half hidden by the arrow is cut at the lane's edge.
        scroll.Margin = new Thickness(before ? ButtonLane : 0, 0, after ? ButtonLane : 0, 0);
        fadeLeft.Margin = new Thickness(ButtonLane, 0, 0, 0);
        fadeRight.Margin = new Thickness(0, 0, ButtonLane, 0);
    }

    public void Update()
    {
        var signature = model.Category + "|" + model.AllCount + "|" + string.Join(",", ExploreModel.TrackChips(model.Tracks, model.Track).Select(t => $"{t.Id}:{model.ShownCount(t)}"));
        var trackNow = model.Track ?? AllID;
        if (signature != drawn || trackNow != shownTrack)
        {
            drawn = signature;
            row.Children.Clear();
            chips.Clear();
            AddChip(null, "All", model.AllCount);
            foreach (var track in ExploreModel.TrackChips(model.Tracks, model.Track)) AddChip(track.Id, track.Name, model.ShownCount(track));
        }
        if (shownCategory != model.Category || shownTrack != trackNow)
        {
            var wasHere = chosenHere;
            chosenHere = false;
            shownCategory = model.Category;
            shownTrack = trackNow;
            if (!wasHere) Reveal(model.Track);
        }
    }

    /// Where the row goes when the track was chosen somewhere else: to its chip, or back to the start.
    private void Reveal(string? track)
    {
        var target = track ?? AllID;
        if (!chips.TryGetValue(target, out var chip)) return;
        DispatcherQueue.TryEnqueue(() => chip.StartBringIntoView(new BringIntoViewOptions { AnimationDesired = false, HorizontalAlignmentRatio = track is null ? 0 : 0.5, VerticalAlignmentRatio = 0.5 }));
    }

    private void AddChip(string? id, string name, int? count)
    {
        var on = model.Track == id;
        var chip = new PlainButton { Content = new PillChip(name, count, on), HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
        chip.Click += (_, _) =>
        {
            if (model.Track == id) return;
            chosenHere = true;
            model.Track = id;
        };
        Hover.Track(chip, (_, pressed) => chip.Opacity = pressed ? 0.7 : 1);
        AutomationProperties.SetName(chip, name);
        chips[id ?? AllID] = chip;
        row.Children.Add(chip);
    }
}

/// Whether content reaches past each end of the part of it that is shown.
public static class ScrollOverflow
{
    public static (bool Before, bool After) Reaches(double offset, double shown, double whole) => (offset > 0.5, offset + shown < whole - 0.5);
}

/// "Difficulty: Any ▾": a menu dressed as a filter chip, or as a plain label where a page keeps its filters quiet.
public sealed partial class FilterMenu : UserControl
{
    /// One choice of the menu: a checkmark while it is on.
    public sealed record Choice(string Title, bool IsOn, Action Action);

    private string title;
    private readonly Func<IReadOnlyList<Choice>>? choices;
    private readonly Action<MenuFlyout>? fill;
    private readonly bool showsTitle, quiet, marksChoice;
    private readonly IReadOnlyList<string> sizedFor;
    private readonly Grid faces = new();
    private readonly PlainButton button = new();
    private string value;

    /// `sizedFor`: every value the face can show. It is as wide as the widest, so a change of value moves nothing beside it. `showsTitle` is off
    /// where there is only room for the value; `quiet` draws a plain label; `marksChoice` is off for a menu that always holds a choice, such as
    /// an order.
    public FilterMenu(string title, string value, Func<IReadOnlyList<Choice>> choices, bool showsTitle = true, bool quiet = false, bool marksChoice = true,
        IReadOnlyList<string>? sizedFor = null) : this(title, value, choices, null, showsTitle, quiet, marksChoice, sizedFor) { }

    /// A menu whose items are made as it opens, by `fill`: radio groups, sections, anything a native menu holds (Swift's `items`). It starts on
    /// "Any"; `Show` gives it its value.
    public FilterMenu(string title, Action<MenuFlyout> fill, bool quiet = false, IReadOnlyList<string>? sizedFor = null)
        : this(title, "Any", null, fill, true, quiet, true, sizedFor) { }

    private FilterMenu(string title, string value, Func<IReadOnlyList<Choice>>? choices, Action<MenuFlyout>? fill, bool showsTitle, bool quiet, bool marksChoice,
        IReadOnlyList<string>? sizedFor)
    {
        this.title = title;
        this.value = value;
        this.choices = choices;
        this.showsTitle = showsTitle;
        this.quiet = quiet;
        this.marksChoice = marksChoice;
        this.sizedFor = sizedFor ?? [];
        this.fill = fill;
        button.Content = faces;
        button.HorizontalAlignment = HorizontalAlignment.Left;
        button.VerticalAlignment = VerticalAlignment.Center;
        button.Click += (_, _) => Open();
        Content = button;
        IsTabStop = false;
        Hover.Track(button, (hovering, _) => { hover = hovering; light(hover); });
        Show();
        TopRow.Register(button);
    }

    private bool hover;
    /// Colours the face on show for the pointer (`FilterFace.Hover`).
    private Action<bool> light = _ => { };

    /// The face's words: another value changes them in place.
    public string Value
    {
        get => value;
        set
        {
            if (this.value == value) return;
            this.value = value;
            Show();
        }
    }

    /// Another value, from the model.
    public void Show(string value) => Value = value;

    /// Another name for the filter (Status reads Story or Card in their categories).
    public void Retitle(string name)
    {
        if (title == name) return;
        title = name;
        Show();
    }

    private void Show()
    {
        faces.Children.Clear();
        foreach (var other in sizedFor.Where(v => v != value))
        {
            var hidden = Face(other).View;
            hidden.Opacity = 0;
            hidden.IsHitTestVisible = false;
            AutomationProperties.SetAccessibilityView(hidden, Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
            faces.Children.Add(hidden);
        }
        var shown = Face(value);
        light = shown.Hover;
        light(hover);
        faces.Children.Add(shown.View);
        ToolTipService.SetToolTip(button, quiet && value != "Any" ? $"{title}: {value}" : showsTitle ? null : title);
        AutomationProperties.SetName(button, $"{title}: {value}");
    }

    private FilterFace Face(string shown) => FilterFace.Make(showsTitle ? title : null, shown, marksChoice && shown != "Any", quiet ? title : null);

    private void Open()
    {
        var flyout = new MenuFlyout { Placement = Microsoft.UI.Xaml.Controls.Primitives.FlyoutPlacementMode.BottomEdgeAlignedLeft };
        if (fill is not null) fill(flyout);
        foreach (var choice in choices?.Invoke() ?? [])
        {
            var item = new ToggleMenuFlyoutItem { Text = choice.Title, IsChecked = choice.IsOn };
            item.Click += (_, _) => choice.Action();
            flyout.Items.Add(item);
        }
        flyout.ShowAt(button);
    }
}

/// The face of a filter: boxed with its chevron, or a plain label. `Hover` colours it for the pointer. The pointer never makes a face anew: a
/// press can be the first a filter hears of it, and a press on an element that has just been taken out reaches nothing.
public sealed record FilterFace(FrameworkElement View, Action<bool> Hover)
{
    /// Around a quiet label: room for the pointer, with the label's own place unchanged.
    public const double QuietMargin = 6;

    /// `quiet` is the filter's name, on a face drawn as a plain label: the name alone until something is chosen, then the value alone in the
    /// accent.
    public static FilterFace Make(string? title, string value, bool active, string? quiet)
    {
        if (quiet is not null)
        {
            var color = active ? Palette.AccentText : Palette.Label2;
            var words = Ui.Text(active ? value : quiet, 13, color, FontWeights.Medium);
            words.MaxWidth = 140;
            words.MaxLines = 1;
            words.TextTrimming = TextTrimming.CharacterEllipsis;
            words.VerticalAlignment = VerticalAlignment.Center;
            var chevron = Ui.Image("chevron.down", 9, color);
            chevron.FontWeight = FontWeights.SemiBold;
            // The chevron sits at the end of the face, which is as wide as the widest value the menu can show: a menu that holds a longer value
            // than its name (Includes) keeps the gap, as the Mac's does, and is a separate control beside Status.
            var inner = new Grid { ColumnSpacing = 5 };
            inner.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            inner.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            inner.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Grid.SetColumn(chevron, 2);
            inner.Children.Add(words);
            inner.Children.Add(chevron);
            return new FilterFace(
                new Border { Height = 24, Padding = new Thickness(QuietMargin, 0, QuietMargin, 0), Background = Palette.Faded(Palette.Panel, 0.0001), Child = inner },
                hovering => words.Foreground = chevron.Foreground = active ? Palette.AccentText : hovering ? Palette.Label : Palette.Label2);
        }
        var block = new TextBlock { MaxLines = 1, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center };
        Font.Ui(block, 12.5, FontWeights.Medium);
        if (title is not null) block.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = title + ": ", Foreground = Palette.Label2 });
        block.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = value, Foreground = active ? Palette.AccentText : Palette.Label });
        var down = Ui.Image("chevron.down", 9, Palette.Label3);
        down.FontWeight = FontWeights.Bold;
        var face = new Border
        {
            Height = Metrics.FilterHeight, Padding = new Thickness(11, 0, 11, 0), CornerRadius = new CornerRadius(8),
            Background = active ? Palette.AccentTint : Palette.Raised, Child = Ui.Row(6, block, down),
        };
        if (!active)
        {
            face.BorderBrush = Palette.Line2;
            face.BorderThickness = new Thickness(1);
        }
        return new FilterFace(face, hovering => face.Background = active ? Palette.AccentTint : hovering ? Palette.Raised2 : Palette.Raised);
    }
}

/// Company: a popover that searches every company by name or alias as you type.
public sealed partial class CompanyFilter : PlainButton
{
    private readonly AppModel app;
    private readonly Action<CatalogRepository.CompanyRow?> choose;
    private readonly Grid face = new();
    private string value = "Any";
    private bool hovering;
    private Action<bool> light = _ => { };
    private readonly Flyout flyout = new() { Placement = FlyoutPlacementMode.BottomEdgeAlignedRight };
    private readonly PromptedField field = new("Search companies", "Search companies", well: false);
    private readonly StackPanel list = new() { Spacing = 1, Padding = new Thickness(5) };
    private CatalogRepository.CompanyRow? selection;
    private List<CatalogRepository.CompanyRow> matches = [];

    public CompanyFilter(AppModel app, Action<CatalogRepository.CompanyRow?> choose)
    {
        this.app = app;
        this.choose = choose;
        Content = face;
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;
        Hover.Track(this, (hovering, _) => { this.hovering = hovering; light(hovering); });
        Paint();

        var presenter = new Style(typeof(FlyoutPresenter));
        presenter.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(0)));
        presenter.Setters.Add(new Setter(Control.BackgroundProperty, Palette.Menu));
        presenter.Setters.Add(new Setter(Control.BorderBrushProperty, Palette.Line2));
        presenter.Setters.Add(new Setter(Control.BorderThicknessProperty, new Thickness(1)));
        presenter.Setters.Add(new Setter(Control.CornerRadiusProperty, new CornerRadius(10)));
        flyout.FlyoutPresenterStyle = presenter;

        field.Box.FontSize = 13;
        field.Box.KeyDown += (_, e) =>
        {
            if (e.Key == VirtualKey.Enter && matches.Count > 0) { Pick(matches[0]); e.Handled = true; }
        };
        field.Box.TextChanged += (_, _) => Read();
        var glass = Ui.Image("magnifyingglass", 12.5, Palette.Label3);
        var search = new Grid { ColumnSpacing = 8, Height = 38, Padding = new Thickness(12, 0, 12, 0) };
        search.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        search.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(field, 1);
        search.Children.Add(glass);
        search.Children.Add(field);
        var scroller = new ScrollViewer { Height = 280, Content = list, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, IsTabStop = false };
        var column = new StackPanel { Width = 260 };
        column.Children.Add(search);
        column.Children.Add(Hairline.Make());
        column.Children.Add(scroller);
        flyout.Content = column;
        flyout.Opened += (_, _) =>
        {
            field.Box.Focus(FocusState.Programmatic);
            Read();
        };
        flyout.Closed += (_, _) => field.Box.Text = "";
        Click += (_, _) => flyout.ShowAt(this);
    }

    private void Paint()
    {
        face.Children.Clear();
        var shown = FilterFace.Make(null, value, value != "Any", "Company");
        light = shown.Hover;
        light(hovering);
        face.Children.Add(shown.View);
    }

    public void Show(CatalogRepository.CompanyRow? company)
    {
        selection = company;
        value = company?.Name ?? "Any";
        Paint();
        this.Help(company is null ? "" : $"Company: {company.Name}");
        AutomationProperties.SetName(this, $"Company: {company?.Name ?? "Any"}");
    }

    /// Read once per keystroke, not on every draw.
    private void Read()
    {
        matches = app.Repo?.ClosestCompanies(field.Box.Text, 60) ?? [];
        list.Children.Clear();
        if (selection is not null) list.Children.Add(Row("Any company", false, () => Pick(null)));
        foreach (var company in matches) list.Children.Add(Row(company.Name, company.Id == selection?.Id, () => Pick(company)));
        if (matches.Count == 0)
        {
            var none = Ui.Text("No company by that name", 12.5, Palette.Label3);
            none.Margin = new Thickness(12);
            list.Children.Add(none);
        }
    }

    private void Pick(CatalogRepository.CompanyRow? company)
    {
        flyout.Hide();
        choose(company);
    }

    private static PlainButton Row(string title, bool selected, Action action)
    {
        var words = Ui.Text(title, 13, Palette.Label);
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        words.VerticalAlignment = VerticalAlignment.Center;
        var grid = new Grid { Height = 28, Padding = new Thickness(8, 0, 8, 0), CornerRadius = new CornerRadius(6), Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.Children.Add(words);
        if (selected)
        {
            var tick = Ui.Image("checkmark", 11, Palette.AccentText);
            tick.FontWeight = FontWeights.SemiBold;
            Grid.SetColumn(tick, 1);
            grid.Children.Add(tick);
        }
        var button = new PlainButton { Content = grid };
        button.Click += (_, _) => action();
        button.Help(title);
        Hover.Track(button, (hovering, pressed) => grid.Background = hovering || pressed ? Palette.AccentTint : new SolidColorBrush(Microsoft.UI.Colors.Transparent));
        return button;
    }
}

/// The column titles above the table, at the table's own column positions. Click one to sort.
public sealed partial class ExploreHeader : Canvas
{
    /// To its rule.
    private const double HeightOfTitles = 25;
    private readonly ExploreModel model;
    private string drawn = "";

    public ExploreHeader(ExploreModel model)
    {
        this.model = model;
        Height = HeightOfTitles;
    }

    public void Update()
    {
        var grid = new ExploreGrid(model.TableWidth, model.Kind, model.MixesSubjects, ExploreLayout.WideOf(model.Category));
        var signature = $"{model.TableWidth:F0}|{model.Kind}|{model.MixesSubjects}|{model.Category}|{model.Column}|{model.Reversed}|{model.ColumnChosen}|{model.IsReview}|{model.OrderNote}|{model.SortsByHiddenColumn}";
        if (signature == drawn) return;
        drawn = signature;
        Children.Clear();
        if (model.TableWidth <= 0) return;
        // Questions side by side each have their titles. Only the first says what order the list is in, and only it is read out.
        Titles(grid.Cell, model.OrderNote);
    }

    private void Titles(ExploreLayout layout, string? note)
    {
        if (model.IsReview) Label("Question", layout.Title); else Title("Question", ExploreModel.ColumnType.Title, layout.Title, note);
        switch (layout.Kind)
        {
            case ExploreLayout.KindType.Questions:
                Title("Difficulty", ExploreModel.ColumnType.Level, layout.Level);
                if (layout.ShowsCompanies) Label("Companies", layout.Companies);
                if (layout.ShowsLastAsked) Title("Last asked", ExploreModel.ColumnType.LastAsked, layout.LastAsked);
                break;
            case ExploreLayout.KindType.Stories:
                if (layout.ShowsTopic) Label("Topic", layout.Topic);
                Label("Your story", layout.Progress);
                break;
            default:
                if (layout.ShowsSubject) Label("Subject", layout.Subject);
                break;
        }
        if (layout.Kind != ExploreLayout.KindType.Stories && layout.Shows(ExploreLayout.Extra.Topic)) Label("Topic", layout.Lead);
        if (layout.Shows(ExploreLayout.Extra.Asked)) Label("Asked · 12 months", layout.Asked);
        if (layout.Shows(ExploreLayout.Extra.Trend)) Label("By month", layout.Trend);
        if (layout.Kind == ExploreLayout.KindType.Cards)
        {
            if (model.IsReview) Label("Difficulty", layout.Level); else Title("Difficulty", ExploreModel.ColumnType.Level, layout.Level);
            Label("Your mark", layout.Progress);
        }
    }

    private void Label(string text, Span span)
    {
        var block = Ui.Text(text, 12.5, Palette.Label3);
        block.TextTrimming = TextTrimming.CharacterEllipsis;
        block.Width = Math.Max(0, span.Width);
        SetLeft(block, span.Lower);
        Children.Add(block);
    }

    /// A title you can click to sort by. `note` names the order the list is in, beside the title but not part of its name. An order by a column
    /// the table is too narrow to show is named there too, and clicking the note puts the list's own order back.
    private void Title(string text, ExploreModel.ColumnType column, Span span, string? note = null)
    {
        var arrow = model.Arrow(column);
        Brush color = arrow is null ? Palette.Label3 : Palette.Label;
        var words = Ui.Row(3, Ui.Text(text, 12.5, color));
        if (arrow is not null) words.Children.Add(Ui.Text(arrow, 10, color, FontWeights.SemiBold));
        foreach (var child in words.Children.OfType<FrameworkElement>()) child.VerticalAlignment = VerticalAlignment.Top;
        var button = new PlainButton { Content = words, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
        button.Click += (_, _) => model.Sort(column);
        button.Lift();
        button.Help(model.SortHelp(column, text.ToLowerInvariant()));
        AutomationProperties.SetName(button, $"Sort by {text.ToLowerInvariant()}{(arrow is null ? "" : arrow == "↓" ? ", descending" : ", ascending")}");
        var row = Ui.Row(6, button);
        if (note is not null) row.Children.Add(OrderNote(note));
        row.Width = Math.Max(0, span.Width);
        SetLeft(row, span.Lower);
        Children.Add(row);
    }

    private UIElement OrderNote(string note)
    {
        var words = Ui.Text(note, 12.5, Palette.Faded(Palette.Label3, 0.75));
        words.VerticalAlignment = VerticalAlignment.Top;
        if (!model.SortsByHiddenColumn) return words;
        var x = Ui.Image("xmark", 8.5, Palette.Label3);
        x.FontWeight = FontWeights.Bold;
        var row = Ui.Row(4, words, x);
        var button = new PlainButton { Content = row, VerticalAlignment = VerticalAlignment.Top };
        button.Click += (_, _) => model.UseDefaultOrder();
        button.Lift();
        button.Help("Put the list back in its own order");
        AutomationProperties.SetName(button, $"Sorted {note}. Put the list back in its own order");
        return button;
    }
}

/// The search field: Ctrl+F focuses it, Escape clears it.
public sealed partial class SearchWell : Grid
{
    private readonly AppModel app;
    private readonly PromptedField field;
    private readonly Border ring;
    private readonly PlainButton clear;
    private bool showing;

    public SearchWell(AppModel app, string text, Action<string> changed, string prompt = "Search questions", string helpText = "Search this category (Ctrl+F)")
    {
        this.app = app;
        field = new PromptedField(prompt, prompt, well: false);
        field.Box.FontSize = 13;
        field.Box.FontFamily = Typefaces.Ui(13);
        field.Box.Text = text;
        var xmark = Ui.Image("xmark.circle.fill", 13, Palette.Label3);
        clear = new PlainButton { Content = xmark, Visibility = text.Length > 0 ? Visibility.Visible : Visibility.Collapsed, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Right };
        clear.Help("Clear the search");
        clear.Click += (_, _) => { field.Box.Text = ""; };
        var inner = new Grid { ColumnSpacing = 8, Padding = new Thickness(13, 0, 8, 0), Height = 34 };
        inner.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        inner.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        field.VerticalAlignment = VerticalAlignment.Center;
        SetColumn(clear, 1);
        inner.Children.Add(field);
        inner.Children.Add(clear);
        var shape = new CornerRadius(8);
        ring = new Border { CornerRadius = shape, BorderBrush = Palette.AccentColor, BorderThickness = new Thickness(1.5), Opacity = 0, IsHitTestVisible = false };
        Children.Add(new Border { CornerRadius = shape, Background = Palette.Raised, Child = inner });
        Children.Add(ring);
        this.Help(helpText);
        field.Box.TextChanged += (_, _) =>
        {
            clear.Visibility = field.Box.Text.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
            if (!showing) changed(field.Box.Text);
        };
        field.Box.GotFocus += (_, _) => ring.Opacity = 1;
        field.Box.LostFocus += (_, _) => ring.Opacity = 0;
        // Escape clears the search and gives the keyboard back to the page.
        field.Box.KeyDown += (_, e) =>
        {
            if (e.Key != VirtualKey.Escape) return;
            field.Box.Text = "";
            e.Handled = true;
        };
        Motion.Ease(ring, TimeSpan.FromMilliseconds(150));
        Loaded += (_, _) => TakeAskedFocus();
        app.PropertyChanged += Asked;
        Unloaded += (_, _) => app.PropertyChanged -= Asked;
        AutomationProperties.SetName(field.Box, prompt);
        TopRow.Register(field.Box);
        TopRow.Register(clear);
    }

    private void Asked(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppModel.SearchFocusPending)) TakeAskedFocus();
    }

    /// What the field holds; setting it doesn't tell the page again.
    public string Text
    {
        get => this.field.Box.Text;
        set => Show(value);
    }

    /// Takes the keyboard now, as Ctrl+F on the page does.
    public void TakeFocus() => field.Box.Focus(FocusState.Programmatic);

    /// What the model holds, put in the field without telling the model again.
    public void Show(string text)
    {
        if (field.Box.Text == text) return;
        showing = true;
        field.Box.Text = text;
        showing = false;
    }

    /// Ctrl+F on another page brings Explore up with a new field; one already on screen gets the request where it is. A field arriving with its
    /// page can't hold the focus at first, so the request stays until the field has held it.
    private async void TakeAskedFocus()
    {
        if (!app.SearchFocusPending) return;
        for (var i = 0; i < 20; i++)
        {
            if (field.Box.FocusState == FocusState.Unfocused) field.Box.Focus(FocusState.Programmatic);
            await Task.Delay(50);
            if (field.Box.FocusState != FocusState.Unfocused && i >= 1) break;
        }
        app.SearchFocusPending = false;
    }
}

/// Random: start a session on a question picked at random from the list on screen.
public sealed partial class RandomMenu : Grid
{
    private readonly AppModel app;
    private readonly ExploreModel model;
    private readonly Dropdown dropdown;
    private readonly IconFace face = new("shuffle", size: 34, iconSize: 15);

    public RandomMenu(AppModel app, ExploreModel model)
    {
        this.app = app;
        this.model = model;
        // The same control in every category, so the header doesn't change as you move between them.
        dropdown = new Dropdown("Random from the list below", face, Items, Choose);
        Hover.Track(dropdown, (hovering, _) => face.Lit = hovering && dropdown.IsEnabled);
        Children.Add(dropdown);
        this.Help("Random question");
        VerticalAlignment = VerticalAlignment.Center;
    }

    public void Update()
    {
        dropdown.IsEnabled = model.Count > 0;
        face.Opacity = model.Count > 0 ? 1 : 0.45;
    }

    private void Choose(object? id)
    {
        if (model.Kind == ExploreLayout.KindType.Questions)
        {
            var kind = id switch { "learn" => SessionKind.Learn, "practice" => SessionKind.Practice, _ => SessionKind.Interview };
            app.StartRandom(kind, model.ListedEntries());
        }
        else
        {
            app.OpenRandomListed(model.ListedIDs(), model.CategoryName);
        }
    }

    private static string Noun(SessionKind kind) => kind switch
    {
        SessionKind.Interview => "an interview",
        SessionKind.Practice => "a practice",
        SessionKind.Learn => "a lesson",
        _ => "help",
    };

    private static string Title(SessionKind kind) => kind switch
    {
        SessionKind.Learn => "Learn",
        SessionKind.Interview => "Interview",
        SessionKind.Practice => "Practice",
        _ => "Help",
    };

    private static string Symbol(SessionKind kind) => kind switch
    {
        SessionKind.Learn => "graduationcap",
        SessionKind.Interview => "person.wave.2",
        SessionKind.Practice => "pencil.and.scribble",
        _ => "sparkles",
    };

    /// A room no listed question has is shown and can't be chosen, with the reason.
    private List<DropdownItem> Items()
    {
        if (model.Kind != ExploreLayout.KindType.Questions)
        {
            return [new DropdownItem("open", ExploreText.OpenOneAtRandom(model.Kind), Subtitle: "Picked at random from the list below", SystemImage: "arrow.up.forward.square")];
        }
        (SessionKind Kind, string Id, string Subtitle)[] rooms =
        [
            (SessionKind.Practice, "practice", "Leans to ones you tried and didn't solve alone"),
            (SessionKind.Learn, "learn", "Leans to ones you haven't started"),
            (SessionKind.Interview, "interview", "Its name stays hidden until the report"),
        ];
        return [.. rooms.Select(r =>
        {
            var has = model.ListedModes.Contains(r.Kind);
            return new DropdownItem(r.Id, Title(r.Kind), IsEnabled: has, Subtitle: has ? r.Subtitle : $"None of these has {Noun(r.Kind)} yet", SystemImage: Symbol(r.Kind));
        })];
    }
}
