import Foundation

/// Learn's stages, as the room's track and the mentor's panel show them: the engine's phases
/// named for the path a learner walks. Intro and clarifying are one stage (understanding the
/// problem); every later phase has a stage of its own.
public enum LearnStage: Int, CaseIterable, Sendable {
    case problem, idea, code, test, further, recap

    public init(_ phase: Phase) {
        switch phase {
        case .notStarted, .intro, .clarify: self = .problem
        case .approach: self = .idea
        case .coding: self = .code
        case .testing: self = .test
        case .followUps: self = .further
        case .wrapUp, .ended: self = .recap
        }
    }

    public var index: Int { rawValue }

    public var title: String {
        switch self {
        case .problem: "Problem"
        case .idea: "Idea"
        case .code: "Code"
        case .test: "Test"
        case .further: "Further"
        case .recap: "Recap"
        }
    }

    /// The mentor panel's line for the stage.
    public var detail: String {
        switch self {
        case .problem: "What's asked, an example by hand"
        case .idea: "From the slow way to the insight"
        case .code: "Write it; ask any time"
        case .test: "Run it, understand what fails"
        case .further: "A variant, or where else it fits"
        case .recap: "The pattern, in your words"
        }
    }
}

/// A system design session's stages, as the room's track and the mentor's panel name them.
public enum DesignStage: Int, CaseIterable, Sendable {
    case requirements, numbers, design, deepDive, tradeoffs, wrapUp

    public init(_ phase: Phase) {
        switch phase {
        case .notStarted, .intro, .clarify: self = .requirements
        case .approach: self = .numbers
        case .coding: self = .design
        case .testing: self = .deepDive
        case .followUps: self = .tradeoffs
        case .wrapUp, .ended: self = .wrapUp
        }
    }

    /// The stage's name in a round of this kind.
    public func title(_ round: DesignRound) -> String {
        guard round == .ml else { return title }
        return switch self {
        case .requirements: "Framing"
        case .numbers: "Data"
        case .design: "Model"
        case .deepDive: "Deep dive"
        case .tradeoffs: "Evaluation"
        case .wrapUp: "Wrap-up"
        }
    }

    /// The mentor panel's line for the stage, in a round of this kind.
    public func detail(_ round: DesignRound) -> String {
        guard round == .ml else { return detail }
        return switch self {
        case .requirements: "What success means, and how to measure it"
        case .numbers: "Where the labels come from, and the features"
        case .design: "A baseline, then the model and the system"
        case .deepDive: "Compare the options, and break it"
        case .tradeoffs: "How you'd know it works, and what drifts"
        case .wrapUp: "The main ideas, in your words"
        }
    }

    private var title: String {
        switch self {
        case .requirements: "Requirements"
        case .numbers: "Numbers"
        case .design: "Design"
        case .deepDive: "Deep dive"
        case .tradeoffs: "Trade-offs"
        case .wrapUp: "Wrap-up"
        }
    }

    /// The mentor panel's line for the stage.
    private var detail: String {
        switch self {
        case .requirements: "What it must do, and how much"
        case .numbers: "Rough sizes, and what they decide"
        case .design: "The simplest picture, then what it needs"
        case .deepDive: "Compare the options, and break it"
        case .tradeoffs: "What it gave up, what breaks first"
        case .wrapUp: "The main ideas, in your words"
        }
    }
}

extension ProblemDossier {
    /// The stage a Learn room's track shows at a phase: a system design round's by its kind, a Build round's step, else Learn's.
    /// The heading a Socratic lesson's notes go under (`BoardRequest.noteHeading`).
    public func learnStage(_ phase: Phase) -> String {
        isDesign ? DesignStage(phase).title(designRound) : format == .build ? phase.name(for: .build) : LearnStage(phase).title
    }
}
