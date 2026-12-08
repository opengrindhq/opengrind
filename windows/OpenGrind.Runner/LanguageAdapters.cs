using OpenGrind.Core;

namespace OpenGrind.Runner;

/// A program to start: the harness, a compiler, the checker.
internal sealed record Command(string Executable, List<string> Arguments, Dictionary<string, string>? Environment = null)
{
    public List<string> Arguments { get; set; } = Arguments;
    public Dictionary<string, string> Environment { get; init; } = Environment ?? [];
}

/// Process limits that shape a command line (Java's heap, Node's stack and heap).
internal sealed record RuntimeLimits(int MemoryLimitMB, int StackKB);

/// What differs between languages: the files written, how they are compiled and run, and how compiler output is cleaned up.
internal interface ILanguageAdapter
{
    /// The code being run.
    BuildProject Project { get; }
    /// Memory the runtime itself needs on top of the candidate's allowance.
    int RuntimeOverheadMB { get; }
    /// The file the harness captures a test's output into, if it is a file (C++).
    string? CaptureFile => null;
    /// Writes the project and the harness. Safe to run twice in one workspace: the C++ cache fallback does.
    void Prepare(Signature signature, Workspace workspace);
    /// Null for interpreted languages.
    Command? CompileCommand(Workspace workspace) => null;
    /// The harness invocation without its three protocol arguments.
    Command RunCommand(Workspace workspace, RuntimeLimits limits);
    string CleanCompilerOutput(string output) => output;
    /// Runtime diagnostics written outside stdout/stderr (C++ sanitizer reports), consumed after the harness dies.
    string CrashLog(Workspace workspace) => "";
    /// The harness loads this file; diagnostics and stack traces in it read as plain line numbers.
    string SourceFile => Project.Entry;
}

internal static class LanguageAdapterExtensions
{
    extension(ILanguageAdapter adapter)
    {
        /// Project files first, so a harness file can never be the one that survives.
        public void WriteProject(Workspace workspace, string firstLine = "")
        {
            foreach (var path in adapter.Project.Files.Keys.Order(StringComparer.Ordinal))
                workspace.Write(path, firstLine + (adapter.Project.Files.GetValueOrDefault(path) ?? ""), adapter.Project);
        }
    }
}

internal static class LanguageAdapters
{
    public static ILanguageAdapter Make(Toolchain toolchain, BuildProject project, CppRuntimeCache.Artifacts? cppRuntime) => toolchain.Language switch
    {
        CodeLanguage.Python => new PythonAdapter(toolchain, project),
        CodeLanguage.JavaScript => new JavaScriptAdapter(toolchain, project),
        CodeLanguage.Java => new JavaAdapter(toolchain, project),
        CodeLanguage.Cpp => new CppAdapter(toolchain, project, cppRuntime),
        // A SQL answer is judged by SQLiteJudge in this process; no toolchain has this language.
        CodeLanguage.Sql => throw new InvalidOperationException("SQL has no toolchain; LocalCodeRunner hands it to SQLiteJudge"),
        _ => throw new ArgumentOutOfRangeException(nameof(toolchain)),
    };
}

/// The harness templates in shared/harness, copied beside the program as `Harness/`.
internal static class HarnessFiles
{
    internal sealed class Missing(string name) : Exception($"the runner's bundled harness file {name} is missing")
    {
        public string Name { get; } = name;
    }

    /// The folder the harness files are in.
    public static string Directory => Path.Combine(AppContext.BaseDirectory, "Harness");

    public static string Url(string name) => Path.Combine(Directory, name.Replace('/', Path.DirectorySeparatorChar));

    public static string Text(string name)
    {
        var path = Url(name);
        if (!File.Exists(path)) throw new Missing(name);
        return File.ReadAllText(path);
    }

    /// A kind's Java classes (`Harness/kinds/<kind>/*.java`), by file name.
    public static List<(string Name, string Text)> JavaClasses(Core.ValueType.KindType kind)
    {
        var folder = Url($"kinds/{RawEnum.Of(kind)}");
        if (!System.IO.Directory.Exists(folder)) return [];
        return System.IO.Directory.EnumerateFiles(folder, "*.java")
            .Order(StringComparer.Ordinal)
            .Select(path => (Path.GetFileName(path), File.ReadAllText(path)))
            .ToList();
    }
}

// MARK: - Python

internal sealed record PythonAdapter(Toolchain Toolchain, BuildProject Project) : ILanguageAdapter
{
    public int RuntimeOverheadMB => 64;

    public void Prepare(Signature signature, Workspace workspace)
    {
        this.WriteProject(workspace);
        workspace.Write("harness.py", HarnessFiles.Text("harness.py"));
    }

    public Command RunCommand(Workspace workspace, RuntimeLimits limits) =>
        new(Toolchain.Executable, ["-B", workspace.File("harness.py")],
            new() { ["PYTHONDONTWRITEBYTECODE"] = "1", ["PYTHONIOENCODING"] = "utf-8", ["PYTHONHASHSEED"] = "0" });
}

// MARK: - JavaScript

internal sealed record JavaScriptAdapter(Toolchain Toolchain, BuildProject Project) : ILanguageAdapter
{
    /// V8's baseline plus the native stack a deep recursion touches.
    public int RuntimeOverheadMB => 160;

    public void Prepare(Signature signature, Workspace workspace)
    {
        this.WriteProject(workspace);
        workspace.Write("harness.js", HarnessFiles.Text("harness.js"));
    }

    public Command RunCommand(Workspace workspace, RuntimeLimits limits)
    {
        // V8's own stack limit must stay below the thread's real stack, or deep recursion segfaults instead of throwing RangeError.
        // 6 MB of headroom was enough in testing. On Windows the main thread's stack is the one node.exe's file names, so the harness
        // runs on a worker thread with the stack the Mac's gets (Executables.NodeStackScript).
        var stackKB = Executables.MainThreadStackKB(Toolchain.Executable) ?? limits.StackKB;
        var v8Stack = Math.Max(984, stackKB - 6 * 1024);
        List<string> harness = Executables.NodeStackScript is { } script
            ? [script, (limits.StackKB / 1024).ToString(System.Globalization.CultureInfo.InvariantCulture),
               limits.MemoryLimitMB.ToString(System.Globalization.CultureInfo.InvariantCulture), workspace.File("harness.js")]
            : [workspace.File("harness.js")];
        return new(Toolchain.Executable,
            [$"--stack-size={v8Stack}", $"--max-old-space-size={limits.MemoryLimitMB}", .. Executables.NodeFlags, .. harness],
            new() { ["NODE_DISABLE_COLORS"] = "1" });
    }
}

// MARK: - Java

internal sealed record JavaAdapter(Toolchain Toolchain, BuildProject Project) : ILanguageAdapter
{
    /// `-Xmx` limits the heap exactly, so the watchdog is only a backstop here. The JVM itself is ~21 MB, but unwinding runaway
    /// recursion from JIT-compiled frames was measured at ~460 MB peak for the 64 MB worker stack.
    public int RuntimeOverheadMB => 512;

    /// What online judges usually import implicitly. Prepended on the candidate's first line, without a newline, so every line
    /// number stays the candidate's own.
    public const string ImplicitImports = "import java.util.*; import java.util.function.*; import java.util.stream.*; import java.math.*; ";

    private string JavaHome => Path.GetDirectoryName(Path.GetDirectoryName(Toolchain.Executable))!;

    public void Prepare(Signature signature, Workspace workspace)
    {
        this.WriteProject(workspace, firstLine: ImplicitImports);
        workspace.Write("OpenGrindHarness.java", HarnessFiles.Text("OpenGrindHarness.java"));
        bool Declared(string name) => Project.Files.Values.Any(code => DeclaresClass(name, code));
        // Supply ListNode and TreeNode unless the candidate wrote their own.
        foreach (var node in new[] { "ListNode", "TreeNode" }.Where(n => !Declared(n)))
            workspace.Write($"{node}.java", HarnessFiles.Text($"{node}.java"));
        // Only the kinds this question uses: several are all called `Node`.
        foreach (var kind in signature.Kinds)
        {
            foreach (var file in HarnessFiles.JavaClasses(kind).Where(f => !Declared(f.Name[..^5])))
                workspace.Write(file.Name, file.Text);
        }
    }

    /// Only a top-level class replaces the harness's: a nested one (an LRU cache's inner `ListNode`) is `LRUCache.ListNode`, and
    /// without the harness's own nothing compiled.
    public static bool DeclaresClass(string name, string code) => JavaSource.DeclaresClass(name, code);

    public Command? CompileCommand(Workspace workspace)
    {
        var sources = Directory.Exists(workspace.Path)
            ? Directory.EnumerateFiles(workspace.Path, "*.java").Select(Path.GetFileName).OfType<string>().Order(StringComparer.Ordinal).ToList()
            : [];
        return new(Toolchain.Compiler ?? Toolchain.Executable,
            // javac is short-lived: C1 only and the serial GC start it faster.
            ["-J-XX:TieredStopAtLevel=1", "-J-XX:+UseSerialGC", "-J-Xshare:auto",
             "-encoding", "UTF-8", "-g", "-proc:none", "-implicit:none", "-nowarn", "-Xlint:none",
             "-Xmaxerrs", "10", "-d", "classes", .. sources],
            new() { ["JAVA_HOME"] = JavaHome });
    }

    public Command RunCommand(Workspace workspace, RuntimeLimits limits) =>
        new(Toolchain.Executable,
            ["-XX:+UseSerialGC", "-XX:-UsePerfData", "-Xshare:auto", $"-Xmx{limits.MemoryLimitMB}m",
             $"-Djava.io.tmpdir={workspace.Path}", "-Dfile.encoding=UTF-8", "-Dstdout.encoding=UTF-8",
             "-cp", workspace.File("classes"), "OpenGrindHarness"],
            new() { ["JAVA_HOME"] = JavaHome });

    public string CleanCompilerOutput(string output) =>
        CompileDiagnostics.Javac(output, ((ILanguageAdapter)this).SourceFile, Project.Files.Keys.ToHashSet());
}

// MARK: - C++

internal sealed record CppAdapter(Toolchain Toolchain, BuildProject Project, CppRuntimeCache.Artifacts? CachedRuntime) : ILanguageAdapter
{
    public int RuntimeOverheadMB => 32;
    public string? CaptureFile => "case_out.txt";

    /// Every compilation uses exactly these flags: a precompiled header only loads into a compilation with the same language options.
    public static List<string> Flags(string? sysroot)
    {
        var flags = new List<string> { "-std=c++17", "-O2" };
        if (sysroot is not null) flags.AddRange(["-isysroot", sysroot]);
        flags.AddRange([
            // libc++'s extensive hardening checks out-of-bounds indexing and front() on an empty vector; opengrind_hardening.hpp
            // makes a failed check a readable abort. (DEBUG mode prints without it, but checks the whole tree on every map or set
            // erase: 100,000 erases take 10 s.) UBSan does the same for overflow, null member access, bad shifts and division by
            // zero. The common interview bugs, named.
            "-D_LIBCPP_HARDENING_MODE=_LIBCPP_HARDENING_MODE_EXTENSIVE",
            "-fsanitize=undefined", "-fno-sanitize-recover=all",
            // A missing return is undefined behaviour that -O2 turns into a crash; make it the compile error a judge shows instead.
            "-Werror=return-type",
            "-fno-color-diagnostics", "-ferror-limit=10",
        ]);
        // Windows: the C++ runtime linked in, which every compilation must agree on (Executables.CompileFlags).
        flags.AddRange(Executables.CompileFlags);
        return flags;
    }

    public void Prepare(Signature signature, Workspace workspace)
    {
        this.WriteProject(workspace);
        workspace.Write("main.cpp", CppDispatch.MainSource(signature));
        if (signature.Kinds.Count > 0) workspace.Write("opengrind_kinds.hpp", HarnessFiles.Text("opengrind_kinds.hpp"));
        if (CachedRuntime is null)
        {
            workspace.Write("opengrind_runtime.hpp", HarnessFiles.Text("opengrind_runtime.hpp"));
            workspace.Write("opengrind_hardening.hpp", HarnessFiles.Text("opengrind_hardening.hpp"));
            workspace.Write("opengrind_runtime.cpp", HarnessFiles.Text("opengrind_runtime.cpp"));
        }
    }

    public Command? CompileCommand(Workspace workspace)
    {
        // main.cpp includes the entry, so the entry is never compiled on its own.
        var units = Project.Files.Keys.Where(p => p.EndsWith(".cpp", StringComparison.Ordinal) && p != Project.Entry).Order(StringComparer.Ordinal).ToList();
        // A header can be included by its project path from any folder. -iquote, because plain -I would let a project's math.h
        // replace the C one.
        List<string> search = Project.Files.Count > 1 ? ["-iquote", "."] : [];
        List<string> inputs = CachedRuntime is { } cached
            ? ["-include-pch", cached.Pch, "-o", Executables.Name("solution"), "main.cpp", .. units, cached.Object]
            : ["-include", "opengrind_runtime.hpp", "-o", Executables.Name("solution"), "main.cpp", .. units, "opengrind_runtime.cpp"];
        // Windows: the main thread's stack and the C++ runtime are the linker's to set (Executables.LinkFlags).
        return new(Toolchain.Executable, [.. Flags(Toolchain.Sysroot), .. search, .. inputs, .. Executables.LinkFlags(Launcher.AvailableStackKB())]);
    }

    /// True if a failed compilation is the cache's fault (a stale or damaged precompiled header or object) rather than the
    /// candidate's. clang names the .pch only when it can't load it ("input is not a PCH file", "has been modified since the
    /// precompiled header was built"); errors inside the runtime name the .hpp instead.
    public bool CacheFailed(string output)
    {
        if (CachedRuntime is not { } cached) return false;
        return output.Contains(cached.Pch) || output.Contains(cached.Object)
            || output.Contains(cached.Pch.Replace('\\', '/')) || output.Contains(cached.Object.Replace('\\', '/'));
    }

    public Command RunCommand(Workspace workspace, RuntimeLimits limits)
    {
        // Sanitizer reports (including UBSan's own SEGV and stack-overflow reports) go to ubsan.<pid> instead of stderr, which is
        // the candidate's captured output.
        // On Windows the path is relative to the run folder, the program's own: a ':' separates UBSAN_OPTIONS, and "C:\" has one.
        var logPath = OperatingSystem.IsWindows() ? SanitizerLogPrefix : workspace.File(SanitizerLogPrefix);
        var options = $"print_stacktrace=0:dump_registers=0:log_path={logPath}";
        var environment = new Dictionary<string, string> { ["UBSAN_OPTIONS"] = options };
        foreach (var (key, value) in Executables.RunEnvironment(Toolchain)) environment[key] = value;
        return new(workspace.File(Executables.Name("solution")), [], environment);
    }

    public const string SanitizerLogPrefix = "ubsan";

    /// Reads and removes the sanitizer logs, so a relaunch starts clean.
    public string CrashLog(Workspace workspace)
    {
        var names = Directory.Exists(workspace.Path)
            ? Directory.EnumerateFiles(workspace.Path, SanitizerLogPrefix + ".*").Select(Path.GetFileName).OfType<string>().ToList()
            : [];
        try
        {
            return string.Join("\n", names.Select(n => workspace.Read(n, limit: 16384)).OfType<string>());
        }
        finally
        {
            foreach (var name in names) try { File.Delete(workspace.File(name)); } catch { }
        }
    }

    public string CleanCompilerOutput(string output) =>
        CompileDiagnostics.Clang(output, ((ILanguageAdapter)this).SourceFile, Project.Files.Keys.ToHashSet());
}

/// Generates main.cpp: the only problem-specific C++ is naming what to call. Argument types come from the candidate's declarations
/// through template deduction, except for design-problem constructors, whose arguments are built from the dossier's types.
internal static class CppDispatch
{
    /// The runtime header arrives through `-include` or `-include-pch`, ahead of this file. The kinds' definitions come from
    /// opengrind_kinds.hpp, one `#define` each, so the precompiled runtime never defines a `Node`. jobs/verify/runner.py writes the
    /// same file.
    public static string MainSource(Signature signature)
    {
        var kinds = signature.Kinds;
        var output = string.Concat(kinds.Select(k => $"#define OPENGRIND_KIND_{RawEnum.Of(k).ToUpperInvariant()}\n"));
        if (kinds.Count > 0) output += "#include \"opengrind_kinds.hpp\"\n";
        output += "#include \"solution.cpp\"\n\n";
        switch (signature)
        {
            case Signature.Function f:
                var method = Naming.CamelCase(f.Value.Name);
                output += $$"""
                    static opengrind::Json opengrind_case(const opengrind::Json& args) {
                        Solution solution;
                        return opengrind::invoke(solution, &Solution::{{method}}, args, {{f.Value.InPlaceArgument ?? -1}});
                    }

                    """;
                break;
            case Signature.Design d:
                var cls = d.Value.ClassName;
                // The runtime strips constructor values that aren't passed (a provided global's) first.
                var constructor = d.Value.Constructor.Where(p => p.IsPassed).ToList();
                var locals = string.Concat(constructor.Select((p, i) =>
                    $"        {CppTypes.Value(p.Type)} a{i} = opengrind::Conv<{CppTypes.Value(p.Type)}>::from(args[{i}]);\n"));
                var constructorArgs = string.Join(", ", constructor.Select((_, i) => $"a{i}"));
                var table = string.Concat(d.Value.Methods.Select(m =>
                    $"        {{\"{m.Name}\", []({cls}& self, const opengrind::Json& args) {{ return opengrind::invoke(self, &{cls}::{Naming.CamelCase(m.Name)}, args, -1); }}}},\n"));
                output += $"static opengrind::Json opengrind_case(const opengrind::Json& test) {{\n"
                    + $"    opengrind::Factory<{cls}> make = [](const opengrind::Json& args) {{\n"
                    + $"        opengrind::expect_arity(args, {constructor.Count});\n"
                    + $"{locals}        return opengrind::timed([&] {{ return std::make_unique<{cls}>({constructorArgs}); }});\n"
                    + "    };\n"
                    + $"    opengrind::MethodTable<{cls}> methods = {{\n"
                    + $"{table}    }};\n"
                    + $"    return opengrind::run_design<{cls}>(test, make, methods);\n"
                    + "}\n";
                break;
        }
        output += "int main(int argc, char** argv) { return opengrind::run_main(argc, argv, opengrind_case); }\n";
        return output;
    }
}
