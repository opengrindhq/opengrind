using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// Interview phases, in order. The engine owns transitions; the talker and thinker may only request them.
/// Compared by declaration order, as Swift's `Comparable` does.
[JsonConverter(typeof(RawEnum<Phase>))]
public enum Phase { NotStarted, Intro, Clarify, Approach, Coding, Testing, FollowUps, WrapUp, Ended }

public static class PhaseExtensions
{
    private static readonly Phase[] plannable = [Phase.Intro, Phase.Clarify, Phase.Approach, Phase.Coding, Phase.Testing, Phase.FollowUps, Phase.WrapUp];

    extension(Phase)
    {
        /// The phases a time plan covers, in order.
        public static Phase[] Plannable => plannable;
    }

    extension(Phase phase)
    {
        /// The phase's name in this kind of session. A system design interview runs through the same seven steps with its own
        /// names.
        public string Name(SessionFormat format, DesignRound round = DesignRound.Hld)
        {
            // Help on a card or a story has no stages to walk: it helps until they stop.
            if (format.IsTalk) return phase == Phase.WrapUp || phase == Phase.Ended ? phase.DisplayName : "Help";
            if (format == SessionFormat.SystemDesign && round.PhaseName(phase) is { } named) return named;
            if (format == SessionFormat.Build)
            {
                // A Build round: the same seven steps, with the work named as a low-level design names it.
                return phase switch
                {
                    Phase.Clarify => "Requirements",
                    Phase.Approach => "Class design",
                    Phase.Coding => "Build",
                    Phase.Testing => "Test",
                    Phase.FollowUps => "Twists",
                    _ => phase.DisplayName,
                };
            }
            if (format == SessionFormat.Codebase)
            {
                // A Codebase Interview: shown around, then the work across the question's phases, then the close.
                return phase switch
                {
                    Phase.Clarify or Phase.Approach => "Orientation",
                    Phase.Coding => "Work",
                    Phase.Testing => "Questions",
                    Phase.FollowUps => "Close",
                    _ => phase.DisplayName,
                };
            }
            if (format != SessionFormat.SystemDesign) return phase.DisplayName;
            return phase switch
            {
                Phase.Intro => "Intro",
                Phase.Clarify => "Requirements",
                Phase.Approach => "Estimation and API",
                Phase.Coding => "High-level design",
                Phase.Testing => "Deep dive",
                Phase.FollowUps => "Trade-offs",
                Phase.WrapUp => "Wrap-up",
                _ => phase.DisplayName,
            };
        }

        public Phase Next
        {
            get
            {
                var all = Enum.GetValues<Phase>();
                var i = Array.IndexOf(all, phase);
                return i + 1 < all.Length ? all[i + 1] : Phase.Ended;
            }
        }

        public string DisplayName => phase switch
        {
            Phase.NotStarted => "Not started",
            Phase.Intro => "Intro",
            Phase.Clarify => "Clarifying",
            Phase.Approach => "Approach",
            Phase.Coding => "Coding",
            Phase.Testing => "Testing",
            Phase.FollowUps => "Follow-ups",
            Phase.WrapUp => "Wrap-up",
            Phase.Ended => "Ended",
            _ => throw new ArgumentOutOfRangeException(nameof(phase)),
        };
    }
}

[JsonConverter(typeof(RawEnum<CodeLanguage>))]
public enum CodeLanguage
{
    Python,
    Cpp,
    Java,
    [JsonStringEnumMemberName("javascript")] JavaScript,
    /// SQLite, for the SQL questions: built into the app, never installed, and only ever offered for a question
    /// that has a `sql` task. A query is not a program, so it is left out of `programming`.
    Sql,
}

public static class CodeLanguageExtensions
{
    extension(CodeLanguage)
    {
        /// The languages a DSA solution can be written in: what Settings and Setup offer as a default.
        public static CodeLanguage[] Programming => Enum.GetValues<CodeLanguage>().Where(l => l != CodeLanguage.Sql).ToArray();
    }

    extension(CodeLanguage language)
    {
        public string Id => RawEnum.Of(language);

        public string DisplayName => language switch
        {
            CodeLanguage.Python => "Python 3",
            CodeLanguage.Cpp => "C++17",
            CodeLanguage.Java => "Java",
            CodeLanguage.JavaScript => "JavaScript",
            CodeLanguage.Sql => "SQL (SQLite)",
            _ => throw new ArgumentOutOfRangeException(nameof(language)),
        };
    }
}

/// How the candidate talks to the interviewer.
[JsonConverter(typeof(RawEnum<IOMode>))]
public enum IOMode
{
    /// Microphone in, speech out. The real thing.
    Voice,
    /// Typed in, speech out. Useful without a quiet room.
    TextInVoiceOut,
    /// Typed in, text out. Tests and debugging.
    Text,
    /// Microphone in, text out: the person talks and reads the replies. Only the help start sheet offers it.
    VoiceInTextOut,
}

public static class IOModeExtensions
{
    private static readonly IOMode[] offered = [IOMode.Voice, IOMode.TextInVoiceOut, IOMode.Text];

    extension(IOMode)
    {
        /// The modes Learn's and Interview's pickers offer. Talk and read is help's alone for now.
        public static IOMode[] Offered => offered;
    }

    extension(IOMode mode)
    {
        /// The person speaks: the microphone and the speech recogniser are in the session.
        public bool HearsSpeech => mode == IOMode.Voice || mode == IOMode.VoiceInTextOut;
        /// The replies are spoken aloud: a voice is in the session.
        public bool SpeaksAloud => mode == IOMode.Voice || mode == IOMode.TextInVoiceOut;
        /// The mode a setup that doesn't offer this one opens with in its place: the person talks, so voice in.
        public IOMode OfferedOrNearest => mode == IOMode.VoiceInTextOut ? IOMode.Voice : mode;
    }
}

[JsonConverter(typeof(RawEnum<Strictness>))]
public enum Strictness
{
    /// More hints, more patience. For practice on a new topic.
    Supportive,
    /// A typical big-tech interviewer.
    Standard,
    /// Fewer hints, pushes on complexity and edge cases.
    Demanding,
}

/// What a session with the AI is for: an interview, or learning the problem with a mentor. Help is Learn joined
/// partway through a practice attempt, from a `HelpSeed`. An unknown value (a later build's purpose) reads as an interview.
[JsonConverter(typeof(SessionPurposeCoding))]
public enum SessionPurpose { Interview, Learn, Help }

/// `SessionPurpose`'s hand-written decoding: an unknown value is an interview.
public sealed class SessionPurposeCoding : JsonConverter<SessionPurpose>
{
    public override SessionPurpose Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String) throw new JsonException("SessionPurpose: expected a string");
        return RawEnum.Parse<SessionPurpose>(reader.GetString()) ?? SessionPurpose.Interview;
    }

    public override void Write(Utf8JsonWriter writer, SessionPurpose value, JsonSerializerOptions options) =>
        writer.WriteStringValue(RawEnum.Of(value));
}

/// How Learn's teacher runs a lesson. A walkthrough: the teacher explains the solution step by step at the board and
/// the learner interrupts with doubts. Socratic: the teacher asks and the learner works each step out.
/// An unknown value (a later build's style) reads as Socratic, the style every older session had.
[JsonConverter(typeof(TeachingStyleCoding))]
public enum TeachingStyle { Walkthrough, Socratic }

/// `TeachingStyle`'s hand-written decoding: an unknown value is Socratic.
public sealed class TeachingStyleCoding : JsonConverter<TeachingStyle>
{
    public override TeachingStyle Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String) throw new JsonException("TeachingStyle: expected a string");
        return RawEnum.Parse<TeachingStyle>(reader.GetString()) ?? TeachingStyle.Socratic;
    }

    public override void Write(Utf8JsonWriter writer, TeachingStyle value, JsonSerializerOptions options) =>
        writer.WriteStringValue(RawEnum.Of(value));
}

/// A problem the learner has worked on before, from History, so the teacher can connect the new one to it.
public sealed record PriorProblem
{
    [JsonRequired] public string Title { get; set; }
    [JsonRequired] public List<string> Topics { get; set; }
    /// How they met it, in the order Learn, Practice, Interview: "learned", "practiced", "interviewed".
    [JsonRequired] public List<string> How { get; set; }

    public PriorProblem(string title, List<string> topics, List<string> how)
    {
        Title = title; Topics = topics; How = how;
    }
}

public sealed record InterviewConfig
{
    [JsonRequired] public ProblemDossier Dossier { get; set; }
    [JsonRequired] public CodeLanguage Language { get; set; }
    [JsonRequired] public double DurationMinutes { get; set; }
    [JsonRequired] public string InterviewerName { get; set; }
    public string? CandidateName { get; set; }
    [JsonRequired] public IOMode Mode { get; set; }
    [JsonRequired] public Strictness Strictness { get; set; }
    /// The user's own words (Settings → Voice): sent to the recogniser ahead of the problem's vocabulary. Older inputs lack it.
    public List<string> SpeechDictionary { get; set; }
    /// What the interviewer may draw on the whiteboard. Null: what the strictness gives (`DrawingPolicy`).
    public BoardDrawingPolicy? BoardDrawing { get; set; }
    /// An interview, or Learn. Learn keeps `DurationMinutes` only as a nominal length.
    public SessionPurpose Purpose { get; set; }
    /// Problems from History, for Learn's teacher to connect this one to; empty in an interview.
    public List<PriorProblem> PriorProblems { get; set; }
    /// The question's board data, when the page has it. Encoded only when set.
    public BoardData? Board { get; set; }
    /// True when the host found a Python 3 the run recorder can use. Encoded only when set.
    public bool? RecordsRuns { get; set; }
    /// Help: the attempt the teacher joins. Set when and only when `Purpose` is help; encoded only when set.
    public HelpSeed? Help { get; set; }
    /// Learn's style. Null reads as Socratic, which every session before the walkthrough had; encoded only when set.
    public TeachingStyle? TeachingStyle { get; set; }

    /// The one switch (R14): a session reads cues and uses the board engine when and only when it has board data.
    [JsonIgnore] public bool UsesCues => Board is not null;

    public InterviewConfig(
        ProblemDossier dossier, CodeLanguage language = CodeLanguage.Python, double durationMinutes = 45,
        string interviewerName = "Sam", string? candidateName = null, IOMode mode = IOMode.Voice,
        Strictness strictness = Strictness.Standard, List<string>? speechDictionary = null, BoardDrawingPolicy? boardDrawing = null,
        SessionPurpose purpose = SessionPurpose.Interview, List<PriorProblem>? priorProblems = null, BoardData? board = null)
    {
        Dossier = dossier; Language = language; DurationMinutes = durationMinutes;
        InterviewerName = interviewerName; CandidateName = candidateName; Mode = mode;
        Strictness = strictness; SpeechDictionary = speechDictionary ?? []; BoardDrawing = boardDrawing;
        Purpose = purpose; PriorProblems = priorProblems ?? []; Board = board;
    }

    [JsonIgnore] public TimePlan TimePlan => Dossier.TimePlan.Scaled(DurationMinutes);

    /// What the interviewer may draw: `BoardDrawing` if set, else teaching in Learn and by strictness in an interview.
    [JsonIgnore]
    public BoardDrawingPolicy DrawingPolicy
    {
        get
        {
            // A system design interviewer doesn't draw: the board is the candidate's work.
            if (BoardDrawing is { } set) return set;
            // A card or a story is talk only: nothing is drawn.
            if (Dossier.IsTalk) return BoardDrawingPolicy.Off;
            // On the new board every interviewer may show something small.
            if (Board is not null && !IsLearning) return Dossier.Sql is not null ? BoardDrawingPolicy.SqlInputsWhenHelpful : BoardDrawingPolicy.InputsWhenHelpful;
            if (Dossier.Sql is not null) return IsLearning ? BoardDrawingPolicy.SqlTeaching : BoardDrawingPolicy.OfSql(Strictness);
            // A Build round's mentor draws classes and calls, as a system design mentor draws parts; its interviewer doesn't draw.
            if (Dossier.IsBuildRound) return IsLearning ? BoardDrawingPolicy.DesignTeaching : BoardDrawingPolicy.Off;
            return IsLearning
                ? (Dossier.IsDesign ? BoardDrawingPolicy.DesignTeaching : BoardDrawingPolicy.Teaching)
                : Dossier.IsDesign ? BoardDrawingPolicy.Off : BoardDrawingPolicy.Of(Strictness);
        }
    }

    /// Learn's teacher speaks: a lesson, or help, which is a lesson joined partway.
    [JsonIgnore] public bool IsLearning => Purpose == SessionPurpose.Learn || Purpose == SessionPurpose.Help;

    /// Help: a lesson joined mid-attempt that holds the solution and the technique back until the solution is shown.
    [JsonIgnore] public bool IsHelp => Purpose == SessionPurpose.Help;

    /// A walkthrough lesson: the teacher runs the lesson alone, and the learner interrupts with doubts. Never help,
    /// which stays Socratic.
    [JsonIgnore] public bool TeachesAlone => Purpose == SessionPurpose.Learn && TeachingStyle == OpenGrind.Core.TeachingStyle.Walkthrough;
}

[JsonConverter(typeof(RawEnum<Speaker>))]
public enum Speaker
{
    Interviewer,
    Candidate,
    /// Non-speech events the models should see: "[candidate ran the tests: 5/7 passed]".
    Event,
}

public sealed record TranscriptEntry
{
    [JsonRequired, JsonConverter(typeof(SwiftUUID))] public Guid Id { get; set; }
    [JsonRequired] public Speaker Speaker { get; set; }
    /// For the interviewer: what was actually heard (truncated on barge-in).
    [JsonRequired] public string Text { get; set; } = "";
    /// For the interviewer: what the talker planned to say, if it was cut off.
    public string? PlannedText { get; set; }
    /// Seconds since the interview started.
    [JsonRequired] public double Start { get; set; }
    public double? End { get; set; }
    [JsonRequired] public bool Interrupted { get; set; }

    public TranscriptEntry(
        Speaker speaker, string text, double start, Guid? id = null, string? plannedText = null, double? end = null,
        bool interrupted = false)
    {
        Id = id ?? Guid.NewGuid(); Speaker = speaker; Text = text; PlannedText = plannedText;
        Start = start; End = end; Interrupted = interrupted;
    }

    [JsonConstructor] internal TranscriptEntry() { }
}

/// Result of running candidate code against tests.
public sealed partial record RunResult
{
    [JsonConverter(typeof(RawEnum<StatusType>))]
    public enum StatusType { Passed, Failed, CompileError, RuntimeError, Timeout, MemoryLimit, Unavailable, InternalError }

    /// Why a `compileError` came before any compiler or query engine saw the code. Null when the language itself rejected it,
    /// and in every file from before this was recorded.
    [JsonConverter(typeof(RawEnum<Rejection>))]
    public enum Rejection
    {
        /// The project broke a rule of the app's (too many files, two names that differ by case).
        Project,
        /// There was nothing to run.
        Empty,
    }

    [JsonRequired] public StatusType Status { get; set; }
    [JsonRequired] public CodeLanguage Language { get; set; }
    [JsonRequired] public List<CaseResult> Cases { get; set; }
    /// Compiler output or a top-level error message.
    public string? Message { get; set; }
    [JsonRequired] public double WallTimeMs { get; set; }
    public Rejection? Rejected { get; set; }

    public RunResult(StatusType status, CodeLanguage language, List<CaseResult> cases, double wallTimeMs, string? message = null,
                     Rejection? rejected = null)
    {
        Status = status; Language = language; Cases = cases; Message = message; WallTimeMs = wallTimeMs; Rejected = rejected;
    }

    [JsonIgnore] public int PassedCount => Cases.Count(c => c.Passed);

    /// The tests the runner skipped: after a timeout or a crash, or all of them when the run never reached the tests.
    [JsonIgnore] public int NotRunCount => Cases.Count(c => c.Status == CaseResult.OutcomeType.NotRun);

    /// The cases of a run that reached the tests; none for one that did not (`StatusType.RanTests`).
    [JsonIgnore] public List<CaseResult> TestedCases => Status.RanTests ? Cases : [];

    /// One result per test, in the tests' order: a test the runner returned nothing for is `notRun`.
    public RunResult Covering(List<TestCase> tests)
    {
        var returned = new Dictionary<string, CaseResult>();
        foreach (var c in Cases) returned.TryAdd(c.TestID, c);
        return this with { Cases = tests.Select(t => returned.TryGetValue(t.Id, out var c) ? c : new CaseResult(notRun: t)).ToList() };
    }

    /// One line the models can read: "5/7 tests passed; failing: edge-empty (expected [] got null)".
    [JsonIgnore]
    public string Summary
    {
        get
        {
            switch (Status)
            {
                case StatusType.CompileError: return Characters.Prefix($"{new RunWording(this).Headline}: {Message ?? ""}", 400);
                case StatusType.Timeout: return $"Timed out after {(int)WallTimeMs} ms ({PassedCount}/{Cases.Count} passed before that)";
                case StatusType.Unavailable: return $"Runner unavailable: {Message ?? ""}";
                case StatusType.InternalError: return $"Runner error: {Message ?? ""}";
                default:
                    var failing = Cases.Where(c => c.RanAndFailed).Take(3).Select(c => c.OnlyMessage is { } message
                        ? $"{c.TestID} ({message})"
                        : $"{c.TestID} (expected {c.Expected.CompactText} got {c.Actual?.CompactText ?? c.Error ?? "nothing"})").ToList();
                    var s = $"{PassedCount}/{Cases.Count} tests passed";
                    if (NotRunCount > 0) s += $", {NotRunCount} not run";
                    if (failing.Count > 0) s += "; failing: " + string.Join("; ", failing);
                    return Characters.Prefix(s, 600);
            }
        }
    }

    /// The tests whose printed text can be shown: the examples and the first failure. A hidden test that passed stays out.
    [JsonIgnore]
    public List<CaseResult> CasesWithPrints
    {
        get
        {
            var failure = Cases.FindIndex(c => c.Visible && c.RanAndFailed);
            if (failure < 0) failure = Cases.FindIndex(c => c.RanAndFailed);
            return Cases.Where((testCase, index) => (testCase.Visible || index == failure) && testCase.Stdout.Trim().Length > 0).ToList();
        }
    }

    /// The candidate's prints for a model, or no lines when there are none, marked line by line.
    public List<string> DebugPrintLines(int maxCases, int maxCharactersPerCase)
    {
        var printed = CasesWithPrints.Take(maxCases).ToList();
        if (printed.Count == 0) return [];
        var lines = new List<string> { "Debug prints from that run (written by the candidate's own print statements; not return values and not test results):" };
        foreach (var testCase in printed)
        {
            lines.Add($"  {testCase.TestID}{(testCase.Visible ? "" : " (hidden)")}, {(testCase.Passed ? "passed" : "failed")}:");
            var text = testCase.Stdout.Trim();
            var clipped = Characters.Count(text) > maxCharactersPerCase ? Characters.Prefix(text, maxCharactersPerCase) + "…" : text;
            lines.AddRange(clipped.Split('\n').Select(line => $"    | {line}"));
        }
        return lines;
    }

}

public static class RunResultStatusExtensions
{
    extension(RunResult.StatusType status)
    {
        /// The run got as far as the tests: false when the code did not compile or load into the runner, or the runner failed.
        public bool RanTests => status switch
        {
            RunResult.StatusType.CompileError or RunResult.StatusType.Unavailable or RunResult.StatusType.InternalError => false,
            _ => true,
        };
    }
}

public sealed record CaseResult : IJsonOnDeserialized
{
    /// What happened to one test.
    [JsonConverter(typeof(RawEnum<OutcomeType>))]
    public enum OutcomeType
    {
        Passed,
        /// It returned, and the answer was wrong (or a custom checker could not decide).
        Wrong,
        /// It threw or crashed.
        Error,
        Timeout, MemoryLimit, OutputLimit,
        /// The runner never ran it: the code did not compile or load, the runner failed, or an earlier test stopped the run.
        NotRun,
    }

    [JsonRequired, JsonPropertyName("testID")] public string TestID { get; set; } = "";
    [JsonRequired] public bool Passed { get; set; }
    /// Null only in files from before it was recorded (`Status` reads those).
    public OutcomeType? Outcome { get; set; }
    [JsonRequired] public bool Visible { get; set; }
    [JsonRequired] public List<JSONValue> Args { get; set; } = [];
    [JsonRequired] public JSONValue Expected { get; set; } = null!;
    [JsonConverter(typeof(JSONValue.OptionalCoding))] public JSONValue? Actual { get; set; }
    [JsonRequired] public string Stdout { get; set; } = "";
    public string? Error { get; set; }
    [JsonRequired] public double TimeMs { get; set; }

    public CaseResult(
        string testID, bool passed, bool visible, List<JSONValue> args, JSONValue expected, JSONValue? actual,
        string stdout = "", string? error = null, double timeMs = 0, OutcomeType? outcome = null)
    {
        TestID = testID; Passed = passed; Visible = visible; Args = args;
        Expected = expected; Actual = actual; Stdout = stdout; Error = error; TimeMs = timeMs;
        Outcome = outcome;
    }

    /// An app task's failed test (`CodebaseAppRun.Result`): no inputs and no expected value, only the framework's assertion
    /// message, which is then the whole story. Null for every other test, a crash on a test that expects null included.
    [JsonIgnore] public string? OnlyMessage => Args.Count == 0 && Expected is JSONValue.Null && Actual is null && Outcome == OutcomeType.Wrong ? Error : null;

    /// A test the runner never ran.
    public CaseResult(TestCase notRun, string? error = null)
        : this(notRun.Id, passed: false, visible: notRun.Visible, args: notRun.Args, expected: notRun.Expected, actual: null,
               error: error, outcome: OutcomeType.NotRun) { }

    [JsonConstructor] internal CaseResult() { }

    /// The outcome, or for a file from before outcomes, what `Passed` says.
    [JsonIgnore] public OutcomeType Status => Outcome ?? (Passed ? OutcomeType.Passed : OutcomeType.Wrong);

    /// It ran and did not pass: a failure worth naming, unlike a test that never ran.
    [JsonIgnore] public bool RanAndFailed => Status != OutcomeType.Passed && Status != OutcomeType.NotRun;

    /// The runner wrote this before outcomes were recorded, in front of the error of every test it skipped.
    internal const string OldNotRunMarker = "Not run";

    void IJsonOnDeserialized.OnDeserialized()
    {
        if (Outcome is null && !Passed && Error?.StartsWith(OldNotRunMarker, StringComparison.Ordinal) == true) Outcome = OutcomeType.NotRun;
    }
}
