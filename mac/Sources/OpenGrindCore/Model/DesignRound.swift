import Foundation

/// Which kind of system design round a session is. A round
/// of every kind runs on the same engine and the same seven phases; what changes is what each phase is
/// called, what the round is judged on, and the words that tell the voices what each phase is for.
///
/// The words live in prompt files named `design-<part>-<round>.md`, so a new kind of round adds files and
/// a case here, not new code paths. Any track without a round of its own is run as an HLD round.
public enum DesignRound: String, Codable, Sendable, Hashable, CaseIterable {
    case hld, ml

    /// The round for a catalog track id ("hld", "ml"); HLD's for a track with none of its own.
    public init(trackID: String?) {
        self = trackID.flatMap(Self.init(rawValue:)) ?? .hld
    }

    /// The phase's name in a round of this kind, or nil where it is HLD's.
    func phaseName(_ phase: Phase) -> String? {
        switch self {
        case .hld: return nil
        case .ml:
            switch phase {
            case .clarify: return "Problem framing"
            case .approach: return "Data and features"
            case .coding: return "Model and system"
            case .testing: return "Deep dive"
            case .followUps: return "Evaluation and monitoring"
            default: return nil
            }
        }
    }

    /// What a round of this kind is judged on, in the order every screen shows them.
    public var dimensions: [RubricDimension] {
        switch self {
        case .hld: [.requirements, .estimation, .architecture, .deepDive, .tradeoffs, .communication]
        case .ml: [.framing, .dataAndFeatures, .modelChoice, .evaluation, .servingAndMonitoring, .communication]
        }
    }

    /// The minutes of a 45-minute round. An ML round spends longer on framing and data, where it is
    /// decided, and its last step is evaluation and monitoring rather than trade-offs alone.
    public var timePlan: TimePlan {
        switch self {
        case .hld: TimePlan(intro: 1, clarify: 4, approach: 5, coding: 10, testing: 15, followUps: 8, wrapUp: 2)
        case .ml: TimePlan(intro: 1, clarify: 6, approach: 9, coding: 10, testing: 11, followUps: 6, wrapUp: 2)
        }
    }

    /// A part of the design prompts written for this round: `design-<part>-<round>.md`.
    public func promptPart(_ part: String) throws -> String {
        var text = try PromptLibrary.template(named: "design-\(part)-\(rawValue)")
        while text.hasSuffix("\n") { text.removeLast() }  // the template keeps its own line breaks around the slot
        return text
    }

    /// The values the design prompts take for this round, by placeholder.
    public func promptValues(learning: Bool) throws -> [String: String] {
        [
            "ROUND": try promptPart(learning ? "learn-round" : "round"),
            "PHASE_ORDER": try promptPart("order"),
            "PHASE_NAMES": try promptPart("phases"),
            "PHASE_ADVICE": try promptPart(learning ? "learn-advice" : "advice"),
            "EARLY_FINISH": try promptPart("finish"),
            "STRENGTH_EXAMPLE": try promptPart("strength"),
            "TIMELINE": try promptPart("timeline"),
            "TEACHING_PATH": try promptPart("teaching"),
            "LEARN_PATH": try promptPart("path"),
            "DIMENSIONS": dimensions.map(\.rawValue).joined(separator: ", "),
        ]
    }
}
