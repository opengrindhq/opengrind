using System.Security.Cryptography;
using OpenGrind.Session;

namespace OpenGrind.Speech;

/// The speech models: what is on disk, downloads with progress and a SHA-256 check, and loading (the Mac's `ModelManager`, with our own
/// files and no FluidAudio). Models are loaded once and shared; every interview gets the same loaded engines, until `Release`
/// disposes them a few minutes after the last session.
///
/// A download writes `<name>.part` beside the file and moves it into place only when its size and hash are right; an interrupted one
/// carries on from where it stopped. A file OpenGrind hosts comes from the files host in parts, each checked, with its pinned upstream address as
/// the fallback. Never starts a download behind the candidate's back: `Ensure` loads what is on disk and fails when it isn't.
public sealed class SpeechModelManager : IDisposable
{
    public string Root { get; }
    private readonly HttpClient http;
    private readonly Func<ModelManager.Model, IReadOnlyList<ModelFile>?> files;
    private readonly Func<string, ModelFile?> voiceFiles;
    private readonly Dictionary<string, Task> voiceDownloads = [];
    private readonly Dictionary<ModelManager.Model, ModelManager.Status> statuses = [];
    private readonly Dictionary<ModelManager.Model, Task> downloads = [];
    private readonly Dictionary<ModelManager.Model, Task> loading = [];
    private readonly Lock gate = new();

    /// Raised for every change of a model's status, from any thread.
    public event Action<ModelManager.Model, ModelManager.Status>? StatusChanged;

    // What is loaded.
    private SileroVoiceModel? silero;
    private SmartTurnDetector? smartTurn;
    private ParakeetEouTranscriber? streaming;
    private ParakeetTdtTranscriber? turn;
    private PocketTts? pocket;
    private readonly bool ownsHttp;

    /// `files`, `voiceFiles` and `http` can be replaced in tests (a fake server and a small manifest).
    public SpeechModelManager(string root, HttpClient? http = null, Func<ModelManager.Model, IReadOnlyList<ModelFile>?>? files = null,
        Func<string, ModelFile?>? voiceFiles = null)
    {
        Root = root;
        ownsHttp = http is null;
        this.http = http ?? new HttpClient { Timeout = TimeSpan.FromHours(2) };
        this.files = files ?? ModelFiles.Files;
        this.voiceFiles = voiceFiles ?? ModelFiles.VoiceFile;
    }

    public ModelManager.Status StatusOf(ModelManager.Model model)
    {
        lock (gate) return statuses.GetValueOrDefault(model) ?? new ModelManager.Status.Idle();
    }

    public Dictionary<ModelManager.Model, ModelManager.Status> AllStatuses()
    {
        lock (gate) return Enum.GetValues<ModelManager.Model>().ToDictionary(m => m, m => statuses.GetValueOrDefault(m) ?? new ModelManager.Status.Idle());
    }

    /// Whether this build has files to download for `model`.
    public bool IsAvailable(ModelManager.Model model) => files(model) is not null;

    public bool IsDownloaded(ModelManager.Model model) =>
        files(model) is { } list && list.All(f => new FileInfo(Path.Combine(Root, f.RelativePath)) is { Exists: true } info && info.Length == f.Size);

    private void Set(ModelManager.Model model, ModelManager.Status status)
    {
        lock (gate) statuses[model] = status;
        StatusChanged?.Invoke(model, status);
    }

    // Downloading

    /// Downloads `model` without loading it, with progress in `StatusOf`. A model already on disk, or already downloading, isn't fetched twice.
    public Task Download(ModelManager.Model model, CancellationToken cancellationToken = default)
    {
        if (IsDownloaded(model)) return Task.CompletedTask;
        lock (gate)
        {
            if (downloads.TryGetValue(model, out var running)) return running;
            var task = Fetch(model, cancellationToken);
            downloads[model] = task;
            return task;
        }
    }

    /// Whether the built-in voice `name` is on disk, complete.
    public bool HasVoiceFile(string name) =>
        voiceFiles(name) is { } file && new FileInfo(Path.Combine(Root, file.RelativePath)) is { Exists: true } info && info.Length == file.Size;

    /// Makes sure a built-in voice's file is on disk, fetching it (about 6 MB, pinned and SHA-256 checked) the first time the voice is
    /// chosen, as the Mac's does. Throws a `DownloadException` when the voice isn't one this build offers or the fetch fails.
    public Task EnsureVoice(string name, CancellationToken cancellationToken = default)
    {
        if (voiceFiles(name) is not { } file) return Task.FromException(new DownloadException(DownloadFailureKind.Other, $"{name} isn't a voice this build can fetch."));
        if (HasVoiceFile(name)) return Task.CompletedTask;
        lock (gate)
        {
            if (voiceDownloads.TryGetValue(name, out var running)) return running;
            var task = FetchVoice(name, file, cancellationToken);
            voiceDownloads[name] = task;
            return task;
        }
    }

    private async Task FetchVoice(string name, ModelFile file, CancellationToken cancellationToken)
    {
        await Task.Yield();
        try { await Download(file, Path.Combine(Root, file.RelativePath), _ => { }, cancellationToken).ConfigureAwait(false); }
        catch (Exception error) when (error is not DownloadException)
        {
            var kind = DownloadFailure.Classify(error);
            throw new DownloadException(kind, Describe(kind, error), error);
        }
        finally
        {
            lock (gate) voiceDownloads.Remove(name);
        }
    }

    private async Task Fetch(ModelManager.Model model, CancellationToken cancellationToken)
    {
        await Task.Yield();
        try
        {
            if (files(model) is not { } list) throw new DownloadException(DownloadFailureKind.Other, $"{model.DisplayName} isn't available on Windows.");
            var total = list.Sum(f => f.Size);
            long done = 0;
            Set(model, new ModelManager.Status.Downloading(null));
            foreach (var file in list)
            {
                var destination = Path.Combine(Root, file.RelativePath);
                if (new FileInfo(destination) is { Exists: true } existing && existing.Length == file.Size)
                {
                    done += file.Size;
                    continue;
                }
                var before = done;
                await Download(file, destination, received => Set(model, new ModelManager.Status.Downloading((before + received) / (double)total)), cancellationToken)
                    .ConfigureAwait(false);
                done += file.Size;
            }
            ModelNotices.Write(model, Root);
            Set(model, new ModelManager.Status.Idle());
        }
        catch (Exception error)
        {
            var kind = DownloadFailure.Classify(error);
            Set(model, new ModelManager.Status.Failed(Describe(kind, error)));
            throw error is DownloadException ? error : new DownloadException(kind, Describe(kind, error), error);
        }
        finally
        {
            lock (gate) downloads.Remove(model);
        }
    }

    private static string Describe(DownloadFailureKind kind, Exception error) => kind switch
    {
        DownloadFailureKind.Offline => "The connection dropped.",
        DownloadFailureKind.DiskFull => "The disk is full.",
        DownloadFailureKind.CannotSave => $"The file couldn't be saved: {error.Message}",
        DownloadFailureKind.Server => error is DownloadException ? error.Message : "The download server answered with an error.",
        _ => error.Message,
    };

    private async Task Download(ModelFile file, string destination, Action<long> progress, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        var part = destination + ".part";
        var have = new FileInfo(part) is { Exists: true } info ? info.Length : 0;
        if (have > file.Size)
        {
            File.Delete(part);
            have = 0;
        }
        if (have < file.Size)
        {
            if (file.Parts is { Count: > 0 } pieces)
            {
                // Our own host first, a part at a time. When it fails, the upstream address has the same bytes (the pins are the same) and carries on
                // from the last part that was checked.
                try { await FetchParts(file, pieces, part, progress, cancellationToken).ConfigureAwait(false); }
                catch (Exception error) when (IsHostFailure(error))
                {
                    have = new FileInfo(part) is { Exists: true } kept ? kept.Length : 0;
                    await FetchWhole(file, part, have, progress, cancellationToken).ConfigureAwait(false);
                }
            }
            else
            {
                await FetchWhole(file, part, have, progress, cancellationToken).ConfigureAwait(false);
            }
        }
        if (new FileInfo(part).Length != file.Size)
        {
            // Left in place: the next try carries on from it.
            throw new DownloadException(DownloadFailureKind.Offline, $"{file.Name} stopped short.");
        }
        string hash;
        await using (var check = File.OpenRead(part)) hash = Convert.ToHexStringLower(await SHA256.HashDataAsync(check, cancellationToken).ConfigureAwait(false));
        if (!string.Equals(hash, file.Sha256, StringComparison.OrdinalIgnoreCase))
        {
            File.Delete(part);
            throw new DownloadException(DownloadFailureKind.Server, $"{file.Name} isn't the file it should be (its SHA-256 differs); it was thrown away.");
        }
        File.Move(part, destination, overwrite: true);
    }

    /// Whether `error` is the files host failing (no answer, an error status, a part that isn't the one the manifest names), as against
    /// the disk or the person cancelling, which another address wouldn't help.
    private static bool IsHostFailure(Exception error) => error is HttpRequestException
        or DownloadException { Kind: DownloadFailureKind.Server or DownloadFailureKind.Offline }
        or IOException { InnerException: HttpRequestException or System.Net.Sockets.SocketException }
        or TaskCanceledException { InnerException: TimeoutException };

    /// Fetches the file from the host a part at a time, each part checked against its own hash before the next. The partial file holds only
    /// whole parts that were checked: on a failure, and when it is carried on, it is cut back to the last one.
    private async Task FetchParts(ModelFile file, IReadOnlyList<ModelPart> parts, string partFile, Action<long> progress, CancellationToken cancellationToken)
    {
        var have = new FileInfo(partFile) is { Exists: true } info ? info.Length : 0;
        long offset = 0;
        var next = 0;
        while (next < parts.Count && offset + parts[next].Bytes <= have)
        {
            offset += parts[next].Bytes;
            next++;
        }
        Truncate(partFile, offset);
        progress(offset);
        for (; next < parts.Count; next++)
        {
            var piece = parts[next];
            try
            {
                await FetchPart(piece, partFile, offset, received => progress(offset + received), cancellationToken).ConfigureAwait(false);
            }
            catch
            {
                Truncate(partFile, offset);
                throw;
            }
            offset += piece.Bytes;
            progress(offset);
        }
    }

    private async Task FetchPart(ModelPart piece, string partFile, long offset, Action<long> progress, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, piece.Url);
        using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        using var hasher = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        await using var source = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        await using var target = new FileStream(partFile, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None, 1 << 16);
        target.Seek(offset, SeekOrigin.Begin);
        var buffer = new byte[1 << 16];
        long received = 0, lastReport = 0;
        int n;
        while ((n = await source.ReadAsync(buffer, cancellationToken).ConfigureAwait(false)) > 0)
        {
            received += n;
            if (received > piece.Bytes) throw new DownloadException(DownloadFailureKind.Server, "A piece of the file is longer than it should be.");
            hasher.AppendData(buffer, 0, n);
            await target.WriteAsync(buffer.AsMemory(0, n), cancellationToken).ConfigureAwait(false);
            if (received - lastReport >= 256 * 1024)
            {
                lastReport = received;
                progress(received);
            }
        }
        if (received != piece.Bytes) throw new DownloadException(DownloadFailureKind.Offline, "A piece of the file stopped short.");
        if (!Convert.ToHexStringLower(hasher.GetHashAndReset()).StartsWith(piece.Hash, StringComparison.OrdinalIgnoreCase))
            throw new DownloadException(DownloadFailureKind.Server, "A piece of the file isn't the one it should be (its SHA-256 differs).");
        progress(received);
    }

    private static void Truncate(string path, long length)
    {
        if (!File.Exists(path)) return;
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Write, FileShare.None);
        if (stream.Length != length) stream.SetLength(length);
    }

    /// Fetches the file in one request from its pinned upstream address, carrying on from `have` bytes already in the partial file.
    private async Task FetchWhole(ModelFile file, string part, long have, Action<long> progress, CancellationToken cancellationToken)
    {
        if (have >= file.Size) return;
        using var request = new HttpRequestMessage(HttpMethod.Get, file.Url);
        if (have > 0) request.Headers.Range = new System.Net.Http.Headers.RangeHeaderValue(have, null);
        using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
        if (response.StatusCode == System.Net.HttpStatusCode.RequestedRangeNotSatisfiable)
        {
            File.Delete(part);
            throw new DownloadException(DownloadFailureKind.Server, $"The server wouldn't carry on {file.Name}; try again.");
        }
        response.EnsureSuccessStatusCode();
        var resumed = have > 0 && response.StatusCode == System.Net.HttpStatusCode.PartialContent;
        if (!resumed) have = 0;
        await using var source = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        await using var target = new FileStream(part, resumed ? FileMode.Append : FileMode.Create, FileAccess.Write, FileShare.None, 1 << 16);
        var buffer = new byte[1 << 16];
        var received = have;
        var lastReport = 0L;
        progress(received);
        int n;
        while ((n = await source.ReadAsync(buffer, cancellationToken).ConfigureAwait(false)) > 0)
        {
            await target.WriteAsync(buffer.AsMemory(0, n), cancellationToken).ConfigureAwait(false);
            received += n;
            if (received - lastReport >= 256 * 1024)
            {
                lastReport = received;
                progress(received);
            }
        }
        progress(received);
    }

    // Loading

    /// Loads `model` from disk (never downloads) and warms it. Fails when it isn't downloaded.
    public Task Ensure(ModelManager.Model model)
    {
        lock (gate)
        {
            if (StatusOf(model) is ModelManager.Status.Ready) return Task.CompletedTask;
            if (loading.TryGetValue(model, out var running)) return running;
            var task = Load(model);
            loading[model] = task;
            return task;
        }
    }

    private async Task Load(ModelManager.Model model)
    {
        await Task.Yield();
        try
        {
            if (!IsDownloaded(model)) throw new InvalidOperationException($"{model.DisplayName} isn't downloaded");
            Set(model, new ModelManager.Status.Loading());
            await Task.Run(() => LoadFiles(model)).ConfigureAwait(false);
            Set(model, new ModelManager.Status.Ready());
        }
        catch (Exception error)
        {
            Set(model, new ModelManager.Status.Failed(error.Message));
            throw;
        }
        finally
        {
            lock (gate) loading.Remove(model);
        }
    }

    private void LoadFiles(ModelManager.Model model)
    {
        var silence = new float[16_000];
        switch (model)
        {
            case ModelManager.Model.Vad:
                silero = new SileroVoiceModel(Path.Combine(Root, "silero", "silero_vad.onnx"));
                silero.Probability(new float[4096], 4096).GetAwaiter().GetResult();
                smartTurn = new SmartTurnDetector(Path.Combine(Root, "smartturn", "smart-turn-v3.2-gpu.onnx"));
                smartTurn.Predict(silence);
                break;
            case ModelManager.Model.StreamingASR:
                streaming = new ParakeetEouTranscriber(Path.Combine(Root, "eou"));
                streaming.Append(silence).GetAwaiter().GetResult();
                streaming.Reset().GetAwaiter().GetResult();
                break;
            case ModelManager.Model.BatchASR:
                turn = new ParakeetTdtTranscriber(Path.Combine(Root, "tdt"));
                turn.Recognize(silence).GetAwaiter().GetResult();
                break;
            case ModelManager.Model.PocketTTS:
                pocket = new PocketTts(Path.Combine(Root, "pocket"));
                break;
            case ModelManager.Model.VoiceEncoder:
                break;
            default:
                throw new InvalidOperationException($"{model.DisplayName} isn't available on Windows");
        }
    }

    /// Disposes every model that is loaded and not loading now, so its memory goes back (about 1 GB of a voice interview's 1.4 GB;
    /// ONNX Runtime keeps the rest); the next `Ensure` loads it again, as the first did. Status goes back to `Idle`. Nothing handed
    /// out may still be in use: `SpeechStack` calls this only when nothing holds the models.
    public void Release()
    {
        List<IDisposable?> gone = [];
        List<ModelManager.Model> released = [];
        lock (gate)
        {
            bool Releasable(ModelManager.Model model) => statuses.GetValueOrDefault(model) is ModelManager.Status.Ready && !loading.ContainsKey(model);
            if (Releasable(ModelManager.Model.Vad))
            {
                gone.Add(silero);
                gone.Add(smartTurn);
                silero = null;
                smartTurn = null;
                released.Add(ModelManager.Model.Vad);
            }
            if (Releasable(ModelManager.Model.StreamingASR))
            {
                gone.Add(streaming);
                streaming = null;
                released.Add(ModelManager.Model.StreamingASR);
            }
            if (Releasable(ModelManager.Model.BatchASR))
            {
                gone.Add(turn);
                turn = null;
                released.Add(ModelManager.Model.BatchASR);
            }
            if (Releasable(ModelManager.Model.PocketTTS))
            {
                gone.Add(pocket);
                pocket = null;
                released.Add(ModelManager.Model.PocketTTS);
            }
            // Inside the lock, so an `Ensure` from here on loads again rather than hand out what is going.
            foreach (var model in released) statuses[model] = new ModelManager.Status.Idle();
        }
        if (released.Count == 0) return;
        foreach (var model in gone) model?.Dispose();
        foreach (var model in released) StatusChanged?.Invoke(model, new ModelManager.Status.Idle());
        // The managed side (weights read into arrays, the voices' states) is mostly in the large object heap: compact it once, so the
        // memory goes back to Windows now rather than at some later collection.
        System.Runtime.GCSettings.LargeObjectHeapCompactionMode = System.Runtime.GCLargeObjectHeapCompactionMode.CompactOnce;
        GC.Collect();
    }

    // Handing out

    public async Task<SileroVoiceModel> VadModel()
    {
        await Ensure(ModelManager.Model.Vad).ConfigureAwait(false);
        return silero!;
    }

    public async Task<SmartTurnDetector> SmartTurnModel()
    {
        await Ensure(ModelManager.Model.Vad).ConfigureAwait(false);
        return smartTurn!;
    }

    public async Task<ParakeetEouTranscriber> StreamingTranscriber()
    {
        await Ensure(ModelManager.Model.StreamingASR).ConfigureAwait(false);
        return streaming!;
    }

    public async Task<ParakeetTdtTranscriber> TurnTranscriber()
    {
        await Ensure(ModelManager.Model.BatchASR).ConfigureAwait(false);
        return turn!;
    }

    public async Task<PocketTts> Pocket()
    {
        await Ensure(ModelManager.Model.PocketTTS).ConfigureAwait(false);
        return pocket!;
    }

    public void Dispose()
    {
        silero?.Dispose();
        smartTurn?.Dispose();
        streaming?.Dispose();
        turn?.Dispose();
        pocket?.Dispose();
        if (ownsHttp) http.Dispose();
    }
}
