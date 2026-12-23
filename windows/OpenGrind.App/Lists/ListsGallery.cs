using System.Globalization;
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

    /// The lists for one kind of round, by the name `shared/home.json` gives them.
    public sealed record RoundGroup(string Name) : ListGroup;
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

    /// What New list and Bring in another list offer: your lists, newest first, then every curated list under its round, as the Lists page
    /// has them. A track no list stands for is a row of its round too. What no round takes goes last, so nothing on offer is lost.
    public static List<ListPickGroup> RoundPickGroups(
        List<ListView> lists, List<CatalogRepository.Track> tracks, HomeFile file, List<HomeFile.Round> tabs, Func<ListView, string?> category,
        Func<ListView, string> shownName, Func<ListView, int> count, Func<CatalogRepository.Track, ListView, bool> sameQuestions, string? excluding = null)
    {
        var output = new List<ListPickGroup>();
        void Add(ListGroup group, string title, IEnumerable<ListPickRow> rows)
        {
            var filled = rows.Where(r => r.Count > 0).ToList();
            if (filled.Count > 0) output.Add(new ListPickGroup(group, title, filled));
        }
        ListPickRow Row(ListView list, string shown) => new(new ListSource.List(list.Id), list.Name, shown, count(list));

        Add(ListGroup.Mine, Title(ListGroup.Mine, []), lists.Where(l => l.IsMine && l.Id != excluding).Reverse().Select(l => Row(l, l.Name)));

        // A company's questions are on its page.
        var curated = lists.Where(l => l.Kind is not (CatalogLists.Kind.Mine or CatalogLists.Kind.Company or CatalogLists.Kind.Plan)).DistinctBy(l => l.Id).ToList();
        var byId = curated.ToDictionary(l => l.Id);
        var repeated = new HashSet<string>();
        var (open, folded) = file.GroupsOf([.. curated.Select(l => (l.Id, category(l)))], tabs, (list, other) =>
        {
            var same = byId[list].Items.Select(i => i.Id).ToHashSet().SetEquals(byId[other].Items.Select(i => i.Id));
            if (same) repeated.Add(list);
            return same;
        });

        var free = tracks.Where(track => track.Count > 0
            && !curated.Any(l => category(l) == track.CategoryID && (ListMaking.SameName(l.Name, track.Name) || ListMaking.SameName(shownName(l), track.Name)))
            && !curated.Any(l => count(l) == track.Count && sameQuestions(track, l))).ToList();
        string? HomeOf(CatalogRepository.Track track) =>
            file.RoundOf(track.CategoryID, track.Id) is { } round ? file.Groups.Concat(file.Folded).FirstOrDefault(g => g.Rounds.Contains(round.Id))?.Name : null;
        var byHome = free.ToLookup(HomeOf);
        IEnumerable<ListPickRow> Tracks(string? home) => byHome[home].Select(t => new ListPickRow(new ListSource.Track(t.Id), t.Name, t.Name, t.Count));
        void AddRound(HomeFile.Group group, bool withLists) => Add(new ListGroup.RoundGroup(group.Name), group.Name,
            (withLists ? group.Lists.Select(id => Row(byId[id], shownName(byId[id]))) : []).Concat(Tracks(group.Name)));

        var filled = open.Concat(folded).Select(g => g.Name).ToHashSet();
        foreach (var group in open) AddRound(group, withLists: true);
        foreach (var group in file.Groups.Where(g => !filled.Contains(g.Name))) AddRound(group, withLists: false);
        foreach (var group in folded) AddRound(group, withLists: true);
        foreach (var group in file.Folded.Where(g => !filled.Contains(g.Name))) AddRound(group, withLists: false);

        var placed = open.Concat(folded).SelectMany(g => g.Lists).ToHashSet();
        Add(ListGroup.Category(""), Title(ListGroup.Category(""), []),
            curated.Where(l => !placed.Contains(l.Id) && !repeated.Contains(l.Id)).Select(l => Row(l, shownName(l))).Concat(Tracks(null)));
        return output;
    }

    /// `groups` narrowed to what holds what was typed, without the groups left empty. A row is searched as it is seen: its short name and the
    /// heading above it, so "coding" keeps every Coding list and "system hld" finds HLD Core. Names that hold the words come first.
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

#if !OG_PURE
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

    /// Everything New list and Bring in another list offer. `excluding` is the list being added to.
    public List<ListPickGroup> ListPickGroups(string? excluding = null) =>
        ListsGallery.RoundPickGroups(AllLists, ListSourceTracks, HomeFile.Shared, HomeFile.Shared.TabsFor(Settings.Preparing), Category, ShortName, QuestionCount,
            HoldsSameQuestions, excluding);

    private bool HoldsSameQuestions(CatalogRepository.Track track, ListView view)
    {
        if (Repo?.TrackSource(track.Id)?.QuestionIDs is not { } questions) return false;
        return questions.ToHashSet().SetEquals(view.List.AllItems.Select(i => i.Id));
    }

    /// "Coding list", "Loop plan", "Your list": what a list is, above its name.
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
    /// The rounds a list is for, in words: the one a curated list belongs to, else those its questions fall in. Empty with no questions.
    /// `rounds` is each question's round (`QuestionRounds`).
    public string RoundWords(ListView list, IReadOnlyDictionary<string, string> rounds)
    {
        if (!list.IsMine && HomeFile.Shared.Rounds.FirstOrDefault(r => r.Lists.Contains(list.Id)) is { } round) return round.Name;
        var parts = RoundTally.Of(list.Items.Select(i => i.Id), id => rounds.GetValueOrDefault(id), _ => false);
        return HomeFile.Joined([.. parts.Select(p => HomeFile.Shared.RoundOf(p.Round)?.Name).OfType<string>()]);
    }
}
#endif
