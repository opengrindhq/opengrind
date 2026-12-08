using OpenGrind.Core;
using OpenGrind.Data;

namespace OpenGrind.Session.Tests;

/// Stories and card marks in user.db, through the data layer's own store: the tables come from formats/user.sql, nothing is kept
/// in a second connection, and a file that cannot be written is read but not changed.
public class UserRoomsStorageTests
{
    internal static readonly DateTimeOffset T0 = DateTimeOffset.FromUnixTimeSeconds(1_800_000_000);

    internal static UserStore Open(TemporaryDirectory temp) => UserProgressTests.Store(temp.Url);

    [Fact]
    public void StoriesAndUsesSurviveReopeningTheFile()
    {
        using var temp = new TemporaryDirectory();
        var first = Open(temp);
        var book = new StoryBook(new UserRoomsStorage(first), () => T0);
        var story = book.Save("The late migration", "s", "a", "r", ["deadline", "ownership"]);
        book.Attach(story, "story-late-project");
        book.Attach(story, "story-tight-deadline");
        book.Attach(story, "story-late-project"); // twice is once
        first.Close();

        var again = new StoryBook(new UserRoomsStorage(Open(temp)));
        Assert.Equal(["The late migration"], again.Stories().Select(s => s.Title));
        Assert.Equal(["deadline", "ownership"], again.Stories()[0].Themes);
        Assert.Equal(T0, again.Stories()[0].CreatedAt);
        Assert.Equal(["story-late-project", "story-tight-deadline"], again.Questions(story));
    }

    [Fact]
    public void CustomTestsSurviveReopeningTheFileAndAnEmptyListForgetsThem()
    {
        using var temp = new TemporaryDirectory();
        List<CustomTest> tests = [new("custom-1", ["[1, 2", "3"]), new("custom-2", ["[4]", "0"])];
        var first = Open(temp);
        new UserRoomsStorage(first).SaveCustomTests(tests, "q1", T0);
        first.Close();
        var again = new UserRoomsStorage(Open(temp));
        Assert.Equal(tests, again.CustomTests("q1")); // kept as typed, a field that doesn't read included
        Assert.Empty(again.CustomTests("q2"));
        again.SaveCustomTests([], "q1", T0);
        Assert.Empty(again.CustomTests("q1"));
    }

    [Fact]
    public void StoryDraftsSurviveReopeningTheFileAndAClearForgetsThem()
    {
        using var temp = new TemporaryDirectory();
        var draft = new StoryDraft("Late launch", "We were behind.", "", "");
        var change = new StoryDraft("Better name", "a", "b", "c");
        var firstFile = Open(temp);
        var first = new UserRoomsStorage(firstFile);
        first.SaveStoryDraft(draft, StoryDraftKind.New, "story-late-project", T0);
        first.SaveStoryDraft(change, StoryDraftKind.Edit, "story-1", T0);
        first.SaveStoryDraft(new StoryDraft("", "later", "", ""), StoryDraftKind.New, "story-late-project", T0);
        firstFile.Close();
        var again = new UserRoomsStorage(Open(temp));
        Assert.Equal("later", again.KeptStoryDraft(StoryDraftKind.New, "story-late-project")?.Situation); // saving again replaces the draft
        Assert.Equal(change, again.KeptStoryDraft(StoryDraftKind.Edit, "story-1")); // a new story and a saved story's change are kept apart
        Assert.Null(again.KeptStoryDraft(StoryDraftKind.New, "story-1"));
        Assert.Null(again.KeptStoryDraft(StoryDraftKind.Edit, "story-other"));
        again.ClearStoryDraft(StoryDraftKind.New, "story-late-project");
        again.ClearStoryDraft(StoryDraftKind.New, "story-late-project");
        Assert.Null(again.KeptStoryDraft(StoryDraftKind.New, "story-late-project"));
        Assert.Equal(change, again.KeptStoryDraft(StoryDraftKind.Edit, "story-1"));
    }

    [Fact]
    public void DeletingAStoryForgetsItsUnsavedChange()
    {
        using var temp = new TemporaryDirectory();
        var storage = new UserRoomsStorage(Open(temp));
        var book = new StoryBook(storage, () => T0);
        var made = book.Save("Mine", "a", "b", "c", []);
        storage.SaveStoryDraft(new StoryDraft("Mine", "changed"), StoryDraftKind.Edit, made.Id, T0);
        storage.SaveStoryDraft(new StoryDraft("", "another"), StoryDraftKind.New, made.Id, T0);
        book.Delete(made);
        Assert.Null(storage.KeptStoryDraft(StoryDraftKind.Edit, made.Id));
        Assert.NotNull(storage.KeptStoryDraft(StoryDraftKind.New, made.Id)); // a draft on a question is not the story's
    }

    [Fact]
    public void EditingAndDeletingAStoryTouchesEveryUse()
    {
        using var temp = new TemporaryDirectory();
        var storage = new UserRoomsStorage(Open(temp));
        var book = new StoryBook(storage, () => T0);
        var story = book.Save("First", "s", "a", "r", ["failure"]);
        book.Attach(story, "q1");
        book.Attach(story, "q2");
        story.Result = "A better result.";
        story.Themes = ["failure", "learning"];
        new StoryBook(storage, () => T0.AddSeconds(60)).Update(story);
        foreach (var q in new[] { "q1", "q2" })
        {
            var found = book.Stories(q);
            Assert.Equal("A better result.", found[0].Result);
            Assert.Equal(["failure", "learning"], found[0].Themes);
        }
        book.Delete(story);
        Assert.Empty(storage.Uses());
        Assert.Empty(book.Stories());
    }

    [Fact]
    public void MarksPersistAndCount()
    {
        using var temp = new TemporaryDirectory();
        var first = Open(temp);
        var storage = new UserRoomsStorage(first);
        storage.SetMark(CardMark.Partly, "card-a", T0);
        storage.SetMark(CardMark.Knew, "card-a", T0.AddSeconds(60));
        storage.SetMark(CardMark.Not, "card-b", T0);
        first.Close();

        var marks = new UserRoomsStorage(Open(temp)).AllMarks();
        Assert.Equal(new CardMarkRecord("card-a", CardMark.Knew, T0.AddSeconds(60), 2), marks["card-a"]);
        Assert.Equal(CardMark.Not, marks["card-b"].Mark);
    }

    [Fact]
    public void AFileANewerAppMadeIsReadButNotChanged()
    {
        using var temp = new TemporaryDirectory();
        var store = Open(temp);
        var book = new StoryBook(new UserRoomsStorage(store), () => T0);
        book.Save("Kept", "s", "a", "r");
        store.Database!.SetUserVersion(99);
        store.Close();

        var newer = Open(temp);
        Assert.False(newer.CanWrite);
        var storage = new UserRoomsStorage(newer);
        Assert.Equal(["Kept"], storage.AllStories().Select(s => s.Title)); // reads work
        Assert.Throws<UserProgressError.SavingPaused>(() => storage.SetMark(CardMark.Knew, "card-a", T0));
        Assert.Throws<UserProgressError.SavingPaused>(() => storage.Save(new Story("New")));
        Assert.Empty(storage.AllMarks());
    }
}
