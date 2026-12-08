import OpenGrindCore

/// The reasoning settings a model accepts as named levels (OpenAI's `reasoning.effort`,
/// Gemini 3's `thinkingLevel`, Groq's and OpenRouter's effort), and how a request's
/// `ThinkingMode` and `Effort` map onto them.
///
/// Sending a level a model doesn't list is a 400 on the providers that document it (GPT-6
/// Astra with `none`, Gemini 3.8 Flash with `minimal`), so every value sent comes from `levels`
/// or `off`.
public struct ReasoningLevels: Sendable, Hashable {
    /// Accepted levels from least to most reasoning, not counting `off`.
    public var levels: [String]
    /// The value that turns reasoning off, if the model has one (`none`). A model without it
    /// always reasons at least at `levels.first`.
    public var off: String?

    public init(_ levels: [String], off: String? = nil) {
        self.levels = levels; self.off = off
    }

    /// Whether reasoning can be turned off completely. When it can't, a talker capped at one
    /// spoken line's tokens can reason its way to the cap (the session raises the cap).
    public var canTurnOff: Bool { off != nil }

    /// The value to send, or nil to send nothing (the provider's default).
    ///
    /// - `.disabled`: `off`, else the lowest level.
    /// - an effort: the highest level at or below it (`xhigh` on a model that stops at `high`
    ///   is `high`); the lowest level if every level is above it.
    /// - `.adaptive` or `.providerDefault` without an effort: nothing.
    public func value(thinking: ThinkingMode, effort: Effort?) -> String? {
        if thinking == .disabled { return off ?? levels.first }
        guard let effort else { return nil }
        if levels.contains(effort.rawValue) { return effort.rawValue }
        let wanted = Self.rank(effort.rawValue)
        return levels.last { Self.rank($0) <= wanted } ?? levels.first
    }

    /// Position on the shared ladder: none < minimal < low < medium < high < xhigh < max.
    static func rank(_ level: String) -> Int {
        ["none", "minimal", "low", "medium", "high", "xhigh", "max"].firstIndex(of: level) ?? 3
    }
}
