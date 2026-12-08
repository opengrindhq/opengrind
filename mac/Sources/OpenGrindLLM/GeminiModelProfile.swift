import OpenGrindCore

/// How a Gemini model takes its thinking setting (`generationConfig.thinkingConfig`). From the
/// Gemini API's thinking page on 30 Oct 2026; reasoning in docs/mac/modules/llm.md § Gemini.
public enum GeminiModelProfile: Sendable, Hashable {
    /// Gemini 3 and 4: `thinkingLevel`. None of them can turn thinking off: `minimal` (Flash-Lite,
    /// 3.6 Flash) "does not guarantee thinking is off", and 4 Argon and 3.8 Flash reject it.
    case levels(ReasoningLevels)
    /// Gemini 2.5: `thinkingBudget`. `off` is the budget that disables thinking (0 on Flash and
    /// Flash-Lite), nil where it can't be disabled (2.5 Pro). Efforts aren't mapped onto
    /// budgets: the model's dynamic default is used.
    case budget(off: Int?)
    /// Not a thinking model, or not known: no `thinkingConfig` at all, which "returns an
    /// error" on a model that doesn't think.
    case none

    private static let lowMediumHigh = ReasoningLevels(["low", "medium", "high"])
    private static let fromMinimal = ReasoningLevels(["minimal", "low", "medium", "high"])

    public static let known: [String: GeminiModelProfile] = [
        "gemini-4-argon": .levels(lowMediumHigh),
        "gemini-3.8-flash": .levels(lowMediumHigh),
        "gemini-3.6-flash": .levels(fromMinimal),
        "gemini-3.5-flash-lite": .levels(fromMinimal),
        "gemini-3.1-flash-lite": .levels(fromMinimal),
        // Not in the generateContent thinking table; the Interactions API's table lists low,
        // medium and high, defaulting to high.
        "gemini-3.1-pro-preview": .levels(lowMediumHigh),
        "gemini-2.5-pro": .budget(off: nil),
        "gemini-2.5-flash": .budget(off: 0),
        "gemini-2.5-flash-lite": .budget(off: 0),
    ]

    /// Exact ids first; then by family, so a typed id like `gemini-3.9-flash` still gets a
    /// thinking setting (low/medium/high, which every Gemini 3 and 4 model accepts).
    public static func forModel(_ id: String) -> GeminiModelProfile {
        if let exact = known[id] { return exact }
        if id.hasPrefix("gemini-2.5-pro") { return .budget(off: nil) }
        if id.hasPrefix("gemini-2.5-flash") { return .budget(off: 0) }
        if id.hasPrefix("gemini-3") || id.hasPrefix("gemini-4") { return .levels(lowMediumHigh) }
        return .none
    }

    /// Whether the talker can run without thinking.
    public var canTurnOff: Bool {
        switch self {
        case .levels(let levels): levels.canTurnOff
        case .budget(let off): off != nil
        case .none: true
        }
    }
}
