using System.Formats.Tar;
using System.IO.Compression;
using System.Security.Cryptography;
using OpenGrind.Core;

namespace OpenGrind.Runner;

/// Where a stack's packages stand, for the start sheet's row.
public abstract record PackageState
{
    /// Unpacked and checked, in this folder.
    public sealed record Ready(string Folder) : PackageState;
    /// Not here; `Bytes` is what fetching them downloads.
    public sealed record Missing(long Bytes) : PackageState;
    public sealed record Downloading(long Received, long Total) : PackageState;
    /// The last try failed; `Reason` is plain words, and a new `Provide` tries again.
    public sealed record Failed(string Reason) : PackageState;
}

/// Downloads a stack's packages once, from their public registries, into the app's data folder, checks each against its pinned
/// size and SHA-256, and unpacks them the one way a run reads them:
///
///     <root>\<stack id>\<list hash, 16>\jars\*.jar             Java: the jars as they are
///     <root>\<stack id>\<list hash, 16>\site\                  Python: every wheel unzipped into one folder
///     <root>\<stack id>\<list hash, 16>\node_modules\<name>\   npm: each tarball at its path, scoped and nested names kept
///     <root>\<stack id>\<list hash, 16>\ready                  the list hash, written last
///     <root>\downloads\<sha256, 16>-<file>                     the checked files, kept so a new list fetches only what changed
///
/// A folder is used only once `ready` holds its list's hash, so a fetch cut off half-way is never read; a new list's folder replaces
/// the old one's. Callers asking for one stack
/// at once share one fetch; two processes fetching together each unpack into their own staging folder and the first to finish wins.
/// The finished folder is granted to the code runner's AppContainer, as a downloaded runtime is.
public sealed class PackageStore
{
    public static PackageStore Shared { get; set; } = new(DefaultRoot);

    /// `%LocalAppData%\OpenGrind\packages`, or the package's LocalState (`DataHome`).
    public static string DefaultRoot => Path.Combine(DataHome.Root, "packages");

    /// Fetches one file into a temporary file: HttpClient's download, or a test's stand-in.
    public delegate Task<string> FetchType(Uri url, CancellationToken cancellationToken);

    public string Root { get; }
    private readonly FetchType fetch;
    /// How many files download at once.
    private const int Parallel = 6;
    private readonly Lock gate = new();
    private readonly Dictionary<string, Task<string>> inFlight = [];
    private readonly Dictionary<string, PackageState> states = [];
    private readonly Dictionary<string, List<Action<PackageState>>> observers = [];

    private static readonly HttpClient http = new() { Timeout = TimeSpan.FromMinutes(10) };

    public PackageStore(string root, FetchType? fetch = null)
    {
        Root = root;
        this.fetch = fetch ?? DownloadToTemporary;
    }

    private static async Task<string> DownloadToTemporary(Uri url, CancellationToken cancellationToken)
    {
        using var response = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        if (!response.IsSuccessStatusCode) throw new Failure($"the registry answered {(int)response.StatusCode}");
        var file = Path.Combine(Path.GetTempPath(), "opengrind-package-" + Guid.NewGuid().ToString("N"));
        await using (var source = await response.Content.ReadAsStreamAsync(cancellationToken))
        await using (var target = File.Create(file))
            await source.CopyToAsync(target, cancellationToken);
        return file;
    }

    internal sealed class Failure(string why) : Exception(why);

    public string FolderFor(Stack stack) => Path.Combine(Root, stack.Id, stack.ListHash[..16]);

    /// The unpacked folder when it is ready, without starting anything.
    public string? ReadyFolder(Stack stack)
    {
        var folder = FolderFor(stack);
        try
        {
            return File.ReadAllText(Path.Combine(folder, "ready")).Trim() == stack.ListHash ? folder : null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    /// Where the stack's packages stand now.
    public PackageState State(Stack stack)
    {
        if (ReadyFolder(stack) is { } folder) return new PackageState.Ready(folder);
        lock (gate) if (states.TryGetValue(stack.ListHash, out var known)) return known;
        return new PackageState.Missing(stack.TotalBytes);
    }

    /// The unpacked folder, fetching what isn't here first. `progress` hears every change while this call waits.
    public async Task<string> Provide(Stack stack, Action<PackageState>? progress = null, CancellationToken cancellationToken = default)
    {
        if (ReadyFolder(stack) is { } ready) return ready;
        var key = stack.ListHash;
        Task<string> task;
        lock (gate)
        {
            if (progress is not null)
            {
                if (!observers.TryGetValue(key, out var list)) observers[key] = list = [];
                list.Add(progress);
            }
            if (!inFlight.TryGetValue(key, out var running))
            {
                running = Task.Run(() => FetchAndUnpack(stack));
                inFlight[key] = running;
            }
            task = running;
        }
        try
        {
            var folder = await task.WaitAsync(cancellationToken);
            Finish(key, new PackageState.Ready(folder));
            return folder;
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            Finish(key, new PackageState.Failed(Plain(error)));
            throw;
        }
    }

    private void Finish(string key, PackageState state)
    {
        lock (gate) inFlight.Remove(key);
        Report(key, state);
        lock (gate)
        {
            observers.Remove(key);
            if (state is PackageState.Ready) states.Remove(key);
        }
    }

    private void Report(string key, PackageState state)
    {
        List<Action<PackageState>> listening;
        lock (gate)
        {
            states[key] = state;
            listening = observers.TryGetValue(key, out var list) ? [.. list] : [];
        }
        foreach (var observer in listening) observer(state);
    }

    internal static string Plain(Exception error) => error switch
    {
        Failure failure => failure.Message,
        HttpRequestException => "The download didn't finish: check the internet connection and try again.",
        TaskCanceledException => "The download took too long and was stopped. Try again.",
        IOException io when io.HResult is unchecked((int)0x80070070) or 28 => "There isn't enough disk space for it.",
        UnauthorizedAccessException => OperatingSystem.IsLinux()
            ? "OpenGrind couldn't write to its data folder."
            : "OpenGrind couldn't write to its folder in AppData\\Local.",
        _ => error.Message,
    };

    private async Task<string> FetchAndUnpack(Stack stack)
    {
        var key = stack.ListHash;
        var downloads = Path.Combine(Root, "downloads");
        Directory.CreateDirectory(downloads);
        var total = stack.TotalBytes;
        Report(key, new PackageState.Downloading(0, total));

        // Fetch what isn't already checked in the downloads folder, a few at a time.
        long received = 0;
        var missing = new List<Stack.Package>();
        foreach (var package in stack.Packages)
        {
            if (Checked(DownloadOf(package, downloads), package)) received += package.Size;
            else missing.Add(package);
        }
        Report(key, new PackageState.Downloading(received, total));
        using (var slots = new SemaphoreSlim(Parallel))
        {
            var jobs = missing.Select(async package =>
            {
                await slots.WaitAsync();
                try
                {
                    var bytes = await FetchOne(package, downloads, fetch);
                    Report(key, new PackageState.Downloading(Interlocked.Add(ref received, bytes), total));
                }
                finally
                {
                    slots.Release();
                }
            }).ToList();
            await Task.WhenAll(jobs);
        }

        // Unpack into a staging folder of this call's own, then move it into place.
        var folder = FolderFor(stack);
        var parent = Path.GetDirectoryName(folder)!;
        Directory.CreateDirectory(parent);
        var staging = Path.Combine(parent, ".partial-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(staging);
            // Parents before the packages nested in them.
            foreach (var package in stack.Packages.OrderBy(p => (p.Path ?? "").Length))
                Unpack(package, DownloadOf(package, downloads), stack.Language, staging);
            File.WriteAllText(Path.Combine(staging, "ready"), key);
            if (ReadyFolder(stack) is { } ready) return ready;
            try { if (Directory.Exists(folder)) Directory.Delete(folder, recursive: true); } catch (IOException) { }
            try
            {
                Directory.Move(staging, folder);
            }
            catch (IOException)
            {
                // Another process moved its own copy in first.
                if (ReadyFolder(stack) is { } theirs) return theirs;
                throw;
            }
            Sandbox.GrantRead(folder);
            Prune(folder);
            return folder;
        }
        finally
        {
            try { if (Directory.Exists(staging)) Directory.Delete(staging, recursive: true); } catch { }
        }
    }

    /// Removes the stack's folders for older lists, leaving another process's staging folders alone.
    internal static void Prune(string folder)
    {
        var parent = Path.GetDirectoryName(folder)!;
        foreach (var entry in Directory.GetDirectories(parent))
        {
            var name = Path.GetFileName(entry);
            if (name == Path.GetFileName(folder) || name.StartsWith('.')) continue;
            try { Directory.Delete(entry, recursive: true); } catch { }
        }
    }

    internal static string DownloadOf(Stack.Package package, string downloads) =>
        Path.Combine(downloads, $"{package.Sha256[..16]}-{package.File}");

    /// Whether a downloaded file is the pinned one.
    internal static bool Checked(string file, Stack.Package package)
    {
        try
        {
            if (!File.Exists(file) || new FileInfo(file).Length != package.Size) return false;
            using var stream = File.OpenRead(file);
            return Convert.ToHexStringLower(SHA256.HashData(stream)) == package.Sha256;
        }
        catch (IOException)
        {
            return false;
        }
    }

    /// Fetches one package into the downloads folder, tried three times, and returns its size.
    private static async Task<long> FetchOne(Stack.Package package, string downloads, FetchType fetch)
    {
        var target = DownloadOf(package, downloads);
        Exception last = new Failure($"{package.File} didn't match its pinned size and SHA-256");
        for (var attempt = 0; attempt < 3; attempt++)
        {
            try
            {
                var temporary = await fetch(new Uri(package.Upstream), CancellationToken.None);
                // Moved beside the target first: a temporary file may be on another volume.
                var partial = Path.Combine(downloads, $".{Guid.NewGuid():N}.partial");
                File.Move(temporary, partial);
                if (!Checked(partial, package))
                {
                    try { File.Delete(partial); } catch { }
                    last = new Failure($"{package.File} didn't match its pinned size and SHA-256");
                    continue;
                }
                try
                {
                    File.Move(partial, target, overwrite: true);
                }
                catch (IOException)
                {
                    // Another process put the same file there first.
                    try { File.Delete(partial); } catch { }
                    if (!Checked(target, package)) throw;
                }
                return package.Size;
            }
            catch (Exception error) when (error is not Failure)
            {
                last = error;
            }
        }
        throw last;
    }

    internal static void Unpack(Stack.Package package, string file, CodeLanguage language, string staging)
    {
        switch (language)
        {
            case CodeLanguage.Java:
                var jars = Path.Combine(staging, "jars");
                Directory.CreateDirectory(jars);
                File.Copy(file, Path.Combine(jars, package.File));
                break;
            case CodeLanguage.Python:
                var site = Path.Combine(staging, "site");
                Directory.CreateDirectory(site);
                ZipFile.ExtractToDirectory(file, site, overwriteFiles: true);
                break;
            default:
                if (package.Path is not { } path) throw new Failure($"couldn't unpack: {package.Name} has no path");
                var work = Path.Combine(staging, ".unpack-" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(work);
                try
                {
                    using (var stream = File.OpenRead(file))
                    using (var gzip = new GZipStream(stream, CompressionMode.Decompress))
                        TarFile.ExtractToDirectory(gzip, work, overwriteFiles: true);
                    // The tarball's one top folder ("package", or another name) is the package.
                    var top = Directory.GetFileSystemEntries(work);
                    if (top.Length != 1 || !Directory.Exists(top[0])) throw new Failure($"couldn't unpack: {package.File} has {top.Length} top folders");
                    var target = Path.Combine(staging, path.Replace('/', Path.DirectorySeparatorChar));
                    Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                    if (Directory.Exists(target))
                    {
                        // A package nested in this one was unpacked first.
                        foreach (var entry in Directory.GetFileSystemEntries(top[0]))
                        {
                            var destination = Path.Combine(target, Path.GetFileName(entry));
                            if (File.Exists(destination) || Directory.Exists(destination)) continue;
                            if (Directory.Exists(entry)) Directory.Move(entry, destination);
                            else File.Move(entry, destination);
                        }
                    }
                    else
                    {
                        Directory.Move(top[0], target);
                    }
                }
                finally
                {
                    try { Directory.Delete(work, recursive: true); } catch { }
                }
                break;
        }
    }
}
