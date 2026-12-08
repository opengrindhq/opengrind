using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Runner;

/// Runs a dossier's Python checker (`CompareMode.Custom`) over every case in one sandboxed subprocess. The checker is dossier code,
/// not the candidate's, but it runs under the same sandbox and limits because a generated dossier is model output.
internal sealed record CustomChecker(Toolchain? Python, Launcher Launcher)
{
    internal sealed record Case(List<JSONValue> Args, JSONValue Expected, JSONValue Actual);

    internal abstract record Verdict
    {
        internal sealed record Decided(bool Passed) : Verdict;
        /// The checker raised on this case.
        internal sealed record Undecided(string Why) : Verdict;
    }

    internal abstract class Failure : Exception
    {
        private Failure(string message) : base(message) { }

        internal sealed class NoPython() : Failure("this problem's custom answer checker needs Python 3, which isn't installed");
        internal sealed class Failed(string why) : Failure($"the custom answer checker didn't run: {why}");

        public string Description => Message;
    }

    internal sealed record RawVerdict
    {
        public bool? Passed { get; set; }
        public string? Error { get; set; }
    }

    /// Every case's verdict, or why the checker didn't run.
    internal abstract record Result
    {
        internal sealed record Success(List<Verdict> Verdicts) : Result;
        internal sealed record Failure(CustomChecker.Failure Reason) : Result;
    }

    public async Task<Result> Check(string source, List<Case> cases, Workspace workspace, CancellationToken cancellationToken = default)
    {
        if (Python is null) return new Result.Failure(new Failure.NoPython());
        if (cases.Count == 0) return new Result.Success([]);
        try
        {
            workspace.Write("check.py", source);
            workspace.Write("checker.py", HarnessFiles.Text("checker.py"));
            workspace.Write("check_cases.json", RunnerJson.Encode(cases));
        }
        catch (Exception error)
        {
            return new Result.Failure(new Failure.Failed(error.Message));
        }
        var command = new Command(Python.Executable,
            ["-B", workspace.File("checker.py"), workspace.File("check.py"), workspace.File("check_cases.json"), workspace.File("check_verdicts.json")],
            new() { ["PYTHONDONTWRITEBYTECODE"] = "1", ["PYTHONIOENCODING"] = "utf-8" });
        var outcome = await Launcher.RunToCompletion(command, workspace, allowProcessCreation: false, TimeSpan.FromSeconds(20), memoryLimitMB: 1024,
            log: "check.log", cancellationToken: cancellationToken);
        if (outcome != new Termination.Finished(new ChildProcess.Exit.Exited(0)))
        {
            var log = workspace.Tail("check.log", limit: 600).Trim();
            return new Result.Failure(new Failure.Failed(log.Length == 0 ? outcome.ToString() : log));
        }
        List<RawVerdict> verdicts;
        try
        {
            verdicts = JSONValue.Decode(RunnerJson.Reading.GetTypeInfo<List<RawVerdict>>(), File.ReadAllBytes(workspace.File("check_verdicts.json")));
        }
        catch (Exception)
        {
            return new Result.Failure(new Failure.Failed("it produced no verdicts"));
        }
        if (verdicts.Count != cases.Count) return new Result.Failure(new Failure.Failed("it produced no verdicts"));
        return new Result.Success(verdicts.Select(raw => raw.Passed is { } passed
            ? (Verdict)new Verdict.Decided(passed)
            : new Verdict.Undecided(raw.Error ?? "no verdict")).ToList());
    }
}
