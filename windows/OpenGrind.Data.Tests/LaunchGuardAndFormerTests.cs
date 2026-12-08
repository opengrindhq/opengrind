namespace OpenGrind.Data.Tests;

public class LaunchGuardTests
{
    private static LaunchGuard GuardFor(Scratch scratch, string version = "1.0.0") => new(scratch.File("launch-state.json"), version);

    [Fact]
    public void TestACrashLoopReachesTheBundledCatalogAtTwoAndTheRecoveryScreenAtThree()
    {
        using var scratch = new Scratch();
        var decisions = new List<LaunchGuard.Decision>();
        for (var i = 0; i < 5; i++) decisions.Add(GuardFor(scratch).Begin().Decision);  // none reaches the first screen
        Assert.Equal([LaunchGuard.Decision.Normal, LaunchGuard.Decision.Normal, LaunchGuard.Decision.BundledCatalog, LaunchGuard.Decision.Recovery, LaunchGuard.Decision.Recovery], decisions);
    }

    [Fact]
    public void TestReachingTheFirstScreenResetsTheCount()
    {
        using var scratch = new Scratch();
        _ = GuardFor(scratch).Begin();
        _ = GuardFor(scratch).Begin();
        var third = GuardFor(scratch);
        Assert.Equal(LaunchGuard.Decision.BundledCatalog, third.Begin().Decision);
        third.ReachedFirstScreen();
        Assert.Equal(LaunchGuard.Decision.Normal, GuardFor(scratch).Begin().Decision);
    }

    [Fact]
    public void TestTheStepItStoppedAtIsRemembered()
    {
        using var scratch = new Scratch();
        var first = GuardFor(scratch);
        _ = first.Begin();
        first.Step("opening-catalog");
        Assert.Equal("opening-catalog", GuardFor(scratch).Begin().PreviousStep);
    }

    [Fact]
    public void TestRecoveryKeepsTheFailingStepHoweverOftenItIsOpened()
    {
        using var scratch = new Scratch();
        for (var i = 0; i < 3; i++) { var g = GuardFor(scratch); _ = g.Begin(); g.Step("opening-catalog"); }  // three launches stopped there
        for (var i = 0; i < 5; i++)
        {
            var g = GuardFor(scratch);
            var launch = g.Begin();
            Assert.Equal(LaunchGuard.Decision.Recovery, launch.Decision);
            Assert.Equal("opening-catalog", launch.PreviousStep);
            g.Step("updater");  // the recovery launch's own steps must not overwrite what the failing launches reported
        }
    }

    [Fact]
    public void TestANewVersionGetsAFreshStart()
    {
        using var scratch = new Scratch();
        for (var i = 0; i < 4; i++) _ = GuardFor(scratch).Begin();
        Assert.Equal(LaunchGuard.Decision.Recovery, GuardFor(scratch).Begin().Decision);
        Assert.Equal(LaunchGuard.Decision.Normal, GuardFor(scratch, version: "1.0.1").Begin().Decision);  // the fix gets a try
    }

    [Fact]
    public void TestAnUnreadableFileCountsAsNoCrashes()
    {
        using var scratch = new Scratch();
        File.WriteAllText(scratch.File("launch-state.json"), "{not json");
        Assert.Equal(LaunchGuard.Decision.Normal, GuardFor(scratch).Begin().Decision);
    }
}

public class FormerIDTests : IDisposable
{
    private readonly List<Scratch> retained = [];

    private UserStore Store()
    {
        var scratch = new Scratch();
        retained.Add(scratch);
        return UserStore.Open(new UserStoreConfig(scratch.Url, UserSchema.Bundled(), FreeSpace: _ => long.MaxValue));
    }

    public void Dispose()
    {
        foreach (var scratch in retained) scratch.Dispose();
    }

    private static List<string> Ids(SQLiteDatabase db, string sql) => db.Query(sql).Select(r => r[0].TextValue).OfType<string>().ToList();

    [Fact]
    public void TestProgressUnderAFormerIDReadsBackOnTheKeptQuestion()
    {
        var store = Store();
        var db = Expect.Unwrap(store.Database);
        db.ExecuteScript("""
            INSERT INTO mark VALUES ('old', 'solved', '2026-11-01T09:00:00Z');
            INSERT INTO question_status VALUES ('old', 3, '2026-11-01T09:00:00Z');
            INSERT INTO attempt VALUES ('s1', 'old', 'practice', '2026-11-01T08:00:00Z', NULL, NULL, NULL, NULL);
            INSERT INTO my_list VALUES ('l1', 'L', NULL, '2026-11-01T08:00:00Z');
            INSERT INTO my_list_item VALUES ('l1', 0, 'old', NULL, NULL);
            INSERT INTO draft VALUES (1, '{"rounds":[{"questions":[{"id":"old"}]}]}');
            INSERT INTO my_tap VALUES ('old', 'acme', '2026-10', NULL, NULL, NULL, '2026-11-01T09:00:00Z');
            """);
        Assert.True(store.Repoint(new() { ["old"] = "kept" }) > 0);
        Assert.Equal([["kept", "solved"]], db.Query("SELECT question_id, status FROM mark").Select(r => new[] { r[0].TextValue!, r[1].TextValue! }).ToList());
        Assert.Equal(["kept"], Ids(db, "SELECT question_id FROM question_status"));
        Assert.Equal(["kept"], Ids(db, "SELECT question_id FROM attempt"));
        Assert.Equal(["kept"], Ids(db, "SELECT question_id FROM my_list_item"));
        Assert.Equal(["kept"], Ids(db, "SELECT question_id FROM my_tap"));
        Assert.Contains("\"kept\"", db.ScalarText("SELECT body FROM draft")!);
        // A second run changes nothing.
        var before = Fixtures.Dump(db);
        Assert.Equal(0, store.Repoint(new() { ["old"] = "kept" }));
        Assert.Equivalent(before, Fixtures.Dump(db), strict: true);
    }

    [Fact]
    public void TestWhenBothIdsHaveProgressEveryAttemptStaysAndTheBetterStatusWins()
    {
        var store = Store();
        var db = Expect.Unwrap(store.Database);
        db.ExecuteScript("""
            INSERT INTO mark VALUES ('old', 'solved', '2026-11-01T09:00:00Z'), ('kept', 'attempted', '2026-11-05T09:00:00Z');
            INSERT INTO question_status VALUES ('old', 3, '2026-11-01T09:00:00Z'), ('kept', 1, NULL);
            INSERT INTO attempt VALUES ('s1', 'old', 'practice', '2026-11-01T08:00:00Z', NULL, NULL, NULL, NULL), ('s2', 'kept', 'learn', '2026-11-05T08:00:00Z', NULL, NULL, NULL, NULL);
            INSERT INTO my_list VALUES ('l1', 'L', NULL, '2026-11-01T08:00:00Z');
            INSERT INTO my_list_item VALUES ('l1', 0, 'old', NULL, NULL), ('l1', 1, 'x', NULL, NULL), ('l1', 2, 'kept', NULL, NULL);
            """);
        _ = store.Repoint(new() { ["old"] = "kept" });
        Assert.Equal([["kept", "solved"]], db.Query("SELECT question_id, status FROM mark").Select(r => new[] { r[0].TextValue!, r[1].TextValue! }).ToList());  // the better status
        Assert.Single(db.Query("SELECT status, last_solved FROM question_status"));
        Assert.Equal(3, db.ScalarInt("SELECT status FROM question_status WHERE question_id = 'kept'"));
        Assert.Equal("2026-11-01T09:00:00Z", db.ScalarText("SELECT last_solved FROM question_status WHERE question_id = 'kept'"));
        Assert.Equal(2, db.ScalarInt("SELECT count(*) FROM attempt WHERE question_id = 'kept'"));  // every attempt is kept
        Assert.Equal(["kept", "x"], Ids(db, "SELECT question_id FROM my_list_item ORDER BY pos"));  // one item for the question
    }

    [Fact]
    public void TestAChainOfMergesLandsOnTheLastKeptQuestion()
    {
        var store = Store();
        var db = Expect.Unwrap(store.Database);
        db.Execute("INSERT INTO mark VALUES ('a', 'solved', '2026-11-01T09:00:00Z')");
        _ = store.Repoint(new() { ["a"] = "b", ["b"] = "c" });
        Assert.Equal(["c"], Ids(db, "SELECT question_id FROM mark"));
    }

    [Fact]
    public void TestAFormerIDThatArrivesLaterMapsTheSameWay()
    {
        var store = Store();
        var db = Expect.Unwrap(store.Database);
        _ = store.Repoint(new() { ["old"] = "kept" });
        db.Execute("INSERT INTO mark VALUES ('old', 'attempted', '2026-11-06T09:00:00Z')");  // an old outbox or shard brings it back
        _ = store.Repoint(new() { ["old"] = "kept" });
        Assert.Equal(["kept"], Ids(db, "SELECT question_id FROM mark"));
    }
}

public class ImportGuardTests
{
    [Fact]
    public void TestASlowImportIsNotCountedAsCrashesAndGivesUpAfterThreeUnfinishedTries()
    {
        using var scratch = new Scratch();
        var guardian = new LaunchGuard(scratch.File("launch-state.json"), "1.0.0");
        for (var attempt = 1; attempt <= 4; attempt++)
        {
            Assert.Equal(LaunchGuard.Decision.Normal, guardian.Begin().Decision);  // never recovery while importing
            Assert.Equal(attempt, guardian.BeginImport());  // force-quit before it finished
        }
        Assert.True(4 > LaunchGuard.ImportTries);
        guardian.ImportFinished();
        Assert.Equal(1, guardian.BeginImport());
    }
}
