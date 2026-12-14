import Foundation

/// When the engine refuses a phase change the talker asks for (a phase
/// change and the clock). A `[TO_*]` or `[END]` tag is a request: *when* to move on is the model's
/// judgment, but a request that contradicts the clock or the candidate's progress is refused,
/// whatever model is plugged in.
public struct PhaseGuardSettings: Sendable, Hashable {
    /// Off: only the structural rules apply (forward only, not from the intro, no skipping
    /// coding while more than the forced-follow-ups time is left, `[END]` from follow-ups on).
    /// For a scripted talker that follows its script whatever the candidate does (the demo).
    public var enabled = true
    /// `[TO_CODING]` needs this many words of the candidate's own statements since the problem
    /// was presented: questions and bare acknowledgements ("Okay, got it.") don't count. About
    /// a sentence or two of their own on how they'd solve it.
    public var minApproachWords = 15
    /// Lines of their own code (beyond the starter's scaffolding) that mean they're already
    /// coding; `[TO_CODING]` then follows them.
    public var codingLines = 2
    /// `[TO_FOLLOWUPS]` is refused while more than this share of the plan's coding and testing
    /// time is still ahead of the follow-up window, unless the code is shown to work.
    public var followUpsAfterShare = 0.5
    /// An early finisher keeps getting follow-ups until this share of the interview has passed.
    public var earliestCloseShare = 2.0 / 3.0
    /// The candidate says the code is finished ("I'm done", "I think it works"). Each phrase has
    /// to make up a clause of its own (`PhaseGuards.ClausePhrases`): "for the first example that
    /// should work, but the hidden case fails" says nothing of the kind.
    public var donePhrases: [String] = PhaseGuardSettings.defaultDonePhrases
    /// The candidate wants to end the interview ("can we end the interview?", "I have to leave").
    /// Matched the same way, and stricter still: a false positive lifts the guards on `[END]` and
    /// `[TO_WRAPUP]`, so "I want to stop when the two pointers cross" must not count.
    public var stopPhrases: [String] = PhaseGuardSettings.defaultStopPhrases
    /// A lesson only: the learner says goodbye or that they're stopping ("Bye for now", "I think I need to stop here"). It lets
    /// a lesson's `[END]` through. Not in an interview, where "stop here" can pause a trace.
    public var goodbyePhrases: [String] = PhaseGuardSettings.defaultGoodbyePhrases

    /// About their code, not an answer to the interviewer: "That works." and "That should work."
    /// also answer "Could you assume k is positive?", so they aren't here.
    public static let defaultDonePhrases = [
        "i'm done", "i am done", "i'm all done", "all done", "i think i'm done", "i think i am done", "i'm done here",
        "i think i'm done here", "i'm finished", "i am finished", "i think i'm finished", "i've finished",
        "i have finished", "i'm done coding", "done coding", "finished coding", "i'm done with the code",
        "i'm done with the coding", "that's my solution", "that's my final solution", "that's my final answer",
        "this is my solution", "this is my final solution", "it works", "this works", "i think it works",
        "i think this works", "i think that works", "it should work", "this should work", "i think it should work",
        "that should be it", "it looks correct", "this looks correct", "the code looks correct", "i think it's correct",
        "i think this is correct", "i think the code is correct", "it's done", "it's finished", "the code is done",
        "the code is finished", "i'm happy with it", "i'm happy with this", "i'm happy with the code",
        "i'm ready to test", "i'm ready to test it", "i'm ready for testing",
    ]

    /// Ending the interview or the call, stopping for the day, or having to leave. "Can we stop
    /// here?" isn't one: in coding and testing it is how a trace pauses ("can we stop here? the
    /// rest is the same"), and a weak talker that took it for the end would be believed. A
    /// candidate who does mean it says so when the interviewer checks, or presses End.
    public static let defaultStopPhrases: [String] = {
        let asks = ["can we", "could we", "may we", "let's", "let us", "is it okay if we", "would it be okay if we",
                    "do you mind if we", "would you mind if we"]
        // Not a bare "wrap up": "let's wrap up" can close a trace as easily as the interview.
        let today = ["stop for today", "stop here for today", "end for today", "end it for today", "finish for today",
                     "call it a day"]
        let ending = ["stop the interview", "end the interview", "finish the interview", "end this interview",
                      "stop this interview", "end the call", "stop the call", "end this call", "leave the call",
                      "leave the interview", "wrap up the interview", "end the session", "stop the session",
                      "finish the session", "end this session", "stop this session"]
        let interview = ending + ending.map { $0 + " here" }
        let wants = ["can i", "could i", "i'd like to", "i would like to", "i want to", "i need to", "i have to",
                     "we should", "we can"]
        let leaving = ["i have to", "i need to", "i've got to", "i got to", "i gotta", "i must", "i'll have to",
                       "i'm going to have to", "i'm gonna have to"]
        let leave = ["leave", "go", "drop off", "hop off", "head out", "log off", "jump off"]
        var all = asks.flatMap { a in (today + interview).map { a + " " + $0 } }
        all += wants.flatMap { w in interview.map { w + " " + $0 } } + interview
        all += leaving.flatMap { l in leave.map { l + " " + $0 } }
        all += ["that's all for today", "that's it for today", "call it a day", "that's all i have time for"]
        return all
    }()

    public static let defaultGoodbyePhrases = [
        "bye", "bye bye", "bye for now", "goodbye", "good bye", "see you", "see you next time", "see you later",
        "talk to you later", "until next time", "i need to stop here", "i have to stop here", "i'll stop here",
        "i will stop here", "i'll stop there",
        "i think i need to stop here", "i think i'll stop here", "that's enough for today", "that's enough for now",
        "that's all for now", "let's pick this up next time", "let's pick it up next time",
        "we ran out of time", "ran out of time", "pick up next time", "pick it up next time", "pick that up next time",
        "to pick up next time", "leave the rest for next time", "let's wrap up", "let's wrap up here", "i'd like to wrap up",
        "i'm fine to wrap up", "i'm happy to wrap up", "i'm ready to wrap up", "i'm good to wrap up", "i'm okay to wrap up",
    ]

    public init() {}
}

/// What the guards know when a request arrives: the clock, the plan and the candidate's
/// progress, all computed by the engine from facts (no model output).
struct PhaseFacts {
    var phase: Phase
    var elapsed: TimeInterval
    var total: TimeInterval
    var phaseStartedAt: TimeInterval
    /// The time plan, scaled to the interview's length (minutes per phase).
    var plan: TimePlan
    /// The hard limits, scaled to the interview's length (seconds left).
    var timeLimits: TimeLimitSettings
    /// Words of the candidate's own statements since the problem was presented, before coding.
    var approachWords = 0
    /// Lines of their own code in the editor (`OwnCode`).
    var codeLinesWritten = 0
    var lastRun: RunResult?
    /// The last run was of the code that is in the editor now.
    var lastRunIsOfCurrentCode = false
    /// The candidate has said the code is finished (from coding on), and hasn't changed it since.
    var saidDone = false
    /// Candidate turns during testing, the one being answered included.
    var testingTurns = 0
    /// The candidate's latest words ask to end the interview.
    var askedToStop = false
    /// A lesson: the learner's latest words say goodbye or that they're stopping (`goodbyePhrases`).
    var saidGoodbye = false
    var timeUp = false
    /// Learn: nothing is decided by the clock. Moves follow the work alone, and closing is
    /// open from follow-ups on (`PhaseGuards.verdict`).
    var untimed = false
    /// Help on a card or a story: no code, no tests and no board, so nothing to wait for before closing (`PhaseGuards.untimedVerdict`).
    var talkOnly = false
    /// Help: the teacher was asked for, and leaves when they say so, at any stage after the opening (`PhaseGuards.verdict`).
    var helping = false
    /// System design: the board stands in for the code, and nothing runs (`PhaseGuards.designVerdict`).
    var designing = false
    /// System design: they have drawn something.
    var hasDrawn = false
    /// A walkthrough: the lesson's steps move the stage, not the tags (`PhaseGuards.walkVerdict`).
    var walking = false
    /// A walkthrough: the recap has been heard, or the reply being judged opens it.
    var atRecap = false

    var left: TimeInterval { total - elapsed }
    /// A run of the code in the editor now didn't pass. A runner failure says nothing about
    /// the code, so it doesn't count.
    var currentCodeFails: Bool {
        guard lastRunIsOfCurrentCode, let run = lastRun else { return false }
        return !run.passedEveryTest && run.status != .unavailable && run.status != .internalError
    }
    var phaseElapsed: TimeInterval { elapsed - phaseStartedAt }
    func budget(_ phase: Phase) -> TimeInterval { plan.minutes(for: phase) * 60 }
    /// The planned follow-up and wrap-up time at the end of the interview.
    var closingWindow: TimeInterval { budget(.followUps) + budget(.wrapUp) }
}

/// The engine's answer to a phase request.
enum PhaseVerdict: Equatable {
    case accept
    /// Not a move at all (the current phase again, backwards, or during the intro): dropped
    /// without comment, and the rest of the reply is spoken.
    case ignore
    /// Too early: the phase stays, and the talker is told why.
    case refuse(String)
}

/// The rules themselves, as a pure value so every threshold is unit-tested on its own.
struct PhaseGuards {
    let settings: PhaseGuardSettings
    private let done: ClausePhrases
    private let stop: ClausePhrases
    private let goodbye: ClausePhrases
    /// The interviewer's and candidate's names, which are small talk too ("Hi Sam, I'm Alex.").
    private let names: Set<String>

    init(settings: PhaseGuardSettings, names: [String] = []) {
        self.settings = settings
        done = ClausePhrases(settings.donePhrases, contrastVoids: true, questionsCount: false)
        stop = ClausePhrases(settings.stopPhrases, contrastVoids: false, questionsCount: true)
        goodbye = ClausePhrases(settings.goodbyePhrases, contrastVoids: true, questionsCount: false)
        self.names = Set(names.flatMap { $0.lowercased().spokenWords })
    }

    func verdict(for tag: ControlTag, _ f: PhaseFacts) -> PhaseVerdict {
        // A move or [END] opening the greeting is a slip, and the model's next words are often it
        // correcting itself out loud ("No. Intro phase: stay in intro."). Refusing drops the reply
        // and asks once more; ignoring it would let the correction be spoken (18 Nov trial).
        if f.phase == .intro, tag.targetPhase != nil || tag == .end { return .refuse(Self.stillOpening) }
        guard f.phase >= .clarify, f.phase < .ended else { return .ignore }
        // Help has no work to judge before it lets them go: an opening [END] closes the session at any stage.
        if f.helping, tag == .end { return .accept }
        if f.walking { return walkVerdict(for: tag, f) }
        if f.designing { return designVerdict(for: tag, f) }
        if f.untimed { return untimedVerdict(for: tag, f) }
        if tag == .end { return endVerdict(f) }
        guard let target = tag.targetPhase else { return .ignore }
        guard target > f.phase else { return .ignore }
        // Structural, guards or not: coding can't be skipped while there is time to do it. Code
        // written during the approach is coding done early, not skipped.
        if f.phase < .coding && target > .coding && f.left > f.timeLimits.forceFollowUpsAt
            && f.codeLinesWritten < settings.codingLines
            && !(settings.enabled && target == .wrapUp && f.askedToStop) {
            return .refuse("they haven't written the code yet")
        }
        guard settings.enabled else { return .accept }
        switch target {
        case .coding:
            // Worded so it can't contradict the transcript: the count misses some ways of
            // describing an approach, and a good model told "they haven't said how they'd solve
            // it" right after they did would ask for what it was just given.
            return codingAllowed(f) ? .accept : .refuse(Self.approachNotTalkedThrough)
        case .testing:
            return testingAllowed(f) ? .accept : .refuse("there's no code in the editor yet")
        case .followUps:
            return followUpsAllowed(f) ? .accept : .refuse("\(Self.clock(f.left)) are left and \(Self.runState(f))")
        case .wrapUp:
            return closingAllowed(f) ? .accept : .refuse("\(Self.clock(f.left)) are left, which is too early to close")
        default:
            return .accept
        }
    }

    /// Learn's rules: the same evidence of work as an interview's, without the clock. Coding
    /// can be skipped only when the learner asks to stop; follow-ups open once the code works or
    /// they say it's done; closing (and `[END]`) opens from follow-ups on, or when they ask to
    /// stop. Nothing is timed, so nothing is refused for being early on the clock.
    private func untimedVerdict(for tag: ControlTag, _ f: PhaseFacts) -> PhaseVerdict {
        // A card or a story has no work to judge: when they are done with the teacher, closing is theirs to ask for.
        if f.talkOnly, tag == .end || (tag == .toWrapUp && f.phase < .wrapUp) { return .accept }
        if tag == .end {
            if f.phase >= .followUps || f.askedToStop { return .accept }
            return .refuse(Self.notFinished)
        }
        guard let target = tag.targetPhase else { return .ignore }
        guard target > f.phase else { return .ignore }
        if f.phase < .coding && target > .coding && f.codeLinesWritten < settings.codingLines
            && !(target == .wrapUp && f.askedToStop) {
            return .refuse("they haven't written the code yet")
        }
        guard settings.enabled else { return .accept }
        switch target {
        case .coding:
            return codingAllowed(f) ? .accept : .refuse(Self.approachNotTalkedThrough)
        case .testing:
            return testingAllowed(f) ? .accept : .refuse("there's no code in the editor yet")
        case .followUps:
            return followUpsAllowed(f) ? .accept : .refuse(Self.runState(f))
        case .wrapUp:
            return closingAllowed(f) ? .accept : .refuse(Self.notFinished)
        default:
            return .accept
        }
    }

    /// System design: the same evidence of work, with the board in place of the code. The first
    /// picture can't be skipped while there's time for it, the deep dive needs something to go deep
    /// on, and trade-offs open once the deep dive has had a real go or the clock says so. In Learn
    /// nothing is decided by the clock.
    private func designVerdict(for tag: ControlTag, _ f: PhaseFacts) -> PhaseVerdict {
        if tag == .end {
            if f.untimed { return f.phase >= .followUps || f.askedToStop ? .accept : .refuse(Self.designNotFinished) }
            return endVerdict(f)
        }
        guard let target = tag.targetPhase, target > f.phase else { return .ignore }
        if f.phase < .coding, target > .coding, !designDescribed(f), f.untimed || f.left > f.timeLimits.forceFollowUpsAt,
           !(target == .wrapUp && f.askedToStop) {
            return .refuse("they haven't drawn or described a design yet")
        }
        guard settings.enabled else { return .accept }
        switch target {
        case .coding:
            return designStartAllowed(f) ? .accept : .refuse(Self.requirementsNotTalkedThrough)
        case .testing:
            return deepDiveAllowed(f) ? .accept : .refuse("they haven't drawn or described a design yet")
        case .followUps:
            return tradeoffsAllowed(f) ? .accept : .refuse("the deep dive has only just started")
        case .wrapUp:
            return closingAllowed(f) ? .accept : .refuse(f.untimed ? Self.designNotFinished : "\(Self.clock(f.left)) are left, which is too early to close")
        default:
            return .accept
        }
    }

    /// A walkthrough's rules: the step in code is the stage, so a move tag is refused. `[END]` closes the lesson once its
    /// recap is reached, or when they ask to stop.
    private func walkVerdict(for tag: ControlTag, _ f: PhaseFacts) -> PhaseVerdict {
        if tag == .end { return f.atRecap || f.askedToStop || f.saidGoodbye ? .accept : .refuse(Self.lessonNotOver) }
        return tag.targetPhase == nil ? .ignore : .refuse(Self.walkMovesBySteps)
    }

    static let lessonNotOver = "the lesson isn't over: it hasn't reached its recap, and they haven't asked to stop or said "
        + "goodbye. Carry on with the lesson; don't ask them where to go next"
    static let walkMovesBySteps = "a walkthrough moves by its steps, not by stages: open a new step with its step tag instead"

    static let designNotFinished = "they haven't finished the design yet (a whole picture, or asking to stop)"
    static let requirementsNotTalkedThrough = "they haven't talked through what it must do yet"

    /// They have drawn something, or said enough in their own words to count as a design.
    func designDescribed(_ f: PhaseFacts) -> Bool {
        f.hasDrawn || f.approachWords >= settings.minApproachWords * 2
    }

    func designStartAllowed(_ f: PhaseFacts) -> Bool {
        let words = f.approachWords >= settings.minApproachWords || f.hasDrawn
        if f.untimed { return words }
        return words || (f.phase == .approach && f.phaseElapsed > f.budget(.approach)) || f.left <= f.timeLimits.warnAt
    }

    func deepDiveAllowed(_ f: PhaseFacts) -> Bool {
        if f.untimed { return designDescribed(f) }
        return designDescribed(f) || (f.phase == .coding && f.phaseElapsed > f.budget(.coding)) || f.left <= f.timeLimits.forceFollowUpsAt
    }

    /// How many turns of theirs count as a real go at the deep dive.
    static let deepDiveTurns = 4

    /// A real go at the deep dive is its turns and, timed, half its time: a strong candidate's four quick turns took an interview
    /// to trade-offs with twenty minutes left, and they ran out of things to ask (13 Dec).
    func tradeoffsAllowed(_ f: PhaseFacts) -> Bool {
        let turns = f.testingTurns >= Self.deepDiveTurns
        if f.untimed { return turns || f.askedToStop }
        let deepDiveHad = f.phase != .testing || f.phaseElapsed >= f.budget(.testing) / 2
        return (turns && deepDiveHad) || f.askedToStop || f.timeUp || f.elapsed >= followUpsOpenAt(f)
    }

    /// Why Learn refuses an early close.
    static let notFinished = "they haven't finished the problem yet (code that works, or asking to stop)"

    /// `[END]`: always in wrap-up and once time is up; before that only when closing is
    /// allowed from follow-ups on, or when the candidate asked to stop.
    private func endVerdict(_ f: PhaseFacts) -> PhaseVerdict {
        if f.phase == .wrapUp || f.timeUp || f.left <= f.budget(.wrapUp) { return .accept }
        guard settings.enabled else {
            return f.phase >= .followUps ? .accept : .refuse("the interview isn't over: \(Self.clock(f.left)) are left")
        }
        if f.askedToStop { return .accept }
        if f.phase < .followUps { return .refuse("the interview isn't over: \(Self.clock(f.left)) are left") }
        return closingAllowed(f) ? .accept : .refuse("\(Self.clock(f.left)) are left, which is too early to close")
    }

    /// They've described an approach, or they're already writing code, or the engine itself
    /// is asking for the move (the approach is over budget, or the time warning is due).
    func codingAllowed(_ f: PhaseFacts) -> Bool {
        let words = f.approachWords >= settings.minApproachWords || f.codeLinesWritten >= settings.codingLines
        if f.untimed { return words }
        return words || (f.phase == .approach && f.phaseElapsed > f.budget(.approach)) || f.left <= f.timeLimits.warnAt
    }

    /// There is code to test, or coding is over budget (its directive asks for the move), or
    /// follow-ups are about to be forced anyway.
    func testingAllowed(_ f: PhaseFacts) -> Bool {
        if f.untimed { return f.codeLinesWritten >= 1 }
        return f.codeLinesWritten >= 1 || (f.phase == .coding && f.phaseElapsed > f.budget(.coding))
            || f.left <= f.timeLimits.forceFollowUpsAt
    }

    /// Follow-ups may start once the code is shown to work, the candidate says it's finished
    /// and has had a turn in testing, or the clock says so.
    func followUpsAllowed(_ f: PhaseFacts) -> Bool {
        let earned = f.lastRun?.passedEveryTest == true || doneStands(f) || f.askedToStop
        if f.untimed { return earned }
        return earned || f.timeUp || f.elapsed >= followUpsOpenAt(f)
    }

    /// "I'm done" stands in for a passing run when there's no run of the current code to go by
    /// (they traced it by hand, haven't run it, or the runner failed). It doesn't overrule a run
    /// of that code that failed: the failing case is what testing is for. Said while coding, it
    /// is what starts testing, so it counts once they have had a turn there; an edit withdraws it.
    func doneStands(_ f: PhaseFacts) -> Bool {
        f.saidDone && f.testingTurns > 0 && !f.currentCodeFails
    }

    /// When the clock alone opens follow-ups: no more than `followUpsAfterShare` of the plan's
    /// coding and testing time is left before the follow-up and wrap-up window.
    func followUpsOpenAt(_ f: PhaseFacts) -> TimeInterval {
        f.total - f.closingWindow - settings.followUpsAfterShare * (f.budget(.coding) + f.budget(.testing))
    }

    /// Wrap-up may come when only the follow-up and wrap-up budgets are left, when the candidate
    /// asked to stop, or once follow-ups have had their time. A design interview's trade-offs are part of the design, not a
    /// coda: there wrap-up comes only with its own budget left (`closeOpensAt`).
    func closingAllowed(_ f: PhaseFacts) -> Bool {
        if f.untimed { return f.askedToStop || f.phase >= .followUps || f.lastRun?.passedEveryTest == true }
        if f.timeUp || f.askedToStop || f.left <= (f.designing ? designCloseWindow(f) : f.closingWindow) { return true }
        return f.phase >= .followUps && f.elapsed >= closeOpensAt(f)
    }

    /// A design interview may close in its last five minutes, or its wrap-up's budget when that is more. At wrap-up's budget
    /// alone, interviewers closing with two to six minutes left were refused up to eight times and said a stock line instead of
    /// their goodbye (13 Dec).
    static let designClosesWithin: TimeInterval = 300

    func designCloseWindow(_ f: PhaseFacts) -> TimeInterval { max(f.budget(.wrapUp), Self.designClosesWithin) }

    /// In follow-ups: the time from which closing is allowed. Follow-ups get at least their
    /// budget, and an early finisher keeps getting them until `earliestCloseShare` of the
    /// interview has passed (never later than the planned follow-up window).
    ///
    /// A design interview keeps its trade-offs until its close window (`designCloseWindow`): a candidate who reached them early was
    /// told "we're about out of time" with 11 minutes left, and another's interview ended at 31 of 45 (13 Dec). The interview's
    /// probes and wrong roads fill the time.
    func closeOpensAt(_ f: PhaseFacts) -> TimeInterval {
        if f.designing { return f.total - designCloseWindow(f) }
        let start = f.phase == .followUps ? f.phaseStartedAt : f.elapsed
        return min(f.total - f.closingWindow, max(start + f.budget(.followUps), settings.earliestCloseShare * f.total))
    }

    /// How long the current phase may run before the engine says it's over budget: the plan's
    /// budget, stretched for testing until follow-ups are allowed and for follow-ups until
    /// closing is, so the engine never tells the talker to move on and then refuses the move.
    func effectiveBudget(_ f: PhaseFacts) -> TimeInterval {
        let nominal = f.budget(f.phase)
        guard settings.enabled, !f.untimed else { return nominal }
        switch f.phase {
        case .testing where f.designing:
            return tradeoffsAllowed(f) ? nominal : max(nominal, followUpsOpenAt(f) - f.phaseStartedAt)
        case .testing where !followUpsAllowed(f):
            return max(nominal, followUpsOpenAt(f) - f.phaseStartedAt)
        case .followUps:
            return max(nominal, closeOpensAt(f) - f.phaseStartedAt)
        default:
            return nominal
        }
    }

    /// One line for the talker's live state when the phase's usual next move would be refused
    /// right now, so a good model doesn't ask for it (nil when it would be accepted).
    func note(_ f: PhaseFacts) -> String? {
        guard settings.enabled, !f.walking else { return nil }
        if f.designing { return designNote(f) }
        if f.untimed { return untimedNote(f) }
        let clock = Self.clock
        switch f.phase {
        case .clarify, .approach:
            guard !codingAllowed(f) else { return nil }
            return "Not yet: [TO_CODING]. The approach hasn't been talked through yet: ask how they'd solve it, or "
                + "probe the idea they have. It's accepted once they've described it or started writing code."
        case .coding:
            guard !testingAllowed(f) else { return nil }
            return "Not yet: [TO_TESTING]. There's no code in the editor yet."
        case .testing:
            guard !followUpsAllowed(f) else { return nil }
            return "Not yet: [TO_FOLLOWUPS]. \(Self.runState(f).capitalizingFirstLetter()); it's accepted once every "
                + "test passes, once they say they're done (unless a run of their current code fails), or from "
                + "\(clock(followUpsOpenAt(f)))."
        case .followUps:
            guard !closingAllowed(f) else { return nil }
            return "Not yet: [TO_WRAPUP] or [END]. It's too early to close; keep asking follow-ups (a variant, "
                + "a different constraint, scale, trade-offs). Accepted from \(clock(closeOpensAt(f))), or if they ask to stop."
        default:
            return nil
        }
    }

    /// System design's "Not yet:" lines.
    private func designNote(_ f: PhaseFacts) -> String? {
        switch f.phase {
        case .clarify, .approach:
            guard !designStartAllowed(f) else { return nil }
            return "Not yet: [TO_DESIGN]. They haven't talked through what it must do yet: ask what they'd want to pin down."
        case .coding:
            guard !deepDiveAllowed(f) else { return nil }
            return "Not yet: [TO_DEEP_DIVE]. There's no design on the board or in words yet."
        case .testing:
            guard !tradeoffsAllowed(f) else { return nil }
            return "Not yet: [TO_TRADEOFFS]. Keep pushing on the design; it's accepted after a few more of their answers"
                + (f.untimed ? "." : ", or from \(Self.clock(followUpsOpenAt(f))).")
        case .followUps:
            guard !closingAllowed(f) else { return nil }
            return "Not yet: [TO_WRAPUP] or [END]. It's too early to close; keep asking what breaks first, a changed "
                + "constraint, or what they'd build next." + (f.untimed ? "" : " Accepted from \(Self.clock(closeOpensAt(f))), or if they ask to stop.")
        default:
            return nil
        }
    }

    /// Learn's "Not yet:" lines: the same moves, with no times in them.
    private func untimedNote(_ f: PhaseFacts) -> String? {
        switch f.phase {
        case .clarify, .approach:
            guard !codingAllowed(f) else { return nil }
            return "Not yet: [TO_CODING]. They haven't talked through an approach yet: keep building the idea with "
                + "them. It's accepted once they've described it or started writing code."
        case .coding:
            guard !testingAllowed(f) else { return nil }
            return "Not yet: [TO_TESTING]. There's no code in the editor yet."
        case .testing:
            guard !followUpsAllowed(f) else { return nil }
            return "Not yet: [TO_FOLLOWUPS]. \(Self.runState(f).capitalizingFirstLetter()); it's accepted once every "
                + "test passes or they say they're done (unless a run of their current code fails)."
        default:
            return nil
        }
    }

    /// "the last run passed 20 of 23 tests", for refusals.
    static func runState(_ f: PhaseFacts) -> String {
        guard let run = f.lastRun else { return "they haven't run the tests yet" }
        switch run.status {
        case .compileError: return "their last run \(RunWording(run).verb)"
        case .unavailable, .internalError: return "their last run didn't run"
        default: return "their last run passed \(run.passedCount) of \(run.cases.count) tests"
        }
    }

    static func clock(_ seconds: TimeInterval) -> String { DossierRenderer.clock(max(0, seconds)) }

    /// Why `[TO_CODING]` is refused.
    static let stillOpening = "this is the opening: greet them and present the problem first"
    static let approachNotTalkedThrough = "the approach hasn't been talked through yet"

    // MARK: - Reading the candidate's words

    /// The candidate says the code is finished: a done phrase as a clause of its own, not a
    /// question, and not turned by a later "but", "if" or "actually" (`ClausePhrases`).
    func saysDone(_ text: String) -> Bool { done.isSaid(in: text) }

    /// The candidate asks to end the interview: a stop phrase as a clause of its own.
    func asksToStop(_ text: String) -> Bool { stop.isSaid(in: text) }

    /// A lesson's learner says goodbye or that they're stopping (`goodbyePhrases`).
    func saysGoodbye(_ text: String) -> Bool {
        goodbye.isSaid(in: text) || Self.sentences(text).contains { sentence in
            sentence.clauses.contains { clause in
                let core = Self.core(clause)
                return Self.goodbyeEndings.contains { core.count >= $0.count && Array(core.suffix($0.count)) == $0 }
            }
        }
    }

    /// A goodbye that ends a longer clause: "Let's leave the viral video as the one to pick up next time." (13 Dec, a learner's
    /// last words, refused as no goodbye). Only endings that close a session; "for next time" alone also defers one topic.
    static let goodbyeEndings: [[String]] = ["pick up next time", "pick it up next time", "pick that up next time", "out of time",
        "i'll stop there", "i'll stop here", "let's stop there", "let's stop here", "we can stop there", "we can stop here", "before we finish"]
        .map { $0.split(separator: " ").map(String.init) }

    /// Words of the candidate's own account of how they'd solve it. Counted: statements, the
    /// statement in a tag question ("That's linear, right?"), and a proposal asked as a question
    /// ("Could I keep a set of the values I've seen?"). Not counted: other questions ("Can it be
    /// empty?", "Can I assume it's sorted?"), and sentences made only of acknowledgements and
    /// small talk ("Okay, got it, thanks.", "Nice to meet you too.", "Let me read through the
    /// problem first."). A floor, not a judge: whether the approach holds up is the talker's call.
    static func statementWords(_ text: String, names: Set<String> = []) -> Int {
        sentences(text).reduce(0) { count, s in
            let words = s.words
            guard !words.allSatisfy({ smallTalkWords.contains($0) || names.contains($0) }) else { return count }
            guard s.isQuestion else { return count + words.count }
            if s.clauses.count > 1, let tag = s.clauses.last, tagQuestions.contains(tag.joined(separator: " ")) {
                return count + words.count - tag.count
            }
            return proposes(words) ? count + words.count : count
        }
    }

    /// `statementWords` with this interview's names as small talk.
    func statementWords(_ text: String) -> Int { Self.statementWords(text, names: names) }

    /// A question that puts forward their own idea ("Could I keep a set…?", "What if I sort it
    /// first?"), not a clarifying question in the same form ("Can I assume it's sorted?", "Can we
    /// have duplicates?", "Should I return -1?") or a request to start ("Can I start coding?").
    static func proposes(_ question: [String]) -> Bool {
        let words = strippingLeadingFillers(question)
        guard let opener = proposalOpeners.first(where: words.starts(with:)) else { return false }
        guard let next = words.dropFirst(opener.count).first else { return false }
        return !nonProposalVerbs.contains(next)
    }

    /// A sentence of the candidate's, as clauses of lower-cased words.
    struct Sentence: Equatable {
        var clauses: [[String]]
        var isQuestion: Bool
        var words: [String] { clauses.flatMap { $0 } }
    }

    /// The candidate's words as sentences of clauses. Sentences end at `.`, `!`, `?`, `…` or a
    /// newline; clauses also at `,`, `;`, `:`, a bracket or a dash, and before a conjunction or
    /// a subordinating word (`clauseOpeners`), which opens the next clause. Text without
    /// punctuation (a streaming partial) is one sentence.
    static func sentences(_ text: String) -> [Sentence] {
        var out: [Sentence] = []
        var clauses: [[String]] = []
        var clause: [String] = []
        var word = ""
        func endWord() {
            guard !word.isEmpty else { return }
            if clauseOpeners.contains(word) && !clause.isEmpty {
                clauses.append(clause)
                clause = []
            }
            clause.append(word)
            word = ""
        }
        func endClause() {
            endWord()
            if !clause.isEmpty { clauses.append(clause) }
            clause = []
        }
        func endSentence(question: Bool) {
            endClause()
            if !clauses.isEmpty { out.append(Sentence(clauses: clauses, isQuestion: question)) }
            clauses = []
        }
        for ch in text.lowercased() {
            switch ch {
            case "'", "’": word.append("'")
            case _ where ch.isLetter || ch.isNumber: word.append(ch)
            case "?": endSentence(question: true)
            case ".", "!", "…", "\n": endSentence(question: false)
            case ",", ";", ":", "(", ")", "—", "–": endClause()
            default: endWord()
            }
        }
        endSentence(question: false)
        return out
    }

    /// The words of a clause without what can come before or after anything ("okay", "so",
    /// "sorry", "and" before; "now", "please", "today" after), so a phrase matches whatever
    /// surrounds it in speech.
    static func core(_ clause: [String]) -> [String] {
        var words = strippingLeadingFillers(clause)[...]
        while words.count > 1 {
            if words.count > 2, words.suffix(2).elementsEqual(["right", "now"]) {
                words = words.dropLast(2)
            } else if let last = words.last, trailingFillers.contains(last) {
                words = words.dropLast()
            } else {
                break
            }
        }
        return Array(words)
    }

    /// The clause without its leading fillers (always keeping one word).
    static func strippingLeadingFillers(_ clause: [String]) -> [String] {
        var words = clause[...]
        while words.count > 1, let filler = leadingFillers.first(where: { words.starts(with: $0) && words.count > $0.count }) {
            words = words.dropFirst(filler.count)
        }
        return Array(words)
    }

    /// A clause that sets a scene for the rest of its sentence: "once we find a pair, …", "for
    /// the first example, …", "at index three, …". In front of a done or stop phrase it makes
    /// the phrase part of an explanation.
    static func setsAScene(_ clause: [String]) -> Bool {
        guard let first = strippingLeadingFillers(clause).first else { return false }
        return subordinators.contains(first) || scenePrepositions.contains(first)
    }

    /// A clause that makes the one before it conditional: "…, if k is positive", "…, when the
    /// pointers cross". "If that's okay (with you)" and "if you don't mind" are only politeness.
    static func qualifies(_ clause: [String]) -> Bool {
        guard let first = strippingLeadingFillers(clause).first, subordinators.contains(first) else { return false }
        let polite = first == "if" && clause.count <= 6 && clause.contains(where: politeWords.contains)
        return !polite
    }

    /// A phrase said as what the candidate means rather than inside an explanation. It must
    /// make up a clause of its own (`core`), and nothing in its sentence may set a scene for it
    /// before or qualify it after: "I want to stop when the two pointers cross", "once we find
    /// it, we can stop", "I've got to go through every coin once" and "for the first example
    /// that should work" are all about the algorithm. With `contrastVoids`, a later clause of
    /// the turn that turns on it voids it too: "that should work, but the hidden case fails",
    /// "I'm done. Actually, let me check k equal to zero." Questions count only with
    /// `questionsCount` ("can we end the interview?" asks to stop; "it works?" isn't a claim).
    ///
    /// Rejected: matching the phrase anywhere in the words (the first version). "I have to drop
    /// the leftmost element" asked to stop and "that should work, but…" said the code was done.
    struct ClausePhrases {
        let phrases: Set<String>
        let contrastVoids: Bool
        let questionsCount: Bool

        init(_ phrases: [String], contrastVoids: Bool, questionsCount: Bool) {
            // Trimmed like what is said, so "stop for now" in the list matches "stop for now, please".
            self.phrases = Set(phrases.map { PhaseGuards.core($0.split(separator: " ").map(String.init)).joined(separator: " ") })
            self.contrastVoids = contrastVoids
            self.questionsCount = questionsCount
        }

        func isSaid(in text: String) -> Bool {
            let sentences = PhaseGuards.sentences(text)
            for (s, sentence) in sentences.enumerated() {
                let clauses = sentence.clauses
                for (c, clause) in clauses.enumerated() {
                    // The question mark belongs to the last clause: "I'm done, does that look okay?"
                    // still says they're done.
                    guard questionsCount || !sentence.isQuestion || c < clauses.count - 1,
                          phrases.contains(PhaseGuards.core(clause).joined(separator: " "))
                    else { continue }
                    if clauses[..<c].contains(where: PhaseGuards.setsAScene) { continue }
                    if clauses[(c + 1)...].contains(where: PhaseGuards.qualifies) { continue }
                    if contrastVoids {
                        let later = clauses[(c + 1)...] + sentences[(s + 1)...].flatMap(\.clauses)
                        if later.contains(where: PhaseGuards.turnsOn) { continue }
                    }
                    return true
                }
            }
            return false
        }
    }

    /// A clause that takes back what came before it: "but…", "except…", "actually…", "wait…".
    static func turnsOn(_ clause: [String]) -> Bool {
        clause.first.map(contrastWords.contains) ?? false
    }

    // MARK: Word lists

    /// Start a new clause (`sentences`).
    static let clauseOpeners: Set<String> = [
        "and", "but", "because", "since", "except", "unless", "though", "although", "however", "if", "when",
        "whenever", "once", "until", "while",
    ]
    static let subordinators: Set<String> = [
        "if", "when", "whenever", "once", "until", "till", "while", "unless", "before", "after", "where", "whereas",
    ]
    /// Open a clause that places what follows at a point of the algorithm or an example.
    static let scenePrepositions: Set<String> = ["at", "for", "in", "on", "with", "by", "from", "during"]
    static let contrastWords: Set<String> = [
        "but", "except", "unless", "though", "although", "however", "if", "when", "whenever", "once", "until",
        "while", "wait", "hmm", "hm", "actually", "oops", "apart", "still", "just",
    ]
    /// In a short "if" clause, these make it politeness: "if that's okay", "if you don't mind".
    static let politeWords: Set<String> = ["okay", "ok", "alright", "right", "fine", "mind", "possible", "works"]
    /// What can come before anything: "Okay, so I'm done", "Sorry, I have to leave".
    static let leadingFillers: [[String]] = [
        ["i'm", "sorry"], ["i'm", "afraid"], ["all", "right"], ["to", "be", "honest"], ["i", "mean"], ["okay"], ["ok"],
        ["so"], ["yeah"], ["yes"], ["alright"], ["right"], ["um"], ["uh"], ["er"], ["hmm"], ["hm"], ["well"], ["and"],
        ["but"], ["now"], ["then"], ["great"], ["cool"], ["oh"], ["sorry"], ["actually"], ["honestly"],
        ["unfortunately"], ["look"], ["listen"], ["hey"], ["please"],
    ]
    /// What can come after anything: "I'm done now", "I have to leave early today, sorry", "I
    /// have to go right now". Not "right" or "here" on their own: "now I have to go right" moves a
    /// pointer and "so I have to go here" points at the code, so the phrase lists spell out the
    /// "here" they mean ("end the interview here", "I'm done here").
    static let trailingFillers: Set<String> = [
        "now", "please", "already", "finally", "too", "anyway", "today", "early", "sorry", "unfortunately", "actually",
    ]
    /// "…, right?": a statement asking for agreement.
    static let tagQuestions: Set<String> = [
        "right", "correct", "yeah", "yes", "no", "okay", "ok", "does that make sense", "does that work",
        "would that work", "is that okay", "is that right", "is that correct", "does that sound right",
        "does that sound good", "make sense", "sound good", "sound right",
    ]
    static let proposalOpeners: [[String]] = [
        ["could", "i"], ["can", "i"], ["should", "i"], ["could", "we"], ["can", "we"], ["should", "we"],
        ["what", "if", "i"], ["what", "if", "we"], ["how", "about", "using"], ["how", "about", "i"],
        ["how", "about", "we"], ["what", "about", "using"], ["would", "it", "work"], ["would", "it", "be", "okay", "to"],
        ["would", "it", "make", "sense", "to"], ["is", "it", "okay", "if", "i"], ["is", "it", "okay", "to"],
        ["maybe", "i", "could"], ["maybe", "i", "can"], ["i", "could"], ["do", "you", "think", "i", "could"],
    ]
    /// After a proposal opener, these make it a clarifying question or a request to start.
    static let nonProposalVerbs: Set<String> = [
        "assume", "ask", "get", "have", "expect", "clarify", "confirm", "check", "know", "treat", "take", "handle",
        "worry", "care", "consider", "return", "see", "read", "start", "begin", "go", "write", "code", "be",
        "modify", "mutate", "change", "overwrite",
    ]
    /// Acknowledgements, greetings and talk about reading, thinking or having questions: a
    /// sentence made only of these says nothing about an approach ("Thanks, nice to meet you
    /// too.", "Okay, let me read through the problem statement carefully first.", "No, I don't
    /// have any more questions.", "I think I have an idea.").
    static let smallTalkWords: Set<String> = BargeInPolicy.defaultBackchannelWords.union([
        "thanks", "thank", "you", "that", "that's", "makes", "sounds", "good", "great", "perfect", "understood", "so",
        "no", "nope", "fine", "awesome", "nice", "interesting", "hi", "hello", "hey", "meet", "meeting", "glad",
        "pleasure", "too", "having", "me", "i'm", "i'll", "am", "is", "it's", "this", "the", "a", "an", "to", "of",
        "for", "and", "um", "well", "let", "let's", "give", "take", "look", "read", "reading", "through", "over",
        "problem", "statement", "question", "questions", "carefully", "first", "again", "quickly", "quick", "real",
        "second", "sec", "minute", "moment", "think", "about", "morning", "afternoon", "evening", "how", "are",
        "doing", "just", "bit", "little", "here", "ready", "start", "get", "started", "go", "ahead", "be", "will",
        "can", "now", "all", "understand", "clear", "my", "your", "with", "on", "today", "as", "excellent", "excited",
        "there", "have", "any", "more", "don't", "do", "nothing", "else", "idea", "plan",
    ])
}

extension RunResult {
    /// Every test ran and passed. A run with no cases proves nothing.
    public var passedEveryTest: Bool { status == .passed && !cases.isEmpty && passedCount == cases.count }
}
