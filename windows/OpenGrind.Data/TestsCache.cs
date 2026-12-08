using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenGrind.Data;

/// Hidden tests on disk: each question's tests are one xz file, `t/<hash>`, downloaded the first time Practice opens
/// the question and kept compressed. Past 500 MB the least recently used go, never the one in use. "Download all" turns the limit off.
public sealed class TestsCache
{
    public const long DefaultLimit = 500L * 1_048_576;

    public abstract class TestsError(string message) : Exception(message)
    {
        public sealed class Offline() : TestsError("Submit needs this question's tests, and they haven't been downloaded. Connect to the internet once; after that they stay on this computer.");
        public sealed class NotThere(string hash) : TestsError("This question's tests weren't on the server.")
        {
            public string Hash { get; } = hash;
        }
        public sealed class Damaged(string hash) : TestsError("This question's tests arrived damaged. Try again.")
        {
            public string Hash { get; } = hash;
        }
    }

    public sealed record Entry(string Hash, long Bytes, DateTimeOffset LastUsed);

    public string Folder { get; }
    private readonly string policyFile;
    private readonly IFetching fetcher;
    private readonly long limit;
    private readonly Func<DateTimeOffset> now;
    private readonly Lock gate = new();
    private readonly Dictionary<string, Task<byte[]>> inFlight = [];
    /// Hashes in use right now: the open question's, and every caller's `protecting` until its call is over. Eviction skips them.
    private readonly Dictionary<string, int> inUse = [];
    private HashSet<string> openQuestion = [];

    /// `folder` is `tests/` under the app's data folder.
    public TestsCache(string folder, IFetching fetcher, long limit = DefaultLimit, Func<DateTimeOffset>? now = null)
    {
        Folder = folder;
        policyFile = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(System.IO.Path.TrimEndingDirectorySeparator(folder))!, "tests-policy.json");
        this.fetcher = fetcher;
        this.limit = limit;
        this.now = now ?? (() => DateTimeOffset.UtcNow);
    }

    // Policy

    internal sealed record Policy([property: JsonRequired] bool Unlimited);

    /// "Download all" was used: the limit is off, and Settings says so.
    public bool IsUnlimited
    {
        get
        {
            try { return JsonSerializer.Deserialize(File.ReadAllBytes(policyFile), DataJson.Default.Policy)?.Unlimited ?? false; }
            catch { return false; }
        }
        set
        {
            try { AtomicFile.Write(policyFile, JsonSerializer.SerializeToUtf8Bytes(new Policy(value), DataJson.Default.Policy)); } catch { }
        }
    }

    // Reading

    public bool Has(string hash) => File.Exists(System.IO.Path.Combine(Folder, hash));

    /// The tests as JSON, decompressed, and marked as just used. Null when this computer doesn't have them. Reads and unpacks: call it
    /// off the UI thread.
    public byte[]? Read(string hash)
    {
        var path = System.IO.Path.Combine(Folder, hash);
        byte[] compressed;
        try { compressed = File.ReadAllBytes(path); } catch { return null; }
        byte[]? data = null;
        if (Pointer.FileHash(compressed) == hash)
        {
            try { data = Xz.Decompress(compressed); } catch { }
        }
        if (data is null)
        {
            try { File.Delete(path); } catch { }  // a damaged copy is no copy
            return null;
        }
        try { File.SetLastWriteTimeUtc(path, now().UtcDateTime); } catch { }
        return data;
    }

    /// The tests for a question: from disk if they're there, else downloaded once, checked against the hash in `core`, and kept.
    /// Two callers asking at once share one download. `protecting` are hashes in use (the open question's), which are never evicted.
    public async Task<byte[]> Tests(string hash, string shardBase, HashSet<string>? protecting = null)
    {
        // A hash goes into a file name and a URL: 32 lowercase hex characters, or it is refused.
        if (hash.Length != 32 || !hash.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f')) throw new TestsError.NotThere(hash);
        var held = new HashSet<string>(protecting ?? []) { hash };
        lock (gate) foreach (var h in held) inUse[h] = inUse.GetValueOrDefault(h) + 1;
        try
        {
            if (Read(hash) is { } have) return have;
            Task<byte[]> task;
            lock (gate)
            {
                if (!inFlight.TryGetValue(hash, out task!))
                {
                    task = Task.Run(() => Download(hash, shardBase));
                    inFlight[hash] = task;
                }
            }
            try { return await task.ConfigureAwait(false); }
            finally { lock (gate) inFlight.Remove(hash); }
        }
        finally
        {
            lock (gate)
            {
                foreach (var h in held)
                {
                    var left = inUse.GetValueOrDefault(h, 1) - 1;
                    if (left == 0) inUse.Remove(h); else inUse[h] = left;
                }
            }
        }
    }

    /// The question that is open: its tests are never evicted, whoever asks for what else. Set when a room opens, cleared when it closes.
    public void SetOpenQuestion(HashSet<string> hashes) { lock (gate) openQuestion = hashes; }

    private async Task<byte[]> Download(string hash, string shardBase)
    {
        if (!Uri.TryCreate($"{shardBase}/t/{hash}", UriKind.Absolute, out var url)) throw new TestsError.NotThere(hash);
        FetchResult result;
        try { result = await fetcher.Get(url, null).ConfigureAwait(false); } catch { throw new TestsError.Offline(); }
        if (result.Status != 200) throw result.Status == 404 ? new TestsError.NotThere(hash) : new TestsError.Offline();
        byte[]? data = null;
        if (Pointer.FileHash(result.Body) == hash)
        {
            try { data = Xz.Decompress(result.Body); } catch { }
        }
        if (data is null) throw new TestsError.Damaged(hash);
        Directory.CreateDirectory(Folder);
        var path = System.IO.Path.Combine(Folder, hash);
        AtomicFile.Write(path, result.Body);
        try { File.SetLastWriteTimeUtc(path, now().UtcDateTime); } catch { }
        Evict();
        return data;
    }

    // Space

    public List<Entry> Entries()
    {
        try
        {
            return new DirectoryInfo(Folder).GetFiles().Select(f => new Entry(f.Name, f.Length, new DateTimeOffset(f.LastWriteTimeUtc, TimeSpan.Zero))).ToList();
        }
        catch { return []; }
    }

    public long UsedBytes => Entries().Sum(e => e.Bytes);

    /// Removes the least recently used until the folder fits the limit. Does nothing with the limit off.
    public int Evict(HashSet<string>? protecting = null)
    {
        if (IsUnlimited) return 0;
        HashSet<string> keep;
        lock (gate) keep = [.. inUse.Keys, .. openQuestion];
        keep.UnionWith(protecting ?? []);
        var total = UsedBytes;
        var removed = 0;
        foreach (var entry in Entries().OrderBy(e => e.LastUsed))
        {
            if (total <= limit || keep.Contains(entry.Hash)) continue;
            try { File.Delete(System.IO.Path.Combine(Folder, entry.Hash)); } catch { }
            total -= entry.Bytes;
            removed += 1;
        }
        return removed;
    }

    /// Settings → Clear tests. Progress is not here and is not touched. The limit comes back on.
    public void Clear()
    {
        try { Directory.Delete(Folder, recursive: true); } catch { }
        IsUnlimited = false;
    }

    /// What Download all did: how many files came, and which did not (missing on the server, or damaged on the way).
    public sealed record DownloadReport
    {
        public int Fetched { get; set; }
        public List<string> Failed { get; set; } = [];
    }

    /// Settings → Download all tests (about 1.1 GB): turns the limit off, then fetches what's missing, a few at a time. `progress`
    /// gets (done, total). A file that can't be had is reported and the rest go on; losing the connection, or cancelling, stops the run
    /// and puts the limit back (it is off only while the files it allows are there to keep).
    public async Task<DownloadReport> DownloadAll(
        List<(string Hash, int Bytes)> wanted, string shardBase, int parallel = 6, Action<int, int>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var before = IsUnlimited;
        IsUnlimited = true;
        var missing = wanted.Where(w => !Has(w.Hash)).ToList();
        using var queue = missing.GetEnumerator();
        var done = 0;
        var report = new DownloadReport();
        async Task<string?> Fetch(string hash)
        {
            try { _ = await Tests(hash, shardBase).ConfigureAwait(false); return null; }
            catch (TestsError.NotThere) { return hash; }
            catch (TestsError.Damaged) { return hash; }
        }
        try
        {
            var running = new List<Task<string?>>();
            for (var i = 0; i < parallel; i++)
            {
                if (!queue.MoveNext()) break;
                running.Add(Fetch(queue.Current.Hash));
            }
            while (running.Count > 0)
            {
                var finished = await Task.WhenAny(running).ConfigureAwait(false);
                running.Remove(finished);
                var result = await finished.ConfigureAwait(false);
                done += 1;
                if (result is not null) report.Failed.Add(result); else report.Fetched += 1;
                progress?.Invoke(done, missing.Count);
                cancellationToken.ThrowIfCancellationRequested();
                if (queue.MoveNext()) running.Add(Fetch(queue.Current.Hash));
            }
        }
        catch
        {
            IsUnlimited = before;
            throw;
        }
        return report;
    }
}
