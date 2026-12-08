// Ported in part: how a list folds, the folds a list keeps, and a list with no sections. Missing: the goal sheet's "more below" line (the sheet
// isn't a pure file) and the suites that open a list on the real catalog (`FlatListScreenTests`, the row's menu), which need the app and its screens.
using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// How a list folds: the section with the next question is open, every other closed, a click is remembered.
public class ListOutlineTests
{
    public static ListPlacement Placed(string id, params string[] groups) => new(new CatalogLists.Item(id), [.. groups]);

    private static List<string> Described(IEnumerable<ListOutline.Line> lines) => [.. lines.Select(line => line.Content switch
    {
        ListOutline.SectionContent s => (s.Open ? "open " : "shut ") + s.Node.Name,
        ListOutline.QuestionContent q => q.Placement.Item.Id + (q.EndsRun ? " end" : ""),
        _ => "",
    })];

    private static LocalDefaults Defaults()
    {
        var root = Path.Combine(Path.GetTempPath(), "og-lists-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        return new LocalDefaults { Persist = false };
    }

    [Fact]
    public void ARowHoldsAsManyOfOneSectionsQuestionsAsThePageHasColumnsForAndNeverAnothersSections()
    {
        var tree = ListOutline.Tree([Placed("t"), Placed("a", "A"), Placed("b", "A"), Placed("c", "A"), Placed("d", "B")]);
        var lines = ListOutline.Lines(tree, _ => true, _ => true);
        Assert.Equal(lines.Count, ListOutline.Rows(lines, 1).Count);
        var rows = ListOutline.Rows(lines, 2);
        // t, section A, a and b, c, section B, d
        Assert.Equal([1, 1, 2, 1, 1, 1], rows.Select(r => r.Lines.Count));
        Assert.True(rows[2].Holds(lines[3].Id) && rows[2].Id == lines[2].Id);
        Assert.True(!rows[2].EndsRun && rows[3].EndsRun);
    }

    [Fact]
    public void AListIsFlatLinesSoOnlyTheOnesInViewAreMade()
    {
        var tree = ListOutline.Tree([Placed("t"), Placed("a", "A"), Placed("b", "A"), Placed("c", "A", "B"), Placed("d", "C"), Placed("e", "E")]);
        var lines = ListOutline.Lines(tree, p => p.Item.Id != "e", node => node.Name != "C");
        Assert.Equal(["t end", "open A", "a", "b end", "open B", "c end", "shut C"], Described(lines));
        Assert.Equal(lines.Count, lines.Select(l => l.Id).Distinct().Count());
    }

    [Fact]
    public void OneQuestionInTwoSectionsIsTwoLines()
    {
        var tree = ListOutline.Tree([Placed("a", "A"), Placed("a", "B")]);
        var lines = ListOutline.Lines(tree, _ => true, _ => true);
        Assert.Equal(4, lines.Select(l => l.Id).Distinct().Count());
    }

    [Fact]
    public void ASoleSectionNamedLikeTheTileIsNotRepeated()
    {
        var tree = ListOutline.Tree([Placed("a", "DSA", "Arrays"), Placed("b", "DSA", "Heaps")], "DSA");
        Assert.Equal(["Arrays", "Heaps"], tree.Children.Select(c => c.Name));
        Assert.Equal([1, 1], tree.Children.Select(c => c.Depth));
        Assert.Equal(["/DSA/Arrays", "/DSA/Heaps"], tree.Children.Select(c => c.Id));
        Assert.Equal("/DSA", tree.Skipped);
        var flat = ListOutline.Tree([Placed("a", "DSA")], "dsa");
        Assert.True(flat.Children.Count == 0 && flat.Items.Select(i => i.Item.Id).SequenceEqual(["a"]));
    }

    [Fact]
    public void OtherSectionsStayUnderATile()
    {
        Assert.Equal(["Arrays"], ListOutline.Tree([Placed("a", "Arrays")], "DSA").Children.Select(c => c.Name));
        Assert.Equal(2, ListOutline.Tree([Placed("a", "DSA"), Placed("b", "SQL")], "DSA").Children.Count);
        Assert.Single(ListOutline.Tree([Placed("t"), Placed("a", "DSA")], "DSA").Children);
        Assert.Single(ListOutline.Tree([Placed("a", "DSA")]).Children);
    }

    [Fact]
    public void ATileOfStoriesAndCardsHidesTheControl()
    {
        Assert.False(ListDetailView.ShowsDifficulty([WorkKind.Behavioural, WorkKind.Fundamentals]));
        Assert.True(ListDetailView.ShowsDifficulty([WorkKind.Behavioural, WorkKind.Coding]));
    }

    [Fact]
    public void TheTreeKeepsOrderAndTheIdsAreTheTrail()
    {
        var tree = ListOutline.Tree([Placed("t"), Placed("a", "A"), Placed("b", "A", "B"), Placed("c", "C")]);
        Assert.Equal(["t"], tree.Items.Select(i => i.Item.Id));
        Assert.Equal(["/A", "/C"], tree.Children.Select(c => c.Id));
        Assert.Equal(["/A/B"], tree.Children[0].Children.Select(c => c.Id));
        Assert.Equal(["a", "b"], tree.Children[0].AllItems.Select(i => i.Item.Id));
        Assert.Equal(["/A", "/A/B"], ListOutline.Path(["A", "B"]).Order());
        Assert.Empty(ListOutline.Path([]));
    }

    [Fact]
    public void OnlyTheSectionsAroundTheNextQuestionStartOpen()
    {
        var holding = ListOutline.Path(["A", "B"]);
        var folds = new ListFolds();
        Assert.True(folds.IsOpen("/A", holding.Contains("/A")));
        Assert.True(folds.IsOpen("/A/B", holding.Contains("/A/B")));
        Assert.False(folds.IsOpen("/A/C", holding.Contains("/A/C")));
        Assert.False(folds.IsOpen("/D", holding.Contains("/D")));
        var nothingLeft = ListOutline.Path([]);
        Assert.False(folds.IsOpen("/A", nothingLeft.Contains("/A")));
    }

    [Fact]
    public void ATouchedSectionIsNotMovedByALaterDefault()
    {
        var folds = new ListFolds();
        folds.Set("/A", true, false);
        Assert.True(folds.IsOpen("/A", false) && folds.IsOpen("/A", true));
        folds.Set("/B", false, true);
        Assert.True(!folds.IsOpen("/B", true) && !folds.IsOpen("/B", false));
    }

    [Fact]
    public void AClickBackToTheDefaultStoresNothing()
    {
        var folds = new ListFolds();
        folds.Set("/A", true, false);
        folds.Set("/A", false, false);
        Assert.True(folds.Same(new ListFolds()));
    }

    [Fact]
    public void CollapseAllAndExpandAllStoreNothingSoTheNextVisitFollowsTheRule()
    {
        var defaults = Defaults();
        var memory = ListFoldMemory.List("one", defaults);
        string[] ids = ["/A", "/A/B", "/C"];
        bool Rule(string id) => id == "/A";
        var folding = new ListFolding(new ListFolds(), null);
        Assert.False(folding.AllOpen(ids, Rule));
        folding.FoldAll(true);
        Assert.True(folding.AllOpen(ids, Rule));
        Assert.True(folding.Remembered.Same(new ListFolds()));
        folding.FoldAll(false);
        Assert.All(ids, id => Assert.False(folding.IsOpen(id, Rule(id))));
        Assert.False(folding.AllOpen(ids, Rule));
        memory.Save(folding.Remembered);
        Assert.Null(defaults.Get(memory.Key));

        var nextVisit = new ListFolding(memory.Load(), null);
        Assert.True(nextVisit.IsOpen("/A", true));
        Assert.False(nextVisit.IsOpen("/C", false));
    }

    [Fact]
    public void FoldingAllForgetsClicksAndAClickAfterItIsAClickLikeAnyOther()
    {
        var folding = new ListFolding(new ListFolds(), null);
        folding.Set("/C", true, false);
        Assert.Equal(["/C"], folding.Remembered.Opened);
        folding.FoldAll(false);
        Assert.True(folding.Remembered.Same(new ListFolds()));
        Assert.False(folding.IsOpen("/C", false));
        folding.Set("/A", true, true);
        Assert.True(folding.IsOpen("/A", true));
        Assert.Equal(["/A"], folding.Remembered.Opened);
    }

    [Fact]
    public void AHeldSectionThatLeftThePageHoldsNothing()
    {
        Assert.True(ListDetailView.HoldIsStale(["/A"], ["/B", "/C"]));
        Assert.True(ListDetailView.HoldIsStale(["/A", "/A/B"], ["/A", "/A/C"]));
        Assert.False(ListDetailView.HoldIsStale(["/A"], ["/A", "/B"]));
        Assert.False(ListDetailView.HoldIsStale([], []));
    }

    [Fact]
    public void AChosenDifficultyKeepsOnlyRowsThatHaveIt()
    {
        Assert.False(ListDetailView.Meets(Difficulty.Hard, WorkKind.Behavioural, () => Difficulty.Easy));
        Assert.False(ListDetailView.Meets(Difficulty.Hard, WorkKind.Fundamentals, () => null));
        Assert.True(ListDetailView.Meets(null, WorkKind.Behavioural, () => null));
        Assert.True(ListDetailView.Meets(Difficulty.Hard, WorkKind.Coding, () => Difficulty.Hard));
        Assert.False(ListDetailView.Meets(Difficulty.Hard, WorkKind.Coding, () => Difficulty.Easy));
        Assert.True(ListDetailView.Meets(null, WorkKind.Coding, () => Difficulty.Easy));
    }

    [Fact]
    public void AnEmptyCatalogListSaysNothingAboutWhereQuestionsComeFrom()
    {
        Assert.DoesNotContain("catalog", ListDetailView.EmptyCatalogListNote, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("added", ListDetailView.EmptyCatalogListNote, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void FoldsAreKeptPerListAndForgotten()
    {
        var defaults = Defaults();
        var one = ListFoldMemory.List("one", defaults);
        var two = ListFoldMemory.List("two", defaults);
        var folds = new ListFolds();
        folds.Set("/A", true, false);
        one.Save(folds);
        Assert.True(one.Load().Same(folds));
        Assert.True(two.Load().Same(new ListFolds()));
        one.Forget();
        Assert.True(one.Load().Same(new ListFolds()));
    }

    [Fact]
    public void DifficultyIsOfferedOnlyWhereRowsShowOne()
    {
        Assert.False(ListDetailView.ShowsDifficulty([WorkKind.Behavioural, WorkKind.Fundamentals]));
        Assert.False(ListDetailView.ShowsDifficulty([]));
        Assert.True(ListDetailView.ShowsDifficulty([WorkKind.Behavioural, WorkKind.Coding]));
        Assert.True(ListDetailView.ShowsDifficulty([WorkKind.SystemDesign]));
    }
}

/// A list with no sections, such as the easiest-first lists of System Design, Build, SQL and Fundamentals: one numbered run.
public class FlatListTests
{
    private static ListPlacement Placed(string id, params string[] groups) => ListOutlineTests.Placed(id, groups);
    private static readonly List<ListPlacement> Flat = [.. new[] { "a", "b", "c", "d" }.Select(id => Placed(id))];

    [Fact]
    public void ItIsARunOfQuestionsTwoToARowAtTwoColumnsEachWithItsPlaceInTheList()
    {
        var tree = ListOutline.Tree(Flat);
        Assert.Empty(tree.Children);
        var lines = ListOutline.Lines(tree, _ => true, _ => true);
        Assert.All(lines, line => Assert.True(line.Content is ListOutline.QuestionContent { Section: null }));
        Assert.Equal([["question::a", "question::b"], ["question::c", "question::d"]], ListOutline.Rows(lines, 2).Select(r => r.Lines.Select(l => l.Id).ToList()));
        Assert.Equal(new Dictionary<string, int> { ["a"] = 1, ["b"] = 2, ["c"] = 3, ["d"] = 4 }, ListOutline.Numbers(Flat));
    }

    [Fact]
    public void ANumberStaysWithItsQuestionWhenAFilterHidesTheRowsAboveIt()
    {
        var tree = ListOutline.Tree(Flat);
        var lines = ListOutline.Lines(tree, p => p.Item.Id != "b", _ => true);
        Assert.Equal(["question::a", "question::c", "question::d"], lines.Select(l => l.Id));
        var numbers = ListOutline.Numbers(Flat);
        Assert.True(numbers["c"] == 3 && numbers["d"] == 4);
    }

    [Fact]
    public void AListWithAnySectionHasNoNumbers()
    {
        Assert.Empty(ListOutline.Numbers([Placed("t"), Placed("a", "A")]));
        Assert.Empty(ListOutline.Numbers([Placed("a", "Arrays", "Two pointers"), Placed("b", "Heaps", "Top k")]));
    }

    [Fact]
    public void AGoalPageTileThatHidesItsOnlyHeadingIsStillASectionOfAListWithSectionsAndHasNoNumbers()
    {
        // A goal made from a company: a flat section for each kind, likeliest first. Combined across categories it is a heading for each.
        List<ListPlacement> list = [Placed("a", "DSA"), Placed("b", "DSA"), Placed("s", "Behavioural"), Placed("t", "Behavioural")];
        foreach (var kind in new[] { "DSA", "Behavioural" })
        {
            var tile = list.Where(p => p.Groups.SequenceEqual([kind])).ToList();
            var tree = ListOutline.Tree(tile, kind);
            Assert.Empty(tree.Children);
            Assert.Empty(ListOutline.Numbers(list));
        }
        Assert.Empty(ListOutline.Numbers(list));
    }

    [Fact]
    public void FoldsKeptFromWhenAListHadSectionsAreForgottenAListWithSectionsOrNoneReadYetKeepsThem()
    {
        Assert.False(ListOutline.HasSections(Flat));
        Assert.True(ListOutline.HasSections([.. Flat, Placed("e", "A")]));
        var folding = new ListFolding(new ListFolds(), null);
        Assert.False(ListOutline.ForgetsFolds(folding, Flat));
        folding.Set("/Easy", true, false);
        Assert.True(ListOutline.ForgetsFolds(folding, Flat));
        Assert.False(ListOutline.ForgetsFolds(folding, [.. Flat, Placed("e", "A")]));
        Assert.False(ListOutline.ForgetsFolds(folding, []));
        Assert.True(ListOutline.ForgetsFolds(new ListFolding(new ListFolds(), false), Flat));

        var defaults = Defaults();
        var memory = ListFoldMemory.List("flat", defaults);
        memory.Save(folding.Remembered);
        Assert.NotNull(defaults.Get(memory.Key));
        memory.Save(new ListFolds());
        Assert.Null(defaults.Get(memory.Key));
    }

    private static LocalDefaults Defaults() => new() { Persist = false };
}
