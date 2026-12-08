using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// What a story's page and a card's panel share: a card reads with its answer, a mark outlives the model, a draft waits for its
/// question, a deck steps through its list, a story saved on one question is offered on the next, and a deleted one goes from all of them.
/// The Mac's suite publishes a folder of files (`RoomsCatalog`); here the catalog is the same questions held in memory.
public class RoomsModelTests
{
    private readonly PublishedRooms catalog = new();

    private RoomsModel Model(ICardMarkStoring? store = null)
    {
        var kept = store ?? new RoomsMemoryStore();
        return new RoomsModel(() => catalog, () => kept);
    }

    private void Card(string id, string answer) =>
        catalog.Cards[id] = new Card(id, id, $"What is {id}?", answer, ["a", "b"], "os", Difficulty.Easy);

    private void Story(string id, params string[] themes) =>
        catalog.Stories[id] = new StoryQuestion(id, id, $"Tell me about {id}.", [.. themes],
            [new StoryQuestion.FollowUp("What did you do?", "Your own part.")], [new StoryQuestion.RubricRow("Ownership", "I did.", "We did.")], Difficulty.Medium);

    [Fact]
    public void ACardReadsWithItsAnswerAndAMarkOutlivesTheModel()
    {
        Card("card-one", "Secret one.");
        Card("card-two", "Secret two.");
        var store = new RoomsMemoryStore();
        var model = Model(store);
        var changes = 0;
        model.Updated = () => changes += 1;
        model.Reload();
        Assert.Equal("Secret one.", model.Card("card-one")?.Answer);
        Assert.Null(model.Card("no-such-card"));
        Assert.True(model.Mark(CardMark.Partly, "card-one"));
        Assert.True(model.Mark(CardMark.Knew, "card-one"));
        Assert.True(model.Marks["card-one"].Mark == CardMark.Knew && model.Marks["card-one"].Seen == 2);
        // Each mark tells Explore its status column changed.
        Assert.Equal(2, changes);

        var again = Model(store);
        again.Reload();
        Assert.Equal(CardMark.Knew, again.Marks["card-one"].Mark);
        Assert.False(again.Marks.ContainsKey("card-two"));
    }

    [Fact]
    public async Task AQuestionTheCatalogLacksIsSaidSo()
    {
        Story("story-a", "conflict");
        var model = Model();
        await model.OpenStory("story-gone");
        Assert.True(model.Story is null && model.MissingStory == "story-gone");
        // A missing question is not a problem with your saved data.
        Assert.Null(model.Problem);
        await model.OpenStory("story-a");
        Assert.True(model.Story?.Id == "story-a" && model.MissingStory is null);
    }

    [Fact]
    public async Task ADraftWaitsForItsQuestionUntilSaved()
    {
        Story("story-a", "conflict");
        var model = Model();
        var changes = 0;
        model.Updated = () => changes += 1;
        await model.OpenStory("story-a");
        model.Drafts["story-a"] = new StoryDraft("", "We shipped late.", "", "");
        await model.OpenStory("story-a");
        // Coming back finds what was typed.
        Assert.Equal("We shipped late.", model.Drafts["story-a"].Situation);
        model.SaveNewStory("", "We shipped late.", "I cut scope.", "On time next.");
        Assert.False(model.Drafts.ContainsKey("story-a"));
        // An untitled story takes the question's title.
        Assert.Equal("story-a", model.Attached.FirstOrDefault()?.Title);
        Assert.Equal(1, changes);
    }

    [Fact]
    public async Task ADraftIsKeptOnDiskAndComesBackAfterAQuit()
    {
        Story("story-a", "conflict");
        var store = new RoomsMemoryStore();
        var first = Model(store);
        await first.OpenStory("story-a");
        first.Drafts["story-a"] = new StoryDraft("Late", "We shipped late.", "", "");
        Assert.Null(store.KeptStoryDraft(StoryDraftKind.New, "story-a")); // nothing is written until typing pauses
        first.KeepDraftsNow();
        Assert.Equal("We shipped late.", store.KeptStoryDraft(StoryDraftKind.New, "story-a")?.Situation);

        // A new run of the app: the question's page finds what was typed.
        var second = Model(store);
        await second.OpenStory("story-a");
        Assert.Equal(new StoryDraft("Late", "We shipped late.", "", ""), second.Drafts["story-a"]);
        second.SaveNewStory("Late", "We shipped late.", "I cut scope.", "On time next.");
        Assert.Null(store.KeptStoryDraft(StoryDraftKind.New, "story-a")); // saved, the draft is gone from disk too
        var third = Model(store);
        await third.OpenStory("story-a");
        Assert.False(third.Drafts.ContainsKey("story-a"));
    }

    [Fact]
    public async Task ADraftEmptiedOrDroppedIsForgotten()
    {
        Story("story-a", "conflict");
        var store = new RoomsMemoryStore();
        var model = Model(store);
        await model.OpenStory("story-a");
        model.Drafts["story-a"] = new StoryDraft("", "x", "", "");
        model.KeepDraftsNow();
        model.Drafts.Remove("story-a");
        model.KeepDraftsNow();
        Assert.Null(store.KeptStoryDraft(StoryDraftKind.New, "story-a"));
    }

    [Fact]
    public async Task ADraftIsKeptAfterAPauseInTyping()
    {
        Story("story-a", "conflict");
        var store = new RoomsMemoryStore();
        var model = Model(store);
        await model.OpenStory("story-a");
        model.Drafts["story-a"] = new StoryDraft("", "a", "", "");
        model.KeepDraftsSoon();
        model.Drafts["story-a"] = new StoryDraft("", "ab", "", "");
        model.KeepDraftsSoon();
        for (var i = 0; i < 100 && store.KeptStoryDraft(StoryDraftKind.New, "story-a") is null; i++) await Task.Delay(50);
        // The last words, written once typing stopped.
        Assert.Equal("ab", store.KeptStoryDraft(StoryDraftKind.New, "story-a")?.Situation);
    }

    [Fact]
    public async Task AChangeToASavedStoryIsKeptUntilSavedOrChangedBack()
    {
        Story("story-a", "conflict");
        var store = new RoomsMemoryStore();
        var first = Model(store);
        await first.OpenStory("story-a");
        first.SaveNewStory("Mine", "s", "a", "r");
        var saved = Assert.Single(first.Attached);
        var changed = saved with { Situation = "s, and more" };
        first.Edits[saved.Id] = changed;
        first.KeepDraftsNow();
        Assert.Equal("s, and more", store.KeptStoryDraft(StoryDraftKind.Edit, saved.Id)?.Situation);

        var second = Model(store);
        await second.OpenStory("story-a");
        // The story as saved, with what was typed in place.
        Assert.Equal("s, and more", second.Edits[saved.Id].Situation);
        Assert.Equal("Mine", second.Edits[saved.Id].Title);
        second.Edits.Remove(saved.Id);
        second.KeepDraftsNow();
        Assert.Null(store.KeptStoryDraft(StoryDraftKind.Edit, saved.Id)); // changed back to what is saved, nothing is kept

        second.Edits[saved.Id] = changed;
        second.KeepDraftsNow();
        Assert.True(second.Update(changed));
        Assert.Null(store.KeptStoryDraft(StoryDraftKind.Edit, saved.Id)); // saved, it is gone from disk
        var third = Model(store);
        await third.OpenStory("story-a");
        Assert.False(third.Edits.ContainsKey(saved.Id));
        Assert.Equal("s, and more", third.Attached.First().Situation);
    }

    [Fact]
    public async Task OnlyAQuestionsFirstStoryPutsUpTheCard()
    {
        Story("story-a", "conflict");
        Story("story-b", "conflict");
        var model = Model();
        await model.OpenStory("story-a");
        model.SaveNewStory("The launch", "We shipped late again.", "I cut scope.", "");
        var written = Assert.IsType<StoryWritten>(model.Written);
        Assert.True(written.QuestionID == "story-a" && written.Title == "The launch");
        // A part left empty isn't ticked.
        Assert.Equal([new StoryWritten.Part("What was happening", 4), new StoryWritten.Part("What you did", 3)], written.Parts);
        Assert.True(written.Stories == 1 && written.Uses == 1);
        Assert.True(written.StoriesLine == "1 story written" && written.UsesLine == "Used on 1 question");

        // Save changes is no first save.
        model.DismissWritten();
        var changed = model.Attached.First() with { Result = "On time next." };
        Assert.True(model.Update(changed));
        Assert.Null(model.Written);

        // A second story on a question that has one is no first save either.
        model.SaveNewStory("Another", "s", "a", "r");
        Assert.Null(model.Written);

        // Another question's first story is, and counts every story written.
        await model.OpenStory("story-b");
        model.SaveNewStory("", "s", "a", "r");
        Assert.True(model.Written?.QuestionID == "story-b" && model.Written?.Stories == 3 && model.Written?.Title == "story-b");
        // Another question's page dismisses it.
        await model.OpenStory("story-a");
        Assert.Null(model.Written);
    }

    [Fact]
    public async Task AQuestionKnowsWhetherAStoryIsWrittenForIt()
    {
        Story("s1", "teamwork");
        var model = Model();
        await model.OpenStory("s1");
        Assert.DoesNotContain("s1", model.QuestionsWithStory);
        model.SaveNewStory("The launch", "s", "a", "r");
        Assert.Contains("s1", model.QuestionsWithStory);
        model.Detach(Assert.Single(model.Attached));
        // Taken off the question, the row says so at once.
        Assert.DoesNotContain("s1", model.QuestionsWithStory);
    }

    [Fact]
    public void ADeckStepsThroughItsListOnceEach()
    {
        var deck = new QuestionDeck(["a", "b", "a", "c"], "b");
        Assert.Equal(["a", "b", "c"], deck.Ids);
        Assert.True(deck.Before("a") is null && deck.After("a") == "b");
        Assert.True(deck.Before("c") == "b" && deck.After("c") is null);
        Assert.Equal(2, deck.Position("c"));
        // A list that lost the card shows it alone.
        Assert.Equal(["z"], new QuestionDeck(["a", "b"], "z").Ids);
        Assert.Equal(["z"], new QuestionDeck([], "z").Ids);
    }

    [Fact]
    public async Task DeletingAStoryTakesItOffEveryQuestion()
    {
        Story("story-a", "conflict");
        Story("story-b", "conflict");
        var model = Model();
        model.Reload();
        await model.OpenStory("story-a");
        model.SaveNewStory("The launch", "s", "a", "r");
        var saved = Assert.Single(model.Attached);
        await model.OpenStory("story-b");
        model.Attach(saved);
        Assert.Equal(2, model.Uses(saved));
        Assert.Equal(["story-a", "story-b"], model.QuestionsWithStory.Order(StringComparer.Ordinal));
        var changes = 0;
        model.Updated = () => changes += 1;
        model.Delete(saved);
        Assert.True(model.Attached.Count == 0 && model.MyStories.Count == 0);
        // The question not on screen says so at once too.
        Assert.Empty(model.QuestionsWithStory);
        // Explore's Written column reads it again.
        Assert.Equal(1, changes);
    }

    [Fact]
    public async Task AStoryThatCouldNotBeDeletedStays()
    {
        Story("story-a", "conflict");
        var model = Model(new UndeletableStories());
        await model.OpenStory("story-a");
        model.SaveNewStory("The launch", "s", "a", "r");
        var saved = Assert.Single(model.Attached);
        model.Delete(saved);
        Assert.Equal([saved.Id], model.Attached.Select(s => s.Id));
        Assert.Equal(["story-a"], model.QuestionsWithStory);
        Assert.NotNull(model.Problem);
    }

    [Fact]
    public void TheDeleteQuestionSaysHowManyLoseTheStory()
    {
        Assert.Equal("This can't be undone.", StoryDeleteWords.Message(1));
        Assert.Equal("It's used on 3 questions and goes from all of them. This can't be undone.", StoryDeleteWords.Message(3));
    }

    [Fact]
    public async Task AStorySavedOnOneQuestionIsOfferedOnTheNext()
    {
        Story("story-a", "conflict");
        Story("story-b", "conflict", "feedback");
        Story("story-c", "deadline");
        var model = Model();
        model.Reload();
        await model.OpenStory("story-a");
        Assert.Equal("story-a", model.Story?.Title);
        model.SaveNewStory("The review fight", "s", "a", "r");
        Assert.Equal(["The review fight"], model.Attached.Select(s => s.Title));

        await model.OpenStory("story-b");
        Assert.Empty(model.Attached);
        Assert.Equal(["The review fight"], model.Suggestions.Select(s => s.Title));
        model.Attach(model.Suggestions[0]);
        Assert.Single(model.Attached);
        Assert.Empty(model.Suggestions);

        await model.OpenStory("story-c"); // no theme in common
        Assert.Empty(model.Suggestions);
        model.Update(model.MyStories[0] with { Result = "Better." });
        await model.OpenStory("story-a");
        Assert.Equal("Better.", model.Attached.FirstOrDefault()?.Result);
    }
}

/// The questions the catalog would publish, held in memory.
internal sealed class PublishedRooms : IRoomsSource
{
    public Dictionary<string, StoryQuestion> Stories { get; } = [];
    public Dictionary<string, Card> Cards { get; } = [];

    public StoryQuestion Story(string id) => Stories.TryGetValue(id, out var story) ? story : throw new ProblemLibraryError.NotFound(id);
    public Card Card(string id) => Cards.TryGetValue(id, out var card) ? card : throw new ProblemLibraryError.NotFound(id);
}

/// A store whose delete fails, as a full or read-only disk would.
internal sealed class UndeletableStories : IStoryStoring, ICardMarkStoring
{
    private readonly RoomsMemoryStore store = new();

    public Dictionary<string, DateTimeOffset> StoryDates() => ((IStoryStoring)store).StoryDates();
    public List<Story> AllStories() => store.AllStories();
    public void Save(Story story) => store.Save(story);
    public void Delete(string storyID) => throw new UnauthorizedAccessException("You don't have permission to save the file.");
    public void Attach(string storyID, string questionID, DateTimeOffset at) => store.Attach(storyID, questionID, at);
    public void Detach(string storyID, string questionID) => store.Detach(storyID, questionID);
    public List<(string StoryID, string QuestionID)> Uses() => store.Uses();
    public Dictionary<string, CardMarkRecord> AllMarks() => store.AllMarks();
    public void SetMark(CardMark mark, string questionID, DateTimeOffset at) => store.SetMark(mark, questionID, at);
}
