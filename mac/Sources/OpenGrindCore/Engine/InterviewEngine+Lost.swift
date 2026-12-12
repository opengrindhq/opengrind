import Foundation

/// What the lost switch of a Socratic lesson or help knows (`InterviewEngine+Lost.swift`).
struct LostState: Sendable {
    /// The step or stage the signs are counted in (`InterviewEngine.lostScope`); empty before the first count.
    var scope = ""
    /// The signs counted in it, worded for the log.
    var signals: [String] = []
    /// The switch: the teacher explains and asks nothing, and a question that ends a reply isn't said.
    var on = false
    var onAt: TimeInterval = 0
    /// Learner turns counted, and their count when the switch came on and when the stuck flag last counted.
    var turns = 0
    var turnsAtOn = 0
    var stuckCountedAt = -1
    /// The learner turn counted last, so a request that answers it counts it once: a speculative request counts its turn
    /// before the transcript has it. Cleared by a heard teacher line.
    var lastTurn: String?
    /// How many times they asked to be taught rather than asked, and whether they asked the teacher to do the sums. Both
    /// hold for the rest of the session.
    var teachRequests = 0
    var doesTheMath = false
    /// Heard replies in a row that ended on a question (the backstop), and how many questions are still exempt from that
    /// count. A stepped lesson sets it as a step opens (`stepOpened`): the deciding question and its one follow-up.
    var questionsInARow = 0
    var exemptQuestions = 0
    /// The teacher asked, and they haven't spoken, typed or drawn since.
    var wait: LostWait?
}

/// A wait after a teacher's question.
struct LostWait: Sendable {
    /// When the question was heard.
    var since: TimeInterval
    /// Its long silence was counted as a sign.
    var silenceCounted = false
    /// The first silence nudge gave the answer.
    var answered = false
    /// A second long silence holds the lesson: no more nudges until they speak, type or draw.
    var held = false
}

/// What a change to the lost state logs.
enum LostChange: Equatable {
    case switched(on: Bool, why: String)
    case note(String)
}

/// The lost switch, the silence hold, the standing requests and the question backstop of a Socratic lesson and of help. The
/// prompts said all of this and the teacher kept asking (85 to 100% of the replies of real lessons ended on a question), so
/// the engine counts the signs and tells it (`LostSettings`).
///
/// - Two signs in one step (one stage when the lesson has no steps) turn the switch on: a turn that says they don't follow,
///   a long silence after a teacher's question, the second mentor's stuck flag (not in help or Your turn). While on, every
///   request is told to explain and ask nothing, and a question that ends a reply isn't said. A right answer (the second mentor records one), a question
///   of their own, or the next step or stage turns it off.
/// - After a teacher's question, the first silence nudge gives the answer, and a second long silence holds the lesson.
/// - "Just teach me" and "do the math" stand for the rest of the session, as lines in the live state.
/// - After replies in a row that ended on a question, the next is told to explain.
extension InterviewEngine {
    /// A Socratic lesson or help: Learn or help, never a walkthrough before Your turn.
    var lostApplies: Bool { settings.lost.enabled && teaching && !walking }

    /// Where the signs are counted: the lesson's step when it has steps, else the stage.
    /// From Your turn on (a stepped lesson's code step, a walkthrough the learner took over) it is the stage again: the
    /// coding has no steps.
    var lostScope: String {
        if let w = walk, !w.yourTurn, let i = w.current { return "step \(i + 1)" }
        return phase.rawValue
    }

    /// The word for that scope, as the live state says it.
    var lostUnit: String { walk.map { $0.yourTurn ? "stage" : "step" } ?? "stage" }

    // MARK: - The state

    /// The state as a request that answers `turn` sees it: that turn counted, if it isn't yet.
    func lostState(forTurn turn: String?) -> LostState {
        var s = lost
        _ = lostSync(&s)
        if let turn, !turn.trimmed.isEmpty, s.lastTurn != turn { _ = lostApply(turn, to: &s) }
        return s
    }

    /// A new step or stage: its signs start again, and the switch goes off.
    func lostSync(_ s: inout LostState) -> [LostChange] {
        let scope = lostScope
        guard s.scope != scope else { return [] }
        let was = s.on
        let first = s.scope.isEmpty
        s.scope = scope
        s.signals = []
        s.on = false
        return was && !first ? [.switched(on: false, why: "the \(lostUnit) changed")] : []
    }

    /// A learner turn: their words may be a sign, a standing request, or a question of their own that turns the switch off.
    func lostApply(_ text: String, to s: inout LostState) -> [LostChange] {
        var changes = lostSync(&s)
        s.turns += 1
        s.lastTurn = text
        s.wait = nil
        let l = settings.lost
        let teach = l.asksToBeTaught(text)
        let math = l.asksForTheMath(text)
        if teach {
            s.teachRequests += 1
            changes.append(.note("standing request \(s.teachRequests): teach rather than ask (\"\(text.trimmed)\")"))
        }
        if math && !s.doesTheMath {
            s.doesTheMath = true
            changes.append(.note("standing request: the teacher does the sums (\"\(text.trimmed)\")"))
        }
        if l.soundsLost(text) {
            changes += lostSignal("said \"\(text.trimmed)\"", to: &s)
        } else if s.on, !teach, !math, settings.directQuestions.asksTheInterviewer(text, phase: phase) {
            changes += lostOff("they asked something themselves", to: &s)
        }
        return changes
    }

    /// One sign: the second in a step turns the switch on.
    func lostSignal(_ why: String, to s: inout LostState) -> [LostChange] {
        s.signals.append(why)
        guard !s.on, s.signals.count >= settings.lost.signalsToSwitch else { return [] }
        s.on = true
        s.onAt = elapsed
        s.turnsAtOn = s.turns
        return [.switched(on: true, why: s.signals.joined(separator: "; "))]
    }

    func lostOff(_ why: String, to s: inout LostState) -> [LostChange] {
        guard s.on else { return [] }
        s.on = false
        s.signals = []
        return [.switched(on: false, why: why)]
    }

    /// Logs what changed: the switch as its own event, the rest as notes.
    func logLost(_ changes: [LostChange]) {
        for change in changes {
            switch change {
            case .switched(let on, let why): log(.lostSwitch(on: on, why: why))
            case .note(let text): logGuard(text)
            }
        }
    }

    // MARK: - What moves it

    /// Their words reached the transcript.
    func lostHeard(_ text: String) {
        guard lostApplies else { return }
        logLost(lostApply(text, to: &lost))
    }

    /// The step or stage moved on (`setPhase`; a lesson on steps calls it as a step opens).
    func lostScopeMoved() {
        guard lostApplies else { return }
        logLost(lostSync(&lost))
    }

    /// A notebook came: its stuck flag is a sign, once a learner turn; a right answer it records since the switch came on
    /// turns it off.
    func lostNotebook(_ n: Notebook) {
        guard lostApplies else { return }
        var s = lost
        var changes = lostSync(&s)
        let right = n.evidence.contains { $0.polarity == .positive && $0.minute * 60 >= s.onAt }
        if s.on, s.turns > s.turnsAtOn, right {
            changes += lostOff("the second mentor judged an answer right", to: &s)
        } else if n.flags.stuck >= settings.lost.stuck, s.stuckCountedAt != s.turns, !config.isHelp, walk?.yourTurn != true {
            // Not in help or Your turn: being stuck while writing code is normal there.
            s.stuckCountedAt = s.turns
            changes += lostSignal("the second mentor's stuck flag at \(Int((n.flags.stuck * 100).rounded()))%", to: &s)
        }
        lost = s
        logLost(changes)
    }

    /// A teacher line was heard: the backstop counts a reply that ended on a question, and a question starts a wait.
    func lostLineHeard(_ u: Utterance, heard: String) {
        guard lostApplies, !u.isIntro else { return }
        lost.lastTurn = nil
        guard Self.endsOnAQuestion(heard) else {
            lost.questionsInARow = 0
            return
        }
        if lost.exemptQuestions > 0 { lost.exemptQuestions -= 1 } else { lost.questionsInARow += 1 }
        // Each question has its own wait: its first silence nudge tells, a second holds.
        lost.wait = LostWait(since: elapsed)
    }

    // MARK: - Silence

    /// Before a silence nudge: a wait their activity ended is gone; a held one stops the nudges; a long silence in it is a
    /// sign, once. Returns true while the lesson holds.
    func lostSilenceHolds() -> Bool {
        guard lostApplies, var w = lost.wait else { return false }
        let activity = max(lastCandidateSpokeAt, lastTypedAt ?? -.infinity, lastDrewAt ?? -.infinity, lastDraftedAt ?? -.infinity)
        if activity > w.since {
            lost.wait = nil
            return false
        }
        if w.held { return true }
        guard phase != .wrapUp, !w.silenceCounted else { return false }
        let quiet = elapsed - max(w.since, lastInterviewerLineEnd, thinkingPauseUntil)
        guard quiet >= settings.lost.silence else { return false }
        w.silenceCounted = true
        lost.wait = w
        var s = lost
        let changes = lostSync(&s) + lostSignal("silent \(Int(quiet.rounded())) s after a question", to: &s)
        lost = s
        logLost(changes)
        return false
    }

    enum LostNudge { case none, answer, hold }

    /// A silence nudge is due: after a teacher's question, the first gives the answer and the second holds the lesson.
    func lostNudge() -> LostNudge {
        guard lostApplies, var w = lost.wait, phase != .wrapUp else { return .none }
        if !w.answered {
            w.answered = true
            lost.wait = w
            return .answer
        }
        w.held = true
        lost.wait = w
        logGuard("the lesson holds: a second long silence after the teacher's question; no nudge until they speak, type or draw")
        return .hold
    }

    // MARK: - What the teacher is told

    /// The directives of a request made in this state: explain while lost, or after replies in a row that asked. None beside
    /// the nudge that gives the answer, which says as much.
    func lostDirectives(_ s: LostState, given: [Directive] = []) -> [Directive] {
        let overrun: [Directive] = stepOverrun ? [overrunExitDue ? .stepOverrunExit : .stepOverrun] : []
        guard lostApplies, !given.contains(.answerYourQuestion) else { return overrun }
        if s.on { return [.explainWhileLost] + overrun }
        if s.questionsInARow >= settings.lost.questionsInARow { return [.explainNext] + overrun }
        return overrun
    }

    /// The standing requests, as lines of the live state.
    func lostStanding(_ s: LostState) -> [String] {
        guard lostApplies else { return [] }
        var lines: [String] = []
        if s.teachRequests == 1 {
            lines.append("Standing request: they asked you to teach them rather than ask them. From now on ask at most one question "
                + "a \(lostUnit), the one that decides it, and explain the rest.")
        } else if s.teachRequests >= 2 {
            lines.append("Standing request: they asked again to be taught, not asked. Ask them no more questions: explain each "
                + "point, and let them ask you.")
        }
        if s.doesTheMath {
            lines.append("Standing request: they asked you to do the sums. Work every number out yourself and say it with its "
                + "working; never ask them to calculate.")
        }
        return lines
    }
}
