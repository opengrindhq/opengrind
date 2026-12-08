import Foundation

/// One phase as the step bar draws it: done (a check), current (the accent pill with its progress), open but not the newest, or
/// locked (a lock, with what opens it). Made from `CodebaseProgress`, so every word is a tested rule.
public struct CodebaseStep: Sendable, Hashable, Identifiable {
    public enum State: Sendable, Hashable { case done, current, open, locked }

    public var id: String
    /// Its place in the round, from 1.
    public var number: Int
    public var title: String
    public var state: State
    /// The current step's progress, in mono after its title: "1/3 answered", "0/3 examples". Nil for any other step.
    public var progress: String?
    /// A locked step's tooltip: what opens it, and what comes with it. Nil for a step that is open.
    public var opensWhen: String?

    public init(id: String, number: Int, title: String, state: State, progress: String? = nil, opensWhen: String? = nil) {
        self.id = id; self.number = number; self.title = title; self.state = state; self.progress = progress; self.opensWhen = opensWhen
    }
}

/// The one thing the room asks for next. Only that button is filled: the explain step's is the Submit under its questions (Run is
/// off), a test step's is Run, and Finish is filled once every step is open and done.
public enum CodebaseNextAction: Sendable, Hashable {
    case submitAnswers, run, finish

    public var fillsRun: Bool { self == .run }
    public var fillsFinish: Bool { self == .finish }
}

extension CodebaseProgress {
    public var nextAction: CodebaseNextAction {
        if isComplete { return .finish }
        return openTestPhases.isEmpty ? .submitAnswers : .run
    }

    /// The phases as the step bar draws them. `answered` is how many of the open explain questions have text, saved or drafted (the
    /// room knows its drafts); `examples` is how many of a test phase's examples passed in the last complete run, and how many it has.
    /// `testsWord` is what they are called: "examples", or "tests" for an app task, whose visible tests are files.
    public func steps(answered: Int, testsWord: String = "examples", examples: (CodebasePhase) -> (passed: Int, total: Int)) -> [CodebaseStep] {
        phases.enumerated().map { index, phase in
            let number = index + 1
            let state: CodebaseStep.State
            if index >= openCount { state = .locked } else if isDone(phase) { state = .done } else if phase.id == current?.id { state = .current } else { state = .open }
            var progress: String?
            if state == .current {
                if phase.kind == .explain {
                    let asked = questionsAsked(in: phase)
                    if asked > 0 { progress = "\(min(answered, asked))/\(asked) answered" }
                } else {
                    let tally = examples(phase)
                    if tally.total > 0 { progress = "\(tally.passed)/\(tally.total) \(testsWord)" }
                }
            }
            return CodebaseStep(
                id: phase.id, number: number, title: phase.title, state: state, progress: progress,
                opensWhen: state == .locked ? opensWhen(index: index, phase: phase) : nil)
        }
    }

    /// What opens the step at `index` (0-based), which is locked: the rule of the step before it while that one is the newest open step,
    /// else only that it comes after it. Then, where it is true, what comes with it.
    private func opensWhen(index: Int, phase: CodebasePhase) -> String {
        guard index == openCount else { return "Opens after step \(index)." }
        let before = phases[index - 1]
        var line: String
        switch before.kind {
        case .explain:
            let asked = questionsAsked(in: before)
            line = asked == 1 ? "Opens when you submit your answer." : asked > 1 ? "Opens when you submit your \(asked) answers." : "Opens when you submit your answers."
        case .fix, .build:
            line = "Opens when one Run passes every example of step \(index)."
        case .scale, .speedUp:
            line = "Opens when one Run passes every test a Run judges in step \(index)."
        }
        if phase.kind.hasTests, openTestPhases.isEmpty { line += " Then Run turns on." }
        return line
    }

    /// How many of a test phase's examples passed in `run`, and how many it has: a run that judged every test it was given counts, any
    /// other (stopped early, didn't compile) says nothing yet, so the step reads "0/3 examples" before the first run.
    public static func examples(of phase: CodebasePhase, in question: CodebaseQuestion, run: CodebaseRun?) -> (passed: Int, total: Int) {
        var ids = Set(question.dossier.tests.filter { $0.stage == phase.id && $0.visible && !$0.isLarge }.map(\.id))
        ids.formUnion(phase.tests ?? [])
        guard !ids.isEmpty else { return (0, 0) }
        guard let run, !run.dossier.tests.isEmpty, run.result.testedCases.count == run.dossier.tests.count else { return (0, ids.count) }
        return (run.result.testedCases.filter { $0.passed && ids.contains($0.testID) }.count, ids.count)
    }

    /// A phase's brief cut to its first sentence, with Markdown's marks dropped: the card that says a step opened, and the plan's rows.
    public static func firstSentence(_ brief: String) -> String {
        let flat = brief.split(whereSeparator: \.isNewline).map { $0.trimmingCharacters(in: .whitespaces) }.first { !$0.isEmpty } ?? ""
        let text = flat.replacingOccurrences(of: "`", with: "").replacingOccurrences(of: "**", with: "")
        var end = text.endIndex
        var index = text.startIndex
        while index < text.endIndex {
            let next = text.index(after: index)
            if ".!?".contains(text[index]), next == text.endIndex || text[next] == " " {
                end = next
                break
            }
            index = next
        }
        return String(text[..<end]).trimmingCharacters(in: .whitespaces)
    }
}
