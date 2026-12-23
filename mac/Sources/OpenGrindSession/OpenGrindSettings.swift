import Foundation
import OpenGrindCore
import OpenGrindLLM

/// The five jobs a language model does in OpenGrind.
public enum ModelRole: String, Codable, Sendable, Hashable, CaseIterable, Identifiable {
    /// Every spoken line (Claude Haiku 5.5, thinking off).
    case talker
    /// Background notebook and playbook (Claude Sonnet 5.5).
    case thinker
    /// The post-interview report (Claude Opus 5.5), and Learn's summary.
    case report
    /// Every line Learn's mentor says: the talker of a Learn session (Claude Sonnet 5.5, thinking
    /// off). An interview never uses it.
    case teacher
    /// The Codebase room's assistant, in its With AI formats only: the talker's fast model by default. Its strong
    /// model on request is the thinker's, so it needs no second role.
    case assistant

    public var id: String { rawValue }
    public var displayName: String {
        switch self {
        case .talker: "Talker"
        case .thinker: "Thinker"
        case .report: "Report"
        case .teacher: "Teacher"
        case .assistant: "Assistant"
        }
    }

    /// The role whose model speaks in a session of `purpose`: the talker in an interview, the
    /// teacher in Learn. A Learn session runs its teacher in the talker's place, so the engine,
    /// the cache keeper and the failure handling all say "talker"; this maps them back.
    public static func voice(for purpose: SessionPurpose) -> ModelRole { purpose == .interview ? .talker : .teacher }
}

/// Everything the user can set in Settings, persisted as `settings.json`.
///
/// Read leniently wherever it was saved (`settings.json`, and each session's `config.json`): a
/// key missing from the file takes its default, at any depth, so a file written by an older
/// version still loads and new settings appear with their defaults (`Backfill`). Decoding one
/// with a plain `JSONDecoder` is strict and fails on an older file. `version` is for
/// migrations that need more than that.
public struct OpenGrindSettings: Codable, Sendable, Hashable {
    /// The settings format this build writes.
    /// Version 2 (30 Oct 2026) moved the provider from one setting for every role into each
    /// role (`RoleModel.provider`); `SettingsMigration` reads version 1 files.
    public static let currentVersion = 2

    public var version = OpenGrindSettings.currentVersion
    /// Addresses of the servers you run (Ollama, LM Studio, a custom URL) and how they are
    /// sampled. Which provider answers each role is in `models`.
    public var provider = ProviderSettings()
    /// Provider, model id and effort per role.
    public var models = ModelSettings()
    /// The interviewer's voice.
    public var voice = VoiceSettings()
    /// Voices cloned from a recording, oldest first. One is chosen through `voice`
    /// (`VoiceSettings.clone(_:)`).
    public var clonedVoices: [ClonedVoice] = []
    /// How fast the interviewer speaks, whichever voice it is. Lessons don't use it.
    public var speakingSpeed = SpeakingSpeed.normal
    /// The lesson speed last chosen in a Learn room (`LessonSpeed`): the next lesson starts at it.
    public var lessonSpeed = 1.0
    /// Patient ↔ snappy; see `TurnTakingSensitivity`.
    public var turnTaking = TurnTakingSensitivity.balanced
    /// The candidate's side: the recogniser's dictionary.
    public var recognition = RecognitionSettings()
    /// How hard the ears listen, and push-to-talk.
    public var hearing = HearingSettings()
    /// What the setup screen starts with.
    public var interview = InterviewDefaults()
    /// What you are preparing for, from the first screen or Home's Change: which tabs Home has, which lists come first, and the role and
    /// level a company's page opens at.
    public var preparing = Preparing()
    /// Whether the report is written when an interview ends (Settings → Interview).
    public var reportAfterInterview = ReportPolicy.ask
    /// Light, dark, or the system's, for the whole app (the editor follows unless pinned). Light until you choose: long explanations
    /// read best on it. A saved file keeps what it says.
    public var appearance = AppAppearance.light
    /// The colour theme's id (Settings → Appearance → Colour). The app's
    /// `Resources/Themes/themes.json` lists them; empty (nothing chosen yet) or an id it no longer
    /// lists reads as that file's default, so no theme is named here.
    public var accent = ""
    /// Whether the app icon in the Dock and the app switcher takes the colour theme's.
    public var appIconMatchesAccent = true
    public var editor = EditorSettings()
    /// Interviewer captions in the interview room (on by default; docs/mac/ui.md).
    public var showCaptions = true
    /// Settings → Appearance → Reduce animations: Home's drawings and the app's other decoration stay still. Nil until you choose, and
    /// then it is on only on a low-end machine (`LowEndMachine`). The system's own Reduce Motion stills them either way.
    public var reduceAnimations: Bool?
    public var debug = DebugSettings()
    /// Where the catalog is read from and where posts go.
    public var community = CommunitySettings()
    public init() {}

    /// Whether the decoration stays still: your choice in Settings, else whether the machine is `lowEnd`.
    public func reducesAnimations(lowEnd: Bool) -> Bool { reduceAnimations ?? lowEnd }

    /// The engine's settings for an interview: models and efforts from `models`, end-of-turn
    /// thresholds from `turnTaking`, everything else from `base`.
    ///
    /// The talker runs with thinking off, and Claude rejects thinking-off above
    /// a per-model effort (`high` on Haiku 5.5 and Sonnet 5.5), which would fail every talker
    /// turn; the effort is clamped to what the model accepts.
    ///
    /// A talker that reasons anyway gets `talkerMaxTokensWhenThinking` instead of the cap sized
    /// for one spoken line: Opus 5.5, GPT-6 Astra and Sol, Gemini 3.8 Flash and 4 Argon, GPT-OSS
    /// can't turn it off, or `base` asks for thinking. Reasoning counts toward the output
    /// limit on every provider, and a turn that spends 250 tokens thinking ends with no text,
    /// which the engine treats like [WAIT]. Servers you run yourself keep the line-sized cap
    /// (nothing is sent to switch their thinking on or off).
    public func engineSettings(base: EngineSettings = EngineSettings()) -> EngineSettings {
        var settings = base
        let talker = models.talker
        settings.talkerModel = talker.model
        settings.talkerEffort = settings.talkerThinking == .disabled && talker.provider == .anthropic
            ? Self.clampedForThinkingOff(talker.effort, model: talker.model)
            : talker.effort
        let reasoning = ModelCatalog.reasoning(provider: talker.provider, model: talker.model)
        let talkerThinks = settings.talkerThinking != .disabled || !reasoning.canTurnOff
        if talkerThinks && !talker.provider.usesConfiguredServer {
            settings.talkerMaxTokens = max(settings.talkerMaxTokens, Self.talkerMaxTokensWhenThinking(talker.effort))
            settings.repairMaxTokens = settings.talkerMaxTokens
        }
        // The plan refuses a reply size over the role's cap.
        if let route = talker.plan, let cap = PlanRoute.replyCap(route.role) { settings.talkerMaxTokens = min(settings.talkerMaxTokens, cap) }
        settings.thinkerModel = models.thinker.model
        settings.thinkerEffort = models.thinker.effort
        // The thinker always reasons, and reasoning counts toward the output limit, so its notebook gets the same room.
        if settings.thinkerThinking != .disabled, !models.thinker.provider.usesConfiguredServer {
            settings.thinkerMaxTokens = max(settings.thinkerMaxTokens, Self.talkerMaxTokensWhenThinking(models.thinker.effort))
        }
        // The drawer and a board repair ask for thinking off, which Opus 5.5 and the other models that always reason can't do: they
        // would spend their small caps thinking and return nothing.
        let drawer = models.drawer ?? models.thinker
        if !drawer.provider.usesConfiguredServer, !ModelCatalog.reasoning(provider: drawer.provider, model: drawer.model).canTurnOff {
            settings.drawer.maxTokens = max(settings.drawer.maxTokens, Self.talkerMaxTokensWhenThinking(.low))
        }
        settings.drawerModel = models.drawer?.model
        settings.drawerEffort = models.drawer?.effort
        turnTaking.apply(to: &settings.turnPolicy)
        hearing.room.apply(to: &settings.noiseFilter)
        settings.pushToTalk = hearing.holdToTalk
        return settings
    }

    /// The talker's output limit when it thinks. Text still streams sentence by sentence, so a
    /// higher limit costs no latency; it only stops counting the line's length. 16K leaves
    /// room for thinking up to effort high; the API guide asks for 64K at xhigh and max.
    static func talkerMaxTokensWhenThinking(_ effort: Effort) -> Int {
        switch effort {
        case .xhigh, .max: 64_000
        case .low, .medium, .high: 16_000
        }
    }

    /// The report generator for these settings.
    ///
    /// A report on a server you run gets 16K tokens, not the 64K Claude's thinking needs: an
    /// Instruct model has no hidden thinking to leave room for, and one that loops would run
    /// 64K tokens for about 18 minutes at the ~60 tokens/s measured for Qwen3-4B
    /// (docs/mac/modules/cli.md) before the report fails. The local simulations' reports were
    /// written within 16K. Clients cap the limit to a model's own output limit when the
    /// catalogue knows it.
    public func reportGenerator() throws -> ReportGenerator {
        let maxTokens = models.report.provider.usesConfiguredServer ? 16_000 : ReportGenerator.defaultMaxTokens
        return try ReportGenerator(model: models.report.model, maxTokens: maxTokens, effort: models.report.effort)
    }

    /// The keys the chosen roles can't run without, in `APIKeyAccount` order.
    public var requiredKeys: [APIKeyAccount] {
        let needed = Set(ModelRole.allCases.compactMap { role -> APIKeyAccount? in
            guard models[role].plan == nil else { return nil }
            let provider = models[role].provider
            return provider.requiresKey ? provider.keyAccount : nil
        })
        return APIKeyAccount.allCases.filter(needed.contains)
    }

    static func clampedForThinkingOff(_ effort: Effort, model: String) -> Effort {
        guard let ceiling = AnthropicModelProfile.forModel(model).maxEffortWithThinkingOff else { return effort }
        let order: [Effort] = [.low, .medium, .high, .xhigh, .max]
        guard let e = order.firstIndex(of: effort), let c = order.firstIndex(of: ceiling) else { return effort }
        return e > c ? ceiling : effort
    }
}

/// The servers you run yourself and the custom URL: where they are and how they are
/// sampled. Which provider answers each role is `RoleModel.provider`.
///
/// Version 1 also had `kind` (Claude or local, for every role), `localModel` and `localRoles`;
/// `SettingsMigration` turns them into per-role providers.
public struct ProviderSettings: Codable, Sendable, Hashable {
    /// The custom OpenAI-compatible server's API root, including `/v1` (`mlx_lm.server` by
    /// default; the name is version 1's, kept so older files keep their URL).
    public var localBaseURL = "http://127.0.0.1:8080/v1"
    /// Ollama's OpenAI-compatible root.
    public var ollamaBaseURL = "http://127.0.0.1:11434/v1"
    /// LM Studio's server root.
    public var lmStudioBaseURL = "http://127.0.0.1:1234/v1"
    /// Sampling for every role on a server you run. Qwen3 Instruct's recommendation by default
    /// (0.7 / 0.8 / 20): local servers decode greedily unless told, and a greedy 4B talker
    /// repeated its nudge line verbatim four times running. A null
    /// field in the file sends nothing for it, leaving the server's default. Hosted providers
    /// never get any.
    public var localSampling = LocalSampling()
    /// Put the JSON schema of structured-output calls (thinker, report) in the prompt as well as
    /// in `response_format` for servers you run (`OpenAICompatibleClient.Configuration.schemaInPrompt`).
    /// Turn off only for a server known to constrain decoding to the schema.
    public var localSchemaInPrompt = true

    public init() {}

    /// The configured address for a provider at an address you set, as text.
    public func baseURLText(for provider: ModelProvider) -> String? {
        switch provider {
        case .ollama: ollamaBaseURL
        case .lmStudio: lmStudioBaseURL
        case .custom: localBaseURL
        default: nil
        }
    }

    public mutating func setBaseURLText(_ text: String, for provider: ModelProvider) {
        switch provider {
        case .ollama: ollamaBaseURL = text
        case .lmStudio: lmStudioBaseURL = text
        case .custom: localBaseURL = text
        default: break
        }
    }

    /// The API root for `provider`: its fixed address, or the configured one if it is an
    /// http(s) URL. Nil for a configured address that isn't.
    public func baseURL(for provider: ModelProvider) -> URL? {
        if let fixed = provider.fixedBaseURL { return fixed }
        guard let text = baseURLText(for: provider),
              let url = URL(string: text.trimmingCharacters(in: .whitespaces)),
              let scheme = url.scheme?.lowercased(), scheme == "http" || scheme == "https", url.host != nil
        else { return nil }
        return url
    }

    /// `localBaseURL` as a URL, if it is an http(s) URL.
    public var localServerURL: URL? { baseURL(for: .custom) }
}

/// Temperature, top-p and top-k for a local model server; nil sends nothing for that field.
///
/// Encoded with explicit nulls: reading saved settings fills keys missing from the file with
/// their defaults (`Backfill`), so a nil left out of the file would come back as the default.
public struct LocalSampling: Codable, Sendable, Hashable {
    public var temperature: Double? = OpenAICompatibleClient.Sampling.qwen3Instruct.temperature
    public var topP: Double? = OpenAICompatibleClient.Sampling.qwen3Instruct.topP
    public var topK: Int? = OpenAICompatibleClient.Sampling.qwen3Instruct.topK

    public init() {}

    public init(temperature: Double?, topP: Double?, topK: Int?) {
        self.temperature = temperature; self.topP = topP; self.topK = topK
    }

    /// What the client sends.
    public var clientSampling: OpenAICompatibleClient.Sampling {
        OpenAICompatibleClient.Sampling(temperature: temperature, topP: topP, topK: topK)
    }

    private enum CodingKeys: String, CodingKey { case temperature, topP, topK }

    public func encode(to encoder: any Encoder) throws {
        var c = encoder.container(keyedBy: CodingKeys.self)
        try c.encode(temperature, forKey: .temperature)
        try c.encode(topP, forKey: .topP)
        try c.encode(topK, forKey: .topK)
    }
}

/// Who answers a role, with which model, at what effort.
public struct RoleModel: Codable, Sendable, Hashable {
    /// Added in version 2; a file without it is Claude (`SettingsMigration` handles version 1's
    /// local roles).
    public var provider: ModelProvider
    /// The id sent to the provider; anything may be typed, not only catalogue models.
    public var model: String
    public var effort: Effort
    /// Set only while a session runs through the plan (`ModelSettings.applying`): the plan's route for this role. `provider` is then
    /// the provider whose catalogue describes the model, and no key is used. Never in `settings.json`; a session's `config.json`
    /// keeps it, so the record says what ran. Optional, so every older file reads without it.
    public var plan: PlanRoute?

    public init(provider: ModelProvider = .anthropic, model: String, effort: Effort, plan: PlanRoute? = nil) {
        self.provider = provider
        self.model = model
        self.effort = effort
        self.plan = plan
    }
}

/// Model per role. Defaults follow the ADRs: Haiku talker at low effort, Sonnet thinker at
/// medium, Opus for the report at high.
public struct ModelSettings: Codable, Sendable, Hashable {
    public var talker = RoleModel(model: "claude-haiku-5-5", effort: .low)
    public var thinker = RoleModel(model: "claude-sonnet-5-5", effort: .medium)
    public var report = RoleModel(model: "claude-opus-5-5", effort: .high)
    /// Sonnet, not the interview's Haiku: a teacher's explanations matter more than a quick
    /// first word. A judgement, not yet a measurement.
    public var teacher = RoleModel(model: "claude-sonnet-5-5", effort: .low)
    /// The talker's fast model. A settings file written before the assistant existed gets the talker's own choice
    /// (`SettingsMigration`), so it needs no key the person hasn't already given.
    public var assistant = RoleModel(model: "claude-haiku-5-5", effort: .low)
    /// The board's drawer. Nil, as in every file written before it existed, runs it on the thinker's choice;
    /// not a role of its own in Settings, so `ModelRole` doesn't list it.
    public var drawer: RoleModel?
    /// The last choice per role on each provider it has left, keyed `"talker/gemini"`, so
    /// switching a role back to a provider restores the model typed for it there. Version 1's
    /// Claude model ids for roles that were on the local server are kept here too.
    public var previous: [String: RoleModel] = [:]
    /// "Use my plan": at the start of each session every role is filled from the plan's own table, and the choices above are left
    /// alone. Nil until the person chooses in Settings → Models or a fix that switches it: the app then decides from
    /// whether a key is stored (`AppModel.usesPlan`). Left out of the file while nil, so a file without it reads as undecided, and one
    /// that says false (every file the first plan build wrote) stays on keys.
    public var usePlan: Bool?

    public init() {}

    public subscript(role: ModelRole) -> RoleModel {
        get {
            switch role {
            case .talker: talker
            case .thinker: thinker
            case .report: report
            case .teacher: teacher
            case .assistant: assistant
            }
        }
        set {
            switch role {
            case .talker: talker = newValue
            case .thinker: thinker = newValue
            case .report: report = newValue
            case .teacher: teacher = newValue
            case .assistant: assistant = newValue
            }
        }
    }

    /// The drawer's choice in use: its own, else the thinker's.
    public var drawerChoice: RoleModel { drawer ?? thinker }

    /// Gives the drawer a provider and a model of its own (`--drawer-provider`, `--drawer-model`), starting from the choice in use.
    /// A provider it isn't on yet brings the thinker's recommendation there.
    public mutating func setDrawer(provider: ModelProvider? = nil, model: String? = nil) {
        guard provider != nil || model != nil else { return }
        var choice = drawerChoice
        if let provider, provider != choice.provider { choice = ModelCatalog.recommendation(for: .thinker, on: provider).choice }
        if let model { choice.model = model }
        drawer = choice
    }

    static func previousKey(_ role: ModelRole, _ provider: ModelProvider) -> String { "\(role.rawValue)/\(provider.rawValue)" }

    /// Sets `role` to `choice`, remembering the choice it replaces for its provider. An effort
    /// the model doesn't offer in that role becomes the one it would run at.
    public mutating func choose(_ choice: RoleModel, for role: ModelRole) {
        let current = self[role]
        if current.provider != choice.provider { previous[Self.previousKey(role, current.provider)] = current }
        self[role] = choice
        settleEffort(of: role)
    }

    /// Moves `role` to `provider`: the model last used there for this role, else the
    /// catalogue's recommendation (an empty model on a server you run, to be typed). A
    /// remembered choice whose model was cleared isn't restored: an empty model can't run.
    public mutating func switchProvider(of role: ModelRole, to provider: ModelProvider) {
        guard self[role].provider != provider else { return }
        let remembered = previous[Self.previousKey(role, provider)]
            .flatMap { $0.model.trimmingCharacters(in: .whitespaces).isEmpty ? nil : $0 }
        choose(remembered ?? ModelCatalog.recommendation(for: role, on: provider).choice, for: role)
    }

    /// Sets `role`'s model on its current provider (picked from a list, or a typed id once it
    /// is committed), settling the effort as `choose` does. Typing calls nothing: a half-typed
    /// id would settle the effort against a model nobody chose.
    public mutating func setModel(_ model: String, for role: ModelRole) {
        self[role].model = model
        settleEffort(of: role)
    }

    /// Brings a saved effort the model doesn't offer in `role` to the level it runs at (Haiku's
    /// talker at `xhigh` runs at `high`), so the effort list always shows what is used.
    mutating func settleEffort(of role: ModelRole) {
        if let effective = ModelCatalog.effectiveEffort(self[role], in: role), effective != self[role].effort {
            self[role].effort = effective
        }
    }
}

/// The text-to-speech engine for live lines and the phrase cache.
public enum VoiceEngine: String, Codable, Sendable, Hashable, CaseIterable, Identifiable {
    /// PocketTTS 100M: streaming, ~30 ms to first audio, can clone. Default.
    case pocket
    /// Kokoro 82M: clean but not streaming.
    case kokoro
    /// macOS's own voices: always available, no download, slower to start.
    case system

    public var id: String { rawValue }
    public var displayName: String {
        switch self {
        case .pocket: "PocketTTS"
        case .kokoro: "Kokoro"
        case .system: "Built-in voice (sounds robotic)"
        }
    }
}

public struct VoiceSettings: Codable, Sendable, Hashable {
    public var engine = VoiceEngine.pocket
    /// The engine's voice name (`alba` for PocketTTS, `af_heart` for Kokoro, an
    /// `AVSpeechSynthesisVoice` identifier for the system voice), or `clone:<id>` for a cloned
    /// PocketTTS voice (`ClonedVoice`). Nil is the engine's default.
    public var voice: String?
    public init() {}
}

/// What the setup screen (and the CLI) starts with.
public struct InterviewDefaults: Codable, Sendable, Hashable {
    public var language = CodeLanguage.python
    /// The language the last Codebase room was started or switched to, kept apart from `language` because a project may not come in
    /// every language. Nil until one is chosen.
    public var codebaseLanguage: CodeLanguage?
    /// The framework the last app task's room was started in (`formats/stacks.json`'s word), kept as the Codebase language is.
    public var codebaseFramework: String?
    public var durationMinutes = 45.0
    public var strictness = Strictness.standard
    /// How Learn's teacher runs a lesson: the start sheet's last choice. Settings files from before there were two styles read as the default.
    public var teaching = TeachingStyle.walkthrough
    public var mode = IOMode.voice
    /// Interview or practice: the setup screen's last choice.
    public var kind = SessionKind.interview
    public var interviewerName = "Sam"
    /// Used by the interviewer if set.
    public var candidateName: String?
    public init() {}
}

/// Whether an interview's report is written as it ends. The report is the one call whose cost the
/// person can choose to spend, so by default the end screen asks, showing the estimate.
public enum ReportPolicy: String, Codable, Sendable, Hashable, CaseIterable, Identifiable {
    /// The end screen offers "Write the report (about $x)" or "Skip for now".
    case ask
    /// Written at once; the end screen shows what it is spending.
    case always
    /// Not written; the report screen offers Write report, as History does.
    case never

    public var id: String { rawValue }
}

/// The app's appearance (Settings → Appearance). `system` follows macOS.
public enum AppAppearance: String, Codable, Sendable, Hashable, CaseIterable, Identifiable {
    case system, light, dark
    public var id: String { rawValue }
}

public enum EditorTheme: String, Codable, Sendable, Hashable, CaseIterable, Identifiable {
    /// Match the app's appearance (the default). The raw value is `system` because settings
    /// files and the editor page already use that name.
    case system, light, dark
    public var id: String { rawValue }

    /// The theme the editor page should draw while the app is dark or light: a pinned theme as
    /// it is, `system` as the app's. Resolved here rather than left to the page's
    /// `prefers-color-scheme`, so the editor switches in the same moment as the app around it.
    public func resolved(appIsDark: Bool) -> EditorTheme {
        switch self {
        case .system: appIsDark ? .dark : .light
        case .light, .dark: self
        }
    }
}

/// Passed straight to the editor (`setTheme`, `setFontSize`, `setVimMode`, `setAutocomplete`; docs/mac/modules/editor.md).
public struct EditorSettings: Codable, Sendable, Hashable {
    public static let fontSizeRange = 9...36

    public var theme = EditorTheme.system
    /// Points; the editor clamps to 9–36. The design's 15 (line height 26). A settings file
    /// saved with 14, the first default, keeps it: the store only fills keys a file lacks.
    public var fontSize = 15
    public var vimMode = false
    /// The Autocomplete switch in a room's status row: a list of words from the open files and the language's keywords. Off by default.
    public var autocomplete = false
    /// Spaces per indent in the editor and in starter code: 4, the usual judges' default, or 2.
    public var indentSize = 4
    public init() {}

    /// `fontSize` within `fontSizeRange`, what the editor will actually use.
    public var clampedFontSize: Int { min(max(fontSize, Self.fontSizeRange.lowerBound), Self.fontSizeRange.upperBound) }

    /// `indentSize` as the editor takes it: 2, or 4 for anything else.
    public var clampedIndentSize: Int { indentSize == 2 ? 2 : 4 }
}

public struct DebugSettings: Codable, Sendable, Hashable {
    /// The interview room's debug drawer (notebook, playbook, latency, cost). Off by default.
    public var showDrawer = false
    /// Keep audio recordings of sessions. **Not implemented**: the value is stored and saved
    /// with each session's config, and nothing reads it (`recordingIsImplemented`). The
    /// microphone's only capture handler belongs to the ears inside OpenGrindAudio, so a recorder
    /// needs a hook there (docs/mac/modules/session.md § Recordings).
    public var keepRecordings = false
    public init() {}

    /// Whether `keepRecordings` does anything. False until OpenGrindAudio can hand the session the
    /// processed microphone stream; a settings screen should disable or hide the toggle meanwhile.
    public static let recordingIsImplemented = false
}

// MARK: - Persistence

/// Reads and writes `settings.json`.
public struct SettingsStore: Sendable {
    public let fileURL: URL

    /// - Parameter paths: `OpenGrindPaths.standard` in the app; a temporary root in tests.
    public init(paths: OpenGrindPaths = .standard) {
        fileURL = paths.settingsFile
    }

    public init(fileURL: URL) {
        self.fileURL = fileURL
    }

    public enum LoadError: Error, Sendable, LocalizedError {
        /// The file exists but isn't valid settings JSON.
        case corrupt(reason: String)
        public var errorDescription: String? {
            switch self {
            case .corrupt(let reason): "The settings file couldn't be read: \(reason)"
            }
        }
    }

    /// The saved settings, or the defaults if there is no file yet.
    public func load() throws -> OpenGrindSettings {
        guard FileManager.default.fileExists(atPath: fileURL.path) else { return OpenGrindSettings() }
        let data = try Data(contentsOf: fileURL)
        do {
            return try Self.decode(data)
        } catch {
            throw LoadError.corrupt(reason: ErrorText.describe(error))
        }
    }

    /// The saved settings, never failing: a corrupt file is renamed aside
    /// (`settings.corrupt-<timestamp>.json`, so nothing the user set is silently lost) and the
    /// defaults are returned with a message for the UI.
    public func loadOrDefaults() -> (settings: OpenGrindSettings, problem: String?) {
        do {
            return (try load(), nil)
        } catch {
            let stamp = Int(Date().timeIntervalSince1970)
            let aside = fileURL.deletingLastPathComponent().appending(path: "settings.corrupt-\(stamp).json")
            try? FileManager.default.moveItem(at: fileURL, to: aside)
            return (OpenGrindSettings(), "\(error.localizedDescription) Defaults are in use; the old file was kept as \(aside.lastPathComponent).")
        }
    }

    /// Writes atomically, pretty-printed with sorted keys (stable diffs, easy to hand-edit).
    public func save(_ settings: OpenGrindSettings) throws {
        try FileManager.default.createDirectory(at: fileURL.deletingLastPathComponent(), withIntermediateDirectories: true)
        var copy = settings
        copy.version = OpenGrindSettings.currentVersion
        try Self.encode(copy).write(to: fileURL, options: .atomic)
    }

    static func encode(_ settings: OpenGrindSettings) throws -> Data {
        let encoder = JSONEncoder()
        encoder.outputFormatting = [.prettyPrinted, .sortedKeys, .withoutEscapingSlashes]
        return try encoder.encode(settings)
    }

    /// Lays the file's values over the defaults, then decodes (`Backfill`, which also reads the
    /// settings saved in each session's `config.json`). Missing keys at any depth keep their
    /// defaults; unknown keys are ignored; a value of the wrong type is an error.
    static func decode(_ data: Data) throws -> OpenGrindSettings {
        let file = try JSONDecoder().decode(JSONValue.self, from: data)
        guard case .object = file else { throw LoadError.corrupt(reason: "the top level isn't an object") }
        // `Backfill.decode` upgrades an older format first (`SettingsMigration`).
        var settings = try Backfill.decode(OpenGrindSettings.self, from: file)
        settings.version = OpenGrindSettings.currentVersion
        return settings
    }
}

/// Where the catalog, the evidence and the API live. Empty fields mean this build's defaults
/// (`ServerFile.defaultBaseURL`; the GitHub client id in the app's Info.plist), so a fork can
/// point the app at its own server without rebuilding it.
public struct CommunitySettings: Codable, Sendable, Hashable {
    public var serverURL = ""
    public var githubClientID = ""
    public init() {}

    /// A fork's own server, when a usable one is set: http or https, with a host. Nil otherwise, and the signed pointer's `apiBase` is used,
    /// so a typo can't point the feed, the counts and your posts at nowhere.
    public var apiOverride: URL? {
        guard let url = URL(string: serverURL.trimmingCharacters(in: .whitespaces)),
              ["http", "https"].contains(url.scheme?.lowercased() ?? ""), url.host()?.isEmpty == false else { return nil }
        return url
    }

    public var resolvedServerURL: URL { apiOverride ?? ServerFile.defaultBaseURL }

    /// Empty, or an address the app will use: what the field has to say something about.
    public var serverURLIsUsable: Bool { serverURL.trimmingCharacters(in: .whitespaces).isEmpty || apiOverride != nil }
}

/// A machine slow enough that the app keeps its decoration still until you choose otherwise (`OpenGrindSettings.reduceAnimations`):
/// four cores or fewer, or under 6 GB of memory. On two slow cores Home's moving drawings alone kept about a third of a core busy.
public enum LowEndMachine {
    public static func isLowEnd(processors: Int, memoryBytes: UInt64) -> Bool {
        processors <= 4 || (memoryBytes > 0 && memoryBytes < 6 << 30)
    }

    /// This machine.
    public static var current: Bool {
        isLowEnd(processors: ProcessInfo.processInfo.activeProcessorCount, memoryBytes: ProcessInfo.processInfo.physicalMemory)
    }
}
