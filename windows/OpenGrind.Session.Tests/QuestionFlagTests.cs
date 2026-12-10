using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;
using OpenGrind.Core;

namespace OpenGrind.Session.Tests;

file static class Flags
{
    public const double Day = 86_400;
    public static readonly DateTimeOffset Now = DateTimeOffset.FromUnixTimeSeconds(1_800_000_000);

    public static LocalQuestionFlag Flag(
        string? id = null, string question = "two-sum", string? note = "It says one-based.", string status = LocalQuestionFlag.Unsent,
        DateTimeOffset? at = null, DateTimeOffset? updatedAt = null) =>
        new(id ?? Guid.NewGuid().ToString().ToLowerInvariant(), question, "statement", note: note, status: status, at: at ?? Now, updatedAt: updatedAt);

    public static byte[] Data(string text) => Encoding.UTF8.GetBytes(text);

    /// The Worker's two error shapes: `/api/` keeps the first, `/v1/` uses the second.
    public static readonly byte[] OldError = Data("""{"error":"Sign in again."}""");
    public static readonly byte[] NewError = Data("""{"error":{"code":"bad_request","message":"That kind isn't one we know."}}""");
    public static readonly byte[] Page = Data("<html><body>Please log in to the Wi-Fi</body></html>");

    public static DateTimeOffset Utc(int year, int month, int day, int hour = 0) => new(year, month, day, hour, 0, 0, TimeSpan.Zero);
}

/// Reading a reply to a flag
public class FlagOutcomeTests
{
    private static FlagOutcome Read(int status, byte[] body, string? retryAfter = null) => FlagOutcome.Classify(status, body, retryAfter);

    [Fact]
    public void ATwoHundredFromTheWorkerIsSent()
    {
        Assert.Equal<FlagOutcome>(new FlagOutcome.Sent(), Read(200, Flags.Data("""{"ok":true}""")));
    }

    /// A page that answers 200 isn't the Worker: a captive portal must not cost a note
    [Fact]
    public void ATwoHundredThatIsNotTheWorkersIsNotSent()
    {
        Assert.Equal<FlagOutcome>(new FlagOutcome.TryLater(), Read(200, Flags.Page));
        Assert.Equal<FlagOutcome>(new FlagOutcome.TryLater(), Read(200, Flags.Data("")));
        Assert.Equal<FlagOutcome>(new FlagOutcome.TryLater(), Read(200, Flags.Data("""{"status":"login"}""")));
    }

    [Fact]
    public void ServerErrorsAreKept()
    {
        foreach (var status in new[] { 500, 502, 503, 522 })
        {
            Assert.Equal<FlagOutcome>(new FlagOutcome.TryLater(), Read(status, Flags.NewError));
            Assert.Equal<FlagOutcome>(new FlagOutcome.TryLater(), Read(status, Flags.Page));
        }
    }

    /// This route never answers 404 itself, so a 404 means a rollback or a wrong host
    [Fact]
    public void AFourOFourIsKept()
    {
        Assert.Equal<FlagOutcome>(new FlagOutcome.TryLater(), Read(404, Flags.NewError));
        Assert.Equal<FlagOutcome>(new FlagOutcome.TryLater(), Read(404, Flags.Page));
    }

    [Fact]
    public void AFourTwentyNineWaitsForRetryAfter()
    {
        Assert.Equal<FlagOutcome>(new FlagOutcome.Wait(3600), Read(429, Flags.NewError, "3600"));
        Assert.Equal<FlagOutcome>(new FlagOutcome.Wait(86_400), Read(429, Flags.NewError, " 86400 "));
        Assert.Equal<FlagOutcome>(new FlagOutcome.Wait(null), Read(429, Flags.NewError)); // no header
        Assert.Equal<FlagOutcome>(new FlagOutcome.Wait(null), Read(429, Flags.NewError, "Wed, 21 Oct 2026 07:28:00 GMT")); // the Worker only sends seconds
        Assert.Equal<FlagOutcome>(new FlagOutcome.Wait(60), Read(429, Flags.Page, "60")); // whoever said it, it costs nothing to wait
        Assert.Equal<FlagOutcome>(new FlagOutcome.Wait(0), Read(429, Flags.NewError, "0"));
    }

    /// Retry-After that isn't whole seconds says nothing: these used to reach a conversion that traps
    [Theory]
    [InlineData("inf")]
    [InlineData("-inf")]
    [InlineData("infinity")]
    [InlineData("nan")]
    [InlineData("NaN")]
    [InlineData("1e30")]
    [InlineData("1e3")]
    [InlineData("3.5")]
    [InlineData("-5")]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("soon")]
    [InlineData("99999999999999999999999")]
    public void RetryAfterThatSaysNothing(string header)
    {
        Assert.Equal<FlagOutcome>(new FlagOutcome.Wait(null), Read(429, Flags.NewError, header));
    }

    [Fact]
    public void RetryAfterHasACeiling()
    {
        Assert.Equal<FlagOutcome>(new FlagOutcome.Wait(FlagOutcome.LongestWait), Read(429, Flags.NewError, "99999999"));
        Assert.Equal<FlagOutcome>(new FlagOutcome.Wait(90_000), Read(429, Flags.NewError, "90000")); // the Worker's own longest is left alone
    }

    [Fact]
    public void AFourOhOneSignsOutOnlyWhenTheWorkerSaidIt()
    {
        Assert.Equal<FlagOutcome>(new FlagOutcome.SignIn(), Read(401, Flags.NewError));
        Assert.Equal<FlagOutcome>(new FlagOutcome.SignIn(), Read(401, Flags.OldError));
        Assert.Equal<FlagOutcome>(new FlagOutcome.TryLater(), Read(401, Flags.Page)); // a proxy's login page says nothing about our session
    }

    [Fact]
    public void AFourTwentySixAsksForAnUpdate()
    {
        Assert.Equal<FlagOutcome>(new FlagOutcome.UpdateRequired(), Read(426, Flags.NewError));
        Assert.Equal<FlagOutcome>(new FlagOutcome.UpdateRequired(), Read(426, Flags.Page));
    }

    /// A 400 or 403 with the error object is refused, in the server's words; without it, kept
    [Fact]
    public void Refusals()
    {
        Assert.Equal<FlagOutcome>(new FlagOutcome.Refused("That kind isn't one we know."), Read(400, Flags.NewError));
        Assert.Equal<FlagOutcome>(new FlagOutcome.Refused("That kind isn't one we know."), Read(403, Flags.NewError));
        Assert.Equal<FlagOutcome>(new FlagOutcome.Refused("Sign in again."), Read(403, Flags.OldError));
        Assert.Equal<FlagOutcome>(new FlagOutcome.TryLater(), Read(403, Flags.Page)); // a non-JSON 403 is someone else's
        Assert.Equal<FlagOutcome>(new FlagOutcome.TryLater(), Read(403, Flags.Data("{}")));
        Assert.Equal<FlagOutcome>(new FlagOutcome.TryLater(), Read(403, Flags.Data("""{"error":""}""")));
        Assert.Equal<FlagOutcome>(new FlagOutcome.TryLater(), Read(400, Flags.Page));
        Assert.Equal<FlagOutcome>(new FlagOutcome.Refused("That kind isn't one we know."), Read(413, Flags.NewError)); // the contract: any other 4xx with the object
    }

    [Fact]
    public void OnlyAnAnswerAboutEverythingStopsAFlush()
    {
        foreach (var outcome in new FlagOutcome[] { new FlagOutcome.Wait(null), new FlagOutcome.SignIn(), new FlagOutcome.UpdateRequired() }) Assert.True(outcome.StopsFlush);
        foreach (var outcome in new FlagOutcome[] { new FlagOutcome.Sent(), new FlagOutcome.TryLater(), new FlagOutcome.Refused("No.") }) Assert.False(outcome.StopsFlush);
    }
}

/// The flag outbox
public class QuestionFlagOutboxTests
{
    /// Three flags, oldest first, and a flush that answers each by id.
    private static async Task<(List<string> Tried, FlagOutcome? Stopped, List<LocalQuestionFlag> Flags)> Flush(
        Dictionary<string, FlagOutcome> answers, bool canPost = true)
    {
        var flags = new List<LocalQuestionFlag> { Flags.Flag("c", at: Flags.Now), Flags.Flag("a", at: Flags.Now.AddSeconds(-2)), Flags.Flag("b", at: Flags.Now.AddSeconds(-1)) };
        var tried = new List<string>();
        var stopped = await QuestionFlagOutbox.Flush(
            canPost, () => flags,
            flag => { tried.Add(flag.ClientID); return Task.FromResult(answers.GetValueOrDefault(flag.ClientID) ?? new FlagOutcome.Sent()); },
            (flag, outcome) => flags.Apply(outcome, flag, Flags.Now));
        return (tried, stopped, flags);
    }

    [Fact]
    public async Task OldestFirst()
    {
        var run = await Flush([]);
        Assert.Equal(["a", "b", "c"], run.Tried);
        Assert.Null(run.Stopped);
    }

    [Fact]
    public async Task StopsOnAFourOhOne()
    {
        var run = await Flush(new() { ["a"] = new FlagOutcome.SignIn() });
        Assert.Equal(["a"], run.Tried);
        Assert.Equal<FlagOutcome?>(new FlagOutcome.SignIn(), run.Stopped);
        Assert.All(run.Flags, flag => Assert.True(flag.IsUnsent)); // everything is kept to send after sign-in
    }

    [Fact]
    public async Task StopsOnAFourTwentyNine()
    {
        var run = await Flush(new() { ["b"] = new FlagOutcome.Wait(3600) });
        Assert.Equal(["a", "b"], run.Tried);
        Assert.Equal<FlagOutcome?>(new FlagOutcome.Wait(3600), run.Stopped);
    }

    [Fact]
    public async Task StopsOnAFourTwentySix()
    {
        var run = await Flush(new() { ["a"] = new FlagOutcome.UpdateRequired() });
        Assert.Equal(["a"], run.Tried);
        Assert.Equal<FlagOutcome?>(new FlagOutcome.UpdateRequired(), run.Stopped);
    }

    [Fact]
    public async Task MovesPastAServerError()
    {
        var run = await Flush(new() { ["a"] = new FlagOutcome.TryLater() });
        Assert.Equal(["a", "b", "c"], run.Tried);
        Assert.Null(run.Stopped);
        Assert.True(run.Flags.First(f => f.ClientID == "a").IsUnsent);
        Assert.Equal(LocalQuestionFlag.Open, run.Flags.First(f => f.ClientID == "b").Status);
    }

    [Fact]
    public async Task MovesPastARefusal()
    {
        var run = await Flush(new() { ["a"] = new FlagOutcome.Refused("No.") });
        Assert.Equal(["a", "b", "c"], run.Tried);
        var refused = run.Flags.First(f => f.ClientID == "a");
        Assert.True(refused.IsRefused);
        Assert.Equal("No.", refused.Reason);
    }

    /// While the account can't post, nothing goes and nothing changes: a young account's flag is never refused
    [Fact]
    public async Task SkipsEverythingWhileItCantPost()
    {
        var run = await Flush([], canPost: false);
        Assert.Empty(run.Tried);
        Assert.All(run.Flags, flag => Assert.True(flag.IsUnsent));
    }

    [Fact]
    public async Task ARefusedFlagIsntSentAgainByItself()
    {
        var flags = new List<LocalQuestionFlag> { Flags.Flag("r", status: LocalQuestionFlag.Refused), Flags.Flag("o", status: LocalQuestionFlag.Open) };
        var tried = 0;
        await QuestionFlagOutbox.Flush(true, () => flags, _ => { tried++; return Task.FromResult<FlagOutcome>(new FlagOutcome.Sent()); }, (flag, outcome) => flags.Apply(outcome, flag));
        Assert.Equal(0, tried);
    }

    /// A flag discarded during a flush isn't sent, and one written during it is
    [Fact]
    public async Task ReadsTheRecordsBeforeEachSend()
    {
        var flags = new List<LocalQuestionFlag> { Flags.Flag("a", at: Flags.Now.AddSeconds(-2)), Flags.Flag("b", at: Flags.Now.AddSeconds(-1)) };
        var tried = new List<string>();
        await QuestionFlagOutbox.Flush(
            true, () => flags,
            flag =>
            {
                tried.Add(flag.ClientID);
                flags.RemoveAll(f => f.ClientID == "b");
                if (flags.Count == 1) flags.Add(Flags.Flag("c"));
                return Task.FromResult<FlagOutcome>(new FlagOutcome.TryLater());
            },
            (_, _) => { });
        Assert.Equal(["a", "c"], tried);
    }

    /// A note leaves this PC on a 200 and on nothing else
    [Fact]
    public void TheNoteIsGoneAfterASendAndKeptAfterEveryOtherAnswer()
    {
        var sent = new List<LocalQuestionFlag> { Flags.Flag("x") };
        sent.Apply(new FlagOutcome.Sent(), sent[0], Flags.Now.AddSeconds(5));
        Assert.Null(sent[0].Note);
        Assert.Equal(LocalQuestionFlag.Open, sent[0].Status);
        Assert.Equal(Flags.Now.AddSeconds(5), sent[0].UpdatedAt);

        foreach (var outcome in new FlagOutcome[]
                 {
                     new FlagOutcome.TryLater(), new FlagOutcome.Wait(60), new FlagOutcome.Wait(null), new FlagOutcome.SignIn(), new FlagOutcome.UpdateRequired(),
                     new FlagOutcome.Refused("No."),
                 })
        {
            var flags = new List<LocalQuestionFlag> { Flags.Flag("x") };
            flags.Apply(outcome, flags[0]);
            Assert.Equal("It says one-based.", flags[0].Note);
        }
    }

    [Fact]
    public void AReplyForAFlagDiscardedMeanwhileChangesNothing()
    {
        var flags = new List<LocalQuestionFlag> { Flags.Flag("x") };
        flags.Apply(new FlagOutcome.Sent(), Flags.Flag("gone"));
        Assert.Equal([Flags.Flag("x")], flags);
    }

    /// A 200 for words that have changed since: the server has the first ones, so the new ones stay, and the line says so
    [Fact]
    public void AReplyToOlderWordsKeepsTheNewOnes()
    {
        var flags = new List<LocalQuestionFlag> { Flags.Flag("x", note: "first words") };
        var wentOut = flags[0];
        flags.Save("two-sum", QuestionFlagKind.Statement, "first words, and the detail", null, replacing: "x", now: Flags.Now);
        flags.Apply(new FlagOutcome.Sent(), wentOut, Flags.Now.AddSeconds(5));
        Assert.Equal("first words, and the detail", flags[0].Note);
        Assert.True(flags[0].IsRefused); // not unsent: sending it again would answer 200, store nothing and delete it
        Assert.Equal(Flags.Now.AddSeconds(5), flags[0].UpdatedAt);
        var refused = Assert.IsType<QuestionFlagState.Refused>(flags.State("two-sum", null, Flags.Now)); // expected the page to say so
        Assert.Equal("x", refused.ClientID);
        Assert.Contains("as first sent", refused.Sentence);
        Assert.Equal("Not sent", flags.State("two-sum", null, Flags.Now).ButtonTitle);
    }

    /// Send on words changed too late changes nothing: going again would answer 200 and delete them
    [Fact]
    public void WordsChangedTooLateCantGoAgain()
    {
        var flags = new List<LocalQuestionFlag> { Flags.Flag("x", note: "first words") };
        var wentOut = flags[0];
        flags.Save("two-sum", QuestionFlagKind.Statement, "first words, and the detail", null, replacing: "x", now: Flags.Now);
        flags.Apply(new FlagOutcome.Sent(), wentOut, Flags.Now.AddSeconds(5));
        Assert.True(flags[0].ChangedAfterItWent);
        var before = flags.ToList();
        Assert.Equal("x", flags.Save("two-sum", QuestionFlagKind.Statement, "another go", null, replacing: "x", now: Flags.Now.AddSeconds(9)));
        Assert.Equal(before, flags);
        Assert.False(flags.HasUnsent);
    }

    /// A kind or a test changed since counts as changed too
    [Fact]
    public void AReplyToAnOlderKindOrTest()
    {
        var kind = new List<LocalQuestionFlag> { Flags.Flag("x") };
        var kindWent = kind[0];
        kind[0] = kind[0] with { Kind = "other" };
        kind.Apply(new FlagOutcome.Sent(), kindWent);
        Assert.True(kind[0].IsRefused);
        Assert.Equal("It says one-based.", kind[0].Note);

        var test = new List<LocalQuestionFlag> { Flags.Flag("x") };
        var testWent = test[0];
        test[0] = test[0] with { TestID = "t1" };
        test.Apply(new FlagOutcome.Sent(), testWent);
        Assert.True(test[0].IsRefused);
        Assert.Equal("It says one-based.", test[0].Note);
    }

    /// Changing a flag the server has makes a new one: the old id would add nothing there
    [Fact]
    public void AFlagTheServerHasDoesntChange()
    {
        var flags = new List<LocalQuestionFlag> { Flags.Flag("x", note: null, status: LocalQuestionFlag.Open) };
        var id = flags.Save("two-sum", QuestionFlagKind.Statement, "Later words.", null, replacing: "x", now: Flags.Now);
        Assert.NotEqual("x", id);
        Assert.Equal(2, flags.Count);
        Assert.Equal(LocalQuestionFlag.Open, flags[0].Status); // still what the server knows
        Assert.Null(flags[0].Note);
        Assert.True(flags[1].IsUnsent);
        Assert.Equal("Later words.", flags[1].Note);
    }

    [Fact]
    public void AFlagUnsentAfterNinetyDaysIsDroppedQuietly()
    {
        var flags = new List<LocalQuestionFlag>
        {
            Flags.Flag("old", at: Flags.Now.AddSeconds(-91 * Flags.Day)), Flags.Flag("recent", at: Flags.Now.AddSeconds(-89 * Flags.Day)),
            Flags.Flag("refused", status: LocalQuestionFlag.Refused, at: Flags.Now.AddSeconds(-200 * Flags.Day)),
            Flags.Flag("sent", note: null, status: LocalQuestionFlag.Open, at: Flags.Now.AddSeconds(-91 * Flags.Day)),
        };
        flags.DropExpired(Flags.Now);
        Assert.Equal(["recent", "refused", "sent"], flags.Select(f => f.ClientID)); // only unsent: what was refused waits for Discard
    }
}

/// What /me says about flags
public class QuestionFlagMergeTests
{
    private static CommunityClient.FlagState Listed(string id, string question = "two-sum", string status = "open", string updated = "2027-01-15 08:00:00") =>
        new(id, question, status, updated);

    /// Flags missing means the server didn't say, not that there are none
    [Fact]
    public void NilSkipsTheMerge()
    {
        List<LocalQuestionFlag> before = [Flags.Flag("sent", note: null, status: LocalQuestionFlag.Open, at: Flags.Now.AddSeconds(-40 * Flags.Day))];
        var flags = before.ToList();
        flags.Merge(null, Flags.Now);
        Assert.Equal(before, flags);
    }

    [Fact]
    public void ListedAndKnownTheServerWins()
    {
        var flags = new List<LocalQuestionFlag> { Flags.Flag("x", note: null, status: LocalQuestionFlag.Open, at: Flags.Now.AddSeconds(-3 * Flags.Day)) };
        flags.Merge([Listed("x", status: "fixed", updated: "2027-01-15 08:00:00")], Flags.Now);
        Assert.Single(flags);
        Assert.Equal("fixed", flags[0].Status);
        Assert.Equal(Flags.Utc(2027, 1, 15, 8), flags[0].UpdatedAt); // UTC, as the contract says
    }

    /// A second PC learns of a flag this way, with no note
    [Fact]
    public void ListedAndUnknownIsAdded()
    {
        var flags = new List<LocalQuestionFlag>();
        flags.Merge([Listed("from-the-other-mac", question: "lru-cache", status: "declined")], Flags.Now);
        Assert.Single(flags);
        Assert.Equal("from-the-other-mac", flags[0].ClientID);
        Assert.Equal("lru-cache", flags[0].QuestionID);
        Assert.Equal("declined", flags[0].Status);
        Assert.Null(flags[0].Note);
    }

    [Fact]
    public void SentNotListedAndOverADayOldIsRemoved()
    {
        var flags = new List<LocalQuestionFlag>
        {
            Flags.Flag("x", note: null, status: LocalQuestionFlag.Open, at: Flags.Now.AddSeconds(-3 * Flags.Day), updatedAt: Flags.Now.AddSeconds(-Flags.Day - 1)),
        };
        flags.Merge([], Flags.Now);
        Assert.Empty(flags);
    }

    /// Under a day old it stays: the reply may have been built before the insert
    [Fact]
    public void SentNotListedAndRecentStays()
    {
        var flags = new List<LocalQuestionFlag>
        {
            Flags.Flag("x", note: null, status: LocalQuestionFlag.Open, at: Flags.Now.AddSeconds(-3 * Flags.Day), updatedAt: Flags.Now.AddSeconds(-Flags.Day + 1)),
        };
        flags.Merge([], Flags.Now);
        Assert.Single(flags);
    }

    [Fact]
    public void UnsentAndRefusedAreNeverTouched()
    {
        List<LocalQuestionFlag> before =
        [
            Flags.Flag("u", at: Flags.Now.AddSeconds(-80 * Flags.Day)), Flags.Flag("r", status: LocalQuestionFlag.Refused, at: Flags.Now.AddSeconds(-80 * Flags.Day)),
        ];
        var flags = before.ToList();
        flags.Merge([], Flags.Now);
        Assert.Equal(before, flags); // not listed
        flags.Merge([Listed("u", status: "fixed"), Listed("r", status: "fixed")], Flags.Now);
        Assert.Equal(before, flags); // listed too: a lost reply's flag sends again and adds nothing
    }

    /// An unknown status counts as open
    [Fact]
    public void AnUnknownStatusCountsAsOpen()
    {
        var flags = new List<LocalQuestionFlag>();
        flags.Merge([Listed("x", status: "waiting-for-someone")], Flags.Now);
        Assert.Equal("waiting-for-someone", flags[0].Status); // kept as it came
        Assert.Equal<QuestionFlagState>(new QuestionFlagState.Open(), flags.State("two-sum", null, Flags.Now));
    }

    [Fact]
    public void AnUpdateTimeThatCantBeReadStillTakesTheStatus()
    {
        var flags = new List<LocalQuestionFlag> { Flags.Flag("x", note: null, status: LocalQuestionFlag.Open, updatedAt: Flags.Now) };
        flags.Merge([Listed("x", status: "fixed", updated: "soon")], Flags.Now);
        Assert.Equal("fixed", flags[0].Status);
        Assert.Equal(Flags.Now, flags[0].UpdatedAt);
    }

    /// Account state: flags are optional, and a bad one can't cost whether the account may post
    [Fact]
    public void AccountState()
    {
        static CommunityClient.AccountState State(string flags) =>
            JsonSerializer.Deserialize(Flags.Data($$"""{"since":"2016-09-13","canPost":true,"reason":null{{flags}}}"""), SessionJson.Default.AccountState)!;
        Assert.Null(State("").Flags);
        Assert.Equal([], State(""","flags":[]""").Flags!);
        var one = State(""","flags":[{"client_id":"a","question_id":"two-sum","status":"open","updated_at":"2027-01-15 08:00:00"}]""");
        Assert.Equal([new CommunityClient.FlagState("a", "two-sum", "open", "2027-01-15 08:00:00")], one.Flags!);
        var bad = State(""","flags":[{"client_id":7}]""");
        Assert.Null(bad.Flags);
        Assert.True(bad.CanPost);
    }
}

/// flags.json
public class QuestionFlagStoreTests
{
    [Fact]
    public void AMissingFileLoadsEmpty()
    {
        using var folder = new TemporaryDirectory("opengrind-flags");
        Assert.Empty(new QuestionFlagStore(folder.File("flags.json")).Load());
    }

    [Fact]
    public void WhatIsSavedComesBack()
    {
        using var folder = new TemporaryDirectory("opengrind-flags");
        var store = new QuestionFlagStore(folder.File("deep/er/flags.json"));
        List<LocalQuestionFlag> flags = [Flags.Flag("a"), Flags.Flag("b", note: null, status: "fixed", at: Flags.Now.AddSeconds(-Flags.Day), updatedAt: Flags.Now)];
        store.Save(flags);
        Assert.Equal(flags, store.Load());
    }

    [Fact]
    public void OneBadRecordLoadsTheRest()
    {
        using var folder = new TemporaryDirectory("opengrind-flags");
        var file = folder.File("flags.json");
        const string Good = """{"clientID":"good","questionID":"two-sum","kind":"statement","status":"unsent","at":"2027-01-15T08:00:00Z","updatedAt":"2027-01-15T08:00:00Z"}""";
        const string Bad = """{"clientID":42,"status":{"oh":"no"}}""";
        const string Future = """{"clientID":"future","questionID":"two-sum","kind":"hologram","status":"haunted","at":"2027-01-15T08:00:00Z","updatedAt":"2027-01-15T08:00:00Z","extra":1}""";
        File.WriteAllBytes(file, Flags.Data($"[{Bad},{Good},\"text\",{Future}]"));
        var loaded = new QuestionFlagStore(file).Load();
        Assert.Equal(["good", "future"], loaded.Select(f => f.ClientID)); // a kind or a status this version doesn't know is still a record
        Assert.Equal("haunted", loaded[1].Status);
    }

    [Fact]
    public void AFileThatIsntAListLoadsEmpty()
    {
        using var folder = new TemporaryDirectory("opengrind-flags");
        var file = folder.File("flags.json");
        File.WriteAllBytes(file, Flags.Data("not json"));
        Assert.Empty(new QuestionFlagStore(file).Load());
    }

    /// progress.json is its own file, and flags never touch it
    [Fact]
    public void ProgressIsUnchanged()
    {
        using var root = new TemporaryDirectory("opengrind-flags");
        var paths = new OpenGrindPaths(root.Url);
        Assert.Equal("flags.json", Path.GetFileName(paths.FlagsFile));
        Assert.Equal(Path.GetDirectoryName(paths.ProgressFile), Path.GetDirectoryName(paths.FlagsFile));
        // Windows has no progress.json store (the Mac's `LocalProgressStore` reads its old file), so the file is written as it would be and
        // only its bytes are checked.
        File.WriteAllBytes(paths.ProgressFile, Flags.Data("""{"pinnedCompanies":["amazon"]}"""));
        var before = File.ReadAllBytes(paths.ProgressFile);

        var store = new QuestionFlagStore(paths.FlagsFile);
        store.Save([Flags.Flag("a")]);
        File.WriteAllBytes(paths.FlagsFile, Flags.Data("[{broken"));
        _ = store.Load();
        store.Save([Flags.Flag("b")]);

        Assert.Equal(before, File.ReadAllBytes(paths.ProgressFile));
    }
}

/// What a page says about a flag
public class QuestionFlagStateTests
{
    private static readonly CommunityClient.Account Settled = new("s", "l", "2016-09-13", canPost: true);
    private static readonly CommunityClient.Account Young = new("s", "l", "2027-01-10", canPost: false, waitReason: "Too new.");
    private static readonly CommunityClient.Account Banned = new("s", "l", "2016-09-13", canPost: false, waitReason: "This account can't post.");
    private static readonly DateTimeOffset Then = Flags.Utc(2027, 1, 15, 8);

    private static QuestionFlagState State(List<LocalQuestionFlag> flags, CommunityClient.Account? account) => flags.State("two-sum", account, Then);

    private static QuestionFlagState Unsent(QuestionFlagState.WaitingType waiting) => new QuestionFlagState.Unsent(waiting);

    [Fact]
    public void NoFlagNoLine()
    {
        Assert.Equal<QuestionFlagState>(new QuestionFlagState.None(), State([], Settled));
        Assert.Equal<QuestionFlagState>(new QuestionFlagState.None(), State([Flags.Flag(question: "lru-cache")], Settled)); // another question's
        Assert.Equal("Flag", new QuestionFlagState.None().ButtonTitle);
        Assert.Null(new QuestionFlagState.None().Line);
    }

    [Fact]
    public void UnsentSaysWhyByAccount()
    {
        List<LocalQuestionFlag> flags = [Flags.Flag(at: Then)];
        Assert.Equal(Unsent(new QuestionFlagState.WaitingType.SignedOut()), State(flags, null));
        Assert.Equal(Unsent(new QuestionFlagState.WaitingType.Unreachable()), State(flags, Settled));
        Assert.Equal(Unsent(new QuestionFlagState.WaitingType.AccountTooNew(Flags.Utc(2027, 2, 9))), State(flags, Young));
        Assert.Equal(Unsent(new QuestionFlagState.WaitingType.CantPost("This account can't post.")), State(flags, Banned)); // no date to wait for, so none is promised
    }

    /// The words the table gives, without hovering
    [Fact]
    public void TheLines()
    {
        Assert.Equal("Saved on this PC. Sign in to send it.", Unsent(new QuestionFlagState.WaitingType.SignedOut()).Line);
        Assert.Equal("Saved on this PC. It sends when OpenGrind can be reached.", Unsent(new QuestionFlagState.WaitingType.Unreachable()).Line);
        var line = Unsent(new QuestionFlagState.WaitingType.AccountTooNew(Then)).Line;
        Assert.NotNull(line);
        Assert.StartsWith("Saved on this PC. It can send from ", line);
        Assert.Contains("2027", line);
        Assert.Equal("Not that one.", new QuestionFlagState.Refused("Not that one.", "x").Line);
        Assert.Null(new QuestionFlagState.Open().Line);
        Assert.Equal("This question was corrected after you flagged it. If what you saw is still there, flag it again.", new QuestionFlagState.Fixed().Line);
        Assert.Equal("You flagged this. Nothing was changed.", new QuestionFlagState.Declined().Line);
        foreach (var state in new QuestionFlagState[] { Unsent(new QuestionFlagState.WaitingType.SignedOut()), new QuestionFlagState.Refused("No.", "x") })
        {
            Assert.Equal("Not sent", state.ButtonTitle);
            Assert.True(state.IsNotSent);
        }
        Assert.Equal("Flagged", new QuestionFlagState.Open().ButtonTitle);
        Assert.False(new QuestionFlagState.Open().IsNotSent);
        foreach (var state in new QuestionFlagState[] { new QuestionFlagState.Fixed(), new QuestionFlagState.Declined(), new QuestionFlagState.None() })
        {
            Assert.Equal("Flag", state.ButtonTitle); // Flag comes back once a flag closes
        }
    }

    [Fact]
    public void RefusedShowsTheServersSentence()
    {
        List<LocalQuestionFlag> flags = [Flags.Flag("x", status: LocalQuestionFlag.Refused, at: Then) with { Reason = "Not that one." }];
        Assert.Equal<QuestionFlagState>(new QuestionFlagState.Refused("Not that one.", "x"), State(flags, Settled));
    }

    [Fact]
    public void ClosedFlagsSpeakForFourteenDaysThenStop()
    {
        static List<LocalQuestionFlag> Closed(string status, double age) =>
            [Flags.Flag(note: null, status: status, at: Then.AddSeconds(-60 * Flags.Day), updatedAt: Then.AddSeconds(-age))];
        Assert.Equal<QuestionFlagState>(new QuestionFlagState.Fixed(), State(Closed("fixed", 13 * Flags.Day), Settled));
        Assert.Equal<QuestionFlagState>(new QuestionFlagState.Declined(), State(Closed("declined", 13 * Flags.Day), Settled));
        Assert.Equal<QuestionFlagState>(new QuestionFlagState.None(), State(Closed("fixed", 15 * Flags.Day), Settled));
        Assert.Equal<QuestionFlagState>(new QuestionFlagState.None(), State(Closed("declined", 15 * Flags.Day), Settled));
    }

    /// A new flag after a closed one is what the page shows
    [Fact]
    public void ANewFlagWinsOverAClosedOne()
    {
        var old = Flags.Flag(note: null, status: "fixed", at: Then.AddSeconds(-5 * Flags.Day), updatedAt: Then.AddSeconds(-Flags.Day));
        Assert.Equal(Unsent(new QuestionFlagState.WaitingType.Unreachable()), State([old, Flags.Flag(at: Then)], Settled));
        Assert.Equal<QuestionFlagState>(new QuestionFlagState.Open(), State([old, Flags.Flag(note: null, status: "open", at: Then)], Settled));
    }

    /// A hidden room looks only at flags from since it opened
    [Fact]
    public void EarlierFlagsDontCountInAHiddenRoom()
    {
        var opened = Then.AddSeconds(-60);
        List<LocalQuestionFlag> flags = [Flags.Flag(note: null, status: "open", at: Then.AddSeconds(-Flags.Day))];
        Assert.Equal<QuestionFlagState>(new QuestionFlagState.Open(), flags.State("two-sum", Settled, Then));
        Assert.Equal<QuestionFlagState>(new QuestionFlagState.None(), flags.State("two-sum", Settled, Then, since: opened));
        Assert.Null(flags.Waiting("two-sum", since: opened));
        List<LocalQuestionFlag> inThisRoom = [.. flags, Flags.Flag(at: Then)];
        Assert.Equal(Unsent(new QuestionFlagState.WaitingType.Unreachable()), inThisRoom.State("two-sum", Settled, Then, since: opened));
    }

    [Fact]
    public void AFlagNotSentYetIsWhatTheSheetReopens()
    {
        var waiting = Flags.Flag("w", at: Then);
        Assert.Equal(waiting, new List<LocalQuestionFlag> { Flags.Flag(note: null, status: "open", at: Then.AddSeconds(-Flags.Day)), waiting }.Waiting("two-sum"));
        Assert.Null(new List<LocalQuestionFlag> { Flags.Flag(note: null, status: "open") }.Waiting("two-sum"));
    }
}

/// The sheet's rules and words
public class QuestionFlagWordsTests
{
    /// A note is required, unless the kind is test and a failed test is known
    [Fact]
    public void CanSend()
    {
        foreach (var kind in QuestionFlagKind.AllCases)
        {
            Assert.False(QuestionFlagWords.CanSend(kind, "", null));
            Assert.False(QuestionFlagWords.CanSend(kind, " \n\t ", null));
            Assert.True(QuestionFlagWords.CanSend(kind, "Off by one.", null));
        }
        Assert.True(QuestionFlagWords.CanSend(QuestionFlagKind.Test, "", "two-zeros"));
        Assert.False(QuestionFlagWords.CanSend(QuestionFlagKind.Statement, "", "two-zeros"));
        Assert.False(QuestionFlagWords.CanSend(QuestionFlagKind.Solution, "", "two-zeros"));
    }

    /// The limit is 1,000 UTF-16 units after trimming, the unit the server counts
    [Fact]
    public void TheLimit()
    {
        Assert.True(QuestionFlagWords.CanSend(QuestionFlagKind.Other, new string('a', 1000), null));
        Assert.False(QuestionFlagWords.CanSend(QuestionFlagKind.Other, new string('a', 1001), null));
        Assert.True(QuestionFlagWords.CanSend(QuestionFlagKind.Other, "  " + new string('a', 1000) + "\n", null));
        Assert.True(QuestionFlagWords.CanSend(QuestionFlagKind.Other, string.Concat(Enumerable.Repeat("😀", 500)), null)); // two units each
        Assert.False(QuestionFlagWords.CanSend(QuestionFlagKind.Other, string.Concat(Enumerable.Repeat("😀", 501)), null));
    }

    [Fact]
    public void TheCounterAppearsFromEightHundred()
    {
        Assert.Null(QuestionFlagWords.Counter(new string('a', 799)));
        Assert.StartsWith("800 / ", QuestionFlagWords.Counter(new string('a', 800)));
        Assert.True(QuestionFlagWords.IsOverLimit(new string('a', 1001)));
        Assert.False(QuestionFlagWords.IsOverLimit(new string('a', 1000)));
    }

    [Fact]
    public void TheNoteLabel()
    {
        Assert.Equal("What's wrong? One line is enough.", QuestionFlagWords.NoteLabel(QuestionFlagKind.Statement, null));
        Assert.Equal("What's wrong? One line is enough.", QuestionFlagWords.NoteLabel(QuestionFlagKind.Statement, "t1"));
        Assert.Equal("What's wrong? One line is enough.", QuestionFlagWords.NoteLabel(QuestionFlagKind.Test, null));
        Assert.Equal("Optional. We know which test failed.", QuestionFlagWords.NoteLabel(QuestionFlagKind.Test, "t1"));
    }

    [Fact]
    public void TheSmallPrint()
    {
        const string Base = "This sends the question, your choice and what you write. An AI model reads your note first. Your code isn't sent. Please leave out personal details.";
        var settled = new CommunityClient.Account("s", "l", "2016-09-13", canPost: true);
        Assert.Equal(Base, QuestionFlagWords.SmallPrint(QuestionFlagKind.Statement, null, settled));
        Assert.Equal(Base, QuestionFlagWords.SmallPrint(QuestionFlagKind.Statement, "t1", settled)); // no test goes with another kind
        Assert.Equal(Base, QuestionFlagWords.SmallPrint(QuestionFlagKind.Test, null, settled));
        Assert.Contains("and the test that failed", QuestionFlagWords.SmallPrint(QuestionFlagKind.Test, "t1", settled));
        Assert.Equal(Base + " Sending needs a sign-in with Google or GitHub. Reading and practicing never do.",
            QuestionFlagWords.SmallPrint(QuestionFlagKind.Statement, null, null));
        var then = Flags.Utc(2027, 1, 15, 8);
        var young = new CommunityClient.Account("s", "l", "2027-01-10", canPost: false);
        var text = QuestionFlagWords.SmallPrint(QuestionFlagKind.Statement, null, young, then);
        Assert.StartsWith(Base + " Your account is new, so this waits until ", text);
        Assert.Contains("2027", text);
    }

    [Fact]
    public void ANewAccountCanSendThirtyDaysAfterItWasMade()
    {
        static CommunityClient.Account Account(string since) => new("s", "l", since, canPost: false);
        var expected = Flags.Utc(2027, 2, 9);
        Assert.Equal(expected, Account("2027-01-10").FlagsCanSendFrom);
        Assert.Equal(expected, Account("2027-01-10T00:00:00Z").FlagsCanSendFrom);
        Assert.Null(Account("whenever").FlagsCanSendFrom);
    }

    /// Saving: one record, no test on another kind, empty note is none, and changing keeps the id
    [Fact]
    public void Saving()
    {
        var flags = new List<LocalQuestionFlag>();
        var id = flags.Save("two-sum", QuestionFlagKind.Statement, "  It says one-based. \n", "t1", now: Flags.Now);
        Assert.Equal(id.ToLowerInvariant(), id);
        Assert.True(Guid.TryParse(id, out _));
        Assert.Equal("It says one-based.", flags[0].Note);
        Assert.Null(flags[0].TestID);
        Assert.True(flags[0].IsUnsent);
        flags.Apply(new FlagOutcome.Refused("No."), flags[0]);
        var same = flags.Save("two-sum", QuestionFlagKind.Test, "   ", "t1", replacing: id, now: Flags.Now.AddSeconds(5));
        Assert.Equal(id, same);
        Assert.Single(flags);
        Assert.Equal("test", flags[0].Kind);
        Assert.Equal("t1", flags[0].TestID);
        Assert.Null(flags[0].Note);
        Assert.True(flags[0].IsUnsent); // a change sends it again
        Assert.Null(flags[0].Reason);
        Assert.Equal(Flags.Now, flags[0].At); // when it was first written
    }

    [Fact]
    public void ReasonsAreTheFourTheContractNames()
    {
        Assert.Equal(["statement", "test", "solution", "other"], QuestionFlagKind.AllCases.Select(k => k.RawValue));
        Assert.Equal(["The statement is wrong or unclear", "A test looks wrong", "The solution is wrong", "Something else"], QuestionFlagKind.AllCases.Select(k => k.Title));
        Assert.Equal(QuestionFlagKind.AllCases, QuestionFlagKind.Offered(true, true));
        Assert.Equal([QuestionFlagKind.Statement, QuestionFlagKind.Solution, QuestionFlagKind.Other], QuestionFlagKind.Offered(false, true));
        Assert.Equal([QuestionFlagKind.Statement, QuestionFlagKind.Other], QuestionFlagKind.Offered(false, false));
    }

    [Fact]
    public void TheFirstFailedTestIsWhatAFlagNames()
    {
        static RunResult Result(params (string Id, bool Passed)[] cases) =>
            new(RunResult.StatusType.Failed, CodeLanguage.Python,
                [.. cases.Select(c => new CaseResult(c.Id, passed: c.Passed, visible: true, args: [], expected: JSONValue.NullValue, actual: null))], wallTimeMs: 1);
        Assert.Equal("b", Result(("a", true), ("b", false), ("c", false)).FirstFailedTest);
        Assert.Null(Result(("a", true)).FirstFailedTest);
        Assert.Null(Result().FirstFailedTest); // a compile error has no cases
    }
}

/// A stub server behind its own `HttpMessageHandler`, reached only through its own client. Each has a unique host, so tests running in
/// parallel never see each other's traffic.
file sealed class StubAPI
{
    public enum FailureType { NotConnectedToInternet, TimedOut, NetworkConnectionLost }

    public sealed record Reply(int Status, string Body, Dictionary<string, string>? Headers = null, FailureType? Failure = null);

    public sealed record Seen(string Method, Uri Url, Dictionary<string, string> Headers, byte[] Body)
    {
        public JSONValue? Json
        {
            get
            {
                try { return JSONValue.Parse(Body) is JSONValue.Object @object ? @object : null; }
                catch (JsonException) { return null; }
            }
        }
    }

    public string Host { get; } = $"flags-{Guid.NewGuid().ToString().ToLowerInvariant()}.test";
    public List<Reply> Replies { get; }
    private readonly Lock gate = new();
    private readonly List<Seen> seen = [];
    private static readonly ConcurrentDictionary<string, StubAPI> Servers = new();

    public StubAPI(params List<Reply> replies)
    {
        Replies = replies;
        Servers[Host] = this;
    }

    public static StubAPI? Server(string? host) => host is not null && Servers.TryGetValue(host, out var server) ? server : null;

    public List<Seen> Requests { get { lock (gate) return [.. seen]; } }

    public Reply Handle(Seen request)
    {
        int index;
        lock (gate)
        {
            seen.Add(request);
            index = seen.Count - 1;
        }
        return Replies[Math.Min(index, Replies.Count - 1)];
    }

    public CommunityClient Client => new("", new Uri($"https://{Host}"), new HttpClient(new StubProtocol()));
}

file sealed class StubProtocol : HttpMessageHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.RequestUri is not { } url || StubAPI.Server(url.Host) is not { } server) throw new HttpRequestException("A server with the specified hostname could not be found.");
        var headers = new Dictionary<string, string>();
        foreach (var header in request.Headers) headers[header.Key] = string.Join(", ", header.Value);
        byte[] body = [];
        if (request.Content is { } content)
        {
            foreach (var header in content.Headers) headers[header.Key] = string.Join(", ", header.Value);
            body = await content.ReadAsByteArrayAsync(cancellationToken);
        }
        var reply = server.Handle(new StubAPI.Seen(request.Method.Method, url, headers, body));
        switch (reply.Failure)
        {
            case StubAPI.FailureType.NotConnectedToInternet: throw new HttpRequestException("The Internet connection appears to be offline.");
            case StubAPI.FailureType.TimedOut: throw new TaskCanceledException("The request timed out.", new TimeoutException());
            case StubAPI.FailureType.NetworkConnectionLost: throw new HttpRequestException("The network connection was lost.", new IOException());
        }
        var response = new HttpResponseMessage((System.Net.HttpStatusCode)reply.Status) { RequestMessage = request, Content = new ByteArrayContent(Encoding.UTF8.GetBytes(reply.Body)) };
        foreach (var header in reply.Headers ?? []) response.Headers.TryAddWithoutValidation(header.Key, header.Value);
        return response;
    }
}

/// Flags over the wire, against a stub
public class QuestionFlagWireTests
{
    private const string Session = "a-session";

    /// The path, the headers and the body
    [Fact]
    public async Task WhatGoesOut()
    {
        var stub = new StubAPI(new StubAPI.Reply(200, """{"ok":true}"""));
        var id = Guid.NewGuid().ToString().ToLowerInvariant();
        var record = new LocalQuestionFlag(id, "two-sum", "test", testID: "two-zeros", note: "Café 😀 is off by one.");
        Assert.Equal<FlagOutcome>(new FlagOutcome.Sent(), await QuestionFlagOutbox.Send(record, stub.Client, Session));
        var seen = Assert.Single(stub.Requests);
        Assert.Equal("POST", seen.Method);
        Assert.Equal("/v1/question-flags", seen.Url.AbsolutePath);
        Assert.Equal("Bearer a-session", seen.Headers["Authorization"]);
        Assert.Equal("application/json", seen.Headers["Content-Type"]);
        Assert.StartsWith($"{OpenGrind.Data.ClientVersion.Platform}/", seen.Headers["OpenGrind-Client"]);
        var json = Assert.IsType<JSONValue.Object>(seen.Json);
        Assert.Equal(id, json["client_id"]?.StringValue);
        Assert.Equal("two-sum", json["question_id"]?.StringValue);
        Assert.Equal("test", json["kind"]?.StringValue);
        Assert.Equal("two-zeros", json["test_id"]?.StringValue);
        Assert.Equal("Café 😀 is off by one.", json["note"]?.StringValue);
        Assert.Equal(5, json.Value.Count);

        record = record with { Kind = "statement", Note = null };
        var second = new StubAPI(new StubAPI.Reply(200, """{"ok":true}"""));
        _ = await QuestionFlagOutbox.Send(record, second.Client, Session);
        var quiet = Assert.IsType<JSONValue.Object>(second.Requests.FirstOrDefault()?.Json);
        Assert.Null(quiet["test_id"]); // a test goes only with kind test
        Assert.Null(quiet["note"]); // no note is no key
    }

    /// Retry-After reaches the outcome
    [Fact]
    public async Task RetryAfter()
    {
        var stub = new StubAPI(new StubAPI.Reply(429, """{"error":{"code":"rate_limited","message":"Slow down."}}""", new() { ["Retry-After"] = "3600" }));
        Assert.Equal<FlagOutcome>(new FlagOutcome.Wait(3600), await QuestionFlagOutbox.Send(Flags.Flag(), stub.Client, Session));
    }

    /// Both error shapes reach a person's sentence
    [Fact]
    public async Task BothErrorShapes()
    {
        var @new = new StubAPI(new StubAPI.Reply(403, """{"error":{"code":"forbidden","message":"This account can't post."}}"""));
        Assert.Equal<FlagOutcome>(new FlagOutcome.Refused("This account can't post."), await QuestionFlagOutbox.Send(Flags.Flag(), @new.Client, Session));
        var old = new StubAPI(new StubAPI.Reply(403, """{"error":"This account can't post."}"""));
        Assert.Equal<FlagOutcome>(new FlagOutcome.Refused("This account can't post."), await QuestionFlagOutbox.Send(Flags.Flag(), old.Client, Session));

        // `Call`, which every other route goes through, reads both too.
        var first = await Assert.ThrowsAsync<CommunityClient.CommunityError.Server>(() =>
            new StubAPI(new StubAPI.Reply(400, """{"error":"No such post."}""")).Client.Me(Session));
        Assert.Equal(new CommunityClient.CommunityError.Server(400, "No such post."), first);
        var second = await Assert.ThrowsAsync<CommunityClient.CommunityError.Server>(() =>
            new StubAPI(new StubAPI.Reply(400, """{"error":{"code":"bad_request","message":"No such post."}}""")).Client.Me(Session));
        Assert.Equal(new CommunityClient.CommunityError.Server(400, "No such post."), second);
        var third = await Assert.ThrowsAsync<CommunityClient.CommunityError.Server>(() =>
            new StubAPI(new StubAPI.Reply(502, "<html>")).Client.Me(Session));
        Assert.Equal(new CommunityClient.CommunityError.Server(502, "OpenGrind answered 502."), third);
    }

    /// A network error or a timeout keeps the flag
    [Fact]
    public async Task NoAnswer()
    {
        foreach (var failure in new[] { StubAPI.FailureType.NotConnectedToInternet, StubAPI.FailureType.TimedOut, StubAPI.FailureType.NetworkConnectionLost })
        {
            var stub = new StubAPI(new StubAPI.Reply(0, "", Failure: failure));
            Assert.Equal<FlagOutcome>(new FlagOutcome.TryLater(), await QuestionFlagOutbox.Send(Flags.Flag(), stub.Client, Session));
        }
    }

    /// Every call says which client it is, reads included
    [Fact]
    public async Task EveryCallSaysWhichClient()
    {
        var stub = new StubAPI(new StubAPI.Reply(200, """{"since":"2016-09-13","canPost":true,"reason":null,"posts":[],"flags":[]}"""));
        var state = await stub.Client.Me(Session);
        Assert.Equal([], state.Flags!);
        Assert.Equal(CommunityClient.ClientVersion, stub.Requests.FirstOrDefault()?.Headers["OpenGrind-Client"]);
        Assert.Equal("/v1/me", stub.Requests.FirstOrDefault()?.Url.AbsolutePath);
    }

    /// A whole flush against the stub: one stored, one refused, one lost, then a 401 stops it
    [Fact]
    public async Task AWholeFlush()
    {
        var stub = new StubAPI(
            new StubAPI.Reply(200, """{"ok":true}"""),
            new StubAPI.Reply(400, """{"error":{"code":"bad_request","message":"Not that one."}}"""),
            new StubAPI.Reply(503, "<html>"),
            new StubAPI.Reply(401, """{"error":{"code":"unauthorized","message":"Sign in again."}}"""));
        var flags = Enumerable.Range(0, 5).Select(i => Flags.Flag($"f{i}", at: Flags.Now.AddSeconds(i))).ToList();
        var client = stub.Client;
        var stopped = await QuestionFlagOutbox.Flush(
            true, () => flags,
            flag => QuestionFlagOutbox.Send(flag, client, Session),
            (flag, outcome) => flags.Apply(outcome, flag));
        Assert.Equal<FlagOutcome?>(new FlagOutcome.SignIn(), stopped);
        Assert.Equal(4, stub.Requests.Count); // the 401 ends it before the fifth
        Assert.Equal(["open", "refused", "unsent", "unsent", "unsent"], flags.Select(f => f.Status));
        Assert.Equal([null, "It says one-based.", "It says one-based.", "It says one-based.", "It says one-based."], flags.Select(f => f.Note));
        Assert.Equal("Not that one.", flags[1].Reason);
    }
}
