using System.Globalization;
using System.Text.Json;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App;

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

/// How the gallery groups and orders lists. Pure, matching macOS and Windows 1:1.
public static class ListsGallery
{
    public static readonly string[] Leading = ["dsa", "system-design", "build", "sql", "behavioural", "fundamentals"];

    public static List<string> CategoryOrder(List<CatalogRepository.Category> categories, IEnumerable<string> others)
    {
        var catalogOrder = categories.Select(c => c.Id).ToList();
        return [.. Leading, .. catalogOrder.Where(id => !Leading.Contains(id)), .. others.Where(id => !Leading.Contains(id) && !catalogOrder.Contains(id)).Order(StringComparer.Ordinal)];
    }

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
            if (byCategory.TryGetValue(id, out var inCategory) && inCategory.Count > 0) output.Add(new ListSection(ListGroup.Category(id), Sorted(inCategory)));
        if (other.Count > 0) output.Add(new ListSection(ListGroup.Category(""), Sorted(other)));
        return output;
    }

    private static List<ListView> Sorted(List<ListView> lists) => [.. lists.Order(Comparer<ListView>.Create(StarterFirst))];

    public static bool StartsOpen(ListGroup group) => group != ListGroup.Category("fundamentals");

    public static string ShownName(string name, ListGroup group, string title) =>
        group is ListGroup.CategoryGroup { Id.Length: > 0 } ? ShortName(name, title) : name;

    public static string Title(ListGroup group, List<CatalogRepository.Category> categories) => group switch
    {
        ListGroup.MineGroup => "Your lists",
        ListGroup.CategoryGroup { Id.Length: 0 } => "Across categories",
        ListGroup.CategoryGroup c => categories.FirstOrDefault(x => x.Id == c.Id)?.Name ?? c.Id,
        _ => "",
    };

    public static string ShortName(string name, string categoryName)
    {
        var prefix = categoryName + ":";
        if (!name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) return name;
        var rest = name[prefix.Length..].Trim();
        return rest.Length == 0 ? name : rest;
    }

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
                if (total > 0 || view.Id == keeping) rows.Add(new ListPickRow(new ListSource.List(view.Id), view.Name, ShownName(view.Name, group, title), total));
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
    public string? Category(ListView view)
    {
        if (view.List.Category is { Length: > 0 } category) return category;
        return view.List.AllItems.Count > 0 ? Entry(view.List.AllItems[0].Id)?.Category : null;
    }

    public string ShortName(ListView view)
    {
        if (view.Kind is not (CatalogLists.Kind.Path or CatalogLists.Kind.Classic) || Category(view) is not { } id) return view.Name;
        var name = Repo?.Categories().FirstOrDefault(c => c.Id == id)?.Name;
        return name is null ? view.Name : ListsGallery.ShortName(view.Name, name);
    }

    public List<ListPickGroup> ListPickGroups(string? excluding = null) =>
        ListsGallery.PickGroups(AllLists, ListSourceTracks, Repo?.Categories() ?? [], Category, QuestionCount, HoldsSameQuestions, excluding);

    private bool HoldsSameQuestions(CatalogRepository.Track track, ListView view)
    {
        if (Repo?.TrackSource(track.Id)?.QuestionIDs is not { } questions) return false;
        return questions.ToHashSet().SetEquals(view.List.AllItems.Select(i => i.Id));
    }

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

/// A list's questions as a tree of sections, built from the placements in order.
public static class ListOutline
{
    public sealed class Node(string id, string name, int depth)
    {
        public string Id { get; } = id;
        public string Name { get; } = name;
        public int Depth { get; set; } = depth;
        public List<Node> Children { get; set; } = [];
        public List<ListPlacement> Items { get; set; } = [];
        public string? Skipped { get; set; }
        public List<ListPlacement> AllItems => [.. Items, .. Children.SelectMany(c => c.AllItems)];

        public Node Raised() => new(Id, Name, Depth - 1) { Children = [.. Children.Select(c => c.Raised())], Items = Items };
    }

    public static Node Tree(IEnumerable<ListPlacement> placements, string? under = null)
    {
        var root = new Node("", "", 0);
        static void Insert(ListPlacement placement, Node node, int level)
        {
            if (level >= placement.Groups.Count) { node.Items.Add(placement); return; }
            var name = placement.Groups[level];
            var childID = node.Id + "/" + name;
            var child = node.Children.FirstOrDefault(c => c.Id == childID);
            if (child is null) node.Children.Add(child = new Node(childID, name, level + 1));
            Insert(placement, child, level + 1);
        }
        foreach (var placement in placements) Insert(placement, root, 0);
        if (under is not null && root.Items.Count == 0 && root.Children.Count == 1 && string.Equals(root.Children[0].Name, under, StringComparison.OrdinalIgnoreCase))
        {
            var sole = root.Children[0];
            return new Node("", "", 0) { Children = [.. sole.Children.Select(c => c.Raised())], Items = sole.Items, Skipped = sole.Id };
        }
        return root;
    }

    public abstract record Content;
    public sealed record SectionContent(Node Node, bool Open) : Content;
    public sealed record QuestionContent(ListPlacement Placement, Node? Section, bool EndsRun) : Content;

    public sealed class Line(Content content)
    {
        public Content Content { get; } = content;

        public string Id => Content switch
        {
            SectionContent s => "section:" + s.Node.Id,
            QuestionContent q => QuestionID(q.Placement.Item.Id, q.Placement.Groups),
            _ => "",
        };

        public static string QuestionID(string id, List<string> groups) => "question:" + string.Join("/", groups) + ":" + id;
    }

    public sealed class Row(List<Line> lines)
    {
        public List<Line> Lines { get; } = lines;
        public string Id => Lines[0].Id;
        public bool EndsRun => Lines.LastOrDefault()?.Content is QuestionContent { EndsRun: true };
        public bool Holds(string line) => Lines.Any(l => l.Id == line);
    }

    public static List<Row> Rows(List<Line> lines, int columns)
    {
        static string? SectionOf(Line line) => line.Content is QuestionContent q ? q.Section?.Id ?? "" : null;
        var rows = new List<Row>();
        foreach (var line in lines)
        {
            if (rows.Count > 0 && rows[^1].Lines.Count < columns && SectionOf(line) is { } own && SectionOf(rows[^1].Lines[0]) is { } theirs && own == theirs)
                rows[^1].Lines.Add(line);
            else
                rows.Add(new Row([line]));
        }
        return rows;
    }

    public static List<Line> Lines(Node root, Func<ListPlacement, bool> isVisible, Func<Node, bool> isOpen)
    {
        List<Line> Questions(Node node, Node? section)
        {
            var shown = node.Items.Where(isVisible).ToList();
            return [.. shown.Select((placement, i) => new Line(new QuestionContent(placement, section, i == shown.Count - 1)))];
        }
        List<Line> Section(Node node)
        {
            if (!node.AllItems.Any(isVisible)) return [];
            var open = isOpen(node);
            var head = new Line(new SectionContent(node, open));
            return open ? [head, .. Questions(node, node), .. node.Children.SelectMany(Section)] : [head];
        }
        return [.. Questions(root, null), .. root.Children.SelectMany(Section)];
    }

    public static Dictionary<string, int> Numbers(List<ListPlacement> list)
    {
        var output = new Dictionary<string, int>();
        if (HasSections(list)) return output;
        for (var i = 0; i < list.Count; i++) output.TryAdd(list[i].Item.Id, i + 1);
        return output;
    }

    public static bool HasSections(List<ListPlacement> placements) => placements.Any(p => p.Groups.Count > 0);

    public static bool ForgetsFolds(ListFolding folding, List<ListPlacement> placements) =>
        placements.Count > 0 && !HasSections(placements) && !folding.IsClear;

    public static HashSet<string> Path(List<string> groups)
    {
        var output = new HashSet<string>();
        var id = "";
        foreach (var name in groups)
        {
            id += "/" + name;
            output.Add(id);
        }
        return output;
    }
}

/// Which sections the person folded or opened.
public sealed class ListFolds
{
    public HashSet<string> Opened { get; set; } = [];
    public HashSet<string> Closed { get; set; } = [];

    public bool IsOpen(string id, bool fallback)
    {
        if (Closed.Contains(id)) return false;
        if (Opened.Contains(id)) return true;
        return fallback;
    }

    public void Set(string id, bool open, bool fallback)
    {
        Opened.Remove(id);
        Closed.Remove(id);
        if (open == fallback) return;
        if (open) Opened.Add(id); else Closed.Add(id);
    }

    public bool IsEmpty => Opened.Count == 0 && Closed.Count == 0;
    public ListFolds Copy() => new() { Opened = [.. Opened], Closed = [.. Closed] };
    public bool Same(ListFolds other) => Opened.SetEquals(other.Opened) && Closed.SetEquals(other.Closed);
}

/// How a list is folded on screen.
public sealed class ListFolding(ListFolds remembered, bool? all)
{
    public ListFolds Remembered { get; set; } = remembered;
    public bool? All { get; set; } = all;
    public bool IsClear => Remembered.IsEmpty && All is null;

    public bool IsOpen(string id, bool rule, bool holdsCard = false) => holdsCard || Remembered.IsOpen(id, All ?? rule);
    public void Set(string id, bool open, bool rule) => Remembered.Set(id, open, All ?? rule);

    public void FoldAll(bool open)
    {
        Remembered = new ListFolds();
        All = open;
    }

    public bool AllOpen(IEnumerable<string> ids, Func<string, bool> rule, Func<string, bool>? holdsCard = null) =>
        ids.All(id => IsOpen(id, rule(id), holdsCard?.Invoke(id) ?? false));
}

/// Where folds are kept: a preference of this PC, remembered across launches (`settings.json`).
public sealed class ListFoldMemory(string key, LocalDefaults settings)
{
    public string Key { get; } = key;

    public static ListFoldMemory List(string id, LocalDefaults settings) => new("lists.folds." + id, settings);
    public static ListFoldMemory Gallery(LocalDefaults settings) => new("lists.galleryFolds", settings);

    public ListFolds Load()
    {
        var folds = new ListFolds();
        if (settings.Get(Key) is not { } text) return folds;
        try
        {
            using var document = JsonDocument.Parse(text);
            foreach (var id in document.RootElement.GetProperty("opened").EnumerateArray()) if (id.GetString() is { } s) folds.Opened.Add(s);
            foreach (var id in document.RootElement.GetProperty("closed").EnumerateArray()) if (id.GetString() is { } s) folds.Closed.Add(s);
        }
        catch { return new ListFolds(); }
        return folds;
    }

    public void Save(ListFolds folds)
    {
        if (folds.IsEmpty) { Forget(); return; }
        using var stream = new MemoryStream();
        using (var json = new Utf8JsonWriter(stream))
        {
            json.WriteStartObject();
            json.WriteStartArray("opened");
            foreach (var id in folds.Opened.Order(StringComparer.Ordinal)) json.WriteStringValue(id);
            json.WriteEndArray();
            json.WriteStartArray("closed");
            foreach (var id in folds.Closed.Order(StringComparer.Ordinal)) json.WriteStringValue(id);
            json.WriteEndArray();
            json.WriteEndObject();
        }
        settings.Set(Key, System.Text.Encoding.UTF8.GetString(stream.ToArray()));
    }

    public void Forget() => settings.Set(Key, null);
}

/// A section's row: a chevron, its name and how much of it is done.
public sealed class ListSectionRow : PlainButton
{
    public ListSectionRow(string name, int solved, int total, bool open, bool top, Action toggle)
    {
        var done = total > 0 && solved == total;
        var chevron = Ui.Image("chevron.right", 10, Palette.Label3);
        chevron.FontWeight = FontWeight.Bold;
        chevron.Width = 12;
        chevron.RenderTransformOrigin = RelativePoint.Center;
        chevron.RenderTransform = new RotateTransform(open ? 90 : 0);

        var title = Ui.Text(name, top ? 13.5 : 13, done ? Palette.Label3 : Palette.Label, top ? FontWeight.Bold : FontWeight.Medium);
        title.MaxLines = 1;
        title.TextTrimming = TextTrimming.CharacterEllipsis;
        title.VerticalAlignment = VerticalAlignment.Center;

        var count = Ui.Text($"{solved:N0} of {total:N0}", 11, done ? Palette.Positive : Palette.Label3, mono: true);
        count.VerticalAlignment = VerticalAlignment.Center;
        var bar = new FillBar(total == 0 ? 0 : (double)solved / total, 3) { Width = 90, VerticalAlignment = VerticalAlignment.Center };

        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(title, 1);
        Grid.SetColumn(count, 2);
        Grid.SetColumn(bar, 3);
        row.Children.Add(chevron);
        row.Children.Add(title);
        row.Children.Add(count);
        row.Children.Add(bar);

        var face = new Border
        {
            Height = top ? 38 : 34,
            Padding = new Thickness(9, 0, 9, 0),
            CornerRadius = new CornerRadius(7),
            Background = top ? Palette.Raised : Brushes.Transparent,
            Child = row,
        };
        Content = face;
        Click += (_, _) => toggle();
        AutomationProperties.SetName(this, $"{(open ? "Collapse" : "Expand")} {name}");
        Hover.Track(this, (hovering, _) => face.Background = hovering ? Palette.Raised2 : top ? Palette.Raised : Brushes.Transparent);
    }
}
