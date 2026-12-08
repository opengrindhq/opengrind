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
        environment ??= System.Environment.GetEnvironmentVariables().Cast<System.Collections.DictionaryEntry>()
            .ToDictionary(e => (string)e.Key, e => (string?)e.Value ?? "", StringComparer.OrdinalIgnoreCase);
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
        const string script = "import sys; print(sys.version.split()[0]); sys.exit(0 if sys.version_info >= (3, 8) else 1)";
        foreach (var candidate in PythonCandidates(environment))
        {
            if (await ToolProbe.Run(candidate, ["-c", script]) is not { Exit: ChildProcess.Exit.Exited { Code: 0 } } probe) continue;
            return new Toolchain(CodeLanguage.Python, "Python " + probe.FirstLine, candidate);
        }
        return null;
    }

    internal static IEnumerable<string> PythonCandidates(Dictionary<string, string> environment)
    {
        var local = environment.GetValueOrDefault("LOCALAPPDATA") ?? "";
        var programs = environment.GetValueOrDefault("ProgramFiles") ?? @"C:\Program Files";
        var found = Candidates("python.exe", environment).ToList();
        found.AddRange(Versioned(Path.Combine(local, "Programs", "Python"), "Python3").Select(d => Path.Combine(d, "python.exe")));
        found.AddRange(Versioned(Path.Combine(local, "Python"), "pythoncore-3").Select(d => Path.Combine(d, "python.exe")));
        found.AddRange(Versioned(programs, "Python3").Select(d => Path.Combine(d, "python.exe")));
        found.AddRange(Downloaded(CodeLanguage.Python));
        return Unique(found).Where(File.Exists);
    }

    // MARK: C++

    /// llvm-mingw's clang (or another clang that targets MinGW with libc++): the runner's flags need libc++'s hardening and UBSan,
    /// which Visual Studio's clang doesn't give.
    internal static async Task<Toolchain?> Cpp(Dictionary<string, string> environment)
    {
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

    // MARK: Java

    internal static async Task<Toolchain?> Java(Dictionary<string, string> environment)
    {
        var homes = new List<string>();
        if (environment.GetValueOrDefault("JAVA_HOME") is { Length: > 0 } home) homes.Add(home);
        homes.AddRange(Candidates("java.exe", environment).Select(j => Path.GetDirectoryName(Path.GetDirectoryName(j))!));
        var programs = environment.GetValueOrDefault("ProgramFiles") ?? @"C:\Program Files";
        foreach (var vendor in new[] { "Java", "Microsoft", "Eclipse Adoptium", "Zulu", "Amazon Corretto", "BellSoft" })
            homes.AddRange(Versioned(Path.Combine(programs, vendor), ""));
        homes.AddRange(Downloaded(CodeLanguage.Java).Select(j => Path.GetDirectoryName(Path.GetDirectoryName(j))!));
        foreach (var javaHome in Unique(homes))
        {
            string java = Path.Combine(javaHome, "bin", "java.exe"), javac = Path.Combine(javaHome, "bin", "javac.exe");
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
        var programs = environment.GetValueOrDefault("ProgramFiles") ?? @"C:\Program Files";
        var appData = environment.GetValueOrDefault("APPDATA") ?? "";
        var local = environment.GetValueOrDefault("LOCALAPPDATA") ?? "";
        var found = Candidates("node.exe", environment).ToList();
        found.Add(Path.Combine(programs, "nodejs", "node.exe"));
        found.AddRange(Versioned(Path.Combine(appData, "nvm"), "v").Select(d => Path.Combine(d, "node.exe")));
        found.Add(Path.Combine(local, "Volta", "bin", "node.exe"));
        found.AddRange(Downloaded(CodeLanguage.JavaScript));
        foreach (var candidate in Unique(found).Where(File.Exists))
        {
            if (await ToolProbe.Run(candidate, ["--version"]) is not { Exit: ChildProcess.Exit.Exited { Code: 0 } } probe) continue;
            if (!probe.FirstLine.StartsWith('v')) continue;
            var digits = new string(probe.FirstLine.Skip(1).TakeWhile(char.IsAsciiDigit).ToArray());
            if (!int.TryParse(digits, out var major) || major < 16) continue;
            return new Toolchain(CodeLanguage.JavaScript, "Node " + probe.FirstLine[1..], candidate);
        }
        return null;
    }

    // MARK: Search helpers

    /// `PATH` entries, in order, without the Store's app-execution aliases (WindowsApps), which open the Store instead of running.
    internal static IEnumerable<string> Candidates(string name, Dictionary<string, string> environment)
    {
        var path = environment.GetValueOrDefault("PATH") ?? environment.GetValueOrDefault("Path") ?? "";
        return path.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(d => !d.Contains(@"\WindowsApps", StringComparison.OrdinalIgnoreCase))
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
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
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
            var root = System.Environment.GetEnvironmentVariable("SystemRoot") ?? @"C:\Windows";
            var environment = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["PATH"] = $@"{root}\System32;{root}",
                ["SystemRoot"] = root,
                ["TEMP"] = temp,
                ["TMP"] = temp,
                ["LANG"] = "en_US.UTF-8",
            };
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
