namespace OpenGrind.Core;

// MARK: - Run recorder

/// One run to record: code on one input, written down as a trace (formats/trace.schema.json).
public sealed record RunRecordRequest
{
    /// The code that ran: the learner's last code run for `yours`, else an approach's or a wrong idea's Python.
    public string Code { get; set; }
    /// The language `Code` is written in. A question's own solutions are recorded in Python; the learner's code in theirs.
    public CodeLanguage Language { get; set; }
    /// `yours`, or the id of an approach or a wrong idea.
    public string Solution { get; set; }
    /// A test's id, or `given` for values the learner said.
    public string Test { get; set; }
    /// One value for each parameter, as the tests store them.
    public List<JSONValue> Args { get; set; }
    /// Keep a trace that ends at an error instead of refusing it (the learner's run, formats/figure.json steps.stops).
    public bool Stops { get; set; }

    public RunRecordRequest(string code, string solution, string test, List<JSONValue> args, bool stops, CodeLanguage language = CodeLanguage.Python)
    {
        Code = code; Language = language; Solution = solution; Test = test; Args = args; Stops = stops;
    }

    public bool Equals(RunRecordRequest? other) =>
        other is not null && Code == other.Code && Language == other.Language && Solution == other.Solution && Test == other.Test
        && Args.SequenceEqual(other.Args) && Stops == other.Stops;

    public override int GetHashCode() => HashCode.Combine(Code, Language, Solution, Test, Stops);
}

/// What one request gave.
public abstract record RunRecordOutcome
{
    /// The trace, and the answer as the harness encoded it; no answer when the run stopped at an error.
    public sealed record Recorded(JSONValue Trace, JSONValue? Actual) : RunRecordOutcome;
    /// No trace. `Code` is a key of formats/sheet.json `yours.reasons` (the recorder's own codes, or `ranOut` when the process
    /// ended before it answered); `Why` is the recorder's words, for logs only.
    public sealed record Refused(string Code, string Why) : RunRecordOutcome;
}

/// Records runs for the board, beside the code runner. The app's recorder runs the harness's recorder.py with the Python 3 the
/// runner found, under the runner's sandbox.
public interface IRunRecorder
{
    /// Whether this machine has a Python 3 the recorder can run: the question's own solutions are recorded in Python, so a session
    /// records only when this is true.
    Task<bool> CanRecord();
    /// Whether this machine can record code in `language`, the learner's own code in it among them.
    async Task<bool> CanRecord(CodeLanguage language) => language == CodeLanguage.Python && await CanRecord();
    /// Records every request, in order, with the dossier's signature: one process for the requests of each language. Never throws:
    /// a failure is a refusal, one outcome for each request.
    Task<List<RunRecordOutcome>> Record(List<RunRecordRequest> requests, ProblemDossier dossier);
    /// Whether the question's compare mode accepts `actual` for `expected` on these arguments, as the runner judges a test
    /// (`formats/cues.json` reading.record; the given answer of `formats/figure.json` engine.try). The default compares the two as
    /// JSON values alone; the app's recorder uses the runner's comparator, custom checkers included.
    Task<bool> Accepts(JSONValue actual, JSONValue expected, List<JSONValue> args, ProblemDossier dossier) => Task.FromResult(actual == expected);
}
