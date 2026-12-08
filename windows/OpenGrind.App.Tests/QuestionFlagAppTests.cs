// Ported in part: who sees Flag and with which reasons, the hiding rules, the send rule, storing, sign-in, reopening and discarding, and the talk
// key while the sheet is up. Missing: what needs the catalog, the rooms or the real app model (subjectsFromTheCatalog,
// practiceRoomHidesTheTitle, aRoomKnowsTheLastFailedTest, flagOfferFollowsTheQuestion, progressIsUntouched's progress half, and the live
// room's clock, voice and talker around the sheet).
using OpenGrind.Core;
using OpenGrind.Dossier;
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// Flagging a question in the app: who sees Flag, what the sheet is told, when sign-in is asked for, and what a room does around the sheet. The
/// app here is the demo: it stores and never sends. The Session tests have the outbox against a stub server.
public class QuestionFlagAppTests
{
    private static QuestionFlagSubject Subject(string id = "pair-gap") => new(id, "Pair With Gap", QuestionFlagKind.AllCases);

    private static Task OnWindow(Func<Task> body)
    {
        var thread = new WindowThread();
        return thread.Run(body).ContinueWith(t => { thread.Dispose(); return t; }).Unwrap();
    }

    private static readonly QuestionFlagState SignedOut = new QuestionFlagState.Unsent(new QuestionFlagState.WaitingType.SignedOut());

    // Who sees it, and which reasons

    /// DSA and SQL offer all four reasons.
    [Fact]
    public void ReasonsOnCodedQuestions()
    {
        foreach (var domain in new[] { "dsa", "sql" })
        {
            var entry = new CatalogEntry("q", "Q", Difficulty.Easy, [], domain: domain);
            Assert.Equal([QuestionFlagKind.Statement, QuestionFlagKind.Test, QuestionFlagKind.Solution, QuestionFlagKind.Other], QuestionFlagSubject.Of(entry)!.Reasons);
        }
    }

    /// System design has no tests, and a solution only when its listing says so.
    [Fact]
    public void ReasonsOnSystemDesign()
    {
        var without = new SystemDesignListing("hld-x", "X", null, "hld", "c", SystemDesignDifficulty.Hard, false);
        Assert.Equal([QuestionFlagKind.Statement, QuestionFlagKind.Other], QuestionFlagSubject.Of(without).Reasons);
        var with = new SystemDesignListing("hld-y", "Y", null, "hld", "c", SystemDesignDifficulty.Hard, true);
        Assert.Equal([QuestionFlagKind.Statement, QuestionFlagKind.Solution, QuestionFlagKind.Other], QuestionFlagSubject.Of(with).Reasons);
    }

    /// A Reported question has nothing to correct, so no Flag.
    [Fact]
    public void HiddenOnReported()
    {
        var reported = new CatalogEntry("r", "R", Difficulty.Easy, [], status: "reported");
        Assert.Null(QuestionFlagSubject.Of(reported));
    }

    // Hiding rules

    /// With the identity hidden, the sheet is told "Today's problem", never the title.
    [Fact]
    public void NoTitleWhenHidden()
    {
        var hidden = Subject().InRoom(isIdentityHidden: true, lastFailedTest: null, openedAt: DateTimeOffset.UtcNow);
        Assert.Equal("Today's problem", hidden.Title);
        Assert.DoesNotContain("Pair With Gap", hidden.ToString());
        Assert.Equal("Pair With Gap", Subject().InRoom(isIdentityHidden: false, lastFailedTest: null, openedAt: DateTimeOffset.UtcNow).Title);
    }

    /// A room ignores earlier flags when the identity is hidden, and not otherwise.
    [Fact]
    public Task ARoomIgnoresEarlierFlagsWhenHidden() => OnWindow(async () =>
    {
        using var temp = new TemporaryFolder();
        var app = new AppModel(temp.Path);
        app.QuestionFlags = [new LocalQuestionFlag(null, "pair-gap", "statement", status: LocalQuestionFlag.Open, at: DateTimeOffset.UtcNow.AddHours(-1))];
        Assert.IsType<QuestionFlagState.Open>(app.FlagState(Subject()));
        var named = Subject().InRoom(isIdentityHidden: false, lastFailedTest: null, openedAt: DateTimeOffset.UtcNow);
        Assert.IsType<QuestionFlagState.Open>(app.FlagState(named)); // a named question's room shows it
        var hidden = Subject().InRoom(isIdentityHidden: true, lastFailedTest: null, openedAt: DateTimeOffset.UtcNow.AddMinutes(-1));
        Assert.IsType<QuestionFlagState.None>(app.FlagState(hidden)); // a filled icon on a random pick would hint which one it is
        Assert.Null(app.FlagWaiting(hidden));

        // One made in this room does show.
        app.Flag(hidden, QuestionFlagKind.Statement, "It says one-based.", inRoom: true);
        Assert.Equal(SignedOut, app.FlagState(hidden));
        await Task.CompletedTask;
    });

    // Sending and sign-in

    /// Send is disabled with no note, unless the kind is test and a failed test is known.
    [Fact]
    public void SendRule()
    {
        Assert.False(QuestionFlagWords.CanSend(QuestionFlagKind.Statement, "", null));
        Assert.False(QuestionFlagWords.CanSend(QuestionFlagKind.Test, "", null));
        Assert.True(QuestionFlagWords.CanSend(QuestionFlagKind.Test, "", "t1"));
        Assert.False(QuestionFlagWords.CanSend(QuestionFlagKind.Other, "", "t1"));
        Assert.True(QuestionFlagWords.CanSend(QuestionFlagKind.Other, "x", null));
    }

    /// Signed out, Send saves at once and sign-in opens after the sheet has gone, once per run.
    [Fact]
    public Task SignedOutSendAsksOnce() => OnWindow(async () =>
    {
        using var temp = new TemporaryFolder();
        var app = new AppModel(temp.Path);
        Assert.Null(app.Account);
        app.Flag(Subject(), QuestionFlagKind.Statement, " It says one-based. ");

        Assert.False(app.IsSignInPresented); // not while the flag sheet is still closing
        var stored = new UserFlagStore(app.UserStore!).Load();
        Assert.Single(stored); // stored before anything else happens
        Assert.True(stored[0].Note == "It says one-based." && stored[0].IsUnsent);
        Assert.Equal(SignedOut, app.FlagState(Subject()));

        await Wait.Eventually(() => app.IsSignInPresented);
        Assert.Equal("to send your flag", app.SignInReason);

        app.IsSignInPresented = false;
        app.Flag(Subject("another"), QuestionFlagKind.Other, "Something else.");
        await Wait.Quiet(600);
        Assert.False(app.IsSignInPresented); // at most once per app run
    });

    /// In a room, Send saves and never asks: it would take someone out of a live session.
    [Fact]
    public Task ARoomNeverAsks() => OnWindow(async () =>
    {
        using var temp = new TemporaryFolder();
        var app = new AppModel(temp.Path);
        app.Flag(Subject(), QuestionFlagKind.Statement, "It says one-based.", inRoom: true);
        await Wait.Quiet(600);
        Assert.False(app.IsSignInPresented);
        Assert.Single(app.QuestionFlags);
        Assert.Equal(SignedOut, app.FlagState(Subject())); // the page's line asks later
    });

    /// With no network, sign-in isn't offered: it can only fail.
    [Fact]
    public Task NoNetworkNoAsk() => OnWindow(async () =>
    {
        using var temp = new TemporaryFolder();
        var app = new AppModel(temp.Path) { HasNetwork = false };
        app.Flag(Subject(), QuestionFlagKind.Statement, "It says one-based.");
        await Wait.Quiet(600);
        Assert.False(app.IsSignInPresented);
        Assert.Single(app.QuestionFlags);
    });

    /// The demo stores and never sends.
    [Fact]
    public Task TheDemoNeverSends() => OnWindow(async () =>
    {
        using var temp = new TemporaryFolder();
        var app = new AppModel(temp.Path) { Account = new CommunityClient.Account("s", "l", "2016-09-13", true) };
        app.Flag(Subject(), QuestionFlagKind.Statement, "It says one-based.", inRoom: true);
        await app.FlushFlags();
        Assert.False(app.IsSendingFlags);
        Assert.True(app.QuestionFlags[0].IsUnsent);
        Assert.Equal("It says one-based.", app.QuestionFlags[0].Note);
    });

    /// Reopening changes the same flag, and Discard takes it and its note away.
    [Fact]
    public Task ReopeningAndDiscarding() => OnWindow(async () =>
    {
        using var temp = new TemporaryFolder();
        var app = new AppModel(temp.Path);
        app.Flag(Subject(), QuestionFlagKind.Statement, "First words.", inRoom: true);
        var waiting = app.FlagWaiting(Subject())!;
        Assert.True(waiting.Note == "First words." && waiting.Kind == "statement");

        app.Flag(Subject(), QuestionFlagKind.Solution, "Second words.", waiting.ClientID, inRoom: true);
        Assert.Single(app.QuestionFlags);
        Assert.Equal(waiting.ClientID, app.QuestionFlags[0].ClientID);
        Assert.True(app.QuestionFlags[0].Note == "Second words." && app.QuestionFlags[0].Kind == "solution");

        app.DiscardFlag(waiting.ClientID);
        Assert.Empty(app.QuestionFlags);
        Assert.Empty(new UserFlagStore(app.UserStore!).Load()); // gone from disk too
        Assert.IsType<QuestionFlagState.None>(app.FlagState(Subject()));
        await Task.CompletedTask;
    });

    /// A failed test goes only with kind test.
    [Fact]
    public Task AFailedTestGoesOnlyWithTest() => OnWindow(async () =>
    {
        using var temp = new TemporaryFolder();
        var app = new AppModel(temp.Path);
        var inRoom = Subject() with { LastFailedTest = "two-zeros" };
        app.Flag(inRoom, QuestionFlagKind.Test, "", inRoom: true);
        Assert.True(app.QuestionFlags[0].TestID == "two-zeros" && app.QuestionFlags[0].Note is null);
        app.Flag(inRoom, QuestionFlagKind.Statement, "Words.", inRoom: true);
        Assert.Null(app.QuestionFlags[1].TestID);
        await Task.CompletedTask;
    });

    /// Flags stay out of the progress tables: the note lives in the outbox row alone, and goes with the flag.
    [Fact]
    public Task ProgressIsUntouched() => OnWindow(async () =>
    {
        using var temp = new TemporaryFolder();
        var app = new AppModel(temp.Path);
        app.Flag(Subject(), QuestionFlagKind.Statement, "It says one-based.", inRoom: true);
        var db = app.UserStore!.Database!;
        Assert.Equal(0, db.ScalarInt("SELECT count(*) FROM my_flag WHERE COALESCE(reason, '') LIKE '%one-based%'"));
        Assert.Equal(1, db.ScalarInt("SELECT count(*) FROM outbox WHERE body LIKE '%one-based%'"));
        app.DiscardFlag(app.QuestionFlags[0].ClientID);
        Assert.Equal(0, db.ScalarInt("SELECT count(*) FROM outbox"));
        await Task.CompletedTask;
    });

    /// A new launch reads the flags back.
    [Fact]
    public Task ALaunchReadsThemBack() => OnWindow(async () =>
    {
        using var temp = new TemporaryFolder();
        var first = new AppModel(temp.Path);
        first.Flag(Subject(), QuestionFlagKind.Statement, "It says one-based.", inRoom: true);
        var second = new AppModel(temp.Path);
        // Dates are stored to the second.
        Assert.Equal(new UserFlagStore(first.UserStore!).Load(), second.QuestionFlags);
        Assert.Equal(SignedOut, second.FlagState(Subject()));
        await Task.CompletedTask;
    });

    /// The talk key means nothing while the sheet is up, and works again after.
    [Fact]
    public void TheTalkKeyIsIgnored()
    {
        var sheetUp = false;
        List<bool> changes = [];
        var monitor = new TalkKeyMonitor(TalkKey.RightOption, () => sheetUp, changes.Add);
        try
        {
            monitor.Handle(true);
            monitor.Handle(false);
            Assert.Equal([true, false], changes);

            changes.Clear();
            sheetUp = true;
            monitor.Handle(true);
            monitor.Handle(false);
            Assert.Empty(changes); // typing a note with the key down starts no turn

            // Held when the sheet opened: the next word from the key ends the turn.
            sheetUp = false;
            monitor.Handle(true);
            Assert.Equal([true], changes);
            sheetUp = true;
            monitor.Handle(false);
            Assert.Equal([true, false], changes);

            sheetUp = false;
            changes.Clear();
            monitor.Handle(true);
            Assert.Equal([true], changes); // works again once the sheet has closed
            monitor.Handle(false);
        }
        finally
        {
            monitor.Stop();
        }
    }
}
