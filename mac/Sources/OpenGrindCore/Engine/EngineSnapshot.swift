import Foundation

/// What the interviewer is doing, for the UI.
public enum InterviewerState: String, Sendable, Hashable, Codable {
    /// Not started, paused or ended.
    case idle
    /// Waiting for the candidate.
    case listening
    /// A reply is being prepared.
    case thinking
    /// A line is being spoken (or streamed, in text mode).
    case speaking
}

/// Everything the UI shows, published by the engine after every change.
public struct EngineSnapshot: Sendable {
    public var phase: Phase
    public var isPaused: Bool
    /// Interview time, pauses excluded.
    public var elapsed: TimeInterval
    public var remaining: TimeInterval
    /// Time left in the current phase's budget (negative when over). The budget is the plan's,
    /// stretched for testing and follow-ups while the engine wouldn't yet accept moving on
    /// (an early finisher gets more follow-ups, not "over budget").
    public var phaseRemaining: TimeInterval
    public var transcript: [TranscriptEntry]
    public var interviewer: InterviewerState
    public var candidateSpeaking: Bool
    /// Live streaming transcript of the candidate's current turn (never sent to the models).
    public var candidatePartial: String
    /// The statement appears on screen as the interviewer introduces it.
    public var problemRevealed: Bool
    public var latestRun: RunResult?
    /// Highest hint level given so far.
    public var hintLevelGiven: Int
    public var latestLatency: TurnLatency?
    /// The thinker's latest notebook, for the debug panel.
    public var notebook: Notebook?
    public var notices: [EngineNotice]
    public var usage: UsageLedger
    public var endReason: EndReason?
    /// Interview time of the latest talker request (speculative ones included); nil before the first.
    public var lastTalkerRequestAt: TimeInterval?
    /// Microphone input level, 0...1, for a live meter (voice mode; 0 without a microphone).
    public var inputLevel: Float
    /// The interviewer's model failed after its retries: the interview is paused (and its
    /// clock with it) until the room retries or switches model.
    public var talkerFailure: ModelFailure?
    /// The background analysis failed and has stopped; the interview goes on without it.
    public var thinkerFailure: ModelFailure?
    /// The room's background level as the ears measured it at the start (voice mode).
    public var room: RoomMeasurement?
    /// Recent spoken turns dropped as noise, oldest first (the debug drawer).
    public var droppedFragments: [DroppedFragment] = []
    /// A staged Build round: the stage open now.
    public var buildStage: String? = nil
    /// While a line is being spoken: the written words heard so far (the playback's estimate),
    /// so the caption can follow the voice. The line's text runs ahead of it: each sentence
    /// arrives as it is sent to the voice, seconds before it is said.
    public var heardOfLine: String?
    /// Everything the interviewer has drawn on the whiteboard, oldest first, each once its
    /// sentence started playing (or was shown). The room puts each on the board once, by id.
    public var boardDrawings: [InterviewerDrawing] = []
    /// The new board: the teacher's replies heard so far. The room tells the page each new one, after the
    /// drawings published before it, and the page ages its marks (`formats/figure.json` marks.ageing).
    public var teacherReplies = 0
    /// Per teacher's reply, the addresses of its cues dropped after their addresses were read: told to the page with the reply, so
    /// a mark they reach is kept (`formats/board.schema.json` reply, aimed). Use `aimed(after:)`.
    public var teacherAimed: [Int: [String]] = [:]
    /// A walkthrough: the lesson's steps, the one heard last, and whether the teacher waits for Go on. Nil otherwise.
    public var lesson: LessonProgress?

    /// The addresses of the replies after number `told` through the latest, in order and each once: what the call for the latest
    /// reply carries, when the room had told the page replies up to `told`.
    public func aimed(after told: Int) -> [String] {
        var seen = Set<String>(), out: [String] = []
        for (n, addresses) in teacherAimed.sorted(by: { $0.key < $1.key }) where n > told && n <= teacherReplies {
            for address in addresses where seen.insert(address).inserted { out.append(address) }
        }
        return out
    }

    public init(
        phase: Phase = .notStarted, isPaused: Bool = false, elapsed: TimeInterval = 0, remaining: TimeInterval = 0,
        phaseRemaining: TimeInterval = 0, transcript: [TranscriptEntry] = [], interviewer: InterviewerState = .idle,
        candidateSpeaking: Bool = false, candidatePartial: String = "", problemRevealed: Bool = false,
        latestRun: RunResult? = nil, hintLevelGiven: Int = 0, latestLatency: TurnLatency? = nil,
        notebook: Notebook? = nil, notices: [EngineNotice] = [], usage: UsageLedger = UsageLedger(),
        endReason: EndReason? = nil, lastTalkerRequestAt: TimeInterval? = nil, inputLevel: Float = 0,
        talkerFailure: ModelFailure? = nil, thinkerFailure: ModelFailure? = nil, room: RoomMeasurement? = nil,
        droppedFragments: [DroppedFragment] = []
    ) {
        self.talkerFailure = talkerFailure; self.thinkerFailure = thinkerFailure
        self.room = room; self.droppedFragments = droppedFragments
        self.phase = phase; self.isPaused = isPaused; self.elapsed = elapsed; self.remaining = remaining
        self.phaseRemaining = phaseRemaining; self.transcript = transcript; self.interviewer = interviewer
        self.candidateSpeaking = candidateSpeaking; self.candidatePartial = candidatePartial
        self.problemRevealed = problemRevealed; self.latestRun = latestRun; self.hintLevelGiven = hintLevelGiven
        self.latestLatency = latestLatency; self.notebook = notebook; self.notices = notices; self.usage = usage
        self.endReason = endReason; self.lastTalkerRequestAt = lastTalkerRequestAt; self.inputLevel = inputLevel
    }

    /// Estimated dollars spent on model calls so far.
    public var estimatedCostUSD: Double { usage.totalCostUSD }
}
