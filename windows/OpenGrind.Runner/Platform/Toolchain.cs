using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Runner;

/// A toolchain the runner uses for one language: the Windows counterpart of the Mac's `Toolchain.swift`. Same fields; `Sysroot`
/// stays null (there is no SDK to pass).
public sealed record Toolchain
{
    public CodeLanguage Language { get; set; }
    /// For display, e.g. "Python 3.15.2", "clang 22.1.0", "Java 25.0.5.1", "Node 26.13.1".
    public string Version { get; set; }
    /// The program that runs the harness (python.exe, node.exe, java.exe); for C++ the compiler (clang++.exe).
    public string Executable { get; set; }
    /// The compiler when it is separate from `Executable` (javac.exe).
    public string? Compiler { get; set; }
    public string? Sysroot { get; set; }

    [JsonConstructor]
    public Toolchain(CodeLanguage language, string version, string executable, string? compiler = null, string? sysroot = null)
    {
        Language = language; Version = version; Executable = executable; Compiler = compiler; Sysroot = sysroot;
    }
}

/// What a look for the toolchains found. A language in `Unchecked` was not found because a probe gave up waiting, not because it
/// is missing: it is never reported as "not installed".
public sealed record ToolchainDetection
{
    public List<Toolchain> Toolchains { get; set; }
    public HashSet<CodeLanguage> Unchecked { get; set; }

    public ToolchainDetection(List<Toolchain> toolchains, HashSet<CodeLanguage>? @unchecked = null)
    {
        Toolchains = toolchains; Unchecked = @unchecked ?? [];
    }

    public bool IsComplete => Unchecked.Count == 0;

    public bool Equals(ToolchainDetection? other) =>
        other is not null && Toolchains.SequenceEqual(other.Toolchains) && Unchecked.SetEquals(other.Unchecked);

    public override int GetHashCode() => Toolchains.Count;
}

/// Finds toolchains on Windows: an installed one that suits the runner first, then the one the app downloaded.
/// Each candidate is asked its version; one that can't say, or is too old, is passed over. The Store's `python.exe` in
/// WindowsApps is a stub that opens the Store, so it is never tried.
internal static class ToolchainLocator
{
    public static async Task<ToolchainDetection> DetectAll(Dictionary<string, string>? environment = null)
    {
        if (environment is null)
        {
            environment = new Dictionary<string, string>(OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
            foreach (System.Collections.DictionaryEntry entry in System.Environment.GetEnvironmentVariables())
                environment[(string)entry.Key] = (string?)entry.Value ?? "";
        }
        var python = ProbeWatch.WatchingTools(() => Python(environment));
        var cpp = ProbeWatch.WatchingTools(() => Cpp(environment));
        var java = ProbeWatch.WatchingTools(() => Java(environment));
        var node = ProbeWatch.WatchingTools(() => Node(environment));
        await Task.WhenAll(python, cpp, java, node);
        List<Look> looks =
        [
            new(CodeLanguage.Python, python.Result.Value, python.Result.Tools),
            new(CodeLanguage.Cpp, cpp.Result.Value, cpp.Result.Tools),
            new(CodeLanguage.Java, java.Result.Value, java.Result.Tools),
            new(CodeLanguage.JavaScript, node.Result.Value, node.Result.Tools),
        ];
        HashSet<string> before;
        lock (hungGate)
        {
            before = hungBefore;
            hungBefore = looks.SelectMany(l => l.TimedOut).ToHashSet();
        }
        return Judge(looks, before);
    }

    internal sealed record Look(CodeLanguage Language, Toolchain? Found, HashSet<string> TimedOut);

    private static readonly Lock hungGate = new();
    private static HashSet<string> hungBefore = [];

    /// As on the Mac: a language is unchecked when nothing answered for it, or when a later candidate answered after an earlier one
    /// didn't (unless that one didn't answer in the look before either: a broken one is passed over for good).
    internal static ToolchainDetection Judge(List<Look> looks, HashSet<string> before)
    {
        var @unchecked = looks.Where(look =>
        {
            if (look.TimedOut.Count == 0) return false;
            if (look.Found is null) return true;
            return !look.TimedOut.IsSubsetOf(before);
        }).Select(l => l.Language);
        return new ToolchainDetection(looks.Where(l => l.Found is not null).Select(l => l.Found!).ToList(), @unchecked.ToHashSet());
    }

    // MARK: Python

    internal static async Task<Toolchain?> Python(Dictionary<string, string> environment)
    {
        const string script = "import os, sys; print(sys.version.split()[0]); print(os.path.realpath(sys.executable)); sys.exit(0 if sys.version_info >= (3, 8) else 1)";
        foreach (var candidate in PythonCandidates(environment))
        {
            if (await ToolProbe.Run(candidate, ["-c", script]) is not { Exit: ChildProcess.Exit.Exited { Code: 0 } } probe) continue;
            var lines = probe.Output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim()).Where(l => l.Length > 0).ToArray();
            if (lines.Length == 0) continue;
            var executable = OperatingSystem.IsLinux() && lines.Length > 1 && File.Exists(lines[1]) ? lines[1] : candidate;
            return new Toolchain(CodeLanguage.Python, "Python " + lines[0], executable);
        }
        return null;
    }

    internal static IEnumerable<string> PythonCandidates(Dictionary<string, string> environment)
    {
        if (OperatingSystem.IsLinux())
        {
            var found = Candidates("python3", environment).Concat(Candidates("python", environment)).ToList();
            found.AddRange(["/usr/local/bin/python3", "/usr/bin/python3", "/bin/python3"]);
            found.AddRange(Downloaded(CodeLanguage.Python));
            return Unique(found).Where(File.Exists);
        }
        var local = environment.GetValueOrDefault("LOCALAPPDATA") ?? "";
        var programs = environment.GetValueOrDefault("ProgramFiles") ?? @"C:\Program Files";
        var winFound = Candidates("python.exe", environment).ToList();
        winFound.AddRange(Versioned(Path.Combine(local, "Programs", "Python"), "Python3").Select(d => Path.Combine(d, "python.exe")));
        winFound.AddRange(Versioned(Path.Combine(local, "Python"), "pythoncore-3").Select(d => Path.Combine(d, "python.exe")));
        winFound.AddRange(Versioned(programs, "Python3").Select(d => Path.Combine(d, "python.exe")));
        winFound.AddRange(Downloaded(CodeLanguage.Python));
        return Unique(winFound).Where(File.Exists);
    }

    // MARK: C++

    /// llvm-mingw's clang on Windows, or host clang++ with libc++ and UBSan runtime on Linux.
    internal static async Task<Toolchain?> Cpp(Dictionary<string, string> environment)
    {
        if (OperatingSystem.IsLinux()) return await CppLinux(environment);
        foreach (var candidate in Unique([.. Candidates("clang++.exe", environment), .. Downloaded(CodeLanguage.Cpp)]).Where(File.Exists))
        {
            if (await ToolProbe.Run(candidate, ["--version"]) is not { Exit: ChildProcess.Exit.Exited { Code: 0 } } probe) continue;
            if (!probe.Output.Contains("w64-windows-gnu") && !probe.Output.Contains("w64-mingw32")) continue;
            var root = Path.GetDirectoryName(Path.GetDirectoryName(candidate))!;
            if (!Directory.Exists(Path.Combine(root, "include", "c++", "v1"))
                && !Directory.EnumerateDirectories(root, "*-w64-mingw32").Any(d => Directory.Exists(Path.Combine(d, "include", "c++", "v1"))))
                continue;
            var name = probe.FirstLine.Split(" (")[0];
            var version = name.Contains("clang version ") ? "clang " + name[(name.IndexOf("clang version ", StringComparison.Ordinal) + 14)..] : name;
            return new Toolchain(CodeLanguage.Cpp, version.Trim(), candidate);
        }
        return null;
    }

    private static async Task<Toolchain?> CppLinux(Dictionary<string, string> environment)
    {
        var candidates = Candidates("clang++", environment).ToList();
        foreach (var ver in new[] { "21", "20", "19", "18", "17" })
            candidates.AddRange(Candidates($"clang++-{ver}", environment));
        candidates.AddRange(["/usr/local/bin/clang++", "/usr/bin/clang++"]);
        candidates.AddRange(Downloaded(CodeLanguage.Cpp));
        foreach (var candidate in Unique(candidates).Where(File.Exists))
        {
            if (await ToolProbe.Run(candidate, ["--version"]) is not { Exit: ChildProcess.Exit.Exited { Code: 0 } } probe) continue;
            if (!probe.Output.Contains("clang version", StringComparison.OrdinalIgnoreCase)) continue;
            if (!await LinuxClangSupportsLibcxxUbsan(candidate)) continue;
            var name = probe.FirstLine.Split(" (")[0];
            var idx = name.IndexOf("clang version ", StringComparison.Ordinal);
            var version = idx >= 0 ? "clang " + name[(idx + 14)..] : name;
            return new Toolchain(CodeLanguage.Cpp, version.Trim(), candidate);
        }
        return null;
    }

    /// Verifies that `clang++` on Linux can compile and link with `-stdlib=libc++`, extensive hardening, and UBSan.
    private static async Task<bool> LinuxClangSupportsLibcxxUbsan(string clang)
    {
        var dir = Path.Combine(Path.GetTempPath(), $"opengrind-cpp-probe-{Guid.NewGuid():N}");
        try
        {
            Directory.CreateDirectory(dir);
            var src = Path.Combine(dir, "probe.cpp");
            var bin = Path.Combine(dir, "probe");
            File.WriteAllText(src, "#include <vector>\nint main() { std::vector<int> v{1}; return v[0] - 1; }\n");
            var probe = await ToolProbe.Run(clang, [
                "-std=c++17", "-stdlib=libc++", "-D_LIBCPP_HARDENING_MODE=_LIBCPP_HARDENING_MODE_EXTENSIVE",
                "-fsanitize=undefined", "-fno-sanitize-recover=all", "-o", bin, src,
            ]);
            return probe is { Exit: ChildProcess.Exit.Exited { Code: 0 } } && File.Exists(bin);
        }
        catch
        {
            return false;
        }
        finally
        {
            try { Directory.Delete(dir, recursive: true); } catch { }
        }
    }

    // MARK: Java

    internal static async Task<Toolchain?> Java(Dictionary<string, string> environment)
    {
        var homes = new List<string>();
        if (environment.GetValueOrDefault("JAVA_HOME") is { Length: > 0 } home) homes.Add(home);
        var javaExe = Executables.Name("java");
        var javacExe = Executables.Name("javac");
        homes.AddRange(Candidates(javaExe, environment)
            .Select(j => OperatingSystem.IsLinux() ? Posix.RealPath(j) ?? j : j)
            .Select(j => Path.GetDirectoryName(Path.GetDirectoryName(j)))
            .OfType<string>());
        if (OperatingSystem.IsLinux())
        {
            homes.AddRange(Versioned("/usr/lib/jvm", ""));
            homes.AddRange(Versioned("/usr/local/lib/jvm", ""));
        }
        else
        {
            var programs = environment.GetValueOrDefault("ProgramFiles") ?? @"C:\Program Files";
            foreach (var vendor in new[] { "Java", "Microsoft", "Eclipse Adoptium", "Zulu", "Amazon Corretto", "BellSoft" })
                homes.AddRange(Versioned(Path.Combine(programs, vendor), ""));
        }
        homes.AddRange(Downloaded(CodeLanguage.Java).Select(j => Path.GetDirectoryName(Path.GetDirectoryName(j))!));
        foreach (var javaHome in Unique(homes))
        {
            string java = Path.Combine(javaHome, "bin", javaExe), javac = Path.Combine(javaHome, "bin", javacExe);
            if (!File.Exists(java) || !File.Exists(javac)) continue;
            if (await ToolProbe.Run(java, ["-version"]) is not { Exit: ChildProcess.Exit.Exited { Code: 0 } } probe) continue;
            if (JavaVersion(probe.Output) is not { } version || (JavaMajor(version) ?? 0) < 11) continue;
            return new Toolchain(CodeLanguage.Java, "Java " + version, java, compiler: javac);
        }
        return null;
    }

    /// `openjdk version "25.0.5" 2026-10-21` → `25.0.5`.
    public static string? JavaVersion(string output)
    {
        var start = output.IndexOf("version \"", StringComparison.Ordinal);
        if (start < 0) return null;
        var rest = output[(start + 9)..];
        var end = rest.IndexOf('"');
        return end < 0 ? null : rest[..end];
    }

    /// `1.8.0_402` → 8, `11.0.2` → 11, `25.0.5` → 25.
    public static int? JavaMajor(string version)
    {
        var parts = Numbers(version);
        if (parts.Count == 0) return null;
        return parts[0] == 1 && parts.Count > 1 ? parts[1] : parts[0];
    }

    // MARK: Node

    internal static async Task<Toolchain?> Node(Dictionary<string, string> environment)
    {
        var found = new List<string>();
        if (OperatingSystem.IsLinux())
        {
            var home = environment.GetValueOrDefault("HOME") ?? System.Environment.GetFolderPath(System.Environment.SpecialFolder.UserProfile);
            found.AddRange(Candidates("node", environment));
            if (home.Length > 0)
            {
                found.AddRange(Versioned(Path.Combine(home, ".nvm", "versions", "node"), "v").Select(d => Path.Combine(d, "bin", "node")));
                found.Add(Path.Combine(home, ".volta", "bin", "node"));
            }
            found.AddRange(["/usr/local/bin/node", "/usr/bin/node"]);
            found.AddRange(Downloaded(CodeLanguage.JavaScript));
        }
        else
        {
            var programs = environment.GetValueOrDefault("ProgramFiles") ?? @"C:\Program Files";
            var appData = environment.GetValueOrDefault("APPDATA") ?? "";
            var local = environment.GetValueOrDefault("LOCALAPPDATA") ?? "";
            found.AddRange(Candidates("node.exe", environment));
            found.Add(Path.Combine(programs, "nodejs", "node.exe"));
            found.AddRange(Versioned(Path.Combine(appData, "nvm"), "v").Select(d => Path.Combine(d, "node.exe")));
            found.Add(Path.Combine(local, "Volta", "bin", "node.exe"));
            found.AddRange(Downloaded(CodeLanguage.JavaScript));
        }
        foreach (var candidate in Unique(found).Where(File.Exists))
        {
            var probeArgs = OperatingSystem.IsLinux()
                ? new List<string> { "-e", "console.log(process.version); console.log(require('fs').realpathSync(process.execPath));" }
                : new List<string> { "--version" };
            if (await ToolProbe.Run(candidate, probeArgs) is not { Exit: ChildProcess.Exit.Exited { Code: 0 } } probe) continue;
            var lines = probe.Output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim()).Where(l => l.Length > 0).ToArray();
            if (lines.Length == 0 || !lines[0].StartsWith('v')) continue;
            var digits = new string(lines[0].Skip(1).TakeWhile(char.IsAsciiDigit).ToArray());
            if (!int.TryParse(digits, out var major) || major < 16) continue;
            var executable = OperatingSystem.IsLinux() && lines.Length > 1 && File.Exists(lines[1]) ? lines[1] : candidate;
            return new Toolchain(CodeLanguage.JavaScript, "Node " + lines[0][1..], executable);
        }
        return null;
    }

    // MARK: Search helpers

    /// `PATH` entries, in order, without the Store's app-execution aliases (WindowsApps) on Windows.
    internal static IEnumerable<string> Candidates(string name, Dictionary<string, string> environment)
    {
        var path = environment.GetValueOrDefault("PATH") ?? environment.GetValueOrDefault("Path") ?? "";
        var windowsStyle = OperatingSystem.IsWindows() || name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase);
        var sep = windowsStyle ? ';' : Path.PathSeparator;
        return path.Split(sep, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(d => !windowsStyle || !d.Contains(@"\WindowsApps", StringComparison.OrdinalIgnoreCase))
            .Select(d => Path.Combine(d.Trim('"'), name))
            .Where(File.Exists);
    }

    /// The executables of what the app downloaded for a language, newest first.
    internal static IEnumerable<string> Downloaded(CodeLanguage language) =>
        RuntimeStore.Shared.ReadyExecutables(language);

    /// Folders in `directory` whose names start with `prefix`, highest version first.
    internal static IEnumerable<string> Versioned(string directory, string prefix)
    {
        if (directory.Length == 0 || !Directory.Exists(directory)) return [];
        try
        {
            return Directory.EnumerateDirectories(directory)
                .Select(Path.GetFileName).OfType<string>()
                .Where(n => n.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && !n.StartsWith('.'))
                .OrderByDescending(n => Numbers(n), Comparer<List<int>>.Create(CompareVersions))
                .Select(n => Path.Combine(directory, n))
                .ToList();
        }
        catch (Exception)
        {
            return [];
        }
    }

    private static int CompareVersions(List<int> a, List<int> b)
    {
        for (var i = 0; i < Math.Min(a.Count, b.Count); i++) if (a[i] != b[i]) return a[i].CompareTo(b[i]);
        return a.Count.CompareTo(b.Count);
    }

    private static List<int> Numbers(string name) =>
        System.Text.RegularExpressions.Regex.Matches(name, @"\d+").Select(m => int.TryParse(m.Value, out var n) ? n : 0).ToList();

    private static List<string> Unique(IEnumerable<string> items)
    {
        var seen = new HashSet<string>(OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
        return items.Where(i => seen.Add(Path.GetFullPath(i))).ToList();
    }
}

/// Notes whether any probe run inside `Watching` gave up waiting. A probe that times out returns null like a missing tool; this is
/// how a caller tells the two apart without every probe site changing.
internal sealed class ProbeWatch
{
    private static readonly AsyncLocal<ProbeWatch?> current = new();
    public static ProbeWatch? Current => current.Value;

    private readonly Lock gate = new();
    /// The programs whose probe didn't answer; "" for a timeout noted without one.
    private readonly HashSet<string> timedOut = [];

    public void NoteTimeout(string tool = "") { lock (gate) timedOut.Add(tool); }
    public bool SawTimeout { get { lock (gate) return timedOut.Count > 0; } }
    public HashSet<string> Tools { get { lock (gate) return [.. timedOut]; } }

    public static async Task<(T Value, bool TimedOut)> Watching<T>(Func<Task<T>> body)
    {
        var (value, tools) = await WatchingTools(body);
        return (value, tools.Count > 0);
    }

    public static async Task<(T Value, HashSet<string> Tools)> WatchingTools<T>(Func<Task<T>> body)
    {
        var outer = current.Value;
        var watch = new ProbeWatch();
        var value = await Task.Run(async () =>
        {
            current.Value = watch;
            return await body();
        });
        // A probe inside an outer watch counts there too.
        foreach (var tool in watch.Tools) outer?.NoteTimeout(tool);
        return (value, watch.Tools);
    }
}

/// An answer found once and kept, unless a probe in it didn't answer in time (`ProbeWatch`): then it stands for that call only, and
/// the next call works it out again. So a busy machine's timeout is never remembered as the answer.
internal sealed class ProbeMemo<TValue>
{
    private readonly Lock gate = new();
    private Task<(TValue Value, bool TimedOut)>? task;

    public void Reset() { lock (gate) task = null; }

    public async Task<TValue> Value(Func<Task<TValue>> body)
    {
        Task<(TValue Value, bool TimedOut)> started;
        lock (gate)
        {
            if (task is null)
            {
                task = ProbeWatch.Watching(body);
                started = task;
            }
            else
            {
                started = task;
            }
        }
        var answer = await started;
        if (answer.TimedOut) lock (gate) if (task == started) task = null;
        return answer.Value;
    }
}

/// Runs a trusted tool (a runtime's `--version`) outside the sandbox and returns its combined output. Used only for detection.
internal static class ToolProbe
{
    internal sealed record Result(ChildProcess.Exit Exit, string Output)
    {
        public string FirstLine => Output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim()).FirstOrDefault(l => l.Length > 0) ?? "";
    }

    /// The deadlines of the tries: a probe that doesn't answer is tried again with longer, so a busy machine is waited for (60 s in
    /// all) before the look is given up and noted with `ProbeWatch`.
    public static readonly TimeSpan[] Deadlines = [TimeSpan.FromSeconds(15), TimeSpan.FromSeconds(45)];

    public static async Task<Result?> Run(string executable, List<string> arguments, TimeSpan[]? deadlines = null)
    {
        if (!File.Exists(executable)) return null;
        foreach (var deadline in deadlines ?? Deadlines)
        {
            var (answered, result) = await Attempt(executable, arguments, deadline);
            if (answered == AttemptOutcome.Answered) return result;
            if (answered == AttemptOutcome.Failed) return null;
        }
        ProbeWatch.Current?.NoteTimeout(executable);
        return null;
    }

    private enum AttemptOutcome { Answered, Failed, TimedOut }

    private static async Task<(AttemptOutcome, Result?)> Attempt(string executable, List<string> arguments, TimeSpan timeout)
    {
        var temp = Path.GetTempPath();
        var outputPath = Path.Combine(temp, $"opengrind-probe-{Guid.NewGuid():N}.txt");
        try
        {
            Dictionary<string, string> environment;
            if (OperatingSystem.IsLinux())
            {
                environment = new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    ["PATH"] = "/usr/local/bin:/usr/bin:/bin",
                    ["HOME"] = temp,
                    ["TMPDIR"] = temp,
                    ["LANG"] = "en_US.UTF-8",
                };
            }
            else
            {
                var root = System.Environment.GetEnvironmentVariable("SystemRoot") ?? @"C:\Windows";
                environment = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["PATH"] = $@"{root}\System32;{root}",
                    ["SystemRoot"] = root,
                    ["TEMP"] = temp,
                    ["TMP"] = temp,
                    ["LANG"] = "en_US.UTF-8",
                };
            }
            ChildProcess child;
            try
            {
                child = ChildProcess.Spawn(new ChildProcess.Launch
                {
                    Executable = executable, Arguments = arguments, Environment = environment, Directory = temp, StdoutPath = outputPath,
                    Limits = new ChildProcess.JobLimits { ActiveProcesses = 0 },
                });
            }
            catch (ChildProcess.SpawnError)
            {
                return (AttemptOutcome.Failed, null);
            }
            var termination = await Supervision.Supervise(child, new Watch { Deadline = MonotonicClock.Now + timeout });
            if (termination is not Termination.Finished finished)
                return (termination is Termination.Killed { Reason: KillReason.Timeout } ? AttemptOutcome.TimedOut : AttemptOutcome.Failed, null);
            var output = File.Exists(outputPath) ? File.ReadAllText(outputPath).Replace("\r\n", "\n") : "";
            return (AttemptOutcome.Answered, new Result(finished.Exit, output));
        }
        finally
        {
            try { File.Delete(outputPath); } catch { }
        }
    }
}
