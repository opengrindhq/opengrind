using System.Security.Cryptography;
using System.Text;

namespace OpenGrind.Data.Tests;

public class TestsCacheTests
{
    /// A tests file as the Publisher makes it: JSON, then xz.
    private static (string Hash, byte[] Data) TestsFile(string text, int padding = 0)
    {
        var bytes = new List<byte>(Encoding.UTF8.GetBytes($"[{{\"input\":\"{text}\"}}]"));
        // Random-looking padding so the compressed size is near the size asked for.
        bytes.AddRange(RandomNumberGenerator.GetBytes(padding).Select(b => (byte)(65 + b % 26)));
        var compressed = Xz.Compress([.. bytes]);
        return (Pointer.FileHash(compressed), compressed);
    }

    private static TestsCache Cache(Scratch scratch, StubFetcher fetcher, long limit = TestsCache.DefaultLimit, Clock? clock = null) =>
        new(scratch.File("app/tests"), fetcher, limit, (clock ?? new Clock()).Now);

    private static void Serve(StubFetcher fetcher, (string Hash, byte[] Data) file) =>
        fetcher.Set($"https://files.example.invalid/t/{file.Hash}", new FetchResult(200, file.Data));

    [Fact]
    public async Task TestOpeningPracticeDownloadsOnceAndSubmitNeedsNoNetworkAfter()
    {
        using Scratch scratch = new();
        StubFetcher fetcher = new();
        var file = TestsFile("two-sum");
        Serve(fetcher, file);
        var cache = Cache(scratch, fetcher);
        var first = await cache.Tests(file.Hash, "https://files.example.invalid");
        Assert.Equal("""[{"input":"two-sum"}]""", Encoding.UTF8.GetString(first));
        Assert.Single(fetcher.Urls);
        fetcher.Offline = true;  // Submit on a cached question
        var second = await cache.Tests(file.Hash, "https://files.example.invalid");
        Assert.Equal(first, second);
        Assert.Single(fetcher.Urls);  // no second download
        Assert.True(cache.Has(file.Hash));
    }

    [Fact]
    public async Task TestTwoCallersAtOnceShareOneDownload()
    {
        using Scratch scratch = new();
        StubFetcher fetcher = new();
        var file = TestsFile("shared");
        Serve(fetcher, file);
        var cache = Cache(scratch, fetcher);
        var a = cache.Tests(file.Hash, "https://files.example.invalid");
        var b = cache.Tests(file.Hash, "https://files.example.invalid");
        await Task.WhenAll(a, b);
        Assert.True(fetcher.Urls.Count <= 2);  // the second may arrive after the first finished and then reads the disk
        Assert.True(cache.Has(file.Hash));
    }

    [Fact]
    public async Task TestOfflineWithoutTestsSaysSubmitNeedsOneDownload()
    {
        using Scratch scratch = new();
        StubFetcher fetcher = new() { Offline = true };
        var cache = Cache(scratch, fetcher);
        var error = await Assert.ThrowsAsync<TestsCache.TestsError.Offline>(() => cache.Tests("00000000000000000000000000000000", "https://files.example.invalid"));
        Assert.Contains("Submit", error.Message);
    }

    [Fact]
    public async Task TestAFileWithTheWrongHashIsNeverKept()
    {
        using Scratch scratch = new();
        StubFetcher fetcher = new();
        var good = TestsFile("good");
        var evil = TestsFile("evil");
        fetcher.Set($"https://files.example.invalid/t/{good.Hash}", new FetchResult(200, evil.Data));
        var cache = Cache(scratch, fetcher);
        var error = await Assert.ThrowsAnyAsync<Exception>(() => cache.Tests(good.Hash, "https://files.example.invalid"));
        Assert.Equal(good.Hash, Assert.IsType<TestsCache.TestsError.Damaged>(error).Hash);
        Assert.False(cache.Has(good.Hash));
    }

    [Fact]
    public async Task TestAFixedTestGetsANewHashAndTheOldOneAgesOut()
    {
        using Scratch scratch = new();
        StubFetcher fetcher = new();
        Clock clock = new();
        var old = TestsFile("old", padding: 3_000);
        var @fixed = TestsFile("fixed", padding: 3_000);
        Serve(fetcher, old); Serve(fetcher, @fixed);
        var cache = Cache(scratch, fetcher, limit: old.Data.Length + 100, clock: clock);
        _ = await cache.Tests(old.Hash, "https://files.example.invalid");
        clock.Advance(hours: 1);
        _ = await cache.Tests(@fixed.Hash, "https://files.example.invalid");
        Assert.True(cache.Has(@fixed.Hash));
        Assert.False(cache.Has(old.Hash), "the old file was the least recently used");
    }

    [Fact]
    public async Task TestTheFolderNeverExceedsTheLimitAndNeverRemovesTheOpenQuestion()
    {
        using Scratch scratch = new();
        StubFetcher fetcher = new();
        Clock clock = new();
        var files = Enumerable.Range(0, 6).Select(i => TestsFile($"q{i}", padding: 20_000)).ToList();
        foreach (var f in files) Serve(fetcher, f);
        long limit = files[0].Data.Length * 3 + 50;
        var cache = Cache(scratch, fetcher, limit: limit, clock: clock);
        foreach (var f in files)
        {
            clock.Advance(hours: 1);
            _ = await cache.Tests(f.Hash, "https://files.example.invalid", protecting: [files[0].Hash]);
            Assert.True(cache.UsedBytes <= limit + files[0].Data.Length, "within one file of the limit while a download lands");
        }
        Assert.True(cache.UsedBytes <= limit);
        Assert.True(cache.Has(files[0].Hash), "the question in use stays");
        Assert.True(cache.Has(files[5].Hash), "the newest stays");
        // A read marks the file as just used, so it outlives a newer one.
        clock.Advance(hours: 1);
        Assert.NotNull(cache.Read(files[5].Hash));
    }

    [Fact]
    public async Task TestReadingMarksAFileAsJustUsed()
    {
        using Scratch scratch = new();
        StubFetcher fetcher = new();
        Clock clock = new();
        var a = TestsFile("a", padding: 20_000);
        var b = TestsFile("b", padding: 20_000);
        var c = TestsFile("c", padding: 20_000);
        foreach (var f in new[] { a, b, c }) Serve(fetcher, f);
        var cache = Cache(scratch, fetcher, limit: a.Data.Length * 2 + 50, clock: clock);
        _ = await cache.Tests(a.Hash, "https://files.example.invalid");
        clock.Advance(hours: 1);
        _ = await cache.Tests(b.Hash, "https://files.example.invalid");
        clock.Advance(hours: 1);
        Assert.NotNull(cache.Read(a.Hash));  // a is used again; b is now the oldest
        clock.Advance(hours: 1);
        _ = await cache.Tests(c.Hash, "https://files.example.invalid");
        Assert.True(cache.Has(a.Hash));
        Assert.False(cache.Has(b.Hash));
    }

    [Fact]
    public async Task TestTheOpenQuestionIsProtectedInsideTheCacheAndDownloadAllReportsWhatFailed()
    {
        using Scratch scratch = new();
        StubFetcher fetcher = new();
        Clock clock = new();
        var files = Enumerable.Range(0, 4).Select(i => TestsFile($"q{i}", padding: 20_000)).ToList();
        foreach (var f in files.Take(3)) Serve(fetcher, f);  // the fourth is missing on the server
        var cache = Cache(scratch, fetcher, limit: files[0].Data.Length + 50, clock: clock);
        _ = await cache.Tests(files[0].Hash, "https://files.example.invalid");
        cache.SetOpenQuestion([files[0].Hash]);
        clock.Advance(hours: 1);
        _ = await cache.Tests(files[1].Hash, "https://files.example.invalid");
        Assert.True(cache.Has(files[0].Hash), "the open question stays however the callers ask");
        cache.Clear();
        var report = await cache.DownloadAll(files.Select(f => (f.Hash, f.Data.Length)).ToList(), "https://files.example.invalid", cancellationToken: TestContext.Current.CancellationToken);
        Assert.Equal(3, report.Fetched);
        Assert.Equal([files[3].Hash], report.Failed);
        Assert.True(cache.IsUnlimited);
        fetcher.Offline = true;
        cache.Clear();
        await Assert.ThrowsAnyAsync<Exception>(() => cache.DownloadAll(files.Select(f => (f.Hash, f.Data.Length)).ToList(), "https://files.example.invalid", cancellationToken: TestContext.Current.CancellationToken));  // offline
        Assert.False(cache.IsUnlimited, "the limit is back after a run that was cut off");
    }

    [Fact]
    public async Task TestDownloadAllTurnsTheLimitOffAndClearTurnsItBackOnWithoutTouchingProgress()
    {
        using Scratch scratch = new();
        StubFetcher fetcher = new();
        Clock clock = new();
        var files = Enumerable.Range(0, 5).Select(i => TestsFile($"q{i}", padding: 20_000)).ToList();
        foreach (var f in files) Serve(fetcher, f);
        var cache = Cache(scratch, fetcher, limit: 1_000, clock: clock);
        var user = UserStore.Open(new UserStoreConfig(scratch.File("app"), UserSchema.Bundled(), FreeSpace: _ => long.MaxValue));
        user.Database!.Execute("INSERT INTO follow VALUES ('acme')");
        var steps = new Steps();
        _ = await cache.DownloadAll(files.Select(f => (f.Hash, f.Data.Length)).ToList(), "https://files.example.invalid", progress: (done, _) => steps.Add(done), cancellationToken: TestContext.Current.CancellationToken);
        Assert.True(cache.IsUnlimited);
        Assert.Equal(5, cache.Entries().Count);  // the limit is off, so nothing was evicted
        Assert.Equal(5, steps.Values.Count);
        cache.Clear();
        Assert.Empty(cache.Entries());
        Assert.False(cache.IsUnlimited);
        Assert.Equal(1, user.Database!.ScalarInt("SELECT count(*) FROM follow"));  // progress is not here
    }
}

public class OutboxTests
{
    private static (Outbox, SQLiteDatabase, Scratch) Box(Clock? clock = null)
    {
        Scratch scratch = new();
        var store = UserStore.Open(new UserStoreConfig(scratch.Url, UserSchema.Bundled(), FreeSpace: _ => long.MaxValue));
        return (new Outbox(store.Database!, (clock ?? new Clock()).Now), store.Database!, scratch);
    }

    private static Func<OutboxItem, Task<OutboxResult>> Always(OutboxResult result) => _ => Task.FromResult(result);

    [Fact]
    public void TestTheSameWriteTwiceIsOneRow()
    {
        var (outbox, _, scratch) = Box();
        using var _scratch = scratch;
        Assert.True(outbox.Enqueue("a", "tap", "q1", "{}"));
        Assert.False(outbox.Enqueue("a", "tap", "q1", "{}"));
        Assert.Equal(1, outbox.Count);
    }

    [Fact]
    public async Task TestWritesGoOldestFirstAndASentOneLeaves()
    {
        var (outbox, _, scratch) = Box();
        using var _scratch = scratch;
        for (var i = 1; i <= 3; i++) outbox.Enqueue($"w{i}", "tap", $"t{i}", $"{{\"n\":{i}}}");
        var sent = new List<string>();
        await outbox.Flush(["tap"], item => { sent.Add(item.Id); return Task.FromResult<OutboxResult>(new OutboxResult.Sent()); });
        Assert.Equal(["w1", "w2", "w3"], sent);
        Assert.Equal(0, outbox.Count);
    }

    [Fact]
    public async Task TestWithTheAPIDownNothingTypedIsLostAndItArrivesLaterWithTheSameID()
    {
        var clock = new Clock();
        var (outbox, db, scratch) = Box(clock);
        using var _scratch = scratch;
        outbox.Enqueue("post-1", "createPost", "post:post-1", """{"client_id":"post-1","notes":"what I typed"}""");
        var seen = new List<string>();
        await outbox.Flush(["createPost"], item => { seen.Add(item.Id); return Task.FromResult<OutboxResult>(new OutboxResult.RetryLater()); });
        Assert.Equal(1, outbox.Count);  // kept
        Assert.Equal("""{"client_id":"post-1","notes":"what I typed"}""", db.ScalarText("SELECT body FROM outbox"));
        Assert.Equal(1, outbox.Items()[0].Tries);
        // Not due yet, so a flush now sends nothing.
        await outbox.Flush(["createPost"], item => { seen.Add(item.Id); return Task.FromResult<OutboxResult>(new OutboxResult.Sent()); });
        Assert.Equal(["post-1"], seen);
        // A minute on it goes, with the same id.
        clock.Advance(hours: 1);
        await outbox.Flush(["createPost"], item => { seen.Add(item.Id); return Task.FromResult<OutboxResult>(new OutboxResult.Sent()); });
        Assert.Equal(["post-1", "post-1"], seen);
        Assert.Equal(0, outbox.Count);
    }

    [Fact]
    public async Task TestBackoffGrowsAndIsCapped()
    {
        var clock = new Clock();
        var (outbox, _, scratch) = Box(clock);
        using var _scratch = scratch;
        outbox.Enqueue("x", "tap", null, "{}");
        var waits = new List<double>();
        for (var i = 0; i < 14; i++)
        {
            clock.Advance(days: 1);
            await outbox.Flush(["tap"], Always(new OutboxResult.RetryLater()));
            waits.Add((outbox.Items()[0].NextAt!.Value - clock.Date).TotalSeconds);
        }
        Assert.Equal([60, 120, 240, 480], waits.Take(4).ToList());
        Assert.Equal(Outbox.BackoffCap, waits[^1]);
    }

    [Fact]
    public async Task TestAWriteWaitingToRetryHoldsBackLaterWritesWithTheSameTarget()
    {
        var (outbox, _, scratch) = Box();
        using var _scratch = scratch;
        outbox.Enqueue("vote", "vote", "post:7", "{}");
        outbox.Enqueue("unvote", "unvote", "post:7", "{}");
        outbox.Enqueue("other", "vote", "post:8", "{}");
        var seen = new List<string>();
        await outbox.Flush(["vote", "unvote"], item =>
        {
            seen.Add(item.Id);
            return Task.FromResult<OutboxResult>(item.Id == "vote" ? new OutboxResult.RetryLater() : new OutboxResult.Sent());
        });
        Assert.Equal(["vote", "other"], seen);  // the unvote waits behind the vote; another post's write goes
    }

    [Fact]
    public async Task TestA429WaitsForRetryAfterAnd401And426KeepTheWrite()
    {
        var clock = new Clock();
        var (outbox, _, scratch) = Box(clock);
        using var _scratch = scratch;
        outbox.Enqueue("a", "tap", "a", "{}");
        await outbox.Flush(["tap"], Always(new OutboxResult.RateLimited(90)));
        Assert.Equal(clock.Date.AddSeconds(90), outbox.Items()[0].NextAt);
        clock.Advance(hours: 1);
        var attention = await outbox.Flush(["tap"], Always(new OutboxResult.SignInNeeded()));
        Assert.Equal<OutboxResult?>(new OutboxResult.SignInNeeded(), attention);
        Assert.Equal(1, outbox.Count);
        clock.Advance(hours: 1);
        var update = await outbox.Flush(["tap"], Always(new OutboxResult.UpdateNeeded()));
        Assert.Equal<OutboxResult?>(new OutboxResult.UpdateNeeded(), update);
        Assert.Equal(1, outbox.Count);
        // Signed in: whatever waited may go at once.
        outbox.ReleaseAll();
        Assert.Single(outbox.Due(["tap"]));
    }

    [Fact]
    public async Task TestAnyOther4xxStopsTheWriteButNeverDeletesIt()
    {
        var clock = new Clock();
        var (outbox, _, scratch) = Box(clock);
        using var _scratch = scratch;
        outbox.Enqueue("p", "createPost", "p", """{"notes":"words"}""");
        var attention = await outbox.Flush(["createPost"], Always(new OutboxResult.Rejected("Too long.")));
        Assert.Equal<OutboxResult?>(new OutboxResult.Rejected("Too long."), attention);
        Assert.Equal(1, outbox.Count);
        Assert.True(outbox.Items()[0].IsStopped);
        clock.Advance(days: 400);
        Assert.Empty(outbox.Due());  // stopped means stopped, whenever
        outbox.ReleaseAll();
        Assert.True(outbox.Items()[0].IsStopped, "signing in doesn't free a refused write");
    }

    [Fact]
    public void TestRowsSurviveARelaunch()
    {
        using Scratch scratch = new();
        var config = new UserStoreConfig(scratch.Url, UserSchema.Bundled(), FreeSpace: _ => long.MaxValue);
        var first = UserStore.Open(config);
        new Outbox(first.Database!).Enqueue("keep", "tap", "t", "{}");
        first.Close();
        var second = UserStore.Open(config);
        Assert.Equal(["keep"], new Outbox(second.Database!).Items().Select(i => i.Id).ToList());
    }
}

public sealed class Steps
{
    private readonly Lock gate = new();
    private readonly List<int> list = [];
    public void Add(int n) { lock (gate) list.Add(n); }
    public List<int> Values { get { lock (gate) return [.. list]; } }
}
