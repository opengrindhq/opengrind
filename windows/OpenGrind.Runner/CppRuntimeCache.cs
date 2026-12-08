using System.Security.Cryptography;
using System.Text;

namespace OpenGrind.Runner;

/// The C++ harness runtime, compiled once and reused: a precompiled header for opengrind_runtime.hpp (with opengrind_hardening.hpp,
/// which it includes) and an object file for opengrind_runtime.cpp.
///
/// Measured on an M5 Pro: a solution compiles and links in ~1.35 s from scratch, of which ~0.9 s is parsing the standard headers
/// and ~0.4 s optimising the runtime's own code. With both cached a whole C++ run takes ~0.4 s. Building the cache costs ~1 s, once.
///
/// Entries are keyed by everything that affects the output (compiler, SDK, flags, the runtime's source), so a toolchain update or a
/// harness change gets a fresh entry; older entries are deleted when a new one is built.
internal sealed class CppRuntimeCache
{
    internal sealed record Artifacts(string Directory)
    {
        public string Pch => Directory + Path.DirectorySeparatorChar + "opengrind_runtime.pch";
        public string Object => Directory + Path.DirectorySeparatorChar + "opengrind_runtime.o";
    }

    public static readonly CppRuntimeCache Shared = new();

    private readonly Lock gate = new();
    private readonly Dictionary<string, Task<Artifacts?>> inFlight = [];

    /// The cached runtime for this toolchain, built now if missing. Null if it can't be built, in which case the runner compiles the
    /// runtime from source with each solution. `flags` replaces the runner's own (the C++ recorder's debug build); give each set of
    /// flags its own `root`.
    public async Task<Artifacts?> ArtifactsFor(Toolchain toolchain, string root, Launcher launcher, List<string>? flags = null)
    {
        string header, hardening, source;
        try
        {
            header = HarnessFiles.Text("opengrind_runtime.hpp");
            hardening = HarnessFiles.Text("opengrind_hardening.hpp");
            source = HarnessFiles.Text("opengrind_runtime.cpp");
        }
        catch (Exception)
        {
            return null;
        }
        flags ??= CppAdapter.Flags(toolchain.Sysroot);
        var key = Key([toolchain.Executable, toolchain.Version, toolchain.Sysroot ?? "", string.Join(" ", flags), header, hardening, source]);
        var directory = Path.Combine(root, key);
        if (Existing(directory) is { } ready) return ready;
        // Keyed by the entry's path: runners configured with different cache directories must not share a build.
        Task<Artifacts?> task;
        lock (gate)
        {
            if (!inFlight.TryGetValue(directory, out var running))
            {
                running = Task.Run(() => Build(directory, header, hardening, source, toolchain, flags, launcher));
                inFlight[directory] = running;
                _ = running.ContinueWith(_ => { lock (gate) inFlight.Remove(directory); }, TaskScheduler.Default);
            }
            task = running;
        }
        return await task;
    }

    /// Drops an entry that failed to compile against, so the next run rebuilds it.
    public void Invalidate(Artifacts artifacts)
    {
        try { System.IO.Directory.Delete(artifacts.Directory, recursive: true); } catch { }
    }

    private static Artifacts? Existing(string directory)
    {
        if (Workspace.RealPath(directory) is not { } real) return null;
        var artifacts = new Artifacts(real);
        return File.Exists(artifacts.Pch) && File.Exists(artifacts.Object) ? artifacts : null;
    }

    private static async Task<Artifacts?> Build(string directory, string header, string hardening, string source, Toolchain toolchain, List<string> flags,
        Launcher launcher)
    {
        try
        {
            System.IO.Directory.CreateDirectory(directory);
        }
        catch (Exception)
        {
            return null;
        }
        if (Workspace.RealPath(directory) is not { } real) return null;
        var workspace = new Workspace(real);
        // The precompiled header records the path, size and mtime of each header it read and refuses to load if they change, so the
        // headers are written once and never overwritten.
        if (!WriteOnce(header, workspace.File("opengrind_runtime.hpp")) || !WriteOnce(hardening, workspace.File("opengrind_hardening.hpp"))
            || !WriteOnce(source, workspace.File("opengrind_runtime.cpp")))
            return null;

        var id = Guid.NewGuid().ToString().ToUpperInvariant();
        string pch = $"opengrind_runtime.pch.{id}", @object = $"opengrind_runtime.o.{id}";
        try
        {
            var headerBuild = launcher.RunToCompletion(
                new Command(toolchain.Executable, [.. flags, "-x", "c++-header", "-o", pch, "opengrind_runtime.hpp"]),
                workspace, allowProcessCreation: true, TimeSpan.FromSeconds(60), memoryLimitMB: 4096, log: $"pch-{id}.log");
            var objectBuild = launcher.RunToCompletion(
                new Command(toolchain.Executable, [.. flags, "-c", "-o", @object, "opengrind_runtime.cpp"]),
                workspace, allowProcessCreation: true, TimeSpan.FromSeconds(60), memoryLimitMB: 4096, log: $"object-{id}.log");
            var (headerResult, objectResult) = (await headerBuild, await objectBuild);
            if (headerResult != new Termination.Finished(new ChildProcess.Exit.Exited(0)) || objectResult != new Termination.Finished(new ChildProcess.Exit.Exited(0)))
                return null;

            var artifacts = new Artifacts(workspace.Path);
            // A replacing move is atomic: a concurrent build of the same entry just replaces an identical file. The object goes first
            // because readiness checks for both.
            try
            {
                File.Move(workspace.File(@object), artifacts.Object, overwrite: true);
                File.Move(workspace.File(pch), artifacts.Pch, overwrite: true);
            }
            catch (Exception)
            {
                return null;
            }
            RemoveSiblings(directory);
            return artifacts;
        }
        finally
        {
            foreach (var name in new[] { pch, @object, $"pch-{id}.log", $"object-{id}.log" })
                try { File.Delete(workspace.File(name)); } catch { }
        }
    }

    /// Creates the file unless it exists; never replaces it. A temporary file moved into place without replacing makes the content
    /// complete before the name appears (`link(2)` on the Mac).
    private static bool WriteOnce(string text, string path)
    {
        if (File.Exists(path)) return true;
        var temporary = path + "." + Guid.NewGuid().ToString().ToUpperInvariant();
        try
        {
            File.WriteAllBytes(temporary, Encoding.UTF8.GetBytes(text));
            try
            {
                File.Move(temporary, path, overwrite: false);
                return true;
            }
            catch (IOException)
            {
                return File.Exists(path);
            }
        }
        catch (Exception)
        {
            return false;
        }
        finally
        {
            try { File.Delete(temporary); } catch { }
        }
    }

    private static void RemoveSiblings(string directory)
    {
        var parent = Path.GetDirectoryName(directory);
        if (parent is null) return;
        var name = Path.GetFileName(directory);
        foreach (var entry in System.IO.Directory.Exists(parent) ? System.IO.Directory.EnumerateFileSystemEntries(parent).ToList() : [])
        {
            if (Path.GetFileName(entry) == name) continue;
            try
            {
                if (System.IO.Directory.Exists(entry)) System.IO.Directory.Delete(entry, recursive: true);
                else File.Delete(entry);
            }
            catch { }
        }
    }

    private static string Key(List<string> parts)
    {
        var digest = SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\0", parts)));
        return Convert.ToHexStringLower(digest.AsSpan(0, 10));
    }
}
