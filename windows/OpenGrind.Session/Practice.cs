using System.Text.Json;
using System.Text.Json.Serialization;
using OpenGrind.Core;
using OpenGrind.Data;

namespace OpenGrind.Session;

/// What a saved session was: learning the problem with a mentor, practice with no AI at all (the statement, the editor and the tests),
/// or an interview with the AI interviewer. Saved in `config.json`; a file from before practice existed reads as an interview.
///
/// The order the app shows them in is `AllCases`, not the order they are declared in.
[JsonConverter(typeof(SessionKindCoding))]
public enum SessionKind
{
    Learn, Practice, Interview,
    /// The teacher joined a practice attempt when asked. Not a room anyone chooses, so not in `AllCases`.
    Help,
}

public static class SessionKindExtensions
{
    extension(SessionKind)
    {
        /// The rooms a question can be opened in, in the order every list of them shows: Practice, Learn, Interview, as the question
        /// page's tiles have them. Help is joined from a practice.
        public static List<SessionKind> AllCases => [SessionKind.Practice, SessionKind.Learn, SessionKind.Interview];
    }

    extension(SessionKind kind)
    {
        public string Id => RawEnum.Of(kind);

        /// The kinds that run the AI (`InterviewSession`); practice runs none.
        public SessionPurpose? Purpose => kind switch
        {
            SessionKind.Learn => SessionPurpose.Learn,
            SessionKind.Interview => SessionPurpose.Interview,
            SessionKind.Help => SessionPurpose.Help,
            _ => null,
        };

        /// Learn's teacher speaks: a lesson, or help, which is a lesson joined partway. The one test for which model a
        /// session's readiness is checked against, which plan estimate it shows and how it counts.
        public bool SpeaksWithTeacher => kind is SessionKind.Learn or SessionKind.Help;
    }
}

/// `SessionKind`'s hand-written decoding: an unknown value (a later build's kind) reads as an interview instead of making the whole
/// file unreadable: the settings file carries the last choice, and one value this build doesn't know would otherwise set every
/// setting aside.
public sealed class SessionKindCoding : JsonConverter<SessionKind>
{
    public override SessionKind Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String) throw new JsonException("SessionKind: expected a string");
        return RawEnum.Parse<SessionKind>(reader.GetString()) ?? SessionKind.Interview;
    }

    public override void Write(Utf8JsonWriter writer, SessionKind value, JsonSerializerOptions options) => writer.WriteStringValue(RawEnum.Of(value));
}

/// One test run in a practice attempt, as counts: examples (the statement's visible tests) and hidden tests apart, the way the room's
/// results strip shows them. Not the `RunResult`: a hidden test can carry 20,000 integers, and the attempt only needs to say how it went.
public sealed record PracticeRunTally
{
    [JsonRequired] public RunResult.StatusType Status { get; set; }
    [JsonRequired] public int ExamplesPassed { get; set; }
    [JsonRequired] public int ExamplesTotal { get; set; }
    [JsonRequired] public int HiddenPassed { get; set; }
    [JsonRequired] public int HiddenTotal { get; set; }
    /// Seconds into the attempt.
    [JsonRequired] public double At { get; set; }

    public PracticeRunTally(RunResult result, double at)
    {
        Status = result.Status;
        var examples = result.TestedCases.Where(c => c.Visible).ToList();
        var hidden = result.TestedCases.Where(c => !c.Visible).ToList();
        ExamplesPassed = examples.Count(c => c.Passed);
        ExamplesTotal = examples.Count;
        HiddenPassed = hidden.Count(c => c.Passed);
        HiddenTotal = hidden.Count;
        At = at;
    }

    [JsonConstructor] internal PracticeRunTally() { }

    [JsonIgnore] public int Passed => ExamplesPassed + HiddenPassed;
    [JsonIgnore] public int Total => ExamplesTotal + HiddenTotal;
    [JsonIgnore] public bool PassedEveryTest => Status == RunResult.StatusType.Passed && Total > 0 && Passed == Total;
}

/// A hint the candidate asked to see, and when.
public sealed record PracticeHint
{
    /// The dossier's level (1 = gentlest).
    [JsonRequired] public int Level { get; set; }
    [JsonRequired] public string Text { get; set; } = "";
    /// Seconds into the attempt.
    [JsonRequired] public double At { get; set; }

    public PracticeHint(int level, string text, double at)
    {
        Level = level; Text = text; At = at;
    }

    [JsonConstructor] internal PracticeHint() { }
}

/// `practice.json`: how a practice attempt went. Written with the attempt's directory when it is finished (Finish, leaving the room, or
/// quitting), so there is no "interrupted" practice: an attempt the app couldn't save (a crash) leaves nothing.
public sealed partial record PracticeOutcome
{
    [JsonRequired, JsonConverter(typeof(Iso8601Date))] public DateTimeOffset EndedAt { get; set; }
    /// The timer's reading when it was used, else how long the room was open. Seconds.
    [JsonRequired] public double TimeTaken { get; set; }
    /// Whether the timer was ever started; `TimeTaken` is then the timer's reading.
    [JsonRequired] public bool TimerUsed { get; set; }
    /// The target the timer showed, in minutes (`PracticeTarget`).
    [JsonRequired] public double TargetMinutes { get; set; }
    /// The last Run. Every test since 31 Oct 2026 (`RunEveryTest`); the examples only before.
    public PracticeRunTally? LastRun { get; set; }
    /// The last Submit (every test), in attempts from before Run and Submit were merged; null since.
    public PracticeRunTally? LastSubmit { get; set; }
    [JsonRequired] public int Runs { get; set; }
    /// Always 0 since Run and Submit were merged; kept so older attempts read as they were.
    [JsonRequired] public int Submits { get; set; }
    /// True when Run ran every test (attempts since 31 Oct 2026); null in older files, whose Run checked the examples only.
    public bool? RunEveryTest { get; set; }
    /// The code on screen at the end.
    [JsonRequired] public string FinalCode { get; set; } = "";
    /// In the order they were shown.
    [JsonRequired] public List<PracticeHint> HintsRevealed { get; set; } = [];
    /// "Show solution" was confirmed.
    [JsonRequired] public bool SolutionShown { get; set; }
    /// Seconds into the attempt.
    public double? SolutionShownAt { get; set; }
    /// The help sessions joined during the attempt, their directory ids, oldest first; null when there were none.
    public List<string>? HelpSessions { get; set; }
    /// The interview this attempt continued without its interviewer (its directory id), if it began as one.
    public string? ContinuedFrom { get; set; }
    /// The editor's language at the end, when it was switched during the attempt (`SessionRecord.Language` is the one it started in);
    /// null when it never changed.
    public CodeLanguage? FinalLanguage { get; set; }
    /// Each switch of the editor's language, seconds into the attempt; null when there were none.
    public List<LanguageSwitch>? LanguageSwitches { get; set; }
    /// A Build attempt's format, the stages it passed and skipped, and whether its live change opened. Null otherwise.
    public BuildFormat? BuildFormat { get; set; }
    public List<string>? StagesPassed { get; set; }
    public List<string>? SkippedStages { get; set; }
    public bool? LiveChangeOpened { get; set; }
    /// A Codebase attempt's format and the phases it passed; its work log is `worklog.jsonl` beside. Null otherwise.
    public CodebaseFormat? CodebaseFormat { get; set; }
    public List<string>? PhasesPassed { get; set; }
    /// A Codebase Interview: kept as a Codebase attempt, with the interviewer's lines in its work log and its report in
    /// `codebase-report.json`. Null for a practice.
    public bool? CodebaseInterview { get; set; }
    /// Every run of the attempt as counts, oldest first, for the attempt page's timeline. Null in attempts saved before
    /// it was kept, and in a Codebase attempt, whose work log has its runs.
    public List<PracticeRunTally>? RunLog { get; set; }

    public PracticeOutcome(
        DateTimeOffset endedAt, double timeTaken, bool timerUsed, double targetMinutes, PracticeRunTally? lastRun,
        PracticeRunTally? lastSubmit, int runs, int submits, string finalCode, List<PracticeHint> hintsRevealed,
        bool solutionShown, double? solutionShownAt, string? continuedFrom)
    {
        EndedAt = endedAt; TimeTaken = timeTaken; TimerUsed = timerUsed; TargetMinutes = targetMinutes;
        LastRun = lastRun; LastSubmit = lastSubmit; Runs = runs; Submits = submits;
        FinalCode = finalCode; HintsRevealed = hintsRevealed; SolutionShown = solutionShown;
        SolutionShownAt = solutionShownAt; ContinuedFrom = continuedFrom;
        RunEveryTest = true;
    }

    [JsonConstructor] internal PracticeOutcome() { }

    /// The run that says whether the attempt solved it, hidden tests included: an older attempt's last Submit, else a last Run that ran
    /// every test. Null when only the examples were ever run, or nothing was.
    [JsonIgnore] public PracticeRunTally? FinalTally => LastSubmit ?? (RunEveryTest == true ? LastRun : null);

    /// Help joined the attempt at least once.
    [JsonIgnore] public bool HadHelp => (HelpSessions ?? []).Count > 0;

    /// An older attempt's last Run when it is all there is: the examples only.
    [JsonIgnore] public PracticeRunTally? ExamplesOnlyTally => FinalTally is null && RunEveryTest != true ? LastRun : null;
}

/// The practice timer's target for a problem.
public static class PracticeTarget
{
    /// The solving phases of the dossier's time plan (approach, coding, testing), which is written for a 45-minute interview: practice
    /// has no intro, clarifying talk, follow-ups or wrap-up, but still has to find the approach, write it and test it. Rounded to a whole
    /// minute and kept within 10–60. A plan with no time in it falls back to the difficulty.
    public static double Minutes(ProblemDossier dossier)
    {
        var plan = dossier.TimePlan;
        var solving = plan.Approach + plan.Coding + plan.Testing;
        if (!(plan.Total > 0) || !(solving > 0)) return ByDifficulty(dossier.Difficulty);
        var scaled = solving * 45 / plan.Total;
        return Math.Min(60, Math.Max(10, Math.Round(scaled, MidpointRounding.AwayFromZero)));
    }

    public static double ByDifficulty(Difficulty difficulty) => difficulty switch
    {
        Difficulty.Easy => 20,
        Difficulty.Medium => 30,
        _ => 40,
    };
}

public sealed partial record SessionDirectory
{
    /// `practice.json`, in a practice session's directory.
    public string PracticeURL => Path.Combine(Url, "practice.json");

    public void WritePractice(PracticeOutcome outcome) => SessionJSON.Write(outcome, PracticeURL, SessionJson.Default.PracticeOutcome);

    /// `project/`, in a Build attempt's directory: every file as it was at Finish.
    public string ProjectDirectory => Path.Combine(Url, "project");
    /// `start/`, beside it: every file as the room opened with it, which "What you changed" compares with. Absent in
    /// attempts saved before it was kept.
    public string StartDirectory => Path.Combine(Url, "start");

    /// Writes the project under `project/`. The path rules are applied again: a project may have come from a file on disk.
    public void WriteProject(BuildProject project) => Write(project, ProjectDirectory);

    /// Writes the project the room opened with under `start/`.
    public void WriteStart(BuildProject project) => Write(project, StartDirectory);

    private static void Write(BuildProject project, string directory)
    {
        if (project.Problem() is { } problem) throw new BuildDraftError.BadProject(problem);
        foreach (var (path, text) in project.Files)
        {
            var file = Path.Combine(directory, path);
            System.IO.Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            AtomicFile.Write(file, System.Text.Encoding.UTF8.GetBytes(text));
        }
    }

    /// The files under `project/`, by their paths in it; null when there is no such folder.
    public Dictionary<string, string>? ReadProjectFiles() => Files(ProjectDirectory);

    /// The files under `start/`; null in an attempt saved before the start was kept.
    public Dictionary<string, string>? ReadStartFiles() => Files(StartDirectory);

    internal static Dictionary<string, string>? Files(string directory)
    {
        if (!System.IO.Directory.Exists(directory)) return null;
        var output = new Dictionary<string, string>();
        void Walk(string folder, string prefix)
        {
            foreach (var entry in System.IO.Directory.GetFileSystemEntries(folder))
            {
                var name = Path.GetFileName(entry);
                if (name.StartsWith('.')) continue;
                if (System.IO.Directory.Exists(entry))
                {
                    Walk(entry, prefix + name + "/");
                    continue;
                }
                try { output[prefix + name] = System.IO.File.ReadAllText(entry); }
                catch { }
            }
        }
        Walk(directory, "");
        return output;
    }

    internal PracticeOutcome? ReadPractice()
    {
        try { return SessionJSON.Read<PracticeOutcome>(PracticeURL); }
        catch { return null; }
    }
}

public sealed partial record SessionRecord
{
    /// The record of a practice attempt. The interview-only fields get neutral values (text, standard, no interviewer) because
    /// `SessionRecord` is shared with every History reader; read `Kind` before them. `DurationMinutes` is the timer's target.
    public static SessionRecord Practice(
        DateTimeOffset startedAt, ProblemDossier problem, bool isRandom, CodeLanguage language,
        double targetMinutes, string? candidateName, OpenGrindSettings settings, Guid? sessionID = null) =>
        new(sessionID ?? Guid.NewGuid(), startedAt, new SessionProblem(problem), isRandom, language, targetMinutes, Strictness.Standard,
            IOMode.Text, "", candidateName, settings, null)
        {
            Kind = SessionKind.Practice,
        };
}

public sealed partial record SessionHistoryEntry
{
    /// What the session was, for every place that sorts sessions by kind: a Codebase Interview is kept as a Codebase attempt
    /// but was an interview, so it counts as one.
    public SessionKind Kind => Practice?.CodebaseInterview == true ? SessionKind.Interview : Record.Kind;
    public bool IsPractice => Record.Kind == SessionKind.Practice;
    public bool IsLearn => Record.Kind == SessionKind.Learn;
    /// A help session: saved like a lesson, with no summary.
    public bool IsHelp => Record.Kind == SessionKind.Help;
    /// Whether History lists it as a row: a help session has none, its practice's row and page show it.
    public bool HasOwnRow => !IsHelp;
    /// A practice attempt that had help joined at least once.
    public bool HadHelp => Practice?.HadHelp == true;
    /// The button that opens this entry: a lesson (or help) has no report.
    public string OpenLabel => Kept is not null ? "Resume practice" : IsPractice ? "Open attempt" : Record.Kind.SpeaksWithTeacher ? "Open summary" : "Open report";
    /// What the setup's footer calls this entry: a lesson isn't an attempt.
    public string LastLabel => Record.Kind.SpeaksWithTeacher ? "Last lesson" : "Last attempt";
}

/// A practice attempt's whiteboard at Finish: the Excalidraw scene and its picture.
public sealed record PracticeBoard(string Scene, byte[] Picture);

public sealed partial record SessionStore
{
    /// Saves a finished practice attempt: its directory, `config.json` and `practice.json`, the drafts of languages the editor was
    /// switched away from (`drafts/`), and the whiteboard (`board.excalidraw`, `board.png`) when it was drawn on.
    public SessionDirectory SavePractice(
        SessionRecord record, PracticeOutcome outcome, List<CodeDraft>? drafts = null, PracticeBoard? board = null, BuildProject? project = null,
        BuildProject? start = null)
    {
        var directory = Create(record);
        try
        {
            directory.WritePractice(outcome);
            directory.WriteDrafts(drafts ?? []);
            if (project is not null) directory.WriteProject(project);
            if (start is not null) directory.WriteStart(start);
            if (board is not null)
            {
                AtomicFile.Write(directory.BoardSceneURL, System.Text.Encoding.UTF8.GetBytes(board.Scene));
                AtomicFile.Write(directory.BoardImageURL, board.Picture);
            }
        }
        catch
        {
            // Half an attempt (a record with no outcome) would show as interrupted forever.
            try { System.IO.Directory.Delete(directory.Url, recursive: true); } catch { }
            throw;
        }
        return directory;
    }
}
