import OpenGrindCore

/// What the client must know about a Claude model to build a request it will accept.
/// Sources and reasoning are in docs/mac/modules/llm.md § Per-model capability table.
public struct AnthropicModelProfile: Sendable, Hashable {
    /// What `ThinkingMode.disabled` turns into on the wire.
    public enum ThinkingOff: Sendable, Hashable {
        /// `{"type": "disabled"}`.
        case disabled
        /// `{"type": "between_tools"}`: the lowest setting on Claude Sonnet 5.5, where
        /// `disabled` is a 400.
        case betweenTools
        /// Thinking can't be turned off; the `thinking` field is omitted (adaptive).
        case alwaysOn
    }

    public var thinkingOff: ThinkingOff
    /// The highest effort accepted while thinking is off; above it the API returns 400.
    /// Nil when there is no limit (or thinking can't be off at all).
    public var maxEffortWithThinkingOff: Effort?

    public init(thinkingOff: ThinkingOff, maxEffortWithThinkingOff: Effort?) {
        self.thinkingOff = thinkingOff; self.maxEffortWithThinkingOff = maxEffortWithThinkingOff
    }

    /// Known models by exact ID. These IDs have no date-suffixed variants, and prefix
    /// matching would be wrong anyway (`claude-opus-5-5` starts with `claude-opus-5`).
    public static let known: [String: AnthropicModelProfile] = [
        "claude-haiku-5-5": AnthropicModelProfile(thinkingOff: .disabled, maxEffortWithThinkingOff: .high),
        "claude-sonnet-5-5": AnthropicModelProfile(thinkingOff: .betweenTools, maxEffortWithThinkingOff: .high),
        "claude-opus-5-5": AnthropicModelProfile(thinkingOff: .alwaysOn, maxEffortWithThinkingOff: nil),
    ]

    /// Anything else: pass the caller's choice through unchanged and let the API decide.
    public static let unknown = AnthropicModelProfile(thinkingOff: .disabled, maxEffortWithThinkingOff: nil)

    public static func forModel(_ id: String) -> AnthropicModelProfile { known[id] ?? unknown }
}

extension Effort {
    /// Position on the effort ladder, for comparisons.
    var rank: Int {
        switch self {
        case .low: 0
        case .medium: 1
        case .high: 2
        case .xhigh: 3
        case .max: 4
        }
    }
}
