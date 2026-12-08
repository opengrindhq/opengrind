namespace OpenGrind.Data;

/// Something the person should be told about user.db, in the order it happened.
public abstract record UserNotice
{
    /// The file was written by a newer OpenGrind. It is open read-only; saving waits for the update.
    public sealed record NewerThanApp(int FileVersion, int AppVersion) : UserNotice;
    /// The file was damaged. It was set aside, and progress went back to this snapshot.
    public sealed record RestoredFromSnapshot(DateTimeOffset Date, string DamagedFile) : UserNotice;
    /// The file was missing while snapshots existed (a failed restore, a lost file): the newest good snapshot is back.
    public sealed record RestoredAfterLoss(DateTimeOffset Date) : UserNotice;
    /// The file was damaged and no snapshot was good. A new empty file is in use; the damaged one is kept.
    public sealed record DamagedNoSnapshot(string DamagedFile) : UserNotice;
    /// The upgrade failed and was undone. The old file is untouched, but progress is set aside and saving waits.
    public sealed record MigrationFailed(string Reason) : UserNotice;
    /// There was no room to take a snapshot, so the upgrade didn't run. Progress shows; saving waits.
    public sealed record NotEnoughSpace(long Needed) : UserNotice;
    /// The file couldn't be opened at all (permissions, a full disk). Progress is set aside.
    public sealed record CannotOpen(string Reason) : UserNotice;
}

/// How a launch may use user.db.
public enum UserMode
{
    ReadWrite,
    /// Reads work, nothing is written.
    ReadOnly,
    /// Not opened: progress is set aside until the next launch.
    Unavailable,
}

/// Where user.db and its snapshots live, and what the launch may rely on.
public sealed record UserStoreConfig(string Directory, UserSchema Schema, Func<DateTimeOffset>? Now = null, Func<string, long?>? FreeSpace = null)
{
    public Func<DateTimeOffset> Clock => Now ?? (() => DateTimeOffset.UtcNow);
    /// Free bytes on the volume holding `Directory`; null when it can't be told.
    public Func<string, long?> FreeSpaceOf => FreeSpace ?? SystemFreeSpace;
    /// Snapshots kept: before each upgrade, and daily.
    public int KeepPreMigration { get; set; } = 3;
    public int KeepDaily { get; set; } = 7;
    /// Runs inside the upgrade's transaction, after the steps and before the checks: merged questions' former ids are re-pointed here,
    /// so the upgrade and the move stand or fall together.
    public Action<SQLiteDatabase>? AfterSteps { get; set; }
    /// Test hook: fail the upgrade after this many statements, as a crash would.
    public int? FailMigrationAfterStatements { get; set; }

    public static readonly Func<string, long?> SystemFreeSpace = path =>
    {
        try { return new DriveInfo(System.IO.Path.GetFullPath(path)).AvailableFreeSpace; } catch { return null; }
    };

    public string File => System.IO.Path.Combine(Directory, "user.db");
    public string Backups => System.IO.Path.Combine(Directory, "backups");
}

/// Opens user.db this way: a quick check each launch, a snapshot before an upgrade, the upgrade in one transaction,
/// a damaged file set aside and the newest good snapshot put back, a newer file left alone.
public sealed partial class UserStore
{
    public UserStoreConfig Config { get; }
    /// Null only when `Mode` is `Unavailable`.
    public SQLiteDatabase? Database { get; private set; }
    public UserMode Mode { get; private set; }
    public List<UserNotice> Notices { get; private set; }
    /// The file was made this launch, so it is empty and old files may be imported into it.
    public bool IsNew { get; private set; }
    /// The version the file had when it was opened, before any upgrade.
    public int? OpenedAtVersion { get; private set; }
    /// Fills a new file before it goes live (`Open(config, seed)`).
    private Action<SQLiteDatabase>? seed;

    private UserStore(UserStoreConfig config, SQLiteDatabase? database, UserMode mode, List<UserNotice> notices, bool isNew, int? openedAtVersion)
    {
        Config = config;
        Database = database;
        Mode = mode;
        Notices = notices;
        IsNew = isNew;
        OpenedAtVersion = openedAtVersion;
    }

    public bool CanWrite => Mode == UserMode.ReadWrite;

    // Opening

    /// `seed` runs on a file made now, in its own transaction, before it takes the name user.db: if it throws, no file is made and the
    /// next launch tries again. This is how old progress files come in without a window where the new file is empty.
    public static UserStore Open(UserStoreConfig config, Action<SQLiteDatabase>? seed = null)
    {
        var store = new UserStore(config, null, UserMode.Unavailable, [], false, null) { seed = seed };
        try
        {
            System.IO.Directory.CreateDirectory(config.Backups);
        }
        catch (Exception error)
        {
            store.Notices.Add(new UserNotice.CannotOpen(error.Message));
            return store;
        }
        store.OpenFile(allowRestore: true);
        if (store.Mode == UserMode.ReadWrite) store.TakeDailySnapshot();
        return store;
    }

    private void OpenFile(bool allowRestore)
    {
        var file = Config.File;
        if (!System.IO.File.Exists(file))
        {
            // A missing file with good snapshots is a loss to repair, not a new install: the newest good snapshot comes back.
            if (allowRestore && PrepareRestore() is { } restore)
            {
                try
                {
                    System.IO.File.Move(restore.Temporary, file);
                    Notices.Add(new UserNotice.RestoredAfterLoss(restore.Snapshot.Date));
                    OpenFile(allowRestore: false);
                    return;
                }
                catch { }
            }
            CreateFresh();
            return;
        }
        // A file from a newer app is judged from its header with a read-only open, before anything opens it for writing.
        if (Probe(file) is { } probe && probe.ApplicationID == UserSchema.ApplicationID && probe.Version > Config.Schema.Version)
        {
            OpenedAtVersion = probe.Version;
            OpenNewer(probe.Version);
            return;
        }
        SQLiteDatabase db;
        try
        {
            db = new SQLiteDatabase(file);
        }
        catch (SQLiteError error) when (error.IsCorruption)
        {
            Damaged(allowRestore);
            return;
        }
        catch (Exception error)
        {
            Notices.Add(new UserNotice.CannotOpen(error.Message));
            Mode = UserMode.Unavailable;
            return;
        }
        // Anything SQLite can't tell us here is a reason to leave the file alone, never to treat it as empty or damaged.
        List<string> tables;
        int version, applicationID;
        try
        {
            tables = db.TableNames();
            version = db.ScalarInt("PRAGMA user_version");
            applicationID = db.ScalarInt("PRAGMA application_id");
        }
        catch (SQLiteError error) when (error.IsCorruption)
        {
            db.Close();
            Damaged(allowRestore);
            return;
        }
        catch (Exception error)
        {
            db.Close();
            Notices.Add(new UserNotice.CannotOpen(error.Message));
            Mode = UserMode.Unavailable;
            return;
        }
        // An empty file (nothing was ever written) is a new database. It is set aside, not deleted.
        if (tables.Count == 0 && version == 0 && applicationID == 0)
        {
            db.Close();
            _ = SetAside();
            CreateFresh();
            return;
        }
        if (applicationID != UserSchema.ApplicationID)
        {
            db.Close();
            Damaged(allowRestore);
            return;
        }
        // A file from a newer app is left alone before anything else is asked of it, a failed check included.
        if (version > Config.Schema.Version)
        {
            db.Close();
            OpenedAtVersion = version;
            OpenNewer(version);
            return;
        }
        switch (db.CheckHealth())
        {
            case SQLiteDatabase.Health.Sound: break;
            case SQLiteDatabase.Health.Damaged:
                db.Close();
                Damaged(allowRestore);
                return;
            case SQLiteDatabase.Health.Unknown unknown:
                // Busy, an I/O error: nothing says the file is bad, so it is left exactly as it is.
                db.Close();
                Notices.Add(new UserNotice.CannotOpen(unknown.Reason));
                Mode = UserMode.Unavailable;
                return;
        }
        OpenedAtVersion = version;
        if (version < Config.Schema.Version)
        {
            Migrate(db, version);
            return;
        }
        Database = db;
        Mode = UserMode.ReadWrite;
        try { db.Execute("PRAGMA foreign_keys = ON"); } catch { }
    }

    private void OpenNewer(int version)
    {
        try
        {
            Database = new SQLiteDatabase(Config.File, readOnly: true);
            Mode = UserMode.ReadOnly;
            Notices.Add(new UserNotice.NewerThanApp(version, Config.Schema.Version));
        }
        catch (Exception error)
        {
            Notices.Add(new UserNotice.CannotOpen(error.Message));
            Mode = UserMode.Unavailable;
        }
    }

    private void CreateFresh()
    {
        var temporary = System.IO.Path.Combine(Config.Directory, "user.db.new");
        TryDelete(temporary);
        try
        {
            var db = new SQLiteDatabase(temporary, create: true);
            try
            {
                db.Transaction(() => db.ExecuteScript(Config.Schema.CreateSQL));
                if (seed is { } fill) db.Transaction(() => fill(db));
                if (db.QuickCheck() is not null || db.UserVersion != Config.Schema.Version)
                    throw new DataError.SchemaUnreadable("a new user.db failed its own check");
            }
            finally { db.Close(); }
            System.IO.File.Move(temporary, Config.File);
            Database = new SQLiteDatabase(Config.File);
            Database.Execute("PRAGMA foreign_keys = ON");
            Mode = UserMode.ReadWrite;
            IsNew = true;
            OpenedAtVersion = Config.Schema.Version;
        }
        catch (Exception error)
        {
            TryDelete(temporary);
            Notices.Add(new UserNotice.CannotOpen(error.Message));
            Mode = UserMode.Unavailable;
        }
    }

    // Damage

    private void Damaged(bool allowRestore)
    {
        // The snapshot is copied to user.db.restoring before the damaged file moves, so a failed copy never leaves user.db absent.
        var restore = allowRestore ? PrepareRestore() : null;
        var aside = SetAside();
        if (restore is { } r)
        {
            try
            {
                System.IO.File.Move(r.Temporary, Config.File);
                Notices.Add(new UserNotice.RestoredFromSnapshot(r.Snapshot.Date, aside));
                // The snapshot may be older than this build: the normal path upgrades it.
                OpenFile(allowRestore: false);
                return;
            }
            catch
            {
                TryDelete(r.Temporary);
            }
        }
        Notices.Add(new UserNotice.DamagedNoSnapshot(aside));
        CreateFresh();
    }

    /// The newest good snapshot, already copied beside user.db as `user.db.restoring`; null when none can be.
    private (Snapshot Snapshot, string Temporary)? PrepareRestore()
    {
        var temporary = System.IO.Path.Combine(Config.Directory, "user.db.restoring");
        foreach (var snapshot in Snapshots().OrderByDescending(s => s.Date))
        {
            if (!SnapshotIsGood(snapshot.Url)) continue;
            TryDelete(temporary);
            try
            {
                System.IO.File.Copy(snapshot.Url, temporary);
                return (snapshot, temporary);
            }
            catch
            {
                TryDelete(temporary);
            }
        }
        return null;
    }

    /// `user_version` and `application_id` from a read-only open, or null if that can't be done.
    internal static (int Version, int ApplicationID)? Probe(string file)
    {
        SQLiteDatabase db;
        try { db = new SQLiteDatabase(file, readOnly: true); } catch { return null; }
        try { return (db.ScalarInt("PRAGMA user_version"), db.ScalarInt("PRAGMA application_id")); }
        catch { return null; }
        finally { db.Close(); }
    }

    /// Moves the damaged file, and its journal, out of the way. Never deletes. Returns the new name.
    private string SetAside()
    {
        var stamp = UserTime.Stamp(Config.Clock());
        var name = $"user.db.damaged-{stamp}";
        var counter = 1;
        while (System.IO.File.Exists(System.IO.Path.Combine(Config.Directory, name)))
        {
            counter += 1;
            name = $"user.db.damaged-{stamp}-{counter}";
        }
        var target = System.IO.Path.Combine(Config.Directory, name);
        // Nothing else says so when the file stays where it was, so say it here.
        try { System.IO.File.Move(Config.File, target); }
        catch (Exception error) { System.Diagnostics.Trace.TraceError($"user.db could not be set aside: {error.Message}"); }
        foreach (var suffix in new[] { "-journal", "-wal", "-shm" })
        {
            var extra = Config.File + suffix;
            if (System.IO.File.Exists(extra))
            {
                try { System.IO.File.Move(extra, target + suffix); } catch { }
            }
        }
        return name;
    }

    private bool SnapshotIsGood(string path)
    {
        SQLiteDatabase db;
        try { db = new SQLiteDatabase(path, readOnly: true); } catch { return false; }
        try
        {
            return db.ApplicationID == UserSchema.ApplicationID && db.CheckHealth() is SQLiteDatabase.Health.Sound
                && db.UserVersion >= 1 && db.UserVersion <= Config.Schema.Version;
        }
        finally { db.Close(); }
    }

    // Upgrade

    private void Migrate(SQLiteDatabase db, int version)
    {
        if (Config.Schema.Path(version) is not { } path)
        {
            db.Close();
            Notices.Add(new UserNotice.MigrationFailed($"No upgrade is defined from version {version} to {Config.Schema.Version}."));
            Mode = UserMode.Unavailable;
            return;
        }
        long size;
        try { size = new FileInfo(Config.File).Length; } catch { size = 0; }
        var needed = size * 2 + 1_048_576;
        if (Config.FreeSpaceOf(Config.Directory) is { } free && free < needed)
        {
            db.Close();
            Notices.Add(new UserNotice.NotEnoughSpace(needed));
            OpenReadOnlyOrNothing();
            return;
        }
        try
        {
            TakeSnapshot(db, $"pre-v{version}-{UserTime.Stamp(Config.Clock())}.db");
        }
        catch (Exception error)
        {
            db.Close();
            Prune("pre-", Config.KeepPreMigration);
            // Only a full disk is "no room"; anything else is reported as what it was.
            if (error is SQLiteError { IsFull: true })
                Notices.Add(new UserNotice.NotEnoughSpace(needed));
            else
                Notices.Add(new UserNotice.MigrationFailed($"A snapshot couldn't be taken first, so nothing was changed: {error.Message}"));
            OpenReadOnlyOrNothing();
            return;
        }
        try
        {
            Upgrade(db, path);
            Database = db;
            try { db.Execute("PRAGMA foreign_keys = ON"); } catch { }
            Mode = UserMode.ReadWrite;
            Prune("pre-", Config.KeepPreMigration);
        }
        catch (Exception error)
        {
            db.Close();
            Prune("pre-", Config.KeepPreMigration);
            Notices.Add(new UserNotice.MigrationFailed(error.Message));
            Mode = UserMode.Unavailable;
        }
    }

    private void OpenReadOnlyOrNothing()
    {
        try
        {
            Database = new SQLiteDatabase(Config.File, readOnly: true);
            Mode = UserMode.ReadOnly;
        }
        catch
        {
            Mode = UserMode.Unavailable;
        }
    }

    internal sealed class MigrationError(string errorDescription) : Exception(errorDescription);

    /// Every step, the new version number, and the checks, in one transaction: any failure leaves the old file.
    private void Upgrade(SQLiteDatabase db, List<(int From, List<string> Statements)> path)
    {
        var fresh = Config.Schema.MakeEmpty();
        try
        {
            db.Transaction(() =>
            {
                var before = SQLiteDatabase.InMemory();
                try
                {
                    CopySchema(db, before);
                    // A step adds; it does not touch rows that were there. Row counts of the old tables must come out the same.
                    var rowsBefore = before.TableNames().ToDictionary(t => t, t => db.ScalarInt($"SELECT count(*) FROM \"{t}\""));
                    var count = 0;
                    foreach (var step in path)
                    {
                        foreach (var statement in step.Statements)
                        {
                            if (Config.FailMigrationAfterStatements is { } limit && count >= limit)
                                throw new MigrationError($"stopped after {count} statements (test)");
                            db.Execute(statement);
                            count += 1;
                        }
                    }
                    db.SetUserVersion(Config.Schema.Version);
                    Config.AfterSteps?.Invoke(db);
                    foreach (var (table, was) in rowsBefore.OrderBy(p => p.Key, StringComparer.Ordinal))
                    {
                        if (db.ScalarInt($"SELECT count(*) FROM \"{table}\"") != was)
                            throw new MigrationError($"The upgrade is not additive: it changed the rows of {table}.");
                    }
                    var problems = SchemaGuard.AdditiveProblems(before, db);
                    if (problems.Count > 0) throw new MigrationError("The upgrade is not additive: " + string.Join("; ", problems));
                    var missing = SchemaGuard.DifferencesFromFresh(db, fresh);
                    if (missing.Count > 0) throw new MigrationError("The upgrade does not reach the current schema: " + string.Join("; ", missing));
                    if (db.Query("PRAGMA foreign_key_check").Count > 0) throw new MigrationError("The upgrade left rows that break a key.");
                    if (db.QuickCheck() is { } problem) throw new MigrationError($"The upgraded file failed its check: {problem}");
                }
                finally { before.Close(); }
            });
        }
        finally { fresh.Close(); }
    }

    /// The tables and indexes of `source`, without rows, in `target`.
    private static void CopySchema(SQLiteDatabase source, SQLiteDatabase target)
    {
        var statements = new List<string>();
        source.ForEachRow("SELECT sql FROM sqlite_master WHERE sql IS NOT NULL AND name NOT LIKE 'sqlite_%' ORDER BY CASE type WHEN 'table' THEN 0 ELSE 1 END, rowid",
            row => statements.Add(row.Text(0)));
        foreach (var statement in statements) target.Execute(statement);
    }

    // Snapshots

    public sealed record Snapshot(string Url, DateTimeOffset Date, bool IsDaily);

    /// Every snapshot on disk, whatever its state.
    public List<Snapshot> Snapshots()
    {
        string[] names;
        try { names = System.IO.Directory.GetFileSystemEntries(Config.Backups).Select(p => System.IO.Path.GetFileName(p)).ToArray(); } catch { return []; }
        var result = new List<Snapshot>();
        foreach (var name in names)
        {
            if (!name.EndsWith(".db", StringComparison.Ordinal)) continue;
            var stem = name[..^3];
            var isDaily = stem.StartsWith("daily-", StringComparison.Ordinal);
            if (!isDaily && !stem.StartsWith("pre-v", StringComparison.Ordinal)) continue;
            var stamp = string.Join("-", stem.Split('-', StringSplitOptions.RemoveEmptyEntries).TakeLast(2));
            if (UserTime.DateFromStamp(stamp) is not { } date) continue;
            result.Add(new Snapshot(System.IO.Path.Combine(Config.Backups, name), date, isDaily));
        }
        return result;
    }

    /// Copies the open database with SQLite's backup call and checks the copy: it opens, passes the quick check, and holds as many
    /// rows in each table as the original.
    private void TakeSnapshot(SQLiteDatabase db, string name)
    {
        var path = System.IO.Path.Combine(Config.Backups, name);
        var temporary = System.IO.Path.Combine(Config.Backups, name + ".partial");
        TryDelete(temporary);
        db.Backup(temporary);
        try
        {
            var copy = new SQLiteDatabase(temporary, readOnly: true);
            try
            {
                if (copy.QuickCheck() is not null) throw new MigrationError("the snapshot failed its check");
                foreach (var table in db.TableNames())
                {
                    int a = db.ScalarInt($"SELECT count(*) FROM \"{table}\""), b = copy.ScalarInt($"SELECT count(*) FROM \"{table}\"");
                    if (a != b) throw new MigrationError($"the snapshot of {table} differs");
                }
            }
            finally { copy.Close(); }
        }
        catch
        {
            TryDelete(temporary);
            throw;
        }
        TryDelete(path);
        System.IO.File.Move(temporary, path);
    }

    private void TakeDailySnapshot()
    {
        if (Database is not { } database || Mode != UserMode.ReadWrite) return;
        var today = UserTime.Stamp(Config.Clock())[..8];
        var have = Snapshots().Any(s => s.IsDaily && UserTime.Stamp(s.Date)[..8] == today);
        if (!have)
        {
            if (Config.FreeSpaceOf(Config.Directory) is { } free && free < 8 * 1_048_576) return;
            try { TakeSnapshot(database, $"daily-{UserTime.Stamp(Config.Clock())}.db"); } catch { }
        }
        Prune("daily-", Config.KeepDaily);
        // Leftovers of a snapshot that was cut short.
        try
        {
            foreach (var path in System.IO.Directory.GetFiles(Config.Backups, "*.partial")) TryDelete(path);
        }
        catch { }
    }

    /// Keeps the newest `keep` snapshots that are good, and removes the rest, bad ones included: the only good snapshot is never the
    /// one removed, and a bad or far-future one doesn't take a slot.
    private void Prune(string prefix, int keep)
    {
        var mine = Snapshots().Where(s => System.IO.Path.GetFileName(s.Url).StartsWith(prefix, StringComparison.Ordinal)).OrderByDescending(s => s.Date);
        var kept = 0;
        foreach (var snapshot in mine)
        {
            if (kept < keep && SnapshotIsGood(snapshot.Url)) kept += 1; else TryDelete(snapshot.Url);
        }
    }

    /// Closes the file. Snapshots stay.
    public void Close()
    {
        Database?.Close();
        Database = null;
        Mode = UserMode.Unavailable;
    }

    private static void TryDelete(string path)
    {
        try { System.IO.File.Delete(path); } catch { }
    }
}
