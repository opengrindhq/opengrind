import Foundation
import OpenGrindCore

/// How far a Build attempt has got, as rules: which stages are open, what a Run covers, when the next stage opens and whether
/// the attempt counts as solved. Plain values, so every rule is tested without a room.
public struct BuildProgress: Sendable, Equatable {
    public let format: BuildFormat
    public let blueprint: BuildBlueprint
    /// The hidden tests aren't on this Mac, so a Run only has the examples: a stage still opens, but the attempt can't count.
    public let testsMissing: Bool
    /// Implementation: the stage open now. Machine coding: the live change's stage, once it is open. Classic: nil.
    public private(set) var stage: String?
    public private(set) var skipped: [String]
    public private(set) var passed: [String]
    /// The newest run that covered every main stage, counting main-stage tests only.
    public private(set) var latestFullRun: PracticeRunTally?

    public init(blueprint: BuildBlueprint, format: BuildFormat, testsMissing: Bool = false, stage: String? = nil, skipped: [String] = []) {
        self.format = format
        self.blueprint = blueprint
        self.testsMissing = testsMissing
        let known = Set(blueprint.stages.map(\.id))
        self.skipped = skipped.filter(known.contains)
        let resumed = stage.flatMap { known.contains($0) ? $0 : nil }
        switch format {
        case .classic: self.stage = nil
        case .machineCoding: self.stage = resumed.flatMap { $0 == blueprint.liveChange?.stage ? $0 : nil }
        case .implementation: self.stage = resumed ?? blueprint.stages.first?.id
        }
        // A resumed draft: what came before the stage it was on was passed, unless it was skipped.
        let current = self.stage
        let skippedStages = self.skipped
        let reachedBefore = format == .implementation ? blueprint.stages.prefix { $0.id != current }.map(\.id) : []
        passed = reachedBefore.filter { !skippedStages.contains($0) }
    }

    /// The stage a Run goes up to and including (`ProblemDossier.forBuildStage(through:)`). Nil means every main stage.
    public var scope: String? { format == .classic ? nil : stage }

    /// The stages a person has reached, in order: what the spec may show.
    public var reached: [BuildStage] {
        switch format {
        case .classic: return []
        case .machineCoding: return blueprint.mainStages + blueprint.stages.filter { $0.id == stage }
        case .implementation:
            guard let stage, let last = blueprint.stages.firstIndex(where: { $0.id == stage }) else { return [] }
            return Array(blueprint.stages[...last])
        }
    }

    public var currentStage: BuildStage? { stage.flatMap { id in blueprint.stages.first { $0.id == id } } }

    /// 0-based; among all stages, in the order they come.
    public var currentIndex: Int? { stage.flatMap { id in blueprint.stages.firstIndex { $0.id == id } } }

    private var nextStage: BuildStage? {
        guard format == .implementation, let index = currentIndex, index + 1 < blueprint.stages.count else { return nil }
        return blueprint.stages[index + 1]
    }

    /// Whether Skip can open anything.
    public var canSkip: Bool { nextStage != nil }

    public var isLiveChangeOpen: Bool { format == .machineCoding && stage != nil }

    /// Implementation is on a twist stage, or machine coding on its live change: the main work is behind them.
    public var isOnTwist: Bool { stage.map { id in blueprint.twists.contains { $0.stage == id } } ?? false }

    /// Whether there is something still to open, so a passing run shouldn't end the attempt.
    public var hasMoreToOpen: Bool {
        switch format {
        case .classic: return false
        case .implementation: return nextStage != nil
        case .machineCoding: return blueprint.liveChange != nil && !isLiveChangeOpen
        }
    }

    /// A run that covers every main stage.
    public var isFullRun: Bool {
        guard format != .classic else { return false }
        guard let scope else { return true }
        let main = blueprint.mainStages.map(\.id)
        guard let lastMain = main.last.flatMap({ id in blueprint.stages.firstIndex { $0.id == id } }),
              let index = blueprint.stages.firstIndex(where: { $0.id == scope })
        else { return false }
        return index >= lastMain
    }

    /// Every test of every main stage passed in one run, nothing skipped, nothing missing, and tests judge this format.
    public var countsAsSolved: Bool {
        format.testsJudge && skipped.isEmpty && !testsMissing && latestFullRun?.passedEveryTest == true
    }

    /// What goes in `PracticeOutcome.lastRun`: nil keeps the attempt at "attempted", and `stagesPassed` says how far it got.
    public var tallyForHistory: PracticeRunTally? {
        format.testsJudge && skipped.isEmpty && !testsMissing ? latestFullRun : nil
    }

    public enum Change: Equatable, Sendable {
        case none
        /// `next` is the stage just opened.
        case opened(next: String)
        case liveChangeOpened(stage: String)
    }

    /// Takes in a finished run, made on `dossier` (the narrowed one), at `at` seconds into the attempt.
    @discardableResult
    public mutating func record(_ result: RunResult, dossier: ProblemDossier, at: TimeInterval) -> Change {
        guard format.testsJudge else { return .none }
        // A run stopped early (a timeout, a crash) has no word on the tests it didn't reach: they are
        // `notRun`, which the stage tally counts as not passed, so only a stage whose own tests all
        // ran and passed is credited. A run that never reached the tests credits nothing.
        let complete = !dossier.tests.isEmpty && result.testedCases.count == dossier.tests.count
        let tallies = result.stageTallies(in: dossier)
        let green = complete ? tallies.filter { $0.total > 0 && $0.passed == $0.total }.map(\.stage) : []
        for id in blueprint.stages.map(\.id) where green.contains(id) && !passed.contains(id) { passed.append(id) }
        if isFullRun, let tally = mainTally(result, dossier: dossier, at: at) { latestFullRun = tally }
        // The gate: every test of the current and earlier stages, in this one run. A stage skipped on purpose doesn't hold the next shut.
        let inScope = Set(tallies.map(\.stage))
        let gate = complete && inScope.subtracting(skipped).isSubset(of: Set(green))
        guard gate else { return .none }
        switch format {
        case .classic:
            return .none
        case .implementation:
            guard let next = nextStage else { return .none }
            stage = next.id
            return .opened(next: next.id)
        case .machineCoding:
            guard !isLiveChangeOpen, let live = blueprint.liveChange?.stage else { return .none }
            stage = live
            return .liveChangeOpened(stage: live)
        }
    }

    /// Stuck: opens the next stage, and the attempt can no longer count as solved.
    public mutating func skip() {
        guard let stage, let next = nextStage else { return }
        if !skipped.contains(stage) { skipped.append(stage) }
        self.stage = next.id
    }

    /// The run as far as the verdict goes: a twist or live change that fails, throws or times out neither lowers nor raises it.
    /// Nil keeps the earlier verdict: the run had a twist or live change in it and reached none of the main tests, as when the
    /// stage just opened asks for a method the candidate hasn't added yet and the whole project fails to build.
    private func mainTally(_ result: RunResult, dossier: ProblemDossier, at: TimeInterval) -> PracticeRunTally? {
        let main = Set(blueprint.mainStages.map(\.id))
        let stageOfTest = Dictionary(dossier.tests.compactMap { test in test.stage.map { (test.id, $0) } }, uniquingKeysWith: { first, _ in first })
        let isMain: (String) -> Bool = { stageOfTest[$0].map(main.contains) ?? true }
        var trimmed = result
        trimmed.cases = result.testedCases.filter { isMain($0.testID) }
        let hasOutsideTests = dossier.tests.contains { !isMain($0.id) }
        if trimmed.cases.isEmpty, hasOutsideTests, latestFullRun != nil { return nil }
        // Every main test ran and passed: whatever stopped the run (or failed in it) was outside them.
        let mainTests = dossier.tests.filter { isMain($0.id) }.count
        if hasOutsideTests, trimmed.status != .passed, !trimmed.cases.isEmpty, trimmed.cases.count == mainTests, trimmed.cases.allSatisfy(\.passed) {
            trimmed.status = .passed
        }
        return PracticeRunTally(trimmed, at: at)
    }
}
