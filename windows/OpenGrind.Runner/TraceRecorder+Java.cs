using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using OpenGrind.Core;
using ValueType = OpenGrind.Core.ValueType;

namespace OpenGrind.Runner;

/// The learner's Java code, recorded for the board by the harness folder's recorders/java program: a Java
/// program that compiles the learner's file with javac's API, runs the runner's own harness in a second JVM under the JDK's
/// debugger interface (JDI, module jdk.jdi, in every JDK), and writes recorder.py's trace and answers.
///
/// The recorder ships as source and is compiled at first use with the JDK the runner found, with the harness's classes, into
/// a cache entry kept by `JavaRecorderCache` beside the C++ runtime's; the same first use records a small run to make a class
/// data sharing archive of the recorder's classes, which takes about 90 ms off each later start.
///
/// The two JVMs talk over JDWP on one loopback port. The AppContainer has no loopback, which JDWP needs: the recorder runs in its
/// job without the container; left: a container with a loopback exemption.
public sealed partial class TraceRecorder
{
    /// Whether this PC can record Java: a JDK with its debugger and compiler, and the recorder built from them.
    internal async Task<bool> CanRecordJava()
    {
        if (await Java() is not { } toolchain || await JavaLauncher() is not { } launcher) return false;
        return await JavaRecorderCache.Shared.ArtifactsFor(toolchain, JavaCacheRoot, launcher) is not null;
    }

    /// Records every Java request of a call, in order, in one recorder process, as recorder.py's answers are read (`Answer`).
    internal async Task<List<RunRecordOutcome>> RecordJava(List<RunRecordRequest> requests, ProblemDossier dossier)
    {
        if (requests.Count == 0) return [];
        List<RunRecordOutcome> All(RunRecordOutcome outcome) => requests.Select(_ => outcome).ToList();
        if (await Java() is not { } toolchain) return All(new RunRecordOutcome.Refused("error", "no Java on this PC"));
        if (await JavaLauncher() is not { } launcher) return All(new RunRecordOutcome.Refused("error", SandboxUnchecked));
        if (await JavaRecorderCache.Shared.ArtifactsFor(toolchain, JavaCacheRoot, launcher) is not { } cache)
            return All(new RunRecordOutcome.Refused("error", "the Java recorder could not be built"));
        var configuration = Runner.Configuration;
        Workspace workspace;
        try { workspace = Workspace.Create(configuration.WorkDirectory); }
        catch (Exception error) { return All(new RunRecordOutcome.Refused("error", error.Message)); }
        try
        {
            // A function's run is the call the test makes; a class's, every call the test makes of the class.
            var entry = dossier.Signature switch
            {
                Signature.Function { Value: var function } => Naming.Member(function.Name, CodeLanguage.Java),
                Signature.Design { Value: var design } => design.ClassName,
                _ => throw new InvalidOperationException("a signature of no known kind"),
            };
            var records = new List<JavaRecordSpec>();
            try
            {
                foreach (var (request, index) in requests.Select((r, i) => (r, i)))
                {
                    var folder = Subfolder($"r{index}", workspace);
                    var file = BuildProject.EntryFile(CodeLanguage.Java, dossier.Signature);
                    var adapter = new JavaAdapter(toolchain, new BuildProject(CodeLanguage.Java, new Dictionary<string, string> { [file] = request.Code }, file));
                    adapter.Prepare(dossier.Signature, folder);
                    var test = new TestCase(request.Test, request.Args, JSONValue.NullValue);
                    var harness = new HarnessSpec(dossier.Signature, CodeLanguage.Java, file, [test], configuration.OutputLimitPerTest);
                    folder.Write("spec.json", RunnerJson.Encode(harness));
                    records.Add(new JavaRecordSpec(
                        folder.Path, entry, dossier.Signature, request.Args, request.Solution, request.Test, request.Stops,
                        new JavaRecordSpec.LimitsType(Limits.Seconds, configuration.MemoryLimitMB), SourcesToCompile(folder)));
                }
            }
            catch (Exception error)
            {
                return All(new RunRecordOutcome.Refused("error", error.Message));
            }

            var wall = Limits.Wall + JavaStart + (Limits.Extra + JavaStart) * (requests.Count - 1);
            var termination = await JavaRecorderCache.RunRecorder(
                records, cache, toolchain, configuration.MemoryLimitMB, workspace, launcher, wall, configuration.OutputLimitTotalBytes);
            return Answers(termination, workspace, requests.Count);
        }
        finally
        {
            if (!configuration.KeepWorkDirectories) workspace.Remove();
        }
    }

    /// What a Java record takes beyond Python's: two JVM starts and a compile, measured at 0.2 to 0.5 s a record.
    internal static readonly TimeSpan JavaStart = TimeSpan.FromSeconds(3);

    /// The files javac compiles for a record: the learner's and the kinds' classes. The harness's own classes come compiled from
    /// the cache, unless the learner wrote their own ListNode or TreeNode, which the harness must then be compiled against.
    internal static List<string> SourcesToCompile(Workspace folder)
    {
        var files = (Directory.Exists(folder.Path) ? Directory.EnumerateFiles(folder.Path).ToList() : [])
            .Select(path => Path.GetFileName(path)).Where(name => name.EndsWith(".java", StringComparison.Ordinal)).Order(StringComparer.Ordinal).ToList();
        HashSet<string> cached = ["OpenGrindHarness.java", "ListNode.java", "TreeNode.java"];
        if (!files.Contains("ListNode.java") || !files.Contains("TreeNode.java")) return files;
        return files.Where(name => !cached.Contains(name)).ToList();
    }

    internal static Workspace Subfolder(string name, Workspace workspace)
    {
        var path = workspace.File(name);
        Directory.CreateDirectory(path);
        return new Workspace(path);
    }

    private async Task<Toolchain?> Java() =>
        (await Runner.Toolchains()).FirstOrDefault(t => t.Language == CodeLanguage.Java);

    private async Task<Launcher?> JavaLauncher() => await Runner.LauncherIfChecked();

    /// Beside the C++ runtime's cache: the runner's cache directory is that cache's own folder.
    private string JavaCacheRoot => Path.Combine(Path.GetDirectoryName(Runner.Configuration.CacheDirectory)!, "java-recorder");
}

/// One record of the Java recorder's spec: a folder filled as a test run's is, and recorder.py's words for the rest.
internal sealed record JavaRecordSpec
{
    public string Dir { get; set; }
    public string Entry { get; set; }
    public Signature Signature { get; set; }
    public List<JSONValue> Args { get; set; }
    public string Solution { get; set; }
    public string Test { get; set; }
    public bool Stops { get; set; }
    public LimitsType Limits { get; set; }
    public List<string> Compile { get; set; }

    internal sealed record LimitsType(double Seconds, [property: JsonPropertyName("memory_mb")] int MemoryMB);

    public JavaRecordSpec(string dir, string entry, Signature signature, List<JSONValue> args, string solution, string test, bool stops,
        LimitsType limits, List<string> compile)
    {
        Dir = dir; Entry = entry; Signature = signature; Args = args; Solution = solution; Test = test; Stops = stops;
        Limits = limits; Compile = compile;
    }
}

/// The compiled Java recorder and harness, built once per JDK and recorder source, and reused across runs and launches.
internal sealed class JavaRecorderCache
{
    internal sealed record Artifacts(string Directory)
    {
        public string Jar => Directory + Path.DirectorySeparatorChar + "recorder.jar";
        public string Classes => Directory + Path.DirectorySeparatorChar + "recorder";
        public string Harness => Directory + Path.DirectorySeparatorChar + "harness";
        public string Archive => Directory + Path.DirectorySeparatorChar + "recorder.jsa";
        public string Ready => Directory + Path.DirectorySeparatorChar + "ready";
    }

    /// The recorder program's spec: where the JDK and the compiled harness are, the loopback port for JDWP, and the records.
    internal sealed record RecorderSpec
    {
        public string JavaHome { get; set; }
        public int Port { get; set; }
        public int MemoryMB { get; set; }
        public string Harness { get; set; }
        public List<JavaRecordSpec> Records { get; set; }

        public RecorderSpec(string javaHome, int port, int memoryMB, string harness, List<JavaRecordSpec> records)
        {
            JavaHome = javaHome; Port = port; MemoryMB = memoryMB; Harness = harness; Records = records;
        }
    }

    public static readonly JavaRecorderCache Shared = new();
    public static readonly string[] Sources = ["OpenGrindRecorder.java", "RecorderCode.java", "RecorderJson.java"];

    private readonly Lock gate = new();
    private readonly Dictionary<string, Task<Artifacts?>> inFlight = [];

    /// The Swift `artifacts(for:under:launcher:)`: the recorder built for this JDK, built now if missing. Null if it can't be.
    public async Task<Artifacts?> ArtifactsFor(Toolchain toolchain, string root, Launcher launcher)
    {
        var texts = new List<string>();
        string harness, list, tree;
        try
        {
            foreach (var name in Sources) texts.Add(HarnessFiles.Text($"recorders/java/{name}"));
            harness = HarnessFiles.Text("OpenGrindHarness.java");
            list = HarnessFiles.Text("ListNode.java");
            tree = HarnessFiles.Text("TreeNode.java");
        }
        catch (Exception)
        {
            return null;
        }
        var key = Key([toolchain.Executable, toolchain.Version, harness, list, tree, .. texts]);
        var directory = Path.Combine(root, key);
        if (Existing(directory) is { } ready) return ready;
        Task<Artifacts?> task;
        lock (gate)
        {
            if (!inFlight.TryGetValue(directory, out var running))
            {
                running = Task.Run(() => Build(directory, Sources.Zip(texts).ToList(),
                    [("OpenGrindHarness.java", harness), ("ListNode.java", list), ("TreeNode.java", tree)], toolchain, launcher));
                inFlight[directory] = running;
                _ = running.ContinueWith(_ => { lock (gate) inFlight.Remove(directory); }, TaskScheduler.Default);
            }
            task = running;
        }
        return await task;
    }

    private static Artifacts? Existing(string directory)
    {
        if (Workspace.RealPath(directory) is not { } real) return null;
        var artifacts = new Artifacts(real);
        return File.Exists(artifacts.Ready) ? artifacts : null;
    }

    private static readonly Termination Clean = new Termination.Finished(new ChildProcess.Exit.Exited(0));

    /// Compiles the recorder and the harness, packs the recorder in a jar (class data sharing reads only jars), and records one
    /// small run with `-XX:ArchiveClassesAtExit` to make the archive. The archive is optional: a JVM that can't use it starts
    /// without it.
    private static async Task<Artifacts?> Build(string directory, List<(string Name, string Text)> sources, List<(string Name, string Text)> harness,
        Toolchain toolchain, Launcher launcher)
    {
        try
        {
            if (System.IO.Directory.Exists(directory)) System.IO.Directory.Delete(directory, recursive: true);
            System.IO.Directory.CreateDirectory(directory);
        }
        catch (Exception)
        {
            return null;
        }
        if (Workspace.RealPath(directory) is not { } real) return null;
        var workspace = new Workspace(real);
        var artifacts = new Artifacts(workspace.Path);
        var javac = toolchain.Compiler ?? toolchain.Executable;
        var bin = Path.GetDirectoryName(toolchain.Executable)!;
        var home = Path.GetDirectoryName(bin)!;
        try
        {
            foreach (var (name, text) in sources) workspace.Write($"src/recorder/{name}", text);
            foreach (var (name, text) in harness) workspace.Write($"src/harness/{name}", text);
        }
        catch (Exception)
        {
            return null;
        }
        List<string> flags = ["-J-XX:TieredStopAtLevel=1", "-J-XX:+UseSerialGC", "-J-Xshare:auto", "-encoding", "UTF-8", "-nowarn", "-Xlint:none", "-proc:none"];
        var recorder = launcher.RunToCompletion(
            new Command(javac, [.. flags, "-d", "recorder", .. sources.Select(s => $"src/recorder/{s.Name}")], new() { ["JAVA_HOME"] = home }),
            workspace, allowProcessCreation: true, TimeSpan.FromSeconds(60), memoryLimitMB: 4096, log: "recorder.log");
        var compiled = launcher.RunToCompletion(
            new Command(javac, [.. flags, "-g", "-implicit:none", "-d", "harness", .. harness.Select(h => $"src/harness/{h.Name}")], new() { ["JAVA_HOME"] = home }),
            workspace, allowProcessCreation: true, TimeSpan.FromSeconds(60), memoryLimitMB: 4096, log: "harness.log");
        var (recorderResult, compiledResult) = (await recorder, await compiled);
        if (recorderResult != Clean || compiledResult != Clean) return null;
        var jar = Path.Combine(bin, "jar.exe");
        if (File.Exists(jar))
        {
            var packed = await launcher.RunToCompletion(
                new Command(jar, ["cf", "recorder.jar", "-C", "recorder", "."], new() { ["JAVA_HOME"] = home }),
                workspace, allowProcessCreation: true, TimeSpan.FromSeconds(60), memoryLimitMB: 4096, log: "jar.log");
            if (packed == Clean) await WarmUp(artifacts, toolchain, workspace, launcher);
        }
        try { File.WriteAllBytes(artifacts.Ready, []); }
        catch (Exception) { return null; }
        RemoveSiblings(directory);
        return artifacts;
    }

    /// One record of a small sum, which loads every class a record uses, archived as the JVM ends.
    private static async Task WarmUp(Artifacts artifacts, Toolchain toolchain, Workspace workspace, Launcher launcher)
    {
        const string code = "class Solution {\n    public int total(int[] nums) {\n        int s = 0;\n        for (int x : nums) s += x;\n"
            + "        return s;\n    }\n}\n";
        var signature = new Signature.Function(new FunctionSignature(
            "total", [new Param("nums", new ValueType.List(new ValueType.Int()))], new ValueType.Int(), inPlaceArgument: null));
        Workspace warm, folder;
        try
        {
            warm = TraceRecorder.Subfolder("warm", workspace);
            folder = TraceRecorder.Subfolder("r0", warm);
        }
        catch (Exception)
        {
            return;
        }
        try
        {
            var adapter = new JavaAdapter(toolchain, new BuildProject(CodeLanguage.Java, new Dictionary<string, string> { ["Solution.java"] = code }, "Solution.java"));
            adapter.Prepare(signature, folder);
            List<JSONValue> args = [new JSONValue.Array([1, 2, 3])];
            var harness = new HarnessSpec(signature, CodeLanguage.Java, "Solution.java", [new TestCase("given", args, JSONValue.NullValue)], 8192);
            folder.Write("spec.json", RunnerJson.Encode(harness));
            var record = new JavaRecordSpec(folder.Path, "total", signature, args, "yours", "given", false,
                new JavaRecordSpec.LimitsType(5, 256), ["Solution.java"]);
            _ = await RunRecorder([record], artifacts, toolchain, 256, warm, launcher, TimeSpan.FromSeconds(30), 16 << 20, archiveAtExit: true);
        }
        catch (Exception)
        {
            return;
        }
        finally
        {
            warm.Remove();
        }
    }

    /// Runs the recorder on these records in this workspace: spec.json in, out.json back, stdout.log and stderr.log beside.
    public static async Task<Termination> RunRecorder(List<JavaRecordSpec> records, Artifacts cache, Toolchain toolchain, int memoryMB,
        Workspace workspace, Launcher launcher, TimeSpan wall, long outputLimit, bool archiveAtExit = false)
    {
        if (FreeLoopbackPort() is not { } port) return new Termination.Finished(new ChildProcess.Exit.Exited(126));
        var home = Path.GetDirectoryName(Path.GetDirectoryName(toolchain.Executable))!;
        try
        {
            var spec = new RecorderSpec(home, port, memoryMB, cache.Harness, records);
            workspace.Write("spec.json", RunnerJson.Encode(spec));
        }
        catch (Exception)
        {
            return new Termination.Finished(new ChildProcess.Exit.Exited(126));
        }
        List<string> arguments = ["-XX:+UseSerialGC", "-XX:TieredStopAtLevel=1", "-XX:-UsePerfData", "-Xshare:auto", "-Xmx256m", "-Xss4m"];
        if (File.Exists(cache.Jar))
        {
            if (archiveAtExit) arguments.Add($"-XX:ArchiveClassesAtExit={cache.Archive}");
            else if (File.Exists(cache.Archive)) arguments.Add($"-XX:SharedArchiveFile={cache.Archive}");
            arguments.AddRange(["-cp", cache.Jar]);
        }
        else
        {
            arguments.AddRange(["-cp", cache.Classes]);
        }
        arguments.AddRange(["OpenGrindRecorder", workspace.File("spec.json"), workspace.File("out.json")]);
        var command = new Command(toolchain.Executable, arguments, new() { ["JAVA_HOME"] = home });
        // The AppContainer has no loopback, which JDWP needs: the recorder runs in its job without the container;
        // left: a container with a loopback exemption.
        var plain = launcher;
        if (launcher.Sandboxed) plain = launcher with { Sandboxed = false };
        ChildProcess child;
        try
        {
            child = plain.Launch(command, workspace, allowProcessCreation: true, cpuSeconds: (int)wall.TotalSeconds + 5,
                stdout: "stdout.log", stderr: "stderr.log");
        }
        catch (Exception)
        {
            return new Termination.Finished(new ChildProcess.Exit.Exited(127));
        }
        // Two JVMs: the recorder (javac's heap) and the harness's, as a test run's.
        var watch = new Watch
        {
            Deadline = MonotonicClock.Now + wall,
            MemoryLimit = (ulong)(memoryMB + 512 + 512) << 20,
            OutputFiles = [workspace.File("stdout.log"), workspace.File("stderr.log"), workspace.File("out.json")],
            OutputLimit = outputLimit,
        };
        return await Supervision.Supervise(child, watch);
    }

    /// A port no one listens on now, from the system (bind to port 0).
    public static int? FreeLoopbackPort()
    {
        try
        {
            var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            try { return ((IPEndPoint)listener.LocalEndpoint).Port; }
            finally { listener.Stop(); }
        }
        catch (Exception)
        {
            return null;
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
