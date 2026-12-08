import OpenGrindCore
import OpenGrindLLM

/// A reasoning level a role can be set to: the effort saved, and what the client sends for it.
public struct EffortLevel: Sendable, Hashable {
    public var effort: Effort
    /// The provider's own word for it, as sent: `low`, `xhigh`.
    public var wireValue: String
}

/// What a role's effort row can offer on a model: the levels that change what reaches the wire,
/// for the thinking mode that role's requests use.
///
/// `ModelReasoning.efforts` alone isn't enough, because the talker runs with thinking off, and then:
/// - Haiku 5.5 and Sonnet 5.5 take effort only up to `high`; `xhigh` and `max` are clamped to it
///   (`OpenGrindSettings.engineSettings`).
/// - A model with named levels gets `off`, or its lowest level, whatever effort is saved
///   (`ReasoningLevels.value`); Gemini 2.5 gets a zero budget where it has one.
public enum EffortSetting: Sendable, Hashable {
    /// Nothing is sent that an effort would change: no reasoning setting, a server you run, or
    /// Gemini 2.5's budget for a role that thinks (efforts aren't mapped onto budgets).
    case none
    /// The role decides: what is sent whatever effort is saved. `wireValue` nil means nothing
    /// is sent (the model's own dynamic thinking); `isOff` whether it turns reasoning off.
    case fixed(wireValue: String?, isOff: Bool)
    /// A choice, least reasoning first.
    case levels([EffortLevel])

    public var levels: [EffortLevel] {
        if case .levels(let levels) = self { return levels }
        return []
    }
}

extension ModelCatalog {
    /// Every effort, least first.
    public static let effortLadder: [Effort] = [.low, .medium, .high, .xhigh, .max]

    /// The thinking mode a role's requests are sent with: off for the talker
    /// (`EngineSettings.talkerThinking`), adaptive for the thinker and report
    /// (`EngineSettings.thinkerThinking`, `ReportGenerator`).
    public static func thinking(for role: ModelRole) -> ThinkingMode {
        role == .talker ? .disabled : .adaptive
    }

    /// What `role`'s effort row offers on `model` at `provider`.
    public static func effortSetting(for role: ModelRole, provider: ModelProvider, model: String) -> EffortSetting {
        let thinking = thinking(for: role)
        switch reasoning(provider: provider, model: model) {
        case .claude(let profile):
            var efforts = effortLadder
            // Thinking off is refused above the model's ceiling; the session clamps to it.
            if thinking == .disabled, profile.thinkingOff != .alwaysOn, let ceiling = profile.maxEffortWithThinkingOff {
                efforts = efforts.filter { rank($0) <= rank(ceiling) }
            }
            return .levels(efforts.map { EffortLevel(effort: $0, wireValue: $0.rawValue) })
        case .levels(let levels):
            if thinking == .disabled {
                guard let sent = levels.value(thinking: .disabled, effort: nil) else { return .none }
                return .fixed(wireValue: sent, isOff: sent == levels.off)
            }
            let offered = effortLadder.filter { levels.levels.contains($0.rawValue) }
            return offered.isEmpty ? .none : .levels(offered.map { EffortLevel(effort: $0, wireValue: $0.rawValue) })
        case .geminiBudget(let off):
            guard thinking == .disabled else { return .none }
            return off.map { .fixed(wireValue: "budget \($0)", isOff: true) } ?? .fixed(wireValue: nil, isOff: false)
        case .none:
            return .none
        }
    }

    /// The level `choice` actually runs at in `role`, as one of `effortSetting`'s levels: the
    /// saved effort if it is offered, else the one the client turns it into (the highest level
    /// at or below it, else the lowest), which is also how Claude's talker is clamped. Nil when
    /// the row offers no choice.
    public static func effectiveEffort(_ choice: RoleModel, in role: ModelRole) -> Effort? {
        let offered = effortSetting(for: role, provider: choice.provider, model: choice.model).levels.map(\.effort)
        guard !offered.isEmpty else { return nil }
        if offered.contains(choice.effort) { return choice.effort }
        return offered.last { rank($0) <= rank(choice.effort) } ?? offered.first
    }

    static func rank(_ effort: Effort) -> Int { effortLadder.firstIndex(of: effort) ?? 0 }
}
