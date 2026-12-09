// Ported in part: the whole page. Left out: the scroll place kept across visits (`keepsScrollPlace`) and the double-click guard on rows.
using System.ComponentModel;
using System.Globalization;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The lists page, in the order people look for them: your lists, then the curated ones under their category headings.
/// A company's questions are on its own page.
public sealed partial class ListsView : UserControl
{
    private readonly AppModel app;
    /// Which headings are folded, remembered across launches.
    private readonly ListFoldMemory memory;
    private ListFolds folds;

    public ListsView(AppModel app)
    {
        this.app = app;
        memory = ListFoldMemory.Gallery(app.Defaults);
        folds = memory.Load();
        InitializeComponent();
        Build();
        app.PropertyChanged += Changed;
        Unloaded += (_, _) => app.PropertyChanged -= Changed;
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.CatalogRevision) or nameof(AppModel.Progress)) Build();
    }

    private void Build()
    {
        Page.Children.Clear();
        var categories = app.Repo?.Categories() ?? [];
        var groups = ListsGallery.Groups(app.AllLists, categories, app.Category);

        var title = new ScreenTitle("Lists");
        var header = new Grid();
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        header.Children.Add(title);
        var newList = NewListButton();
        Grid.SetColumn(newList, 1);
        header.Children.Add(newList);
        Page.Children.Add(header);

        if (!groups.Any(g => g.Group is ListGroup.MineGroup))
        {
            var none = Ui.Column(6, new SectionLabel(ListsGallery.Title(ListGroup.Mine, categories)), Ui.Text("None yet. Make one with New list.", 12.5, Palette.Label3));
            none.Margin = new Thickness(ListHeadingRow.TextInset, 0, 0, 0);
            Page.Children.Add(none);
        }
        foreach (var section in groups) Page.Children.Add(Section(section, ListsGallery.Title(section.Group, categories)));
    }

    /// The button that makes a list, in the page's top row.
    private PlainButton NewListButton()
    {
        var plus = Ui.Image("plus", 11, Palette.Label);
        plus.FontWeight = FontWeights.Bold;
        var words = Ui.Text("New list", 12.5, Palette.Label, FontWeights.SemiBold);
        words.VerticalAlignment = VerticalAlignment.Center;
        var face = new Border
        {
            Height = 28, Padding = new Thickness(12, 0, 12, 0), CornerRadius = new CornerRadius(8), Background = Palette.Raised, BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1), Child = Ui.Row(6, plus, words),
        };
        var button = new PlainButton { Content = face, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 8, 0, 0), IsEnabled = !app.ProgressIsReadOnly };
        button.Click += (_, _) => app.ListSheet = new ListSheet.Combine();
        AutomationProperties.SetName(button, "New list");
        Hover.Track(button, (hovering, _) => face.Background = hovering ? Palette.Raised2 : Palette.Raised);
        TopRow.Register(button);
        CaptionArea.KeepClear(button);
        return button;
    }

    private StackPanel Section(ListSection section, string title)
    {
        var fallback = ListsGallery.StartsOpen(section.Group);
        var open = folds.IsOpen(section.Group.Memo, fallback);
        var column = Ui.Column(10, new ListHeadingRow(title, section.Lists.Count, open, () =>
        {
            folds.Set(section.Group.Memo, !open, fallback);
            memory.Save(folds);
            Build();
        }));
        if (open)
        {
            var grid = new AdaptiveGrid(ShelfSize.MinimumWidth, ShelfSize.Gap, ShelfSize.Gap);
            foreach (var list in section.Lists) grid.Children.Add(new ListCard(app, list, ListsGallery.ShownName(list.Name, section.Group, title)));
            column.Children.Add(grid);
        }
        return column;
    }
}

/// A heading of the gallery, which folds what is under it.
public sealed partial class ListHeadingRow : PlainButton
{
    private const double ChevronWidth = 10;
    private const double Gap = 7;
    /// Where a heading's words start, past the chevron.
    public const double TextInset = ChevronWidth + Gap;

    public ListHeadingRow(string title, int count, bool open, Action toggle)
    {
        var chevron = Ui.Image("chevron.right", 9, Palette.Label3);
        chevron.FontWeight = FontWeights.Bold;
        chevron.Width = ChevronWidth;
        chevron.RenderTransformOrigin = new Point(0.5, 0.5);
        chevron.RenderTransform = new RotateTransform { Angle = open ? 90 : 0 };
        var label = new SectionLabel(title);
        var amount = Ui.Text(Format.Count(count, "list"), 11.5, Palette.Label3);
        amount.VerticalAlignment = VerticalAlignment.Center;
        label.VerticalAlignment = VerticalAlignment.Center;
        var row = Ui.Row(Gap, chevron, label, amount);
        row.Height = 18;
        Content = row;
        HorizontalAlignment = HorizontalAlignment.Left;
        Click += (_, _) => toggle();
        AutomationProperties.SetName(this, $"{(open ? "Collapse" : "Expand")} {title}, {Format.Count(count, "list")}");
        Hover.Track(this, (hovering, _) => label.Tint = hovering ? Palette.Label2 : Palette.Label3);
    }
}

/// A group of the gallery: your lists, or one category's.
public abstract record ListGroup
{
    public sealed record MineGroup : ListGroup;
    public sealed record CategoryGroup(string Id) : ListGroup;

    public static readonly ListGroup Mine = new MineGroup();
    public static ListGroup Category(string id) => new CategoryGroup(id);

    /// How the group is kept in the page's memo.
    public string Memo => this switch
    {
        MineGroup => "mine",
        CategoryGroup c => "category:" + c.Id,
        _ => "",
    };

    public static ListGroup? FromMemo(string memo) => memo switch
    {
        "mine" => Mine,
        var text when text.StartsWith("category:", StringComparison.Ordinal) => Category(text[9..]),
        _ => null,
    };
}

/// One group of the gallery with its lists, in order.
public sealed record ListSection(ListGroup Group, List<ListView> Lists);

/// A list or track that can be picked in a sheet. `ShownName` is what its row says under its heading; `Name` is what is searched.
public sealed record ListPickRow(ListSource Source, string Name, string ShownName, int Count)
{
    public string? ListID => Source is ListSource.List list ? list.Id : null;
}

/// One heading of a sheet's picker.
public sealed record ListPickGroup(ListGroup Group, string Title, List<ListPickRow> Rows);

/// How the gallery groups and orders lists. Pure, so the order is tested without a window.
public static class ListsGallery
{
    /// The categories that lead, in this order; any other follows in the catalog's order.
    public static readonly string[] Leading = ["dsa", "system-design", "build", "sql", "behavioural", "fundamentals"];

    /// Every category in the order the page shows them. `others` are ones the catalog doesn't name.
    public static List<string> CategoryOrder(List<CatalogRepository.Category> categories, IEnumerable<string> others)
    {
        var catalogOrder = categories.Select(c => c.Id).ToList();
        return [.. Leading, .. catalogOrder.Where(id => !Leading.Contains(id)), .. others.Where(id => !Leading.Contains(id) && !catalogOrder.Contains(id)).Order(StringComparer.Ordinal)];
    }

    /// The groups that have lists, in order, each with its lists in order. `category` names a catalog list's category (null for one across
    /// categories, which goes after the categories).
    public static List<ListSection> Groups(List<ListView> lists, List<CatalogRepository.Category> categories, Func<ListView, string?> category)
    {
        var mine = new List<ListView>();
        var byCategory = new Dictionary<string, List<ListView>>();
        var other = new List<ListView>();
        foreach (var list in lists)
        {
            switch (list.Kind)
            {
                case CatalogLists.Kind.Mine: mine.Add(list); break;
                // A company's questions are on its page.
                case CatalogLists.Kind.Company or CatalogLists.Kind.Plan: break;
                default:
                    if (category(list) is { } id)
                    {
                        if (!byCategory.TryGetValue(id, out var inCategory)) byCategory[id] = inCategory = [];
                        inCategory.Add(list);
                    }
                    else other.Add(list);
                    break;
            }
        }
        var order = CategoryOrder(categories, byCategory.Keys);
        var output = new List<ListSection>();
        if (mine.Count > 0) output.Add(new ListSection(ListGroup.Mine, mine));
        foreach (var id in order)
        {
            if (byCategory.TryGetValue(id, out var inCategory) && inCategory.Count > 0) output.Add(new ListSection(ListGroup.Category(id), Sorted(inCategory)));
        }
        if (other.Count > 0) output.Add(new ListSection(ListGroup.Category(""), Sorted(other)));
        return output;
    }

    private static List<ListView> Sorted(List<ListView> lists) => [.. lists.Order(Comparer<ListView>.Create(StarterFirst))];

    /// Fundamentals' lists repeat Explore's topics, so that heading starts folded. Every other starts open.
    public static bool StartsOpen(ListGroup group) => group != ListGroup.Category("fundamentals");

    /// What a row or card under this heading calls a list.
    public static string ShownName(string name, ListGroup group, string title) =>
        group is ListGroup.CategoryGroup { Id.Length: > 0 } ? ShortName(name, title) : name;

    /// "DSA", "System Design".
    public static string Title(ListGroup group, List<CatalogRepository.Category> categories) => group switch
    {
        ListGroup.MineGroup => "Your lists",
        ListGroup.CategoryGroup { Id.Length: 0 } => "Across categories",
        ListGroup.CategoryGroup c => categories.FirstOrDefault(x => x.Id == c.Id)?.Name ?? c.Id,
        _ => "",
    };

    /// A name under its own category's heading, without repeating the category: "System Design: Caching" is "Caching" under System Design.
    public static string ShortName(string name, string categoryName)
    {
        var prefix = categoryName + ":";
        if (!name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) return name;
        var rest = name[prefix.Length..].Trim();
        return rest.Length == 0 ? name : rest;
    }

    /// What can be picked, in the gallery's order, each category's lists and then its tracks. A track is a plain row like a list, and one a list
    /// of the category already stands for is left out: it has that list's name, or exactly its questions, which `sameQuestions` is asked only for a
    /// list of the track's size. Rows with no questions are left out unless `keeping` names them.
    public static List<ListPickGroup> PickGroups(
        List<ListView> lists, List<CatalogRepository.Track> tracks, List<CatalogRepository.Category> categories, Func<ListView, string?> category,
        Func<ListView, int> count, Func<CatalogRepository.Track, ListView, bool>? sameQuestions = null, string? excluding = null, string? keeping = null)
    {
        sameQuestions ??= (_, _) => false;
        var sections = Groups([.. lists.Where(l => l.Id != excluding)], categories, category);
        var tracksByCategory = tracks.Where(t => t.Count > 0).GroupBy(t => t.CategoryID).ToDictionary(g => g.Key, g => g.ToList());
        var named = sections.Select(s => s.Group).OfType<ListGroup.CategoryGroup>().Where(g => g.Id.Length > 0).Select(g => g.Id);
        var order = new List<ListGroup> { ListGroup.Mine };
        order.AddRange(CategoryOrder(categories, named.Concat(tracksByCategory.Keys).Distinct()).Select(ListGroup.Category));
        order.Add(ListGroup.Category(""));
        var output = new List<ListPickGroup>();
        foreach (var group in order)
        {
            var title = Title(group, categories);
            var views = sections.FirstOrDefault(s => s.Group == group)?.Lists ?? [];
            var counted = views.Select(v => (View: v, Total: count(v))).ToList();
            var rows = new List<ListPickRow>();
            foreach (var (view, total) in counted)
            {
                if (total > 0 || view.Id == keeping) rows.Add(new ListPickRow(new ListSource.List(view.Id), view.Name, ShownName(view.Name, group, title), total));
            }
            if (group is ListGroup.CategoryGroup category2)
            {
                var names = views.SelectMany(v => new[] { v.Name, ShortName(v.Name, title) }).ToList();
                foreach (var track in tracksByCategory.GetValueOrDefault(category2.Id) ?? [])
                {
                    if (names.Any(n => ListMaking.SameName(n, track.Name))) continue;
                    if (counted.Any(c => c.Total == track.Count && sameQuestions(track, c.View))) continue;
                    rows.Add(new ListPickRow(new ListSource.Track(track.Id), track.Name, track.Name, track.Count));
                }
            }
            if (rows.Count > 0) output.Add(new ListPickGroup(group, title, rows));
        }
        return output;
    }

    /// `groups` narrowed to what holds what was typed, without the groups left empty. A row is searched as it is seen: its short name and the
    /// heading above it, so "dsa" keeps every DSA list and "system hld" finds HLD Core. Names that hold the words come first.
    public static List<ListPickGroup> Filtered(List<ListPickGroup> groups, string query)
    {
        var words = CatalogRepository.SearchWords(query);
        if (words.Count == 0) return groups;
        var output = new List<ListPickGroup>();
        foreach (var group in groups)
        {
            var rows = CatalogRepository.ClosestNamesFirst(group.Rows, words, r => r.ShownName, keepingOthers: true)
                .Where(r => CatalogRepository.NameMatchOf(r.ShownName + " " + group.Title, words) is not null).ToList();
            if (rows.Count > 0) output.Add(new ListPickGroup(group.Group, group.Title, rows));
        }
        return output;
    }

    /// Within a category the curated starters lead: the hand-picked paths, smallest first (each takes in the one before), then the starter, core
    /// or complete list they lead up to, then the rest by name.
    public static int StarterFirst(ListView a, ListView b)
    {
        var (ra, rb) = (StarterRank(a), StarterRank(b));
        if (ra != rb) return ra.CompareTo(rb);
        if (ra == 0 && a.List.AllItems.Count != b.List.AllItems.Count) return a.List.AllItems.Count.CompareTo(b.List.AllItems.Count);
        return string.Compare(a.Name, b.Name, CultureInfo.CurrentCulture, CompareOptions.NumericOrdering | CompareOptions.IgnoreCase);
    }

    public static int StarterRank(ListView list)
    {
        if (list.List.Kind == CatalogLists.Kind.Path) return 0;
        if (new[] { "-starter", "-core", "-complete" }.Any(s => list.Id.EndsWith(s, StringComparison.Ordinal))) return 1;
        return 2;
    }
}

public sealed partial class AppModel
{
    /// The category a catalog list's questions come from: the catalog says, or its first question does.
    public string? Category(ListView view)
    {
        if (view.List.Category is { Length: > 0 } category) return category;
        return view.List.AllItems.Count > 0 ? Entry(view.List.AllItems[0].Id)?.Category : null;
    }

    /// A curated list's name without the category that the words around it already give: "HLD Essential" under "System Design list".
    public string ShortName(ListView view)
    {
        if (view.Kind is not (CatalogLists.Kind.Path or CatalogLists.Kind.Classic) || Category(view) is not { } id) return view.Name;
        var name = Repo?.Categories().FirstOrDefault(c => c.Id == id)?.Name;
        return name is null ? view.Name : ListsGallery.ShortName(view.Name, name);
    }

    /// Everything New list and Add more lists offer. `excluding` is the list being added to.
    public List<ListPickGroup> ListPickGroups(string? excluding = null) =>
        ListsGallery.PickGroups(AllLists, ListSourceTracks, Repo?.Categories() ?? [], Category, QuestionCount, HoldsSameQuestions, excluding);

    private bool HoldsSameQuestions(CatalogRepository.Track track, ListView view)
    {
        if (Repo?.TrackSource(track.Id)?.QuestionIDs is not { } questions) return false;
        return questions.ToHashSet().SetEquals(view.List.AllItems.Select(i => i.Id));
    }

    /// "DSA list", "Loop plan", "Your list": what a list is, above its name.
    public string ListLabel(ListView view)
    {
        switch (view.Kind)
        {
            case CatalogLists.Kind.Mine: return "Your list";
            case CatalogLists.Kind.Plan: return "Loop plan";
            case CatalogLists.Kind.Company: return "Company list";
            default:
                var name = Category(view) is { } id ? Repo?.Categories().FirstOrDefault(c => c.Id == id)?.Name : null;
                return name is null ? "List" : $"{name} list";
        }
    }
}

public static class ShelfSize
{
    public const double MinimumWidth = 220;
    public const double Gap = 12;
    public const double ListHeight = 100;
}

/// A list's card on the Lists page: what it is on top, then how many questions and, once there are any, how many are done, at the bottom in
/// one place.
public sealed partial class ShelfCard : PlainButton
{
    private readonly Border face;

    public ShelfCard(int total, int done, Action open, UIElement top)
    {
        var count = Ui.Text(Format.Count(total, "question"), 12, Palette.Label2);
        var bottom = new Grid();
        bottom.Children.Add(count);
        if (HomeProgress.DoneWords(done) is { } words)
        {
            var doneText = Ui.Text(words, 12, Palette.Label3, mono: false);
            doneText.HorizontalAlignment = HorizontalAlignment.Right;
            bottom.Children.Add(doneText);
        }
        // A little done still shows as a little. Before anything is done its place stays, so the lines of neighbouring cards keep level.
        var bar = new FillBar(Math.Max(0.02, HomeProgress.Fraction(done, total)), 3) { Opacity = done > 0 ? 1 : 0 };
        var column = new Grid { RowSpacing = 6 };
        column.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        column.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        column.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        column.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        Grid.SetRow(bottom, 2);
        Grid.SetRow(bar, 3);
        column.Children.Add(top);
        column.Children.Add(bottom);
        column.Children.Add(bar);
        face = new Border
        {
            // The rim is inside the card's 15 and 13 points of padding, as SwiftUI's strokeBorder overlay is.
            Padding = new Thickness(14, 12, 14, 12), CornerRadius = new CornerRadius(10), Background = Palette.Raised, BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1), Child = column,
        };
        Content = face;
        Click += (_, _) => open();
        Hover.Track(this, (hovering, _) => face.Background = hovering ? Palette.Raised2 : Palette.Raised);
    }
}

public sealed partial class ListCard : UserControl
{
    public ListCard(AppModel app, ListView list, string shownName)
    {
        var tally = app.Tally(list);
        var isGoal = app.Progress.Goal?.List == list.Id;
        var name = Ui.Text(shownName, 15, Palette.Label, FontWeights.Bold);
        name.CharacterSpacing = Font.Tracking(-0.2, 15);
        name.MaxLines = 2;
        name.TextWrapping = TextWrapping.Wrap;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        ToolTipService.SetToolTip(name, list.Name);
        var top = new Grid { ColumnSpacing = 6 };
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        top.Children.Add(name);
        if (isGoal || app.IsPinnedList(list.Id))
        {
            var mark = Ui.Image(isGoal ? "flag.fill" : "pin.fill", 9.5, isGoal ? Palette.AccentText : Palette.Label3);
            mark.Margin = new Thickness(0, 3, 0, 0);
            mark.VerticalAlignment = VerticalAlignment.Top;
            mark.Help(isGoal ? "Your goal" : "Pinned to the sidebar");
            Grid.SetColumn(mark, 1);
            top.Children.Add(mark);
        }
        var card = new ShelfCard(tally.Total, tally.Done, () => app.Open(new AppModel.Route.List(list.Id)), top) { Height = ShelfSize.ListHeight };
        AutomationProperties.SetName(card, isGoal ? $"{list.Name}, your goal" : list.Name);
        card.ContextFlyout = Menu(app, list, isGoal, card);
        Content = card;
        IsTabStop = false;
    }

    private static MenuFlyout Menu(AppModel app, ListView list, bool isGoal, FrameworkElement owner)
    {
        var menu = new MenuFlyout();
        MenuFlyoutItem Item(string text, Action action, bool needsSaving = false)
        {
            var item = new MenuFlyoutItem { Text = text, IsEnabled = !needsSaving || !app.ProgressIsReadOnly };
            item.Click += (_, _) => action();
            return item;
        }
        menu.Items.Add(Item("Open", () => app.Open(new AppModel.Route.List(list.Id))));
        if (!isGoal) menu.Items.Add(Item(app.IsPinnedList(list.Id) ? "Unpin from sidebar" : "Pin to sidebar", () => app.TogglePinnedList(list.Id)));
        menu.Items.Add(new MenuFlyoutSeparator());
        menu.Items.Add(Item("Duplicate…", () => app.ListSheet = new ListSheet.Duplicate(list.Id), true));
        menu.Items.Add(Item("Combine with other lists…", () => app.ListSheet = new ListSheet.Combine(With: list.Id), true));
        if (!isGoal && app.CanBeGoal(list))
        {
            menu.Items.Add(new MenuFlyoutSeparator());
            menu.Items.Add(Item("Make this my goal", () => app.ListSheet = new ListSheet.SetGoal(list.Id), true));
        }
        if (list.IsMine)
        {
            menu.Items.Add(new MenuFlyoutSeparator());
            menu.Items.Add(Item("Rename…", () => app.ListSheet = new ListSheet.Rename(list.Id), true));
            menu.Items.Add(Item("Delete…", () => { if (owner.XamlRoot is { } root) _ = DeleteListDialog.Show(app, list.Id, list.Name, root); }, true));
        }
        return menu;
    }
}
