namespace OpenGrind.Data;

/// The shard set that comes inside the app: the pointer as the Publisher signed it, and each shard as a file named by its hash.
/// First launch, a damaged catalog.db and a schema change all rebuild from it with no network.
public sealed record BundledShards(string Folder)
{
    public static BundledShards? InApp() => DataResources.ShardsFolder() is { } folder ? new BundledShards(folder) : null;

    public string PointerFile => System.IO.Path.Combine(Folder, "latest.json");
    public string File(string hash) => System.IO.Path.Combine(Folder, hash);

    public VerifiedPointer? Pointer(PointerVerifier verifier)
    {
        try { return verifier.Verify(System.IO.File.ReadAllBytes(PointerFile)); } catch { return null; }
    }
}

public sealed record CatalogConfig(
    string Directory, ServerConfig Server, CatalogSchema Schema, ShardRules Rules, BundledShards? Bundled, Func<DateTimeOffset>? Now = null)
{
    public Func<DateTimeOffset> Clock => Now ?? (() => DateTimeOffset.UtcNow);

    public static CatalogConfig Standard(string directory, ServerConfig server) =>
        new(directory, server, CatalogSchema.Bundled(), ShardRules.Bundled(), BundledShards.InApp());

    public string File => System.IO.Path.Combine(Directory, "catalog.db");
    /// Downloaded shards, compressed, by hash. The full evidence shard is kept here for the delta to apply over.
    public string ShardsFolder => System.IO.Path.Combine(Directory, "shards");
    public string StateFile => System.IO.Path.Combine(Directory, "sync-state.json");
    public string Scratch => System.IO.Path.Combine(Directory, "tmp");
    public PointerVerifier Verifier => new(Server, Schema.Version);

    /// The pointer this machine holds, read from files only: the last accepted one if it still verifies, else the bundled one. No
    /// database is opened, so the updater can ask before anything risky runs.
    public VerifiedPointer? HeldPointer()
    {
        var state = SyncState.Load(StateFile);
        if (state.Pointer is { } data)
        {
            try { return Verifier.Verify(data); } catch { }
        }
        return Bundled?.Pointer(Verifier);
    }
}

/// catalog.db on disk: opened for reading, made again from shards whenever it can't be trusted. It is disposable; user.db is not
/// here and is never touched.
public sealed class CatalogFile(CatalogConfig config)
{
    public CatalogConfig Config { get; } = config;
    private readonly Lock gate = new();
    /// Held by `FillPages`, so two fills never write the same pages at once.
    private readonly Lock fillGate = new();
    private int generationCounter;
    private Action? onReplaced;

    /// Changes whenever the file was replaced by a rebuild, so a reader knows to open it again.
    public int Generation { get { lock (gate) return generationCounter; } }

    /// Called after catalog.db has been replaced.
    public void SetOnReplaced(Action handler) { lock (gate) onReplaced = handler; }

    // Checking

    /// Whether catalog.db is there and is this build's: the right file, the right schema number, and the tables and columns a screen
    /// needs. A quick look; the whole-file check runs in the background (`DeepCheck`).
    public bool IsUsable()
    {
        if (!System.IO.File.Exists(Config.File)) return false;
        SQLiteDatabase db;
        try { db = new SQLiteDatabase(Config.File, queryOnly: true); } catch { return false; }
        try
        {
            if (db.ApplicationID != CatalogSchema.ApplicationID || db.UserVersion != Config.Schema.Version) return false;
            try { db.ScalarInt("SELECT count(*) FROM shard_state"); } catch { return false; }
            if (!db.TableExists("question") || !db.TableExists("question_page")) return false;
            return HasEveryColumn(db);
        }
        finally { db.Close(); }
    }

    /// A new column doesn't raise the schema number, and a shard fills only the columns a file has. So a file made before the column
    /// existed would never get it, and a read that names it would fail. Such a file is made again; the columns it has extra don't matter.
    private bool HasEveryColumn(SQLiteDatabase db)
    {
        SQLiteDatabase wanted;
        try { wanted = SQLiteDatabase.InMemory(); } catch { return false; }
        try
        {
            List<string> tables;
            try
            {
                wanted.ExecuteScript(Config.Schema.CreateSQL);
                tables = wanted.TableNames();
            }
            catch { return false; }
            return tables.All(table =>
            {
                try
                {
                    var want = wanted.Columns(table);
                    var have = db.Columns(table).Select(c => c.Name).ToHashSet();
                    return want.All(c => have.Contains(c.Name));
                }
                catch { return false; }
            });
        }
        finally { wanted.Close(); }
    }

    /// `PRAGMA quick_check` over the whole file: seconds on a big one, so not at launch.
    public bool DeepCheck()
    {
        SQLiteDatabase db;
        try { db = new SQLiteDatabase(Config.File, queryOnly: true); } catch { return false; }
        try { return db.QuickCheck() is null; } finally { db.Close(); }
    }

    // Opening

    /// Opens catalog.db for reading, with user.db attached read-only as `u` when it can be: a join that fails leaves rows with no
    /// marks, never no rows.
    public CatalogReader OpenReader(string? userDatabase)
    {
        // The generation is read before the file is opened: a replacement in between makes this reader look old, never new.
        var generation = Generation;
        var db = new SQLiteDatabase(Config.File, uri: true, queryOnly: true);
        try { db.Execute("PRAGMA mmap_size = 268435456"); } catch { }
        var attached = false;
        if (userDatabase is not null && System.IO.File.Exists(userDatabase))
        {
            try { db.AttachReadOnly(userDatabase, "u"); attached = true; } catch { }
        }
        return new CatalogReader(db, attached, generation);
    }

    /// A connection that can change catalog.db, for applying shards.
    internal SQLiteDatabase OpenWriter() => new(Config.File);

    // Making

    /// A new catalog.db from the shards, put in place of the old one in one move. Readers must open it again (`Generation`).
    public void Rebuild(List<ShardFile> shards)
    {
        var fresh = System.IO.Path.Combine(Config.Directory, "catalog.db.new");
        TryDelete(fresh);
        System.IO.Directory.CreateDirectory(Config.Directory);
        try
        {
            var db = new SQLiteDatabase(fresh, create: true);
            try
            {
                // WAL, so a reader is never held up by a sync's commit. The file is disposable and replaced whole, with its -wal and -shm
                // removed first (`Install`).
                db.Execute("PRAGMA journal_mode = WAL");
                db.Transaction(() => db.ExecuteScript(Config.Schema.CreateSQL));
                var applier = new ShardApplier(Config.Rules, Config.Schema.Version, Config.Now);
                applier.Apply(shards, db, Config.Scratch);
                db.Execute("PRAGMA optimize");
            }
            finally { db.Close(); }
        }
        catch
        {
            TryDelete(fresh);
            throw;
        }
        Install(fresh);
    }

    /// An empty catalog.db with the schema: every screen has something to read while the first sync runs.
    public void MakeEmpty()
    {
        var fresh = System.IO.Path.Combine(Config.Directory, "catalog.db.new");
        TryDelete(fresh);
        System.IO.Directory.CreateDirectory(Config.Directory);
        var db = new SQLiteDatabase(fresh, create: true);
        db.Execute("PRAGMA journal_mode = WAL");
        db.Transaction(() => db.ExecuteScript(Config.Schema.CreateSQL));
        db.Execute("PRAGMA wal_checkpoint(TRUNCATE)");
        db.Close();
        Install(fresh);
    }

    private void Install(string fresh)
    {
        foreach (var suffix in new[] { "-journal", "-wal", "-shm" }) TryDelete(Config.File + suffix);
        // A move over the old file is one step on Windows and macOS alike; a file that can't be replaced (read-only, say) is removed first.
        // Windows won't replace or delete a file another connection has open, and a screen's reader holds catalog.db for as long as it
        // lives; then the new file is copied into the old one through SQLite, and the readers see it at their next read.
        try
        {
            ClearReadOnly(Config.File);
            try { System.IO.File.Move(fresh, Config.File, overwrite: true); }
            catch
            {
                System.IO.File.Delete(Config.File);
                System.IO.File.Move(fresh, Config.File);
            }
        }
        catch
        {
            try
            {
                var source = new SQLiteDatabase(fresh);
                try { source.Backup(Config.File, inPlace: true); } finally { source.Close(); }
                // The copy went through catalog.db-wal, a log as big as the file that the open readers would keep until the next launch
                // read it back: it is copied in and emptied now.
                try
                {
                    var db = OpenWriter();
                    try { db.Execute("PRAGMA wal_checkpoint(TRUNCATE)"); } finally { db.Close(); }
                }
                catch { }
            }
            finally { TryDelete(fresh); }
        }
        Action? handler;
        lock (gate)
        {
            generationCounter += 1;
            handler = onReplaced;
        }
        handler?.Invoke();
    }

    // Shard files

    /// Decompresses a compressed shard into the scratch folder as a SQLite file.
    internal ShardFile Unpack(string name, string hash, byte[] compressed)
    {
        System.IO.Directory.CreateDirectory(Config.Scratch);
        var file = System.IO.Path.Combine(Config.Scratch, $"{name}-{hash}.db");
        AtomicFile.Write(file, Xz.Decompress(compressed));
        return new ShardFile(name, hash, file);
    }

    internal byte[]? Cached(string hash)
    {
        try
        {
            var data = System.IO.File.ReadAllBytes(System.IO.Path.Combine(Config.ShardsFolder, hash));
            return OpenGrind.Data.Pointer.FileHash(data) == hash ? data : null;
        }
        catch { return null; }
    }

    internal void Keep(byte[] data, string hash)
    {
        try
        {
            System.IO.Directory.CreateDirectory(Config.ShardsFolder);
            AtomicFile.Write(System.IO.Path.Combine(Config.ShardsFolder, hash), data);
        }
        catch { }
    }

    /// Removes cached shards no pointer in `hashes` names.
    internal void Prune(HashSet<string> hashes)
    {
        string[] names;
        try { names = System.IO.Directory.GetFileSystemEntries(Config.ShardsFolder).Select(p => System.IO.Path.GetFileName(p)).ToArray(); } catch { return; }
        foreach (var name in names)
        {
            if (!hashes.Contains(name)) TryDeleteAny(System.IO.Path.Combine(Config.ShardsFolder, name));
        }
    }

    internal void ClearScratch() => TryDeleteAny(Config.Scratch);

    /// Everything a pointer names, from the bundle: its compressed bytes, checked against the hash in the pointer. `only` keeps the
    /// shards it names. Unpacked in parallel: .NET's xz decoder is managed and was half of a first launch's catalog build, one shard at a
    /// time. `background` unpacks below normal priority and leaves a core free, for the pages a fill adds while the app is in use.
    internal List<ShardFile>? BundledShards(VerifiedPointer pointer, Func<string, bool>? only = null, bool background = false)
    {
        if (Config.Bundled is not { } bundle) return null;
        var wanted = pointer.Payload.Shards.OrderBy(p => p.Key, StringComparer.Ordinal)
            .Where(p => Config.Rules.RuleFor(p.Key) is not null && only?.Invoke(p.Key) != false).ToList();
        var files = new ShardFile?[wanted.Count];
        var options = new ParallelOptions { MaxDegreeOfParallelism = background ? Math.Max(1, Environment.ProcessorCount - 1) : -1 };
        Parallel.For(0, wanted.Count, options, (index, loop) =>
        {
            var (name, entry) = wanted[index];
            var thread = Thread.CurrentThread;
            var priority = thread.Priority;
            try
            {
                if (background) thread.Priority = ThreadPriority.BelowNormal;
                var data = System.IO.File.ReadAllBytes(bundle.File(entry.H));
                if (OpenGrind.Data.Pointer.FileHash(data) != entry.H) { loop.Stop(); return; }
                files[index] = Unpack(name, entry.H, data);
            }
            catch { loop.Stop(); }
            finally { if (background) thread.Priority = priority; }
        });
        return files.All(f => f is not null) ? [.. files.Select(f => f!)] : null;
    }

    /// The whole-file check, for after launch: a file that fails it is made again from the bundle (or empty, for the next sync to
    /// fill), and readers are told. Returns whether it had to.
    public bool RepairIfDamaged()
    {
        if (!System.IO.File.Exists(Config.File) || DeepCheck()) return false;
        ClearReadOnly(Config.File);
        TryDelete(Config.File);
        foreach (var suffix in new[] { "-journal", "-wal", "-shm" }) TryDelete(Config.File + suffix);
        try { EnsureUsable(); } catch { }
        Action? handler;
        lock (gate)
        {
            generationCounter += 1;
            handler = onReplaced;
        }
        handler?.Invoke();
        return true;
    }

    /// Makes catalog.db usable now, from the bundle when there is one (the first launch, a damaged file, a schema change).
    /// Without a bundle an empty file is made, and the first sync fills it. Returns the seq of the bundled pointer.
    ///
    /// `pagesLater` leaves the question pages out: they are nine tenths of the build, so the app's first screen shows in about a second
    /// and `FillPages` adds them after it, in the background.
    public int? EnsureUsable(bool pagesLater = false)
    {
        if (IsUsable()) return null;
        ClearReadOnly(Config.File);
        TryDelete(Config.File);
        if (Config.Bundled is { } bundle && bundle.Pointer(Config.Verifier) is { } pointer
            && BundledShards(pointer, pagesLater ? name => ShardRules.Bucket(name) is null : null) is { } shards)
        {
            try
            {
                Rebuild(shards);
                var state = SyncState.Load(Config.StateFile);
                state.Floor = Math.Max(state.Floor, pointer.Payload.Seq);
                int heldSeq;
                try { heldSeq = state.Pointer is { } held ? Config.Verifier.Verify(held).Payload.Seq : 0; } catch { heldSeq = 0; }
                if (state.Pointer is null || heldSeq < pointer.Payload.Seq)
                {
                    state.Pointer = pointer.Envelope;
                    state.Etag = null;
                }
                state.Save(Config.StateFile);
                return pointer.Payload.Seq;
            }
            finally { ClearScratch(); }
        }
        MakeEmpty();
        return null;
    }

    /// Adds the question pages the bundle has and catalog.db lacks, in one transaction: what `EnsureUsable(pagesLater:)` left out, or
    /// what a fill cut short by a quit left. Pages a sync has applied are never put back to the bundle's. Returns whether it added any.
    /// Unpacks below normal priority, leaving a core free (`BundledShards`).
    public bool FillPages()
    {
        lock (fillGate)
        {
            if (Config.Bundled is not { } bundle || bundle.Pointer(Config.Verifier) is not { } pointer || !IsUsable()) return false;
            var applied = AppliedShards();
            var missing = pointer.Payload.Shards.Keys.Where(name => ShardRules.Bucket(name) is not null && !applied.Contains(name)).ToHashSet();
            if (missing.Count == 0) return false;
            try
            {
                if (BundledShards(pointer, missing.Contains, background: true) is not { } shards)
                    throw new ApplyError.MissingPart("the question pages that came with the app");
                var db = OpenWriter();
                try
                {
                    new ShardApplier(Config.Rules, Config.Schema.Version, Config.Now).Apply(shards, db, Config.Scratch);
                    // The pages went through catalog.db-wal, a log as big as they are: copied in and emptied now, as a sync's apply does.
                    try { db.Execute("PRAGMA wal_checkpoint(TRUNCATE)"); } catch { }
                }
                finally { db.Close(); }
                return true;
            }
            finally { ClearScratch(); }
        }
    }

    /// The shards catalog.db holds, by name.
    private HashSet<string> AppliedShards()
    {
        var names = new HashSet<string>();
        SQLiteDatabase db;
        try { db = new SQLiteDatabase(Config.File, queryOnly: true); } catch { return names; }
        try { db.ForEachRow("SELECT name FROM shard_state", row => names.Add(row.Text(0))); } catch { }
        finally { db.Close(); }
        return names;
    }

    /// A read-only file can't be deleted on Windows.
    private static void ClearReadOnly(string file)
    {
        try
        {
            if (System.IO.File.Exists(file)) System.IO.File.SetAttributes(file, System.IO.File.GetAttributes(file) & ~System.IO.FileAttributes.ReadOnly);
        }
        catch { }
    }

    private static void TryDelete(string file)
    {
        try { System.IO.File.Delete(file); } catch { }
    }

    private static void TryDeleteAny(string path)
    {
        try
        {
            if (System.IO.Directory.Exists(path)) System.IO.Directory.Delete(path, recursive: true);
            else System.IO.File.Delete(path);
        }
        catch { }
    }
}

/// A read-only connection to catalog.db, with user.db attached as `u` when that worked.
public sealed class CatalogReader
{
    public SQLiteDatabase Database { get; }
    /// user.db is attached: joins with `u.` tables work. False means rows come without marks.
    public bool HasUser { get; }
    public int Generation { get; }

    internal CatalogReader(SQLiteDatabase database, bool hasUser, int generation)
    {
        Database = database; HasUser = hasUser; Generation = generation;
    }

    public void Close() => Database.Close();
}
