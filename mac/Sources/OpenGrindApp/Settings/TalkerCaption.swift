import OpenGrindCore
import OpenGrindLLM
import OpenGrindSession

/// The line under the talker in Settings → Models: how the talker will actually run with the
/// chosen provider, model and effort. It used to say "with thinking off for speed" for every
/// model, which Opus 5.5 can't do; the session gives a reasoning talker room to reason instead
/// (`OpenGrindSettings.engineSettings`), and the caption is read off the same settings.
enum TalkerCaption {
    static func text(for settings: OpenGrindSettings) -> String {
        let chosen = settings.models.talker
        if chosen.provider.usesConfiguredServer {
            let model = chosen.model.trimmingCharacters(in: .whitespaces)
            return "Says every interviewer line, from \(chosen.provider.displayName)\(model.isEmpty ? "" : " (\(model))"). "
                + "The effort and thinking settings aren't sent to it."
        }
        let engine = settings.engineSettings()
        let name = modelName(chosen)
        switch ModelCatalog.reasoning(provider: chosen.provider, model: chosen.model) {
        case .claude(let profile):
            switch profile.thinkingOff {
            case .alwaysOn:
                return alwaysReasons(name, at: "\(Format.effort(chosen.effort).lowercased()) effort")
            case .betweenTools:
                return "Says every interviewer line, with thinking at the lowest \(name) allows (it can't be turned off "
                    + "completely, which risks slower replies)." + lowered(chosen.effort, to: engine.talkerEffort ?? chosen.effort, name: name)
            case .disabled:
                return "Says every interviewer line, with thinking off for speed." + lowered(chosen.effort, to: engine.talkerEffort ?? chosen.effort, name: name)
            }
        case .levels(let levels):
            if levels.off != nil {
                return "Says every interviewer line, with reasoning off for speed."
            }
            return alwaysReasons(name, at: levels.levels.first ?? "its lowest level")
        case .geminiBudget(let off):
            return off != nil
                ? "Says every interviewer line, with thinking off for speed."
                : alwaysReasons(name, at: "its dynamic budget")
        case .none:
            return "Says every interviewer line; \(name) has no reasoning setting."
        }
    }

    private static func alwaysReasons(_ name: String, at level: String) -> String {
        "Says every interviewer line. \(name) can't turn thinking off, so it thinks before each line at \(level): "
            + "slower replies than a model with thinking off."
    }

    /// " Haiku 5.5 doesn't allow extra high effort with thinking off, so it runs at high."
    private static func lowered(_ chosen: Effort, to used: Effort, name: String) -> String {
        guard used != chosen else { return "" }
        return " \(name) doesn't allow \(Format.effort(chosen).lowercased()) effort with thinking off, "
            + "so it runs at \(Format.effort(used).lowercased())."
    }

    /// "Opus 5.5" for the known Claude ids, the catalogue's name for other known models, the
    /// id itself otherwise.
    static func modelName(_ choice: RoleModel) -> String {
        switch choice.model {
        case "claude-haiku-5-5": "Haiku 5.5"
        case "claude-sonnet-5-5": "Sonnet 5.5"
        case "claude-opus-5-5": "Opus 5.5"
        default: ModelCatalog.model(choice.model, provider: choice.provider)?.name ?? choice.model
        }
    }
}
