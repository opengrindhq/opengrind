using System.Text;

namespace OpenGrind.Data.Tests;

public class SyncTests
{
    public static readonly List<(int Rid, string Id, string Title)> Questions =
    [
        (5, "two-sum", "Two Sum"), (69, "lru-cache", "LRU Cache"), (70, "longest-increasing-subsequence", "Longest Increasing Subsequence"),
    ];

    private static List<(int Rid, string Id, string Title)> QuestionsAnd(params (int Rid, string Id, string Title)[] more) => [.. Questions, .. more];

    /// The release the app is built with: seq 1.
    private static World.Release Release1(World w) =>
        new(1, new Dictionary<string, byte[]>
        {
            ["core"] = w.Core(Questions),
            ["content-05"] = w.Content(5, new() { [5] = "two-sum", [69] = "lru-cache" }),
            ["content-06"] = w.Content(6, new() { [70] = "lis" }),
            ["evidence"] = w.EvidenceFull([(5, 10), (69, 4)]),
            ["lists"] = w.Shard("lists"), ["loops"] = w.Shard("loops"), ["feed"] = w.Shard("feed"),
        });

    private static CatalogReader Reader(CatalogFile file, string? user = null) => file.OpenReader(user);

    private static string? Page(CatalogReader r, int rid) =>
        r.Database.Scalar("SELECT page FROM question_page WHERE rid = ?", SQLValue.I(rid)).BlobValue is { } blob ? Encoding.UTF8.GetString(blob) : null;

    // First launch

    [Fact]
    public void TestFirstLaunchOpensEveryPageWithNoNetwork()
    {
        using var w = new World();
        w.Bundle(Release1(w));
        var (_, file) = w.Client();
        w.Fetcher.Offline = true;
        Assert.False(file.IsUsable());
        var seq = file.EnsureUsable();
        Assert.Equal(1, seq);
        var r = Reader(file);
        Assert.Equal(3, r.Database.ScalarInt("SELECT count(*) FROM question"));
        Assert.Equal("""{"id":"two-sum"}""", Page(r, 5));
        Assert.Equal("""{"id":"lis"}""", Page(r, 70));
        Assert.Equal(10, r.Database.ScalarInt("SELECT n_all FROM q_stats WHERE rid = 5"));
        Assert.Equal(7, r.Database.ScalarInt("SELECT count(*) FROM shard_state"));
        Assert.Empty(w.Fetcher.Urls);  // nothing was asked of the network
        Assert.Equal(w.Schema.Version, r.Database.UserVersion);
        Assert.Equal(CatalogSchema.ApplicationID, r.Database.ApplicationID);
    }

    [Fact]
    public void TestAFirstLaunchOpensBeforeThePagesAndAddsThemAfter()
    {
        using var w = new World();
        w.Bundle(Release1(w));
        var (_, file) = w.Client();
        w.Fetcher.Offline = true;
        Assert.Equal(1, file.EnsureUsable(pagesLater: true));
        var r = Reader(file);
        Assert.Equal(3, r.Database.ScalarInt("SELECT count(*) FROM question"));  // every list and search works at once
        Assert.Equal(10, r.Database.ScalarInt("SELECT n_all FROM q_stats WHERE rid = 5"));
        Assert.Null(Page(r, 5));  // the pages come after the first screen
        Assert.Equal(5, r.Database.ScalarInt("SELECT count(*) FROM shard_state"));
        Assert.True(file.FillPages());
        Assert.Equal("""{"id":"two-sum"}""", Page(r, 5));
        Assert.Equal("""{"id":"lis"}""", Page(r, 70));
        Assert.Equal(7, r.Database.ScalarInt("SELECT count(*) FROM shard_state"));
        Assert.False(file.FillPages());  // nothing is left to add, so a later launch does nothing
        Assert.Empty(w.Fetcher.Urls);  // nothing was asked of the network
    }

    [Fact]
    public async Task TestASyncAddsThePagesAFillLeftAndAFillNeverUndoesASync()
    {
        using var w = new World();
        var r1 = Release1(w);
        w.Bundle(r1);
        var (client, file) = w.Client();
        file.EnsureUsable(pagesLater: true);
        // The app quit before its fill. The live release has fixed a page since.
        r1.Seq = 2;
        r1.Shards["content-05"] = w.Content(5, new() { [5] = "two-sum", [69] = "lru-cache-fixed" });
        w.Publish(r1);
        w.Fetcher.Clear();
        var outcome = await client.Sync();
        Assert.Equal<SyncOutcome>(new SyncOutcome.Updated(2, ["content-05", "content-06"]), outcome);
        Assert.Single(w.Fetcher.Urls, u => u.Contains("/s/"));  // content-06 came from the bundle
        Assert.False(file.FillPages());
        var r = Reader(file);
        Assert.Equal("""{"id":"lru-cache-fixed"}""", Page(r, 69));
        Assert.Equal("""{"id":"lis"}""", Page(r, 70));
    }

    [Fact]
    public void TestSearchWorksAfterTheCoreIsApplied()
    {
        using var w = new World();
        w.Bundle(Release1(w));
        var (_, file) = w.Client();
        file.EnsureUsable();
        var r = Reader(file);
        var hits = r.Database.Query("SELECT rowid FROM question_fts WHERE question_fts MATCH ? ORDER BY rank", new SQLValue.Text("longest sub*"));
        Assert.Equal([70], hits.Select(h => h[0].IntValue).OfType<int>().ToList());
        Assert.Equal([12], r.Database.Query("SELECT rowid FROM company_fts WHERE company_fts MATCH 'glob*'").Select(h => h[0].IntValue).OfType<int>().ToList());
    }

    [Fact]
    public async Task TestWithoutABundleAnEmptyCatalogOpensAndTheFirstSyncFillsIt()
    {
        using var w = new World();
        w.Publish(Release1(w));
        var (client, file) = w.Client(bundled: false);
        Assert.Null(file.EnsureUsable());
        Assert.Equal(0, Reader(file).Database.ScalarInt("SELECT count(*) FROM question"));
        var outcome = await client.Sync();
        var updated = Assert.IsType<SyncOutcome.Updated>(outcome);
        Assert.Equal(1, updated.Seq);
        Assert.True(updated.Shards.Contains("core") && updated.Shards.Contains("content-05"));
        Assert.Equal(3, Reader(file).Database.ScalarInt("SELECT count(*) FROM question"));
    }

    // Only what changed

    [Fact]
    public async Task TestATypoFixMakesEveryMacDownloadOnlyThatContentShard()
    {
        using var w = new World();
        var r1 = Release1(w);
        w.Bundle(r1);
        var (client, file) = w.Client();
        file.EnsureUsable();
        // The next release changes one question's page: the same core, the same other shards.
        r1.Seq = 2;
        r1.Shards["content-05"] = w.Content(5, new() { [5] = "two-sum", [69] = "lru-cache-fixed" });
        w.Publish(r1);
        w.Fetcher.Clear();
        var outcome = await client.Sync();
        Assert.Equal<SyncOutcome>(new SyncOutcome.Updated(2, ["content-05"]), outcome);
        var downloads = w.Fetcher.Urls.Where(u => u.Contains("/s/")).ToList();
        Assert.Equal([$"https://files.example.invalid/s/{Pointer.FileHash(r1.Shards["content-05"])}"], downloads);  // only content-05 came down
        var r = Reader(file);
        Assert.Equal("""{"id":"lru-cache-fixed"}""", Page(r, 69));
        Assert.Equal("""{"id":"lis"}""", Page(r, 70));  // the other bucket is as it was
        Assert.Equal(3, r.Database.ScalarInt("SELECT count(*) FROM question"));
        // A second sync has nothing to do, and spends only the pointer's check.
        w.Fetcher.Clear();
        var again = await client.Sync();
        Assert.Equal<SyncOutcome>(new SyncOutcome.UpToDate(2), again);
        Assert.Single(w.Fetcher.Urls);
    }

    [Fact]
    public async Task TestAnApplyLeavesNoLogBehindWhileAReaderStaysOpen()
    {
        using var w = new World();
        var r1 = Release1(w);
        w.Bundle(r1);
        var (client, file) = w.Client();
        file.EnsureUsable();
        // A screen's reader, open for the whole launch: the writer closing is then not the last connection, which would empty the log.
        var r = Reader(file);
        Assert.Equal("""{"id":"lru-cache"}""", Page(r, 69));
        r1.Seq = 2;
        r1.Shards["core"] = w.Core(QuestionsAnd((71, "new-one", "New One")));
        r1.Shards["content-05"] = w.Content(5, new() { [5] = "two-sum", [69] = "lru-cache-fixed" });
        w.Publish(r1);
        var outcome = await client.Sync();
        Assert.Equal<SyncOutcome>(new SyncOutcome.Updated(2, ["content-05", "core"]), outcome);
        Assert.Equal(0, new FileInfo(file.Config.File + "-wal").Length);  // copied into catalog.db and emptied, not left for the next launch
        Assert.Equal("""{"id":"lru-cache-fixed"}""", Page(r, 69));
        Assert.Equal(4, r.Database.ScalarInt("SELECT count(*) FROM question"));
        r.Close();
    }

    [Fact]
    public async Task TestTheEtagMakesAnUnchangedPointerCostNothing()
    {
        using var w = new World();
        var r1 = Release1(w);
        w.Bundle(r1);
        w.Publish(r1, etag: "\"v1\"");
        var (client, file) = w.Client();
        file.EnsureUsable();
        _ = await client.Sync();
        w.Fetcher.Clear();
        _ = await client.Sync();
        Assert.Equal(["\"v1\""], w.Fetcher.Requests.Select(r => r.Etag).ToList());  // If-None-Match goes with the pointer request
        Assert.Equal(["https://files.example.invalid/v1/latest.json"], w.Fetcher.Urls);
    }

    [Fact]
    public async Task TestAReaderSeesTheOldDataOrTheNewNeverAMix()
    {
        using var w = new World();
        var r1 = Release1(w);
        w.Bundle(r1);
        var (client, file) = w.Client();
        file.EnsureUsable();
        // Release 2 changes core (a new question) and a content shard whose rows can't be applied (the same rid twice).
        r1.Seq = 2;
        r1.Shards["core"] = w.Core(QuestionsAnd((71, "new-one", "New One")));
        r1.Shards["content-05"] = w.Shard("content-05", fill: db =>
        {
            db.Execute("INSERT INTO question_page VALUES (5, x'41')");
            db.ExecuteScript("DROP TABLE question_page; CREATE TABLE question_page (rid INTEGER, page BLOB NOT NULL); INSERT INTO question_page VALUES (5, x'41'), (5, x'42');");
        });
        w.Publish(r1);
        var before = Reader(file);
        var outcome = await client.Sync();
        var failed = Assert.IsType<SyncOutcome.ApplyFailed>(outcome);
        Assert.Equal(1, failed.Count);
        var after = Reader(file);
        Assert.Equal(3, after.Database.ScalarInt("SELECT count(*) FROM question"));  // core was not applied without its content
        Assert.Equal(3, before.Database.ScalarInt("SELECT count(*) FROM question"));
        Assert.Equal(0, after.Database.ScalarInt("SELECT count(*) FROM shard_state WHERE hash = ?", new SQLValue.Text(Pointer.FileHash(r1.Shards["core"]))));
    }

    // Trust

    [Fact]
    public async Task TestAnUnsignedOrTamperedPointerIsRefusedAndTheDataStays()
    {
        using var w = new World();
        var r1 = Release1(w);
        w.Bundle(r1);
        var (client, file) = w.Client();
        file.EnsureUsable();
        var r2 = r1.Copy();
        r2.Seq = 2;
        r2.Shards["core"] = w.Core(QuestionsAnd((71, "evil", "Evil")));
        var (envelope, files) = w.Pointer(r2);
        foreach (var (hash, data) in files) w.Fetcher.Set($"https://files.example.invalid/s/{hash}", new FetchResult(200, data));
        var url = "https://files.example.invalid/v1/latest.json";

        // Not even JSON.
        w.Fetcher.Set(url, new FetchResult(200, Encoding.UTF8.GetBytes("<html>captive portal</html>")));
        Assert.IsType<SyncOutcome.Unusable>(await client.Sync());  // garbage
        // Tampered after signing: one digit of the seq changed.
        var @object = Json.Object(envelope);
        @object["payload"] = ((System.Text.Json.JsonElement)@object["payload"]!).GetString()!.Replace("\"seq\":2", "\"seq\":9");
        w.Fetcher.Set(url, new FetchResult(200, Encoding.UTF8.GetBytes(Json.Sorted(@object))));
        Assert.IsType<SyncOutcome.Unusable>(await client.Sync());  // tampered
        // Signed by a key the app doesn't trust.
        envelope = w.Pointer(new World.Release(2, r2.Shards) { Key = w.OtherKey, KeyID = "pub-1" }).Envelope;
        w.Fetcher.Set(url, new FetchResult(200, envelope));
        Assert.IsType<SyncOutcome.Unusable>(await client.Sync());  // wrong key
        envelope = w.Pointer(new World.Release(2, r2.Shards) { Key = w.OtherKey, KeyID = "pub-9" }).Envelope;
        w.Fetcher.Set(url, new FetchResult(200, envelope));
        Assert.IsType<SyncOutcome.Unusable>(await client.Sync());  // unknown key
        // For another data format.
        envelope = w.Pointer(new World.Release(2, r2.Shards) { Schema = 2 }).Envelope;
        w.Fetcher.Set(url, new FetchResult(200, envelope));
        Assert.IsType<SyncOutcome.Unusable>(await client.Sync());  // wrong schema

        Assert.Equal(3, Reader(file).Database.ScalarInt("SELECT count(*) FROM question"));  // nothing was applied
        Assert.Equal(1, client.State().Floor);
    }

    [Fact]
    public async Task TestAReplayedOldPointerIsIgnoredAndTheFloorSurvivesRebuildingCatalogDB()
    {
        using var w = new World();
        var r1 = Release1(w);
        w.Bundle(r1);
        var old = w.Pointer(r1);  // seq 1, signed, served again later by someone
        var (client, file) = w.Client();
        file.EnsureUsable();
        r1.Seq = 5;
        r1.Shards["core"] = w.Core(QuestionsAnd((71, "new-one", "New One")));
        w.Publish(r1);
        Assert.Equal(5, Assert.IsType<SyncOutcome.Updated>(await client.Sync()).Seq);
        Assert.Equal(5, client.State().Floor);

        // catalog.db is thrown away and rebuilt from the bundle (seq 1): the floor is not.
        File.Delete(file.Config.File);
        file.EnsureUsable();
        Assert.Equal(5, client.State().Floor);  // the highest seq lives outside catalog.db

        // A man in the middle serves the old signed pointer.
        w.Fetcher.Set("https://files.example.invalid/v1/latest.json", new FetchResult(200, old.Envelope, "\"old\""));
        var outcome = await client.Sync();
        // The old pointer is refused, but the rebuilt file catches up to the newer one this Mac already accepted.
        Assert.Equal(5, Assert.IsType<SyncOutcome.Updated>(outcome).Seq);
        Assert.Equal(5, client.State().Floor);
        Assert.Equal(5, client.CurrentPointer()?.Payload.Seq);  // still the newer pointer's data
        Assert.Equal(4, Reader(file).Database.ScalarInt("SELECT count(*) FROM question"));
    }

    [Fact]
    public async Task TestARetiredKeyStopsBeingTrustedWhenAnUpdateDropsIt()
    {
        using var w = new World();
        var r1 = Release1(w);
        w.Bundle(r1);
        var release2 = r1.Copy();
        release2.Seq = 2;
        release2.Shards["core"] = w.Core(QuestionsAnd((71, "new-one", "New One")));
        w.Publish(release2);
        // The updated app no longer lists pub-1 (and keeps rescue-1).
        w.Server.PointerKeys.Remove("pub-1");
        var (client, file) = w.Client(bundled: false);
        file.EnsureUsable();
        Assert.IsType<SyncOutcome.Unusable>(await client.Sync());  // a retired key must not verify
        Assert.Equal(0, Reader(file).Database.ScalarInt("SELECT count(*) FROM question"));
    }

    [Fact]
    public async Task TestOnlyTheRescueKeyCanLowerTheFloor()
    {
        using var w = new World();
        var r = Release1(w);
        r.Seq = 8;
        w.Bundle(r);
        var (client, file) = w.Client();
        file.EnsureUsable();
        Assert.Equal(8, client.State().Floor);
        // The ordinary key can't go back to seq 3.
        var back = Release1(w);
        back.Seq = 3;
        w.Publish(back);
        Assert.IsType<SyncOutcome.Unusable>(await client.Sync());  // lower seq
        Assert.Equal(8, client.State().Floor);
        // The rescue key can, and then its seq is the floor.
        back.Key = w.RescueKey;
        back.KeyID = "rescue-1";
        back.Shards["core"] = w.Core([(5, "two-sum", "Two Sum Rescued")]);
        w.Publish(back, etag: "\"rescue\"");
        Assert.Equal(3, Assert.IsType<SyncOutcome.Updated>(await client.Sync()).Seq);  // rescue
        Assert.Equal(3, client.State().Floor);
        Assert.Equal("Two Sum Rescued", Reader(file).Database.ScalarText("SELECT title FROM question WHERE rid = 5"));
    }

    // Failures

    [Fact]
    public async Task TestA404OnAShardReadsThePointerAgainAndLeavesTheRestForNextTime()
    {
        using var w = new World();
        var r1 = Release1(w);
        w.Bundle(r1);
        var (client, file) = w.Client();
        file.EnsureUsable();
        r1.Seq = 2;
        r1.Shards["content-05"] = w.Content(5, new() { [5] = "two-sum", [69] = "changed" });
        w.Publish(r1);
        w.Fetcher.Remove($"https://files.example.invalid/s/{Pointer.FileHash(r1.Shards["content-05"])}");
        w.Fetcher.Clear();
        var outcome = await client.Sync();
        Assert.IsType<SyncOutcome.RetryLater>(outcome);
        Assert.Equal(2, w.Fetcher.Urls.Count(u => u.EndsWith("latest.json", StringComparison.Ordinal)));  // the pointer was read once more
        Assert.Equal("""{"id":"lru-cache"}""", Page(Reader(file), 69));
        // The file turns up; the next sync applies it.
        w.Fetcher.Set($"https://files.example.invalid/s/{Pointer.FileHash(r1.Shards["content-05"])}", new FetchResult(200, r1.Shards["content-05"]));
        Assert.IsType<SyncOutcome.Updated>(await client.Sync());  // next sync
        Assert.Equal("""{"id":"changed"}""", Page(Reader(file), 69));
    }

    [Fact]
    public async Task TestAShardWhoseHashDoesNotMatchIsThrownAwayAndNeverApplied()
    {
        using var w = new World();
        var r1 = Release1(w);
        w.Bundle(r1);
        var (client, file) = w.Client();
        file.EnsureUsable();
        r1.Seq = 2;
        var good = w.Content(5, new() { [5] = "two-sum", [69] = "changed" });
        r1.Shards["content-05"] = good;
        w.Publish(r1);
        w.Fetcher.Set($"https://files.example.invalid/s/{Pointer.FileHash(good)}", new FetchResult(200, w.Content(5, new() { [5] = "evil" })));
        Assert.IsType<SyncOutcome.RetryLater>(await client.Sync());  // mismatch
        Assert.Equal("""{"id":"two-sum"}""", Page(Reader(file), 5));  // last good data kept
        Assert.Null(file.Cached(Pointer.FileHash(good)));  // the bad file isn't kept
    }

    [Fact]
    public async Task TestThreeFailedAppliesRebuildCatalogDBFromEveryShardAndLeaveUserDBAlone()
    {
        Assert.SkipWhen(!OperatingSystem.IsWindows() && Environment.IsPrivilegedProcess, "root writes a file whatever its permissions");
        using var w = new World();
        var r1 = Release1(w);
        w.Bundle(r1);
        var (client, file) = w.Client();
        file.EnsureUsable();
        var userDB = w.Scratch.File("user.db");
        var user = UserStore.Open(new UserStoreConfig(w.Scratch.Url, UserSchema.Bundled(), FreeSpace: _ => long.MaxValue));
        user.Database!.Execute("INSERT INTO follow VALUES ('acme')");
        var userBefore = user.Database!.Query("SELECT * FROM follow");
        r1.Seq = 2;
        r1.Shards["core"] = w.Core(QuestionsAnd((71, "new-one", "New One")));
        w.Publish(r1);
        // catalog.db can't be written (damaged permissions stand in for any apply failure).
        if (OperatingSystem.IsWindows()) File.SetAttributes(file.Config.File, FileAttributes.ReadOnly);
        else File.SetUnixFileMode(file.Config.File, UnixFileMode.UserRead | UnixFileMode.GroupRead | UnixFileMode.OtherRead);
        var outcomes = new List<SyncOutcome>();
        for (var i = 0; i < 3; i++) outcomes.Add(await client.Sync());
        Assert.True(outcomes[0] is SyncOutcome.ApplyFailed { Count: 1 } && outcomes[1] is SyncOutcome.ApplyFailed { Count: 2 } && outcomes[2] is SyncOutcome.Rebuilt { Seq: 2 },
            string.Join(", ", outcomes));
        Assert.Equal(4, Reader(file).Database.ScalarInt("SELECT count(*) FROM question"));  // rebuilt with release 2
        Assert.Equal(2, file.Generation);  // readers are told to open the new file
        Assert.Equal(0, client.State().FailedApplies);
        Assert.Equal(userBefore, user.Database!.Query("SELECT * FROM follow"));
        Assert.True(File.Exists(userDB));
    }

    [Fact]
    public void TestARebuildLandsWhileAReaderHoldsCatalogDB()
    {
        using var w = new World();
        var r1 = Release1(w);
        w.Bundle(r1);
        var (_, file) = w.Client();
        file.EnsureUsable();
        var held = Reader(file);  // stays open across the rebuild, as a screen's does
        Assert.Equal(3, held.Database.ScalarInt("SELECT count(*) FROM question"));
        r1.Seq = 2;
        r1.Shards["core"] = w.Core(QuestionsAnd((71, "new-one", "New One")));
        w.Bundle(r1);
        var pointer = file.Config.Bundled!.Pointer(file.Config.Verifier)!;
        file.Rebuild(file.BundledShards(pointer)!);
        Assert.Equal(2, file.Generation);
        // Windows can't replace a file a reader holds, so the rebuild copies into it and the open reader sees the new rows. Elsewhere the
        // move succeeds, the reader keeps the old file, and the new generation tells it to open the new one.
        if (OperatingSystem.IsWindows()) Assert.Equal(4, held.Database.ScalarInt("SELECT count(*) FROM question"));
        Assert.Equal(4, Reader(file).Database.ScalarInt("SELECT count(*) FROM question"));
        Assert.True(file.IsUsable());
        Assert.False(File.Exists(Path.Combine(file.Config.Directory, "catalog.db.new")));
        held.Close();
    }

    [Fact]
    public async Task TestOfflineChangesNothingAndPendingWorkResumes()
    {
        using var w = new World();
        var r1 = Release1(w);
        w.Bundle(r1);
        var (client, file) = w.Client();
        file.EnsureUsable();
        w.Fetcher.Offline = true;
        var held = await client.Sync();
        Assert.Equal<SyncOutcome>(new SyncOutcome.Offline(), held);  // nothing is new, and nothing is said
        r1.Seq = 2;
        r1.Shards["core"] = w.Core(QuestionsAnd((71, "new-one", "New One")));
        w.Publish(r1);
        w.Fetcher.Offline = false;
        Assert.Equal(2, Assert.IsType<SyncOutcome.Updated>(await client.Sync()).Seq);  // back online
        _ = file;
    }

    [Fact]
    public async Task TestTheFallbackIsReadWhenThePrimaryIsDownAndWhenThePointerHasExpired()
    {
        using var w = new World();
        var r1 = Release1(w);
        r1.Expires = UserTime.String(w.Clock.Date.AddSeconds(86_400));
        w.Bundle(r1);
        var (client, file) = w.Client();
        file.EnsureUsable();
        // Primary down, fallback serves seq 2.
        var r2 = Release1(w);
        r2.Seq = 2;
        r2.Shards["core"] = w.Core(QuestionsAnd((71, "new-one", "New One")));
        var (envelope, files) = w.Pointer(r2);
        w.Fetcher.Set("https://backup.example.invalid/files/v1/latest.json", new FetchResult(200, envelope));
        foreach (var (hash, data) in files) w.Fetcher.Set($"https://files.example.invalid/s/{hash}", new FetchResult(200, data));
        Assert.Equal(2, Assert.IsType<SyncOutcome.Updated>(await client.Sync()).Seq);  // fallback
        // The primary keeps serving an old pointer after it expired: the fallback is read too, and the higher seq wins.
        w.Clock.Advance(days: 30);
        w.Publish(r1, etag: "\"stale\"");
        var r3 = r2.Copy();
        r3.Seq = 3;
        r3.Shards["core"] = w.Core(QuestionsAnd((71, "new-one", "New One"), (72, "newer", "Newer")));
        var third = w.Pointer(r3);
        w.Fetcher.Set("https://backup.example.invalid/files/v1/latest.json", new FetchResult(200, third.Envelope));
        foreach (var (hash, data) in third.Files) w.Fetcher.Set($"https://files.example.invalid/s/{hash}", new FetchResult(200, data));
        Assert.Equal(3, Assert.IsType<SyncOutcome.Updated>(await client.Sync()).Seq);  // expired
        Assert.Equal(5, Reader(file).Database.ScalarInt("SELECT count(*) FROM question"));
    }

    // Evidence pair, compatibility, joins

    [Fact]
    public async Task TestEvidenceAppliesAsAPairAndARollbackTakesEffect()
    {
        using var w = new World();
        var r = Release1(w);
        var full1 = w.EvidenceFull([(5, 10), (69, 4)]);
        r.Shards["evidence"] = full1;
        w.Bundle(r);
        var (client, file) = w.Client();
        file.EnsureUsable();
        // Day 2: a delta over the same full file: question 5 changed, 69 untouched.
        var d = r.Copy();
        d.Seq = 2;
        d.Shards["evidence-delta"] = w.EvidenceDelta([(5, 12)], companyReports: 16);
        w.Publish(d);
        var updated = Assert.IsType<SyncOutcome.Updated>(await client.Sync());  // delta
        Assert.Equal(2, updated.Seq);
        Assert.Equal(["evidence", "evidence-delta"], updated.Shards);
        var db = Reader(file).Database;
        Assert.Equal(12, db.ScalarInt("SELECT n_all FROM q_stats WHERE rid = 5"));
        Assert.Equal(4, db.ScalarInt("SELECT n_all FROM q_stats WHERE rid = 69"));
        Assert.Equal(16, db.ScalarInt("SELECT reports FROM c_stats WHERE cid = 11"));
        // Day 3: a new delta that no longer names question 5. A plain delta on top would leave 12; the pair gives the full file's 10.
        var d2 = r.Copy();
        d2.Seq = 3;
        d2.Shards["evidence-delta"] = w.EvidenceDelta([(69, 6)], companyReports: 16);
        w.Publish(d2);
        Assert.Equal(3, Assert.IsType<SyncOutcome.Updated>(await client.Sync()).Seq);  // delta 2
        db = Reader(file).Database;
        Assert.Equal(10, db.ScalarInt("SELECT n_all FROM q_stats WHERE rid = 5"));  // a row the next delta doesn't name goes away
        Assert.Equal(6, db.ScalarInt("SELECT n_all FROM q_stats WHERE rid = 69"));
        // A rollback to a pointer with no delta clears the delta's row.
        var back = r.Copy();
        back.Seq = 4;
        w.Publish(back);
        Assert.Equal(4, Assert.IsType<SyncOutcome.Updated>(await client.Sync()).Seq);  // rollback
        db = Reader(file).Database;
        Assert.Equal(4, db.ScalarInt("SELECT n_all FROM q_stats WHERE rid = 69"));
        Assert.Equal(0, db.ScalarInt("SELECT count(*) FROM shard_state WHERE name = 'evidence-delta'"));
    }

    [Fact]
    public void TestColumnsAndTablesTheAppDoesNotKnowAreSkipped()
    {
        using var w = new World();
        var r = Release1(w);
        // A newer publisher adds a column to question and a whole table to core; this build copies by name and ignores both.
        r.Shards["core"] = w.Shard("core", extra: "CREATE TABLE brand_new (x INTEGER);", fill: db =>
        {
            db.ExecuteScript("ALTER TABLE question ADD COLUMN flavour TEXT;");
            db.Execute("INSERT INTO category VALUES ('dsa', 'DSA', 'code', 1, 1)");
            db.Execute("INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, difficulty, answer, status, modes, flavour) VALUES (5, 'two-sum', 'dsa', 'a', 'a/b', 'Two Sum', 's', 2, 'code', 'verified', 7, 'mint')");
            db.Execute("INSERT INTO brand_new VALUES (1)");
        });
        w.Bundle(r);
        var (_, file) = w.Client();
        file.EnsureUsable();
        var database = Reader(file).Database;
        Assert.Equal("Two Sum", database.ScalarText("SELECT title FROM question WHERE rid = 5"));
        Assert.False(database.TableExists("brand_new"));
    }

    [Fact]
    public void TestAFileMadeBeforeAColumnWasAddedIsMadeAgain()
    {
        using var w = new World();
        w.Bundle(Release1(w));
        var (_, file) = w.Client();
        file.EnsureUsable();
        Assert.True(file.IsUsable());
        var db = new SQLiteDatabase(file.Config.File);
        db.Execute("ALTER TABLE question DROP COLUMN formats");
        db.Close();
        Assert.False(file.IsUsable(), "a read that names the column would fail on this file");
        file.EnsureUsable();
        Assert.True(file.IsUsable());
        var again = Reader(file).Database;
        Assert.Equal(again.ScalarInt("SELECT count(*) FROM question"), again.ScalarInt("SELECT count(*) FROM question WHERE formats IS NULL"));
    }

    [Fact]
    public void TestAShardForAnotherSchemaNumberIsNotApplied()
    {
        using var w = new World();
        var r = Release1(w);
        r.Shards["core"] = w.Shard("core", userVersion: 2);
        w.Bundle(r);
        var (_, file) = w.Client();
        // The bundle is unusable, so an empty catalog.db is made instead of a half-applied one.
        Assert.ThrowsAny<Exception>(() => file.Rebuild(file.BundledShards(Expect.Unwrap(file.Config.Bundled?.Pointer(file.Config.Verifier))) ?? []));
        _ = file;
    }

    [Fact]
    public void TestJoinsReadUserDBAndAFailedAttachLeavesTheRowsWithoutMarks()
    {
        using var w = new World();
        w.Bundle(Release1(w));
        var (_, file) = w.Client();
        file.EnsureUsable();
        var user = UserStore.Open(new UserStoreConfig(w.Scratch.Url, UserSchema.Bundled(), FreeSpace: _ => long.MaxValue));
        user.Database!.Execute("INSERT INTO question_status VALUES ('two-sum', 3, '2026-11-01T09:00:00Z')");
        var joined = Reader(file, user: user.Config.File);
        Assert.True(joined.HasUser);
        var sql = "SELECT q.id, COALESCE(s.status, 0) FROM question q LEFT JOIN u.question_status s ON s.question_id = q.id ORDER BY q.rid";
        Assert.Equal([["two-sum", "3"], ["lru-cache", "0"], ["longest-increasing-subsequence", "0"]],
            joined.Database.Query(sql).Select(r => new[] { r[0].TextValue!, $"{r[1].IntValue!}" }).ToList());
        // The joined connection can't write to user.db.
        Assert.ThrowsAny<Exception>(() => joined.Database.Execute("INSERT INTO u.follow VALUES ('x')"));
        // user.db is damaged: the catalog still opens, with no marks.
        user.Close();
        joined.Close();  // an attached file can't be overwritten on Windows
        File.WriteAllText(user.Config.File, "not a database at all, not even close, really");
        var broken = Reader(file, user: user.Config.File);
        Assert.Equal(3, broken.Database.ScalarInt("SELECT count(*) FROM question"));
        _ = broken.HasUser;
    }

    [Fact]
    public void TestAPageRoundTripsItsBytes()
    {
        using var w = new World();
        w.Bundle(Release1(w));
        var (_, file) = w.Client();
        file.EnsureUsable();
        var r = Reader(file);
        var blob = Expect.Unwrap(r.Database.Scalar("SELECT page FROM question_page WHERE rid = 5").BlobValue);
        Assert.Equal("""{"id":"two-sum"}""", Encoding.UTF8.GetString(blob));
    }

    [Fact]
    public void TestShardRulesKnowEverySectionOfTheFormat()
    {
        var rules = ShardRules.Bundled();
        foreach (var name in new[] { "core", "content-00", "content-63", "evidence", "evidence-delta", "lists", "loops", "feed" }) Assert.True(rules.RuleFor(name) is not null, name);
        Assert.Null(rules.RuleFor("content-64"));
        Assert.Null(rules.RuleFor("something-new"));
        Assert.Equal(37, ShardRules.Bucket("content-37"));
        Assert.Equal("content-07", ShardRules.ContentName(7));
    }
}

public class TrustReviewTests
{
    private static World.Release Release(World w, int seq, byte[]? core = null) =>
        new(seq, new Dictionary<string, byte[]>
        {
            ["core"] = core ?? w.Core(SyncTests.Questions),
            ["content-05"] = w.Content(5, new() { [5] = "two-sum", [69] = "lru-cache" }),
            ["evidence"] = w.EvidenceFull([(5, 10)]),
            ["lists"] = w.Shard("lists"), ["loops"] = w.Shard("loops"), ["feed"] = w.Shard("feed"),
        });

    [Fact]
    public async Task TestNoCatalogNoStateAndAnOlderServedPointerThanTheBundleIsNeverApplied()
    {
        using var w = new World();
        w.Bundle(Release(w, 7));
        w.Publish(Release(w, 3, core: w.Core([(5, "evil", "Evil")])));
        var (client, file) = w.Client();
        var outcome = await client.Sync();  // no catalog.db yet, no sync-state.json
        Assert.IsType<SyncOutcome.Unusable>(outcome);
        Assert.Equal(7, client.State().Floor);
        Assert.Equal("Two Sum", file.OpenReader(null).Database.ScalarText("SELECT title FROM question WHERE rid = 5"));
    }

    [Fact]
    public async Task TestALostStateFileNeverLowersTheFloorBelowTheBundle()
    {
        using var w = new World();
        w.Bundle(Release(w, 9));
        var (client, file) = w.Client();
        file.EnsureUsable();
        File.WriteAllText(file.Config.StateFile, "not json");
        w.Publish(Release(w, 4));
        Assert.IsType<SyncOutcome.Unusable>(await client.Sync());  // replay
        Assert.Equal(9, client.State().Floor);
    }

    [Fact]
    public async Task TestARescuePointerBelowTheFloorIsAcceptedOnlyWhileItIsUnexpired()
    {
        using var w = new World();
        w.Bundle(Release(w, 8));
        var (client, file) = w.Client();
        file.EnsureUsable();
        var back = Release(w, 3);
        back.Key = w.RescueKey; back.KeyID = "rescue-1";
        back.Expires = UserTime.String(w.Clock.Date.AddSeconds(-60));
        w.Publish(back, etag: "\"rescue-old\"");
        Assert.IsType<SyncOutcome.Unusable>(await client.Sync());  // expired rescue
        Assert.Equal(8, client.State().Floor);
        back.Expires = UserTime.String(w.Clock.Date.AddSeconds(3600));
        w.Publish(back, etag: "\"rescue-live\"");
        var live = await client.Sync();
        Assert.Equal<SyncOutcome>(new SyncOutcome.UpToDate(3), live);  // the same data under a lower seq
        Assert.Equal(3, client.State().Floor);
    }

    [Fact]
    public async Task TestAPointerWithABadHashIsRefused()
    {
        using var w = new World();
        w.Bundle(Release(w, 1));
        var (client, _) = w.Client();
        var r = Release(w, 2);
        var (envelope, _) = w.Pointer(r);
        var @object = Json.Object(envelope);
        // Re-sign a payload whose core hash is a path.
        var payload = Json.Object(Encoding.UTF8.GetBytes(((System.Text.Json.JsonElement)@object["payload"]!).GetString()!));
        var shards = Json.Object(Encoding.UTF8.GetBytes(((System.Text.Json.JsonElement)payload["shards"]!).GetRawText()));
        shards["core"] = new Dictionary<string, object?> { ["h"] = "../../etc/passwd0000000000000000", ["bytes"] = 10 };
        payload["shards"] = shards;
        var text = Json.Sorted(payload);
        @object["payload"] = text;
        @object["sig"] = Convert.ToBase64String(w.PrimaryKey.Signature(Encoding.UTF8.GetBytes("opengrind-latest-v1\n" + text)));
        w.Fetcher.Set("https://files.example.invalid/v1/latest.json", new FetchResult(200, Encoding.UTF8.GetBytes(Json.Sorted(@object))));
        Assert.IsType<SyncOutcome.Unusable>(await client.Sync());  // path in a hash
        r.Seq = 2;
    }

    [Fact]
    public async Task TestADeltaThatDoesNotNameTheFullShardIsLeftOut()
    {
        using var w = new World();
        var r = Release(w, 1);
        w.Bundle(r);
        var (client, file) = w.Client();
        file.EnsureUsable();
        r.Seq = 2;
        r.Shards["evidence-delta"] = w.EvidenceDelta([(5, 99)], companyReports: 1);
        r.Base = new string('0', 32);  // names some other full file
        w.Publish(r);
        _ = await client.Sync();
        Assert.Equal(10, file.OpenReader(null).Database.ScalarInt("SELECT n_all FROM q_stats WHERE rid = 5"));  // the delta was not applied
    }

    [Fact]
    public void TestTheUpdateStatusReadsMinAndLatest()
    {
        using var w = new World();
        w.Bundle(Release(w, 1));  // apps.windows min and latest are 1.0.0
        var (client, file) = w.Client();
        file.EnsureUsable();
        Assert.Equal<SyncClient.UpdateStatus>(new SyncClient.UpdateStatus.Current(), client.GetUpdateStatus());
    }
}

public class OutboxReviewTests
{
    private static (Outbox, SQLiteDatabase, Scratch, Clock) Box()
    {
        Scratch scratch = new();
        Clock clock = new();
        var store = UserStore.Open(new UserStoreConfig(scratch.Url, UserSchema.Bundled(), FreeSpace: _ => long.MaxValue));
        return (new Outbox(store.Database!, clock.Now), store.Database!, scratch, clock);
    }

    private static Func<OutboxItem, Task<OutboxResult>> Always(OutboxResult result) => _ => Task.FromResult(result);

    [Fact]
    public void TestARejectedEnqueueThrowsAndIsNeverReportedAsQueued()
    {
        var (outbox, _, scratch, _) = Box();
        using var _scratch = scratch;
        Assert.True(outbox.Enqueue("a", "tap", null, "{}"));
        Assert.False(outbox.Enqueue("a", "tap", null, "{}"));  // already queued
        Assert.ThrowsAny<Exception>(() => outbox.Enqueue("b", "tap", null, "not json"));  // the table's CHECK refuses it
        Assert.Equal(1, outbox.Count);
    }

    [Fact]
    public async Task TestNoSessionDoesNotInflateTriesAndReleaseAllStartsTheBackoffAgain()
    {
        var (outbox, _, scratch, clock) = Box();
        using var _scratch = scratch;
        outbox.Enqueue("a", "tap", null, "{}");
        for (var i = 0; i < 5; i++) { clock.Advance(hours: 1); await outbox.Flush(["tap"], Always(new OutboxResult.SignInNeeded())); }
        Assert.Equal(0, outbox.Items()[0].Tries);
        clock.Advance(hours: 1);
        await outbox.Flush(["tap"], Always(new OutboxResult.RetryLater()));
        clock.Advance(days: 1);
        await outbox.Flush(["tap"], Always(new OutboxResult.RetryLater()));
        Assert.Equal(2, outbox.Items()[0].Tries);
        outbox.ReleaseAll();
        Assert.Equal(0, outbox.Items()[0].Tries);
    }
}
