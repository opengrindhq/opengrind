using OpenGrind.Dossier;

namespace OpenGrind.Session;

/// Something a list of your own can be made from: another list of any kind, or a whole track, such as Build.
public abstract record ListSource
{
    public sealed record List(string Id) : ListSource;
    public sealed record Track(string Id) : ListSource;
}

/// Copies questions into a list of your own. A copy is taken at that moment and never follows its source.
/// A list holds two levels of sections at most (`my_list_item`), and a section's name is what joins its rows, so names in one
/// level never repeat: a new section with a name already there is the same section.
///
/// `Adding` and `Removing` never change the list they are given: the list returned is a copy (Swift copies the struct).
public static class ListMaking
{
    /// A source as read now: its name, the questions outside any section and its sections.
    public sealed record Source
    {
        public string Name { get; set; }
        public List<CatalogLists.Item> Items { get; set; }
        public List<CatalogLists.Group> Groups { get; set; }

        public Source(string name, List<CatalogLists.Item>? items = null, List<CatalogLists.Group>? groups = null)
        {
            Name = name; Items = items ?? []; Groups = groups ?? [];
        }

        /// Every question in the source, in order, a repeated one repeated.
        public List<string> QuestionIDs => [.. Placed.Select(p => p.Item.Id)];

        /// Every question in order, with the names of the sections it sits under.
        public List<(CatalogLists.Item Item, List<string> Trail)> Placed
        {
            get
            {
                static List<(CatalogLists.Item Item, List<string> Trail)> Walk(CatalogLists.Group group, List<string> trail)
                {
                    List<string> here = [.. trail, group.Name];
                    return [.. (group.Items ?? []).Select(item => (item, here)), .. (group.Groups ?? []).SelectMany(g => Walk(g, here))];
                }
                return [.. Items.Select(item => (item, new List<string>())), .. Groups.SelectMany(g => Walk(g, []))];
            }
        }

        /// From questions in order, each with the sections it sits under. A third level folds into the second.
        public Source(string name, List<(CatalogLists.Item Item, List<string> Trail)> placed)
        {
            var items = new List<CatalogLists.Item>();
            var groups = new List<CatalogLists.Group>();
            foreach (var (item, trail) in placed)
            {
                if (trail.Count == 0) { items.Add(item); continue; }
                Place(item, trail, groups);
            }
            Name = name; Items = items; Groups = groups;
        }
    }

    /// Where a question lands, decided once for a whole adding. With no way to tell categories apart a question keeps its sections.
    private sealed class Placing
    {
        public readonly Func<string, string?>? CategoryOf;
        /// True when a list that starts empty gets more than one category.
        private readonly bool freshSpansCategories;
        private readonly bool listIsEmpty;
        /// The one category the list holds; null when it holds several, or none it can name.
        private readonly string? onlyCategory;

        public Placing(IReadOnlyList<Source> sources, CatalogLists.List list, Func<string, string?>? categoryOf)
        {
            CategoryOf = categoryOf;
            var had = list.AllItems.Select(i => i.Id).ToList();
            listIsEmpty = had.Count == 0;
            var inList = had.Select(id => categoryOf?.Invoke(id)).OfType<string>().ToHashSet();
            onlyCategory = inList.Count == 1 ? inList.First() : null;
            var seen = new HashSet<string>(had);
            var fresh = sources.SelectMany(s => s.QuestionIDs).Where(seen.Add).ToList();
            freshSpansCategories = fresh.Select(id => categoryOf?.Invoke(id)).OfType<string>().ToHashSet().Count > 1;
        }

        /// The category heading a question goes under, null when it goes in with the sections it has.
        public string? Heading(string id)
        {
            if (CategoryOf?.Invoke(id) is not { } category) return null;
            var wraps = listIsEmpty ? freshSpansCategories : category != onlyCategory;
            return wraps ? category : null;
        }

        /// The source's sections under a heading: a heading already there isn't repeated, so a combined list can be combined again.
        public List<string> Below(string heading, List<string> trail) =>
            trail.Count > 0 && trail[0] == heading ? [.. trail.Skip(1)] : trail;

        public List<string> Path(string id, List<string> trail)
        {
            if (Heading(id) is not { } heading) return [.. trail.Take(2)];
            return [heading, .. Below(heading, trail).Take(1)];
        }

        /// Whether putting this question under a heading loses one of its sections.
        public bool LosesSubTopic(string id, List<string> trail) =>
            Heading(id) is { } heading && Below(heading, trail).Count > 1;
    }

    /// An adding worked out before anything is placed: the sources in order, the list they go into and where each question lands.
    /// With no way to tell categories apart nothing is moved or named: a question keeps its sections, as for a duplicate.
    private sealed class Plan
    {
        public readonly IReadOnlyList<Source> Sources;
        public readonly CatalogLists.List Target;
        public readonly Placing Placing;
        /// The lists whose run becomes a section of their name, for the note.
        public readonly List<string> Named;

        public Plan(IReadOnlyList<Source> sources, CatalogLists.List list, Func<string, string?>? categoryOf)
        {
            if (categoryOf is not null && Regrouped(sources, list, categoryOf) is { } again) (sources, list) = again;
            var placing = new Placing(sources, list, categoryOf);
            Target = list;
            Placing = placing;
            if (categoryOf is null || !MakesSections(sources, list, placing)) { Sources = sources; Named = []; return; }
            // Questions left outside any section would sit above the sections with no heading and no number, neither a run nor a
            // section. A list with no sections of its own becomes one section, named after it, or joins the section
            // named for its category where the list has one. A source with sections and questions outside them keeps its own look.
            var sections = (list.Groups ?? []).Select(g => g.Name).ToHashSet();
            var seen = new HashSet<string>(list.AllItems.Select(i => i.Id));
            var named = new List<string>();
            Sources = [.. sources.Select(source =>
            {
                if (source.Groups.Count > 0)
                {
                    foreach (var id in source.QuestionIDs) seen.Add(id);
                    return source;
                }
                var namesItself = false;
                var placed = source.Items.Select(item =>
                {
                    var fresh = seen.Add(item.Id);
                    if (placing.Heading(item.Id) is not null) return (item, new List<string>());
                    if (placing.CategoryOf?.Invoke(item.Id) is { } category && sections.Contains(category)) return (item, [category]);
                    if (fresh) namesItself = true;
                    return (item, [source.Name]);
                }).ToList();
                if (namesItself) named.Add(source.Name);
                return new Source(source.Name, placed);
            })];
            Named = named;
        }

        /// Whether the list will have any section once the sources are in.
        private static bool MakesSections(IReadOnlyList<Source> sources, CatalogLists.List list, Placing placing)
        {
            if ((list.Groups ?? []).Count != 0) return true;
            var seen = new HashSet<string>(list.AllItems.Select(i => i.Id));
            return sources.SelectMany(s => s.Placed).Any(p => seen.Add(p.Item.Id) && placing.Path(p.Item.Id, p.Trail).Count != 0);
        }

        /// A list with no sections that is getting sections is made again as if combined from nothing, its own run first: under its
        /// category's heading when categories split it, or as a section named after it beside another list's sections. Left where they
        /// were its questions would sit with no heading above the new ones, which no longer reads as the run it was.
        /// Null when nothing new comes, or nothing new brings a section.
        private static (IReadOnlyList<Source>, CatalogLists.List)? Regrouped(IReadOnlyList<Source> sources, CatalogLists.List list, Func<string, string?>? categoryOf)
        {
            var own = list.Items ?? [];
            if ((list.Groups ?? []).Count != 0 || own.Count == 0) return null;
            var had = own.Select(i => i.Id).ToHashSet();
            if (!sources.SelectMany(s => s.QuestionIDs).Any(id => !had.Contains(id))) return null;
            var emptied = list with { Items = null };
            IReadOnlyList<Source> again = [new Source(list.Name, own), .. sources];
            return MakesSections(again, emptied, new Placing(again, emptied, categoryOf)) ? (again, emptied) : null;
        }
    }

    /// `list` with the sources added in order. A question already in it, or in an earlier source, is not added again. What is
    /// added keeps no core or stretch mark: `my_list_item` has no place for one. The list given is not changed.
    ///
    /// `categoryOf` names a question's category when sources are being combined. A list that starts empty and gets more than one
    /// category is grouped by category, then by each source's own top-level sections. One category needs no extra level. Added to
    /// a list that has questions, a question of the list's only category joins its sections and any other goes under its
    /// category's heading, so nothing already there moves. A list with no sections is the one exception (`Plan.Regrouped`). No
    /// question is left outside every section of a list that has some (`Plan`). Without `categoryOf`, as for a duplicate, a
    /// question keeps its sections.
    public static CatalogLists.List Adding(IReadOnlyList<Source> sources, CatalogLists.List list, Func<string, string?>? categoryOf = null)
    {
        var plan = new Plan(sources, list, categoryOf);
        var @out = CatalogListsCopy.Clone(plan.Target);
        var seen = new HashSet<string>(plan.Target.AllItems.Select(i => i.Id));
        var top = new List<CatalogLists.Item>();
        var groups = @out.Groups ?? [];
        foreach (var (item, trail) in plan.Sources.SelectMany(s => s.Placed))
        {
            if (!seen.Add(item.Id)) continue;
            var plain = new CatalogLists.Item(item.Id);
            if (plan.Placing.Heading(item.Id) is { } heading && !groups.Any(g => g.Name == heading))
            {
                groups.Insert(PlaceOfHeading(heading, groups), new CatalogLists.Group(heading));
            }
            var path = plan.Placing.Path(item.Id, trail);
            if (path.Count == 0) top.Add(plain); else Place(plain, path, groups);
        }
        if (top.Count > 0) @out.Items = [.. @out.Items ?? [], .. top];
        @out.Groups = groups.Count == 0 ? null : groups;
        return @out;
    }

    /// The section one question goes into on a list whose sections are all something else.
    private const string OwnSection = "Added";

    /// `list` with one question put in on its own, from its menu, its page or the list's finder. It goes where a list's question of its
    /// category would: into the run of a list with no sections, under its category's heading, or into a section of its own ("Added") beside
    /// topics. And it goes first there, so it is at the top of the page for whoever just added it: at the end of a long list it looked lost.
    /// The list given is not changed.
    public static CatalogLists.List AddingQuestion(string id, CatalogLists.List list, Func<string, string?>? categoryOf)
    {
        if (list.AllItems.Any(i => i.Id == id)) return list;
        var @out = Adding([new Source(OwnSection, [new CatalogLists.Item(id)])], list, categoryOf);
        if (@out.Items is { } run && run.FindIndex(i => i.Id == id) is >= 0 and var place)
        {
            var item = run[place];
            run.RemoveAt(place);
            run.Insert(0, item);
            return @out;
        }
        if (@out.Groups is not { } groups || groups.FindIndex(g => g.Items?.Any(i => i.Id == id) == true) is var at && at < 0) return @out;
        var group = groups[at];
        groups.RemoveAt(at);
        var added = new CatalogLists.Item(id);
        group.Items!.RemoveAll(i => i.Id == id);
        if (group.Groups is { Count: > 0 } topics)
        {
            // Beside topics a question with none would stand last, under "Other questions".
            var own = topics.Find(g => g.Name == OwnSection) ?? new CatalogLists.Group(OwnSection);
            topics.Remove(own);
            own.Items = [added, .. own.Items ?? []];
            topics.Insert(0, own);
            if (group.Items.Count == 0) group.Items = null;
        }
        else group.Items.Insert(0, added);
        // A section made for it, or for others like it, goes before the first that holds its category. No other section moves.
        var isOwn = group.Name == OwnSection || group.AllItems.Count() == 1;
        var first = isOwn && categoryOf?.Invoke(id) is { } category ? groups.FindIndex(g => g.AllItems.Any(i => categoryOf(i.Id) == category)) : -1;
        groups.Insert(first >= 0 && first < at ? first : at, group);
        return @out;
    }

    /// A new category heading goes before the first heading that comes after it in the categories' order, whatever order the lists were picked in.
    /// A section that isn't a category has no place in that order, and nothing already in the list moves.
    private static int PlaceOfHeading(string name, List<CatalogLists.Group> groups)
    {
        static int? Rank(string name)
        {
            var kinds = Enum.GetValues<WorkKind>();
            var at = Array.FindIndex(kinds, k => k.Title() == name);
            return at < 0 ? null : at;
        }
        if (Rank(name) is not { } own) return groups.Count;
        var found = groups.FindIndex(g => Rank(g.Name) is { } rank && rank > own);
        return found < 0 ? groups.Count : found;
    }

    /// Puts a question at a path of one or two section names, joining sections of those names.
    private static void Place(CatalogLists.Item item, List<string> path, List<CatalogLists.Group> groups)
    {
        List<CatalogLists.Group>? inner = path.Count > 1 ? [new CatalogLists.Group(path[1], [item])] : null;
        Merge(new CatalogLists.Group(path[0], inner is null ? [item] : null, inner), groups);
    }

    private static void Merge(CatalogLists.Group group, List<CatalogLists.Group> groups)
    {
        var at = groups.FindIndex(g => g.Name == group.Name);
        if (at < 0) { groups.Add(group); return; }
        if (group.Items is { } items)
        {
            if (groups[at].Items is null) groups[at].Items = items; else groups[at].Items!.AddRange(items);
        }
        if (group.Groups is not { } inner) return;
        var subs = groups[at].Groups ?? [];
        foreach (var sub in inner) Merge(sub, subs);
        groups[at].Groups = subs;
    }

    /// How many questions the sources bring, and how many of their entries are repeats of one already counted or, with `list`, already in it.
    public static (int Questions, int Repeats) Tally(IReadOnlyList<Source> sources, CatalogLists.List? addingTo = null)
    {
        var all = sources.SelectMany(s => s.QuestionIDs).ToList();
        var seen = new HashSet<string>(addingTo?.AllItems.Select(i => i.Id) ?? []);
        var fresh = all.Count(seen.Add);
        return (fresh, all.Count - fresh);
    }

    /// What a sheet says about a list that starts as a copy of `source`.
    public static string CopyNote(string source) => $"Later changes to {source} won't change your copy.";

    /// What a list made from these names is called until the person calls it something else.
    public static string SuggestedName(IReadOnlyList<string> names) => names.Count switch
    {
        0 => "",
        1 => $"{names[0]} copy",
        2 => $"{names[0]} + {names[1]}",
        _ => $"{names[0]} + {names[1]} + {names.Count - 2} more",
    };

    /// What combining these does to their sections, said before it is done. Null when it leaves them as they are.
    public static string? CombineNote(IReadOnlyList<Source> sources, CatalogLists.List? list = null, Func<string, string?>? categoryOf = null)
    {
        var plan = new Plan(sources, list ?? new CatalogLists.List("", "", CatalogLists.Kind.Mine, ""), categoryOf);
        var placing = plan.Placing;
        var seen = new HashSet<string>(plan.Target.AllItems.Select(i => i.Id));
        var fresh = plan.Sources.SelectMany(s => s.Placed).Where(p => seen.Add(p.Item.Id)).ToList();
        var named = plan.Named.Count == 0 ? null
            : plan.Named.Count == 1 ? "A list with no sections becomes a section with its name."
            : "Lists with no sections each become a section with their name.";
        // Sections are spoken of only where there are some: a list with none, such as an easiest-first one, has none to join.
        var headed = fresh.Select(p => (Heading: placing.Heading(p.Item.Id), Placed: p)).Where(h => h.Heading is not null).ToList();
        string? said;
        if (headed.Count > 0)
        {
            var keepsSections = headed.Any(h => placing.Below(h.Heading!, h.Placed.Trail).Count > 0);
            var loses = fresh.Any(p => placing.LosesSubTopic(p.Item.Id, p.Trail));
            said = (keepsSections ? "Grouped by category, then by each list's sections." : "Grouped by category.")
                + (loses ? " Sub-topics aren't kept, because a list has two levels." : "");
        }
        else
        {
            var withSections = sources.Count(s => s.Groups.Count > 0) + ((list?.Groups ?? []).Count == 0 ? 0 : 1);
            said = withSections > 1 ? "Sections with the same name become one." : null;
        }
        var words = new[] { said, named }.OfType<string>().ToList();
        return words.Count == 0 ? null : string.Join(" ", words);
    }

    /// `list` without a question, wherever it sits. A section left empty goes: an empty one can't be saved. The list given is not changed.
    public static CatalogLists.List Removing(string question, CatalogLists.List list)
    {
        static List<CatalogLists.Group>? Prune(List<CatalogLists.Group>? groups, string question)
        {
            var kept = new List<CatalogLists.Group>();
            foreach (var group in groups ?? [])
            {
                group.Items?.RemoveAll(i => i.Id == question);
                group.Groups = Prune(group.Groups, question);
                if (group.AllItems.Count != 0) kept.Add(group);
            }
            return kept.Count == 0 ? null : kept;
        }
        var @out = CatalogListsCopy.Clone(list);
        @out.Items?.RemoveAll(i => i.Id == question);
        @out.Groups = Prune(@out.Groups, question);
        return @out;
    }

    /// Two names are the same whatever their case or the spaces around them.
    public static bool SameName(string a, string b) => Key(a) == Key(b);

    /// `wanted`, or "wanted 2", "wanted 3", the first that isn't taken.
    public static string UniqueName(string wanted, IEnumerable<string> among)
    {
        var name = wanted.Trim();
        var keys = among.Select(Key).ToHashSet();
        if (!keys.Contains(Key(name))) return name;
        var n = 2;
        while (keys.Contains(Key($"{name} {n}"))) n++;
        return $"{name} {n}";
    }

    private static string Key(string name) => CatalogRepository.Fold(name.Trim());
}

/// What Swift's value types give `CatalogLists.List`, `Group` and `Item` for free: a copy that shares nothing, and `==` by content.
/// The records in `CatalogLists` are classes, so code that changes a list it was handed must clone it first.
public static class CatalogListsCopy
{
    public static CatalogLists.List Clone(CatalogLists.List list) =>
        list with { Groups = list.Groups?.Select(Clone).ToList(), Items = list.Items?.Select(Clone).ToList() };

    public static CatalogLists.Group Clone(CatalogLists.Group group) =>
        group with { Items = group.Items?.Select(Clone).ToList(), Groups = group.Groups?.Select(Clone).ToList() };

    public static CatalogLists.Item Clone(CatalogLists.Item item) => item with { };

    public static bool Same(CatalogLists.List a, CatalogLists.List b) =>
        a.Id == b.Id && a.Name == b.Name && a.Kind == b.Kind && a.Description == b.Description && a.Category == b.Category
        && Equals(a.RuleValue, b.RuleValue) && SameGroups(a.Groups, b.Groups) && SameItems(a.Items, b.Items);

    public static bool Same(CatalogLists.Group a, CatalogLists.Group b) =>
        a.Name == b.Name && SameGroups(a.Groups, b.Groups) && SameItems(a.Items, b.Items);

    /// Null and empty differ, as a Swift optional array does.
    public static bool SameItems(List<CatalogLists.Item>? a, List<CatalogLists.Item>? b) =>
        a is null || b is null ? a is null && b is null : a.SequenceEqual(b);

    public static bool SameGroups(List<CatalogLists.Group>? a, List<CatalogLists.Group>? b) =>
        a is null || b is null ? a is null && b is null : a.Count == b.Count && a.Zip(b).All(pair => Same(pair.First, pair.Second));
}
