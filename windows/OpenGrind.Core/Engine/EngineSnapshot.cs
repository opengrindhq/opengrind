using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// What the interviewer is doing, for the UI.
[JsonConverter(typeof(RawEnum<InterviewerState>))]
public enum InterviewerState
{
    /// Not started, paused or ended.
    Idle,
    /// Waiting for the candidate.
    Listening,
    /// A reply is being prepared.
    Thinking,
    /// A line is being spoken (or streamed, in text mode).
    Speaking,
}

/// Everything the UI shows, published by the engine after every change.
public sealed record EngineSnapshot
{
    public Phase Phase { get; set; }
    public bool IsPaused { get; set; }
    /// Interview time, pauses excluded.
    public double Elapsed { get; set; }
    public double Remaining { get; set; }
    /// Time left in the current phase's budget (negative when over). The budget is the plan's,
    /// stretched for testing and follow-ups while the engine wouldn't yet accept moving on
    /// (an early finisher gets more follow-ups, not "over budget").
    public double PhaseRemaining { get; set; }
    public List<TranscriptEntry> Transcript { get; set; }
    public InterviewerState Interviewer { get; set; }
    public bool CandidateSpeaking { get; set; }
    /// Live streaming transcript of the candidate's current turn (never sent to the models).
    public string CandidatePartial { get; set; }
    /// The statement appears on screen as the interviewer introduces it.
    public bool ProblemRevealed { get; set; }
    public RunResult? LatestRun { get; set; }
    /// Highest hint level given so far.
    public int HintLevelGiven { get; set; }
    public TurnLatency? LatestLatency { get; set; }
    /// The thinker's latest notebook, for the debug panel.
    public Notebook? Notebook { get; set; }
    public List<EngineNotice> Notices { get; set; }
    public UsageLedger Usage { get; set; }
    public EndReason? EndReason { get; set; }
    /// Interview time of the latest talker request (speculative ones included); null before the first.
    public double? LastTalkerRequestAt { get; set; }
    /// Microphone input level, 0...1, for a live meter (voice mode; 0 without a microphone).
    public float InputLevel { get; set; }
    /// The interviewer's model failed after its retries: the interview is paused (and its
    /// clock with it) until the room retries or switches model.
    public ModelFailure? TalkerFailure { get; set; }
    /// The background analysis failed and has stopped; the interview goes on without it.
    public ModelFailure? ThinkerFailure { get; set; }
    /// The room's background level as the ears measured it at the start (voice mode).
    public RoomMeasurement? Room { get; set; }
    /// Recent spoken turns dropped as noise, oldest first (the debug drawer).
    public List<DroppedFragment> DroppedFragments { get; set; } = [];
    /// A staged Build round: the stage open now.
    public string? BuildStage { get; set; } = null;
    /// A walkthrough: the lesson's steps, the one heard last, and whether the teacher waits for Go on. Null otherwise.
    public LessonProgress? Lesson { get; set; }
    /// While a line is being spoken: the written words heard so far (the playback's estimate),
    /// so the caption can follow the voice. The line's text runs ahead of it: each sentence
    /// arrives as it is sent to the voice, seconds before it is said.
    public string? HeardOfLine { get; set; }
    /// Everything the interviewer has drawn on the whiteboard, oldest first, each once its
    /// sentence started playing (or was shown). The room puts each on the board once, by id.
    public List<InterviewerDrawing> BoardDrawings { get; set; } = [];
    /// The new board: the teacher's replies heard so far. The room tells the page each new one, after the
    /// drawings published before it, and the page ages its marks (`formats/figure.json` marks.ageing).
    public int TeacherReplies { get; set; } = 0;
    /// Per teacher's reply, the addresses of its cues dropped after their addresses were read: told to the page with the reply, so
    /// a mark they reach is kept (`formats/board.schema.json` reply, aimed). Use `aimed(after:)`.
    public Dictionary<int, List<string>> TeacherAimed { get; set; } = [];

    /// The addresses of the replies after number `told` through the latest, in order and each once: what the call for the latest
    /// reply carries, when the room had told the page replies up to `told`.
    public List<string> Aimed(int told)
    {
        var seen = new HashSet<string>();
        var @out = new List<string>();
        foreach (var (n, addresses) in TeacherAimed.OrderBy(pair => pair.Key).Select(pair => (pair.Key, pair.Value)))
        {
            if (!(n > told && n <= TeacherReplies)) continue;
            foreach (var address in addresses) if (seen.Add(address)) @out.Add(address);
        }
        return @out;
    }

    public EngineSnapshot(
        Phase phase = Phase.NotStarted, bool isPaused = false, double elapsed = 0, double remaining = 0,
        double phaseRemaining = 0, List<TranscriptEntry>? transcript = null, InterviewerState interviewer = InterviewerState.Idle,
        bool candidateSpeaking = false, string candidatePartial = "", bool problemRevealed = false,
        RunResult? latestRun = null, int hintLevelGiven = 0, TurnLatency? latestLatency = null,
        Notebook? notebook = null, List<EngineNotice>? notices = null, UsageLedger? usage = null,
        EndReason? endReason = null, double? lastTalkerRequestAt = null, float inputLevel = 0,
        ModelFailure? talkerFailure = null, ModelFailure? thinkerFailure = null, RoomMeasurement? room = null,
        List<DroppedFragment>? droppedFragments = null)
    {
        TalkerFailure = talkerFailure; ThinkerFailure = thinkerFailure;
        Room = room; DroppedFragments = droppedFragments ?? [];
        Phase = phase; IsPaused = isPaused; Elapsed = elapsed; Remaining = remaining;
        PhaseRemaining = phaseRemaining; Transcript = transcript ?? []; Interviewer = interviewer;
        CandidateSpeaking = candidateSpeaking; CandidatePartial = candidatePartial;
        ProblemRevealed = problemRevealed; LatestRun = latestRun; HintLevelGiven = hintLevelGiven;
        LatestLatency = latestLatency; Notebook = notebook; Notices = notices ?? []; Usage = usage ?? new UsageLedger();
        EndReason = endReason; LastTalkerRequestAt = lastTalkerRequestAt; InputLevel = inputLevel;
    }

    /// Estimated dollars spent on model calls so far.
    public double EstimatedCostUSD => Usage.TotalCostUSD;
}
