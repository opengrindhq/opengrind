using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.Foundation;
using Windows.System;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Home, for someone with no goal yet: where to start. First the short lists, one for each kind of interview with its
/// category's drawing, and the lists by area; then a company for an interview coming up; then a line into Explore for browsing.
public sealed partial class HomeScreen : UserControl
{
    private readonly AppModel app;
    /// Read when Home appears and when the catalog changes, never on a plain redraw.
    private HomeData data = new();
    /// One start for the drawings, made again each time Home appears.
    private readonly HomeArtClock artClock = new();
    private StarterTiles? tiles;
    private CompanyBand? band;

    public HomeScreen(AppModel app)
    {
        this.app = app;
        InitializeComponent();
        Read();
        app.PropertyChanged += Changed;
        Unloaded += (_, _) => app.PropertyChanged -= Changed;
        SizeChanged += (_, _) => Fit();
        Above.SizeChanged += (_, _) => Fit();
        Below.SizeChanged += (_, _) => Fit();
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.CatalogRevision) or nameof(AppModel.IsCatalogOpening)) Read();
        // A post of yours sent or checked since: the notices follow it.
        else if (e.PropertyName == nameof(AppModel.Progress))
        {
            var pending = HomeData.PendingPosts(app);
            if (!pending.SequenceEqual(data.PendingPostsShown))
            {
                data.PendingPostsShown = pending;
                ShowNotices();
                Fit();
            }
        }
    }

    private void Read()
    {
        data = HomeData.Read(app);
        ShowNotices();
        Empty.Content = data.IsRead && data.Starters.Count == 0 && data.Categories.Count == 0 ? NoQuestionsYet.Make() : null;
        Heading.Content = data.Starters.Count > 0 ? new HomeHeading("Start with a short list", "A small set that covers the ground. Pick one and begin.") : null;
        Heading.Visibility = data.Starters.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        tiles = data.Starters.Count > 0 ? new StarterTiles(app, data.Starters, artClock) : null;
        Tiles.Content = tiles;
        Tiles.Visibility = tiles is null ? Visibility.Collapsed : Visibility.Visible;
        AreaRow.Content = data.Starters.Count > 0 || data.Areas.Count > 0 ? AreaRowView() : null;
        band = app.CompaniesWithQuestions.Count > 0 ? new CompanyBand(app) : null;
        Companies.Content = band;
        Companies.Visibility = band is null ? Visibility.Collapsed : Visibility.Visible;
        Browse.Content = data.Categories.Count > 0 ? BrowseLine() : null;
        Fit();
    }

    /// A post of yours that others can't see yet: said at the top of Home.
    private void ShowNotices()
    {
        if (data.PendingPostsShown.Count == 0)
        {
            Notices.Content = null;
            Notices.Visibility = Visibility.Collapsed;
            return;
        }
        var column = new StackPanel { Spacing = 8, Margin = new Thickness(0, 14, 0, 0) };
        foreach (var post in data.PendingPostsShown)
        {
            var open = new OpenGrindButton(OpenGrindButton.Words("Open the feed", size: OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
            open.Click += (_, _) => app.Show(AppModel.Section.Feed);
            column.Children.Add(new NoticeBar(NoticeBar.ToneKind.Quiet, post.Text, open));
        }
        Notices.Content = column;
        Notices.Visibility = Visibility.Visible;
    }

    /// The tiles take what the page leaves between what sits above and below them, and the company band is one row on a wide page.
    private void Fit()
    {
        var width = ActualWidth - 2 * Metrics.PageMargin;
        if (width <= 0) return;
        if (tiles is not null) tiles.Height = HomeLayout.TilesHeight(ActualHeight, Above.ActualHeight, Below.ActualHeight);
        band?.SetWide(ActualWidth >= HomeLayout.WideCompanyBand);
    }

    /// The lists by area, and the way to every list.
    private Grid AreaRowView()
    {
        var row = new Grid();
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var areas = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        if (data.Areas.Count > 0)
        {
            var label = Ui.Text("By area", 13, Palette.Label2);
            label.VerticalAlignment = VerticalAlignment.Center;
            label.Margin = new Thickness(0, 0, 4, 0);
            areas.Children.Add(label);
            foreach (var area in data.Areas)
            {
                var chip = new HomeChip(area.Title, () => app.Open(new AppModel.Route.List(area.Id)));
                chip.Help(area.Name);
                areas.Children.Add(chip);
            }
        }
        row.Children.Add(areas);
        var arrow = Ui.Image("arrow.right", 11, Palette.AccentText);
        arrow.FontWeight = FontWeights.SemiBold;
        var all = new PlainButton { Content = Ui.Row(4, Ui.Text("All lists", 13, Palette.AccentText, FontWeights.Medium), arrow), VerticalAlignment = VerticalAlignment.Center };
        all.Click += (_, _) => app.Show(AppModel.Section.Lists);
        Grid.SetColumn(all, 1);
        row.Children.Add(all);
        return row;
    }

    /// Every question, by category, for browsing.
    private StackPanel BrowseLine()
    {
        var line = new StackPanel { Orientation = Orientation.Horizontal };
        var lead = Ui.Text("Or browse everything", 13, Palette.Label2);
        lead.Margin = new Thickness(0, 0, 14, 0);
        lead.VerticalAlignment = VerticalAlignment.Center;
        line.Children.Add(lead);
        for (var i = 0; i < data.Categories.Count; i++)
        {
            if (i > 0)
            {
                var dot = Ui.Text("·", 13, Palette.Label3);
                dot.Margin = new Thickness(9, 0, 9, 0);
                dot.VerticalAlignment = VerticalAlignment.Center;
                line.Children.Add(dot);
            }
            var item = data.Categories[i];
            var name = new PlainButton { Content = Ui.Text(item.Category.Name, 13, Palette.Label, FontWeights.Medium) };
            // The category as a whole: nothing left from an earlier visit narrows it.
            name.Click += (_, _) => app.Show(AppModel.Section.Explore);
            line.Children.Add(name);
        }
        return line;
    }
}

/// A part's heading on Home, with one line beside it.
public sealed partial class HomeHeading : UserControl
{
    public HomeHeading(string title, string? line = null)
    {
        var heading = Ui.Text(title, 19, Palette.Label, FontWeights.SemiBold);
        heading.CharacterSpacing = Font.Tracking(-0.3, 19);
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12 };
        row.Children.Add(heading);
        if (line is not null)
        {
            var words = Ui.Text(line, 13, Palette.Label2);
            words.MaxLines = 1;
            words.TextTrimming = TextTrimming.CharacterEllipsis;
            // On the heading's baseline.
            words.VerticalAlignment = VerticalAlignment.Bottom;
            words.Margin = new Thickness(0, 0, 0, 3);
            row.Children.Add(words);
        }
        Content = row;
        IsTabStop = false;
        AutomationProperties.SetHeadingLevel(this, AutomationHeadingLevel.Level2);
        AutomationProperties.SetName(this, title);
    }
}

/// A rounded name that opens something: an area's list, a company.
public sealed partial class HomeChip : PlainButton
{
    public HomeChip(string title, Action action)
    {
        var words = Ui.Text(title, 13, Palette.Label, FontWeights.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        var face = new Border
        {
            Height = 30, Padding = new Thickness(13, 0, 13, 0), CornerRadius = new CornerRadius(15), Background = Palette.Panel,
            BorderBrush = Palette.Line2, BorderThickness = new Thickness(1), Child = words,
        };
        Content = face;
        Click += (_, _) => action();
        AutomationProperties.SetName(this, title);
        Hover.Track(this, (hovering, _) =>
        {
            face.Background = hovering ? Palette.Raised2 : Palette.Panel;
            face.BorderBrush = hovering ? Palette.AccentRing : Palette.Line2;
        });
    }
}

/// The short lists. On a wide page the first is one tall tile and the others sit beside it in two rows (`HomeLayout.FeaturedRows`);
/// otherwise, or when the catalog has another number of them, they are an even grid.
public sealed partial class StarterTiles : Grid
{
    private readonly AppModel app;
    private readonly List<HomeData.Starter> starters;
    private readonly HomeArtClock clock;
    private int? builtFor;

    public StarterTiles(AppModel app, List<HomeData.Starter> starters, HomeArtClock clock)
    {
        this.app = app;
        this.starters = starters;
        this.clock = clock;
        SizeChanged += (_, e) => Build(e.NewSize.Width);
    }

    private void Build(double width)
    {
        var featured = width >= HomeLayout.FeaturedWidth && HomeLayout.FeaturedRows(starters.Count) is not null;
        var columns = featured ? -1 : HomeLayout.GridColumns(starters.Count, width);
        if (builtFor == columns) return;
        builtFor = columns;
        Children.Clear();
        RowDefinitions.Clear();
        ColumnDefinitions.Clear();
        var gap = HomeLayout.Gap;
        if (featured && HomeLayout.FeaturedRows(starters.Count) is { } rows)
        {
            ColumnSpacing = gap;
            ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.34, GridUnitType.Star) });
            ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.66, GridUnitType.Star) });
            Children.Add(Tile(starters[0], large: true));
            var right = new Grid { RowSpacing = gap };
            right.RowDefinitions.Add(new RowDefinition());
            right.RowDefinitions.Add(new RowDefinition());
            right.Children.Add(EvenRow(starters.GetRange(1, rows.Top), 0));
            right.Children.Add(EvenRow(starters.GetRange(1 + rows.Top, rows.Bottom), 1));
            SetColumn(right, 1);
            Children.Add(right);
        }
        else
        {
            RowSpacing = gap;
            var count = (starters.Count + columns - 1) / columns;
            for (var row = 0; row < count; row++)
            {
                RowDefinitions.Add(new RowDefinition());
                var slice = starters.Skip(row * columns).Take(columns).ToList();
                // A short last row keeps its tiles the width of the others.
                Children.Add(EvenRow(slice, row, columns));
            }
        }
    }

    private Grid EvenRow(List<HomeData.Starter> slice, int row, int? columns = null)
    {
        var grid = new Grid { ColumnSpacing = HomeLayout.Gap };
        for (var i = 0; i < (columns ?? slice.Count); i++) grid.ColumnDefinitions.Add(new ColumnDefinition());
        for (var i = 0; i < slice.Count; i++)
        {
            var tile = Tile(slice[i]);
            SetColumn(tile, i);
            grid.Children.Add(tile);
        }
        SetRow(grid, row);
        return grid;
    }

    private StarterTile Tile(HomeData.Starter starter, bool large = false) =>
        new(starter, large, clock, () => app.Open(new AppModel.Route.List(starter.Id)));
}

/// A short list: its category's drawing, then the category and its size, its name and what it covers. The whole tile opens the list.
public sealed partial class StarterTile : PlainButton
{
    private readonly Border face;
    private readonly Grid artRoom = new();
    private readonly HomeArt art;
    private readonly bool large;

    public StarterTile(HomeData.Starter starter, bool large, HomeArtClock clock, Action open)
    {
        this.large = large;
        art = new HomeArt(starter.Art, clock) { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        artRoom.Children.Add(art);
        artRoom.Margin = new Thickness(0, 0, 0, 14);
        artRoom.SizeChanged += (_, e) => FitArt(e.NewSize);

        var meta = Ui.Text(starter.Meta, 11.5, Palette.Label3, FontWeights.Medium, mono: true);
        meta.CharacterSpacing = Font.Tracking(0.6, 11.5);
        meta.MaxLines = 1;
        meta.TextTrimming = TextTrimming.CharacterEllipsis;
        var nameSize = large ? 30 : 21;
        var name = Ui.Text(starter.Name, nameSize, Palette.Label, FontWeights.Bold);
        name.CharacterSpacing = Font.Tracking(-0.5, nameSize);
        name.MaxLines = 1;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        name.Margin = new Thickness(0, large ? 8 : 5, 0, 0);
        var blurbSize = large ? 15 : 13.5;
        var blurb = Ui.Text(starter.Blurb, blurbSize, Palette.Label2);
        blurb.TextWrapping = TextWrapping.Wrap;
        blurb.MaxLines = 2;
        blurb.TextTrimming = TextTrimming.CharacterEllipsis;
        // Two lines' room whatever the words: every tile's name sits at one height.
        blurb.Height = 2 * blurb.LineHeight;
        blurb.Margin = new Thickness(0, 5, 0, 0);
        var words = Ui.Column(0, meta, name, blurb);

        var layout = new Grid { Padding = new Thickness(large ? 26 : 20) };
        layout.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        Grid.SetRow(words, 1);
        layout.Children.Add(artRoom);
        layout.Children.Add(words);
        face = new Border
        {
            CornerRadius = new CornerRadius(14), Background = Palette.Raised, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), Child = layout,
        };
        Content = face;
        Click += (_, _) => open();
        AutomationProperties.SetName(this, $"{starter.Name}. {starter.Meta}. {starter.Blurb}");
        Motion.Ease(this, TimeSpan.FromMilliseconds(180));
        Hover.Track(this, (hovering, _) =>
        {
            face.Background = hovering && Palette.IsDark ? Palette.Raised2 : Palette.Raised;
            face.BorderBrush = hovering ? Palette.AccentRing : Palette.Line;
            Translation = new System.Numerics.Vector3(0, hovering ? -1 : 0, 0);
        });
    }

    /// The drawing at the largest size the room gives it, up to a cap. A drawing too small to read is left out: the words alone still say
    /// what the list is.
    private void FitArt(Size room)
    {
        var box = art.Kind.ViewBox();
        var usable = room.Width * (large ? 0.92 : 0.86);
        var width = Math.Floor(Math.Max(0, Math.Min(Math.Min(usable, room.Height * box.Width / box.Height), large ? 560 : 340)));
        art.Visibility = width >= 90 ? Visibility.Visible : Visibility.Collapsed;
        art.Width = width;
        art.Height = Math.Round(width * box.Height / box.Width);
    }
}

/// An interview coming up: find the company, or pick one of those asked about most, and its page makes the goal.
public sealed partial class CompanyBand : UserControl
{
    private readonly AppModel app;
    private readonly FrameworkElement words;
    private readonly FieldChrome field;
    private readonly PromptedField prompt;
    private readonly ContentPresenter chips = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalAlignment = VerticalAlignment.Center };
    private readonly Grid layout = new();
    private bool? wide;

    public CompanyBand(AppModel app)
    {
        this.app = app;
        var heading = Ui.Text("Interview coming up?", 19, Palette.Label, FontWeights.SemiBold);
        heading.CharacterSpacing = Font.Tracking(-0.3, 19);
        AutomationProperties.SetHeadingLevel(heading, AutomationHeadingLevel.Level2);
        var or = Ui.Text("or", 13, Palette.Label2);
        var goal = new PlainButton { Content = Ui.Text("set a goal without a company", 13, Palette.AccentText) };
        goal.Click += (_, _) => app.ListSheet = new ListSheet.SetGoal();
        var second = Ui.Row(4, or, goal);
        words = Ui.Column(4, heading, second);
        words.VerticalAlignment = VerticalAlignment.Center;

        prompt = new PromptedField("Find a company", "Find a company", well: false);
        prompt.Box.TextChanged += (_, _) => ShowChips();
        prompt.Box.KeyDown += (_, e) =>
        {
            if (e.Key == VirtualKey.Enter && Shown().FirstOrDefault() is { } first) app.OpenCompany(first.Id);
        };
        var glass = Ui.Image("magnifyingglass", 12, Palette.Label3);
        var inner = new Grid { ColumnSpacing = 7 };
        inner.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        inner.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(prompt, 1);
        inner.Children.Add(glass);
        inner.Children.Add(prompt);
        field = new FieldChrome(inner, height: 32) { VerticalAlignment = VerticalAlignment.Center };

        Content = new Border
        {
            CornerRadius = new CornerRadius(14), Background = Palette.Raised, BorderBrush = Palette.Line, BorderThickness = new Thickness(1),
            Padding = new Thickness(24, 18, 24, 18), Child = layout,
        };
        IsTabStop = false;
        ShowChips();
        SetWide(true);
    }

    /// One row on a wide page; the words above the field and chips on a narrower one.
    public void SetWide(bool isWide)
    {
        if (wide == isWide) return;
        wide = isWide;
        layout.Children.Clear();
        layout.ColumnDefinitions.Clear();
        layout.RowDefinitions.Clear();
        foreach (var e in new[] { words, field, (FrameworkElement)chips }) { Grid.SetRow(e, 0); Grid.SetColumn(e, 0); }
        if (isWide)
        {
            layout.ColumnSpacing = 28;
            layout.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto, MinWidth = 230 });
            layout.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(280) });
            layout.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetColumn(field, 1);
            Grid.SetColumn(chips, 2);
        }
        else
        {
            layout.RowSpacing = 14;
            layout.ColumnSpacing = 14;
            layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            layout.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(240) });
            layout.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetColumnSpan(words, 2);
            Grid.SetRow(field, 1);
            Grid.SetRow(chips, 1);
            Grid.SetColumn(chips, 1);
        }
        layout.Children.Add(words);
        layout.Children.Add(field);
        layout.Children.Add(chips);
    }

    /// Those asked about most, or what the search finds. As many whole chips as the row has room for.
    private List<CompanyBrowse.Entry> Shown()
    {
        var typed = prompt.Box.Text.Trim();
        return [.. (typed.Length == 0 ? app.Companies(CompanyBrowse.Order.MostAsked) : app.CompanyMatches(typed) ?? []).Take(12)];
    }

    private void ShowChips()
    {
        var found = Shown();
        if (found.Count == 0)
        {
            chips.Content = Ui.Text("No company by that name", 13, Palette.Label2);
            return;
        }
        var row = new OneLineRow { Spacing = 8 };
        foreach (var company in found) row.Children.Add(new HomeChip(company.Name, () => app.OpenCompany(company.Id)));
        chips.Content = row;
    }
}

/// Views side by side on one line, as many as fit whole. The rest aren't drawn, so a row never wraps or cuts a name.
public sealed partial class OneLineRow : Panel
{
    public double Spacing { get; set; } = 8;

    protected override Size MeasureOverride(Size availableSize)
    {
        double height = 0, natural = 0;
        foreach (var child in Children)
        {
            child.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            height = Math.Max(height, child.DesiredSize.Height);
            natural += child.DesiredSize.Width;
        }
        natural += Spacing * Math.Max(0, Children.Count - 1);
        return new Size(double.IsInfinity(availableSize.Width) ? natural : availableSize.Width, height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        double x = 0;
        var full = false;
        foreach (var child in Children)
        {
            var size = child.DesiredSize;
            if (!full && x + size.Width <= finalSize.Width + 0.5)
            {
                child.Arrange(new Rect(x, (finalSize.Height - size.Height) / 2, size.Width, size.Height));
                child.Opacity = 1;
                child.IsHitTestVisible = true;
                x += size.Width + Spacing;
            }
            else
            {
                // Past the end: never seen or clicked.
                full = true;
                child.Arrange(new Rect(0, 0, 0, 0));
                child.Opacity = 0;
                child.IsHitTestVisible = false;
            }
        }
        return finalSize;
    }
}

/// Everything Home reads once, when it draws.
public sealed class HomeData
{
    /// The categories Home has a drawing for, in the catalog's order, that have questions: the browse line.
    public List<Item> Categories { get; private set; } = [];
    /// The short lists the catalog has, in Home's order.
    public List<Starter> Starters { get; private set; } = [];
    /// The lists by area the catalog has.
    public List<Area> Areas { get; private set; } = [];
    /// Read with the catalog open, so an empty list means the catalog has nothing, not that it isn't here yet.
    public bool IsRead { get; private set; }
    /// The Mac's `pendingPosts`: your posts others can't see yet.
    public List<PendingPost> PendingPostsShown { get; set; } = [];

    public sealed record Item(CatalogRepository.Category Category, HomeArtKind Art);

    /// A short list to start with: what the catalog calls it and holds, and our line on what it covers.
    public sealed record Starter(string Id, string Name, string Meta, string Blurb, HomeArtKind Art);

    public sealed record Area(string Id, string Title, string Name);

    /// A post of yours that others can't see yet, and why. Two about one company read the same, so each is known by its post.
    public sealed record PendingPost(int Id, string Text);

    /// Home's short lists, by the catalog's ids (`catalog/list-rules`). One that the catalog doesn't have is left out.
    public static readonly (string Id, HomeArtKind Art, string Blurb)[] StarterLists =
    [
        ("blind-75", HomeArtKind.Dsa, "The classic coding set: arrays, trees, graphs and dynamic programming."),
        ("system-design-hld-core", HomeArtKind.SystemDesign, "The parts every large system is built from."),
        ("build-core", HomeArtKind.Build, "Design the classes for a small working program."),
        ("sql-essential-50", HomeArtKind.Sql, "Joins, grouping and window functions."),
        ("behavioural-core", HomeArtKind.Behavioural, "Your stories, ready to tell."),
        ("cs-core", HomeArtKind.Fundamentals, "OS, networks, databases and more."),
        ("codebase-core", HomeArtKind.DebugReview, "Fix, extend and speed up code you didn't write, with an AI assistant."),
    ];

    /// The System Design areas Home offers, by track, with the short name a chip shows.
    public static readonly (string Id, string Title)[] AreaLists =
    [
        ("system-design-genai", "Gen AI"), ("system-design-ml", "ML"), ("system-design-data", "Data"),
        ("system-design-aiinfra", "AI infra"), ("system-design-frontend", "Frontend"), ("system-design-mobile", "Mobile"),
    ];

    public static HomeData Read(AppModel app)
    {
        var data = new HomeData { IsRead = !app.IsCatalogOpening };
        if (app.Repo is null) return data;
        var shown = app.ShownCategories;
        // A category with no drawing (one that is paused) stays in Explore and never shows here.
        data.Categories = [.. shown.Select(c => HomeArtKinds.Parse(c.Id) is { } art ? new Item(c, art) : null).OfType<Item>()];
        var names = shown.GroupBy(c => c.Id).ToDictionary(g => g.Key, g => g.First().Name);
        foreach (var (id, art, blurb) in StarterLists)
        {
            if (app.List(id) is not { } view) continue;
            var count = app.QuestionCount(view);
            if (count == 0) continue;
            var category = (names.GetValueOrDefault(art.RawValue()) ?? art.RawValue()).ToUpperInvariant();
            data.Starters.Add(new Starter(id, app.ShortName(view), $"{category} · {count:N0} {(count == 1 ? "question" : "questions")}", blurb, art));
        }
        foreach (var (id, title) in AreaLists)
        {
            if (app.List(id) is { } view && app.QuestionCount(view) > 0) data.Areas.Add(new Area(id, title, view.Name));
        }
        data.PendingPostsShown = PendingPosts(app);
        return data;
    }

    /// Up to two posts of yours that are being checked or haven't gone yet.
    public static List<PendingPost> PendingPosts(AppModel app) =>
    [
        .. app.Progress.MyPosts.Where(p => p.Status is "held" or "unsent").Take(2).Select(post =>
        {
            var company = app.CompanyName(post.Experience.Company);
            return new PendingPost(post.Experience.Id, post.Status == "held"
                ? $"Your post about {company} is being checked. Only you can see it until then."
                : $"Your post about {company} is saved on this PC and sends when OpenGrind can be reached.");
        }),
    ];
}

/// A line at the top of a page that says something about the app or your data, with its actions.
public sealed partial class NoticeBar : UserControl
{
    public enum ToneKind { Quiet, Warning }

    public NoticeBar(ToneKind tone, string text, params UIElement[] actions)
    {
        var lead = tone == ToneKind.Quiet
            ? (FrameworkElement)new Microsoft.UI.Xaml.Shapes.Ellipse { Width = 7, Height = 7, Fill = Palette.BrandGradient, VerticalAlignment = VerticalAlignment.Center }
            : Ui.Image("exclamationmark.triangle.fill", 12, Palette.Warning);
        var words = Ui.Text(text, 12.5, Palette.Label);
        words.TextWrapping = TextWrapping.Wrap;
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(words, 1);
        var buttons = Ui.Row(6, actions);
        Grid.SetColumn(buttons, 2);
        row.Children.Add(lead);
        row.Children.Add(words);
        row.Children.Add(buttons);
        var box = new Border { Padding = new Thickness(14, 10, 14, 10), CornerRadius = new CornerRadius(10), Background = tone == ToneKind.Quiet ? Palette.Raised : Palette.WarningFill, Child = row };
        if (tone == ToneKind.Quiet) { box.BorderBrush = Palette.Line; box.BorderThickness = new Thickness(1); }
        Content = box;
        IsTabStop = false;
    }
}
