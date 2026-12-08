// Ported in part: the flush against a stub server, the sheet holding its flag and a flag changing as it goes. Missing: what signing in, coming
// back to the app, the network coming back and /me do (signInSendsTheOutbox, becameActiveTries, networkBackTries, whatMeSays, meSignsOut), which
// live in parts of the app model these tests can't build.
using OpenGrind.Session;

namespace OpenGrind.App.Tests;

/// The app's own flush against a stub server: what each answer does to the account and the page, and when the app tries. The demo app is told to
/// send here; everywhere else it only stores. Each test runs on a thread of its own, as the window's, so the model is touched one thing at a time.
public class QuestionFlagSendingTests
{
    private static readonly QuestionFlagSubject Subject = new("two-sum", "Two Sum", QuestionFlagKind.AllCases);
    private static readonly FlagStub.Reply Ok = new(200, """{"ok":true}""");

    private static AppModel SignedInApp(FlagStub stub, string root, bool canPost = true, string since = "2016-09-13")
    {
        var app = new AppModel(root);
        app.FlagSendingState.SendsInDemo = true;
        app.CommunitySession = stub.Session();
        app.ApiBase = stub.Base;
        app.Account = new CommunityClient.Account("a-session", "someone", since, canPost);
        return app;
    }

    /// A flag stored, and one flush.
    private static async Task FlagAndWait(AppModel app)
    {
        app.ChangeFlags(flags => flags.Save(Subject.Id, QuestionFlagKind.Statement, "It says one-based.", null));
        await app.FlushFlags();
    }

    private static Task OnWindow(Func<Task> body)
    {
        var thread = new WindowThread();
        return thread.Run(body).ContinueWith(t => { thread.Dispose(); return t; }).Unwrap();
    }

    /// A 200: the button reads Flagged, the note is gone from disk, nothing is left to try.
    [Fact]
    public Task Stored() => OnWindow(async () =>
    {
        var stub = new FlagStub(Ok);
        using var temp = new TemporaryFolder();
        var app = SignedInApp(stub, temp.Path);
        app.Flag(Subject, QuestionFlagKind.Statement, "It says one-based.", inRoom: true);
        await Wait.Eventually(() => app.FlagState(Subject) is QuestionFlagState.Open);

        Assert.Equal("Flagged", app.FlagState(Subject).ButtonTitle);
        Assert.Null(app.QuestionFlags[0].Note);
        var kept = app.UserStore!.Database!.ScalarInt("SELECT count(*) FROM outbox WHERE body LIKE '%one-based%'");
        Assert.Equal(0, kept); // the note leaves this PC once the server has it

        var sent = stub.Posts[0];
        Assert.Equal("/v1/question-flags", sent.Path);
        Assert.Equal("Bearer a-session", sent.Authorization);
    });

    /// A 401: signed out, the flag kept, the line says to sign in, and sign-in sends it.
    [Fact]
    public Task SignedOutByTheServer() => OnWindow(async () =>
    {
        var stub = new FlagStub(new FlagStub.Reply(401, """{"error":{"code":"unauthorized","message":"Sign in again."}}"""), Ok);
        using var temp = new TemporaryFolder();
        var app = SignedInApp(stub, temp.Path);
        await FlagAndWait(app);
        Assert.Null(app.Account);
        Assert.True(app.QuestionFlags[0].IsUnsent && app.QuestionFlags[0].Note == "It says one-based.");
        Assert.Equal(new QuestionFlagState.Unsent(new QuestionFlagState.WaitingType.SignedOut()), app.FlagState(Subject));
        Assert.Single(stub.Posts); // signed out, there is nothing to send with

        app.Account = new CommunityClient.Account("a-new-session", "someone", "2016-09-13", true);
        await app.FlushFlags();
        Assert.IsType<QuestionFlagState.Open>(app.FlagState(Subject));
        Assert.Equal("Bearer a-new-session", stub.Posts[^1].Authorization);
    });

    /// A 429: kept, and nothing more goes until Retry-After has passed.
    [Fact]
    public Task ToldToWait() => OnWindow(async () =>
    {
        var stub = new FlagStub(new FlagStub.Reply(429, """{"error":{"code":"rate_limited","message":"Later."}}""", new() { ["Retry-After"] = "3600" }), Ok);
        using var temp = new TemporaryFolder();
        var app = SignedInApp(stub, temp.Path);
        await FlagAndWait(app);
        Assert.True(app.QuestionFlags[0].IsUnsent);
        Assert.NotNull(app.Account); // a 429 says nothing about the session
        var tries = stub.Posts.Count;
        await app.FlushFlags();
        app.SendFlags();
        await Wait.Quiet(100);
        Assert.Equal(tries, stub.Posts.Count); // still waiting

        app.FlagSendingState.WaitUntil = DateTimeOffset.UtcNow.AddSeconds(-1);
        await app.FlushFlags();
        Assert.IsType<QuestionFlagState.Open>(app.FlagState(Subject));
    });

    /// A 5xx: kept with its note, the line says it sends when it can, and the one loop is running.
    [Fact]
    public Task ServerDown() => OnWindow(async () =>
    {
        var stub = new FlagStub(new FlagStub.Reply(503, "<html>Bad gateway</html>"));
        using var temp = new TemporaryFolder();
        var app = SignedInApp(stub, temp.Path);
        await FlagAndWait(app);
        Assert.Equal(new QuestionFlagState.Unsent(new QuestionFlagState.WaitingType.Unreachable()), app.FlagState(Subject));
        Assert.Equal("It says one-based.", app.QuestionFlags[0].Note);
        Assert.NotNull(app.FlagSendingState.Loop);
        var loop = app.FlagSendingState.Loop;
        await app.FlushFlags();
        Assert.Same(loop, app.FlagSendingState.Loop); // one loop, however many flushes
        app.FlagSendingState.CancelLoop();
    });

    /// Nothing unsent, no loop.
    [Fact]
    public Task NoLoopWithNothingUnsent() => OnWindow(async () =>
    {
        var stub = new FlagStub(Ok);
        using var temp = new TemporaryFolder();
        var app = SignedInApp(stub, temp.Path);
        await FlagAndWait(app);
        Assert.IsType<QuestionFlagState.Open>(app.FlagState(Subject));
        Assert.Null(app.FlagSendingState.Loop);
    });

    /// A refusal: the server's sentence, the note kept, Discard takes it away.
    [Fact]
    public Task Refused() => OnWindow(async () =>
    {
        var stub = new FlagStub(new FlagStub.Reply(400, """{"error":{"code":"bad_request","message":"Not that one."}}"""));
        using var temp = new TemporaryFolder();
        var app = SignedInApp(stub, temp.Path);
        await FlagAndWait(app);
        var refused = Assert.IsType<QuestionFlagState.Refused>(app.FlagState(Subject));
        Assert.Equal("Not that one.", refused.Sentence);
        var id = refused.ClientID;
        Assert.Equal("It says one-based.", app.QuestionFlags[0].Note);
        var tries = stub.Posts.Count;
        await app.FlushFlags();
        Assert.Equal(tries, stub.Posts.Count); // a refused flag isn't sent again by itself

        // Changed and sent again: the same flag.
        app.Flag(Subject, QuestionFlagKind.Other, "Other words.", id, inRoom: true);
        await Wait.Eventually(() => stub.Posts.Count > tries);
        app.DiscardFlag(id);
        Assert.IsType<QuestionFlagState.None>(app.FlagState(Subject));
    });

    /// A young account: nothing is sent, and the page says from when.
    [Fact]
    public Task TooNewToSend() => OnWindow(async () =>
    {
        var stub = new FlagStub(Ok);
        using var temp = new TemporaryFolder();
        var since = DateTimeOffset.UtcNow.AddDays(-3).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        var app = SignedInApp(stub, temp.Path, canPost: false, since: since);
        await FlagAndWait(app);
        Assert.Empty(stub.Posts);
        var unsent = Assert.IsType<QuestionFlagState.Unsent>(app.FlagState(Subject));
        Assert.IsType<QuestionFlagState.WaitingType.AccountTooNew>(unsent.Waiting);
    });

    /// Two flushes asked for at once are one flush, and each flag goes once.
    [Fact]
    public Task OneFlushAtATime() => OnWindow(async () =>
    {
        var stub = new FlagStub(Ok);
        using var temp = new TemporaryFolder();
        var app = SignedInApp(stub, temp.Path);
        app.QuestionFlags = [new LocalQuestionFlag(null, "a", "other", note: "One."), new LocalQuestionFlag(null, "b", "other", note: "Two.")];
        var first = app.FlushFlags();
        var second = app.FlushFlags();
        await Task.WhenAll(first, second);
        Assert.Equal(2, stub.Posts.Count);
        Assert.All(app.QuestionFlags, f => Assert.Equal(LocalQuestionFlag.Open, f.Status));
    });

    // A flag changing as it goes

    /// An open sheet keeps its flag out of a flush, and closing it sends the flag as it then is.
    [Fact]
    public Task ASheetHoldsItsFlag() => OnWindow(async () =>
    {
        var stub = new FlagStub(Ok);
        using var temp = new TemporaryFolder();
        var app = SignedInApp(stub, temp.Path);
        app.ChangeFlags(flags => flags.Save(Subject.Id, QuestionFlagKind.Statement, "first words", null));
        var id = app.QuestionFlags[0].ClientID;

        // The sheet reopens it, then the person switches apps to copy the input and comes back.
        app.HoldFlag(id);
        app.SendFlags();
        await app.FlushFlags();
        await Wait.Quiet(100);
        Assert.Empty(stub.Posts); // a flush doesn't send what the person may be changing
        Assert.Equal(QuestionFlagSheetStage.Editing, app.FlagSheetStage(Subject, id));

        // Send: what goes is what they sent, and it goes without waiting for a trigger.
        Assert.True(app.Flag(Subject, QuestionFlagKind.Statement, "first words, and the detail that matters", id, inRoom: true));
        await Wait.Eventually(() => app.FlagState(Subject) is QuestionFlagState.Open);
        Assert.Equal(["first words, and the detail that matters"], stub.Notes);
        app.FlagSendingState.CancelLoop();
    });

    /// Cancel on an open sheet lets the flag go, as it was.
    [Fact]
    public Task CancellingReleasesTheFlag() => OnWindow(async () =>
    {
        var stub = new FlagStub(Ok);
        using var temp = new TemporaryFolder();
        var app = SignedInApp(stub, temp.Path);
        app.ChangeFlags(flags => flags.Save(Subject.Id, QuestionFlagKind.Statement, "first words", null));
        var id = app.QuestionFlags[0].ClientID;
        app.HoldFlag(id);
        await app.FlushFlags();
        Assert.Empty(stub.Posts);
        app.ReleaseFlag(id);
        await Wait.Eventually(() => app.FlagState(Subject) is QuestionFlagState.Open);
        Assert.Equal(["first words"], stub.Notes);
        app.ReleaseFlag(id);
        Assert.Single(stub.Posts); // a second close does nothing
    });

    /// A flag on its way can't change: the sheet waits for the reply, and a 200 closes the question to it.
    [Fact]
    public Task NothingChangesDuringAHeldReply() => OnWindow(async () =>
    {
        var gate = new Gate();
        var stub = new FlagStub(new FlagStub.Reply(200, """{"ok":true}""", Hold: gate));
        using var temp = new TemporaryFolder();
        var app = SignedInApp(stub, temp.Path);
        Assert.True(app.Flag(Subject, QuestionFlagKind.Statement, "first words", inRoom: true));
        await Wait.Eventually(() => stub.Posts.Count == 1 && app.FlagOnTheWire is not null);
        var id = app.QuestionFlags[0].ClientID;

        // "Not sent" reopens it while the request is out.
        Assert.Equal(QuestionFlagSheetStage.Sending, app.FlagSheetStage(Subject, id));
        Assert.False(app.Flag(Subject, QuestionFlagKind.Statement, "first words, and the detail that matters", id, inRoom: true)); // stored nothing
        Assert.Equal("first words", app.QuestionFlags[0].Note);

        gate.Open();
        await Wait.Eventually(() => app.FlagState(Subject) is QuestionFlagState.Open);
        Assert.Null(app.FlagOnTheWire);
        Assert.Equal(["first words"], stub.Notes); // one request, with the words it set out with

        // The sheet stays up and says so. A late Send can't turn it back into a flag that looks unsent.
        Assert.Equal(QuestionFlagSheetStage.AlreadyThere, app.FlagSheetStage(Subject, id));
        Assert.False(app.Flag(Subject, QuestionFlagKind.Statement, "the detail that matters", id, inRoom: true));
        Assert.Equal("Flagged", app.FlagState(Subject).ButtonTitle);
        await Wait.Quiet(100);
        Assert.Single(stub.Posts);
    });

    /// A failed reply opens the flag up again, and what's changed then goes under the same id.
    [Fact]
    public Task AFailedReplyLetsItChange() => OnWindow(async () =>
    {
        var gate = new Gate();
        var stub = new FlagStub(new FlagStub.Reply(503, "", Hold: gate), Ok);
        using var temp = new TemporaryFolder();
        var app = SignedInApp(stub, temp.Path);
        app.Flag(Subject, QuestionFlagKind.Statement, "first words", inRoom: true);
        await Wait.Eventually(() => app.FlagOnTheWire is not null);
        var id = app.QuestionFlags[0].ClientID;
        app.HoldFlag(id);
        Assert.Equal(QuestionFlagSheetStage.Sending, app.FlagSheetStage(Subject, id));
        gate.Open();
        await Wait.Eventually(() => app.FlagOnTheWire is null && !app.IsSendingFlags);
        Assert.Single(stub.Posts); // held by the sheet, so nothing goes round again yet
        Assert.Equal(QuestionFlagSheetStage.Editing, app.FlagSheetStage(Subject, id));

        Assert.True(app.Flag(Subject, QuestionFlagKind.Statement, "first words, and more", id, inRoom: true));
        await Wait.Eventually(() => app.FlagState(Subject) is QuestionFlagState.Open);
        Assert.Equal(["first words", "first words, and more"], stub.Notes);
        Assert.All(stub.ClientIDs, c => Assert.Equal(id, c));
        app.FlagSendingState.CancelLoop();
    });

    /// Words changed after a flag went can only be discarded: Send is gone and nothing goes out again.
    [Fact]
    public Task WordsChangedAfterItWentCantBeSent() => OnWindow(async () =>
    {
        var gate = new Gate();
        var stub = new FlagStub(new FlagStub.Reply(200, """{"ok":true}""", Hold: gate));
        using var temp = new TemporaryFolder();
        var app = SignedInApp(stub, temp.Path);
        Assert.True(app.Flag(Subject, QuestionFlagKind.Statement, "first words", inRoom: true));
        await Wait.Eventually(() => stub.Posts.Count == 1 && app.FlagOnTheWire is not null);
        var id = app.QuestionFlags[0].ClientID;
        // The sheet can't do this. The gap before it holds the flag is what's left.
        app.ChangeFlags(flags => flags.Save(Subject.Id, QuestionFlagKind.Statement, "first words, and the detail", null, id));
        gate.Open();
        await Wait.Eventually(() => app.FlagOnTheWire is null && !app.IsSendingFlags);
        Assert.True(app.QuestionFlags[0].ChangedAfterItWent);

        Assert.Equal(QuestionFlagSheetStage.KeptHere, app.FlagSheetStage(Subject, id));
        Assert.False(app.Flag(Subject, QuestionFlagKind.Statement, "first words, and the detail", id, inRoom: true)); // stored nothing
        Assert.Equal("first words, and the detail", app.QuestionFlags[0].Note);
        await Wait.Quiet(100);
        Assert.Single(stub.Posts); // the server has it, and another 200 would delete the words

        app.DiscardFlag(id);
        Assert.Empty(app.QuestionFlags);
    });

    /// A flag another computer sent, arriving behind a new flag's sheet, stops Send: it would add nothing.
    [Fact]
    public Task AnotherMacsFlagArrivesBehindTheSheet() => OnWindow(async () =>
    {
        var stub = new FlagStub(Ok);
        using var temp = new TemporaryFolder();
        var app = SignedInApp(stub, temp.Path);
        Assert.Equal(QuestionFlagSheetStage.Editing, app.FlagSheetStage(Subject, null));
        app.ChangeFlags(flags => flags.Merge([new CommunityClient.FlagState("11111111-1111-4111-8111-111111111111", Subject.Id, "open", Now)]));
        Assert.Equal(QuestionFlagSheetStage.AlreadyThere, app.FlagSheetStage(Subject, null));
        Assert.False(app.Flag(Subject, QuestionFlagKind.Statement, "my words", inRoom: true));
        Assert.Single(app.QuestionFlags);
        await Wait.Quiet(100);
        Assert.Empty(stub.Posts);
    });

    /// Retry-After that isn't whole seconds is no value: the flag is kept and nothing traps.
    [Theory]
    [InlineData("inf")]
    [InlineData("-inf")]
    [InlineData("nan")]
    [InlineData("1e30")]
    [InlineData("-5")]
    [InlineData("3.5")]
    [InlineData("soon")]
    public Task StrangeRetryAfter(string header) => OnWindow(async () =>
    {
        var stub = new FlagStub(new FlagStub.Reply(429, """{"error":{"code":"rate_limited","message":"Later."}}""", new() { ["Retry-After"] = header }));
        using var temp = new TemporaryFolder();
        var app = SignedInApp(stub, temp.Path);
        await FlagAndWait(app);
        Assert.True(app.QuestionFlags[0].IsUnsent && app.QuestionFlags[0].Note == "It says one-based.");
        Assert.Null(app.FlagSendingState.WaitUntil);
        app.FlagSendingState.CancelLoop();
    });

    /// A huge Retry-After waits as long as the longest the app allows, not longer.
    [Fact]
    public Task HugeRetryAfter() => OnWindow(async () =>
    {
        var stub = new FlagStub(new FlagStub.Reply(429, """{"error":{"code":"rate_limited","message":"Later."}}""", new() { ["Retry-After"] = "99999999" }));
        using var temp = new TemporaryFolder();
        var app = SignedInApp(stub, temp.Path);
        await FlagAndWait(app);
        var wait = (app.FlagSendingState.WaitUntil!.Value - DateTimeOffset.UtcNow).TotalSeconds;
        Assert.True(wait > 0 && wait <= FlagOutcome.LongestWait);
        app.FlagSendingState.CancelLoop();
    });

    /// Now, as the contract writes a time.
    private static string Now => DateTimeOffset.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
}
