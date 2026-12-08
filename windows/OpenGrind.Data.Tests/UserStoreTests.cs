namespace OpenGrind.Data.Tests;

public class UserStoreTests
{
    private readonly Clock clock = new();

    private UserStoreConfig Config(Scratch scratch, UserSchema? schema = null, long? space = null) =>
        new(scratch.Url, schema ?? UserSchema.Bundled(), clock.Now, _ => space ?? long.MaxValue) { KeepPreMigration = 3 };

    private static List<string> Names(string folder) => Directory.GetFileSystemEntries(folder).Select(p => Path.GetFileName(p)).Order(StringComparer.Ordinal).ToList();

    /// The schema one version on from this build's, as the next release might add to it.
    public static UserSchema NextSchema()
    {
        var now = UserSchema.Bundled();
        var number = now.Version + 1;
        var sql = now.CreateSQL.Replace($"PRAGMA user_version = {now.Version};", $"PRAGMA user_version = {number};");
        sql += "\nCREATE TABLE note (question_id TEXT PRIMARY KEY, body TEXT NOT NULL) STRICT, WITHOUT ROWID;\n";
        sql = sql.Replace("CREATE TABLE follow (company_id TEXT PRIMARY KEY) STRICT, WITHOUT ROWID;", "CREATE TABLE follow (company_id TEXT PRIMARY KEY, since TEXT) STRICT, WITHOUT ROWID;");
        var steps = new Dictionary<int, List<string>>(now.Steps)
        {
            [now.Version] =
            [
                "CREATE TABLE note (question_id TEXT PRIMARY KEY, body TEXT NOT NULL) STRICT, WITHOUT ROWID",
                "ALTER TABLE follow ADD COLUMN since TEXT",
            ],
        };
        return new UserSchema(number, sql, steps);
    }

    // Fresh files

    [Fact]
    public void TestNewDatabaseHasTheSchemaAndIsMarkedNew()
    {
        using var scratch = new Scratch();
        var store = UserStore.Open(Config(scratch));
        Assert.Equal(UserMode.ReadWrite, store.Mode);
        Assert.True(store.IsNew);
        Assert.Empty(store.Notices);
        var db = Expect.Unwrap(store.Database);
        Assert.Equal(UserSchema.Bundled().Version, db.UserVersion);
        Assert.Equal(UserSchema.ApplicationID, db.ApplicationID);
        Assert.Equal(21, db.TableNames().Count);
        // Strict: a wrong type is refused, a CHECK is enforced.
        Assert.ThrowsAny<Exception>(() => db.Execute("INSERT INTO mark VALUES ('q', 'bogus', '2026-11-01T09:00:00Z')"));
        Assert.ThrowsAny<Exception>(() => db.Execute("INSERT INTO mark VALUES ('q', 'solved', 'yesterday')"));
    }

    [Fact]
    public void TestReopeningKeepsRowsAndIsNotNew()
    {
        using var scratch = new Scratch();
        var first = UserStore.Open(Config(scratch));
        first.Database!.Execute("INSERT INTO follow VALUES ('acme')");
        first.Close();
        var second = UserStore.Open(Config(scratch));
        Assert.False(second.IsNew);
        Assert.Equal(1, second.Database?.ScalarInt("SELECT count(*) FROM follow"));
    }

    [Fact]
    public void TestAnEmptyFileCountsAsNew()
    {
        using var scratch = new Scratch();
        File.WriteAllBytes(scratch.File("user.db"), []);
        var store = UserStore.Open(Config(scratch));
        Assert.True(store.IsNew);
        Assert.Equal(UserMode.ReadWrite, store.Mode);
    }

    // Newer file

    [Fact]
    public void TestANewerFileOpensReadOnlyAndNothingIsWritten()
    {
        using var scratch = new Scratch();
        var next = NextSchema();
        var newer = UserStore.Open(Config(scratch, schema: next));
        newer.Database!.Execute("INSERT INTO follow (company_id) VALUES ('acme')");
        newer.Close();
        var before = File.ReadAllBytes(scratch.File("user.db"));
        var backupsBefore = Names(scratch.File("backups"));

        var old = UserStore.Open(Config(scratch));  // an app that only knows the version before
        Assert.Equal(UserMode.ReadOnly, old.Mode);
        Assert.False(old.CanWrite);
        Assert.Equal([new UserNotice.NewerThanApp(UserSchema.Bundled().Version + 1, UserSchema.Bundled().Version)], old.Notices);
        Assert.Equal(1, old.Database?.ScalarInt("SELECT count(*) FROM follow"));  // progress still shows
        Assert.ThrowsAny<Exception>(() => old.Database!.Execute("INSERT INTO follow (company_id) VALUES ('other')"));
        Assert.Equal(0, old.Repoint(new() { ["a"] = "b" }));  // no write path runs
        old.Close();
        Assert.Equal(before, File.ReadAllBytes(scratch.File("user.db")));  // the file is byte for byte as it was
        Assert.Equal(backupsBefore, Names(scratch.File("backups")));  // no snapshot is taken either
    }

    [Fact]
    public void TestANewerFileIsLeftAloneEvenIfItAlsoLooksDamaged()
    {
        using var scratch = new Scratch();
        var newer = UserStore.Open(Config(scratch, schema: NextSchema()));
        for (var i = 0; i < 400; i++) newer.Database!.Execute("INSERT INTO follow (company_id) VALUES (?)", SQLValue.T($"company-{i}"));
        newer.Close();
        var bytes = File.ReadAllBytes(scratch.File("user.db"));
        for (var i = 4096; i < 4096 + 2000; i++) bytes[i] = 0xFF;
        File.WriteAllBytes(scratch.File("user.db"), bytes);
        var old = UserStore.Open(Config(scratch));
        Assert.Equal(UserMode.ReadOnly, old.Mode);  // it's the newer app's file to repair, not this one's
        Assert.Equal([new UserNotice.NewerThanApp(UserSchema.Bundled().Version + 1, UserSchema.Bundled().Version)], old.Notices);
        Assert.DoesNotContain(Names(scratch.Url), n => n.StartsWith("user.db.damaged", StringComparison.Ordinal));
        Assert.Equal(bytes, File.ReadAllBytes(scratch.File("user.db")));
    }

    private sealed class Boom : Exception;

    [Fact]
    public async Task TestTwoThreadsNeverShareATransaction()
    {
        using var scratch = new Scratch();
        var store = UserStore.Open(Config(scratch));
        var db = Expect.Unwrap(store.Database);
        var tasks = new List<Task>();
        for (var round = 0; round < 20; round++)
        {
            var r = round;
            tasks.Add(Task.Run(() =>
            {
                // One thread rolls back; the other must still keep everything it wrote.
                try
                {
                    db.Transaction(() =>
                    {
                        db.Execute("INSERT OR IGNORE INTO follow VALUES (?)", SQLValue.T($"rolled-back-{r}"));
                        throw new Boom();
                    });
                }
                catch { }
            }, TestContext.Current.CancellationToken));
            tasks.Add(Task.Run(() =>
            {
                try { db.Transaction(() => db.Execute("INSERT OR IGNORE INTO follow VALUES (?)", SQLValue.T($"kept-{r}"))); } catch { }
            }, TestContext.Current.CancellationToken));
        }
        await Task.WhenAll(tasks);
        Assert.Equal(20, db.ScalarInt("SELECT count(*) FROM follow WHERE company_id LIKE 'kept-%'"));
        Assert.Equal(0, db.ScalarInt("SELECT count(*) FROM follow WHERE company_id LIKE 'rolled-back-%'"));
    }

    // Damage

    [Fact]
    public void TestADamagedFileIsSetAsideAndTheNewestGoodSnapshotComesBack()
    {
        using var scratch = new Scratch();
        var first = UserStore.Open(Config(scratch));
        first.Database!.Execute("INSERT INTO follow VALUES ('day-one')");
        first.Close();  // a daily snapshot was taken at open, before the insert
        clock.Advance(days: 1);
        var second = UserStore.Open(Config(scratch));
        second.Database!.Execute("INSERT INTO follow VALUES ('day-two')");
        second.Close();
        clock.Advance(days: 1);
        // The file is damaged between launches.
        File.WriteAllText(scratch.File("user.db"), "this is not a database at all, but it is longer than a header");

        var third = UserStore.Open(Config(scratch));
        Assert.Equal(UserMode.ReadWrite, third.Mode);
        var restored = Assert.IsType<UserNotice.RestoredFromSnapshot>(third.Notices.FirstOrDefault());
        Assert.Equal("2026-11-09T10:00:00Z", UserTime.String(restored.Date));  // the newest good snapshot is the one taken on day two's open
        Assert.StartsWith("user.db.damaged-", restored.DamagedFile);
        Assert.True(File.Exists(scratch.File(restored.DamagedFile)), "never deleted");
        // The snapshot of day two was taken before 'day-two' was inserted, so it holds day-one only.
        Assert.Equal(["day-one"], third.Database?.Query("SELECT company_id FROM follow").Select(r => r[0].TextValue).OfType<string>().ToList());
    }

    [Fact]
    public void TestADamagedSnapshotIsSkipped()
    {
        using var scratch = new Scratch();
        var first = UserStore.Open(Config(scratch));
        first.Database!.Execute("INSERT INTO follow VALUES ('keep')");
        first.Close();
        clock.Advance(days: 1);
        var second = UserStore.Open(Config(scratch));
        second.Close();
        // Break the newest snapshot.
        var newest = second.Snapshots().MaxBy(s => s.Date)!;
        File.WriteAllText(newest.Url, "garbage garbage garbage garbage garbage garbage");
        File.WriteAllText(scratch.File("user.db"), "garbage");
        clock.Advance(days: 1);
        var store = UserStore.Open(Config(scratch));
        var restored = Assert.IsType<UserNotice.RestoredFromSnapshot>(store.Notices.FirstOrDefault());
        Assert.Equal("2026-11-08T10:00:00Z", UserTime.String(restored.Date));  // the older, good one
    }

    [Fact]
    public void TestDamageWithNoSnapshotStartsFreshAndKeepsTheDamagedFile()
    {
        using var scratch = new Scratch();
        File.WriteAllText(scratch.File("user.db"), "garbage garbage garbage garbage garbage garbage");
        var store = UserStore.Open(Config(scratch));
        var damaged = Assert.IsType<UserNotice.DamagedNoSnapshot>(store.Notices.FirstOrDefault());
        Assert.True(File.Exists(scratch.File(damaged.DamagedFile)));
        Assert.Equal(UserMode.ReadWrite, store.Mode);
        Assert.True(store.IsNew, "empty, so the old files may be imported again");
    }

    [Fact]
    public void TestADatabaseThatFailsItsQuickCheckCountsAsDamaged()
    {
        using var scratch = new Scratch();
        var first = UserStore.Open(Config(scratch));
        for (var i = 0; i < 400; i++) first.Database!.Execute("INSERT INTO follow VALUES (?)", SQLValue.T($"company-{i}"));
        first.Close();
        var bytes = File.ReadAllBytes(scratch.File("user.db"));
        Assert.True(bytes.Length > 8192);
        for (var i = 4096; i < 4096 + 2000; i++) bytes[i] = 0xFF;  // overwrite a page after the header
        File.WriteAllBytes(scratch.File("user.db"), bytes);
        clock.Advance(days: 1);
        var store = UserStore.Open(Config(scratch));
        Assert.True(store.Notices.Any(n => n is UserNotice.RestoredFromSnapshot) || store.Notices.Any(n => n is UserNotice.DamagedNoSnapshot), string.Join(", ", store.Notices));
        Assert.Equal(UserMode.ReadWrite, store.Mode);
        Assert.Null(store.Database?.QuickCheck());
    }

    // Snapshots

    [Fact]
    public void TestDailySnapshotsKeepSevenAndTakeOnePerDay()
    {
        using var scratch = new Scratch();
        for (var i = 0; i < 10; i++)
        {
            UserStore.Open(Config(scratch)).Close();
            clock.Advance(days: 1);
        }
        var again = UserStore.Open(Config(scratch));
        var daily = again.Snapshots().Where(s => s.IsDaily).ToList();
        Assert.Equal(7, daily.Count);
        // Opening twice in one day adds nothing.
        again.Close();
        var more = UserStore.Open(Config(scratch));
        Assert.Equal(7, more.Snapshots().Count(s => s.IsDaily));
    }

    [Fact]
    public void TestNoSnapshotWhenTheDiskIsNearlyFull()
    {
        using var scratch = new Scratch();
        var store = UserStore.Open(Config(scratch, space: 1_000_000));
        Assert.Empty(store.Snapshots());
        Assert.Equal(UserMode.ReadWrite, store.Mode);  // the app still opens
    }

    // Upgrades

    [Fact]
    public void TestUpgradeRunsInOneTransactionAfterASnapshotAndKeepsRows()
    {
        using var scratch = new Scratch();
        Fixtures.MakeUserDB(scratch.File("user.db"), Fixtures.UserVersions()[0].Url);
        var next = NextSchema();
        var store = UserStore.Open(Config(scratch, schema: next));
        Assert.Equal(UserMode.ReadWrite, store.Mode);
        Assert.Empty(store.Notices);
        Assert.Equal(next.Version, store.Database?.UserVersion);
        Assert.True(store.Database!.TableExists("note"));
        var pre = store.Snapshots().Where(s => !s.IsDaily).ToList();
        Assert.Single(pre);  // a snapshot of the old file was taken
        var snap = new SQLiteDatabase(pre[0].Url, readOnly: true);
        Assert.Equal(1, snap.UserVersion);
        Assert.Equal(3, snap.ScalarInt("SELECT count(*) FROM mark"));
    }

    [Fact]
    public void TestAFailedUpgradeLeavesTheOldFileAndSetsProgressAside()
    {
        using var scratch = new Scratch();
        Fixtures.MakeUserDB(scratch.File("user.db"), Fixtures.UserVersions()[0].Url);
        var before = File.ReadAllBytes(scratch.File("user.db"));
        var failing = Config(scratch, schema: NextSchema());
        failing.FailMigrationAfterStatements = 1;  // the first statement ran, the second didn't: a crash between them
        var store = UserStore.Open(failing);
        Assert.Equal(UserMode.Unavailable, store.Mode);
        Assert.Null(store.Database);
        Assert.IsType<UserNotice.MigrationFailed>(store.Notices.FirstOrDefault());
        store.Close();
        Assert.Equal(before, File.ReadAllBytes(scratch.File("user.db")));  // rolled back to the byte
        // The next launch tries again, and works.
        var retry = UserStore.Open(Config(scratch, schema: NextSchema()));
        Assert.Equal(UserMode.ReadWrite, retry.Mode);
        Assert.Equal(NextSchema().Version, retry.Database?.UserVersion);
    }

    [Fact]
    public void TestAPowerCutMidUpgradeLeavesTheOldDatabase()
    {
        using var scratch = new Scratch();
        var live = scratch.File("user.db");
        Fixtures.MakeUserDB(live, Fixtures.UserVersions()[0].Url);
        // Start the upgrade by hand and copy the files while the transaction is open: what a power cut would leave.
        var db = new SQLiteDatabase(live);
        db.Execute("BEGIN IMMEDIATE");
        db.Execute("CREATE TABLE note (question_id TEXT PRIMARY KEY, body TEXT NOT NULL) STRICT, WITHOUT ROWID");
        db.Execute("ALTER TABLE follow ADD COLUMN since TEXT");
        db.SetUserVersion(2);
        for (var i = 0; i < 300; i++) db.Execute("INSERT INTO note VALUES (?, 'x')", SQLValue.T($"q{i}"));
        using var crashed = new Scratch();
        foreach (var suffix in new[] { "", "-journal" })
        {
            var source = live + suffix;
            if (File.Exists(source)) File.Copy(source, crashed.File("user.db" + suffix));
        }
        db.Execute("ROLLBACK");
        db.Close();
        var recovered = new SQLiteDatabase(crashed.File("user.db"));
        Assert.Equal(1, recovered.UserVersion);
        Assert.False(recovered.TableExists("note"));
        Assert.Equal(3, recovered.ScalarInt("SELECT count(*) FROM mark"));
        Assert.Null(recovered.QuickCheck());
    }

    [Fact]
    public void TestNoRoomForTheSnapshotMeansNoUpgradeAndReadOnlyProgress()
    {
        using var scratch = new Scratch();
        Fixtures.MakeUserDB(scratch.File("user.db"), Fixtures.UserVersions()[0].Url);
        var before = File.ReadAllBytes(scratch.File("user.db"));
        var store = UserStore.Open(Config(scratch, schema: NextSchema(), space: 1_000));
        Assert.Equal(UserMode.ReadOnly, store.Mode);
        Assert.IsType<UserNotice.NotEnoughSpace>(store.Notices.FirstOrDefault());
        Assert.Equal(3, store.Database?.ScalarInt("SELECT count(*) FROM mark"));
        Assert.ThrowsAny<Exception>(() => store.Database!.Execute("DELETE FROM mark"));
        store.Close();
        Assert.Equal(before, File.ReadAllBytes(scratch.File("user.db")));
    }

    [Fact]
    public void TestAnUpgradeThatIsNotAdditiveIsRefused()
    {
        using var scratch = new Scratch();
        Fixtures.MakeUserDB(scratch.File("user.db"), Fixtures.UserVersions()[0].Url);
        var bad = NextSchema();
        bad.Steps[bad.Version - 1] = ["ALTER TABLE follow RENAME COLUMN company_id TO company"];
        var before = File.ReadAllBytes(scratch.File("user.db"));
        var store = UserStore.Open(Config(scratch, schema: bad));
        Assert.Equal(UserMode.Unavailable, store.Mode);
        var failed = Assert.IsType<UserNotice.MigrationFailed>(store.Notices.FirstOrDefault());
        Assert.True(failed.Reason.Contains("not additive") || failed.Reason.Contains("changed"), failed.Reason);
        store.Close();
        Assert.Equal(before, File.ReadAllBytes(scratch.File("user.db")));
    }

    [Fact]
    public void TestAnUpgradeThatMissesTheCurrentSchemaIsRefused()
    {
        using var scratch = new Scratch();
        Fixtures.MakeUserDB(scratch.File("user.db"), Fixtures.UserVersions()[0].Url);
        var next = NextSchema();
        var forgetful = next with { Steps = new Dictionary<int, List<string>>(next.Steps) };
        forgetful.Steps[next.Version - 1] = ["CREATE TABLE note (question_id TEXT PRIMARY KEY, body TEXT NOT NULL) STRICT, WITHOUT ROWID"];
        var store = UserStore.Open(Config(scratch, schema: forgetful));
        Assert.Equal(UserMode.Unavailable, store.Mode);  // the step list and user.sql must agree
    }

    [Fact]
    public void TestMissingStepIsAFailureNotACrash()
    {
        using var scratch = new Scratch();
        Fixtures.MakeUserDB(scratch.File("user.db"), Fixtures.UserVersions()[0].Url);
        var next = NextSchema();
        var store = UserStore.Open(Config(scratch, schema: new UserSchema(next.Version, next.CreateSQL, [])));
        Assert.Equal(UserMode.Unavailable, store.Mode);
        Assert.IsType<UserNotice.MigrationFailed>(store.Notices.FirstOrDefault());
    }

    // The upgrade-path set

    /// A sample database from every released version must upgrade to this build's schema with every row reading back the same.
    /// A release that only works on a fresh install fails here. The set starts at version 1.
    [Fact]
    public void TestEveryReleasedVersionUpgradesWithProgressUnchanged()
    {
        var versions = Fixtures.UserVersions();
        Assert.True(versions.Count > 0, "the set starts at version 1");
        Assert.Equal(1, versions.First().Version);
        foreach (var sample in versions)
        {
            using var scratch = new Scratch();
            Fixtures.MakeUserDB(scratch.File("user.db"), sample.Url);
            var original = new SQLiteDatabase(scratch.File("user.db"));
            Assert.Equal(sample.Version, original.UserVersion);  // the sample names its own version
            var expected = Fixtures.Dump(original);
            original.Close();

            var schema = UserSchema.Bundled();
            var store = UserStore.Open(Config(scratch, schema: schema));
            Assert.True(store.Mode == UserMode.ReadWrite, $"v{sample.Version}: {string.Join(", ", store.Notices)}");
            Assert.Empty(store.Notices);
            var db = Expect.Unwrap(store.Database);
            Assert.Equal(schema.Version, db.UserVersion);
            // Same rows, read by the old file's own columns.
            var reference = new SQLiteDatabase(scratch.File("reference.db"), create: true);
            reference.ExecuteScript(File.ReadAllText(sample.Url));
            var now = Fixtures.Dump(db, reference);
            Assert.Equivalent(expected, now, strict: true);  // progress reads back the same
            // And the result has the current schema.
            var fresh = schema.MakeEmpty();
            Assert.Empty(SchemaGuard.DifferencesFromFresh(db, fresh));
        }
    }

    [Fact]
    public void TestAFileAtVersionThreeUpgradesWithStoryDraftsAddedAndItsRowsKept()
    {
        using var scratch = new Scratch();
        var schema = UserSchema.Bundled();
        // What the version before this one wrote: the schema without the story_draft table.
        var sql = schema.CreateSQL.Replace($"PRAGMA user_version = {schema.Version};", "PRAGMA user_version = 3;");
        sql = sql[..sql.IndexOf("CREATE TABLE story_draft", StringComparison.Ordinal)];
        var old = new SQLiteDatabase(scratch.File("user.db"), create: true);
        old.ExecuteScript(sql);
        old.Execute("INSERT INTO follow VALUES ('kept')");
        old.Close();
        var store = UserStore.Open(Config(scratch));
        Assert.True(store.Mode == UserMode.ReadWrite, string.Join(", ", store.Notices));
        Assert.Empty(store.Notices);
        var db = Expect.Unwrap(store.Database);
        Assert.Equal(schema.Version, db.UserVersion);
        Assert.Equal(1, db.ScalarInt("SELECT count(*) FROM follow"));
        Assert.Equal(0, db.ScalarInt("SELECT count(*) FROM story_draft"));
        db.Execute("INSERT INTO story_draft (kind, target, situation, at) VALUES ('new', 'q', 'a', '2026-11-01T09:00:00Z')");
        // One draft to a kind and target.
        Assert.ThrowsAny<Exception>(() => db.Execute("INSERT INTO story_draft (kind, target, at) VALUES ('new', 'q', '2026-11-01T09:00:00Z')"));
        Assert.Empty(SchemaGuard.DifferencesFromFresh(db, schema.MakeEmpty()));
    }

    [Fact]
    public void TestTheReleasedSchemaIsAdditiveOverEverySample()
    {
        var schema = UserSchema.Bundled();
        var fresh = schema.MakeEmpty();
        foreach (var sample in Fixtures.UserVersions())
        {
            var old = SQLiteDatabase.InMemory();
            old.ExecuteScript(File.ReadAllText(sample.Url));
            Assert.Empty(SchemaGuard.AdditiveProblems(old, fresh));  // user.sql must only add to each sample
        }
    }

    [Fact]
    public void TestStepsExistForEveryVersionBelowTheCurrentOne()
    {
        var schema = UserSchema.Bundled();
        foreach (var sample in Fixtures.UserVersions().Where(s => s.Version < schema.Version))
            Assert.True(schema.Path(sample.Version) is not null, $"no upgrade from v{sample.Version}");
    }
}

public class UserStoreReviewTests
{
    private readonly Clock clock = new();

    private UserStoreConfig Config(Scratch scratch, UserSchema? schema = null) =>
        new(scratch.Url, schema ?? UserSchema.Bundled(), clock.Now, _ => long.MaxValue);

    [Fact]
    public void TestAMissingUserDBWithGoodSnapshotsRestoresTheNewestNotAnEmptyFile()
    {
        using var scratch = new Scratch();
        var first = UserStore.Open(Config(scratch));
        first.Database!.Execute("INSERT INTO follow VALUES ('keep-me')");
        first.Close();
        clock.Advance(days: 1);
        var second = UserStore.Open(Config(scratch));  // takes the day-two snapshot, which holds 'keep-me'
        second.Close();
        File.Delete(scratch.File("user.db"));  // lost: a failed restore, a deleted file
        clock.Advance(days: 1);
        var third = UserStore.Open(Config(scratch));
        Assert.False(third.IsNew, "not a new install");
        Assert.IsType<UserNotice.RestoredAfterLoss>(third.Notices.FirstOrDefault());
        Assert.Equal(["keep-me"], third.Database?.Query("SELECT company_id FROM follow").Select(r => r[0].TextValue).OfType<string>().ToList());
    }

    [Fact]
    public void TestADamagedFileIsNotMovedAsideBeforeTheSnapshotIsInPlace()
    {
        using var scratch = new Scratch();
        UserStore.Open(Config(scratch)).Close();
        clock.Advance(days: 1);
        UserStore.Open(Config(scratch)).Close();
        File.WriteAllText(scratch.File("user.db"), "garbage garbage garbage garbage garbage garbage");
        clock.Advance(days: 1);
        var store = UserStore.Open(Config(scratch));
        Assert.Equal(UserMode.ReadWrite, store.Mode);
        Assert.True(File.Exists(scratch.File("user.db")));
        Assert.False(File.Exists(scratch.File("user.db.restoring")));
    }

    [Fact]
    public void TestRepointingRunsInsideTheUpgradeAndCoversFlagsPostsAndTheOutbox()
    {
        using var scratch = new Scratch();
        Fixtures.MakeUserDB(scratch.File("user.db"), Fixtures.UserVersions()[0].Url);
        var db = new SQLiteDatabase(scratch.File("user.db"));
        db.ExecuteScript("""
            INSERT INTO mark VALUES ('merged-away', 'solved', '2026-11-01T09:00:00Z');
            INSERT INTO my_flag VALUES ('f1', 'merged-away', 'other', NULL, 'open', NULL, '2026-11-01T09:00:00Z', NULL);
            UPDATE my_post SET body = '{"client_id":"aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa","rounds":[{"questions":[{"question_id":"merged-away"}]}]}';
            INSERT INTO outbox (id, kind, target, body) VALUES ('t1', 'tap', 'tap:merged-away', '{"question_id":"merged-away","company_id":"acme","month":"2026-10"}');
            UPDATE draft SET body = '{"note":"merged-away","rounds":[{"questions":[{"id":"merged-away"}]}]}';
            """);
        db.Close();
        var next = UserStoreTests.NextSchema();
        next.Steps[next.Version - 1] = ["CREATE TABLE note (question_id TEXT PRIMARY KEY, body TEXT NOT NULL) STRICT, WITHOUT ROWID", "ALTER TABLE follow ADD COLUMN since TEXT"];
        var cfg = Config(scratch, schema: next);
        cfg.AfterSteps = d => UserStore.Repoint(new() { ["merged-away"] = "kept" }, d);
        var store = UserStore.Open(cfg);
        Assert.True(store.Mode == UserMode.ReadWrite, string.Join(", ", store.Notices));
        var d = Expect.Unwrap(store.Database);
        Assert.Equal(["kept"], d.Query("SELECT question_id FROM mark WHERE question_id IN ('kept','merged-away')").Select(r => r[0].TextValue).OfType<string>().ToList());
        Assert.Equal("kept", d.ScalarText("SELECT question_id FROM my_flag WHERE client_id = 'f1'"));
        Assert.Contains("\"kept\"", d.ScalarText("SELECT body FROM my_post")!);
        Assert.Contains("\"kept\"", d.ScalarText("SELECT body FROM outbox WHERE id = 't1'")!);
        Assert.Equal("tap:kept", d.ScalarText("SELECT target FROM outbox WHERE id = 't1'"));
        var draft = d.ScalarText("SELECT body FROM draft")!;
        Assert.True(draft.Contains("\"id\":\"kept\"") && draft.Contains("\"note\":\"merged-away\""), $"only the id field moves: {draft}");
    }

    [Fact]
    public void TestAStepThatEditsRowsOrAddsATriggerIsRefused()
    {
        foreach (var step in new[] { "DELETE FROM mark", "CREATE TRIGGER t AFTER INSERT ON mark BEGIN DELETE FROM follow; END" })
        {
            using var scratch = new Scratch();
            Fixtures.MakeUserDB(scratch.File("user.db"), Fixtures.UserVersions()[0].Url);
            var next = UserStoreTests.NextSchema();
            next.Steps[next.Version - 1] = ["CREATE TABLE note (question_id TEXT PRIMARY KEY, body TEXT NOT NULL) STRICT, WITHOUT ROWID", "ALTER TABLE follow ADD COLUMN since TEXT", step];
            var store = UserStore.Open(Config(scratch, schema: next));
            Assert.True(store.Mode == UserMode.Unavailable, step);
        }
    }

    [Fact]
    public void TestAnUpgradeThatDropsAnIndexTheFreshSchemaHasIsRefused()
    {
        using var scratch = new Scratch();
        Fixtures.MakeUserDB(scratch.File("user.db"), Fixtures.UserVersions()[0].Url);
        var next = UserStoreTests.NextSchema();
        // The fresh schema has an index the migrated file lacks (drop it in the step; additive check also catches it).
        next.Steps[next.Version - 1] = ["CREATE TABLE note (question_id TEXT PRIMARY KEY, body TEXT NOT NULL) STRICT, WITHOUT ROWID", "ALTER TABLE follow ADD COLUMN since TEXT", "DROP INDEX attempt_by_question"];
        Assert.Equal(UserMode.Unavailable, UserStore.Open(Config(scratch, schema: next)).Mode);
    }
}
