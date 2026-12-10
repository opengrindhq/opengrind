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

/// A heading on the Lists gallery: Your lists, a category, or Across categories.
public abstract record ListGroup
{
    public sealed record MineGroup : ListGroup;
    public sealed record CategoryGroup(string Id) : ListGroup;

    public static readonly ListGroup Mine = new MineGroup();
    public static ListGroup Category(string id) => new CategoryGroup(id);

    public string Key => this switch
    {
        MineGroup => "mine",
        CategoryGroup c => "cat:" + c.Id,
        _ => "",
    };
}

public sealed record ListSection(ListGroup Group, List<ListView> Lists);

public sealed record ListPickRow(ListSource Source, string Name, string ShownName, int Questions);

public sealed record ListPickGroup(ListGroup Group, string Title, List<ListPickRow> Rows);

/// Pure grouping, ordering, and short-naming logic shared by the Lists screen, pickers, sidebar, and goal page.
public static class ListsGallery
{
    public static List<string> CategoryOrder(List<CatalogRepository.Category> categories, IEnumerable<string> ids)
    {
        var present = ids.ToHashSet();
        var ordered = categories.Select(c => c.Id).Where(present.Contains).ToList();
        ordered.AddRange(present.Where(id => !ordered.Contains(id)).Order(StringComparer.Ordinal));
        return ordered;
    }

    public static List<ListSection> Groups(List<ListView> lists, List<CatalogRepository.Category> categories, Func<ListView, string?> category)
    {
        var mine = lists.Where(l => l.IsMine).ToList();
        var byCategory = new Dictionary<string, List<ListView>>();
        foreach (var list in lists.Where(l => !l.IsMine))
        {
            var key = category(list) ?? "";
            if (!byCategory.TryGetValue(key, out var bucket)) byCategory[key] = bucket = [];
            bucket.Add(list);
        }
        var output = new List<ListSection>();
        if (mine.Count > 0) output.Add(new ListSection(ListGroup.Mine, Sorted(mine)));
        foreach (var id in CategoryOrder(categories, byCategory.Keys.Where(k => k.Length > 0)))
            output.Add(new ListSection(ListGroup.Category(id), Sorted(byCategory[id])));
        if (byCategory.TryGetValue("", out var across) && across.Count > 0)
            output.Add(new ListSection(ListGroup.Category(""), Sorted(across)));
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
}

/// Tree of sections, flattened rows, fold state, and Avalonia section header row for Lists & ListDetailView.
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

    public static List<Line> Lines(Node root, Func<Node, bool> isOpen)
    {
        var output = new List<Line>();
        void EmitItems(List<ListPlacement> items, Node? section)
        {
            for (var i = 0; i < items.Count; i++)
                output.Add(new Line(new QuestionContent(items[i], section, i == items.Count - 1)));
        }
        void Walk(Node node)
        {
            var open = isOpen(node);
            output.Add(new Line(new SectionContent(node, open)));
            if (!open) return;
            EmitItems(node.Items, node);
            foreach (var child in node.Children) Walk(child);
        }
        EmitItems(root.Items, null);
        foreach (var child in root.Children) Walk(child);
        return output;
    }

    public static List<Node> AllSections(Node root)
    {
        var output = new List<Node>();
        void Walk(Node node)
        {
            output.Add(node);
            foreach (var child in node.Children) Walk(child);
        }
        foreach (var child in root.Children) Walk(child);
        return output;
    }
}

public sealed class ListFolds
{
    public HashSet<string> Opened { get; } = [];
    public HashSet<string> Closed { get; } = [];
    public bool? All { get; set; }

    public bool IsEmpty => Opened.Count == 0 && Closed.Count == 0 && All is null;

    public bool IsOpen(string id, bool defaultOpen, bool holdsCard = false)
    {
        if (holdsCard) return true;
        if (Opened.Contains(id)) return true;
        if (Closed.Contains(id)) return false;
        return All ?? defaultOpen;
    }

    public void Set(string id, bool open, bool defaultOpen)
    {
        Opened.Remove(id);
        Closed.Remove(id);
        if (open != (All ?? defaultOpen))
        {
            if (open) Opened.Add(id);
            else Closed.Add(id);
        }
    }

    public void SetAll(bool open)
    {
        Opened.Clear();
        Closed.Clear();
        All = open;
    }

    public bool AllOpen(IEnumerable<string> ids, Func<string, bool> rule, Func<string, bool>? holdsCard = null) =>
        ids.All(id => IsOpen(id, rule(id), holdsCard?.Invoke(id) ?? false));
}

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
