using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Home, for someone with no goal yet: where to start. First the short lists, one for each kind of interview with its
/// category's drawing, and the lists by area; then a company for an interview coming up; then a line into Explore for browsing.
public sealed class HomeScreen : UserControl
{
    private readonly AppModel app;
    private HomeData data = new();
    private readonly HomeArtClock artClock = new();
    private StarterTiles? tiles;
    private CompanyBand? band;

    private readonly StackPanel above = new();
    private readonly ContentControl notices = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentControl empty = new();
    private readonly ContentControl heading = new() { Margin = new Thickness(0, 22, 0, 0) };
    private readonly ContentControl tilesHost = new() { Margin = new Thickness(0, 14, 0, 0), HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
    private readonly StackPanel below = new();
    private readonly ContentControl areaRow = new() { Margin = new Thickness(0, 16, 0, 0), HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentControl companies = new() { Margin = new Thickness(0, 22, 0, 0), HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentControl browse = new() { Margin = new Thickness(0, 20, 0, 0) };

    public HomeScreen(AppModel app)
    {
        this.app = app;
        Focusable = false;

        above.Children.Add(new ScreenTitle("Home"));
        above.Children.Add(notices);
        above.Children.Add(empty);
        above.Children.Add(heading);

        below.Children.Add(areaRow);
        below.Children.Add(companies);
        below.Children.Add(browse);

        var page = new StackPanel { Margin = new Thickness(26, 24, 26, 26) };
        page.Children.Add(above);
        page.Children.Add(tilesHost);
        page.Children.Add(below);

        Content = new ScrollViewer
        {
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Content = page,
        };

        Read();
        app.PropertyChanged += Changed;
        DetachedFromVisualTree += (_, _) => app.PropertyChanged -= Changed;
        SizeChanged += (_, _) => Fit();
        above.SizeChanged += (_, _) => Fit();
        below.SizeChanged += (_, _) => Fit();
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.CatalogRevision) or nameof(AppModel.IsCatalogOpening)) Read();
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
        empty.Content = data.IsRead && data.Starters.Count == 0 && data.Categories.Count == 0 ? NoQuestionsYet.Make() : null;
        heading.Content = data.Starters.Count > 0 ? new HomeHeading("Start with a short list", "A small set that covers the ground. Pick one and begin.") : null;
        heading.IsVisible = data.Starters.Count > 0;
        tiles = data.Starters.Count > 0 ? new StarterTiles(app, data.Starters, artClock) : null;
        tilesHost.Content = tiles;
        tilesHost.IsVisible = tiles is not null;
        areaRow.Content = data.Starters.Count > 0 || data.Areas.Count > 0 ? AreaRowView() : null;
        band = app.CompaniesWithQuestions.Count > 0 ? new CompanyBand(app) : null;
        companies.Content = band;
        companies.IsVisible = band is not null;
        browse.Content = data.Categories.Count > 0 ? BrowseLine() : null;
        Fit();
    }

    private void ShowNotices()
    {
        if (data.PendingPostsShown.Count == 0)
        {
            notices.Content = null;
            notices.IsVisible = false;
            return;
        }
        var column = new StackPanel { Spacing = 8, Margin = new Thickness(0, 14, 0, 0) };
        foreach (var post in data.PendingPostsShown)
        {
            var open = new OpenGrindButton(OpenGrindButton.Words("Open the feed", size: OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
            open.Click += (_, _) => app.Show(AppModel.Section.Feed);
            column.Children.Add(new NoticeBar(NoticeBar.ToneKind.Quiet, post.Text, open));
        }
        notices.Content = column;
        notices.IsVisible = true;
    }

    private void Fit()
    {
        var width = Bounds.Width - 2 * Metrics.PageMargin;
        if (width <= 0) return;
        if (tiles is not null) tiles.Height = HomeLayout.TilesHeight(Bounds.Height, above.Bounds.Height, below.Bounds.Height);
        band?.SetWide(Bounds.Width >= HomeLayout.WideCompanyBand);
    }

    private Grid AreaRowView()
    {
        var row = new Grid();
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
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
        arrow.FontWeight = FontWeight.SemiBold;
        var all = new PlainButton
        {
            Content = Ui.Row(4, Ui.Text("All lists", 13, Palette.AccentText, FontWeight.Medium), arrow),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
        };
        all.Click += (_, _) => app.Show(AppModel.Section.Lists);
        Grid.SetColumn(all, 1);
        row.Children.Add(all);
        return row;
    }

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
            var name = new PlainButton
            {
                Content = Ui.Text(item.Category.Name, 13, Palette.Label, FontWeight.Medium),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
            };
            name.Click += (_, _) =>
            {
                app.ExploreScreenModel().Show(item.Category.Id);
                app.Show(AppModel.Section.Explore);
            };
            line.Children.Add(name);
        }
        return line;
    }
}

/// A part's heading on Home, with one line beside it.
public sealed class HomeHeading : UserControl
{
    public HomeHeading(string title, string? line = null)
    {
        var heading = Ui.Text(title, 19, Palette.Label, FontWeight.SemiBold);
        heading.LetterSpacing = Font.Tracking(-0.3, 19);
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12 };
        row.Children.Add(heading);
        if (line is not null)
        {
            var words = Ui.Text(line, 13, Palette.Label2);
            words.MaxLines = 1;
            words.TextTrimming = TextTrimming.CharacterEllipsis;
            words.VerticalAlignment = VerticalAlignment.Bottom;
            words.Margin = new Thickness(0, 0, 0, 3);
            row.Children.Add(words);
        }
        Content = row;
        Focusable = false;
        AutomationProperties.SetName(this, title);
    }
}

/// A rounded name that opens something: an area's list, a company.
public sealed class HomeChip : PlainButton
{
    public HomeChip(string title, Action action)
    {
        var words = Ui.Text(title, 13, Palette.Label, FontWeight.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        var face = new Border
        {
            Height = 30,
            Padding = new Thickness(13, 0, 13, 0),
            CornerRadius = new CornerRadius(15),
            Background = Palette.Panel,
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1),
            Child = words,
        };
        Content = face;
        HorizontalAlignment = HorizontalAlignment.Left;
        VerticalAlignment = VerticalAlignment.Center;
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
public sealed class StarterTiles : Grid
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
        if (width <= 0) return;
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
            ColumnDefinitions.Add(new ColumnDefinition(0.34, GridUnitType.Star));
            ColumnDefinitions.Add(new ColumnDefinition(0.66, GridUnitType.Star));
            Children.Add(Tile(starters[0], large: true));
            var right = new Grid { RowSpacing = gap };
            right.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
            right.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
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
                RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
                var slice = starters.Skip(row * columns).Take(columns).ToList();
                Children.Add(EvenRow(slice, row, columns));
            }
        }
    }

    private Grid EvenRow(List<HomeData.Starter> slice, int row, int? columns = null)
    {
        var grid = new Grid { ColumnSpacing = HomeLayout.Gap };
        for (var i = 0; i < (columns ?? slice.Count); i++) grid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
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
public sealed class StarterTile : PlainButton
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

        var meta = Ui.Text(starter.Meta, 11.5, Palette.Label3, FontWeight.Medium, mono: true);
        meta.LetterSpacing = Font.Tracking(0.6, 11.5);
        meta.MaxLines = 1;
        meta.TextTrimming = TextTrimming.CharacterEllipsis;
        var nameSize = large ? 30 : 21;
        var name = Ui.Text(starter.Name, nameSize, Palette.Label, FontWeight.Bold);
        name.LetterSpacing = Font.Tracking(-0.5, nameSize);
        name.MaxLines = 1;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        name.Margin = new Thickness(0, large ? 8 : 5, 0, 0);
        var blurbSize = large ? 15 : 13.5;
        var blurb = Ui.Text(starter.Blurb, blurbSize, Palette.Label2);
        blurb.TextWrapping = TextWrapping.Wrap;
        blurb.MaxLines = 2;
        blurb.TextTrimming = TextTrimming.CharacterEllipsis;
        blurb.Height = 2 * blurb.LineHeight;
        blurb.Margin = new Thickness(0, 5, 0, 0);
        var words = Ui.Column(0, meta, name, blurb);

        var layout = new Grid { Margin = new Thickness(large ? 26 : 20) };
        layout.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        layout.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        Grid.SetRow(words, 1);
        layout.Children.Add(artRoom);
        layout.Children.Add(words);
        face = new Border
        {
            CornerRadius = new CornerRadius(14),
            Background = Palette.Raised,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = layout,
        };
        Content = face;
        Click += (_, _) => open();
        AutomationProperties.SetName(this, $"{starter.Name}. {starter.Meta}. {starter.Blurb}");
        Hover.Track(this, (hovering, _) =>
        {
            face.Background = hovering && Palette.IsDark ? Palette.Raised2 : Palette.Raised;
            face.BorderBrush = hovering ? Palette.AccentRing : Palette.Line;
            Motion.SpringTranslate(this, new System.Numerics.Vector3(0, hovering ? -1 : 0, 0), duration: 0.18, bounce: 0);
        });
    }

    private void FitArt(Size room)
    {
        var box = art.Kind.ViewBox();
        var usable = room.Width * (large ? 0.92 : 0.86);
        var width = Math.Floor(Math.Max(0, Math.Min(Math.Min(usable, room.Height * box.Width / box.Height), large ? 560 : 340)));
        art.IsVisible = width >= 90;
        art.Width = width;
        art.Height = Math.Round(width * box.Height / box.Width);
    }
}

/// An interview coming up: find the company, or pick one of those asked about most, and its page makes the goal.
public sealed class CompanyBand : UserControl
{
    private readonly AppModel app;
    private readonly Control words;
    private readonly FieldChrome field;
    private readonly PromptedField prompt;
    private readonly ContentControl chips = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Center };
    private readonly Grid layout = new();
    private bool? wide;

    public CompanyBand(AppModel app)
    {
        this.app = app;
        var heading = Ui.Text("Interview coming up?", 19, Palette.Label, FontWeight.SemiBold);
        heading.LetterSpacing = Font.Tracking(-0.3, 19);
        var or = Ui.Text("or", 13, Palette.Label2);
        var goal = new PlainButton
        {
            Content = Ui.Text("set a goal without a company", 13, Palette.AccentText),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
        };
        goal.Click += (_, _) => app.ListSheet = new ListSheet.SetGoal();
        var second = Ui.Row(4, or, goal);
        words = Ui.Column(4, heading, second);
        words.VerticalAlignment = VerticalAlignment.Center;

        prompt = new PromptedField("Find a company", "Find a company", well: false);
        prompt.Box.TextChanged += (_, _) => ShowChips();
        prompt.Box.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter && Shown().FirstOrDefault() is { } first) app.OpenCompany(first.Id);
        };
        var glass = Ui.Image("magnifyingglass", 12, Palette.Label3);
        var inner = new Grid { ColumnSpacing = 7 };
        inner.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        inner.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        Grid.SetColumn(prompt, 1);
        inner.Children.Add(glass);
        inner.Children.Add(prompt);
        field = new FieldChrome(inner, height: 32) { VerticalAlignment = VerticalAlignment.Center };

        Content = new Border
        {
            CornerRadius = new CornerRadius(14),
            Background = Palette.Raised,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Padding = new Thickness(24, 18, 24, 18),
            Child = layout,
        };
        Focusable = false;
        ShowChips();
        SetWide(true);
    }

    public void SetWide(bool isWide)
    {
        if (wide == isWide) return;
        wide = isWide;
        layout.Children.Clear();
        layout.ColumnDefinitions.Clear();
        layout.RowDefinitions.Clear();
        foreach (var e in new Control[] { words, field, chips }) { Grid.SetRow(e, 0); Grid.SetColumn(e, 0); Grid.SetColumnSpan(e, 1); }
        if (isWide)
        {
            layout.ColumnSpacing = 28;
            layout.RowSpacing = 0;
            layout.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto) { MinWidth = 230 });
            layout.ColumnDefinitions.Add(new ColumnDefinition(280, GridUnitType.Pixel));
            layout.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            Grid.SetColumn(field, 1);
            Grid.SetColumn(chips, 2);
        }
        else
        {
            layout.RowSpacing = 14;
            layout.ColumnSpacing = 14;
            layout.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            layout.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            layout.ColumnDefinitions.Add(new ColumnDefinition(240, GridUnitType.Pixel));
            layout.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            Grid.SetColumnSpan(words, 2);
            Grid.SetRow(field, 1);
            Grid.SetRow(chips, 1);
            Grid.SetColumn(chips, 1);
        }
        layout.Children.Add(words);
        layout.Children.Add(field);
        layout.Children.Add(chips);
    }

    private List<CompanyBrowse.Entry> Shown()
    {
        var typed = (prompt.Box.Text ?? "").Trim();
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
public sealed class OneLineRow : Panel
{
    public double Spacing { get; set; } = 8;

    protected override Size MeasureOverride(Size availableSize)
    {
        double height = 0, natural = 0;
        foreach (var child in Children)
        {
            child.Measure(Size.Infinity);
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
    public List<Item> Categories { get; private set; } = [];
    public List<Starter> Starters { get; private set; } = [];
    public List<Area> Areas { get; private set; } = [];
    public bool IsRead { get; private set; }
    public List<PendingPost> PendingPostsShown { get; set; } = [];

    public sealed record Item(CatalogRepository.Category Category, HomeArtKind Art);
    public sealed record Starter(string Id, string Name, string Meta, string Blurb, HomeArtKind Art);
    public sealed record Area(string Id, string Title, string Name);
    public sealed record PendingPost(int Id, string Text);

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
