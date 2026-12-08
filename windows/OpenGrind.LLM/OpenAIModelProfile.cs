namespace OpenGrind.LLM;

/// The `reasoning.effort` values each OpenAI model accepts, from the models page and the
/// reasoning guide on 30 Oct 2026. Only Terra and Luna take `none`; Astra answers `none` with a
/// 400, and Sol "doesn't accept `none` or `minimal`".
public static class OpenAIModelProfile
{
    private static readonly ReasoningLevels FromLow = new(["low", "medium", "high", "xhigh", "max"]);
    private static readonly ReasoningLevels FromNone = new(["low", "medium", "high", "xhigh", "max"], off: "none");

    public static readonly Dictionary<string, ReasoningLevels> Known = new()
    {
        ["gpt-6-astra"] = FromLow,
        ["gpt-6.1-sol"] = FromLow,
        ["gpt-6.1-terra"] = FromNone,
        ["gpt-6-luna"] = FromNone,
    };

    /// Anything else gets low/medium/high, the values every reasoning model so far accepts. A
    /// model that takes no reasoning at all answers with a 400 naming the parameter, and the
    /// client stops sending it (`OpenAIResponsesClient`).
    public static readonly ReasoningLevels Unknown = new(["low", "medium", "high"]);

    /// Exact ids, then dated snapshots of a known model (`gpt-6.1-sol-2026-09-01`).
    public static ReasoningLevels ForModel(string id) => KnownID(id) is { } known ? Known[known] : Unknown;

    /// Whether `id` is a known model or a dated snapshot of one.
    public static bool IsKnown(string id) => KnownID(id) is not null;

    private static string? KnownID(string id)
    {
        if (Known.ContainsKey(id)) return id;
        return Known.Keys.Where(k => id.StartsWith(k + "-", StringComparison.Ordinal)).MaxBy(k => k.Length);
    }
}
