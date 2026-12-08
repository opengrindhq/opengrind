using OpenGrind.Core;

namespace OpenGrind.Session;

/// Upgrades settings JSON written by an older build before it is read (`IBackfilled.Upgrade`),
/// wherever settings are saved: `settings.json` and each session's `config.json`.
///
/// Version 1 → 2: one provider for every role became a provider per role. A version 1 file
/// said `provider.kind: "localOpenAICompatible"` with `localModel` and `localRoles`; each of
/// those roles becomes the custom server running `localModel`, and the Claude model it had
/// is kept in `models.previous`, so switching the role back to Claude restores it. Roles that
/// weren't local stay Claude, which is what a missing `provider` reads as.
internal static class SettingsMigration
{
    /// The upgraded JSON, stamped with the current version, so a session's settings read the
    /// same as the settings file (whose store stamps it too).
    public static JSONValue Upgrade(JSONValue json) => WithAssistant(UpgradingVersion(json));

    /// A file written before the Codebase assistant gets the talker's choice as its assistant, not the default
    /// Claude model: a person whose talker runs elsewhere would otherwise need a key they never gave.
    public static JSONValue WithAssistant(JSONValue json)
    {
        if (json is not JSONValue.Object file || file.Value.GetValueOrDefault("models") is not JSONValue.Object models
            || models.Value.ContainsKey("assistant") || models.Value.GetValueOrDefault("talker") is not { } talker)
        {
            return json;
        }
        var newModels = new Dictionary<string, JSONValue>(models.Value) { ["assistant"] = talker };
        return new JSONValue.Object(new Dictionary<string, JSONValue>(file.Value) { ["models"] = new JSONValue.Object(newModels) });
    }

    private static JSONValue UpgradingVersion(JSONValue json)
    {
        if (json is not JSONValue.Object fileObject) return json;
        var file = new Dictionary<string, JSONValue>(fileObject.Value);
        var version = file.GetValueOrDefault("version")?.IntValue ?? 1;
        if (version >= OpenGrindSettings.CurrentVersion) return json;
        file["version"] = new JSONValue.Int(OpenGrindSettings.CurrentVersion);
        if (file.GetValueOrDefault("provider") is not JSONValue.Object providerObject
            || providerObject.Value.GetValueOrDefault("kind")?.StringValue is not { } kind)
        {
            return new JSONValue.Object(file);
        }
        var provider = new Dictionary<string, JSONValue>(providerObject.Value);

        // The keys version 2 doesn't have; dropped so they can't be read twice.
        var localModel = provider.GetValueOrDefault("localModel")?.StringValue?.Trim(' ') ?? "";
        var localRoles = provider.GetValueOrDefault("localRoles")?.ArrayValue?
            .Select(r => r.StringValue is { } s ? RawEnum.Parse<ModelRole>(s) : null).OfType<ModelRole>().ToList()
            ?? Enum.GetValues<ModelRole>().ToList();
        provider.Remove("kind");
        provider.Remove("localModel");
        provider.Remove("localRoles");
        file["provider"] = new JSONValue.Object(provider);

        if (kind != "localOpenAICompatible") return new JSONValue.Object(file);
        var models = new Dictionary<string, JSONValue>(file.GetValueOrDefault("models")?.ObjectValue ?? []);
        var previous = new Dictionary<string, JSONValue>(models.GetValueOrDefault("previous")?.ObjectValue ?? []);
        var defaults = new ModelSettings();
        foreach (var role in localRoles)
        {
            var old = new Dictionary<string, JSONValue>(models.GetValueOrDefault(role.Id)?.ObjectValue ?? []);
            if (old.ContainsKey("provider")) continue;
            var effort = old.GetValueOrDefault("effort") ?? new JSONValue.String(RawEnum.Of(defaults[role].Effort));
            old["provider"] = new JSONValue.String(ModelProvider.Anthropic.Id);
            old["model"] = old.GetValueOrDefault("model") ?? new JSONValue.String(defaults[role].Model);
            old["effort"] = effort;
            previous[ModelSettings.PreviousKey(role, ModelProvider.Anthropic)] = new JSONValue.Object(old);
            models[role.Id] = new JSONValue.Object(new Dictionary<string, JSONValue>
            {
                ["provider"] = new JSONValue.String(ModelProvider.Custom.Id),
                ["model"] = new JSONValue.String(localModel),
                ["effort"] = effort,
            });
        }
        models["previous"] = new JSONValue.Object(previous);
        file["models"] = new JSONValue.Object(models);
        return new JSONValue.Object(file);
    }
}
