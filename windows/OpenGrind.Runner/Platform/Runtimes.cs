using System.Formats.Tar;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using OpenGrind.Core;
using SharpCompress.Compressors.Xz;

namespace OpenGrind.Runner;

/// One official portable runtime the app may download for a language, pinned by version and by the SHA-256 its publisher lists: python.org's install-manager index for Python, Node's SHASUMS256.txt, the `.sha256sum.txt` beside each Microsoft
/// Build of OpenJDK zip/tarball, python-build-standalone's SHA256SUMS on Linux, and the digest GitHub keeps for each llvm-mingw release file.
public sealed record RuntimePin(
    CodeLanguage Language, string Version, string Url, string Sha256, long Bytes,
    /// The program inside the unpacked folder, and the compiler when it is separate (javac).
    string Executable, string? Compiler = null)
{
    public string Folder => Version;
}

/// The pins, for x64 and Arm64 Windows and Linux. Change a version here, with its hash and size from the publisher's own checksum file.
public static class RuntimePins
{
    public static readonly RuntimePin[] Arm64 =
    [
        new(CodeLanguage.Python, "3.15.2", "https://www.python.org/ftp/python/3.15.2/python-3.15.2-embeddable-arm64.zip",
            "6b9589c9bbfe79b1500a0e35e2acf2df8f844c25380881cc64a925dfc113879a", 13_032_961, "python.exe"),
        new(CodeLanguage.JavaScript, "26.13.1", "https://nodejs.org/dist/v26.13.1/node-v26.13.1-win-arm64.zip",
            "181ebe431b90787113a9e4fc80d38ce86d37888a353a0386de44d2872e48cb97", 37_036_542, "node.exe"),
        new(CodeLanguage.Java, "25.0.5.1", "https://aka.ms/download-jdk/microsoft-jdk-25.0.5.1-1-windows-aarch64.zip",
            "7d1489ade6ba540211efe5a288c73e8315584d5023da1d2a341428ad15640c9c", 216_477_474, @"bin\java.exe", @"bin\javac.exe"),
        new(CodeLanguage.Cpp, "20261117", "https://github.com/mstorsjo/llvm-mingw/releases/download/20261117/llvm-mingw-20261117-ucrt-aarch64.zip",
            "c7f56de1d7aca15196c19083a799205390397b8b87a825aec3485e1e4f3c2cdd", 186_213_427, @"bin\clang++.exe"),
    ];

    public static readonly RuntimePin[] X64 =
    [
        new(CodeLanguage.Python, "3.15.2", "https://www.python.org/ftp/python/3.15.2/python-3.15.2-embeddable-amd64.zip",
            "25d4648d45e5270180015e64ebee166106d3cc980c786a37f8e815e5f44984de", 13_741_193, "python.exe"),
        new(CodeLanguage.JavaScript, "26.13.1", "https://nodejs.org/dist/v26.13.1/node-v26.13.1-win-x64.zip",
            "e2edda75bfb089654705cf65a13b58933bfd5f57148e8ebda916f58a2474f1f7", 41_166_246, "node.exe"),
        new(CodeLanguage.Java, "25.0.5.1", "https://aka.ms/download-jdk/microsoft-jdk-25.0.5.1-1-windows-x64.zip",
            "0c5f4cbd780990d48727d7b65a7be042936548938b286587748f1c71415cf8ee", 221_478_876, @"bin\java.exe", @"bin\javac.exe"),
        new(CodeLanguage.Cpp, "20261117", "https://github.com/mstorsjo/llvm-mingw/releases/download/20261117/llvm-mingw-20261117-ucrt-x86_64.zip",
            "4d002e330a0f703625aa5ccbc37e96f8f824413e163bfc7336774aabd2c3a412", 191_082_415, @"bin\clang++.exe"),
    ];

    /// Linux x64 pins (Python, Node, OpenJDK). C++ uses the host clang++ + libc++ toolchain because upstream Linux LLVM lacks a C sysroot.
    public static readonly RuntimePin[] LinuxX64 =
    [
        new(CodeLanguage.Python, "3.14.11",
            "https://github.com/astral-sh/python-build-standalone/releases/download/20261210/cpython-3.14.11%2B20261210-x86_64-unknown-linux-gnu-install_only_stripped.tar.gz",
            "bb027a7f0d408e7465158d1c3d43af78adc2316ea4479304888064fe5ed5cc0e", 32_759_869, "bin/python3"),
        new(CodeLanguage.JavaScript, "26.13.1",
            "https://nodejs.org/dist/v26.13.1/node-v26.13.1-linux-x64.tar.xz",
            "5c063e46bab0fbc1c17cc445d7ff129cbdcd0471be6ed83b6ab864f8143bc864", 34_093_052, "bin/node"),
        new(CodeLanguage.Java, "25.0.5.1",
            "https://aka.ms/download-jdk/microsoft-jdk-25.0.5.1-1-linux-x64.tar.gz",
            "324a459d9263a8d4dfb8984ab951cf85808c3a67cfc26d015ae691dea36980c3", 224_674_521, "bin/java", "bin/javac"),
    ];

    /// Linux Arm64 pins (Python, Node, OpenJDK).
    public static readonly RuntimePin[] LinuxArm64 =
    [
        new(CodeLanguage.Python, "3.14.11",
            "https://github.com/astral-sh/python-build-standalone/releases/download/20261210/cpython-3.14.11%2B20261210-aarch64-unknown-linux-gnu-install_only_stripped.tar.gz",
            "88836ac078fa09dfc529bcf15bbd94956fb96000bd656cb1b5f78a01bffc1de2", 28_291_659, "bin/python3"),
        new(CodeLanguage.JavaScript, "26.13.1",
            "https://nodejs.org/dist/v26.13.1/node-v26.13.1-linux-arm64.tar.xz",
            "89e1853138db51e8b82d3e98ba9c0d3f2956a28e5e55ea1b7e12d25aae92d5dd", 33_053_848, "bin/node"),
        new(CodeLanguage.Java, "25.0.5.1",
            "https://aka.ms/download-jdk/microsoft-jdk-25.0.5.1-1-linux-aarch64.tar.gz",
            "bae16f414b940455a6642580e3ba1d24f27e043892ead6cdfb5641332f6ce60d", 222_518_805, "bin/java", "bin/javac"),
    ];

    /// The pins for this machine's OS and processor, or none.
    public static RuntimePin[] ForThisMachine =>
        OperatingSystem.IsWindows() ? RuntimeInformation.OSArchitecture switch
        {
            Architecture.Arm64 => Arm64,
            Architecture.X64 => X64,
            _ => [],
        }
        : OperatingSystem.IsLinux() ? RuntimeInformation.OSArchitecture switch
        {
            Architecture.Arm64 => LinuxArm64,
            Architecture.X64 => LinuxX64,
            _ => [],
        }
        : [];

    public static RuntimePin? For(CodeLanguage language) => ForThisMachine.FirstOrDefault(p => p.Language == language);
}

/// Where a language's runtime stands, for Settings' Languages pane and the start sheet.
public abstract record RuntimeState
{
    /// A suitable runtime was found on this PC, or the downloaded one is unpacked and checked.
    public sealed record Ready(Toolchain Toolchain) : RuntimeState;
    /// Not here yet, and nothing is fetching it. `Bytes` is the download's size.
    public sealed record Missing(long Bytes) : RuntimeState;
    public sealed record Downloading(long Received, long Total) : RuntimeState
    {
        public double Fraction => Total > 0 ? Math.Min(1, (double)Received / Total) : 0;
    }
    /// The last try failed; `Reason` is plain words, and a new `Provide` tries again.
    public sealed record Failed(string Reason) : RuntimeState;
    /// Nothing is published for this processor, or SQL (built in).
    public sealed record Unavailable : RuntimeState;
}

/// Downloads, checks and unpacks the pinned runtimes into `%LocalAppData%\OpenGrind\runtimes\<lang>\<version>`, one at a time per
/// language; every caller of `Provide` for a language shares one download. A folder is used only once it holds `ready`, which is
/// written after the zip's hash matched and it was unpacked, so a download cut off half-way is never run.
public sealed class RuntimeStore
{
    public static RuntimeStore Shared { get; set; } = new(DefaultRoot);

    public static string DefaultRoot =>
        Path.Combine(DataHome.Root, "runtimes");

    public string Root { get; }
    private readonly RuntimePin[] pins;
    private readonly HttpClient http;
    private readonly Lock gate = new();
    private readonly Dictionary<CodeLanguage, Task<RuntimeState>> inFlight = [];
    private readonly Dictionary<CodeLanguage, RuntimeState> states = [];

    /// Told every change of a language's state, from any thread.
    public event Action<CodeLanguage, RuntimeState>? Changed;

    public RuntimeStore(string root, RuntimePin[]? pins = null, HttpClient? http = null)
    {
        Root = root;
        this.pins = pins ?? RuntimePins.ForThisMachine;
        this.http = http ?? new HttpClient { Timeout = TimeSpan.FromMinutes(30) };
    }

    public RuntimePin? Pin(CodeLanguage language) => pins.FirstOrDefault(p => p.Language == language);

    /// The languages this store can fetch on this machine.
    public IEnumerable<CodeLanguage> Downloadable => pins.Select(p => p.Language);

    private string FolderOf(RuntimePin pin) => Path.Combine(Root, Slug(pin.Language), pin.Folder);

    private static string Slug(CodeLanguage language) => RawEnum.Of(language);

    /// The executables of the language's unpacked runtimes, the pinned version first.
    public IEnumerable<string> ReadyExecutables(CodeLanguage language)
    {
        if (Pin(language) is not { } pin) yield break;
        var folder = FolderOf(pin);
        if (File.Exists(Path.Combine(folder, "ready"))) yield return Path.Combine(folder, pin.Executable);
    }

    /// The toolchain from the downloaded runtime, without asking it its version (the pin knows it).
    public Toolchain? ReadyToolchain(CodeLanguage language)
    {
        if (Pin(language) is not { } pin) return null;
        var folder = FolderOf(pin);
        if (!File.Exists(Path.Combine(folder, "ready"))) return null;
        var name = language switch
        {
            CodeLanguage.Python => "Python ",
            CodeLanguage.JavaScript => "Node ",
            CodeLanguage.Java => "Java ",
            _ => "llvm-mingw ",
        };
        return new Toolchain(language, name + pin.Version, Path.Combine(folder, pin.Executable),
            compiler: pin.Compiler is { } c ? Path.Combine(folder, c) : null);
    }

    /// Where the language stands now, without starting anything.
    public RuntimeState State(CodeLanguage language)
    {
        lock (gate) if (states.TryGetValue(language, out var known) && known is not RuntimeState.Ready) return known;
        if (ReadyToolchain(language) is { } ready) return new RuntimeState.Ready(ready);
        return Pin(language) is { } pin ? new RuntimeState.Missing(pin.Bytes) : new RuntimeState.Unavailable();
    }

    /// Downloads the language's runtime if it isn't here: `Ready` when it is usable, `Failed` with the reason otherwise.
    public Task<RuntimeState> Provide(CodeLanguage language, CancellationToken cancellationToken = default)
    {
        if (ReadyToolchain(language) is { } ready) return Task.FromResult<RuntimeState>(new RuntimeState.Ready(ready));
        if (Pin(language) is not { } pin) return Task.FromResult<RuntimeState>(new RuntimeState.Unavailable());
        Task<RuntimeState> task;
        lock (gate)
        {
            if (!inFlight.TryGetValue(language, out var running))
            {
                running = Task.Run(() => Fetch(pin));
                inFlight[language] = running;
            }
            task = running;
        }
        return task.WaitAsync(cancellationToken);
    }

    /// Fetches in the background, quietly: Python at the app's start, so Practice runs at once.
    public void Prefetch(CodeLanguage language) => _ = Provide(language);

    private void Report(CodeLanguage language, RuntimeState state)
    {
        lock (gate) states[language] = state;
        Changed?.Invoke(language, state);
    }

    private async Task<RuntimeState> Fetch(RuntimePin pin)
    {
        try
        {
            RuntimeState result;
            try
            {
                result = await Download(pin);
            }
            catch (Exception error)
            {
                result = new RuntimeState.Failed(Plain(error));
            }
            Report(pin.Language, result);
            return result;
        }
        finally
        {
            lock (gate) inFlight.Remove(pin.Language);
        }
    }

    internal static string Plain(Exception error) => error switch
    {
        HttpRequestException => "The download didn't finish: check the internet connection and try again.",
        TaskCanceledException => "The download took too long and was stopped. Try again.",
        IOException io when io.HResult is unchecked((int)0x80070070) or 28 => "There isn't enough disk space for it.",
        UnauthorizedAccessException => OperatingSystem.IsLinux()
            ? "OpenGrind couldn't write to its data folder."
            : "OpenGrind couldn't write to its folder in AppData\\Local.",
        _ => error.Message,
    };

    private static string ArchiveSuffix(string url)
    {
        if (url.EndsWith(".tar.xz", StringComparison.OrdinalIgnoreCase)) return ".tar.xz";
        if (url.EndsWith(".tar.gz", StringComparison.OrdinalIgnoreCase)) return ".tar.gz";
        if (url.EndsWith(".tgz", StringComparison.OrdinalIgnoreCase)) return ".tgz";
        return ".zip";
    }

    private async Task<RuntimeState> Download(RuntimePin pin)
    {
        var final = FolderOf(pin);
        if (File.Exists(Path.Combine(final, "ready")) && ReadyToolchain(pin.Language) is { } here) return new RuntimeState.Ready(here);
        var parent = Path.GetDirectoryName(final)!;
        Directory.CreateDirectory(parent);
        var id = Guid.NewGuid().ToString("N");
        var archive = Path.Combine(parent, $"{pin.Folder}.{id}{ArchiveSuffix(pin.Url)}");
        var staging = Path.Combine(parent, $"{pin.Folder}.{id}.partial");
        try
        {
            Report(pin.Language, new RuntimeState.Downloading(0, pin.Bytes));
            string? mismatch = null;
            for (var attempt = 0; attempt < 3; attempt++)
            {
                mismatch = await DownloadOnce(pin, archive);
                if (mismatch is null) break;
            }
            if (mismatch is not null) return new RuntimeState.Failed(mismatch);

            ExtractArchive(archive, staging);
            Flatten(staging);
            if (OperatingSystem.IsWindows() && pin.Language == CodeLanguage.Python)
            {
                // The embeddable Python's ._pth fixes sys.path to the zip and its own folder, and leaves the script's folder off it:
                // without it, Python finds its standard library the usual way and puts the run folder first, as the harness needs.
                foreach (var pth in Directory.EnumerateFiles(staging, "*._pth")) File.Delete(pth);
            }
            if (!File.Exists(Path.Combine(staging, pin.Executable)))
                return new RuntimeState.Failed($"The download didn't hold {pin.Executable}.");
            File.WriteAllText(Path.Combine(staging, "ready"), pin.Sha256);
            if (Directory.Exists(final)) Directory.Delete(final, recursive: true);
            Directory.Move(staging, final);
            Sandbox.GrantRead(final);
            return ReadyToolchain(pin.Language) is { } toolchain ? new RuntimeState.Ready(toolchain) : new RuntimeState.Failed("It couldn't be unpacked.");
        }
        finally
        {
            try { File.Delete(archive); } catch { }
            try { if (Directory.Exists(staging)) Directory.Delete(staging, recursive: true); } catch { }
        }
    }

    private const UnixFileMode StandardPermissionMask =
        UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute |
        UnixFileMode.GroupRead | UnixFileMode.GroupWrite | UnixFileMode.GroupExecute |
        UnixFileMode.OtherRead | UnixFileMode.OtherWrite | UnixFileMode.OtherExecute;

    /// Unpacks `.zip`, `.tar.gz`/`.tgz`, or `.tar.xz` into `destination`, rejecting path/symlink traversal and preserving POSIX mode bits.
    internal static void ExtractArchive(string archivePath, string destination)
    {
        Directory.CreateDirectory(destination);
        if (archivePath.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
        {
            ZipFile.ExtractToDirectory(archivePath, destination);
            return;
        }
        using var file = File.OpenRead(archivePath);
        Stream decompressed = archivePath.EndsWith(".tar.xz", StringComparison.OrdinalIgnoreCase)
            ? new XZStream(file)
            : new GZipStream(file, CompressionMode.Decompress);
        using (decompressed)
        using (var reader = new TarReader(decompressed))
        {
            var root = Path.GetFullPath(destination);
            var rootPrefix = root.EndsWith(Path.DirectorySeparatorChar) ? root : root + Path.DirectorySeparatorChar;
            TarEntry? entry;
            while ((entry = reader.GetNextEntry()) is not null)
            {
                var rel = entry.Name.TrimStart('/');
                if (rel.Length == 0 || rel == ".") continue;
                var target = Path.GetFullPath(Path.Combine(root, rel));
                if (!target.StartsWith(rootPrefix, StringComparison.Ordinal) && target != root)
                    throw new InvalidDataException($"Archive entry escapes destination: {entry.Name}");
                EnsureParentInsideRoot(root, rootPrefix, target);
                switch (entry.EntryType)
                {
                    case TarEntryType.Directory:
                        Directory.CreateDirectory(target);
                        break;
                    case TarEntryType.RegularFile or TarEntryType.V7RegularFile:
                        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                        RemoveExistingEntry(target);
                        entry.ExtractToFile(target, overwrite: true);
                        if (!OperatingSystem.IsWindows() && entry.Mode != 0)
                        {
                            var safeMode = entry.Mode & StandardPermissionMask;
                            if (safeMode != 0) File.SetUnixFileMode(target, safeMode);
                        }
                        break;
                    case TarEntryType.SymbolicLink when !string.IsNullOrEmpty(entry.LinkName):
                        ValidateSymlinkTarget(root, rootPrefix, target, entry.LinkName);
                        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                        RemoveExistingEntry(target);
                        File.CreateSymbolicLink(target, entry.LinkName);
                        break;
                    case TarEntryType.HardLink when !string.IsNullOrEmpty(entry.LinkName):
                        var linkSource = Path.GetFullPath(Path.Combine(root, entry.LinkName.TrimStart('/')));
                        if (!linkSource.StartsWith(rootPrefix, StringComparison.Ordinal))
                            throw new InvalidDataException($"Archive hardlink escapes destination: {entry.LinkName}");
                        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                        RemoveExistingEntry(target);
                        if (File.Exists(linkSource))
                            File.Copy(linkSource, target, overwrite: true);
                        break;
                }
            }
        }
    }

    private static void ValidateSymlinkTarget(string root, string rootPrefix, string linkPath, string linkTarget)
    {
        if (Path.IsPathRooted(linkTarget))
            throw new InvalidDataException($"Archive symlink uses absolute target: {linkTarget}");
        var linkDir = Path.GetDirectoryName(linkPath) ?? root;
        var resolved = Path.GetFullPath(Path.Combine(linkDir, linkTarget));
        if (!resolved.StartsWith(rootPrefix, StringComparison.Ordinal) && resolved != root)
            throw new InvalidDataException($"Archive symlink escapes destination: {linkTarget}");
    }

    private static void EnsureParentInsideRoot(string root, string rootPrefix, string target)
    {
        var current = Path.GetDirectoryName(target);
        while (!string.IsNullOrEmpty(current) && current.Length > root.Length)
        {
            var info = new FileInfo(current);
            if (info.LinkTarget is not null)
                ValidateSymlinkTarget(root, rootPrefix, current, info.LinkTarget);
            current = Path.GetDirectoryName(current);
        }
    }

    private static void RemoveExistingEntry(string path)
    {
        var fileInfo = new FileInfo(path);
        if (fileInfo.LinkTarget is not null)
        {
            fileInfo.Delete();
            return;
        }
        if (File.Exists(path)) File.Delete(path);
        else if (Directory.Exists(path)) Directory.Delete(path, recursive: true);
    }

    /// One download into `zip`, hashed as it arrives. Null when it is complete and its hash is the pinned one, else why not.
    private async Task<string?> DownloadOnce(RuntimePin pin, string zip)
    {
        using var response = await http.GetAsync(pin.Url, HttpCompletionOption.ResponseHeadersRead);
        response.EnsureSuccessStatusCode();
        var total = response.Content.Headers.ContentLength ?? pin.Bytes;
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        await using (var source = await response.Content.ReadAsStreamAsync())
        await using (var target = File.Create(zip))
        {
            var buffer = new byte[1 << 20];
            long received = 0, reported = 0;
            int read;
            while ((read = await source.ReadAsync(buffer)) > 0)
            {
                hash.AppendData(buffer, 0, read);
                await target.WriteAsync(buffer.AsMemory(0, read));
                received += read;
                if (received - reported >= 1 << 20 || received == total)
                {
                    reported = received;
                    Report(pin.Language, new RuntimeState.Downloading(received, total));
                }
            }
        }
        var digest = Convert.ToHexStringLower(hash.GetHashAndReset());
        return digest == pin.Sha256 ? null : $"The download didn't match its published checksum (got {digest[..12]}…).";
    }

    /// An archive whose files sit in one top folder (`node-v26.13.1-linux-x64/`) is lifted out of it.
    internal static void Flatten(string folder)
    {
        var entries = Directory.GetFileSystemEntries(folder);
        if (entries.Length != 1 || !Directory.Exists(entries[0])) return;
        var inner = entries[0];
        foreach (var entry in Directory.GetFileSystemEntries(inner))
        {
            var target = Path.Combine(folder, Path.GetFileName(entry));
            if (Directory.Exists(entry)) Directory.Move(entry, target);
            else File.Move(entry, target);
        }
        Directory.Delete(inner);
    }
}
