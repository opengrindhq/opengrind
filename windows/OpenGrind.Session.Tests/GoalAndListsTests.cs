// Ported in part: the goal rows, the list copies and a company's sections. Left out: legacyFile (decodes progress.json, which is not ported;
// its AdoptActiveList part is AnActiveListFromAnOlderFileBecomesTheGoalsList in LocalProgressTests) and tally, which counts flash cards
// (no card marks on Windows yet); TallyWithMarksAndStories is its twin for what exists, and has no Swift name.
using System.Diagnostics;
using OpenGrind.Data;
using OpenGrind.Dossier;

namespace OpenGrind.Session.Tests;

/// One goal pointing at one list, what an older app's rows become, and copies of lists.
public class GoalAndListsTests
{
    private static readonly DateTimeOffset When = DateTimeOffset.FromUnixTimeSeconds(1_800_000_000);

    /// A user.db at the old rows: this file, not anyone's real one.
    private static UserStore OldFile(string directory, params string[] rows)
    {
        var store = UserProgressTests.Store(directory);
        foreach (var row in rows) store.Database!.Execute(row);
        return store;
    }

    // What an older app left

    [Fact]
    public void GoalKeepsItsList()
    {
        using var scratch = new Scratch();
        var user = OldFile(scratch.Url,
            "INSERT INTO goal (id, company_id, target_on, active_list, title) VALUES (1, 'amazon', '2026-12-01', 'dsa-essential-150', 'Amazon onsite')",
            "INSERT INTO pinned_list VALUES ('blind-75', 0), ('sql-core', 1)",
            "INSERT INTO follow VALUES ('amazon'), ('stripe')");
        var progress = new UserProgressStore(user).Load();
        Assert.True(progress.Goal?.Title == "Amazon onsite" && progress.Goal?.Company == "amazon" && progress.Goal?.List == "dsa-essential-150");
        Assert.NotNull(progress.Goal?.Date);
        Assert.Null(progress.LastList);
        Assert.Equal(["blind-75", "sql-core"], progress.PinnedLists);
        Assert.Equal(new HashSet<string> { "amazon", "stripe" }, progress.PinnedCompanies.ToHashSet());
    }

    [Fact]
    public void ActiveListAlone()
    {
        using var scratch = new Scratch();
        var user = OldFile(scratch.Url, "INSERT INTO goal (id, active_list) VALUES (1, 'blind-75')");
        var progress = new UserProgressStore(user).Load();
        Assert.Null(progress.Goal);
        Assert.Equal("blind-75", progress.LastList);
    }

    [Fact]
    public void RoundTrip()
    {
        using var scratch = new Scratch();
        var user = UserProgressTests.Store(scratch.Url);
        var progress = new LocalProgress
        {
            Goal = new LocalProgress.GoalType("Goal", null, "amazon", "swe", "mid", "plan-amazon--swe--mid"),
        };
        new UserProgressStore(user).Save(progress, new LocalProgress());
        user.Close();
        user = UserProgressTests.Store(scratch.Url);
        Assert.Equal(progress.Goal, new UserProgressStore(user).Load().Goal);

        var noGoal = progress with { Goal = null, LastList = "dsa-essential-150" };
        new UserProgressStore(user).Save(noGoal, progress);
        var read = new UserProgressStore(user).Load();
        Assert.True(read.Goal is null && read.LastList == "dsa-essential-150");

        var nothing = noGoal with { LastList = null };
        new UserProgressStore(user).Save(nothing, noGoal);
        Assert.Equal(0, user.Database!.ScalarInt("SELECT count(*) FROM goal"));
    }

    // One count

    [Fact]
    public void TallyWithMarksAndStories()
    {
        var kinds = new Dictionary<string, WorkKind>
        {
            ["a"] = WorkKind.Coding, ["b"] = WorkKind.Coding, ["s"] = WorkKind.Sql, ["d"] = WorkKind.SystemDesign, ["l"] = WorkKind.LowLevelDesign,
            ["st"] = WorkKind.Behavioural, ["c"] = WorkKind.Fundamentals, ["c2"] = WorkKind.Fundamentals,
        };
        var later = When.AddSeconds(3_600);
        var facts = new WorkFacts(
            new Dictionary<string, LocalProgress.Mark>
            {
                ["a"] = new(QuestionStatus.Solved, When), ["b"] = new(QuestionStatus.Attempted, When), ["s"] = new(QuestionStatus.SolvedWithHelp, later),
            },
            new Dictionary<string, DateTimeOffset> { ["st"] = later }, []);
        WorkKind? KindOf(string id) => kinds.TryGetValue(id, out var k) ? k : null;
        var ids = new[] { "a", "b", "a", "s", "d", "l", "st", "c", "c2", "missing" };
        var tally = WorkTally.Of(ids, KindOf, facts);
        Assert.Equal(8, tally.Total);
        Assert.Equal(3, tally.Done);
        Assert.True(tally[WorkKind.Coding].Done == 1 && tally[WorkKind.Coding].Total == 2);
        Assert.Equal(1, tally[WorkKind.Sql].Done);
        Assert.Equal(1, tally[WorkKind.Behavioural].Done);
        Assert.True(tally[WorkKind.Fundamentals].Done == 0 && tally[WorkKind.Fundamentals].Total == 2);
        Assert.Equal(1, tally[WorkKind.LowLevelDesign].Total);
        Assert.Equal(["Coding", "System design", "Low-level design", "SQL", "Behavioural", "CS basics"], tally.Kinds.Select(k => k.Kind.Title()).ToArray());
        Assert.Single(WorkTally.Of(["a"], KindOf, facts).Kinds);
        Assert.Equal(3.0 / 8, tally.Fraction);
        Assert.Equal(QuestionStatus.Attempted, facts.Status("b"));
        Assert.Equal(QuestionStatus.None, facts.Status("nothing"));
        Assert.True(facts.IsDone("st") && !facts.IsDone("b"));
    }

    [Fact]
    public void Kinds()
    {
        Assert.Equal(WorkKind.LowLevelDesign, WorkKindWords.Of("build", "design"));
        Assert.Equal(WorkKind.SystemDesign, WorkKindWords.Of("system-design", "design"));
        Assert.Equal(WorkKind.Sql, WorkKindWords.Of("sql", "query"));
        Assert.Equal(WorkKind.Behavioural, WorkKindWords.Of("behavioural", "story"));
        Assert.Equal(WorkKind.Fundamentals, WorkKindWords.Of("fundamentals", "card"));
        Assert.Equal(WorkKind.Coding, WorkKindWords.Of("dsa", "code"));
        Assert.Equal(WorkKind.Coding, WorkKindWords.Of("debug-review", "fix"));
        Assert.Equal("lowLevelDesign", WorkKind.LowLevelDesign.Id());
    }

    // Copies

    private static CatalogLists.Item Item(string id) => new(id);
    private static CatalogLists.List Empty => new("my-new", "New", CatalogLists.Kind.Mine, "");
    private static CatalogLists.Group Group(string name, List<CatalogLists.Item>? items = null, List<CatalogLists.Group>? groups = null) => new(name, items, groups);

    private static readonly Dictionary<string, string> Categories = new()
    {
        ["x"] = "Coding", ["y"] = "Coding", ["z"] = "Coding", ["w"] = "Coding", ["d1"] = "System design", ["d2"] = "System design", ["s"] = "SQL",
    };
    private static string? Category(string id) => Categories.GetValueOrDefault(id);

    private static string[]? GroupNames(List<CatalogLists.Group>? groups) => groups?.Select(g => g.Name).ToArray();
    private static string[]? Ids(List<CatalogLists.Item>? items) => items?.Select(i => i.Id).ToArray();
    private static string[][]? Runs(List<CatalogLists.Group>? groups) => groups?.Select(g => g.AllItems.Select(i => i.Id).ToArray()).ToArray();
    private static string[] S(params string[] values) => values;
    private static void AssertSame(CatalogLists.List expected, CatalogLists.List actual) => Assert.True(CatalogListsCopy.Same(expected, actual));

    [Fact]
    public void Duplicate()
    {
        var source = new ListMaking.Source(
            "DSA 100", [Item("top")],
            [Group("Arrays", [new CatalogLists.Item("two-sum", CatalogLists.Tier.Stretch)], [Group("Hash", [Item("anagrams")])])]);
        var made = ListMaking.Adding([source], Empty);
        Assert.Equal(S("top"), Ids(made.Items));
        Assert.Equal(S("Arrays"), GroupNames(made.Groups));
        Assert.Equal("Hash", made.Groups![0].Groups![0].Name);
        Assert.All(made.AllItems, i => Assert.Null(i.TierValue));
        Assert.Equal(CatalogLists.Tier.Stretch, source.Groups[0].Items![0].TierValue);
    }

    [Fact]
    public void HeadingOrder()
    {
        var dsa = new ListMaking.Source("A", [Item("x")]);
        var design = new ListMaking.Source("D", [Item("d1")]);
        var sql = new ListMaking.Source("S", [Item("s")]);
        var made = ListMaking.Adding([sql, design, dsa], Empty, Category);
        Assert.Equal(S("Coding", "System design", "SQL"), GroupNames(made.Groups));
        Assert.Equal([S("x"), S("d1"), S("s")], Runs(made.Groups));

        var two = ListMaking.Adding([dsa, sql], Empty, Category);
        Assert.Equal(S("Coding", "System design", "SQL"), GroupNames(ListMaking.Adding([design], two, Category).Groups));

        var older = Empty;
        older.Groups = [Group("SQL", [Item("s")]), Group("Coding", [Item("x")])];
        var kept = ListMaking.Adding([new ListMaking.Source("More", [Item("y")])], older, Category);
        Assert.Equal(S("SQL", "Coding"), GroupNames(kept.Groups));
    }

    [Fact]
    public void CombineAcross()
    {
        var dsa = new ListMaking.Source("DSA 100", groups: [Group("A", null, [Group("A1", [Item("x"), Item("y")]), Group("A2", [Item("z")])])]);
        var design = new ListMaking.Source("Design", [Item("x"), Item("d1")], [Group("Caching", [Item("d2")])]);
        var made = ListMaking.Adding([dsa, design], Empty, Category);
        Assert.Equal(S("Coding", "System design"), GroupNames(made.Groups));
        Assert.Equal(S("A"), GroupNames(made.Groups![0].Groups));
        Assert.Equal(S("x", "y", "z"), Ids(made.Groups[0].Groups![0].Items));
        Assert.Equal(S("d1"), Ids(made.Groups[1].Items));
        Assert.Equal(S("Caching"), GroupNames(made.Groups[1].Groups));
        Assert.Equal(S("x", "y", "z", "d1", "d2"), made.AllItems.Select(i => i.Id).ToArray());
    }

    [Fact]
    public void CombineWithin()
    {
        var one = new ListMaking.Source("One", groups: [Group("A", [Item("x")], [Group("A1", [Item("y")])])]);
        var two = new ListMaking.Source("Two", groups: [Group("A", [Item("z"), Item("x")])]);
        var made = ListMaking.Adding([one, two], Empty, Category);
        Assert.Equal(S("A"), GroupNames(made.Groups));
        Assert.Equal(S("x", "z"), Ids(made.Groups![0].Items));
        Assert.Equal(S("A1"), GroupNames(made.Groups[0].Groups));
    }

    [Fact]
    public void Recombine()
    {
        var combined = ListMaking.Adding(
            [new ListMaking.Source("D", groups: [Group("A", [Item("x")])]), new ListMaking.Source("S", groups: [Group("B", [Item("d1")])])], Empty, Category);
        var placed = combined.Groups!
            .SelectMany(top => (top.Groups ?? []).SelectMany(inner => (inner.Items ?? []).Select(i => (i, new List<string> { top.Name, inner.Name }))))
            .ToList();
        var source = new ListMaking.Source("Again", placed: placed);
        var more = new ListMaking.Source("SQL", groups: [Group("Joins", [Item("s")])]);
        var made = ListMaking.Adding([source, more], Empty, Category);
        Assert.Equal(S("Coding", "System design", "SQL"), GroupNames(made.Groups));
        Assert.Equal(S("A"), GroupNames(made.Groups![0].Groups));
    }

    [Fact]
    public void AddMore()
    {
        var mine = ListMaking.Adding([new ListMaking.Source("One", groups: [Group("A", [Item("x")])])], Empty, Category);
        Assert.Equal(S("A"), GroupNames(mine.Groups));
        mine = ListMaking.Adding(
            [new ListMaking.Source("One", groups: [Group("A", [Item("x"), Item("y")])]), new ListMaking.Source("Two", [Item("x")])], mine, Category);
        Assert.Equal(S("A"), GroupNames(mine.Groups));
        Assert.Equal(S("x", "y"), Ids(mine.Groups![0].Items));

        mine = ListMaking.Adding([new ListMaking.Source("Design", groups: [Group("Caching", [Item("d1")])])], mine, Category);
        Assert.Equal(S("A", "System design"), GroupNames(mine.Groups));
        Assert.Equal(S("Caching"), GroupNames(mine.Groups![1].Groups));

        mine = ListMaking.Adding([new ListMaking.Source("More", groups: [Group("B", [Item("z")])])], mine, Category);
        Assert.Equal(S("A", "Coding", "System design"), GroupNames(mine.Groups));
    }

    [Fact]
    public void AddToAFlatList()
    {
        // A Duplicate of a flat System Design list, then a flat SQL list added to it.
        var copy = ListMaking.Adding([new ListMaking.Source("HLD Core", [Item("d2"), Item("d1")])], Empty);
        var sql = new ListMaking.Source("SQL Essential 50", [Item("s")]);
        Assert.Equal("Grouped by category.", ListMaking.CombineNote([sql], copy, Category));
        var made = ListMaking.Adding([sql], copy, Category);
        Assert.Null(made.Items);
        Assert.Equal(S("System design", "SQL"), GroupNames(made.Groups));
        Assert.Equal([S("d2", "d1"), S("s")], Runs(made.Groups));
        Assert.All(made.Groups!, g => Assert.Null(g.Groups));

        var more = new ListMaking.Source("HLD Essential", [Item("d1"), Item("d3")]);
        var same = ListMaking.Adding([more], copy);
        Assert.Null(same.Groups);
        Assert.Equal(S("d2", "d1", "d3"), Ids(same.Items));
        Assert.Null(ListMaking.CombineNote([new ListMaking.Source("Design", [Item("d1")])], copy, Category));
        Assert.Null(ListMaking.Adding([new ListMaking.Source("Design", [Item("d1")])], copy, Category).Groups);
    }

    [Fact]
    public void FlatBesideSections()
    {
        var blind = new ListMaking.Source("Blind 75", groups: [Group("Arrays", [Item("x")]), Group("Trees", [Item("y")])]);
        var flat = new ListMaking.Source("My DSA", [Item("z"), Item("x")]);

        // A new list from both, whichever comes first.
        var made = ListMaking.Adding([blind, flat], Empty, Category);
        Assert.Null(made.Items);
        Assert.Equal(S("Arrays", "Trees", "My DSA"), GroupNames(made.Groups));
        Assert.Equal(S("z"), Ids(made.Groups![^1].Items));
        Assert.Equal("A list with no sections becomes a section with its name.", ListMaking.CombineNote([blind, flat], categoryOf: Category));

        // A list with sections added to a list of yours with none: the list's own run becomes a section, first, in its order.
        var mine = Empty;
        mine.Name = "My DSA";
        mine.Items = [Item("z"), Item("w")];
        var grown = ListMaking.Adding([blind], mine, Category);
        Assert.Null(grown.Items);
        Assert.Equal(S("My DSA", "Arrays", "Trees"), GroupNames(grown.Groups));
        Assert.Equal(S("z", "w"), Ids(grown.Groups![0].Items));
        Assert.Equal("A list with no sections becomes a section with its name.", ListMaking.CombineNote([blind], mine, Category));
        AssertSame(mine, ListMaking.Adding([new ListMaking.Source("Again", groups: [Group("A", [Item("z")])])], mine, Category));

        // A list with no sections added to an older copy that still has its sections.
        var older = ListMaking.Adding([blind], Empty);
        var added = ListMaking.Adding([new ListMaking.Source("HLD Complete", [Item("w"), Item("x")])], older, Category);
        Assert.Null(added.Items);
        Assert.Equal(S("Arrays", "Trees", "HLD Complete"), GroupNames(added.Groups));
        Assert.Equal(S("w"), Ids(added.Groups![^1].Items));

        // Two lists with no sections still make one run.
        var run = ListMaking.Adding([flat, new ListMaking.Source("More", [Item("w")])], Empty, Category);
        Assert.Null(run.Groups);
        Assert.Equal(S("z", "x", "w"), Ids(run.Items));
    }

    [Fact]
    public void OneQuestion()
    {
        // A run of System Design, then an SQL question: both under their category's heading, as adding a list of SQL does.
        var copy = ListMaking.Adding([new ListMaking.Source("HLD Core copy", [Item("d1"), Item("d2")])], Empty);
        var sql = ListMaking.AddingQuestion("s", copy, Category);
        AssertSame(ListMaking.Adding([new ListMaking.Source("SQL", [Item("s")])], copy, Category), sql);
        Assert.Null(sql.Items);
        Assert.Equal(S("System design", "SQL"), GroupNames(sql.Groups));
        // Its own category: the start of the run, and once however often it is asked for.
        var more = ListMaking.AddingQuestion("d3", copy, id => id == "d3" ? "System design" : Category(id));
        Assert.Null(more.Groups);
        Assert.Equal(S("d3", "d1", "d2"), Ids(more.Items));
        AssertSame(more, ListMaking.AddingQuestion("d3", more, Category));
        // A list of its category with sections: a section of its own, never a loose row above them.
        var sectioned = ListMaking.Adding([new ListMaking.Source("Blind 75", groups: [Group("Arrays", [Item("x")])])], Empty);
        var one = ListMaking.AddingQuestion("y", sectioned, Category);
        Assert.Null(one.Items);
        Assert.Equal(S("Added", "Arrays"), GroupNames(one.Groups));
        Assert.Equal(S("z", "y"), Ids(ListMaking.AddingQuestion("z", one, Category).Groups![0].Items));
        // Added at the end by an earlier version: the section comes up with what is in it.
        one.Groups!.Reverse();
        Assert.Equal([S("z", "y"), S("x")], Runs(ListMaking.AddingQuestion("z", one, Category).Groups));
        // A company's list: the section named for its category.
        var company = Empty;
        company.Groups = [Group("Coding", [Item("x")])];
        Assert.Equal([S("y", "x")], Runs(ListMaking.AddingQuestion("y", company, Category).Groups));
        // Topics under a category's heading, as combined lists have: beside them, never loose after them.
        var combined = Empty;
        combined.Groups = [Group("Coding", null, [Group("Arrays", [Item("x")])]), Group("SQL", [Item("s")])];
        var beside = ListMaking.AddingQuestion("y", combined, Category);
        Assert.Equal(S("Coding", "SQL"), GroupNames(beside.Groups));
        Assert.Null(beside.Groups![0].Items);
        Assert.Equal(S("Added", "Arrays"), GroupNames(beside.Groups[0].Groups));
        // Topics of several categories with no headings: before the first of its category.
        var topics = Empty;
        topics.Groups = [Group("Joins", [Item("s")]), Group("Arrays", [Item("x")])];
        Assert.Equal([S("s"), S("y"), S("x")], Runs(ListMaking.AddingQuestion("y", topics, Category).Groups));
        // An empty list starts a run.
        Assert.Equal(S("s"), Ids(ListMaking.AddingQuestion("s", Empty, Category).Items));
    }

    [Fact]
    public void SuggestedName()
    {
        Assert.Equal("", ListMaking.SuggestedName([]));
        Assert.Equal("DSA 100 copy", ListMaking.SuggestedName(["DSA 100"]));
        Assert.Equal("A + B", ListMaking.SuggestedName(["A", "B"]));
        Assert.Equal("A + B + 2 more", ListMaking.SuggestedName(["A", "B", "C", "D"]));
        Assert.Equal("Later changes to Blind 75 won't change your copy.", ListMaking.CopyNote("Blind 75"));
    }

    [Fact]
    public void CombineNote()
    {
        var oneSection = new ListMaking.Source("One", groups: [Group("A", [Item("x")])]);
        var same = new ListMaking.Source("Two", groups: [Group("A", [Item("y")])]);
        var deep = new ListMaking.Source("Deep", groups: [Group("A", null, [Group("A1", [Item("z")])])]);
        var design = new ListMaking.Source("D", groups: [Group("C", [Item("d1")])]);
        Assert.Null(ListMaking.CombineNote([oneSection], categoryOf: Category));
        Assert.Equal("Sections with the same name become one.", ListMaking.CombineNote([oneSection, same], categoryOf: Category));
        Assert.Equal("Grouped by category, then by each list's sections.", ListMaking.CombineNote([oneSection, design], categoryOf: Category));
        Assert.Equal(
            "Grouped by category, then by each list's sections. Sub-topics aren't kept, because a list has two levels.",
            ListMaking.CombineNote([deep, design], categoryOf: Category));
    }

    [Fact]
    public void CombineNoteWithoutSections()
    {
        var designCore = new ListMaking.Source("HLD Core", [Item("d1")]);
        var designMore = new ListMaking.Source("HLD Essential", [Item("d1"), Item("d2")]);
        var sql = new ListMaking.Source("SQL Essential 50", [Item("s")]);
        Assert.Null(ListMaking.CombineNote([designCore, designMore], categoryOf: Category));
        Assert.Equal("Grouped by category.", ListMaking.CombineNote([designCore, sql], categoryOf: Category));

        var mine = ListMaking.Adding([new ListMaking.Source("Mine", groups: [Group("A", [Item("x")])])], Empty);
        Assert.Equal("A list with no sections becomes a section with its name.", ListMaking.CombineNote([new ListMaking.Source("More", [Item("y")])], mine, Category));
        var two = new ListMaking.Source("Two", groups: [Group("A", [Item("y")])]);
        Assert.Equal("Sections with the same name become one.", ListMaking.CombineNote([two], mine, Category));
    }

    [Fact]
    public void CombineTally()
    {
        var one = new ListMaking.Source("One", groups: [Group("A", [Item("x"), Item("y")])]);
        var two = new ListMaking.Source("Two", [Item("x"), Item("w")]);
        var three = new ListMaking.Source("Three", [Item("w")]);
        Assert.Equal((3, 1), ListMaking.Tally([one, two]));
        Assert.Equal((3, 2), ListMaking.Tally([one, two, three]));
        Assert.Equal((0, 0), ListMaking.Tally([]));
        var made = ListMaking.Adding([one, two, three], Empty);
        Assert.Equal(ListMaking.Tally([one, two, three]).Questions, made.AllItems.Count);

        var holding = ListMaking.Adding([one], Empty);
        Assert.Equal((0, 2), ListMaking.Tally([one], holding));
        Assert.Equal((1, 3), ListMaking.Tally([one, two], holding));
    }

    [Fact]
    public void Names()
    {
        Assert.Equal("Work", ListMaking.UniqueName(" Work ", []));
        Assert.Equal("work 3", ListMaking.UniqueName("work", ["Work", "WORK 2"]));
        Assert.True(ListMaking.SameName("  Café ", "cafe"));
    }

    [Fact]
    public void Remove()
    {
        var list = new CatalogLists.List("m", "M", CatalogLists.Kind.Mine, "", [Group("A", [Item("a")], [Group("B", [Item("b")])])]);
        var @out = ListMaking.Removing("b", list);
        Assert.Equal(S("A"), GroupNames(@out.Groups));
        Assert.Null(@out.Groups![0].Groups);
        Assert.Null(ListMaking.Removing("a", @out).Groups);
    }

    [Fact]
    public void Placed()
    {
        var source = new ListMaking.Source("S", placed: [(Item("t"), []), (Item("a"), ["A"]), (Item("b"), ["A", "B"]), (Item("c"), ["A", "B", "C"])]);
        Assert.Equal(S("t"), Ids(source.Items));
        Assert.Single(source.Groups);
        Assert.Equal(S("a"), Ids(source.Groups[0].Items));
        Assert.Equal(S("b", "c"), Ids(source.Groups[0].Groups![0].Items));
    }

    // Swift copies the list it is given; C# shares the reference, so these must never change what they were handed.

    [Fact]
    public void AddingAndRemovingNeverChangeTheListTheyAreGiven()
    {
        var list = new CatalogLists.List("m", "M", CatalogLists.Kind.Mine, "", [Group("A", [Item("a")], [Group("B", [Item("b")])])], [Item("top")]);
        var before = CatalogListsCopy.Clone(list);
        ListMaking.Adding([new ListMaking.Source("More", groups: [Group("A", [Item("n")], [Group("B", [Item("m")])])])], list);
        AssertSame(before, list);
        ListMaking.Adding([new ListMaking.Source("D", [Item("d1")])], list, Category);
        AssertSame(before, list);
        ListMaking.Removing("b", list);
        ListMaking.Removing("top", list);
        ListMaking.Removing("a", list);
        AssertSame(before, list);

        var flat = new CatalogLists.List("f", "F", CatalogLists.Kind.Mine, "", Items: [Item("d1"), Item("d2")]);
        var flatBefore = CatalogListsCopy.Clone(flat);
        ListMaking.Adding([new ListMaking.Source("SQL", [Item("s")])], flat, Category);
        AssertSame(flatBefore, flat);
    }

    [Fact]
    public void BigListRoundTrip()
    {
        using var scratch = new Scratch();
        var user = UserProgressTests.Store(scratch.Url);
        var store = new UserProgressStore(user);
        var groups = Enumerable.Range(0, 20).Select(g => Group(
            $"Section {g}", [.. Enumerable.Range(0, 21).Select(i => Item($"q-{g}-{i}"))],
            [.. Enumerable.Range(0, 2).Select(s => Group($"Sub {s}", [.. Enumerable.Range(0, 10).Select(i => Item($"q-{g}-{s}-{i}"))]))])).ToList();
        var progress = new LocalProgress
        {
            MyLists = [ListMaking.Adding([new ListMaking.Source("Big", [.. Enumerable.Range(0, 12).Select(i => Item($"t{i}"))], groups)], Empty)],
        };
        Assert.Equal(12 + 20 * 41, progress.MyLists[0].AllItems.Count);
        var clock = Stopwatch.StartNew();
        store.Save(progress, new LocalProgress());
        var saving = clock.Elapsed;
        clock.Restart();
        var read = store.Load().MyLists;
        var reading = clock.Elapsed;
        Assert.Equal(progress.MyLists[0].AllItems.Select(i => i.Id).ToArray(), read[0].AllItems.Select(i => i.Id).ToArray());
        Assert.Equal(GroupNames(progress.MyLists[0].Groups), GroupNames(read[0].Groups));
        Assert.Equal(S("Sub 0", "Sub 1"), GroupNames(read[0].Groups![3].Groups));
        Console.WriteLine($"812 questions: saved in {saving}, read in {reading}");
        Budgets.WithinBudget(saving < TimeSpan.FromMilliseconds(300), saving.ToString());
        Budgets.WithinBudget(reading < TimeSpan.FromMilliseconds(100), reading.ToString());
    }
}

public class CompanySectionsTests
{
    [Fact]
    public void ACompanysSectionsUseTheKindsWordsInTheCategoriesOrder()
    {
        static CatalogRepository.Category Category(string id, string answer) => new(id, id, answer, 1);
        List<CatalogRepository.Category> categories =
        [
            Category("dsa", "code"), Category("build", "build"), Category("system-design", "design"), Category("sql", "query"),
            Category("behavioural", "story"), Category("fundamentals", "card"), Category("debug-review", "fix"),
        ];
        var sections = WorkKindWords.Sections(categories, new Dictionary<string, int>
        {
            ["dsa"] = 10, ["debug-review"] = 2, ["build"] = 3, ["system-design"] = 4, ["sql"] = 5, ["behavioural"] = 1, ["fundamentals"] = 0,
        });
        Assert.Equal(["Coding", "System design", "Low-level design", "SQL", "Behavioural"], sections.Select(s => s.Name).ToArray());
        Assert.Equal(["dsa", "debug-review"], sections[0].Categories);
        Assert.Equal(12, sections[0].Count);
    }
}
