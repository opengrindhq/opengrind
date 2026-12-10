using SQLitePCL;

namespace OpenGrind.Data;

/// What a sync did, for the log and Settings. None of it is shown in front of a page: the person is told nothing when a sync fails.
public abstract record SyncOutcome
{
    /// Nothing could be reached. Everything works from what is on this machine.
    public sealed record Offline : SyncOutcome;
    /// A pointer was refused (unsigned, wrong key, older seq, wrong schema). The data is as it was.
    public sealed record Unusable(string Reason) : SyncOutcome;
    public sealed record UpToDate(int Seq) : SyncOutcome;
    public sealed record Updated(int Seq, List<string> Shards) : SyncOutcome
    {
        public bool Equals(Updated? other) => other is not null && Seq == other.Seq && Shards.SequenceEqual(other.Shards);
        public override int GetHashCode() => Seq;
    }
    /// A named file wasn't there (still named after a second look) or arrived wrong. Tried again at the next sync.
    public sealed record RetryLater(string Reason) : SyncOutcome;
    /// The shards could not be applied; the data is as it was. `Count` in a row.
    public sealed record ApplyFailed(int Count, string Reason) : SyncOutcome;
    /// Three applies in a row failed, so catalog.db was made again from every shard.
    public sealed record Rebuilt(int Seq) : SyncOutcome;
}

/// Keeps catalog.db in step with the signed pointer: ask whether the pointer changed, check it, fetch only
/// the shards whose hash differs, and apply them in one transaction. Reads never wait on it. An actor in Swift: `running` is its state.
public sealed class SyncClient(CatalogFile catalog, IFetching fetcher, string appVersion)
{
    public const int FailuresBeforeRebuild = 3;

    public CatalogFile Catalog { get; } = catalog;
    private readonly IFetching fetcher = fetcher;
    internal string AppVersion { get; } = appVersion;
    private readonly Lock gate = new();
    private bool running;

    private CatalogConfig Config => Catalog.Config;

    // Versions

    /// What the signed pointer says about this build, for the banner and the required screen.
    public abstract record UpdateStatus
    {
        public sealed record Current : UpdateStatus;
        /// Older than `latest`: a quiet banner, never during a session.
        public sealed record Available(string Latest, string? Notes) : UpdateStatus;
        /// Older than `min`: the one blocking screen.
        public sealed record Required(string Minimum, string? Notes) : UpdateStatus;
    }

    public UpdateStatus GetUpdateStatus()
    {
        if (CurrentPointer()?.Payload.CurrentApp is not { } app) return new UpdateStatus.Current();
        static int[] Parts(string v) => v.Split('.', StringSplitOptions.RemoveEmptyEntries).Select(p => int.TryParse(p, out var n) ? n : 0).ToArray();
        var mine = Parts(AppVersion);
        static bool Older(int[] a, int[] b)
        {
            for (var i = 0; i < Math.Max(a.Length, b.Length); i++)
            {
                int x = i < a.Length ? a[i] : 0, y = i < b.Length ? b[i] : 0;
                if (x != y) return x < y;
            }
            return false;
        }
        if (Older(mine, Parts(app.Min))) return new UpdateStatus.Required(app.Min, app.Notes);
        if (Older(mine, Parts(app.Latest))) return new UpdateStatus.Available(app.Latest, app.Notes);
        return new UpdateStatus.Current();
    }

    // State

    /// The last accepted pointer, from this machine: its `apiBase` and the shards it names. Needs no network.
    public VerifiedPointer? CurrentPointer() => Catalog.Config.HeldPointer();

    public SyncState State() => SyncState.Load(Catalog.Config.StateFile);

    // Sync

    /// One sync. Safe to call at any time; a call while another runs does nothing.
    public async Task<SyncOutcome> Sync()
    {
        lock (gate)
        {
            if (running) return new SyncOutcome.UpToDate(State().Floor);
            running = true;
        }
        try { return await RunSync().ConfigureAwait(false); }
        finally { lock (gate) running = false; }
    }

    private async Task<SyncOutcome> RunSync()
    {
        // A catalog.db that is missing or wrong is made first, so the floor it seeds is read below and not overwritten by a stale copy.
        try { Catalog.EnsureUsable(); } catch { }
        var state = SyncState.Load(Config.StateFile);
        state.CheckedAt = Config.Clock();
        try
        {
            return await SyncWith(state).ConfigureAwait(false);
        }
        finally { state.Save(Config.StateFile); }
    }

    private VerifiedPointer? TryVerify(byte[]? data)
    {
        if (data is null) return null;
        try { return Config.Verifier.Verify(data); } catch { return null; }
    }

    private async Task<SyncOutcome> SyncWith(SyncState state)
    {
        // What we already hold: the higher of the last accepted pointer (if it still verifies) and the one that came with the app. The
        // bundled pointer is a floor in its own right, so a lost or unreadable state file, or an update with a newer bundle, never
        // reopens replay: the floor is always the higher of the two.
        var stored = TryVerify(state.Pointer);
        var bundled = Config.Bundled?.Pointer(Config.Verifier);
        var held = new[] { stored, bundled }.OfType<VerifiedPointer>().MaxBy(p => p.Payload.Seq);
        if (bundled is not null) state.Floor = Math.Max(state.Floor, bundled.Payload.Seq);
        if (stored is not null && (!stored.IsRescue || stored.Payload.Seq >= state.Floor)) state.Floor = Math.Max(state.Floor, stored.Payload.Seq);

        // 1. The pointer. If-None-Match goes only with a stored pointer that verifies and is not below the floor: a 304 then means
        // "keep what is stored", and means nothing otherwise.
        VerifiedPointer? verified = null;
        var primaryAnswered = false;
        string? refusal = null;
        var etag = stored is not null && stored.Payload.Seq >= state.Floor ? state.Etag : null;
        var result = await FetchPointer(false, etag, state.Floor).ConfigureAwait(false);
        if (result is PointerResult.NotModified && etag is null) result = await FetchPointer(false, null, state.Floor).ConfigureAwait(false);
        switch (result)
        {
            case PointerResult.Accepted accepted: verified = accepted.Pointer; state.Etag = accepted.Etag; primaryAnswered = true; break;
            case PointerResult.NotModified: primaryAnswered = true; break;
            case PointerResult.Refused refused: refusal = refused.Why; break;
            case PointerResult.Failed: break;
        }
        // The fallback is read once when the files host gave nothing usable, and when the pointer we hold has expired.
        var expired = (verified ?? held)?.Payload.ExpiresAt is { } at && at < Config.Clock();
        if (!primaryAnswered || expired)
        {
            if (await FetchPointer(true, null, state.Floor).ConfigureAwait(false) is PointerResult.Accepted other
                && (other.Pointer.Payload.Seq > ((verified ?? held)?.Payload.Seq ?? 0) || other.Pointer.IsRescue))
            {
                verified = other.Pointer;
                refusal = null;
            }
        }
        if ((verified ?? held) is not { } pointer)
            return refusal is not null ? new SyncOutcome.Unusable(refusal) : new SyncOutcome.Offline();
        // A refused pointer changes nothing, but work still waiting under the pointer we hold goes on.
        SyncOutcome nothingNew = refusal is not null ? new SyncOutcome.Unusable(refusal)
            : primaryAnswered || verified is not null ? new SyncOutcome.UpToDate(pointer.Payload.Seq) : new SyncOutcome.Offline();
        if (verified is not null)
        {
            // Accepted: this seq is the new floor, kept outside catalog.db. A rescue pointer may lower it.
            state.Floor = pointer.IsRescue ? pointer.Payload.Seq : Math.Max(state.Floor, pointer.Payload.Seq);
            state.Pointer = pointer.Envelope;
            state.Save(Config.StateFile);
        }

        // 2. What changed.
        var made = false;
        try { Catalog.EnsureUsable(); made = true; } catch { }
        if (!made && !Catalog.IsUsable()) return new SyncOutcome.ApplyFailed(state.FailedApplies, "catalog.db could not be made");
        var wanted = WantedShards(pointer.Payload);
        var applied = AppliedHashes();
        var changed = ChangedShards(wanted, applied, pointer.Payload);
        // Nothing to apply says nothing about whether the last apply was sound, so the failure count stays.
        if (changed.Count == 0) return nothingNew;

        // 3. Fetch what's needed, checked against the hashes in the signed pointer.
        var files = new List<ShardFile>();
        try
        {
            foreach (var name in changed)
            {
                if (!pointer.Payload.Shards.TryGetValue(name, out var entry)) continue;
                switch (await ShardData(name, entry, pointer, state).ConfigureAwait(false))
                {
                    case ShardResult.Data data:
                        try { files.Add(Catalog.Unpack(name, entry.H, data.Bytes)); }
                        catch { return new SyncOutcome.RetryLater($"{name} couldn't be unpacked"); }
                        break;
                    case ShardResult.Offline: return new SyncOutcome.Offline();
                    case ShardResult.RetryLater retry: return new SyncOutcome.RetryLater(retry.Why);
                }
            }

            // 4. Apply, all in one transaction.
            try
            {
                Apply(files);
                state.FailedApplies = 0;
                state.UpdatedAt = Config.Clock();
                Catalog.Prune(pointer.Payload.Shards.Values.Select(e => e.H).ToHashSet());
                return new SyncOutcome.Updated(pointer.Payload.Seq, files.Select(f => f.Name).Order(StringComparer.Ordinal).ToList());
            }
            catch (Exception error)
            {
                // A busy or locked database, a full disk, an I/O error: says nothing about the shards, so it is not counted toward a rebuild.
                if (error is SQLiteError sql && new[] { raw.SQLITE_BUSY, raw.SQLITE_LOCKED, raw.SQLITE_IOERR, raw.SQLITE_FULL, raw.SQLITE_NOMEM, raw.SQLITE_INTERRUPT }.Contains(sql.Code & 0xFF))
                    return new SyncOutcome.RetryLater($"the database was busy or the disk had a problem: {sql.ErrorMessage}");
                state.FailedApplies += 1;
                if (state.FailedApplies < FailuresBeforeRebuild) return new SyncOutcome.ApplyFailed(state.FailedApplies, error.Message);
                return await RebuildAll(pointer, state, error.Message).ConfigureAwait(false);
            }
        }
        finally { Catalog.ClearScratch(); }
    }

    // Pointer

    private abstract record PointerResult
    {
        public sealed record Accepted(VerifiedPointer Pointer, string? Etag) : PointerResult;
        public sealed record NotModified : PointerResult;
        public sealed record Refused(string Why) : PointerResult;
        public sealed record Failed : PointerResult;
    }

    private async Task<PointerResult> FetchPointer(bool fallback, string? etag, int floor)
    {
        if (Config.Server.PointerURL(Config.Schema.Version, fallback) is not { } url) return new PointerResult.Failed();
        FetchResult result;
        try { result = await fetcher.Get(url, etag).ConfigureAwait(false); } catch { return new PointerResult.Failed(); }
        if (result.Status == 304) return new PointerResult.NotModified();
        if (result.Status != 200) return new PointerResult.Failed();
        try
        {
            var pointer = Config.Verifier.Verify(result.Body);
            // An older seq than the highest accepted is ignored. The offline rescue key may go below it, but only while the pointer it
            // signed has not expired: a rescue pointer is a short-lived way back, not a standing one.
            if (pointer.Payload.Seq < floor)
            {
                var live = pointer.IsRescue && pointer.Payload.ExpiresAt is { } at && at > Config.Clock();
                if (!live) return new PointerResult.Refused($"a pointer with seq {pointer.Payload.Seq} is older than {floor}");
            }
            return new PointerResult.Accepted(pointer, result.Etag);
        }
        catch (Exception error)
        {
            return new PointerResult.Refused(error.Message);
        }
    }

    // What changed

    /// The shard names this build applies (it ignores the rest).
    private List<string> WantedShards(PointerPayload payload) =>
        payload.Shards.Keys.Where(n => Config.Rules.RuleFor(n) is not null).Order(StringComparer.Ordinal).ToList();

    private Dictionary<string, string> AppliedHashes()
    {
        SQLiteDatabase db;
        try { db = new SQLiteDatabase(Config.File, queryOnly: true); } catch { return []; }
        var result = new Dictionary<string, string>();
        try { db.ForEachRow("SELECT name, hash FROM shard_state", row => result[row.Text(0)] = row.Text(1)); } catch { }
        finally { db.Close(); }
        return result;
    }

    /// Shards whose hash differs from the applied one. Evidence and its delta go together: when either differs both are applied.
    internal List<string> ChangedShards(List<string> wanted, Dictionary<string, string> applied, PointerPayload payload)
    {
        var changed = wanted.Where(name =>
            name != "evidence" && name != "evidence-delta" && applied.GetValueOrDefault(name) != payload.Shards.GetValueOrDefault(name)?.H).ToList();
        // A delta applies only over the full shard it names. Any other delta is left out, and the full shard stands alone.
        var full = payload.Shards.GetValueOrDefault("evidence")?.H;
        var delta = payload.Shards.GetValueOrDefault("evidence-delta") is { } d && d.Base == full ? d.H : null;
        if (full != applied.GetValueOrDefault("evidence") || delta != applied.GetValueOrDefault("evidence-delta"))
        {
            if (full is not null) changed.Add("evidence");
            if (delta is not null) changed.Add("evidence-delta");
        }
        return changed;
    }

    // Fetching shards

    private abstract record ShardResult
    {
        public sealed record Data(byte[] Bytes) : ShardResult;
        public sealed record Offline : ShardResult;
        public sealed record RetryLater(string Why) : ShardResult;
    }

    private async Task<ShardResult> ShardData(string name, ShardEntry entry, VerifiedPointer pointer, SyncState state)
    {
        if (Catalog.Cached(entry.H) is { } cached) return new ShardResult.Data(cached);
        if (Config.Bundled is { } bundled)
        {
            try
            {
                var data = File.ReadAllBytes(bundled.File(entry.H));
                if (Pointer.FileHash(data) == entry.H) return new ShardResult.Data(data);
            }
            catch { }
        }
        if (!Uri.TryCreate($"{pointer.Payload.ShardBase}/s/{entry.H}", UriKind.Absolute, out var url)) return new ShardResult.RetryLater($"{name} has no address");
        try
        {
            var result = await fetcher.Get(url, null).ConfigureAwait(false);
            if (result.Status == 404)
            {
                // The pointer may have moved on: read it once more, and if it still names the file, leave it for the next sync.
                if (await FetchPointer(false, null, state.Floor).ConfigureAwait(false) is PointerResult.Accepted again
                    && again.Pointer.Payload.Shards.TryGetValue(name, out var newer) && newer.H != entry.H
                    && Uri.TryCreate($"{again.Pointer.Payload.ShardBase}/s/{newer.H}", UriKind.Absolute, out var retry))
                {
                    result = await fetcher.Get(retry, null).ConfigureAwait(false);
                    if (result.Status != 200 || Pointer.FileHash(result.Body) != newer.H) return new ShardResult.RetryLater($"{name} wasn't there");
                    Catalog.Keep(result.Body, newer.H);
                    return new ShardResult.RetryLater($"{name} changed while syncing");  // the next sync starts from the new pointer
                }
                return new ShardResult.RetryLater($"{name} wasn't there");
            }
            if (result.Status != 200) return new ShardResult.RetryLater($"{name}: the server answered {result.Status}");
            if (Pointer.FileHash(result.Body) != entry.H) return new ShardResult.RetryLater($"{name} arrived damaged and was thrown away");
            Catalog.Keep(result.Body, entry.H);
            return new ShardResult.Data(result.Body);
        }
        catch
        {
            return new ShardResult.Offline();
        }
    }

    // Applying

    private void Apply(List<ShardFile> files)
    {
        var db = Catalog.OpenWriter();
        try
        {
            new ShardApplier(Config.Rules, Config.Schema.Version, Config.Now).Apply(files, db, Config.Scratch);
            TrimLog(db);
        }
        finally { db.Close(); }
    }

    /// The apply's commit left every page it wrote in catalog.db-wal, as big as the shards: a whole new catalog makes a log as big as the
    /// file. The log is emptied only when the last connection closes, and a screen's reader never closes, so the next launch read all of it
    /// back and copied it into catalog.db before Home could show (seconds). So it is copied in and emptied here. It waits for readers
    /// mid-read (the busy timeout), and one that is still reading after that leaves the log for the next apply; the apply itself has already
    /// committed, so nothing here can fail it.
    private static void TrimLog(SQLiteDatabase db)
    {
        try { db.Execute("PRAGMA wal_checkpoint(TRUNCATE)"); } catch { }
    }

    /// Three applies in a row failed: catalog.db is made again from every shard the pointer names, from the cache, the bundle or the
    /// network. user.db is not touched.
    private async Task<SyncOutcome> RebuildAll(VerifiedPointer pointer, SyncState state, string reason)
    {
        var files = new List<ShardFile>();
        foreach (var (name, entry) in pointer.Payload.Shards.OrderBy(p => p.Key, StringComparer.Ordinal))
        {
            if (Config.Rules.RuleFor(name) is null) continue;
            if (await ShardData(name, entry, pointer, state).ConfigureAwait(false) is not ShardResult.Data data)
                return new SyncOutcome.ApplyFailed(state.FailedApplies, reason);
            try { files.Add(Catalog.Unpack(name, entry.H, data.Bytes)); }
            catch { return new SyncOutcome.ApplyFailed(state.FailedApplies, reason); }
        }
        try
        {
            Catalog.Rebuild(files);
            state.FailedApplies = 0;
            state.UpdatedAt = Config.Clock();
            return new SyncOutcome.Rebuilt(pointer.Payload.Seq);
        }
        catch (Exception error)
        {
            return new SyncOutcome.ApplyFailed(state.FailedApplies, error.Message);
        }
    }
}
