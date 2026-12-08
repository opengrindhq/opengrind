import Foundation

/// Why an interview ended.
public enum EndReason: String, Codable, Sendable, Hashable {
    /// The interviewer closed it (`[END]`) after wrap-up.
    case completed
    /// The clock ran out.
    case timeUp
    /// The user pressed End.
    case userEnded
    /// Something failed that the interview can't continue without.
    case error
}

/// A message for the person using the app: a model call failed, the mic stopped, etc.
public struct EngineNotice: Codable, Sendable, Hashable, Identifiable {
    public enum Kind: String, Codable, Sendable, Hashable { case modelError, speechProblem, runner }
    public var id: UUID
    /// Seconds since the interview started.
    public var at: TimeInterval
    public var kind: Kind
    public var message: String
    public init(id: UUID = UUID(), at: TimeInterval, kind: Kind, message: String) {
        self.id = id; self.at = at; self.kind = kind; self.message = message
    }
}

/// Timing of one interviewer turn, from the candidate going quiet to the first audio.
///
/// Every value is a reading of the engine's clock (`InterviewClock.now`) when the engine
/// observed the stage, so stages measured by other components (the HTTP client's first
/// byte, the audio layer's first sample) include the hop to the engine, which is what the
/// candidate experiences.
public struct TurnLatency: Codable, Sendable, Hashable, Identifiable {
    public var id: UUID
    /// What started the turn: "candidateTurn", "typed", "intro", "nudge", "cutIn", ...
    public var trigger: String
    /// The talker request went out before end of turn was declared.
    public var speculative: Bool
    /// The candidate stopped speaking (start of the silence, from the ears).
    public var speechEndedAt: TimeInterval?
    /// The engine heard about the pause.
    public var pauseDetectedAt: TimeInterval?
    public var endOfTurnAt: TimeInterval?
    public var requestSentAt: TimeInterval?
    public var firstByteAt: TimeInterval?
    public var firstTokenAt: TimeInterval?
    public var firstSentenceAt: TimeInterval?
    /// The first sentence was handed to text-to-speech (or shown, in text mode).
    public var speechRequestedAt: TimeInterval?
    /// The first audio sample of the reply reached the speaker.
    public var firstAudioAt: TimeInterval?

    public init(id: UUID = UUID(), trigger: String, speculative: Bool = false) {
        self.id = id; self.trigger = trigger; self.speculative = speculative
    }

    /// When the wait started from the candidate's point of view.
    public var origin: TimeInterval? { speechEndedAt ?? endOfTurnAt ?? requestSentAt }

    /// Candidate silence to first audio (or to the first sentence being shown, without audio).
    public var total: TimeInterval? {
        guard let origin, let end = firstAudioAt ?? speechRequestedAt else { return nil }
        return end - origin
    }

    /// Stage-by-stage durations in seconds, for logs and the debug panel.
    public var stages: [(name: String, seconds: TimeInterval)] {
        let points: [(String, TimeInterval?)] = [
            ("speech ended", speechEndedAt), ("pause detected", pauseDetectedAt), ("end of turn", endOfTurnAt),
            ("request sent", requestSentAt), ("first byte", firstByteAt), ("first token", firstTokenAt),
            ("first sentence", firstSentenceAt), ("to speech", speechRequestedAt), ("first audio", firstAudioAt),
        ]
        var result: [(String, TimeInterval)] = []
        var previous: TimeInterval?
        for (name, value) in points {
            guard let value else { continue }
            if let previous { result.append((name, value - previous)) }
            previous = value
        }
        return result
    }
}

/// What the talker said on one turn, for the session log.
public struct TalkerReplyRecord: Codable, Sendable, Hashable {
    public var trigger: String
    public var tags: [ControlTag]
    /// The raw reply text as streamed (before filtering).
    public var raw: String
    /// What was spoken (after filtering), nil for `[WAIT]`.
    public var spoken: String?
    public var dropped: [OutputFilter.DropReason]
    public var directives: [String]
    public var stopReason: ChatCompletion.StopReason?
    /// A walkthrough: the step the reply's step tag opened, in range or not. Left out of the log when there was none.
    public var step: Int?
    public init(
        trigger: String, tags: [ControlTag], raw: String, spoken: String?, dropped: [OutputFilter.DropReason],
        directives: [String], stopReason: ChatCompletion.StopReason?, step: Int? = nil
    ) {
        self.trigger = trigger; self.tags = tags; self.raw = raw; self.spoken = spoken; self.dropped = dropped
        self.directives = directives; self.stopReason = stopReason; self.step = step
    }
}

/// One line of the session log (`events.jsonl`). Appended as the interview happens; the
/// report, the debugger and `opengrind bench turn` (which replays the speech events through
/// the turn policy) read it back.
public struct SessionEvent: Codable, Sendable, Equatable {
    /// Seconds since the interview started (pauses excluded).
    public var t: TimeInterval
    /// The engine clock's raw reading, for replay.
    public var clock: TimeInterval
    public var kind: Kind

    public init(t: TimeInterval, clock: TimeInterval, kind: Kind) {
        self.t = t; self.clock = clock; self.kind = kind
    }

    public enum Kind: Codable, Sendable, Equatable {
        case started(problemID: String, language: CodeLanguage, durationMinutes: Double, mode: IOMode,
                     strictness: Strictness, talkerModel: String, thinkerModel: String)
        /// Where the interviewer's voice plays, at the start (voice mode) and on every change:
        /// on speakers the microphone hears it (`EchoFilter`).
        case outputRoute(route: OutputRoute)
        case speechInput(event: SpeechInputEvent)
        case playback(event: PlaybackEvent)
        case transcript(entry: TranscriptEntry)
        case phaseChanged(from: Phase, to: Phase, reason: String)
        case code(text: String)
        /// The editor switched language; the `code` event after it is the new language's draft.
        case languageChanged(from: CodeLanguage, to: CodeLanguage)
        case testRun(result: RunResult)
        /// A quiet check of the candidate's code, which they never saw. Older builds
        /// skip these lines.
        case quietCheck(check: QuietCheck)
        /// A settled whiteboard picture reached the engine: its size, what is drawn and a short
        /// hash of the PNG (`BoardSnapshot.hash`). Never the bytes: the picture is `board.png`. `byCandidate` is false when
        /// the only change was the interviewer's own drawing; older lines have none.
        case boardChanged(width: Int, height: Int, elementCount: Int, hash: String, byCandidate: Bool? = nil)
        /// The interviewer drew on the whiteboard as a sentence started playing: the drawing as a
        /// canonical tag (`BoardDrawing.tag`). Tags dropped by the guards are `notice`s.
        case interviewerDrew(tag: String)
        /// The cue reader read a `[BOARD …]` tag on the new board: the tag as written, the cues it kept and
        /// those it dropped, with why. A kept cue reaches the board when its word is said (`interviewerDrew`). Older builds skip
        /// these lines.
        case cuesRead(tag: String, kept: [String], drops: [Drop])
        /// The page's trial of a kept tag before its sentence was spoken: ok, fixed (a refused cue drawn as the
        /// page's sure fix), repair (a refused figure sent to the repair call), dropped (refused cues left out), none (no answer),
        /// stale (an answer older than the page's report) or late (no answer by the time the drawing went); its real time in ms;
        /// each refused cue as "cue: code"; the tag drawn in place of it when refused cues were left out or fixed. Older builds skip
        /// these lines.
        case boardTrial(tag: String, verdict: String, ms: Double?, refused: [String], into: String? = nil)
        /// A refused cue swapped for the page's sure fix before its word: the tag drawn in place of the first is `into`.
        case boardSwap(tag: String, cue: String, fix: String, into: String)
        /// The repair call for a tag with a figure refused and no sure fix: drawn, none, unreadable, error, timeout, late, skipped
        /// (over the limits), or why its tag was not drawn; the answer, the tag drawn in place of the first, and the call's cost.
        case boardRepair(tag: String, result: String, answer: String?, into: String?, ms: Double, inputTokens: Int, outputTokens: Int)
        /// One draw cue's call to the drawer: the cue as asked; drawn, needs-run, refused (twice, or once and
        /// not retried), unreadable, error, timeout or over (the session's budget, or one in flight); its real time in ms from the
        /// first call to the end; tokens and cost of every call it made; whether it was asked again with the page's hint; and the
        /// id its figure went up as. Older builds skip these lines.
        case boardDraw(asked: String, result: String, ms: Double, inputTokens: Int, outputTokens: Int, costUSD: Double?, retried: Bool,
                       figure: String?)
        /// The page refused a cue after its word was said: what the pre-flight is there to make rare.
        case boardRefused(cue: String, reason: String)
        case notebook(notebook: Notebook)
        case talkerReply(record: TalkerReplyRecord)
        case latency(turn: TurnLatency)
        case cutIn(reason: CutInReason, line: String?)
        case bargeIn(outcome: String, heard: String)
        /// A spoken turn dropped as noise (`NoiseFilter`).
        case fragmentDropped(text: String, reason: String)
        case backchannel
        case nudge(situation: String)
        case modelCall(purpose: ChatRequest.Purpose, model: String, usage: Usage, stopReason: ChatCompletion.StopReason,
                       timeToFirstToken: TimeInterval?, totalTime: TimeInterval)
        case notice(notice: EngineNotice)
        case paused
        case resumed
        /// A walkthrough's lesson moved to a step: its number, from 1, and its title. The log, the summary and its page
        /// show the steps from these.
        case lessonStep(number: Int, title: String)
        /// Learn: a teaching reply's line for the board's notes column. `step` is the lesson's step it went up in, from 1 (nil
        /// outside a walkthrough); `by` is teacher (the reply wrote it), fallback (the notes fallback wrote it), none (the
        /// fallback found nothing worth a line), repeat (its line was one the column already held), failed (its call failed or the board's reader refused the line) or unheard
        /// (the reply was cut before a word of it was heard); `text` the line. One per teaching reply. Older builds skip these
        /// lines.
        case lessonNote(step: Int?, by: String, text: String?)
        /// A Socratic lesson or help: the lost switch turned on (the teacher explains and asks nothing) or off, and why
        /// (`InterviewEngine+Lost.swift`). Older builds skip these lines.
        case lostSwitch(on: Bool, why: String)
        case ended(reason: EndReason)
    }

    /// One compact JSON line (no trailing newline).
    public func jsonLine() throws -> String {
        let encoder = JSONEncoder()
        encoder.outputFormatting = [.sortedKeys, .withoutEscapingSlashes]
        return String(decoding: try encoder.encode(self), as: UTF8.self)
    }
}
