using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Runner;

/// The app's `IRunRecorder`: runs the harness folder's recorder.py, the one file the catalog build also loads, with
/// the Python 3 the runner found, under the runner's sandbox, hash seed and memory limit.
///
/// One process answers every request of a call, so a try's two runs (the learner's code and the question's own solution) cost one
/// start. A call is short by design: the recorder's own limits are tighter than the build's, and a wall backstop kills a process
/// that outlasts them. A killed or crashed process gives `ranOut` for each request, the recorder's own refusals give the codes it
/// writes, and nothing here throws.
public sealed partial class TraceRecorder : IRunRecorder
{
    /// What one record may use. The recorder ends a run by `Seconds` itself; the wall is only the backstop for a process that can't
    /// (a long call into the standard library). Measured records take 44 to 94 ms, so these are far above need.
    public sealed record LimitsType
    {
        /// The recorder's own limit for one request, in seconds.
        public double Seconds { get; set; } = 0.8;
        /// The backstop for the whole call: this much, plus `Extra` for each request after the first.
        public TimeSpan Wall { get; set; } = TimeSpan.FromSeconds(2);
        public TimeSpan Extra { get; set; } = TimeSpan.FromMilliseconds(500);
    }

    internal LocalCodeRunner Runner { get; }
    internal LimitsType Limits { get; }

    /// - Parameter runner: the code runner of the app. Its toolchains, sandbox, memory limit and work directory are used.
    public TraceRecorder(LocalCodeRunner runner, LimitsType? limits = null)
    {
        Runner = runner;
        Limits = limits ?? new LimitsType();
    }

    /// The recorder runs on the Python 3 the runner found, from 3.9 up (older ones are not tried).
    public async Task<bool> CanRecord() => await Python() is not null;

    public async Task<bool> CanRecord(CodeLanguage language) => language switch
    {
        CodeLanguage.Python => await CanRecord(),
        CodeLanguage.Cpp => await CanRecordCpp(),
        CodeLanguage.Java => await CanRecordJava(),
        CodeLanguage.JavaScript => await CanRecordJavaScript(),
        _ => false,
    };

    /// The requests of each language go to that language's recorder, one process each, and the answers come back in the requests'
    /// order. A try's call can hold two languages: the learner's code and the question's own Python solution.
    public async Task<List<RunRecordOutcome>> Record(List<RunRecordRequest> requests, ProblemDossier dossier)
    {
        var outcomes = new RunRecordOutcome?[requests.Count];
        var languages = new List<CodeLanguage>();
        foreach (var request in requests) if (!languages.Contains(request.Language)) languages.Add(request.Language);
        foreach (var language in languages)
        {
            var indices = Enumerable.Range(0, requests.Count).Where(i => requests[i].Language == language).ToList();
            var group = indices.Select(i => requests[i]).ToList();
            var answers = language switch
            {
                CodeLanguage.Python => await RecordPython(group, dossier),
                CodeLanguage.Cpp => await RecordCpp(group, dossier),
                CodeLanguage.Java => await RecordJava(group, dossier),
                CodeLanguage.JavaScript => await RecordJavaScript(group, dossier),
                _ => group.Select(_ => (RunRecordOutcome)new RunRecordOutcome.Refused("unsupported", "SQL has no steps to record")).ToList(),
            };
            foreach (var (index, answer) in indices.Zip(answers)) outcomes[index] = answer;
        }
        return outcomes.Select(o => o ?? new RunRecordOutcome.Refused("ranOut", "the recorder gave no answer")).ToList();
    }

    /// recorder.py, with the Python 3 the runner found.
    internal async Task<List<RunRecordOutcome>> RecordPython(List<RunRecordRequest> requests, ProblemDossier dossier)
    {
        if (requests.Count == 0) return [];
        List<RunRecordOutcome> All(RunRecordOutcome outcome) => requests.Select(_ => outcome).ToList();
        if (await Python() is not { } toolchain) return All(new RunRecordOutcome.Refused("error", "no Python 3 on this PC"));
        var script = HarnessFiles.Url("recorder.py");
        if (!File.Exists(script)) return All(new RunRecordOutcome.Refused("error", "the recorder is missing from the app"));
        var configuration = Runner.Configuration;
        Workspace workspace;
        try { workspace = Workspace.Create(configuration.WorkDirectory); }
        catch (Exception error) { return All(new RunRecordOutcome.Refused("error", error.Message)); }
        try
        {
            try
            {
                var spec = requests.Select(r => new Spec(r, dossier.Signature, Limits.Seconds, configuration.MemoryLimitMB)).ToList();
                workspace.Write("spec.json", RunnerJson.Encode(spec));
            }
            catch (Exception error)
            {
                return All(new RunRecordOutcome.Refused("error", error.Message));
            }

            if (await Runner.LauncherIfChecked() is not { } launcher) return All(new RunRecordOutcome.Refused("error", SandboxUnchecked));
            var command = new Command(toolchain.Executable, ["-B", script, workspace.File("spec.json"), workspace.File("out.json")],
                new() { ["PYTHONDONTWRITEBYTECODE"] = "1", ["PYTHONIOENCODING"] = "utf-8", ["PYTHONHASHSEED"] = "0" });
            var wall = Limits.Wall + Limits.Extra * (requests.Count - 1);
            ChildProcess child;
            try
            {
                child = launcher.Launch(command, workspace, allowProcessCreation: false, cpuSeconds: (int)wall.TotalSeconds + 3,
                    stdout: "stdout.log", stderr: "stderr.log");
            }
            catch (Exception error)
            {
                return All(new RunRecordOutcome.Refused("error", error.Message));
            }
            var watch = new Watch
            {
                Deadline = MonotonicClock.Now + wall,
                MemoryLimit = (ulong)(configuration.MemoryLimitMB + 64) << 20,
                OutputFiles = [workspace.File("stdout.log"), workspace.File("stderr.log"), workspace.File("out.json")],
                OutputLimit = configuration.OutputLimitTotalBytes,
            };
            var termination = await Supervision.Supervise(child, watch);
            return Answers(termination, workspace, requests.Count);
        }
        finally
        {
            workspace.Remove();
        }
    }

    /// The answers of a recorder process that wrote out.json, or one refusal for each request saying why there are none.
    internal static List<RunRecordOutcome> Answers(Termination termination, Workspace workspace, int count)
    {
        List<RunRecordOutcome> All(RunRecordOutcome outcome) => Enumerable.Repeat(outcome, count).ToList();
        if (termination is not Termination.Finished { Exit: ChildProcess.Exit.Exited exited })
            return All(new RunRecordOutcome.Refused("ranOut", $"the recorder was stopped: {termination}"));
        if (exited.Code != 0)
        {
            // 125 to 127: the recorder or its runtime could not start. Anything else: the recorder, or its runtime, died.
            var code = exited.Code is >= 125 and <= 127 ? "error" : "ranOut";
            var said = workspace.Tail("stderr.log", limit: 400).Trim();
            return All(new RunRecordOutcome.Refused(code, $"the recorder ended with status {exited.Code}: {said}"));
        }
        if (workspace.Read("out.json", limit: 64 << 20) is not { } text) return All(new RunRecordOutcome.Refused("error", "the recorder's answer could not be read"));
        try
        {
            var answers = JSONValue.Decode(RunnerJson.Reading.GetTypeInfo<List<Answer>>(), System.Text.Encoding.UTF8.GetBytes(text));
            if (answers.Count != count) return All(new RunRecordOutcome.Refused("error", "the recorder's answer could not be read"));
            return answers.Select(a => a.Outcome).ToList();
        }
        catch (Exception)
        {
            return All(new RunRecordOutcome.Refused("error", "the recorder's answer could not be read"));
        }
    }

    /// The runner's own judgement of a test: the question's compare mode, float tolerance and custom checker.
    public Task<bool> Accepts(JSONValue actual, JSONValue expected, List<JSONValue> args, ProblemDossier dossier) =>
        Runner.Accepts(actual, expected, args, dossier.Compare);

    // MARK: - What it needs

    private async Task<Toolchain?> Python() =>
        (await Runner.Toolchains()).FirstOrDefault(t => t.Language == CodeLanguage.Python && AtLeast39(t.Version));

    /// Why nothing was recorded while the sandbox check hasn't answered (a busy PC): the code never runs unsandboxed instead.
    internal const string SandboxUnchecked = "this PC didn't answer the sandbox check in time";

    /// "Python 3.14.7" and the like.
    internal static bool AtLeast39(string version)
    {
        var word = System.Text.RegularExpressions.Regex.Matches(version, "[0-9.]+").Select(m => m.Value).FirstOrDefault(w => w.Contains('.'));
        var numbers = word?.Split('.').Select(p => int.TryParse(p, out var n) ? (int?)n : null).OfType<int>().ToList() ?? [];
        if (numbers.Count < 2) return false;
        return numbers[0] > 3 || (numbers[0] == 3 && numbers[1] >= 9);
    }

    // MARK: - The recorder's words

    /// One record of recorder.py's spec. The recorder's limits for a live record are its own defaults, but for the seconds and the
    /// memory, which come from the app.
    internal sealed record Spec
    {
        public string Source { get; set; }
        public Signature Signature { get; set; }
        public List<JSONValue> Args { get; set; }
        public string Solution { get; set; }
        public string Test { get; set; }
        public bool Stops { get; set; }
        public RecorderLimits Limits { get; set; }

        internal sealed record RecorderLimits(double Seconds, [property: JsonPropertyName("memory_mb")] int MemoryMB);

        public Spec(RunRecordRequest request, Signature signature, double seconds, int memoryMB)
        {
            Source = request.Code;
            Signature = signature;
            Args = request.Args;
            Solution = request.Solution;
            Test = request.Test;
            Stops = request.Stops;
            Limits = new RecorderLimits(seconds, memoryMB);
        }
    }

    /// One answer of recorder.py: a trace, or a refusal.
    internal sealed record Answer
    {
        [JsonConverter(typeof(JSONValue.OptionalCoding))] public JSONValue? Trace { get; set; }
        public RefusalType? Refused { get; set; }

        internal sealed record RefusalType
        {
            [JsonRequired] public string Code { get; set; } = "";
            public string? Why { get; set; }
        }

        /// The recorder's codes are keys of formats/sheet.json `yours.reasons`; a code that isn't one reads as `error`.
        public static readonly HashSet<string> Codes = ["too-long", "too-big", "too-deep", "too-slow", "unsupported", "error"];

        [JsonIgnore]
        public RunRecordOutcome Outcome
        {
            get
            {
                // The answer the harness encoded is the trace's result, which a run that stopped at an error doesn't have.
                if (Trace is not null) return new RunRecordOutcome.Recorded(Trace, Trace["result"]);
                var code = Refused?.Code ?? "error";
                return new RunRecordOutcome.Refused(Codes.Contains(code) ? code : "error", Refused?.Why ?? "no answer");
            }
        }
    }
}
