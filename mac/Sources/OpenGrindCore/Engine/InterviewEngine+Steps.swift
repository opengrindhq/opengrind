import Foundation

/// A stepped Socratic lesson: a Socratic lesson on a question with a lesson outline (`PromptName.steps`). It shares the
/// walkthrough's outline, `[STEP n]`, the step list, the map lit for a step, the pace and the notes column
/// (`InterviewEngine+Walkthrough.swift`, `WalkState.asks`). What differs: each step is framed, then the teacher asks its one
/// deciding question and waits; once it is answered or told, the rest of the step carries on by itself as a walkthrough's
/// stretches do (`stepCarriesOn`), and the next step waits again for its question's answer; there is no Go on; the second mentor
/// stays on and writes each step's deciding question first in its playbook; and the code step is the learner's own from the
/// moment it opens.
extension InterviewEngine {
    /// A stepped lesson is in a step's explanation, so it carries on by itself as a walkthrough does (`checkCarryOn`): a step is
    /// on, and its deciding question isn't waiting for their answer (answered, told by a silence nudge or without being asked,
    /// or the step has none).
    /// Before the first step it waits: the opening opens step 1 itself and ends on its question. While a question of the step
    /// waits (the deciding question or its follow-up), it waits for them.
    var stepCarriesOn: Bool {
        guard let w = walk, w.asks, !w.yourTurn, let i = w.current else { return false }
        if w.exitAskedIn == i, w.exitAnsweredIn != i { return false }
        if w.questionWaitsIn == i { return false }
        return w.askedIn != i || w.answeredIn == i
    }

    /// A stepped lesson's step (not the recap, not Your turn) has run past twice its share of the time (`stepShares`), so
    /// every reply is told to close it and open the next (`Directive.stepOverrun`), not only the pace line, which a teacher
    /// following a side question passes over.
    var stepOverrun: Bool {
        guard let w = walk, w.asks, !w.yourTurn, !w.finished, let i = w.current, w.lessonStartedAt != nil,
              w.outline.steps.indices.contains(i), !w.outline.steps[i].isRecap, i + 1 < w.outline.steps.count else { return false }
        return elapsed - w.stepStartedAt > 2 * stepShares(w.outline)[i]
    }

    /// A written step whose question was answered and whose exit check is still to ask: an overrun asks it before the next
    /// step opens (`Directive.stepOverrunExit`). Told only to open the next step, judged lessons skipped the exit check.
    var overrunExitDue: Bool {
        guard let w = walk, let i = w.current, w.outline.steps.indices.contains(i), w.outline.steps[i].story?.exit != nil
        else { return false }
        return w.answeredIn == i && w.exitAskedIn != i
    }

    /// The step's deciding question and its one follow-up: the questions a step opens with that the backstop doesn't count.
    static let questionsExemptAStep = 2

    /// A stepped lesson's step opened (its line was heard): its lost signs start again and the switch goes off, its deciding
    /// question and follow-up are exempt from the backstop, and the second mentor runs, to write the deciding question for it or
    /// the next; the code step hands the editor over, as Your turn does, with no solution shown.
    func stepOpened(_ index: Int) {
        guard let w = walk, w.asks, !w.yourTurn, w.outline.steps.indices.contains(index) else { return }
        lostScopeMoved()
        stepReopened()
        if w.outline.steps[index].isCode {
            beginYourTurn(reason: "the code step opened")
            return
        }
        requestThinker(.stepOpened, delay: settings.thinkerSchedule.turnDebounce)
    }

    /// The step (opened, or picked again in the list) starts afresh for the lost switch: no wait for an earlier question, and
    /// its deciding question and follow-up exempt from the backstop.
    func stepReopened() {
        guard lostApplies else { return }
        lost.wait = nil
        lost.exemptQuestions = Self.questionsExemptAStep
    }

    /// Their words after the step's deciding question was heard: the question is answered, whatever they said, unless the
    /// words are only a question to the teacher, a request for time to think, or a listening "okay". The teacher judges the
    /// answer; the lesson line now says to handle it and explain the rest. An answer that ends on a check ("…, is that right?")
    /// is an answer: read by its last sentence, 64 of 67 such turns in a judged lesson held every answer back, and no exit
    /// check was ever asked for (13 Dec).
    /// Words of their own account that make a turn ending on a question an answer.
    static let answerWords = 3

    func stepAnswerHeard(_ text: String) {
        guard var w = walk, w.asks, !w.yourTurn, let i = w.current else { return }
        if w.questionWaitsIn != nil { w.questionWaitsIn = nil; walk = w }
        let exitWaits = w.exitAskedIn == i && w.exitAnsweredIn != i
        guard exitWaits || (w.askedIn == i && w.answeredIn != i) else { return }
        let onlyAsks = settings.directQuestions.asksTheInterviewer(text, phase: phase)
            && PhaseGuards.statementWords(text) < Self.answerWords
        if onlyAsks || settings.turnPolicy.asksForThinkingTime(text)
            || settings.bargeIn.isBackchannel(text) {
            return
        }
        if exitWaits {
            w.exitAnsweredIn = i
            walk = w
            logGuard("they answered step \(i + 1)'s exit check")
            return
        }
        w.answeredIn = i
        w.answerReplyDue = true
        walk = w
        logGuard("they answered step \(i + 1)'s question")
    }

    /// A stepped lesson whose replies are read, in its explanation: the time the last line still takes to read beyond what its
    /// end already counts (`readingTime`), waited before the beat, as there is no Go on.
    var stepReadingWait: TimeInterval {
        guard stepCarriesOn, !carriesOnByItself else { return 0 }
        let s = settings.silence
        let full = min(s.readingCap, Double(lastInterviewerLine.spokenWords.count) / s.readingWordsPerSecond)
        return max(0, full - readingTime(of: lastInterviewerLine))
    }

    /// Where step `i`'s deciding question stands, for the teacher's lesson line.
    static func questionState(asked: Bool, answered: Bool) -> String {
        answered ? questionAnswered : asked ? questionAsked : questionNotAsked
    }

    static let questionNotAsked = " Its deciding question: not asked yet. Frame the problem this step solves, on the board, then end "
        + "that reply on the one question the step exists to answer (your notes' first ready line, when it is this step's), and "
        + "wait. A step whose goal is only a fact has none: explain it, and open the next step once it is clear."
    static let questionAsked = " Its deciding question: asked. Their next words are their answer: take it as \"Each step\" says."
    static let questionDropped = " Its deciding question: none. They asked twice to be taught, not asked, so ask it no more: "
        + "frame the step, tell its answer plainly with its note, and explain the rest; the lesson carries on by itself."
    static let questionAnswered = " Its deciding question: asked and answered. Explain the rest of the step, one idea a reply with "
        + "its note, and ask nothing more beyond one follow-up to a partly right answer. The lesson now carries on by itself: when "
        + "you are asked to carry on, give the next stretch of the explanation with its note and no question; once the step's goal "
        + "is clear, open the next step with its tag, framed and ending on its deciding question."

    /// The live state's lesson line in a stepped lesson: the step heard last with its goal, figures, map part, material and pace,
    /// where its deciding question stands, and the step that comes next with its tag. At the recap, how to close, as in a
    /// walkthrough. No check-in lines and no code listing: the code step is theirs.
    func stepsLessonLine(_ w: WalkState) -> String {
        let steps = w.outline.steps
        var line: String
        if let i = w.current {
            let step = steps[i]
            line = "Lesson: step \(i + 1) of \(steps.count), "
            if step.isRecap {
                line += "the recap, the last step. "
                    + (w.recapAsked ? Self.recapAskedLine : w.recapHeard ? Self.recapHeardLine
                        : Self.recapLine(code: w.outline.codeStep != nil && !config.dossier.isBuildRound,
                            map: step.figures.contains("\(DossierRenderer.mapFigure):all")))
            } else if let story = step.story {
                line += "\"\(story.title)\"."
                if !step.figures.isEmpty { line += " Its figures: " + step.figures.joined(separator: ", ") + "." }
                if let part = mapPartShown(at: i) { line += Self.mapPartLine.replacingOccurrences(of: "{part}", with: part) }
                line += paceLine(step: i, w)
                line += lostApplies && lost.teachRequests >= 2 && w.answeredIn != i
                    ? Self.questionDropped : Self.storyState(story, ask: step.ask, w, step: i)
            } else {
                line += "\"\(step.ask)\"."
                if !step.goal.isEmpty { line += " Its goal: " + step.goal + (step.goal.last.map { ".!?".contains($0) } == true ? "" : ".") }
                if !step.figures.isEmpty { line += " Its figures: " + step.figures.joined(separator: ", ") + "." }
                if let part = mapPartShown(at: i) { line += Self.mapPartLine.replacingOccurrences(of: "{part}", with: part) }
                if let material = step.material { line += " It teaches " + material + "." }
                line += paceLine(step: i, w)
                line += lostApplies && lost.teachRequests >= 2 && w.answeredIn != i
                    ? Self.questionDropped : Self.questionState(asked: w.askedIn == i, answered: w.answeredIn == i)
            }
        } else {
            line = "Lesson: \(steps.count) steps, none started yet."
        }
        let next = (w.current ?? -1) + 1
        if steps.indices.contains(next) {
            let step = steps[next]
            let what = step.isRecap ? "the recap" : step.isCode ? Self.codeStepNext : "\"\(step.ask)\""
            line += " Next: step \(next + 1), \(what), opened with \(LessonOutline.tag(next + 1))"
                + (w.current == nil ? " at the start of this reply, the opening." : " once this step's goal is met.")
        }
        // A written lesson names the steps after that, so a lesson that ends early says what is left, not what was taught
        // (13 Dec: "the heap and the sketch sizing are still open", both taught, with two steps never opened).
        if let i = w.current, steps[i].story != nil {
            let later = steps.indices.filter { $0 > i + 1 && !steps[$0].isRecap }.compactMap { steps[$0].story?.title }
            if !later.isEmpty { line += " After that: " + later.map { "\"\($0)\"" }.joined(separator: ", ") + "." }
        }
        if let bad = w.outOfRange {
            line += " Your tag \(LessonOutline.tag(bad)) named no step of this lesson, so it was ignored."
        }
        if let skipped = w.outOfOrder {
            line += " Your tag \(LessonOutline.tag(skipped)) was out of order, so it was ignored: steps open one after another. "
                + "When they ask for a later part, say in a sentence that it comes later, and go on with this step."
        }
        return line
    }

    /// Where a written step stands, for the teacher's lesson line: its frame and question before it is asked; once asked, how
    /// to take the answer; once answered, its beats and then its exit check; once that is asked, how to take its answer; and
    /// once that is answered, the next step.
    static func storyState(_ s: StoryStep, ask: String, _ w: WalkState, step i: Int) -> String {
        if w.exitAskedIn == i {
            return w.exitAnsweredIn == i ? storyExitAnswered : storyExitAsked
        }
        if w.answeredIn == i {
            return storyAnswered + (s.exit.map { storyExitNext.replacingOccurrences(of: "{exit}", with: $0) } ?? storyNoExit)
        }
        if w.askedIn == i { return storyAsked }
        return storyNotAsked.replacingOccurrences(of: "{frame}", with: s.frame).replacingOccurrences(of: "{ask}", with: ask)
    }

    static let storyNotAsked = " Its question: not asked yet. Open the step with its frame, \"{frame}\", with the map's stage up, and end "
        + "that reply on its question, in your own words: \"{ask}\". Then wait."
    static let storyAsked = " Its question: asked. Their next words are their answer. Right, as the step's right answer says: \"Yes\", its "
        + "point as a note, and leave out the beats it has already said. One of the step's known wrong answers: show its figure "
        + "where it breaks, say why in a sentence, and ask the question once more. Stuck, \"I don't know\" or wrong a second time: "
        + "give the step's hint, once; if that doesn't land, tell the answer plainly."
    static let storyAnswered = " Its question: asked and answered. Now say the step's beats in order, from the first not yet said, one "
        + "a stretch in your own words, each with its board move and its note, and ask nothing. The lesson carries on by itself."
    static let storyExitNext = " Once every beat is said, end one stretch on its exit check, \"{exit}\", and wait for their answer."
    static let storyNoExit = " Once every beat is said, open the next step with its tag."
    static let storyExitAsked = " Its exit check: asked. Their next words are their answer: confirm a right one in a sentence, or give "
        + "the right answer plainly, then open the next step with its tag."
    static let storyExitAnswered = " Its exit check: asked and answered. Confirm or correct it in a sentence, then open the next "
        + "step with its tag."

    static let codeStepNext = "the code, which they write themselves (the editor is theirs as it opens; show no solution)"

    /// The lesson line once the code step opened: their turn, and the steps after it, which come as the turn's later stages.
    func stepsYourTurnLine(_ w: WalkState) -> String {
        let build = config.dossier.isBuildRound
        var line = "Lesson: the code step, their turn. They " + (build
            ? "build it themselves: the starter is in the editor with every stage's methods, and Run is on."
            : "write it themselves: the starter code is in the editor and Run is on.")
            + " Teach as your turn says, from the stage you are in."
        let after = (w.outline.codeStep.map { w.outline.steps.suffix(from: $0 + 1) } ?? []).filter { !$0.isRecap }.map(\.title)
        if !after.isEmpty {
            line += " Once their code works, the lesson's last steps come as the later stages: " + after.joined(separator: ", ") + "."
        }
        return line
    }

    /// The second mentor's lesson line: the step, its goal, where its deciding question stands, and the next step with its goal,
    /// so it can write the question for the step that is on, or the next one once it has been asked. Nil outside a stepped
    /// lesson, and from the code step on.
    func stepsThinkerLine() -> String? {
        guard let w = walk, w.asks, !w.yourTurn else { return nil }
        let steps = w.outline.steps
        func describe(_ i: Int) -> String {
            let step = steps[i]
            if step.isRecap { return "step \(i + 1), the recap (no deciding question)" }
            if step.isCode { return "step \(i + 1), the code, which they write themselves (no deciding question)" }
            return "step \(i + 1), \"\(step.ask)\". Its goal: " + step.goal + (step.goal.last.map { ".!?".contains($0) } == true ? "" : ".")
        }
        var line: String
        if let i = w.current {
            line = "Lesson: \(steps.count) steps, on " + describe(i)
            if !steps[i].isRecap, lostApplies, lost.teachRequests >= 2 {
                line += " No deciding questions: they asked twice to be taught. Write the step's first line as its point, told plainly."
            } else if !steps[i].isRecap {
                line += " Its deciding question: "
                    + (w.answeredIn == i ? "asked and answered." : w.askedIn == i ? "asked, waiting for their answer." : "not asked yet.")
            }
        } else {
            line = "Lesson: \(steps.count) steps, none started yet."
        }
        let next = (w.current ?? -1) + 1
        if steps.indices.contains(next) { line += " Next: " + describe(next) }
        return line
    }
}
