import OpenGrindCore

/// The `reasoning.effort` values each OpenAI model accepts, from the models page and the
/// reasoning guide on 30 Oct 2026. Only Terra and Luna take `none`; Astra answers `none` with a
/// 400, and Sol "doesn't accept `none` or `minimal`".
public enum OpenAIModelProfile {
    private static let fromLow = ReasoningLevels(["low", "medium", "high", "xhigh", "max"])
    private static let fromNone = ReasoningLevels(["low", "medium", "high", "xhigh", "max"], off: "none")

    public static let known: [String: ReasoningLevels] = [
        "gpt-6-astra": fromLow,
        "gpt-6.1-sol": fromLow,
        "gpt-6.1-terra": fromNone,
        "gpt-6-luna": fromNone,
    ]

    /// Anything else gets low/medium/high, the values every reasoning model so far accepts. A
    /// model that takes no reasoning at all answers with a 400 naming the parameter, and the
    /// client stops sending it (`OpenAIResponsesClient`).
    public static let unknown = ReasoningLevels(["low", "medium", "high"])

    /// Exact ids, then dated snapshots of a known model (`gpt-6.1-sol-2026-09-01`).
    public static func forModel(_ id: String) -> ReasoningLevels {
        knownID(id).map { known[$0]! } ?? unknown
    }

    /// Whether `id` is a known model or a dated snapshot of one.
    public static func isKnown(_ id: String) -> Bool { knownID(id) != nil }

    private static func knownID(_ id: String) -> String? {
        if known[id] != nil { return id }
        return known.keys.filter({ id.hasPrefix($0 + "-") }).max(by: { $0.count < $1.count })
    }
}
