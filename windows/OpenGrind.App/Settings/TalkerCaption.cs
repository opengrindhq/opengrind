using OpenGrind.Core;
using OpenGrind.LLM;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The line under the talker in Settings → Models: how the talker will actually run with the chosen provider, model and effort. It used to say "with
/// thinking off for speed" for every model, which Opus 5.5 can't do; the session gives a reasoning talker room to reason instead
/// (`OpenGrindSettings.EngineSettings`), and the caption is read off the same settings.
public static class TalkerCaption
{
    public static string Text(OpenGrindSettings settings)
    {
        var chosen = settings.Models.Talker;
        if (chosen.Provider.UsesConfiguredServer)
        {
            var model = chosen.Model.Trim(' ', '\t');
            return $"Says every interviewer line, from {chosen.Provider.DisplayName}{(model.Length == 0 ? "" : $" ({model})")}. "
                + "The effort and thinking settings aren't sent to it.";
        }
        var engine = settings.EngineSettings();
        var name = ModelName(chosen);
        switch (ModelCatalog.Reasoning(chosen.Provider, chosen.Model))
        {
            case ModelReasoning.Claude claude:
                switch (claude.Profile.ThinkingOff)
                {
                    case AnthropicModelProfile.ThinkingOffType.AlwaysOn:
                        return AlwaysReasons(name, $"{Format.Effort(chosen.Effort).ToLowerInvariant()} effort");
                    case AnthropicModelProfile.ThinkingOffType.BetweenTools:
                        return $"Says every interviewer line, with thinking at the lowest {name} allows (it can't be turned off "
                            + "completely, which risks slower replies)." + Lowered(chosen.Effort, engine.TalkerEffort ?? chosen.Effort, name);
                    default:
                        return "Says every interviewer line, with thinking off for speed." + Lowered(chosen.Effort, engine.TalkerEffort ?? chosen.Effort, name);
                }
            case ModelReasoning.Levels levels:
                if (levels.Value.Off is not null) return "Says every interviewer line, with reasoning off for speed.";
                return AlwaysReasons(name, levels.Value.Levels.FirstOrDefault() ?? "its lowest level");
            case ModelReasoning.GeminiBudget budget:
                return budget.Off is not null
                    ? "Says every interviewer line, with thinking off for speed."
                    : AlwaysReasons(name, "its dynamic budget");
            default:
                return $"Says every interviewer line; {name} has no reasoning setting.";
        }
    }

    private static string AlwaysReasons(string name, string level) =>
        $"Says every interviewer line. {name} can't turn thinking off, so it thinks before each line at {level}: "
        + "slower replies than a model with thinking off.";

    /// " Haiku 5.5 doesn't allow extra high effort with thinking off, so it runs at high."
    private static string Lowered(Effort chosen, Effort used, string name)
    {
        if (used == chosen) return "";
        return $" {name} doesn't allow {Format.Effort(chosen).ToLowerInvariant()} effort with thinking off, "
            + $"so it runs at {Format.Effort(used).ToLowerInvariant()}.";
    }

    /// "Opus 5.5" for the known Claude ids, the catalogue's name for other known models, the id itself otherwise.
    public static string ModelName(RoleModel choice) => choice.Model switch
    {
        "claude-haiku-5-5" => "Haiku 5.5",
        "claude-sonnet-5-5" => "Sonnet 5.5",
        "claude-opus-5-5" => "Opus 5.5",
        _ => ModelCatalog.Model(choice.Model, choice.Provider)?.Name ?? choice.Model,
    };
}
