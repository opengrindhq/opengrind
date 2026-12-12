using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// What a help session starts from: the practice attempt as it stands when the learner asks for help, and what
/// they did on the question before. Times are seconds into the attempt. Every field but `Code` may be missing in the JSON.
public sealed record HelpSeed
{
    /// The editor's text now, in the config's language. A Build project in `BuildProjectText`'s form.
    [JsonRequired] public string Code { get; set; }
    /// The drafts of the editor's other languages.
    public List<CodeDraft> Drafts { get; set; }
    /// Every run of the attempt, oldest first, with its result.
    public List<TestRunRecord> Runs { get; set; }
    /// The hints the learner opened, in order.
    public List<HintShown> Hints { get; set; }
    /// When the learner showed the solution; null while they haven't.
    public double? SolutionShownAt { get; set; }
    /// How long the attempt had been open when help was asked for.
    public double OpenSeconds { get; set; }
    /// Earlier help sessions on this question, oldest first: turning help on again picks up the conversation.
    public List<EarlierHelp> Earlier { get; set; }
    /// The question's earlier attempts, newest first.
    public List<PastAttempt> Past { get; set; }
    /// What the room's editor started from, when it isn't the session's own starter: lines of it are not theirs.
    public string? Starter { get; set; }
    /// A Build attempt's format and stages; null for any other question.
    public BuildAttempt? Build { get; set; }
    /// A system design page: whether anything was drawn on its board when help was asked for. Null for any other question.
    public bool? Drawn { get; set; }
    /// A card's marks or whether a story is attached; null for any other question.
    public TalkAttempt? Talk { get; set; }
    /// A Codebase room's work so far: its work log and the phases open; null for any other question.
    public CodebaseWork? Codebase { get; set; }
    /// A story question's checkpoints, each a case and what passing it looks like, when the learner finished and asked Sam to check
    /// their board against them. Null for any other help.
    public List<string>? Checkpoints { get; set; }

    public HelpSeed(
        string code, List<CodeDraft>? drafts = null, List<TestRunRecord>? runs = null, List<HintShown>? hints = null,
        double? solutionShownAt = null, double openSeconds = 0, List<EarlierHelp>? earlier = null, List<PastAttempt>? past = null,
        string? starter = null, BuildAttempt? build = null, bool? drawn = null, TalkAttempt? talk = null, CodebaseWork? codebase = null)
    {
        Code = code; Drafts = drafts ?? []; Runs = runs ?? []; Hints = hints ?? []; SolutionShownAt = solutionShownAt;
        OpenSeconds = openSeconds; Earlier = earlier ?? []; Past = past ?? []; Starter = starter; Build = build;
        Drawn = drawn; Talk = talk; Codebase = codebase;
    }

    [JsonIgnore] public bool SolutionShown => SolutionShownAt is not null;

    /// The highest hint level opened, 0 for none.
    [JsonIgnore] public int HintLevel => Hints.Count == 0 ? 0 : Hints.Max(h => h.Level);

    /// The last run, when the code is still what it ran: the run `run yours` can show at the join.
    [JsonIgnore] public TestRunRecord? LastRunOfCodeNow => Runs.Count > 0 && Runs[^1].Code == Code ? Runs[^1] : null;

    /// The stage help joins at, from the work alone: a failing last run is testing, code of their own is coding, and nothing
    /// written yet is the idea (approach). A system design page: an empty board starts from the requirements, a drawing is coding.
    public Phase JoinStage(string starter)
    {
        // A Codebase room has one stage of work across its phases; the phases themselves are the room's.
        if (Codebase is not null) return Phase.Coding;
        if (Drawn is { } drawn) return drawn ? Phase.Coding : Phase.Clarify;
        // `RunResult.passedEveryTest` (Engine/PhaseGuards.swift) is ported with the engine; its rule is written out here.
        if (Runs.Count > 0 && !PassedEveryTest(Runs[^1].Result) && Build?.Format.TestsJudge != false) return Phase.Testing;
        return OwnCode.Count(Code, Starter ?? starter) > 0 ? Phase.Coding : Phase.Approach;
    }

    private static bool PassedEveryTest(RunResult r) =>
        r.Status == RunResult.StatusType.Passed && r.Cases.Count > 0 && r.PassedCount == r.Cases.Count;

    /// A Build attempt as it stands: the format practised, and how far it got.
    public sealed record BuildAttempt
    {
        [JsonRequired] public BuildFormat Format { get; set; }
        /// The stage the help session opens at; null in classic.
        public string? Stage { get; set; }
        /// The stages skipped on purpose: they don't hold the next one shut.
        [JsonRequired] public List<string> Skipped { get; set; }
        /// Classic: what an interviewer tells only when asked, as far as they have drawn it out.
        [JsonRequired] public List<string> DrawnOut { get; set; }

        public BuildAttempt(BuildFormat format, string? stage = null, List<string>? skipped = null, List<string>? drawnOut = null)
        {
            Format = format; Stage = stage; Skipped = skipped ?? []; DrawnOut = drawnOut ?? [];
        }
    }

    /// A Codebase room as it stands: every work log line so far, and the phases open on their screen.
    public sealed record CodebaseWork
    {
        [JsonRequired] public List<CodebaseWorkLogLine> Log { get; set; }
        [JsonRequired] public List<string> Open { get; set; }

        public CodebaseWork(List<CodebaseWorkLogLine> log, List<string> open)
        {
            Log = log; Open = open;
        }
    }

    /// A card or story question as the page left it.
    public sealed record TalkAttempt
    {
        /// A card: the mark last given ("Partly"), how many times it was marked, and when last. Null and 0 when never marked.
        public string? LastMark { get; set; }
        [JsonRequired] public int TimesMarked { get; set; }
        [JsonConverter(typeof(SwiftDate))] public DateTimeOffset? MarkedAt { get; set; }
        /// A story question: whether a saved story of theirs is on it (else the fields are a draft).
        [JsonRequired] public bool StoryAttached { get; set; }

        public TalkAttempt(string? lastMark = null, int timesMarked = 0, DateTimeOffset? markedAt = null, bool storyAttached = false)
        {
            LastMark = lastMark; TimesMarked = timesMarked; MarkedAt = markedAt; StoryAttached = storyAttached;
        }
    }

    /// A hint the learner opened.
    public sealed record HintShown
    {
        [JsonRequired] public int Level { get; set; }
        [JsonRequired] public double At { get; set; }

        public HintShown(int level, double at)
        {
            Level = level; At = at;
        }
    }

    /// An earlier help session on the question: what was said.
    public sealed record EarlierHelp
    {
        [JsonRequired] public List<TranscriptEntry> Transcript { get; set; }

        public EarlierHelp(List<TranscriptEntry> transcript)
        {
            Transcript = transcript;
        }
    }

    /// One earlier attempt: how they met the question and how it ended, in History's words.
    public sealed record PastAttempt
    {
        [JsonRequired] public string How { get; set; }
        public string? Outcome { get; set; }
        [JsonConverter(typeof(SwiftDate))] public DateTimeOffset? Date { get; set; }

        public PastAttempt(string how, string? outcome = null, DateTimeOffset? date = null)
        {
            How = how; Outcome = outcome; Date = date;
        }
    }
}

/// A test run as the engine recorded it: when, against which code, and the result.
public sealed record TestRunRecord
{
    /// Seconds since the interview started.
    [JsonRequired] public double At { get; set; }
    [JsonRequired] public string Code { get; set; }
    [JsonRequired] public RunResult Result { get; set; }

    public TestRunRecord(double at, string code, RunResult result)
    {
        At = at; Code = code; Result = result;
    }
}
