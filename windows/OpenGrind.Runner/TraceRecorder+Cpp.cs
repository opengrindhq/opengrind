using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Runner;

/// The learner's C++ code, recorded for the board by the harness's recorders/cpp/cpp_recorder.py: lldb runs the
/// runner's C++ harness on the test, built as the runner builds it with -O0 -g, and stops at every line of the learner's code.
/// lldb's Python module loads only into the Python it was built for.
///
/// On Windows no lldb with its Python module is found yet (llvm-mingw's lldb is built without Python), so `CanRecordCpp` is false
/// and a C++ request is refused with the reason; the build and the spec are the Mac's, ready for one.
public sealed partial class TraceRecorder
{
    /// Whether this PC can record C++: the runner's clang, an lldb whose Python module loads, and debugging that can't ask for a
    /// password. Found once a process, without starting lldb.
    internal Task<bool> CanRecordCpp() => CppRecorderSupport.Shared.Usable(this);

    /// Records every C++ request of a call, in order, as recorder.py's answers are read (`Answer`).
    internal Task<List<RunRecordOutcome>> RecordCpp(List<RunRecordRequest> requests, ProblemDossier dossier) => RecordCpp(requests, dossier.Signature);

    internal async Task<List<RunRecordOutcome>> RecordCpp(List<RunRecordRequest> requests, Signature signature)
    {
        if (requests.Count == 0) return [];
        List<RunRecordOutcome> All(RunRecordOutcome outcome) => requests.Select(_ => outcome).ToList();
        if (signature is not Signature.Function) return All(new RunRecordOutcome.Refused("unsupported", "a class question"));
        if ((await Runner.Toolchains()).FirstOrDefault(t => t.Language == CodeLanguage.Cpp) is not { } toolchain)
            return All(new RunRecordOutcome.Refused("error", "no C++ compiler on this PC"));
        if (await CppRecorderSupport.Shared.DebuggingMayAsk())
            return All(new RunRecordOutcome.Refused("error", "debugging on this PC could ask for an administrator's password"));
        if (await CppRecorderSupport.Shared.Debugger() is not { } debugger)
            return All(new RunRecordOutcome.Refused("error", "no lldb with its Python on this PC"));
        var script = HarnessFiles.Url("recorders/cpp/cpp_recorder.py");
        if (!File.Exists(script)) return All(new RunRecordOutcome.Refused("error", "the C++ recorder is missing from the app"));
        var configuration = Runner.Configuration;
        if (await Runner.LauncherIfChecked() is not { } launcher) return All(new RunRecordOutcome.Refused("error", SandboxUnchecked));
        var flags = CppFlags(toolchain.Sysroot);
        var cached = await CppRuntimeCache.Shared.ArtifactsFor(toolchain, CppCacheDirectory(configuration), launcher, flags);
        Workspace workspace;
        try { workspace = Workspace.Create(configuration.WorkDirectory); }
        catch (Exception error) { return All(new RunRecordOutcome.Refused("error", error.Message)); }
        try
        {
            var seconds = CppSeconds(Limits);
            try
            {
                var build = new CppSpec.Build(toolchain.Executable, flags, cached?.Pch, cached?.Object, toolchain.Version);
                if (cached is null)
                {
                    workspace.Write("opengrind_runtime.hpp", HarnessFiles.Text("opengrind_runtime.hpp"));
                    workspace.Write("opengrind_hardening.hpp", HarnessFiles.Text("opengrind_hardening.hpp"));
                    workspace.Write("opengrind_runtime.cpp", HarnessFiles.Text("opengrind_runtime.cpp"));
                    build = build with { RuntimeDir = workspace.Path };
                }
                var folders = new Dictionary<string, string>();
                var records = new List<CppSpec.Record>();
                foreach (var (request, index) in requests.Select((r, i) => (r, i)))
                {
                    if (!folders.TryGetValue(request.Code, out var folder))
                    {
                        folder = $"b{folders.Count}";
                        folders[request.Code] = folder;
                        workspace.Write($"{folder}/solution.cpp", request.Code);
                        workspace.Write($"{folder}/main.cpp", CppDispatch.MainSource(signature));
                        if (signature.Kinds.Count > 0) workspace.Write($"{folder}/opengrind_kinds.hpp", HarnessFiles.Text("opengrind_kinds.hpp"));
                    }
                    var harness = $"spec-{index}.json";
                    var test = new TestCase(request.Test, request.Args, JSONValue.NullValue);
                    var spec = new HarnessSpec(signature, CodeLanguage.Cpp, "solution.cpp", [test], configuration.OutputLimitPerTest);
                    workspace.Write($"{folder}/{harness}", RunnerJson.Encode(spec));
                    records.Add(new CppSpec.Record(workspace.File(folder), harness, new Spec(request, signature, seconds, configuration.MemoryLimitMB)));
                }
                workspace.Write("spec.json", RunnerJson.Encode(new CppSpec(build, records)));
            }
            catch (Exception error)
            {
                return All(new RunRecordOutcome.Refused("error", error.Message));
            }

            var command = new Command(debugger.Python, ["-B", script, workspace.File("spec.json"), workspace.File("out.json")],
                new() { ["PYTHONPATH"] = debugger.LldbPython, ["PYTHONDONTWRITEBYTECODE"] = "1", ["PYTHONIOENCODING"] = "utf-8", ["PYTHONHASHSEED"] = "0" });
            var wall = Limits.Wall + TimeSpan.FromSeconds(seconds + 1) * requests.Count;
            ChildProcess child;
            try
            {
                child = launcher.Launch(command, workspace, allowProcessCreation: true, cpuSeconds: (int)wall.TotalSeconds + 3, stdout: "stdout.log", stderr: "stderr.log");
            }
            catch (Exception error)
            {
                return All(new RunRecordOutcome.Refused("error", error.Message));
            }
            // lldb and the debugger's own process take a few hundred megabytes beside the program.
            var watch = new Watch
            {
                Deadline = MonotonicClock.Now + wall,
                MemoryLimit = (ulong)(configuration.MemoryLimitMB + 768) << 20,
                OutputFiles = [workspace.File("stdout.log"), workspace.File("stderr.log"), workspace.File("out.json")],
                OutputLimit = configuration.OutputLimitTotalBytes,
            };
            var termination = await Supervision.Supervise(child, watch);
            return Answers(termination, workspace, requests.Count);
        }
        finally
        {
            if (!configuration.KeepWorkDirectories) workspace.Remove();
        }
    }

    /// The runner's C++ flags (`CppAdapter.Flags`, the hardening and UBSan that make a bad index an error) with -O0 -g in place of
    /// -O2, so every variable has its place and every line its code.
    internal static List<string> CppFlags(string? sysroot) =>
        CppAdapter.Flags(sysroot).SelectMany(f => f == "-O2" ? new[] { "-O0", "-g" } : [f]).ToList();

    /// The recorder's runtime build sits beside the runner's, in a folder of its own: a cache folder keeps one entry.
    internal static string CppCacheDirectory(LocalCodeRunner.ConfigurationType configuration) =>
        Path.Combine(Path.GetDirectoryName(configuration.CacheDirectory)!, "cpp-recorder-runtime");

    /// lldb stops the program at every line, about 4 ms each where Python's tracer takes microseconds, so a C++ record gets several
    /// times the Python recorder's seconds.
    internal static double CppSeconds(LimitsType limits) => Math.Max(4, limits.Seconds * 6);

    /// cpp_recorder.py's spec: how to build, and recorder.py's records with where each one's build is.
    internal sealed record CppSpec(CppSpec.Build BuildSpec, List<CppSpec.Record> Records)
    {
        [JsonPropertyName("build")] public Build BuildSpec { get; set; } = BuildSpec;

        internal sealed record Build(string Clang, List<string> Flags, string? Pch, string? Object, string Runtime, string? RuntimeDir = null);

        /// A record is recorder.py's spec with where its build is, `dir` and `harness`, beside its keys.
        [JsonConverter(typeof(Coding))]
        internal sealed record Record(string Dir, string Harness, Spec Spec)
        {
            internal sealed class Coding : JsonConverter<Record>
            {
                public override Record Read(ref System.Text.Json.Utf8JsonReader reader, Type typeToConvert, System.Text.Json.JsonSerializerOptions options) =>
                    throw new NotSupportedException("a record is only written");

                public override void Write(System.Text.Json.Utf8JsonWriter writer, Record value, System.Text.Json.JsonSerializerOptions options)
                {
                    var fields = JSONValue.Parse(RunnerJson.Encode(value.Spec)).ObjectValue ?? [];
                    fields["dir"] = value.Dir;
                    fields["harness"] = value.Harness;
                    System.Text.Json.JsonSerializer.Serialize(writer, (JSONValue)new JSONValue.Object(fields), RunnerJson.Reading.GetTypeInfo<JSONValue>());
                }
            }
        }
    }
}

/// What the C++ recorder needs from the toolchain, found once a process.
internal sealed class CppRecorderSupport
{
    internal sealed record DebuggerType(
        /// The Python that lldb's Python module is built for.
        string Python,
        /// `lldb -P`: the folder holding the lldb module.
        string LldbPython);

    public static readonly CppRecorderSupport Shared = new();

    private readonly ProbeMemo<DebuggerType?> found = new();
    private readonly ProbeMemo<bool> proof = new();

    /// Check again: every answer is worked out afresh.
    public Task Forget()
    {
        found.Reset();
        proof.Reset();
        return Task.CompletedTask;
    }

    /// Found once a process, unless a probe in it didn't answer in time: that answer stands for that call only.
    public Task<DebuggerType?> Debugger() => found.Value(Locate);

    /// Whether C++ can be recorded here, found once a process: see `TraceRecorder.CanRecordCpp`.
    public Task<bool> Usable(TraceRecorder recorder) => proof.Value(async () => await Check(recorder, await DebuggingMayAsk(), await Debugger()));

    /// Whether starting lldb could make the system show a password dialog. On the Mac taskgated may ask; Windows lets a user debug
    /// their own processes without asking.
    public Task<bool> DebuggingMayAsk() => Task.FromResult(false);

    /// An lldb beside the runner's clang (or on PATH on Linux) whose Python module imports, with the Python it names.
    private static async Task<DebuggerType?> Locate()
    {
        if (OperatingSystem.IsLinux())
        {
            var env = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (System.Collections.DictionaryEntry entry in System.Environment.GetEnvironmentVariables())
                env[(string)entry.Key] = (string?)entry.Value ?? "";
            var lldbCandidates = ToolchainLocator.Candidates("lldb", env).ToList();
            foreach (var ver in new[] { "21", "20", "19", "18", "17" })
                lldbCandidates.AddRange(ToolchainLocator.Candidates($"lldb-{ver}", env));
            foreach (var lldb in lldbCandidates.Distinct(StringComparer.Ordinal).Where(File.Exists))
            {
                if (await ToolProbe.Run(lldb, ["-P"]) is not { Exit: ChildProcess.Exit.Exited { Code: 0 } } probe) continue;
                var lldbPy = probe.FirstLine;
                if (lldbPy.Length == 0 || !File.Exists(Path.Combine(lldbPy, "lldb", "__init__.py"))) continue;
                const string importCheck = "import sys; sys.path.insert(0, sys.argv[1]); import lldb";
                foreach (var py in ToolchainLocator.PythonCandidates(env))
                {
                    if (await ToolProbe.Run(py, ["-B", "-c", importCheck, lldbPy]) is { Exit: ChildProcess.Exit.Exited { Code: 0 } })
                        return new DebuggerType(py, lldbPy);
                }
            }
            return null;
        }
        var toolchain = RuntimeStore.Shared.ReadyToolchain(CodeLanguage.Cpp);
        if (toolchain is null) return null;
        var winLldb = Path.Combine(Path.GetDirectoryName(toolchain.Executable)!, "lldb.exe");
        if (await ToolProbe.Run(winLldb, ["-P"]) is not { Exit: ChildProcess.Exit.Exited { Code: 0 } } winProbe) return null;
        if (!File.Exists(Path.Combine(winProbe.FirstLine, "lldb", "__init__.py"))) return null;
        return null;
    }

    /// The runner's clang, and the lldb module importing into its Python (which starts no debugger).
    private static async Task<bool> Check(TraceRecorder recorder, bool mayAsk, DebuggerType? debugger)
    {
        // A look that hasn't answered for every language counts as a timeout here, so this "no" isn't kept for the process.
        var detection = await recorder.Runner.Detection();
        if (!detection.IsComplete) ProbeWatch.Current?.NoteTimeout();
        if (mayAsk || debugger is null || !detection.Toolchains.Any(t => t.Language == CodeLanguage.Cpp)) return false;
        const string script = "import sys; sys.path.insert(0, sys.argv[1]); import lldb";
        if (await ToolProbe.Run(debugger.Python, ["-B", "-c", script, debugger.LldbPython]) is not { } probe) return false;
        return probe.Exit == new ChildProcess.Exit.Exited(0);
    }
}
