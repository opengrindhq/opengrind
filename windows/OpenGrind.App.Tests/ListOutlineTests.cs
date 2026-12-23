// Ported in part. Missing: the suites that open a list on the real catalog, which need the app and its screens.
using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// An open list: the headings its questions stand under, how its page is shared, and which rows its filters leave.
public class ListOutlineTests
{
    public static ListPlacement Placed(string id, params string[] groups) => new(new CatalogLists.Item(id), [.. groups]);

    /// "Arrays: a (Two Pointers), b".
    private static List<string> Described(IEnumerable<ListOutline.Section> sections) =>
        [.. sections.Select(s => $"{s.Title ?? "-"}: {string.Join(", ", s.Rows.Select(r => r.Topic is { } topic ? $"{r.Id} ({topic})" : r.Id))}")];

    [Fact]
    public void ACuratedListIsItsHeadingsInOrderAndANarrowerOneIsTheRowsTopic()
    {
        var sections = ListOutline.Sections([Placed("a", "Arrays", "Two Pointers"), Placed("b", "Arrays"), Placed("c", "Graphs", "Union-find")]);
        Assert.Equal(["Arrays: a (Two Pointers), b", "Graphs: c (Union-find)"], Described(sections));
        Assert.Equal(["a", "b", "c"], ListOutline.Ids(sections));
    }

    [Fact]
    public void HeadingsOfOneNameAreOneSectionWhereTheFirstStands()
    {
        var sections = ListOutline.Sections([Placed("a", "Arrays"), Placed("b", "Graphs"), Placed("c", "arrays"), Placed("b", "Graphs")]);
        Assert.Equal(["Arrays: a, c", "Graphs: b"], Described(sections));
    }

    [Fact]
    public void AHeadingThatOnlyNamesTheRoundIsDroppedOnItsTab()
    {
        var one = new[] { Placed("a", "DSA", "Arrays", "Matrix"), Placed("b", "Coding", "Hashing") };
        Assert.Equal(["Arrays: a (Matrix)", "Hashing: b"], Described(ListOutline.Sections(one, hasTabs: true)));
        // A list with a heading for each round and no tabs keeps them, under the names we show.
        Assert.Equal(["Coding: a", "System design: b"], Described(ListOutline.Sections([Placed("a", "DSA"), Placed("b", "System design")])));
    }

    [Fact]
    public void AListOfOneRoundWithNoOtherHeadingHasNone()
    {
        Assert.Equal(["-: a, b"], Described(ListOutline.Sections([Placed("a", "Coding"), Placed("b", "Coding")])));
        Assert.Equal(["-: a, b"], Described(ListOutline.Sections([Placed("a"), Placed("b")])));
        Assert.Empty(ListOutline.Sections([]));
    }

    [Fact]
    public void QuestionsWithNoHeadingFollowTheOnesWithOne()
    {
        var sections = ListOutline.Sections([Placed("t"), Placed("a", "Coding", "Arrays"), Placed("b", "Coding")], hasTabs: true);
        Assert.Equal(["Arrays: a", $"{ListOutline.Unnamed}: t, b"], Described(sections));
    }

    [Fact]
    public void OneQuestionUnderTwoHeadingsIsOneQuestion() =>
        Assert.Equal(["a", "b"], ListOutline.Ids(ListOutline.Sections([Placed("a", "Arrays"), Placed("b", "Graphs"), Placed("a", "Graphs")])));

    [Theory]
    // The app at 1440, at its smallest, and with a card open beside the list.
    [InlineData(1152, 300, 812, 156, 180)]
    [InlineData(812, 248, 532, 0, 150)]
    [InlineData(560, 0, 560, 0, 150)]
    [InlineData(400, 0, 400, 0, 0)]
    public void AListSharesItsPageByItsWidth(double width, double side, double column, double topic, double companies)
    {
        var layout = new ListPageLayout(1152, width, isMine: false);
        Assert.Equal((side, column, topic, companies), (layout.Side, layout.Column, layout.TopicWidth, layout.CompanyWidth));
    }

    [Fact]
    public void ToolsGiveUpWordsBeforeTheyWouldBeCut()
    {
        Assert.Equal(ListPageLayout.ToolsType.Whole, Tools(1152, isMine: true));
        Assert.Equal(ListPageLayout.ToolsType.Whole, Tools(812, isMine: false));
        Assert.Equal(ListPageLayout.ToolsType.Short, Tools(812, isMine: true));
        Assert.Equal(ListPageLayout.ToolsType.Glyphs, Tools(380, isMine: true));
        // The chips only some lists have take their width from the tools.
        Assert.Equal(ListPageLayout.ToolsType.Glyphs, Tools(812, isMine: false, more: 134));
        static ListPageLayout.ToolsType Tools(double room, bool isMine, double more = 0) => new ListPageLayout(room, room, isMine).Tools(more);
    }

    [Fact]
    public void TheCountGoesUnderTheNameOnlyOnANarrowPage()
    {
        Assert.False(new ListPageLayout(1152, 1152, isMine: false).ShowsTotals);
        Assert.True(new ListPageLayout(740, 740, isMine: false).ShowsTotals);
        // A card opening puts no new line over the rows.
        Assert.False(new ListPageLayout(1152, 640, isMine: false).ShowsTotals);
        // A list of cards has no companies to name, and its topics have their room.
        var cards = new ListPageLayout(1152, 1152, isMine: false, showsCompanies: false);
        Assert.Equal((230, 0), (cards.TopicWidth, cards.CompanyWidth));
    }

    [Fact]
    public void AListWithNoHeadingsCountsItsPlaces()
    {
        var flat = new[] { Placed("a"), Placed("b"), Placed("a"), Placed("c") };
        Assert.Equal(new() { ["a"] = 1, ["b"] = 2, ["c"] = 4 }, ListOutline.Numbers(flat));
        Assert.Empty(ListOutline.Numbers([Placed("t"), Placed("a", "Arrays")]));
    }

    [Fact]
    public void TheFinderTakesOneFromEachRoundInTurn()
    {
        Assert.Equal(["a", "x", "b", "y"], QuestionFinder.Taking(4, [["a", "b", "c"], ["x"], ["a", "y"]]));
        Assert.Empty(QuestionFinder.Taking(4, []));
    }

    [Fact]
    public void ATabOffersItsOwnQuestions()
    {
        var file = HomeFile.Shared;
        var held = new HashSet<string> { "a" };
        var coding = file.RoundOf("coding")!;
        var (heading, ids) = QuestionFinder.More(coding, held, 2, () => ["a", "b", "c", "d"], () => throw new InvalidOperationException("not read while the lead has some"));
        Assert.Equal((coding.Heading, "b c"), (heading, string.Join(' ', ids)));
        // All of the lead is in the list already, or the round leads with nothing: any other of its questions.
        Assert.Equal(["z"], QuestionFinder.More(coding, held, 2, () => ["a"], () => ["a", "z"]).Ids);
        (heading, ids) = QuestionFinder.More(file.RoundOf("behavioural")!, held, 2, () => throw new InvalidOperationException("has no lead"), () => ["a", "s"]);
        Assert.Equal(("More in behavioural", "s"), (heading, string.Join(' ', ids)));
    }

    /// Hard with stories among the rows: a story has no level, and pages of them aren't hard.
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
    public void DifficultyIsOfferedOnlyWhereRowsShowOne()
    {
        Assert.False(ListDetailView.ShowsDifficulty([WorkKind.Behavioural, WorkKind.Fundamentals]));
        Assert.False(ListDetailView.ShowsDifficulty([]));
        Assert.True(ListDetailView.ShowsDifficulty([WorkKind.Behavioural, WorkKind.Coding]));
        Assert.True(ListDetailView.ShowsDifficulty([WorkKind.SystemDesign]));
    }

    [Fact]
    public void AListSaysWhatItIsForInOneSentence()
    {
        Assert.Equal("Said whole.", ListDetailView.About(new HomeFile.ListWords { Card = "Card", About = "Said whole." }, "Catalog's"));
        Assert.Equal("The card's words.", ListDetailView.About(new HomeFile.ListWords { Card = "The card's words" }, "Catalog's"));
        Assert.Equal("Catalog's.", ListDetailView.About(null, "Catalog's"));
        Assert.Equal("", ListDetailView.About(null, ""));
        Assert.Equal(["10", "4 of 10 done"], [ListDetailView.SectionCount(0, 10), ListDetailView.SectionCount(4, 10)]);
    }

    [Fact]
    public void AnEmptyCatalogListSaysNothingAboutWhereQuestionsComeFrom()
    {
        Assert.DoesNotContain("catalog", ListDetailView.EmptyCatalogListNote, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("added", ListDetailView.EmptyCatalogListNote, StringComparison.OrdinalIgnoreCase);
    }
}
