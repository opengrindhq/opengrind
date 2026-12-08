import Foundation
import OpenGrindCore

/// Upgrades settings JSON written by an older build before it is read (`Backfilled.upgrade`),
/// wherever settings are saved: `settings.json` and each session's `config.json`.
///
/// Version 1 → 2: one provider for every role became a provider per role. A version 1 file
/// said `provider.kind: "localOpenAICompatible"` with `localModel` and `localRoles`; each of
/// those roles becomes the custom server running `localModel`, and the Claude model it had
/// is kept in `models.previous`, so switching the role back to Claude restores it. Roles that
/// weren't local stay Claude, which is what a missing `provider` reads as.
enum SettingsMigration {
    /// The upgraded JSON, stamped with the current version, so a session's settings read the
    /// same as the settings file (whose store stamps it too).
    static func upgrade(_ json: JSONValue) -> JSONValue {
        withAssistant(upgradingVersion(json))
    }

    /// A file written before the Codebase assistant gets the talker's choice as its assistant, not the default
    /// Claude model: a person whose talker runs elsewhere would otherwise need a key they never gave.
    static func withAssistant(_ json: JSONValue) -> JSONValue {
        guard case .object(var file) = json, case .object(var models)? = file["models"], models["assistant"] == nil,
              let talker = models["talker"]
        else { return json }
        models["assistant"] = talker
        file["models"] = .object(models)
        return .object(file)
    }

    private static func upgradingVersion(_ json: JSONValue) -> JSONValue {
        guard case .object(var file) = json else { return json }
        let version = file["version"]?.intValue ?? 1
        guard version < Int64(OpenGrindSettings.currentVersion) else { return json }
        file["version"] = .int(Int64(OpenGrindSettings.currentVersion))
        guard case .object(var provider)? = file["provider"], let kind = provider["kind"]?.stringValue else { return .object(file) }

        // The keys version 2 doesn't have; dropped so they can't be read twice.
        let localModel = provider["localModel"]?.stringValue?.trimmingCharacters(in: .whitespaces) ?? ""
        let localRoles = provider["localRoles"]?.arrayValue?.compactMap { $0.stringValue.flatMap(ModelRole.init(rawValue:)) }
            ?? ModelRole.allCases
        provider["kind"] = nil
        provider["localModel"] = nil
        provider["localRoles"] = nil
        file["provider"] = .object(provider)

        guard kind == "localOpenAICompatible" else { return .object(file) }
        var models = file["models"]?.objectValue ?? [:]
        var previous = models["previous"]?.objectValue ?? [:]
        let defaults = ModelSettings()
        for role in localRoles {
            var old = models[role.rawValue]?.objectValue ?? [:]
            guard old["provider"] == nil else { continue }
            let effort = old["effort"] ?? .string(defaults[role].effort.rawValue)
            old["provider"] = .string(ModelProvider.anthropic.rawValue)
            old["model"] = old["model"] ?? .string(defaults[role].model)
            old["effort"] = effort
            previous[ModelSettings.previousKey(role, .anthropic)] = .object(old)
            models[role.rawValue] = [
                "provider": .string(ModelProvider.custom.rawValue),
                "model": .string(localModel),
                "effort": effort,
            ]
        }
        models["previous"] = .object(previous)
        file["models"] = .object(models)
        return .object(file)
    }
}
