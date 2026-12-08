// Ported in part: card text, the panel's model, the deck a card steps through and the list's order for it, and a card's mark in user.db. Missing: the
// suites that drive the app (`CardPanelAppTests`: stepping, marking, Review, a goal's list, a story's deck) and the screen suite, which need the app
// model and the catalog, and so the screens.
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// The panel's pass through a set: Knew it puts up the set's count over the next card, the last card ends the set, and an ended set takes no
/// mark. The Mac's `CardPanelAppTests.marking` and `setDone` drive the same through the app.
public class CardPanelPassTests
{
    private readonly PublishedRooms catalog = new();

    private RoomsModel Rooms()
    {
        foreach (var id in new[] { "c1", "c2", "c3" }) catalog.Cards[id] = new Card(id, id, $"What is {id}?", "An answer.", ["a"], "os", Difficulty.Easy);
        var kept = new RoomsMemoryStore();
        var rooms = new RoomsModel(() => catalog, () => kept);
        rooms.Reload();
        return rooms;
    }

    private static Dictionary<string, CardMark> Marks(RoomsModel rooms) => rooms.Marks.ToDictionary(m => m.Key, m => m.Value.Mark);

    [Fact]
    public void KnewItSaysTheSetsCountAndTheLastCardEndsTheSet()
    {
        var rooms = Rooms();
        var panel = new CardPanelModel();
        string[] ids = ["c1", "c2"];
        panel.Show("c1", rooms);
        panel.ToggleReveal();
        Assert.True(panel.Mark(CardMark.Knew, "c1", rooms));
        panel.NoteStep(CardMark.Knew, CardSetCount.Of(ids, Marks(rooms)));
        Assert.Equal(new CardSetCount(1, 2), panel.KnewStrip?.Count);
        panel.Show("c2", rooms);
        // The strip is over the next card.
        Assert.NotNull(panel.KnewStrip);
        panel.ToggleReveal();
        Assert.True(panel.Mark(CardMark.Not, "c2", rooms));
        panel.End(SolveMoment.CardSetEndOf(ids, Marks(rooms), panel.Pass, "Fundamentals", null));
        Assert.Equal(new CardSetEnd.Partly(new CardSetCount(1, 2)), panel.Ending);
        Assert.True(panel.KnewStrip is null && !panel.IsRevealed);
        // An ended set takes no mark.
        panel.ToggleReveal();
        Assert.False(panel.Mark(CardMark.Knew, "c2", rooms));
        Assert.Equal(CardMark.Not, rooms.Marks["c2"].Mark);
        // Closing ends the pass.
        panel.Show(null, rooms);
        Assert.True(panel.Ending is null && panel.Pass.FirstMarks.Count == 0);
    }

    [Fact]
    public void ASetWhoseEveryCardIsKnownEndsOnItsCard()
    {
        var rooms = Rooms();
        var panel = new CardPanelModel();
        string[] ids = ["c1", "c2", "c3"];
        void Mark(string id, CardMark mark)
        {
            panel.Show(id, rooms);
            panel.ToggleReveal();
            Assert.True(panel.Mark(mark, id, rooms));
        }
        Mark("c1", CardMark.Partly);
        panel.NoteStep(CardMark.Partly, CardSetCount.Of(ids, Marks(rooms)));
        // Partly gets no strip.
        Assert.Null(panel.KnewStrip);
        Mark("c1", CardMark.Knew);
        Mark("c2", CardMark.Knew);
        Mark("c3", CardMark.Knew);
        var end = SolveMoment.CardSetEndOf(ids, Marks(rooms), panel.Pass, "Networks", "Databases");
        var done = Assert.IsType<CardSetEnd.Done>(end).Card;
        Assert.True(done.Known == "3 of 3 known" && done.Name == "Networks" && done.Next == "Databases");
        Assert.Equal(["1 needed a second look", "2 knew it first time"], done.Facts);
    }
}

public class CardTextTests
{
    private static CardText.Block Bullets(params string[] items) => new CardText.Block.Bullets([.. items]);

    [Fact]
    public void PlainTextIsOneParagraph()
    {
        Assert.Equal<CardText.Block[]>([new CardText.Block.Paragraph("Just a sentence.")], [.. CardText.Blocks("Just a sentence.")]);
        Assert.Empty(CardText.Blocks(""));
    }

    [Fact]
    public void BulletsAreSeparatedFromParagraphs()
    {
        Assert.Equal<CardText.Block[]>([new CardText.Block.Paragraph("Before."), Bullets("one", "two"), new CardText.Block.Paragraph("After.")], [.. CardText.Blocks("Before.\n\n- one\n- two\n\nAfter.")]);
        Assert.Equal<CardText.Block[]>([Bullets("star", "star two")], [.. CardText.Blocks("* star\n* star two")]);
    }

    [Fact]
    public void AListCanFollowALineWithNoBlank()
    {
        Assert.Equal<CardText.Block[]>([new CardText.Block.Paragraph("Three kinds:"), Bullets("a", "b")], [.. CardText.Blocks("Three kinds:\n- a\n- b")]);
    }

    [Fact]
    public void ABlankLineDoesNotEndAList()
    {
        Assert.Equal<CardText.Block[]>([Bullets("a", "b")], [.. CardText.Blocks("- a\n\n- b")]);
    }

    [Fact]
    public void NumbersAreKept()
    {
        Assert.Equal<CardText.Block[]>([new CardText.Block.Numbered([new("2", "second"), new("3", "third")])], [.. CardText.Blocks("2. second\n3) third")]);
    }

    [Fact]
    public void ALineUnderAnItemBelongsToIt()
    {
        Assert.Equal<CardText.Block[]>([Bullets("starts here and goes on"), new CardText.Block.Paragraph("New paragraph.")], [.. CardText.Blocks("- starts here\n  and goes on\n\nNew paragraph.")]);
    }

    [Fact]
    public void InlineMarksAreLeftForTheInlinePass()
    {
        Assert.Equal<CardText.Block[]>([Bullets("**bold** and `code`")], [.. CardText.Blocks("- **bold** and `code`")]);
        Assert.Equal<CardText.Block[]>([new CardText.Block.Paragraph("**Bold start** of a sentence.")], [.. CardText.Blocks("**Bold start** of a sentence.")]);
    }

    [Fact]
    public void AFigureAtTheStartIsNotAList()
    {
        Assert.Equal<CardText.Block[]>([new CardText.Block.Paragraph("1.5 seconds is too long.")], [.. CardText.Blocks("1.5 seconds is too long.")]);
        Assert.Equal<CardText.Block[]>([new CardText.Block.Paragraph("2024. A year.")], [.. CardText.Blocks("2024. A year.")]);
    }
}

/// Counts what opening a card reads.
internal sealed class CountingCards : IRoomsSource
{
    public int CardReads { get; private set; }

    public StoryQuestion Story(string id) => throw new FileNotFoundException();

    public Card Card(string id)
    {
        CardReads += 1;
        if (id == "gone") throw new FileNotFoundException();
        return new Card(id, id, $"What is {id}?", $"Answer {id}", [], "os", Difficulty.Easy);
    }
}

public class CardPanelModelTests
{
    private static RoomsModel Rooms(CountingCards source) => new(() => source, () => new RoomsMemoryStore());

    [Fact]
    public void OpeningACardReadsThatOneCardWithItsAnswerHidden()
    {
        var source = new CountingCards();
        var panel = new CardPanelModel();
        panel.Show("a", Rooms(source));
        Assert.Equal(1, source.CardReads);
        Assert.True(panel.Card?.Id == "a" && !panel.IsRevealed && !panel.IsMissing);
    }

    [Fact]
    public void AMarkNeedsTheAnswerSeen()
    {
        var rooms = Rooms(new CountingCards());
        var panel = new CardPanelModel();
        panel.Show("a", rooms);
        Assert.False(panel.Mark(CardMark.Knew, "a", rooms));
        Assert.False(rooms.Marks.ContainsKey("a"));
        panel.ToggleReveal();
        Assert.True(panel.Mark(CardMark.Partly, "a", rooms));
        Assert.Equal(CardMark.Partly, rooms.Marks["a"].Mark);
    }

    [Fact]
    public void AnAnswerTypedBeforeRevealingStaysThroughTheRevealAndGoesWithTheCard()
    {
        var rooms = Rooms(new CountingCards());
        var panel = new CardPanelModel();
        panel.Show("a", rooms);
        panel.Answer = "It is a cache.";
        panel.Reveal();
        // Shown above the real one, so it is kept through the reveal.
        Assert.True(panel.IsRevealed && panel.Answer == "It is a cache.");
        panel.Show("b", rooms);
        // Nothing carries to the next card, and nothing was saved.
        Assert.True(panel.Answer.Length == 0 && !panel.IsRevealed);
        Assert.Empty(rooms.Marks);
    }

    [Fact]
    public void CommandReturnOnlyEverRevealsAndNeedsACard()
    {
        var rooms = Rooms(new CountingCards());
        var panel = new CardPanelModel();
        panel.Reveal();
        Assert.False(panel.IsRevealed); // no card open
        panel.Show("a", rooms);
        panel.Reveal();
        panel.Reveal();
        Assert.True(panel.IsRevealed); // a second press leaves the answer up
    }

    [Fact]
    public void TheBareKeysRestWhileAnAnswerIsBeingTypedAndTheMarksWaitForTheReveal()
    {
        var rooms = Rooms(new CountingCards());
        var panel = new CardPanelModel();
        panel.Show("a", rooms);
        Assert.True(panel.BareKeysAct);
        panel.IsTyping = true;
        Assert.False(panel.BareKeysAct); // 1, 2, 3 and Space are letters in the box
        Assert.False(panel.Mark(CardMark.Knew, "a", rooms)); // and a mark needs the answer seen
        panel.Reveal();
        Assert.True(panel.BareKeysAct && !panel.IsTyping); // revealing takes the box away, so the keys are back
        Assert.True(panel.Mark(CardMark.Knew, "a", rooms));
        panel.Show("b", rooms);
        panel.IsTyping = true;
        panel.Show("c", rooms);
        Assert.True(panel.BareKeysAct); // another card starts with no box focused
    }

    [Fact]
    public void MovingToAnotherCardHidesTheAnswerAgainACardTheCatalogLostSaysSo()
    {
        var rooms = Rooms(new CountingCards());
        var panel = new CardPanelModel();
        panel.Show("a", rooms);
        panel.ToggleReveal();
        panel.Show("b", rooms);
        Assert.True(panel.Card?.Id == "b" && !panel.IsRevealed);
        panel.Show("gone", rooms);
        Assert.True(panel.IsMissing && panel.Card is null);
        panel.Show(null, rooms);
        Assert.True(!panel.IsMissing && panel.Card is null);
    }

    [Fact]
    public void AListsOrderForACardIsItsRowsSectionBySectionWithoutTheFilteredOnes()
    {
        var tree = ListOutline.Tree([
            ListOutlineTests.Placed("loose"), ListOutlineTests.Placed("a", "A"), ListOutlineTests.Placed("hidden", "A"),
            ListOutlineTests.Placed("b", "A", "B"), ListOutlineTests.Placed("c", "C"),
        ]);
        Assert.Equal(["loose", "a", "b", "c"], ListDetailView.ShownRows(tree, p => p.Item.Id != "hidden").Select(p => p.Item.Id));
    }

    [Fact]
    public void AMarkIsSavedWithItsCountAndRaisesTheMarks()
    {
        var rooms = Rooms(new CountingCards());
        var raised = 0;
        rooms.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(RoomsModel.Marks)) raised += 1; };
        Assert.True(rooms.Mark(CardMark.Not, "a", DateTimeOffset.UnixEpoch));
        Assert.True(rooms.Mark(CardMark.Knew, "a", DateTimeOffset.UnixEpoch.AddDays(1)));
        Assert.Equal(CardMark.Knew, rooms.Marks["a"].Mark);
        Assert.Equal(2, rooms.Marks["a"].Seen);
        Assert.Equal(2, raised);
    }
}

public class QuestionDeckTests
{
    [Fact]
    public void ADeckHoldsEachQuestionOnceAndAlwaysTheOneAskedFor()
    {
        var deck = new QuestionDeck(["a", "b", "a", "c"], "b");
        Assert.Equal(["a", "b", "c"], deck.Ids);
        Assert.Equal(["x"], new QuestionDeck(["a", "b"], "x").Ids);
    }

    [Fact]
    public void ItStepsAndStopsAtTheEnds()
    {
        var deck = new QuestionDeck(["a", "b", "c"], "a");
        Assert.Null(deck.Before("a"));
        Assert.Equal("b", deck.After("a"));
        Assert.Equal("b", deck.Before("c"));
        Assert.Null(deck.After("c"));
        Assert.Equal((2, 3), deck.Counter("b"));
    }

    [Fact]
    public void ARowsNumberIsWhatTheCounterSays()
    {
        var deck = new QuestionDeck(["c", "e"], "c", places: new() { ["c"] = 3, ["e"] = 5, ["z"] = 9 }, placeCount: 140);
        Assert.Equal((3, 140), deck.Counter("c"));
        Assert.Equal((5, 140), deck.Counter("e"));
        Assert.False(deck.Places.ContainsKey("z"));
    }

    [Fact]
    public void NextToDoGoesRoundToTheStart()
    {
        var deck = new QuestionDeck(["a", "b", "c", "d"], "a");
        Assert.Equal("d", deck.NextToDo("b", id => id is "d" or "a"));
        Assert.Equal("a", deck.NextToDo("d", id => id is "a"));
        Assert.Null(deck.NextToDo("a", _ => false));
    }

    [Fact]
    public void TwoDecksWithTheSameQuestionsAreTheSameDeck()
    {
        Assert.Equal(new QuestionDeck(["a", "b"], "a", "List", false), new QuestionDeck(["a", "b"], "b", "List", false));
        Assert.NotEqual(new QuestionDeck(["a", "b"], "a", "List", false), new QuestionDeck(["a", "b"], "a", "Other", false));
    }
}

public class RowClickTests
{
    [Fact]
    public void TheSecondClickOfADoubleClickIsTold()
    {
        Assert.False(RowClick.IsSecond());
        Assert.True(RowClick.IsSecond());
        var ran = 0;
        RowClick.OnFirst(() => ran += 1);
        Assert.Equal(1, ran);
    }
}
