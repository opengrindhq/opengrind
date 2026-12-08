using OpenGrind.Core;

namespace OpenGrind.LLM;

/// The reasoning settings a model accepts as named levels (OpenAI's `reasoning.effort`,
/// Gemini 3's `thinkingLevel`, Groq's and OpenRouter's effort), and how a request's
/// `ThinkingMode` and `Effort` map onto them.
///
/// Sending a level a model doesn't list is a 400 on the providers that document it (GPT-6
/// Astra with `none`, Gemini 3.8 Flash with `minimal`), so every value sent comes from `levels`
/// or `off`.
public sealed record ReasoningLevels
{
    /// Accepted levels from least to most reasoning, not counting `off`.
    public List<string> Levels { get; set; }
    /// The value that turns reasoning off, if the model has one (`none`). A model without it
    /// always reasons at least at `levels.first`.
    public string? Off { get; set; }

    public ReasoningLevels(List<string> levels, string? off = null)
    {
        Levels = levels; Off = off;
    }

    /// Whether reasoning can be turned off completely. When it can't, a talker capped at one
    /// spoken line's tokens can reason its way to the cap (the session raises the cap).
    public bool CanTurnOff => Off is not null;

    /// The value to send, or null to send nothing (the provider's default).
    ///
    /// - `.disabled`: `off`, else the lowest level.
    /// - an effort: the highest level at or below it (`xhigh` on a model that stops at `high`
    ///   is `high`); the lowest level if every level is above it.
    /// - `.adaptive` or `.providerDefault` without an effort: nothing.
    public string? Value(ThinkingMode thinking, Effort? effort)
    {
        if (thinking == ThinkingMode.Disabled) return Off ?? Levels.FirstOrDefault();
        if (effort is not { } e) return null;
        var raw = RawEnum.Of(e);
        if (Levels.Contains(raw)) return raw;
        var wanted = Rank(raw);
        return Levels.LastOrDefault(l => Rank(l) <= wanted) ?? Levels.FirstOrDefault();
    }

    /// Position on the shared ladder: none < minimal < low < medium < high < xhigh < max.
    internal static int Rank(string level)
    {
        var i = Array.IndexOf(["none", "minimal", "low", "medium", "high", "xhigh", "max"], level);
        return i < 0 ? 3 : i;
    }

    /// Swift's synthesized `==`: the levels by content.
    public bool Equals(ReasoningLevels? other) => other is not null && Levels.SequenceEqual(other.Levels) && Off == other.Off;

    public override int GetHashCode() => HashCode.Combine(string.Join(",", Levels), Off);
}
