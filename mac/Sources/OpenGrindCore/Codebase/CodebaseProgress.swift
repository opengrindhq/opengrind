import Foundation

/// How far a Codebase attempt has got, as rules (phases as the engine's stages): which phases are open, what a
/// Run covers, and when the next phase opens. Plain values, so every rule is tested without a room.
///
/// A phase with tests is done when one run passes every test a Run judges: the examples
/// of every phase open so far, and an open scale or speed-up phase's large tests. An explain phase is done when every
/// question in it has an answer. When everything open is done, the next phase opens.
public struct CodebaseProgress: Sendable, Hashable {
    public let format: CodebaseFormat
    /// The phases this format runs, in order.
    public let phases: [CodebasePhase]
    /// Question id -> its phase, for the explain phases this format runs.
    private let explainPhase: [String: String]
    /// Phase id -> its question ids.
    private let questions: [String: [String]]

    /// How many of `phases` are open: always at least the first.
    public private(set) var openCount: Int
    /// Test phases whose every test passed in one complete run of the round, in order: the gate's, not the judge's verdict, which
    /// waits for Finish (`CodebaseSession.phasesPassed`).
    public private(set) var passed: [String] = []
    /// Question id -> the person's answer.
    public private(set) var answers: [String: String] = [:]

    public init(question: CodebaseQuestion, format: CodebaseFormat) {
        self.format = format
        phases = question.phases(for: format)
        let runs = Set(phases.map(\.id))
        let asked = question.explain.filter { runs.contains($0.phase) }
        explainPhase = Dictionary(asked.map { ($0.id, $0.phase) }, uniquingKeysWith: { first, _ in first })
        questions = Dictionary(grouping: asked.map(\.id), by: { id in asked.first { $0.id == id }!.phase })
        openCount = phases.isEmpty ? 0 : 1
    }

    /// The phases open now, in order. A locked phase shows only its title.
    public var open: [CodebasePhase] { Array(phases.prefix(openCount)) }

    /// The newest open phase: the one whose brief the task panel leads with.
    public var current: CodebasePhase? { open.last }

    public var locked: [CodebasePhase] { Array(phases.dropFirst(openCount)) }

    /// The open phases a Run covers.
    public var openTestPhases: [CodebasePhase] { open.filter(\.kind.hasTests) }

    /// Why Run has nothing to run, in the room's words, for its tooltip: only an explain phase is open, and the first phase with tests
    /// opens when its answers are submitted. Worded from step numbers, never from a phase's title ("Fix the answers" is a phase's name and
    /// read as if the person's own answers needed fixing). Nil whenever a Run has tests.
    public var runLockedReason: String? {
        guard let step = runOpensIn else { return nil }
        let due = answersDue
        let answers = due == 1 ? "your answer" : due > 1 ? "your \(due) answers" : "your answers"
        return "Submit \(answers) to open step \(step) and Run."
    }

    /// The short line beside a Run that is off: "opens in step 2".
    public var runLockedNote: String? { runOpensIn.map { "opens in step \($0)" } }

    /// The number of the step Run turns on in, while Run has nothing to run.
    private var runOpensIn: Int? {
        guard openTestPhases.isEmpty, let index = phases.firstIndex(where: \.kind.hasTests) else { return nil }
        return index + 1
    }

    /// How many questions the open explain phases ask.
    var answersDue: Int {
        open.filter { $0.kind == .explain }.reduce(0) { $0 + (questions[$1.id]?.count ?? 0) }
    }

    /// How many questions an explain phase asks.
    func questionsAsked(in phase: CodebasePhase) -> Int { questions[phase.id]?.count ?? 0 }

    /// Every phase this format runs is open and done.
    public var isComplete: Bool { openCount == phases.count && open.allSatisfy(isDone) }

    public func isDone(_ phase: CodebasePhase) -> Bool {
        phase.kind.hasTests ? passed.contains(phase.id) : (questions[phase.id] ?? []).allSatisfy { answers[$0] != nil }
    }

    /// Takes in a finished run of the open test phases, made on `dossier`. Returns the phase it opened, if any.
    @discardableResult
    public mutating func record(_ result: RunResult, dossier: ProblemDossier) -> CodebasePhase? {
        // A run stopped early has no word on the tests it didn't reach, so only a run that judged every test counts.
        let complete = !dossier.tests.isEmpty && result.testedCases.count == dossier.tests.count
        guard complete else { return nil }
        let tallies = Dictionary(result.phaseTallies(in: dossier).map { ($0.stage, $0) }, uniquingKeysWith: { first, _ in first })
        // A phase with no test in this run (no example, and no large test downloaded) can't hold the next one shut.
        func green(_ phase: CodebasePhase) -> Bool {
            guard let tally = tallies[phase.id] else { return !dossier.tests.contains { $0.stage == phase.id } }
            return tally.total > 0 && tally.passed == tally.total
        }
        for phase in openTestPhases where green(phase) && !passed.contains(phase.id) { passed.append(phase.id) }
        // The gate: every open test phase green in this one run.
        guard openTestPhases.allSatisfy(green) else { return nil }
        return openNextIfDone()
    }

    /// Records an answer to an explain question; an empty answer clears it. Returns the phase it opened, if any.
    @discardableResult
    public mutating func answer(_ question: String, _ text: String) -> CodebasePhase? {
        guard explainPhase[question] != nil else { return nil }
        let trimmed = text.trimmingCharacters(in: .whitespacesAndNewlines)
        answers[question] = trimmed.isEmpty ? nil : trimmed
        return openNextIfDone()
    }

    /// A kept practice brought back as it was saved: `openCount` phases open, the gate's `passed` phases and the `answers`. What
    /// doesn't fit this format (a phase or a question it doesn't run, more phases than it has) is left out.
    public mutating func restore(openCount: Int, passed: [String], answers: [String: String]) {
        self.openCount = phases.isEmpty ? 0 : min(max(openCount, 1), phases.count)
        let tested = Set(phases.filter(\.kind.hasTests).map(\.id))
        self.passed = passed.filter(tested.contains)
        self.answers = answers.filter { explainPhase[$0.key] != nil && !$0.value.isEmpty }
    }

    private mutating func openNextIfDone() -> CodebasePhase? {
        guard openCount < phases.count, open.allSatisfy(isDone) else { return nil }
        openCount += 1
        return phases[openCount - 1]
    }
}

extension RunResult {
    /// The run's cases grouped by phase (a test's `stage`), in no order. Pass the dossier the run used.
    public func phaseTallies(in dossier: ProblemDossier) -> [BuildStageTally] {
        let phaseOfTest = Dictionary(dossier.tests.compactMap { test in test.stage.map { (test.id, $0) } }, uniquingKeysWith: { first, _ in first })
        var tallies: [String: BuildStageTally] = [:]
        for result in testedCases {
            guard let phase = phaseOfTest[result.testID] else { continue }
            var tally = tallies[phase] ?? BuildStageTally(stage: phase, passed: 0, total: 0)
            tally.total += 1
            if result.passed { tally.passed += 1 }
            tallies[phase] = tally
        }
        return Array(tallies.values)
    }
}
