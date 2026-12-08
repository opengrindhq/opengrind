using OpenGrind.Core;
using OpenGrind.LLM;

namespace OpenGrind.Session;

/// A reasoning level a role can be set to: the effort saved, and what the client sends for it.
public sealed record EffortLevel(Effort Effort, string WireValue);

/// What a role's effort row can offer on a model: the levels that change what reaches the wire,
/// for the thinking mode that role's requests use.
///
/// `ModelReasoning.efforts` alone isn't enough, because the talker runs with thinking off, and then:
/// - Haiku 5.5 and Sonnet 5.5 take effort only up to `high`; `xhigh` and `max` are clamped to it
///   (`OpenGrindSettings.engineSettings`).
/// - A model with named levels gets `off`, or its lowest level, whatever effort is saved
///   (`ReasoningLevels.value`); Gemini 2.5 gets a zero budget where it has one.
///
/// The case `levels` is `LevelsCase`: it would clash with the property `Levels`.
public abstract record EffortSetting
{
    private EffortSetting() { }

    /// Nothing is sent that an effort would change: no reasoning setting, a server you run, or
    /// Gemini 2.5's budget for a role that thinks (efforts aren't mapped onto budgets).
    public sealed record None() : EffortSetting;
    /// The role decides: what is sent whatever effort is saved. `wireValue` null means nothing
    /// is sent (the model's own dynamic thinking); `isOff` whether it turns reasoning off.
    public sealed record Fixed(string? WireValue, bool IsOff) : EffortSetting;
    /// A choice, least reasoning first.
    public sealed record LevelsCase(List<EffortLevel> Value) : EffortSetting
    {
        public bool Equals(LevelsCase? other) => other is not null && Value.SequenceEqual(other.Value);
        public override int GetHashCode() => Value.Count;
    }

    public List<EffortLevel> Levels => this is LevelsCase levels ? levels.Value : [];
}

public static partial class ModelCatalog
{
    /// Every effort, least first.
    public static readonly Effort[] EffortLadder = [Effort.Low, Effort.Medium, Effort.High, Effort.Xhigh, Effort.Max];

    /// The thinking mode a role's requests are sent with: off for the talker
    /// (`EngineSettings.talkerThinking`), adaptive for the thinker and report
    /// (`EngineSettings.thinkerThinking`, `ReportGenerator`).
    public static ThinkingMode Thinking(ModelRole role) => role == ModelRole.Talker ? ThinkingMode.Disabled : ThinkingMode.Adaptive;

    /// What `role`'s effort row offers on `model` at `provider`.
    public static EffortSetting EffortSettingFor(ModelRole role, ModelProvider provider, string model)
    {
        var thinking = Thinking(role);
        switch (Reasoning(provider, model))
        {
            case ModelReasoning.Claude claude:
            {
                var profile = claude.Profile;
                IEnumerable<Effort> efforts = EffortLadder;
                // Thinking off is refused above the model's ceiling; the session clamps to it.
                if (thinking == ThinkingMode.Disabled && profile.ThinkingOff != AnthropicModelProfile.ThinkingOffType.AlwaysOn
                    && profile.MaxEffortWithThinkingOff is { } ceiling)
                {
                    efforts = efforts.Where(e => Rank(e) <= Rank(ceiling));
                }
                return new EffortSetting.LevelsCase(efforts.Select(e => new EffortLevel(e, RawEnum.Of(e))).ToList());
            }
            case ModelReasoning.Levels named:
            {
                var levels = named.Value;
                if (thinking == ThinkingMode.Disabled)
                {
                    if (levels.Value(ThinkingMode.Disabled, null) is not { } sent) return new EffortSetting.None();
                    return new EffortSetting.Fixed(sent, sent == levels.Off);
                }
                var offered = EffortLadder.Where(e => levels.Levels.Contains(RawEnum.Of(e))).ToList();
                return offered.Count == 0
                    ? new EffortSetting.None()
                    : new EffortSetting.LevelsCase(offered.Select(e => new EffortLevel(e, RawEnum.Of(e))).ToList());
            }
            case ModelReasoning.GeminiBudget budget:
                if (thinking != ThinkingMode.Disabled) return new EffortSetting.None();
                return budget.Off is { } off ? new EffortSetting.Fixed($"budget {off}", true) : new EffortSetting.Fixed(null, false);
            default:
                return new EffortSetting.None();
        }
    }

    /// The level `choice` actually runs at in `role`, as one of `effortSetting`'s levels: the
    /// saved effort if it is offered, else the one the client turns it into (the highest level
    /// at or below it, else the lowest), which is also how Claude's talker is clamped. Null when
    /// the row offers no choice.
    public static Effort? EffectiveEffort(RoleModel choice, ModelRole role)
    {
        var offered = EffortSettingFor(role, choice.Provider, choice.Model).Levels.Select(l => l.Effort).ToList();
        if (offered.Count == 0) return null;
        if (offered.Contains(choice.Effort)) return choice.Effort;
        var below = offered.Where(e => Rank(e) <= Rank(choice.Effort)).ToList();
        return below.Count > 0 ? below[^1] : offered[0];
    }

    internal static int Rank(Effort effort)
    {
        var i = Array.IndexOf(EffortLadder, effort);
        return i < 0 ? 0 : i;
    }
}
