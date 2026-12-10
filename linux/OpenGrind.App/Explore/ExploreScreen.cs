using System.ComponentModel;
using System.Globalization;
using System.Numerics;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Explore: one library, a tab for each category. System Design and Fundamentals are read a subject at a time from a column beside the
/// table; the other categories narrow by chips. Filters and a search do the rest.
public sealed class ExploreScreen : UserControl
{
    private readonly AppModel app;
    private readonly ExploreModel model;
    private readonly Grid host = new();
    private ExploreLibrary? library;
    private CardPanelSplit? cards;
    private bool pending;

    public ExploreScreen(AppModel app)
    {
        this.app = app;
        model = app.ExploreScreenModel();
        Focusable = false;
        Content = host;

        AttachedToVisualTree += (_, _) =>
        {
            model.Updated -= OnUpdated;
            model.Updated += OnUpdated;
            app.PropertyChanged -= AppChanged;
            app.PropertyChanged += AppChanged;
            model.RefreshIfNeeded();
            Build();
        };
        DetachedFromVisualTree += (_, _) =>
        {
            model.Updated -= OnUpdated;
            app.PropertyChanged -= AppChanged;
        };
        if (model.IsReview) model.Reload(resetScroll: true);
        model.RefreshIfNeeded();
        Build();
    }

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.CatalogRevision) or nameof(AppModel.Marks) or nameof(AppModel.Progress))
            model.RefreshIfNeeded();
    }

    private void OnUpdated()
    {
        if (pending) return;
        pending = true;
        Dispatcher.UIThread.Post(() =>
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
            host.Children.Clear();
            host.Children.Add(column);
            return;
        }
        if (library is null)
        {
            library = new ExploreLibrary(app, model);
            cards = new CardPanelSplit(app, library, ruleAboveCard: false, eyebrow: CardEyebrow.Subject, cardSet: model.CardSet, changed: model.PanelMoved);
            cards.Beside += () => library?.Beside(cards.PageWidth, app.OpenCardID is not null);
            host.Children.Clear();
            host.Children.Add(cards);
        }
        library.Update();
    }
}

/// The page: the title, the search and Random, the tabs, and under them the columns.
public sealed class ExploreLibrary : Grid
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
        RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));

        var title = new ScreenTitle("Explore") { VerticalAlignment = VerticalAlignment.Center };
        search = new SearchWell(app, model.Search, text => { if (model.Search != text) model.Search = text; })
        {
            Width = 260,
            HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(16, 0, 6, 0),
        };
        random = new RandomMenu(app, model);
        var top = new Grid();
        top.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        top.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        top.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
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

        CaptionArea.KeepClear(top);
        top.SizeChanged += (_, _) =>
        {
            if (top.Bounds.Width > 0)
                search.Width = Math.Min(260, Math.Max(140, top.Bounds.Width - title.Bounds.Width - random.Bounds.Width - 22));
        };

        columns = new ExploreColumns(app, model) { Margin = new Thickness(0, 22, 0, 0) };
        SetRow(columns, 1);
        Children.Add(columns);
    }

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

/// What sits under the tabs: the column of subjects (when the category has one), heading or track chips, filters, header, and virtualized table.
public sealed class ExploreColumns : Grid
{
    private readonly AppModel app;
    private readonly ExploreModel model;
    private readonly SubjectColumn subjects;
    private readonly Grid main = new();
    private readonly Grid bar = new() { Height = 28, Margin = new Thickness(ExploreLayout.Inset, 3, Metrics.PageMargin, 13) };
    private readonly ContentControl headingOrChips = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Center };
    private readonly TextBlock heading;
    private readonly TrackChips chips;
    private readonly StackPanel filters = new() { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 0, -FilterFace.QuietMargin, 0) };
    private readonly CompanyFilter companyFilter;
    private readonly FilterMenu format, difficulty, includes, statusMenu;
    private readonly ExploreHeader header;
    private readonly Grid tableHost = new();
    private readonly Grid listing = new();
    private readonly Grid tableArea = new();
    private readonly Control emptyState;
    private readonly TextBlock emptyTitle, emptyLine;
    private readonly Border reviewNote;
    private double pageWidth;
    private bool cardOpen;
    private bool hasColumn;

    public ExploreColumns(AppModel app, ExploreModel model)
    {
        this.app = app;
        this.model = model;
        ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));

        subjects = new SubjectColumn(model);
        Children.Add(subjects);

        heading = Ui.Text("", 18, Palette.Label, FontWeight.SemiBold);
        heading.LetterSpacing = Font.Tracking(-0.3, 18);
        heading.TextTrimming = TextTrimming.CharacterEllipsis;
        heading.VerticalAlignment = VerticalAlignment.Center;

        chips = new TrackChips(model);
        companyFilter = new CompanyFilter(app, company => model.Company = company);
        format = new FilterMenu("Format", FillFormat, quiet: true, sizedFor: ["Any", "With AI"]);
        difficulty = new FilterMenu("Difficulty", FillDifficulty, quiet: true);
        includes = new FilterMenu("Includes", FillIncludes, quiet: true, sizedFor: ["Any", ExploreText.WithLessons]);
        statusMenu = new FilterMenu("Status", FillStatus, quiet: true);

        bar.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        bar.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        bar.Children.Add(headingOrChips);
        Grid.SetColumn(filters, 1);
        bar.Children.Add(filters);

        header = new ExploreHeader(model);
        var headerRule = Hairline.Make();
        headerRule.Margin = new Thickness(ExploreLayout.Inset, 0, Metrics.PageMargin, 0);
        headerRule.VerticalAlignment = VerticalAlignment.Top;

        emptyTitle = Ui.Text("Nothing matches", 15, Palette.Label, FontWeight.SemiBold);
        emptyLine = Ui.Text("", 13, Palette.Label2);
        var clear = new OpenGrindButton(OpenGrindButton.Words("Clear filters", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small)
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 4, 0, 0),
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
            Background = Palette.Panel,
            Padding = new Thickness(ExploreLayout.Inset + 10, 44, Metrics.PageMargin + 10, 44),
            Child = reviewWords,
            VerticalAlignment = VerticalAlignment.Stretch,
        };

        model.Table.View.VerticalAlignment = VerticalAlignment.Top;
        model.Table.AttachTo(tableHost);
        tableArea.Children.Add(tableHost);
        tableArea.Children.Add(emptyState);

        listing.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        listing.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        listing.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        listing.Children.Add(header);
        Grid.SetRow(headerRule, 1);
        listing.Children.Add(headerRule);
        Grid.SetRow(tableArea, 2);
        listing.Children.Add(tableArea);
        Grid.SetRow(reviewNote, 1);
        Grid.SetRowSpan(reviewNote, 2);
        listing.Children.Add(reviewNote);

        main.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        main.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        main.Children.Add(bar);
        Grid.SetRow(listing, 1);
        main.Children.Add(listing);
        SetColumn(main, 1);
        Children.Add(main);

        tableArea.SizeChanged += (_, _) => FitTable();
        SizeChanged += (_, _) => Update();
    }

    public void SetPageWidth(double width, bool open)
    {
        if (Math.Abs(width - pageWidth) < 0.5 && open == cardOpen) return;
        pageWidth = width;
        cardOpen = open;
        Update();
    }

    private void FitTable()
    {
        var room = tableArea.Bounds.Height;
        if (room <= 0) return;
        model.Table.View.Height = model.Count == 0 ? room : ExploreLayout.TableHeight(room);
        model.Table.Realize();
    }

    private void FillFormat(MenuFlyout menu)
    {
        Add(menu, "Any", () => model.WithAIOnly = false);
        menu.Items.Add(new Separator());
        Add(menu, "With AI", () => model.WithAIOnly = true);
    }

    private void FillDifficulty(MenuFlyout menu)
    {
        Add(menu, "Any", () => model.Level = null);
        menu.Items.Add(new Separator());
        for (var level = 1; level <= 3; level++)
        {
            var chosen = level;
            Add(menu, ExploreText.LevelFilter(level), () => model.Level = chosen);
        }
    }

    private void FillIncludes(MenuFlyout menu)
    {
        Add(menu, "Any", () => model.WithLessonsOnly = false);
        menu.Items.Add(new Separator());
        Add(menu, ExploreText.WithLessons, () => model.WithLessonsOnly = true);
    }

    private void FillStatus(MenuFlyout menu)
    {
        foreach (var status in ExploreText.StatusFilters(model.Kind))
        {
            var chosen = status;
            Add(menu, ExploreText.StatusFilter(status), () => model.Status = chosen);
            if (status is CatalogRepository.ExploreQuery.StatusType.Any) menu.Items.Add(new Separator());
        }
    }

    private static void Add(MenuFlyout menu, string title, Action run)
    {
        var item = new MenuItem { Header = title };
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
        var effectivePageWidth = pageWidth > 0 ? pageWidth : Bounds.Width;
        var columnWidth = ExploreLayout.SubjectColumnWidth(Math.Max(0, effectivePageWidth - 2 * Metrics.PageMargin), model.Kind);
        hasColumn = model.ShowsSubjectColumn && ExploreLayout.SubjectColumnFits(Bounds.Width > 0 ? Bounds.Width : effectivePageWidth, columnWidth, cardOpen);
        subjects.IsVisible = hasColumn;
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

        filters.Children.Clear();
        companyFilter.Show(model.Company);
        filters.Children.Add(companyFilter);
        if (model.HasFormatFilter)
        {
            format.Show(model.WithAIOnly ? "With AI" : "Any");
            filters.Children.Add(format);
        }
        if (model.Kind != ExploreLayout.KindType.Stories)
        {
            difficulty.Show(model.Level is { } level ? ExploreText.LevelFilter(level) : "Any");
            filters.Children.Add(difficulty);
        }
        if (model.OffersLessonFilter)
        {
            includes.Show(model.WithLessonsOnly ? ExploreText.WithLessons : "Any");
            filters.Children.Add(includes);
        }
        statusMenu.Retitle(StatusTitle);
        statusMenu.Show(ExploreText.StatusFilter(model.Status));
        filters.Children.Add(statusMenu);

        header.Update();
        emptyState.IsVisible = model.Count == 0;
        emptyTitle.Text = model.SearchMatchesElsewhere ? $"Nothing matches in {model.Heading}" : "Nothing matches";
        emptyLine.Text = model.SearchMatchesElsewhere
            ? "Other subjects have matches: the numbers beside them say how many."
            : ExploreModel.IsBlank(model.Search) ? "Try fewer filters." : "Try other words, or fewer filters.";
        reviewNote.IsVisible = model.IsReviewUnused;
        FitTable();
    }
}

/// The subjects of System Design or Fundamentals, one of them lit.
public sealed class SubjectColumn : UserControl
{
    private readonly ExploreModel model;
    private readonly ScrollViewer scroller = new();
    private readonly StackPanel list = new() { Spacing = 2, Margin = new Thickness(0, 0, 0, 16) };
    private string drawn = "";
    private readonly Dictionary<string, SubjectRow> rows = [];

    public SubjectColumn(ExploreModel model)
    {
        this.model = model;
        scroller.VerticalScrollBarVisibility = ScrollBarVisibility.Hidden;
        scroller.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
        scroller.Content = list;
        Content = scroller;
        Focusable = false;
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
                    label.LetterSpacing = Font.Tracking(0.8, 10.5);
                    label.Margin = new Thickness(10, 14, 10, 5);
                    list.Children.Add(label);
                }
                foreach (var subject in group.Subjects) Row(subject.Id, subject.Name, model.ShownCount(subject), padding);
            }
        }
        foreach (var (id, row) in rows) row.Selected = model.SelectedSubject == id;
        if (model.SelectedSubject is { } lit && rows.TryGetValue(lit, out var chosen))
            Dispatcher.UIThread.Post(() => chosen.BringIntoView());
    }

    private void Row(string id, string name, int? count, double padding)
    {
        var row = new SubjectRow(name, count, model.SelectedSubject == id, padding, () => model.ChooseSubject(id));
        rows[id] = row;
        list.Children.Add(row);
    }
}

public sealed class SubjectRow : PlainButton
{
    private readonly TextBlock words;
    private readonly Border face;
    private bool selected, hovering;

    public SubjectRow(string name, int? count, bool selected, double padding, Action action)
    {
        this.selected = selected;
        words = Ui.Text(name, 13.5, Palette.Label2, FontWeight.Medium);
        words.TextWrapping = TextWrapping.Wrap;
        words.MaxLines = 2;
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.Children.Add(words);
        if (count is { } n)
        {
            var number = Ui.Text(n.ToString("N0", CultureInfo.InvariantCulture), 11.5, Palette.Label3, mono: true);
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
        words.FontWeight = Typefaces.Weight(selected ? FontWeight.SemiBold : FontWeight.Medium);
        face.Background = selected ? Palette.AccentTint : hovering ? Palette.Raised : null;
    }
}

/// The categories that have questions, as plain tabs over a rule with a sliding accent underline.
public sealed class ExploreTabs : Grid
{
    private readonly ExploreModel model;
    private readonly SpreadRow row = new() { Widest = 28, Tightest = 10 };

    public double Reserve
    {
        set
        {
            if (Math.Abs(row.Reserve - value) < 0.5) return;
            row.Reserve = value;
            row.InvalidateArrange();
        }
    }

    private readonly Border underline = new()
    {
        Height = 2,
        CornerRadius = new CornerRadius(1),
        Background = Palette.AccentColor,
        VerticalAlignment = VerticalAlignment.Bottom,
        HorizontalAlignment = HorizontalAlignment.Left,
    };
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
        foreach (var (id, tab) in buttons) tab.Selected = id == model.Category;
        if (lit != model.Category) { lit = model.Category; Slide(animated: placed); }
    }

    private bool Moved()
    {
        if (lit is null || !buttons.TryGetValue(lit, out var tab) || tab.Bounds.Width <= 0) return false;
        if (tab.TranslatePoint(new Point(0, 0), this) is not { } p) return false;
        return Math.Abs(p.X - lastX) > 0.5 || Math.Abs(tab.Bounds.Width - lastWidth) > 0.5;
    }

    private void Slide(bool animated)
    {
        if (lit is null || !buttons.TryGetValue(lit, out var tab) || tab.Bounds.Width <= 0) return;
        if (tab.TranslatePoint(new Point(0, 0), this) is not { } p) return;
        lastX = p.X;
        lastWidth = tab.Bounds.Width;
        underline.Width = tab.Bounds.Width;
        var target = new Vector3((float)p.X, 0, 0);
        if (animated) Motion.SpringTranslate(underline, target, 0.28, 0.1); else Motion.Place(underline, target);
        placed = true;
    }
}

public sealed class SpreadRow : Panel
{
    public double Widest { get; set; }
    public double Tightest { get; set; }
    public double Reserve { get; set; }

    public static double Gap(double widest, double tightest, double items, int count, double room) =>
        count > 1 ? Math.Min(widest, Math.Max(tightest, (room - items) / (count - 1))) : 0;

    protected override Size MeasureOverride(Size available)
    {
        double items = 0, height = 0;
        foreach (var child in Children)
        {
            child.Measure(Size.Infinity);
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

public static class HoverLift
{
    public static T Lift<T>(this T button) where T : Button
    {
        Hover.Track(button, (_, pressed) => button.Opacity = pressed && button.IsEnabled ? 0.7 : 1);
        return button;
    }
}

/// The category's tracks as chips: All, then each track with its count.
public sealed class TrackChips : Grid
{
    private const string AllID = "all";
    private readonly ExploreModel model;
    private readonly ScrollViewer scroll = new()
    {
        HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden,
        VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
    };
    private readonly StackPanel row = new() { Orientation = Orientation.Horizontal, Spacing = 6, Margin = new Thickness(0, 1, 0, 1) };
    private readonly Dictionary<string, PlainButton> chips = [];
    private readonly Border leading, trailing;
    private readonly Rectangle fadeLeft = new() { Width = 28, HorizontalAlignment = HorizontalAlignment.Left, IsHitTestVisible = false };
    private readonly Rectangle fadeRight = new() { Width = 28, HorizontalAlignment = HorizontalAlignment.Right, IsHitTestVisible = false };
    private string drawn = "";
    private string? shownCategory;
    private string shownTrack = AllID;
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

        scroll.ScrollChanged += (_, _) => Fit();
        scroll.SizeChanged += (_, _) => Fit();
        SizeChanged += (_, _) => Fit();
        Palette.Changed += Recolour;
        DetachedFromVisualTree += (_, _) => Palette.Changed -= Recolour;
        Recolour();
    }

    private void Recolour()
    {
        fadeLeft.Fill = Fade(true);
        fadeRight.Fill = Fade(false);
    }

    private static IBrush Fade(bool fromLeft)
    {
        var solid = Palette.Panel.Color;
        var clear = Color.FromArgb(0, solid.R, solid.G, solid.B);
        return new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
            GradientStops =
            [
                new GradientStop(fromLeft ? solid : clear, 0),
                new GradientStop(fromLeft ? clear : solid, 1),
            ],
        };
    }

    private Border More(string symbol, double share, HorizontalAlignment side)
    {
        var button = new PlainButton { HorizontalAlignment = HorizontalAlignment.Stretch };
        var face = new Border
        {
            Width = 22,
            Height = 22,
            CornerRadius = new CornerRadius(11),
            Background = Palette.Raised,
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1),
            Child = Ui.Image(symbol, 10, Palette.Label2),
        };
        button.Content = face;
        button.Click += (_, _) =>
        {
            var max = Math.Max(0, scroll.Extent.Width - scroll.Viewport.Width);
            var target = Math.Min(Math.Max(0, scroll.Offset.X + scroll.Viewport.Width * share), max);
            scroll.Offset = new Avalonia.Vector(target, scroll.Offset.Y);
        };
        button.Lift();
        button.Help("Show more");
        AutomationProperties.SetName(button, "Show more");
        return new Border
        {
            Width = 22,
            Height = 22,
            HorizontalAlignment = side,
            VerticalAlignment = VerticalAlignment.Center,
            Child = button,
            IsVisible = false,
        };
    }

    private void Fit()
    {
        var (before, after) = ScrollOverflow.Reaches(scroll.Offset.X, scroll.Viewport.Width, scroll.Extent.Width);
        leading.IsVisible = fadeLeft.IsVisible = before;
        trailing.IsVisible = fadeRight.IsVisible = after;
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
            foreach (var track in ExploreModel.TrackChips(model.Tracks, model.Track))
                AddChip(track.Id, track.Name, model.ShownCount(track));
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

    private void Reveal(string? track)
    {
        var target = track ?? AllID;
        if (!chips.TryGetValue(target, out var chip)) return;
        Dispatcher.UIThread.Post(() => chip.BringIntoView());
    }

    private void AddChip(string? id, string name, int? count)
    {
        var on = model.Track == id;
        var chip = new PlainButton
        {
            Content = new PillChip(name, count, on),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
        };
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

public static class ScrollOverflow
{
    public static (bool Before, bool After) Reaches(double offset, double shown, double whole) => (offset > 0.5, offset + shown < whole - 0.5);
}

/// "Difficulty: Any ▾": a menu dressed as a filter chip, or as a plain label where a page keeps its filters quiet.
public sealed class FilterMenu : UserControl
{
    public sealed record Choice(string Title, bool IsOn, Action Action);

    private string title;
    private readonly Func<IReadOnlyList<Choice>>? choices;
    private readonly Action<MenuFlyout>? fill;
    private readonly bool showsTitle, quiet, marksChoice;
    private readonly IReadOnlyList<string> sizedFor;
    private readonly Grid faces = new();
    private readonly PlainButton button = new();
    private string value;
    private bool hover;

    public FilterMenu(string title, string value, Func<IReadOnlyList<Choice>> choices, bool showsTitle = true, bool quiet = false, bool marksChoice = true,
        IReadOnlyList<string>? sizedFor = null) : this(title, value, choices, null, showsTitle, quiet, marksChoice, sizedFor) { }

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
        Focusable = false;
        Hover.Track(button, (hovering, _) => { hover = hovering; Show(); });
        Show();
        TopRow.Register(button);
    }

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

    public void Show(string value) => Value = value;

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
            var hidden = Face(other, false);
            hidden.Opacity = 0;
            hidden.IsHitTestVisible = false;
            AutomationProperties.SetAccessibilityView(hidden, AccessibilityView.Raw);
            faces.Children.Add(hidden);
        }
        faces.Children.Add(Face(value, hover));
        ToolTip.SetTip(button, quiet && value != "Any" ? $"{title}: {value}" : showsTitle ? null : title);
        AutomationProperties.SetName(button, $"{title}: {value}");
    }

    private Control Face(string shown, bool hovering) =>
        FilterFace.Make(showsTitle ? title : null, shown, marksChoice && shown != "Any", quiet ? title : null, hovering);

    private void Open()
    {
        var flyout = new MenuFlyout { Placement = PlacementMode.BottomEdgeAlignedLeft };
        if (fill is not null) fill(flyout);
        foreach (var choice in choices?.Invoke() ?? [])
        {
            var item = new MenuItem
            {
                Header = choice.Title,
                Icon = choice.IsOn ? Ui.Image("checkmark", 11, Palette.AccentText) : null,
            };
            item.Click += (_, _) => choice.Action();
            flyout.Items.Add(item);
        }
        flyout.ShowAt(button);
    }
}

public static class FilterFace
{
    public const double QuietMargin = 6;

    public static Control Make(string? title, string value, bool active, string? quiet, bool hovering)
    {
        if (quiet is not null)
        {
            var color = active ? Palette.AccentText : hovering ? Palette.Label : Palette.Label2;
            var words = Ui.Text(active ? value : quiet, 13, color, FontWeight.Medium);
            words.MaxWidth = 140;
            words.MaxLines = 1;
            words.TextTrimming = TextTrimming.CharacterEllipsis;
            words.VerticalAlignment = VerticalAlignment.Center;
            var chevron = Ui.Image("chevron.down", 9, color);
            chevron.FontWeight = FontWeight.SemiBold;
            var inner = new Grid { ColumnSpacing = 5 };
            inner.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            inner.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            inner.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            Grid.SetColumn(chevron, 2);
            inner.Children.Add(words);
            inner.Children.Add(chevron);
            return new Border { Height = 24, Padding = new Thickness(QuietMargin, 0, QuietMargin, 0), Background = Brushes.Transparent, Child = inner };
        }
        var block = new TextBlock { MaxLines = 1, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center };
        Font.Ui(block, 12.5, FontWeight.Medium);
        if (title is not null) block.Inlines?.Add(new Run(title + ": ") { Foreground = Palette.Label2 });
        block.Inlines?.Add(new Run(value) { Foreground = active ? Palette.AccentText : Palette.Label });
        var down = Ui.Image("chevron.down", 9, Palette.Label3);
        down.FontWeight = FontWeight.Bold;
        var face = new Border
        {
            Height = Metrics.FilterHeight,
            Padding = new Thickness(11, 0, 11, 0),
            CornerRadius = new CornerRadius(8),
            Background = active ? Palette.AccentTint : hovering ? Palette.Raised2 : Palette.Raised,
            Child = Ui.Row(6, block, down),
        };
        if (!active)
        {
            face.BorderBrush = Palette.Line2;
            face.BorderThickness = new Thickness(1);
        }
        return face;
    }
}

/// Company: a popover that searches every company by name or alias as you type.
public sealed class CompanyFilter : PlainButton
{
    private readonly AppModel app;
    private readonly Action<CatalogRepository.CompanyRow?> choose;
    private readonly Grid face = new();
    private string value = "Any";
    private bool hovering;
    private readonly Flyout flyout = new() { Placement = PlacementMode.BottomEdgeAlignedRight };
    private readonly PromptedField field = new("Search companies", "Search companies", well: false);
    private readonly StackPanel list = new() { Spacing = 1, Margin = new Thickness(5) };
    private CatalogRepository.CompanyRow? selection;
    private List<CatalogRepository.CompanyRow> matches = [];

    public CompanyFilter(AppModel app, Action<CatalogRepository.CompanyRow?> choose)
    {
        this.app = app;
        this.choose = choose;
        Content = face;
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;
        Hover.Track(this, (h, _) => { hovering = h; Paint(); });
        Paint();

        field.Box.FontSize = 13;
        field.Box.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter && matches.Count > 0) { Pick(matches[0]); e.Handled = true; }
        };
        field.Box.TextChanged += (_, _) => Read();

        var glass = Ui.Image("magnifyingglass", 12.5, Palette.Label3);
        var search = new Grid { ColumnSpacing = 8, Height = 38, Margin = new Thickness(12, 0, 12, 0) };
        search.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        search.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        Grid.SetColumn(field, 1);
        search.Children.Add(glass);
        search.Children.Add(field);

        var scroller = new ScrollViewer { Height = 280, Content = list, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var column = new StackPanel { Width = 260 };
        column.Children.Add(search);
        column.Children.Add(Hairline.Make());
        column.Children.Add(scroller);
        flyout.Content = new Border
        {
            Background = Palette.Menu,
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10),
            Child = column,
        };
        flyout.Opened += (_, _) =>
        {
            field.Box.Focus();
            Read();
        };
        flyout.Closed += (_, _) => field.Box.Text = "";
        Click += (_, _) => flyout.ShowAt(this);
    }

    private void Paint()
    {
        face.Children.Clear();
        face.Children.Add(FilterFace.Make(null, value, value != "Any", "Company", hovering));
    }

    public void Show(CatalogRepository.CompanyRow? company)
    {
        selection = company;
        value = company?.Name ?? "Any";
        Paint();
        this.Help(company is null ? "" : $"Company: {company.Name}");
        AutomationProperties.SetName(this, $"Company: {company?.Name ?? "Any"}");
    }

    private void Read()
    {
        matches = app.Repo?.ClosestCompanies(field.Box.Text ?? "", 60) ?? [];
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
        var grid = new Grid { Height = 28, Margin = new Thickness(8, 0, 8, 0) };
        grid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        grid.Children.Add(words);
        if (selected)
        {
            var tick = Ui.Image("checkmark", 11, Palette.AccentText);
            tick.FontWeight = FontWeight.SemiBold;
            Grid.SetColumn(tick, 1);
            grid.Children.Add(tick);
        }
        var box = new Border { CornerRadius = new CornerRadius(6), Background = Brushes.Transparent, Child = grid };
        var button = new PlainButton { Content = box };
        button.Click += (_, _) => action();
        button.Help(title);
        Hover.Track(button, (hovering, pressed) => box.Background = hovering || pressed ? Palette.AccentTint : Brushes.Transparent);
        return button;
    }
}

/// The column titles above the table, at the table's own column positions. Click one to sort.
public sealed class ExploreHeader : Canvas
{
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

    private void Title(string text, ExploreModel.ColumnType column, Span span, string? note = null)
    {
        var arrow = model.Arrow(column);
        IBrush color = arrow is null ? Palette.Label3 : Palette.Label;
        var words = Ui.Row(3, Ui.Text(text, 12.5, color));
        if (arrow is not null) words.Children.Add(Ui.Text(arrow, 10, color, FontWeight.SemiBold));
        foreach (var child in words.Children.OfType<Control>()) child.VerticalAlignment = VerticalAlignment.Top;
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

    private Control OrderNote(string note)
    {
        var words = Ui.Text(note, 12.5, Palette.Faded(Palette.Label3, 0.75));
        words.VerticalAlignment = VerticalAlignment.Top;
        if (!model.SortsByHiddenColumn) return words;
        var x = Ui.Image("xmark", 8.5, Palette.Label3);
        x.FontWeight = FontWeight.Bold;
        var row = Ui.Row(4, words, x);
        var button = new PlainButton { Content = row, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
        button.Click += (_, _) => model.UseDefaultOrder();
        button.Lift();
        button.Help("Put the list back in its own order");
        AutomationProperties.SetName(button, $"Sorted {note}. Put the list back in its own order");
        return button;
    }
}

/// The search field: Ctrl+F focuses it, Escape clears it.
public sealed class SearchWell : Grid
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
        clear = new PlainButton
        {
            Content = xmark,
            IsVisible = text.Length > 0,
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Right,
        };
        clear.Help("Clear the search");
        clear.Click += (_, _) => { field.Box.Text = ""; };

        var inner = new Grid { ColumnSpacing = 8, Margin = new Thickness(13, 0, 8, 0), Height = 34 };
        inner.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        inner.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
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
            var current = field.Box.Text ?? "";
            clear.IsVisible = current.Length > 0;
            if (!showing) changed(current);
        };
        field.Box.GotFocus += (_, _) => ring.Opacity = 1;
        field.Box.LostFocus += (_, _) => ring.Opacity = 0;
        field.Box.KeyDown += (_, e) =>
        {
            if (e.Key != Key.Escape) return;
            field.Box.Text = "";
            e.Handled = true;
        };
        Motion.Ease(ring, TimeSpan.FromMilliseconds(150));
        AttachedToVisualTree += (_, _) => TakeAskedFocus();
        app.PropertyChanged += Asked;
        DetachedFromVisualTree += (_, _) => app.PropertyChanged -= Asked;
        AutomationProperties.SetName(field.Box, prompt);
        TopRow.Register(field.Box);
        TopRow.Register(clear);
    }

    private void Asked(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppModel.SearchFocusPending)) TakeAskedFocus();
    }

    public string Text
    {
        get => this.field.Box.Text ?? "";
        set => Show(value);
    }

    public void TakeFocus() => field.Box.Focus();

    public void Show(string text)
    {
        if ((field.Box.Text ?? "") == text) return;
        showing = true;
        field.Box.Text = text;
        showing = false;
    }

    private void TakeAskedFocus()
    {
        if (!app.SearchFocusPending) return;
        Dispatcher.UIThread.Post(() =>
        {
            field.Box.Focus();
            app.SearchFocusPending = false;
        }, DispatcherPriority.Input);
    }
}

/// Random: start a session on a question picked at random from the list on screen.
public sealed class RandomMenu : Grid
{
    private readonly AppModel app;
    private readonly ExploreModel model;
    private readonly Dropdown dropdown;
    private readonly IconFace face = new("shuffle", size: 34, iconSize: 15);

    public RandomMenu(AppModel app, ExploreModel model)
    {
        this.app = app;
        this.model = model;
        dropdown = new Dropdown("Random from the list below", face, Items, Choose);
        Hover.Track(dropdown, (hovering, _) => face.Lit = hovering && dropdown.IsEnabled);
        Children.Add(dropdown);
        this.Help("Random question");
        VerticalAlignment = VerticalAlignment.Center;
        TopRow.Register(dropdown);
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

    private List<DropdownItem> Items()
    {
        if (model.Kind != ExploreLayout.KindType.Questions)
            return [new DropdownItem("open", ExploreText.OpenOneAtRandom(model.Kind), Subtitle: "Picked at random from the list below", SystemImage: "arrow.up.forward.square")];

        (SessionKind Kind, string Id, string Subtitle)[] rooms =
        [
            (SessionKind.Learn, "learn", "Leans to ones you haven't started"),
            (SessionKind.Practice, "practice", "Leans to ones you tried and didn't solve alone"),
            (SessionKind.Interview, "interview", "Its name stays hidden until the report"),
        ];
        return [.. rooms.Select(r =>
        {
            var has = model.ListedModes.Contains(r.Kind);
            return new DropdownItem(r.Id, Title(r.Kind), IsEnabled: has, Subtitle: has ? r.Subtitle : $"None of these has {Noun(r.Kind)} yet", SystemImage: Symbol(r.Kind));
        })];
    }
}
