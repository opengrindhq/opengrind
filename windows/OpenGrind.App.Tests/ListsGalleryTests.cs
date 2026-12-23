// Ported in part: the Lists page's own rules, what New list and Bring in another list offer and say, and what Set a goal's picker holds.
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// What the Lists page says above its cards, how many stand side by side and how a list's squares are laid out.
public class ListsGalleryTests
{
    [Fact]
    public void TheLineUnderForYouSaysWhoseListsComeFirst()
    {
        HomeFile.Card pick = new("a", HomeFile.CardKind.Pick), mine = new("b", HomeFile.CardKind.Mine), goal = new("c", HomeFile.CardKind.Goal);
        Assert.Equal("One list for each of your rounds", ListsView.Line([pick]));
        Assert.Equal("Your lists first, then our picks for your rounds", ListsView.Line([mine, pick]));
        Assert.Equal("Pinned lists first, then lists you made", ListsView.Line([mine]));
        Assert.Equal("Your goal first, then our picks for your rounds", ListsView.Line([goal, pick]));
        Assert.Equal("Your goal first, then your lists and our picks", ListsView.Line([goal, mine, pick]));
        Assert.Equal("Your goal first, then pinned lists, then lists you made", ListsView.Line([goal, mine]));
        Assert.True(ListsView.CardColumns(719) == 2 && ListsView.CardColumns(720) == 3);
    }

    [Fact]
    public void SquaresRunOverSeveralLinesAndNeverPastFive()
    {
        var grid = ListsView.CardGrid(75);
        Assert.True(grid.PerLine(333) == 28 && grid.Lines(75, 333) == 3);
        Assert.Equal(33, grid.Height(75, 333));
        Assert.True(ListsView.CardGrid(50).Size == 13 && ListsView.CardGrid(51).Size == 9);
        foreach (var count in new[] { 0, 1, 112, 113, 500, 1_000, 5_000 }) Assert.True(ListsView.CardGrid(count).Lines(count, 333) <= 5, $"{count} questions");
        Assert.Equal(0, grid.Height(0, 333));
        Assert.Equal(1, new SquareGrid().QuestionsPerSquare(1_000, 100));
    }

    [Fact]
    public void InAVeryLongListOneSquareStandsForSeveralQuestions()
    {
        var grid = new SquareGrid(9, 3, 1);
        SquareMark[] marks = [new(SquareMark.StrengthType.Easy, true), new(SquareMark.StrengthType.Hard, false), new(SquareMark.StrengthType.Hard, true), new(SquareMark.StrengthType.Medium, false)];
        // The harder on a tie, and green over the share that is done.
        Assert.Equal([new ListSquare(SquareMark.StrengthType.Hard, 0.5), new ListSquare(SquareMark.StrengthType.Hard, 0.5)], grid.Squares(marks, 21));
        Assert.Equal([1, 0, 1, 0], grid.Squares(marks, 60).Select(s => s.Done));
    }
}

/// The lists a new list can start from, and what its sheet says of the ones picked.
public class CombineListsSheetTests
{
    private static readonly HomeFile Home = HomeFile.Shared;

    private static ListView List(string id, string name, CatalogLists.Kind kind, string? category = null, int size = 3) =>
        new(new CatalogLists.List(id, name, kind, "", Items: [.. Enumerable.Range(0, size).Select(i => new CatalogLists.Item($"{id}-q{i}"))], Category: category), kind == CatalogLists.Kind.Mine);

    private static List<ListPickGroup> Groups(List<ListView> lists, List<CatalogRepository.Track>? tracks = null, string? excluding = null, Preparing? preparing = null,
        Func<CatalogRepository.Track, ListView, bool>? same = null) =>
        ListsGallery.RoundPickGroups(lists, tracks ?? [], Home, Home.TabsFor(preparing ?? new Preparing()), l => l.List.Category, l => l.Name, l => l.Items.Count,
            same ?? ((_, _) => false), excluding);

    private static readonly List<ListView> Lists =
    [
        List("cs-core", "CS Core", CatalogLists.Kind.Classic, "fundamentals"), List("blind-75", "Blind 75", CatalogLists.Kind.Path, "dsa", 75),
        List("system-design-hld-core", "HLD Core", CatalogLists.Kind.Path, "system-design", 20), List("sql-essential-50", "SQL Essential 50", CatalogLists.Kind.Path, "sql", 50),
        List("company-x", "X", CatalogLists.Kind.Company, "dsa"), List("old", "Old", CatalogLists.Kind.Mine), List("empty", "Nothing in it", CatalogLists.Kind.Mine, size: 0),
        List("new", "New", CatalogLists.Kind.Mine),
    ];

    [Fact]
    public void YourListsComeFirstAndEveryOtherIsUnderItsRound()
    {
        var groups = Groups(Lists);
        Assert.Equal(["Your lists", "Coding", "System design", "SQL and data", "CS basics"], groups.Select(g => g.Title));
        // Newest first, and one with nothing in it brings nothing.
        Assert.Equal(["New", "Old"], groups[0].Rows.Select(r => r.Name));
        Assert.DoesNotContain(groups.SelectMany(g => g.Rows), r => r.ListID == "company-x");
        // The list being added to can't be added to itself.
        Assert.Equal(["Old"], Groups(Lists, excluding: "new")[0].Rows.Select(r => r.Name));
        // Your own rounds lead, as on the Lists page.
        Assert.Equal(["Your lists", "Coding", "SQL and data"], Groups(Lists, preparing: new Preparing { Choices = ["data"], Years = "0-2" }).Take(3).Select(g => g.Title));
    }

    [Fact]
    public void NothingOnOfferIsLostForWantOfARound()
    {
        List<CatalogRepository.Track> tracks =
            [new("mobile", "Mobile", "system-design", 9), new("hld", "HLD Core", "system-design", 20), new("ml", "Machine learning", "system-design", 75), new("none", "Empty", "sql", 0), new("x", "Unknown", "nothing", 4)];
        var asked = new List<string>();
        var groups = Groups([.. Lists, List("across", "Across", CatalogLists.Kind.Classic)], tracks, same: (track, list) => { asked.Add($"{track.Id} {list.Id}"); return track.Id == "ml"; });
        // A round with only a track keeps its place, before the ones the Lists page folds.
        Assert.Equal(["Your lists", "Coding", "System design", "SQL and data", "Frontend and mobile", "CS basics", "Across categories"], groups.Select(g => g.Title));
        Assert.Equal(new ListSource.Track("mobile"), groups[4].Rows.Single().Source);
        Assert.Equal(["Across", "Unknown"], groups[^1].Rows.Select(r => r.Name));
        // A track with a list's name, or exactly its questions, is that list. Only a list of its size is read to find out.
        Assert.Equal(["HLD Core"], groups[2].Rows.Select(r => r.Name));
        Assert.Equal(["ml blind-75"], asked);
    }

    [Fact]
    public void ARowIsFoundByItsNameAndItsRound()
    {
        var groups = Groups(Lists);
        Assert.Equal(["HLD Core"], ListsGallery.Filtered(groups, "system hld").SelectMany(g => g.Rows).Select(r => r.ShownName));
        Assert.Equal(["Blind 75"], ListsGallery.Filtered(groups, "coding").SelectMany(g => g.Rows).Select(r => r.ShownName));
        Assert.Empty(ListsGallery.Filtered(groups, "zzz"));
        Assert.Equal(groups.Count, ListsGallery.Filtered(groups, "  ").Count);
    }

    [Fact]
    public void SetAGoalStillPicksByCategoryAndKeepsTheGoalsOwnList()
    {
        List<CatalogRepository.Category> categories = [new("dsa", "Coding", "code", 9), new("sql", "SQL", "query", 9)];
        var groups = ListsGallery.PickGroups([List("empty", "Empty", CatalogLists.Kind.Mine, size: 0), List("a", "SQL: Joins", CatalogLists.Kind.Classic, "sql")], [], categories,
            l => l.List.Category, l => l.Items.Count, keeping: "empty");
        Assert.Equal(["Your lists", "SQL"], groups.Select(g => g.Title));
        Assert.Equal("Joins", groups[1].Rows.Single().ShownName);
    }

    [Fact]
    public void TheLineUnderTheListsCountsEachQuestionOnce()
    {
        Assert.Equal(("", "Nothing picked. It starts empty."), CombineListsSheet.TallyWords(0, 0, 0, adding: false));
        Assert.Equal(("95 questions.", "None appear twice."), CombineListsSheet.TallyWords(95, 0, 2, adding: false));
        Assert.Equal(("75 questions.", ""), CombineListsSheet.TallyWords(75, 0, 1, adding: false));
        Assert.Equal(("80 questions.", "3 appear twice and are kept once."), CombineListsSheet.TallyWords(80, 3, 2, adding: false));
        Assert.Equal(("80 questions.", "1 appears twice and is kept once."), CombineListsSheet.TallyWords(80, 1, 2, adding: false));
        // One question in three lists is two repeats, and there three times.
        Assert.Equal(("80 questions.", "2 repeats, each kept once."), CombineListsSheet.TallyWords(80, 2, 3, adding: false));
    }

    [Fact]
    public void AddingCountsWhatIsNewAndWhatIsThere()
    {
        Assert.Equal(("", "Pick at least one list."), CombineListsSheet.TallyWords(0, 0, 0, adding: true));
        Assert.Equal(("40 to add.", "35 are there already."), CombineListsSheet.TallyWords(40, 35, 1, adding: true, held: 35));
        Assert.Equal(("12 to add.", "1 is there already."), CombineListsSheet.TallyWords(12, 1, 1, adding: true, held: 1));
        // Two picks that share questions: none of those is in your list.
        Assert.Equal(("12 to add.", ""), CombineListsSheet.TallyWords(12, 3, 2, adding: true));
        Assert.Equal(("Nothing new to add.", "Your list already has these."), CombineListsSheet.TallyWords(0, 75, 1, adding: true, held: 75));
        Assert.Equal("Their questions are copied into Mine", CombineListsSheet.PicksHeading("Mine"));
        Assert.Equal("Start from other lists", CombineListsSheet.PicksHeading(null));
    }

    [Fact]
    public void TheCopyNoteIsAboutANewListOnly()
    {
        Assert.Equal("Later changes to DSA Essential 150 won't change your copy.", CombineListsSheet.CopyNote(["DSA Essential 150"], adding: false));
        Assert.Equal("Later changes to these lists won't change your copy.", CombineListsSheet.CopyNote(["A", "B"], adding: false));
        Assert.Null(CombineListsSheet.CopyNote([], adding: false));
        Assert.Null(CombineListsSheet.CopyNote(["A"], adding: true));
    }

    [Fact]
    public void TheSuggestedNameIsUsedUntilOneIsTyped()
    {
        var draft = new ListNameDraft();
        Assert.Equal(("", "Name your list"), (draft.Name, draft.Prompt));
        draft.Suggest("A copy");
        Assert.Equal(("A copy", "A copy"), (draft.Name, draft.Prompt));
        draft.Suggest("A + B");
        Assert.Equal("A + B", draft.Name);
        // Typed letter for letter, it is still the person's own.
        draft.Type("A + B");
        draft.Suggest("A + B + 1 more");
        Assert.Equal("A + B", draft.Name);
        // Emptied, or only spaces, it follows the picks again.
        draft.Type("  ");
        Assert.Equal("A + B + 1 more", draft.Name);
        draft.Suggest("");
        Assert.Equal(("", "Name your list"), (draft.Name, draft.Prompt));
    }

    [Fact]
    public void OnlyATakenNameGetsANote()
    {
        Assert.Equal("Another list has this name.", ListNameWords.Note(isTaken: true));
        // A space keeps the line's height.
        Assert.Equal(" ", ListNameWords.Note(isTaken: false));
    }

    [Fact]
    public void ReturnInASheetsSearchBoxConfirmsNothing()
    {
        Assert.False(SheetKeys.Confirm(searchHasFocus: true, "amazon", rowPicked: false));
        Assert.True(SheetKeys.Confirm(searchHasFocus: true, "amazon", rowPicked: true));
        Assert.True(SheetKeys.Confirm(searchHasFocus: false, "amazon", rowPicked: false));
        Assert.True(SheetKeys.Confirm(searchHasFocus: true, " ", rowPicked: false));
    }
}
