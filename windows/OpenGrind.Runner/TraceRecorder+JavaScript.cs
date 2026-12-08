using OpenGrind.Core;

namespace OpenGrind.Runner;

/// The learner's JavaScript code, recorded for the board: `Harness/recorders/javascript/recorder.js`, with the
/// Node the runner found and its own inspector, so nothing more is installed.
///
/// Each request runs in a process of its own, prepared as a test run is (the learner's `solution.js`, the harness and its
/// spec with the one test), and the processes of a call run side by side. Inside, the harness runs on the main thread and a
/// worker thread debugs it through `node:inspector`; no process is made, so the sandbox's rule against process creation stays.
/// The recorder writes recorder.py's answer, read here as `Answer`.
public sealed partial class TraceRecorder
{
    /// Whether this PC can record JavaScript: a Node the runner uses, built with its inspector.
    internal async Task<bool> CanRecordJavaScript()
    {
        if (await Node() is not { } node) return false;
        return await InspectorWorks(node.Executable);
    }

    /// Records every JavaScript request of a call, in order.
    internal async Task<List<RunRecordOutcome>> RecordJavaScript(List<RunRecordRequest> requests, ProblemDossier dossier)
    {
        if (requests.Count == 0) return [];
        List<RunRecordOutcome> All(RunRecordOutcome outcome) => requests.Select(_ => outcome).ToList();
        if (await Node() is not { } toolchain) return All(new RunRecordOutcome.Refused("error", "no Node on this PC"));
        var script = HarnessFiles.Url("recorders/javascript/recorder.js");
        if (!File.Exists(script)) return All(new RunRecordOutcome.Refused("error", "the recorder is missing from the app"));
        if (await Runner.LauncherIfChecked() is not { } checkedLauncher) return All(new RunRecordOutcome.Refused("error", SandboxUnchecked));
        // The recorder's own folder is the app's, which the container may not read (a run's folder is the only one it is given).
        if (checkedLauncher.Sandboxed) Sandbox.GrantRead(Path.GetDirectoryName(script)!);
        var tasks = requests.Select(request => RecordJavaScript(request, dossier, toolchain, script, checkedLauncher.Sandboxed)).ToList();
        var outcomes = await Task.WhenAll(tasks);
        return outcomes.ToList();
    }

    private async Task<RunRecordOutcome> RecordJavaScript(RunRecordRequest request, ProblemDossier dossier, Toolchain node, string script, bool sandboxed)
    {
        var configuration = Runner.Configuration;
        Workspace workspace;
        try { workspace = Workspace.Create(configuration.WorkDirectory); }
        catch (Exception error) { return new RunRecordOutcome.Refused("error", error.Message); }
        try
        {
            // The workspace of a test run: the learner's file, the harness, and its spec with the one test.
            var entry = BuildProject.EntryFile(CodeLanguage.JavaScript, dossier.Signature);
            var adapter = new JavaScriptAdapter(node, new BuildProject(CodeLanguage.JavaScript, new Dictionary<string, string> { [entry] = request.Code }, entry));
            try
            {
                adapter.Prepare(dossier.Signature, workspace);
                var test = new TestCase(request.Test, request.Args, JSONValue.NullValue);
                var spec = new HarnessSpec(dossier.Signature, CodeLanguage.JavaScript, ((ILanguageAdapter)adapter).SourceFile, [test],
                    configuration.OutputLimitPerTest);
                workspace.Write("spec.json", RunnerJson.Encode(spec));
                var record = new Spec(request, dossier.Signature, Limits.Seconds, configuration.MemoryLimitMB);
                workspace.Write("record.json", RunnerJson.Encode(record));
            }
            catch (Exception error)
            {
                return new RunRecordOutcome.Refused("error", error.Message);
            }

            // The harness's own command line (Node's stack and heap), with the recorder in the harness's place.
            var launcher = new Launcher(sandboxed, Launcher.AvailableStackKB());
            var command = adapter.RunCommand(workspace, new RuntimeLimits(configuration.MemoryLimitMB, launcher.StackKB));
            command.Arguments.RemoveAt(command.Arguments.Count - 1);
            // The recorder debugs the harness on the main thread, so it runs there, not on node-stack.js's worker.
            if (Executables.NodeStackScript is { } stack && command.Arguments.IndexOf(stack) is var at and >= 0)
                command.Arguments.RemoveRange(at, command.Arguments.Count - at);
            command.Arguments.AddRange([script, workspace.File("record.json"), workspace.File("out.json")]);
            ChildProcess child;
            try
            {
                child = launcher.Launch(command, workspace, allowProcessCreation: false, cpuSeconds: (int)Limits.Wall.TotalSeconds + 3,
                    stdout: "stdout.log", stderr: "stderr.log");
            }
            catch (Exception error)
            {
                return new RunRecordOutcome.Refused("error", error.Message);
            }
            var watch = new Watch
            {
                Deadline = MonotonicClock.Now + Limits.Wall,
                MemoryLimit = (ulong)(configuration.MemoryLimitMB + adapter.RuntimeOverheadMB) << 20,
                OutputFiles = [workspace.File("stdout.log"), workspace.File("stderr.log"), workspace.File("out.json")],
                OutputLimit = configuration.OutputLimitTotalBytes,
            };
            var termination = await Supervision.Supervise(child, watch);
            if (termination is not Termination.Finished { Exit: ChildProcess.Exit.Exited exited })
                return new RunRecordOutcome.Refused("ranOut", $"the recorder was stopped: {termination}");
            if (exited.Code != 0)
            {
                var code = exited.Code is >= 125 and <= 127 ? "error" : "ranOut";
                var said = workspace.Tail("stderr.log", limit: 400).Trim();
                return new RunRecordOutcome.Refused(code, $"the recorder ended with status {exited.Code}: {said}");
            }
            // Unlike the other recorders' out.json, this one holds the one answer, not a list.
            try
            {
                if (workspace.Read("out.json", limit: 64 << 20) is { } text)
                    return JSONValue.Decode(RunnerJson.Reading.GetTypeInfo<Answer>(), System.Text.Encoding.UTF8.GetBytes(text)).Outcome;
            }
            catch (Exception)
            {
            }
            return new RunRecordOutcome.Refused("error", "the recorder's answer could not be read");
        }
        finally
        {
            workspace.Remove();
        }
    }

    private async Task<Toolchain?> Node() =>
        (await Runner.Toolchains()).FirstOrDefault(t => t.Language == CodeLanguage.JavaScript);

    /// Whether a Node has its inspector (a Node can be built without one), asked once for each Node.
    private static async Task<bool> InspectorWorks(string executable)
    {
        lock (inspectorGate)
        {
            if (inspectorChecked.TryGetValue(executable, out var known)) return known;
        }
        var probe = await ToolProbe.Run(executable,
        [
            "-e", "const i = require('node:inspector'); process.exit(typeof i.Session.prototype.connectToMainThread === 'function' ? 0 : 3)",
        ]);
        var works = probe?.Exit == new ChildProcess.Exit.Exited(0);
        lock (inspectorGate) inspectorChecked[executable] = works;
        return works;
    }

    private static readonly Lock inspectorGate = new();
    private static readonly Dictionary<string, bool> inspectorChecked = [];
}
