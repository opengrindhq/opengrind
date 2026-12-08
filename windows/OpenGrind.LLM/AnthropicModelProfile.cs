using OpenGrind.Core;

namespace OpenGrind.LLM;

/// What the client must know about a Claude model to build a request it will accept.
/// Sources and reasoning are in docs/mac/modules/llm.md § Per-model capability table.
public sealed record AnthropicModelProfile
{
    /// What `ThinkingMode.disabled` turns into on the wire.
    public enum ThinkingOffType
    {
        /// `{"type": "disabled"}`.
        Disabled,
        /// `{"type": "between_tools"}`: the lowest setting on Claude Sonnet 5.5, where
        /// `disabled` is a 400.
        BetweenTools,
        /// Thinking can't be turned off; the `thinking` field is omitted (adaptive).
        AlwaysOn,
    }

    public ThinkingOffType ThinkingOff { get; set; }
    /// The highest effort accepted while thinking is off; above it the API returns 400.
    /// Null when there is no limit (or thinking can't be off at all).
    public Effort? MaxEffortWithThinkingOff { get; set; }

    public AnthropicModelProfile(ThinkingOffType thinkingOff, Effort? maxEffortWithThinkingOff)
    {
        ThinkingOff = thinkingOff; MaxEffortWithThinkingOff = maxEffortWithThinkingOff;
    }

    /// Known models by exact ID. These IDs have no date-suffixed variants, and prefix
    /// matching would be wrong anyway (`claude-opus-5-5` starts with `claude-opus-5`).
    public static readonly Dictionary<string, AnthropicModelProfile> Known = new()
    {
        ["claude-haiku-5-5"] = new AnthropicModelProfile(ThinkingOffType.Disabled, Effort.High),
        ["claude-sonnet-5-5"] = new AnthropicModelProfile(ThinkingOffType.BetweenTools, Effort.High),
        ["claude-opus-5-5"] = new AnthropicModelProfile(ThinkingOffType.AlwaysOn, null),
    };

    /// Anything else: pass the caller's choice through unchanged and let the API decide.
    public static readonly AnthropicModelProfile Unknown = new(ThinkingOffType.Disabled, null);

    public static AnthropicModelProfile ForModel(string id) => Known.GetValueOrDefault(id) ?? Unknown;
}

/// Swift's `extension Effort` in AnthropicModelProfile.swift.
internal static class AnthropicModelProfileExtensions
{
    extension(Effort effort)
    {
        /// Position on the effort ladder, for comparisons.
        internal int Rank => effort switch
        {
            Effort.Low => 0,
            Effort.Medium => 1,
            Effort.High => 2,
            Effort.Xhigh => 3,
            Effort.Max => 4,
            _ => throw new ArgumentOutOfRangeException(nameof(effort)),
        };
    }
}
