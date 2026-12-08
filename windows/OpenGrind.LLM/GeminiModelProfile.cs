namespace OpenGrind.LLM;

/// How a Gemini model takes its thinking setting (`generationConfig.thinkingConfig`). From the
/// Gemini API's thinking page on 30 Oct 2026; reasoning in docs/mac/modules/llm.md § Gemini.
public abstract record GeminiModelProfile
{
    private GeminiModelProfile() { }

    /// Gemini 3 and 4: `thinkingLevel`. None of them can turn thinking off: `minimal` (Flash-Lite,
    /// 3.6 Flash) "does not guarantee thinking is off", and 4 Argon and 3.8 Flash reject it.
    public sealed record Levels(ReasoningLevels Value) : GeminiModelProfile;
    /// Gemini 2.5: `thinkingBudget`. `off` is the budget that disables thinking (0 on Flash and
    /// Flash-Lite), null where it can't be disabled (2.5 Pro). Efforts aren't mapped onto
    /// budgets: the model's dynamic default is used.
    public sealed record Budget(int? Off) : GeminiModelProfile;
    /// Not a thinking model, or not known: no `thinkingConfig` at all, which "returns an
    /// error" on a model that doesn't think.
    public sealed record None() : GeminiModelProfile;

    private static readonly ReasoningLevels LowMediumHigh = new(["low", "medium", "high"]);
    private static readonly ReasoningLevels FromMinimal = new(["minimal", "low", "medium", "high"]);

    public static readonly Dictionary<string, GeminiModelProfile> Known = new()
    {
        ["gemini-4-argon"] = new Levels(LowMediumHigh),
        ["gemini-3.8-flash"] = new Levels(LowMediumHigh),
        ["gemini-3.6-flash"] = new Levels(FromMinimal),
        ["gemini-3.5-flash-lite"] = new Levels(FromMinimal),
        ["gemini-3.1-flash-lite"] = new Levels(FromMinimal),
        // Not in the generateContent thinking table; the Interactions API's table lists low,
        // medium and high, defaulting to high.
        ["gemini-3.1-pro-preview"] = new Levels(LowMediumHigh),
        ["gemini-2.5-pro"] = new Budget(null),
        ["gemini-2.5-flash"] = new Budget(0),
        ["gemini-2.5-flash-lite"] = new Budget(0),
    };

    /// Exact ids first; then by family, so a typed id like `gemini-3.9-flash` still gets a
    /// thinking setting (low/medium/high, which every Gemini 3 and 4 model accepts).
    public static GeminiModelProfile ForModel(string id)
    {
        if (Known.TryGetValue(id, out var exact)) return exact;
        if (id.StartsWith("gemini-2.5-pro", StringComparison.Ordinal)) return new Budget(null);
        if (id.StartsWith("gemini-2.5-flash", StringComparison.Ordinal)) return new Budget(0);
        if (id.StartsWith("gemini-3", StringComparison.Ordinal) || id.StartsWith("gemini-4", StringComparison.Ordinal)) return new Levels(LowMediumHigh);
        return new None();
    }

    /// Whether the talker can run without thinking.
    public bool CanTurnOff => this switch
    {
        Levels levels => levels.Value.CanTurnOff,
        Budget budget => budget.Off is not null,
        _ => true,
    };
}
