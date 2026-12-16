import Foundation

/// The candidate's current spoken turn, as the ears report it.
struct CandidateTurn {
    /// Engine-clock time the voice started.
    var startedAt: TimeInterval
    var speaking = true
    /// Engine-clock time the current silence began (nil while speaking).
    var pauseAt: TimeInterval?
    /// When the engine heard about that pause.
    var pauseDetectedAt: TimeInterval?
    /// Turn score for the current pause.
    var score: Double?
    /// Streaming transcript (UI and barge-in only; never sent to a model).
    var partial = ""
    /// Re-decoded transcript of the whole turn, and the engine-clock time it covers up to.
    var decoded: String?
    var decodedEnd: TimeInterval = -.infinity
    /// True while the interviewer is speaking over this turn (a possible barge-in).
    var overlap: Bool
    /// The turn began while the interviewer was speaking.
    let beganDuringInterviewer: Bool
    /// This turn stopped the interviewer's line (a take-over). If it turns out not to be speech,
    /// the interviewer carries on (`goOnAfterFalseCut`).
    var cutTheLine = false
    /// The pause at which a backchannel was already played.
    var backchannelledAt: TimeInterval?
    /// How voice-like the audio was, from the ears, for the transcript that follows it.
    var evidence: SpeechEvidence?
    /// Push-to-talk: the key was released, so this turn ends as soon as its text is in.
    var released = false

    init(startedAt: TimeInterval, overlap: Bool) {
        self.startedAt = startedAt
        self.overlap = overlap
        self.beganDuringInterviewer = overlap
    }

    /// The re-decoded text covers the current pause.
    func hasFreshTranscript(tolerance: TimeInterval) -> Bool {
        guard let pauseAt, decoded != nil else { return false }
        return decodedEnd >= pauseAt - tolerance
    }

    /// The best text for the models: the fresh re-decode, else the partial, else a stale re-decode.
    func bestText(tolerance: TimeInterval) -> String {
        if hasFreshTranscript(tolerance: tolerance), let decoded { return decoded.trimmed }
        if !partial.trimmed.isEmpty { return partial.trimmed }
        return decoded?.trimmed ?? ""
    }

    /// Text for barge-in and backchannel decisions: whatever is freshest.
    var liveText: String { partial.isEmpty ? (decoded ?? "") : partial }

    /// The same turn after the interview was paused: its clock times move on by the pause, so
    /// `elapsed(at:)` still reads the interview second they happened at. Something heard during
    /// the pause happened, as far as the interview goes, as it began.
    mutating func movePast(pauseAt frozenAt: TimeInterval, lasting seconds: TimeInterval) {
        func moved(_ time: TimeInterval) -> TimeInterval { min(time, frozenAt) + seconds }
        startedAt = moved(startedAt)
        pauseAt = pauseAt.map(moved)
        pauseDetectedAt = pauseDetectedAt.map(moved)
        decodedEnd = moved(decodedEnd)
        backchannelledAt = backchannelledAt.map(moved)
    }
}

/// A sentence as written (for the transcript and history) and as spoken (for TTS).
struct Chunk: Sendable {
    var display: String
    var spoken: String
    /// What the interviewer draws as this sentence plays, and how many
    /// of them are on the board already.
    var drawings: [PlacedDrawing] = []
    var drawingsShown = 0
}

/// A tag that reached the board, and where it sat in the line: after `at` words of sentence `chunk`.
struct DrawnTag: Sendable, Equatable {
    var tag: String
    var chunk: Int
    var at: Int
}

/// A drawing from the reply and where its tag sat: after `at` words of the sentence that carries
/// it. It goes on the board as the voice reaches the next word.
struct PlacedDrawing: Sendable {
    var drawing: BoardDrawing
    var at: Int
}

/// What happens when a line finishes.
enum FinishAction: Sendable, Equatable {
    /// The intro is over: reveal the problem (if not yet) and move to clarify.
    case introDone
    /// End the interview, but only if the line was heard to the end.
    case endInterview(EndReason)
    /// A `[NEED_THINKER]` holding line: ask the talker again once the thinker answers.
    case stallFollowUp
}

/// One interviewer line being spoken.
struct Utterance {
    let id: UUID
    let transcriptID: UUID
    /// The talker turn this line answers; committed to history with what was heard.
    let prepared: TalkerConversation.PreparedTurn?
    let directives: [Directive]
    let isIntro: Bool
    let isNudge: Bool
    /// The request this line is the reply to; nil for a line the engine says without a model.
    var trigger: RunTrigger?
    /// A walkthrough: the lesson step this line opens (its reply's step tag), set when the line opens. A line cut mid-stream
    /// has no finish actions, so the step rides on the line, and the cursor moves from it only if some of it was heard.
    var step: Int?
    /// A walkthrough: the step tag out of range its request told the teacher about (`TalkerRun.toldOutOfRange`).
    var toldOutOfRange: Int?
    var chunks: [Chunk] = []
    var continuation: AsyncStream<String>.Continuation?
    /// Engine-clock time of the first audio.
    var audibleAt: TimeInterval?
    /// Spoken text heard so far (from playback progress; everything, without audio output).
    var heardSpoken = ""
    /// No more chunks will be added.
    var feedDone = false
    var stopRequested = false
    var finishActions: [FinishAction] = []
    var latency: TurnLatency?
    /// The drawings put on the board during this line, as tags and where they sat, for the talker's
    /// history.
    var drawn: [DrawnTag] = []
    /// A drawing of this line put a figure up (`InterviewEngine.putsFigureUp`): a walkthrough's beat after it is longer.
    var putFigure = false

    var displayText: String { chunks.map(\.display).joined(separator: " ") }
    var spokenText: String { chunks.map(\.spoken).joined(separator: " ") }

    /// The written text corresponding to `heardSpoken`, cut at the same word position.
    func displayPrefix(heardSpoken: String) -> String {
        var remaining = heardSpoken.spokenWords.count
        var parts: [String] = []
        for chunk in chunks {
            let spokenCount = chunk.spoken.spokenWords.count
            if remaining >= spokenCount {
                parts.append(chunk.display)
                remaining -= spokenCount
                continue
            }
            if remaining > 0 {
                let words = chunk.display.split(separator: " ")
                let take = Int(Double(remaining) / Double(max(spokenCount, 1)) * Double(words.count))
                if take > 0 { parts.append(words.prefix(take).joined(separator: " ")) }
            }
            break
        }
        return parts.joined(separator: " ")
    }
}

/// Why a talker request was made.
enum RunTrigger: String, Sendable {
    case intro, candidateTurn, typed, nudge, cutIn, timeCheck, stallFollowUp, afterPause, afterFalseCut, afterRun
    /// A walkthrough: the teacher's next stretch, after a heard line and the beat of silence (`checkCarryOn`).
    case carryOn
    /// A walkthrough: the learner picked a step in the lesson's list (`pickStep`).
    case pickedStep
    /// A walkthrough: the learner pressed Your turn (`yourTurn`): the teacher hands the code over.
    case yourTurn

    /// Someone is owed this reply: the opening, or an answer to their words or their pick. The engine starts
    /// the others again by itself when they are due.
    var isOwed: Bool { self == .intro || self == .candidateTurn || self == .typed || self == .pickedStep || self == .yourTurn }

    /// A walkthrough's own request: the lesson going on, by itself or where the learner picked.
    var walksOn: Bool { self == .carryOn || self == .pickedStep }
}

/// What a pause stopped, for `resume()` to go on from. Left alone, the candidate's turn waits on a
/// silent room until the silence nudge, which is 75 s to 240 s away.
struct PausedWork {
    /// A reply nobody heard a word of: asked for again, as `retryTalker()` does.
    var ask: (trigger: RunTrigger, directives: [Directive])?
    /// A line stopped partway through: the interviewer says what was missed.
    var lineCut = false
    /// The turn the pause caught has had its last words. What's said after them, with the
    /// interview paused, wasn't said to the interviewer.
    var turnSealed = false
}

/// One talker request and what has come back so far.
struct TalkerRun {
    let generation: Int
    var task: Task<Void, Never>?
    let trigger: RunTrigger
    /// Opens the interview: the intro request, or one that replaced it before the intro was
    /// heard (the candidate spoke first). Its line presents the problem and ends the intro.
    var carriesIntro = false
    /// Sent before end of turn: output is buffered, nothing is spoken until committed.
    var speculative: Bool
    /// The candidate text this request answers (speculative requests are matched on it).
    let turnText: String?
    let prepared: TalkerConversation.PreparedTurn
    let directives: [Directive]
    /// The state's "Not yet:" line this request carried (`PhaseGuards.note`).
    var moveNote: String?
    var filter: OutputFilter.Session
    var buffered: [TalkerReplyParser.Output] = []
    var tags: [ControlTag] = []
    var raw = ""
    var completion: ChatCompletion?
    var waited = false
    var stalled = false
    var endRequested = false
    var utteranceID: UUID?
    var latency: TurnLatency
    /// Sentences from the model that passed the filter.
    var delivered = 0
    /// Spoken without a model: the cut-in opener.
    var opener: String?
    var isNudge = false
    /// Tag-like brackets the parser removed from the reply (never spoken, never acted on).
    var strayTags: [String] = []
    /// This run asks again after the previous reply started with this tag: a move the phase
    /// guards refused, or `[WAIT]` to a question for the interviewer. A run is asked again once.
    var retryOf: ControlTag?
    /// A `[TO_*]` tag opening this reply moved the interview.
    var moved = false
    /// The reply was replaced by a stock line (a second refusal): the stream is no longer read.
    var closedEarly = false
    /// Compares the reply with recent lines while it streams; nil once it can't be a repeat.
    var repetition: RepetitionGuard?
    /// Sentences held back while the reply might still be a repeat, the drawings tagged in each
    /// (they go, or are dropped, with their own sentence), and their key words.
    var held: [String] = []
    var heldTags: [[PlacedDrawing]] = []
    var heldWords: [String] = []
    /// Drawings accepted from the reply and waiting for the next sentence to carry them, and how
    /// many the reply has made (`BoardDrawing.Limits.perReply`).
    var drawings: [PlacedDrawing] = []
    /// Drawings that stood between the last sentence heard and the first one the length cap cut: they follow the reply's last
    /// sentence, as tags after it do (round four).
    var beforeCut: [PlacedDrawing] = []
    /// The reply's last sentence so far was cut for length: in a lesson, a tag after it goes with it (`trailingDrawings`).
    var lastCut = false
    var drawingCount = 0
    /// The step's part of the map this reply lights, waiting for the reply's first tag or sentence (`releaseMapLight`).
    var mapLight: String?
    /// Laser points this reply has made; they don't count as drawings (`BoardDrawing.Limits.points`).
    var pointCount = 0
    /// Plain steps this reply has kept: one step a reply (`formats/cues.json` tag.checks too-many).
    var stepCount = 0
    /// Board tags read but not yet taken, each with its place: they wait for the sentence they sit in, whose numbers a cue's
    /// words may hold (`formats/cues.json` tag.checks typed-number).
    var waitingBoards: [(raw: String, at: Int)] = []
    /// The figures this reply's cues cleared and have not shown again (`formats/cues.json` reading.shown).
    var clearedFigures: Set<String> = []
    /// Cues on a figure that was not on the board when they were read, waiting for a cue of this reply that shows it, each with
    /// the tag it came from.
    var waitingForFigure: [(figure: String, cue: Cue, tag: String)] = []
    /// The inputs and menu figures this reply put up just before a cue on them (`formats/cues.json` reading.shown): a later plain
    /// see or show of one in the reply changes nothing and is dropped quietly.
    var putUpFirst: Set<String> = []
    /// A walkthrough: the step this reply opens, from its step tag (in range only), and the tag's number as written.
    var step: Int?
    var stepWritten: Int?
    /// A walkthrough: the out-of-range step tag this request's lesson line told the teacher about. Once a line of its reply
    /// is heard, the teacher has been told.
    var toldOutOfRange: Int?
    /// `workRevision` and `boardRevision` when the request was made: an early carry-on is played only if neither moved
    /// while it waited for the beat.
    var askedAtWork = 0
    var askedAtBoard = 0
    /// A walkthrough's carry-on: a question is held until a sentence follows it, and the one the reply ended on, with its
    /// drawings, is said only where a stretch may end on one (`InterviewEngine.settleClosingQuestion`).
    var holdsClosingQuestion = false
    /// A Socratic lesson while they're lost: the question the reply ends on isn't said (`InterviewEngine+Lost.swift`).
    var cutsClosingQuestion = false
    var closingQuestion: (line: String, tags: [PlacedDrawing])?

    /// A walkthrough's next stretch, asked at a heard line's end and held until the beat passes (`checkCarryOn`). Unlike
    /// a speculative answer to a turn, it survives a sound that turns out not to be words.
    var isEarlyCarryOn: Bool { speculative && trigger == .carryOn }
}

/// A walkthrough as it runs: the lesson plan, the step the learner has heard, and whether the teacher waits for them.
struct WalkState {
    let outline: LessonOutline
    /// The step heard last, from 0; nil before the first step tag was heard.
    var current: Int?
    /// The teacher waits: after a `[WAIT]`, after its okay to "hold on", or after carry-ons that said nothing. Until the
    /// learner speaks, types, picks a step or presses Go on.
    var held = false
    /// Go on was pressed: the next stretch is asked now, without the beat, in any mode.
    var goOnNow = false
    /// Carry-ons in a row that ended with nothing heard (a repeat, a bare tag, a reply filtered to nothing).
    var emptyCarryOns = 0
    /// When the last carry-on was asked, in interview seconds (its own throttle).
    var lastAskAt: TimeInterval = -.infinity
    /// A note for the next carry-on (the last reply was only a step tag), until a reply carrying it is heard.
    var note: Directive?
    /// A step tag that named no step, until a request has told the teacher and its reply was heard.
    var outOfRange: Int?
    /// A written lesson's step tag that skipped ahead or went back, until a step opens in order.
    var outOfOrder: Int?
    /// The step they picked (from 1), until a reply to the pick, or one that opens that step, is heard. A sound that cancels
    /// the pick's request before it is heard doesn't lose it (`reissuePickedStep`); words of theirs replace it.
    var pickedPending: Int?
    /// The step last logged as begun (`logLessonStep`), from 0.
    var loggedStep: Int?
    /// A typed turn is being added: its own run follows, so nothing is carried on meanwhile.
    var addingTyped = false
    /// The code step's solution is in the editor, read only, in this language (`showSolution`): shown code, not theirs.
    var codeShown: CodeLanguage?
    /// The learner took over and writes the code (`yourTurn`): from here on the lesson is a Socratic one's coding stage.
    var yourTurn = false
    /// When the first step began to sound, and when the step heard last became current, in interview seconds: the pace.
    var lessonStartedAt: TimeInterval?
    var stepStartedAt: TimeInterval = 0
    /// The step (from 0) whose line last ended on a question ("Any questions so far?"), heard whole.
    var checkedInAt: Int?
    /// At the recap: a line asking whether to go over anything again was heard whole, so silence or a no closes the lesson.
    var recapAsked = false
    /// The line heard last put a figure up: the beat after it is longer (`carryOnBeat`).
    var lastLineShowedFigure = false
    /// At the recap: a line of it was heard. From then on a carry-on only asks whether to go over anything (`askGoOver`): a
    /// recap whose closing question was cut had been said a second time.
    var recapHeard = false
    /// Recap lines heard whole. A map recap walks the map in three or four stretches, so it is heard only after
    /// `InterviewEngine.mapRecapStretches` of them, or once one asks: a walk cut to its first sentence was taken for the whole
    /// recap, and the lesson went straight to asking what to go over (13 Dec).
    var recapLines = 0
    /// The goodbye asked for after that question was heard: the lesson carries on no further by itself.
    var closed = false
    /// A stepped Socratic lesson: the teacher asks one deciding question a step and waits for the learner, carries on through
    /// the rest of the step once it is answered or told, and the code step is the learner's own (`InterviewEngine+Steps.swift`).
    let asks: Bool
    /// A stepped lesson: the step (from 0) whose deciding question was asked, a line of it heard ending on a question; and the
    /// step whose question the learner then answered, by their next words, or the teacher told, by a silence nudge's answer.
    var askedIn: Int?
    var answeredIn: Int?
    /// The question waiting in `askedIn` is the follow-up to a partly right answer, not the deciding question: a silence
    /// nudge's answer to it doesn't count as told, so a second silence still holds.
    var followUpWaits = false
    /// Their answer to the step's question was heard, and the teacher's reply to it not yet: a question that reply ends on is
    /// the one follow-up.
    var answerReplyDue = false
    /// A written step (a story question's): the step (from 0) whose exit check was asked, a line of it heard ending on a question
    /// after its question was answered and replied to, and the step whose exit check the learner then answered or a silence
    /// nudge told. While it waits, the step doesn't carry on by itself.
    var exitAskedIn: Int?
    var exitAnsweredIn: Int?
    /// A written step (from 0) whose exit check was answered and whose next line was heard ending on a question: the step doesn't carry on by itself until they say something or a silence
    /// nudge is heard. Carried on 16 s after such a question, a judged lesson left it unanswered (13 Dec).
    var questionWaitsIn: Int?
    /// The figure parts whose show or add reached the board (`diagram:cache`), so a written step's part is lit once
    /// (`InterviewEngine.mapPartHeld`).
    var shownParts: Set<String> = []

    init(outline: LessonOutline, asks: Bool = false) { self.outline = outline; self.asks = asks }

    /// The recap is the step heard last.
    var atRecap: Bool { current.map { outline.steps[$0].isRecap } ?? false }

    /// The lesson carries on no further by itself: the goodbye after the recap's question has been heard.
    var finished: Bool { closed }
}

/// A cut-in the thinker (or the clock) asked for.
struct CutInCandidate: Equatable, Sendable {
    var reason: CutInReason
    var line: String?
    var confidence: Double
}

/// A `[NEED_THINKER]` holding line in progress.
struct StallState {
    var startedAt: TimeInterval
    var notebooksAtStart: Int
    var failuresAtStart: Int
    var lineFinished = false
}

/// What the candidate has done so far, from their own words: the facts the phase guards read.
struct CandidateProgress {
    /// Words of their own account of an approach since the problem was presented, before
    /// coding (`PhaseGuards.statementWords`).
    var approachWords = 0
    /// The editor's contents when they last said the code is finished (from coding on). The
    /// claim stands while the code is unchanged; an edit means they're working on it again.
    var doneWithCode: String?
    /// Their turns during testing.
    var testingTurns = 0
    /// Their latest turn asks to end the interview ("can we end the interview?").
    var askedToStop = false
    /// They have said goodbye or that they're stopping (a lesson's `[END]` goes through). It stays said: a learner who said
    /// "so I'll stop there" and then "Thanks, that helped a lot" had four goodbyes refused (13 Dec).
    var saidGoodbye = false

    /// Takes in one candidate turn, said in `phase` with `code` in the editor.
    mutating func note(_ text: String, phase: Phase, problemRevealed: Bool, code: String, guards: PhaseGuards) {
        askedToStop = guards.asksToStop(text)
        saidGoodbye = saidGoodbye || guards.saysGoodbye(text)
        if problemRevealed && phase < .coding { approachWords += guards.statementWords(text) }
        if phase == .testing { testingTurns += 1 }
        if phase >= .coding && guards.saysDone(text) { doneWithCode = code }
    }
}

/// Which hard time limits have fired.
struct LimitFlags {
    var warned = false
    var forcedFollowUps = false
    var forcedWrapUp = false
    var timeUpAt: TimeInterval?
    var endScheduled = false
}

/// Calls on `SpeechInput`, kept in order through one queue.
enum InputCommand: Sendable {
    case commitTurn
    case interviewerSpeaking(Bool)
    case vocabulary([String])
}
