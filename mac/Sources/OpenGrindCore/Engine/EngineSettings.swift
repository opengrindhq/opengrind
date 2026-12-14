import Foundation

/// The engine's collaborators. Speech, the runner and the event sink are optional: text mode
/// runs with no speech at all, and tests leave out what they don't exercise.
public struct EngineDependencies: Sendable {
    public var talker: any ChatModel
    public var thinker: any ChatModel
    public var speechInput: (any SpeechInput)?
    public var speechOutput: (any SpeechOutput)?
    public var codeRunner: (any CodeRunner)?
    public var clock: any InterviewClock
    public var eventSink: (any SessionEventSink)?
    /// Records runs for the board: the learner's code after a failed run, and try's runs. Nil records nothing, and
    /// the session then has no try (`CueRights.records`). The host passes one only when its `canRecord()` said yes.
    public var runRecorder: (any RunRecorder)?
    /// The board's drawer, when it has a model of its own; nil asks the thinker's.
    public var drawer: (any ChatModel)?

    public init(
        talker: any ChatModel, thinker: any ChatModel, speechInput: (any SpeechInput)? = nil,
        speechOutput: (any SpeechOutput)? = nil, codeRunner: (any CodeRunner)? = nil,
        clock: any InterviewClock = SystemClock(), eventSink: (any SessionEventSink)? = nil, runRecorder: (any RunRecorder)? = nil,
        drawer: (any ChatModel)? = nil
    ) {
        self.talker = talker; self.thinker = thinker; self.speechInput = speechInput; self.speechOutput = speechOutput
        self.codeRunner = codeRunner; self.clock = clock; self.eventSink = eventSink; self.runRecorder = runRecorder
        self.drawer = drawer
    }
}

/// Every tunable number the engine uses. The reasons
/// for each are in docs/mac/modules/core.md.
public struct EngineSettings: Sendable {
    // Models
    public var talkerModel = "claude-haiku-5-5"
    public var talkerEffort: Effort? = .low
    public var talkerThinking: ThinkingMode = .disabled
    public var talkerMaxTokens = 250
    public var thinkerModel = "claude-sonnet-5-5"
    public var thinkerEffort: Effort? = .medium
    public var thinkerThinking: ThinkingMode = .adaptive
    public var thinkerMaxTokens = 8000
    /// The board's drawer: nil runs it on the thinker's model and effort.
    public var drawerModel: String?
    public var drawerEffort: Effort?

    /// The drawer's model and effort in use: its own, else the thinker's.
    public var drawerModelInUse: String { drawerModel ?? thinkerModel }
    public var drawerEffortInUse: Effort? { drawerModel == nil ? thinkerEffort : drawerEffort }
    /// How the drawer is asked: at most this many draws a session, one at a time, each given up after
    /// `deadline` seconds, its reply held to `maxTokens`. The 13 Nov measurements: 3.3 s median a figure, a few cents each.
    public var drawer = DrawerSettings()
    /// The most a board repair may write. Nil: the short cap of one tag. A talker that reasons anyway has its roomy cap here, since it
    /// is asked for thinking off and can't (`InterviewEngine.repairMaxTokens`).
    public var repairMaxTokens: Int?

    /// Where the interviewer's voice comes out; headphones allow quicker barge-in.
    public var outputRoute: OutputRoute = .unknown

    /// How often the engine re-checks its timers.
    public var tickInterval: TimeInterval = 0.25
    /// The first line waits for the ears' room measurement (2 s after 0.25 s of settling) at
    /// most this long after the microphone starts, in case no measurement comes.
    public var roomWaitLimit: TimeInterval = 3

    public var turnPolicy = TurnPolicy()
    public var bargeIn = BargeInPolicy()
    /// Start the talker at a confident pause, before end of turn is declared.
    public var speculativeStart = true
    /// How long end of turn waits for the re-decoded transcript before using the partial.
    public var transcriptWait: TimeInterval = 0.5
    /// How close a transcript's end must be to the pause to count as covering it.
    public var transcriptTolerance: TimeInterval = 0.15
    /// Short turns that are probably noise turned into words are dropped.
    public var noiseFilter = NoiseFilter()
    /// On speakers, the interviewer's own voice that came back as a turn is dropped.
    public var echoFilter = EchoFilter()
    /// Push-to-talk: the candidate holds a key while speaking (`InterviewEngine.setTalkHeld`).
    /// A turn then ends when the key is released, not at a pause.
    public var pushToTalk = false

    public var silence = SilenceSettings()
    public var backchannel = BackchannelSettings()
    public var cutIn = CutInSettings()
    public var thinkerSchedule = ThinkerSchedule()
    /// Interviews run the candidate's settled code on every test without showing it.
    public var quietChecks = QuietCheckSettings()
    public var timeLimits = TimeLimitSettings()
    public var stall = StallSettings()
    public var outputFilter = OutputFilter.Settings()
    /// When the talker's phase requests are refused.
    public var phaseGuards = PhaseGuardSettings()
    /// A reply that repeats a recent line is treated as `[WAIT]`.
    public var repetition = RepetitionSettings()
    /// A `[WAIT]` to a turn that asks the interviewer something is asked again, once
    ///.
    public var directQuestions = DirectQuestionSettings()
    /// A Socratic lesson's or help's lost switch, silence hold, standing requests and question backstop
    /// (`InterviewEngine+Lost.swift`). The engine applies it to Learn and help, never to a walkthrough before Your turn or an
    /// interview.
    public var lost = LostSettings()

    /// Learn: after this many heard replies in a row that explained something (at least
    /// `drawNudgeWords` words) without drawing, the next turn asks the teacher to draw or mark.
    public var drawNudgeAfter = 2
    public var drawNudgeWords = 12
    /// Learn: a teaching reply that wrote no note gets one written for it (`InterviewEngine.askLessonNote`).
    public var lessonNotes = LessonNoteSettings()

    /// The microphone level reaches the snapshot at most this often (the ears already throttle
    /// it; this caps a faster source so the UI isn't flooded with full snapshots).
    public var inputLevelInterval: TimeInterval = 0.05

    /// Lines the engine says without the talker.
    public var lines = StockLines()

    public init() {}

    /// The same settings for a Learn session: longer
    /// spoken turns (a teacher explains a step in up to six sentences, and the full solution when
    /// asked in more), silence left longer before a nudge (thinking is the point), a backchannel
    /// while they explain an approach or code aloud, and a teacher's stock lines. The talker's
    /// model comes from the teacher's role in Settings; the engine's own rules for Learn
    /// (no clock, cut-ins, hints) follow `InterviewConfig.purpose`.
    /// `sql`: a SQL lesson marks one step per sentence, and a reply told to stop at five sentences still ran to six, whose
    /// cut lost the question at its end. So the cap sits above what the prompt asks. The other
    /// lessons ask for up to six sentences when explaining what the learner asked for, and cap at
    /// eight: at five, a design lesson of 12 Nov had 15 of its 21 replies cut, 38 sentences in all,
    /// with a learner who had asked the teacher to explain and drive.
    public mutating func adaptForLearning(sql: Bool = false) {
        // A long explanation (220 words) with a reply's board tags: up to eight cues, and a laser point on each part it
        // names.
        talkerMaxTokens = max(talkerMaxTokens, 1000)
        outputFilter.maxSentences = sql ? 7 : 8
        outputFilter.maxWords = sql ? 110 : 160
        outputFilter.longFormMaxSentences = 10
        outputFilter.longFormMaxWords = 220
        silence.discussionNudgeAfter = 120
        silence.repeatNudgeAfter = 150
        silence.codingNudgeAfter = 240
        silence.testingNudgeAfter = 90
        silence.thinkingTimePause = 150
        backchannel.phases = [.clarify, .approach, .followUps]
        lines = .learn
    }

    /// A walkthrough on top of `adaptForLearning`: the engine calls it itself when the lesson walks (the session can't tell
    /// whether the question has an outline). The second mentor is off until the learner codes, and the stock lines don't ask.
    ///
    /// A stretch is short: one idea in two or three short sentences, about 40 words. The owner's lessons of 3 Dec averaged
    /// 65 words a reply with three or four new ideas in it, too much to take in at once. The cap drops whole sentences, so a
    /// capped stretch ends where a sentence did, and the next carry-on goes on from what was heard. The opening and the recap
    /// get a little more; a short turn of theirs keeps the short answer's caps, three sentences: at two, eight answers to a
    /// curious learner's questions lost the sentence with their point and its board move (13 Dec).
    public mutating func adaptForWalkthrough() {
        thinkerSchedule.enabled = false
        outputFilter.maxSentences = 4
        outputFilter.maxWords = 60
        outputFilter.longFormMaxSentences = 5
        outputFilter.longFormMaxWords = 85
        outputFilter.shortAnswerMaxSentences = 3
        outputFilter.shortAnswerMaxWords = 55
        lines = .walkthrough
    }

    /// A Socratic lesson on top of `adaptForLearning`, which the engine applies itself (help keeps the learning caps): a
    /// reply that explains is cut as a walkthrough's stretch is, at 4 sentences or 60 words, and its closing question is still
    /// said past the cut. Judged Socratic lessons of 3 Dec averaged 4.1 sentences a reply, up to 6, against a walkthrough's 3.
    /// A reply that only asks is short and is never cut.
    public mutating func adaptForSocratic() {
        outputFilter.maxSentences = 4
        outputFilter.maxWords = 60
        outputFilter.keepsClosingQuestion = true
    }

    /// A stepped Socratic lesson on top of `adaptForLearning`, which the engine applies itself as it does the others: a
    /// Socratic lesson's caps, and a walkthrough's for the recap, which says the lesson again (the learning caps would let it run
    /// to ten sentences). The second mentor stays on: it writes each step's deciding question.
    ///
    /// The long caps also hold a step's opening, from its tag on (`OutputFilter.Session.startStretch`). An answer to a short
    /// question of theirs gets three sentences: at two, "Wait, so the sketch is never exact?" lost the counter-example that
    /// answered it (13 Dec, eight answers in one lesson cut to two sentences). The opening greets and states the whole question,
    /// its numbers each with a note, in about a minute: ten sentences or 170 words.
    public mutating func adaptForSteps() {
        adaptForSocratic()
        outputFilter.longFormMaxSentences = 5
        outputFilter.longFormMaxWords = 85
        outputFilter.shortAnswerMaxSentences = 3
        outputFilter.shortAnswerMaxWords = 55
        outputFilter.openingMaxSentences = 10
        outputFilter.openingMaxWords = 170
    }
}

/// The notes fallback writer: a lesson's teaching reply that left no line on the board gets one, from a small call to the
/// talker's model at low effort.
public struct LessonNoteSettings: Sendable, Hashable {
    public var enabled = true
    /// A reply explains when its sentences that aren't questions hold at least this many words ("Yes." or "Any questions so
    /// far?" writes nothing).
    public var minWords = 12
    /// The most words the line is asked for (a term and its meaning, or a sum with its working, fits in eight).
    public var mostWords = 8
    /// A line of a few words in its note tag: a few tokens, with room for a sum's symbols.
    public var maxTokens = 60
    public var effort: Effort = .low

    public init() {}
}

/// The drawer's budget.
public struct DrawerSettings: Sendable, Hashable {
    /// Draws asked in a session, at most.
    public var perSession = 6
    /// Seconds from the draw cue's reading until its figure is given up, and cues waiting for it with it.
    public var deadline: TimeInterval = 15
    /// 1,600 on 13 Nov; a nine-box network on 20 Nov took 1,564, so a bigger figure would have been cut.
    public var maxTokens = 2400

    public init() {}
}

/// When the interviewer breaks a silence.
public struct SilenceSettings: Sendable, Hashable {
    /// Clarify, approach and follow-ups: first nudge after this much silence.
    public var discussionNudgeAfter: TimeInterval = 75
    /// After a nudge, the next one waits this long.
    public var repeatNudgeAfter: TimeInterval = 90
    /// Coding: no typing and no talking for this long.
    public var codingNudgeAfter: TimeInterval = 150
    /// Testing: silence after being asked to trace.
    public var testingNudgeAfter: TimeInterval = 60
    /// Wrap-up: silence after "any questions for me?".
    public var wrapUpNudgeAfter: TimeInterval = 30
    /// "Let me think" pauses the silence timers for this long.
    public var thinkingTimePause: TimeInterval = 90
    /// A reply that is read, not heard (the person talks and reads), counts as still being taken in after its last word is on
    /// screen: its words at this rate, at most `readingCap` seconds. Spoken replies need none: the line ends when it is heard.
    public var readingWordsPerSecond: Double = 3.5
    public var readingCap: TimeInterval = 12
    /// A walkthrough: the beat of silence after a heard line before the teacher carries on by itself. At 1.5 s (3 Dec) the
    /// lesson never paused: a learner hearing a new idea needs a moment with it before the next one.
    public var carryOnAfter: TimeInterval = 3
    /// Added to that beat after a line that put a figure up (made one, or showed more of one), so they can look at it.
    public var carryOnAfterFigure: TimeInterval = 1.5
    /// The longer beat after a line whose last sentence is a question ("Any questions so far?"): silence means go on.
    public var carryOnAfterQuestion: TimeInterval = 5
    /// A lesson's speed (the room's control, 1× the tuned pace): the beats after a stretch and after a figure are divided by
    /// it, down to `carryOnFloor`. The beat after a question isn't: that is the learner's time to think.
    public var lessonSpeed: Double = 1
    public var carryOnFloor: TimeInterval = 1
    /// Carry-ons are asked at most this often, so one that keeps coming back empty can't spin.
    public var carryOnRetry: TimeInterval = 1
    /// A walkthrough's pace: about this long a step, and the opening on the whole `walkOpeningShare` times it. A stretch is about
    /// 24 s (40 words at 150 words a minute, the pauses between sentences, the beat), a step four to six of them, and a
    /// first-time learner stops it with a question or two: judged lessons of 3 Dec ran 1.7 to 3.2 minutes a step after their
    /// opening (median 2.3), and their openings 3.4 to 7 minutes. A step past its share while the lesson as a whole is behind,
    /// or past twice it, is told to leave out a side point. Fourteen steps at this pace come to about forty-five minutes.
    /// At 120 s a step, with the opening no longer than the rest, the order came 2 minutes into every opening and, from the
    /// opening alone, on the three steps after it.
    public var walkStepTarget: TimeInterval = 180
    public var walkOpeningShare: Double = 2
    /// A design lesson's question step is about a minute, two to four stretches: half a step's share.
    public var walkQuestionShare: Double = 0.5
    /// A written step's time for each of its stretches (`InterviewEngine.stepShares`): about a stretch said and taken in.
    public var walkStoryStretch: TimeInterval = 45
    /// A written lesson's steps share at most this much time: their beats' shares are scaled down to fit. Top K's eleven steps of
    /// four to nine beats came to 78 minutes, so no step was ever twice its share and a lesson reached seven of them (13 Dec).
    public var walkStoryLesson: TimeInterval = 2400
    /// A walkthrough is well behind once the steps already done took more than this many times their share: from then on
    /// a step leaves out its side points. Steps vary by about this much on their own, so it takes the learner's questions as
    /// well to get here. Never an explanation cut short: the learner can still ask anything.
    public var walkLessonBehind = 1.75
    /// A walkthrough's "Any questions so far?" is allowed at most once in this many steps, and never on the first.
    public var walkCheckInEvery = 3
    /// A reply being written in the reply box holds the lesson until this long after its last edit (the room reports one at
    /// most every 5 s).
    public var draftHold: TimeInterval = 6
    public init() {}
}

/// A sparse "Okay." or "I see." during long explanations.
public struct BackchannelSettings: Sendable, Hashable {
    public var enabled = true
    public var phases: Set<Phase> = [.clarify, .approach]
    public var minInterval: TimeInterval = 20
    /// The candidate must have been talking at least this long in the current turn.
    public var minTurnLength: TimeInterval = 8
    /// Only at pauses where the turn score is below this (they're mid-thought).
    public var maxScore: Double = 0.5
    /// A beat after the pause starts, so it lands in the gap rather than on top of them.
    public var delayAfterPause: TimeInterval = 0.4
    public init() {}
}

/// Interrupting the candidate.
public struct CutInSettings: Sendable, Hashable {
    /// Silence inside a turn that counts as a breath pause.
    public var breathPause: TimeInterval = 0.3
    /// Minimum thinker confidence to act on a flag.
    public var minConfidence: Double = 0.7
    /// During coding a misunderstanding cut-in interrupts someone who is writing code, so it
    /// needs more certainty than the 0.7 elsewhere (the thinker prompt calls 0.8 "would bet on it").
    public var codingMisunderstandingConfidence: Double = 0.85
    public var minInterval: TimeInterval = 120
    /// The current turn must be at least this long before cutting in (except rambling, below).
    public var minTurnLength: TimeInterval = 3
    /// Rambling means talking this long in one turn.
    public var ramblingTurnLength: TimeInterval = 90
    /// A time-limit cut-in only interrupts turns at least this long.
    public var timeLimitTurnLength: TimeInterval = 20
    /// Silence on both sides that counts as an opening for an unprompted line.
    public var openingSilence: TimeInterval = 2
    /// If the talker lets a time directive pass with [WAIT], how long before asking again.
    public var proactiveRetry: TimeInterval = 15
    public init() {}
}

/// When the thinker runs (the rules are `ThinkerCadence`).
public struct ThinkerSchedule: Sendable, Hashable {
    public var enabled = true
    /// After a candidate turn, wait this long for more before running.
    public var turnDebounce: TimeInterval = 1
    /// A run for candidate turns alone waits until this long after the previous run. Replaying the
    /// first recorded interview, 20 s cut the thinker's runs from 66 to 41 and its estimated cost
    /// for 45 minutes from about $7.13 to $3.52 (docs/mac/modules/core.md § The thinker's cadence).
    public var minTurnInterval: TimeInterval = 20
    /// After the last code edit, wait this long before running.
    public var codeChangeDebounce: TimeInterval = 20
    /// During coding, run at least this often.
    public var codingPeriod: TimeInterval = 60
    /// No run but a stall comes sooner than this after the previous one; 0 is no floor. A Codebase interview sets it
    /// (`codebaseInterview`).
    public var minRunInterval: TimeInterval = 0
    /// A Codebase interview's schedule (20 Nov): a floor of 90 s and a periodic run every 3 minutes. Every
    /// prompt, paste and run asked for a run, 1.7 a minute; the voice's probes and the walkthrough after a paste come from
    /// the engine, not from the notes, so the notes can be a minute or so behind.
    public mutating func codebaseInterview() {
        minRunInterval = 90
        codingPeriod = 180
    }
    public init() {}
}

/// Quiet checks (docs/mac/modules/core.md § Quiet checks).
public struct QuietCheckSettings: Sendable, Hashable {
    public var enabled = true
    /// Code counts as settled after this long without an edit. The editor sends a change at least
    /// every 2 s while they type, and the thinker's code run comes 20 s after the last edit, so a
    /// check that starts here has finished before the thinker looks at the same code.
    public var settleAfter: TimeInterval = 6
    /// The check at the end gives up after this long of real time: it holds up the report.
    public var finalTimeout: TimeInterval = 15
    public init() {}
}

/// Hard time limits, in seconds left.
///
/// `warnAt` and `forceFollowUpsAt` are written for an interview of `referenceMinutes` and scale
/// in proportion to the configured length (`scaled(toMinutes:)`), so a 15-minute interview
/// warns at 3:20 left rather than hearing "ten minutes left" a few minutes in.
public struct TimeLimitSettings: Sendable, Hashable {
    /// The interview length the two limits below are written for.
    public var referenceMinutes: Double = 45
    /// Mention the time if they aren't coding yet.
    public var warnAt: TimeInterval = 600
    /// Move to follow-ups regardless.
    public var forceFollowUpsAt: TimeInterval = 300
    /// After time is up, end anyway if the closing line hasn't happened within this long. Not
    /// scaled: one closing exchange takes the same time in any interview.
    public var timeUpGrace: TimeInterval = 30
    public init() {}

    /// The limits for an interview of `minutes`.
    public func scaled(toMinutes minutes: Double) -> TimeLimitSettings {
        guard referenceMinutes > 0, minutes > 0 else { return self }
        var s = self
        let f = minutes / referenceMinutes
        s.warnAt = warnAt * f
        s.forceFollowUpsAt = forceFollowUpsAt * f
        s.referenceMinutes = minutes
        return s
    }
}

/// The repetition guard (`RepetitionGuard`).
public struct RepetitionSettings: Sendable, Hashable {
    public var enabled = true
    /// How many of the interviewer's latest lines a reply is compared with.
    public var window = 3
    /// Lines with fewer key words than this are never treated as repeats ("Yes, it can.").
    public var minWords = 4
    /// A candidate turn with one of these asks the interviewer to say it again, and a repeat is
    /// then the right answer: the guard is off for the reply. Broad on purpose: a false match
    /// lets one repeat through, a miss answers "could you repeat the question?" with silence.
    public var repeatRequestPhrases = [
        "repeat", "say that again", "say it again", "say again", "come again", "pardon", "didn't catch",
        "didn't quite catch", "did not catch", "didn't hear", "couldn't hear", "could not hear", "didn't get that",
        "did not get that", "didn't get the question", "didn't understand the question", "missed that",
        "missed the question", "missed what you said", "what was the question", "what was that", "what did you say",
        "one more time", "rephrase",
    ]
    /// A whole turn of only one of these ("Sorry?", "What?") asks for a repeat too.
    public var repeatRequestTurns: Set<String> = ["sorry", "what", "huh", "pardon", "sorry what", "pardon me", "excuse me"]
    public init() {}

    /// The candidate asks the interviewer to say it again.
    public func asksForRepeat(_ text: String) -> Bool {
        let key = text.lowercased().replacingOccurrences(of: "’", with: "'").spokenWords.joined(separator: " ")
        return repeatRequestTurns.contains(key) || repeatRequestPhrases.contains { OutputFilter.containsPhrase(key, $0) }
    }
}

/// `[NEED_THINKER]`.
public struct StallSettings: Sendable, Hashable {
    public var minInterval: TimeInterval = 120
    /// Ask the talker again after this long even if the thinker hasn't answered.
    public var timeout: TimeInterval = 15
    public init() {}
}

/// Lines the engine speaks itself, so they can come from the phrase cache instantly.
public struct StockLines: Sendable, Hashable {
    /// Said in turn while the candidate explains. Plain words, not "Mm-hm.": the TTS voices
    /// hum it in a quarter of takes at best and say "men men" or "Amen" otherwise
    ///. Not "Right.", which agrees.
    public var backchannels = ["Okay.", "I see."]
    public var cutInOpener = "Sorry, let me stop you there."
    public var stall = "Hm, let me look at that for a second."
    /// What the stall says its second and third time, so two within a few minutes don't repeat each other (a help session said the
    /// first four times running, 20 Nov 2026).
    public var stallAgain = ["Hm, give me a moment to think about that.", "Hm, one second while I check something."]
    public var discussionNudge = "Take your time. What are you thinking?"
    public var codingNudge = "Talk me through where you are."
    public var testingNudge = "Want to try it on the first example?"
    public var modelError = "Sorry, I missed that. Could you say it again?"
    public var refusal = "Let's get back to the problem. Where were you?"
    public var introFallback = "Hi, thanks for joining. The problem is on your screen. Take a minute to read it, and ask me anything before you start."
    public var timeUpFallback = "We're out of time. Thanks for working through this with me."
    /// Help's opening when the model's reply came to nothing sayable: it has joined their attempt.
    public var helpFallback = "I'm here. Tell me where you're stuck, and we'll start from what you have."
    /// Offered to the talker as the closing line when wrap-up goes quiet (spoken after `[END]`).
    public var closing = "Thanks for your time today, it was good talking with you."
    public init() {}

    /// A mentor's versions of the lines that are an interviewer's (the rest stay).
    public static var learn: StockLines {
        var lines = StockLines()
        lines.discussionNudge = "Take your time. What are you thinking so far?"
        lines.codingNudge = "Where are you with it? Happy to help if you're stuck."
        lines.testingNudge = "Want to try it on the first example together?"
        lines.refusal = "Let's get back to the problem. Where were you?"
        lines.introFallback = "Hi, I'm here to work through this one with you, no clock and no pressure. The problem's on your "
            + "screen. Have a read, and tell me in your own words what it's asking."
        lines.timeUpFallback = "Let's stop there. Good work today; your summary is on its way."
        lines.closing = "Good work today. Your summary is on its way."
        return lines
    }

    /// A walkthrough's lines: the teacher explains, so its own lines ask nothing of the learner.
    public static var walkthrough: StockLines {
        var lines = StockLines.learn
        lines.refusal = "Let's get back to the lesson."
        lines.introFallback = "Hi, I'm here to walk you through this one, step by step. The problem's on your screen. "
            + "Stop me any time with a question."
        return lines
    }

    /// The stall's wording the `number`th time it is said, from zero: the first, then each other in turn.
    public func stallLine(number: Int) -> String {
        let all = [stall] + stallAgain
        return all[number % all.count]
    }

    public var all: [String] {
        backchannels + [cutInOpener, stall] + stallAgain + [discussionNudge, codingNudge, testingNudge, modelError, refusal,
         introFallback, helpFallback, timeUpFallback, closing]
    }
}
