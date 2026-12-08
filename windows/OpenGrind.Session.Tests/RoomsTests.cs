using System.Text;
using System.Text.Json;

namespace OpenGrind.Session.Tests;

/// The two reading rooms' engines: stories saved once and used on other questions, and card marks that persist. The card panel's
/// own rule (a mark only after Reveal) is in the panel.
public class RoomsTests
{
    internal static readonly DateTimeOffset T0 = DateTimeOffset.FromUnixTimeSeconds(1_800_000_000);

    internal static RoomsMemoryStore Store() => new();

    // MARK: Stories

    [Fact]
    public void AStorySavedOnceAnswersManyQuestions()
    {
        var book = new StoryBook(Store(), () => T0);
        var story = book.Save("The late migration", "A migration slipped.", "I cut scope.", "We shipped on time.", ["deadline", "ownership"]);
        book.Attach(story, "story-late-project");
        book.Attach(story, "story-tight-deadline");
        book.Attach(story, "story-late-project"); // twice is once

        Assert.Single(book.Stories());
        Assert.Equal([story.Id], book.Stories("story-late-project").Select(s => s.Id));
        Assert.Equal([story.Id], book.Stories("story-tight-deadline").Select(s => s.Id));
        Assert.Empty(book.Stories("story-unrelated"));
        Assert.Equal(["story-late-project", "story-tight-deadline"], book.Questions(story));
    }

    [Fact]
    public void EditingAStoryChangesItEverywhere()
    {
        var clock = T0;
        var store = Store();
        var book = new StoryBook(store, () => clock);
        var story = book.Save("First", "s", "a", "r", ["failure"]);
        book.Attach(story, "q1");
        book.Attach(story, "q2");
        clock = T0.AddSeconds(3600);
        story.Result = "A better result.";
        story.Themes = ["failure", "learning", "learning"];
        var updated = new StoryBook(store, () => clock).Update(story);

        Assert.Equal(clock, updated.UpdatedAt);
        Assert.Equal(T0, updated.CreatedAt);
        foreach (var q in new[] { "q1", "q2" })
        {
            var found = book.Stories(q);
            Assert.Single(found);
            Assert.Equal("A better result.", found[0].Result);
            Assert.Equal(["failure", "learning"], found[0].Themes);
        }
    }

    [Fact]
    public void ASecondBookOverTheSameStoreSeesTheStories()
    {
        var store = Store();
        var first = new StoryBook(store, () => T0);
        var story = first.Save("Kept", "s", "a", "r", ["conflict"]);
        first.Attach(story, "q1");

        var second = new StoryBook(store);
        Assert.Equal(["Kept"], second.Stories().Select(s => s.Title));
        Assert.Equal(["conflict"], second.Stories("q1")[0].Themes);
    }

    [Fact]
    public void SuggestionsShareThemesAndSkipWhatIsAttached()
    {
        var clock = T0;
        var book = new StoryBook(Store(), () => clock);
        var both = book.Save("both", "s", "a", "r", ["conflict", "feedback"]);
        clock = clock.AddSeconds(10);
        var one = book.Save("one", "s", "a", "r", ["conflict"]);
        clock = clock.AddSeconds(10);
        var other = book.Save("other", "s", "a", "r", ["deadline"]);

        var found = book.Suggestions(["conflict", "feedback"], "q");
        Assert.Equal(["both", "one"], found.Select(s => s.Title)); // two shared themes first
        Assert.DoesNotContain(found, s => s.Id == other.Id);

        book.Attach(both, "q");
        found = book.Suggestions(["conflict", "feedback"], "q");
        Assert.Equal(["one"], found.Select(s => s.Title)); // already attached: not suggested again
        Assert.Empty(book.Suggestions([], "q"));

        // Of two stories that fit equally, the one used on fewer questions comes first.
        book.Attach(one, "other-question-1");
        book.Attach(one, "other-question-2");
        var spare = book.Save("spare", "s", "a", "r", ["conflict"]);
        Assert.Equal(spare.Id, book.Suggestions(["conflict"], "fresh")[0].Id);
    }

    [Fact]
    public void DeletingAStoryRemovesItsUses()
    {
        var store = Store();
        var book = new StoryBook(store);
        var story = book.Save("gone", "s", "a", "r", ["failure"]);
        book.Attach(story, "q1");
        book.Delete(story);
        Assert.Empty(book.Stories());
        Assert.Empty(store.Uses());
        Assert.Empty(book.Stories("q1"));
    }

    [Fact]
    public void DetachingKeepsTheStory()
    {
        var book = new StoryBook(Store());
        var story = book.Save("kept", "s", "a", "r");
        book.Attach(story, "q1");
        book.Attach(story, "q2");
        book.Detach(story, "q1");
        Assert.Empty(book.Stories("q1"));
        Assert.Single(book.Stories("q2"));
        Assert.Single(book.Stories());
    }

    // MARK: Cards

    [Fact]
    public void AMarkIsKeptAndCountsEachTimeItIsSet()
    {
        var store = Store();
        store.SetMark(CardMark.Partly, "a", T0);
        store.SetMark(CardMark.Knew, "a", T0.AddSeconds(60));
        store.SetMark(CardMark.Not, "b", T0);
        var marks = store.AllMarks();
        Assert.Equal(new CardMarkRecord("a", CardMark.Knew, T0.AddSeconds(60), 2), marks["a"]);
        Assert.Equal(1, marks["b"].Seen);
    }

    [Fact]
    public void ReviewBringsBackWhatYouDidNotKnowThenPartlyThenTheOldestKnown()
    {
        static CardMarkRecord Record(string id, CardMark mark, double age) => new(id, mark, DateTimeOffset.FromUnixTimeSeconds(1_000_000).AddSeconds(-age));
        var all = new[] { Record("new-knew", CardMark.Knew, 1), Record("old-knew", CardMark.Knew, 90), Record("partly", CardMark.Partly, 5),
                          Record("new-not", CardMark.Not, 2), Record("old-not", CardMark.Not, 9), Record("removed", CardMark.Not, 500) };
        var marks = all.ToDictionary(r => r.QuestionID);
        var shelves = CardReview.Shelves(marks, all.Select(r => r.QuestionID).Where(id => id != "removed").ToHashSet());
        Assert.Equal([CardMark.Not, CardMark.Partly, CardMark.Knew], shelves.Select(s => s.Mark));
        Assert.Equal(["old-not", "new-not", "partly", "old-knew", "new-knew"], shelves.SelectMany(s => s.Ids));
        Assert.Empty(CardReview.Shelves([], ["a"]));
    }

    /// The Mac reads the card from a folder of files (`RoomsCatalog`, which has no twin); here the page is the JSON the catalog holds, and a
    /// question the catalog lacks is not found.
    [Fact]
    public void ACardPageReadsFromTheCatalogDirectory()
    {
        var json = """
            {"id": "card-process-vs-thread", "title": "Process versus thread", "statement": "What is the difference between a process and a thread?",
             "answer": "A process owns an address space; threads share it.", "points": ["own memory", "shared memory"], "theme": "os", "difficulty": "easy", "domain": "fundamentals"}
            """;
        var card = JsonSerializer.Deserialize(Encoding.UTF8.GetBytes(json), SessionJson.Default.Card) ?? throw new InvalidOperationException("no card");
        Assert.Equal(2, card.Points.Count);
        var (repo, temp) = CatalogRepositoryTests.Repo();
        using var _ = temp;
        Assert.ThrowsAny<Exception>(() => repo.Card("card-missing"));
    }
}
