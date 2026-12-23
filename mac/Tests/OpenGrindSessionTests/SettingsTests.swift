import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindSession

@Suite("Settings")
struct SettingsTests {
    @Test func aServerAddressNeedsAWebSchemeAndAHost() {
        func community(_ text: String) -> CommunitySettings {
            var settings = CommunitySettings()
            settings.serverURL = text
            return settings
        }
        #expect(community("").apiOverride == nil && community("").serverURLIsUsable, "empty means this build's own")
        #expect(community(" https://example.test/api ").apiOverride?.absoluteString == "https://example.test/api")
        #expect(community("http://127.0.0.1:8787").apiOverride != nil)
        #expect(community("HTTPS://example.test").apiOverride != nil)
        for typo in ["ftp://example.test", "https:", "https://", "example.test", "not a url"] {
            #expect(community(typo).apiOverride == nil, "\(typo)")
            #expect(!community(typo).serverURLIsUsable, "\(typo)")
            #expect(community(typo).resolvedServerURL == ServerFile.defaultBaseURL, "\(typo)")
        }
    }

    @Test func defaultsFollowTheDecisionRecords() {
        let settings = OpenGrindSettings()
        #expect(settings.version == OpenGrindSettings.currentVersion)
        #expect(ModelRole.allCases.allSatisfy { settings.models[$0].provider == .anthropic })
        #expect(settings.models.talker == RoleModel(model: "claude-haiku-5-5", effort: .low))
        #expect(settings.models.thinker == RoleModel(model: "claude-sonnet-5-5", effort: .medium))
        #expect(settings.models.report.model == "claude-opus-5-5")
        #expect(settings.voice.engine == .pocket)
        #expect(settings.voice.voice == nil)
        #expect(settings.turnTaking == .balanced)
        #expect(settings.editor.theme == .system)
        #expect(settings.editor.fontSize == 15, "the design's 15 pt")
        #expect(settings.editor.vimMode == false)
        #expect(settings.editor.autocomplete == false, "Autocomplete is off until it is turned on")
        #expect(settings.debug.showDrawer == false)
        #expect(settings.debug.keepRecordings == false)
        #expect(!DebugSettings.recordingIsImplemented, "nothing records yet; the toggle mustn't pretend")
        #expect(settings.interview.durationMinutes == 45)
        #expect(settings.requiredKeys == [.anthropic])
    }

    @Test func roundTripsThroughTheFile() throws {
        let temp = TemporaryDirectory()
        let store = SettingsStore(paths: OpenGrindPaths(root: temp.url))
        #expect(try store.load() == OpenGrindSettings(), "no file yet means defaults")

        var settings = OpenGrindSettings()
        settings.provider.localBaseURL = "http://127.0.0.1:1234/v1"
        settings.models.choose(RoleModel(provider: .custom, model: "qwen3-4b", effort: .low), for: .talker)
        settings.models.thinker = RoleModel(provider: .gemini, model: "gemini-3.8-flash", effort: .high)
        settings.voice = VoiceSettings()
        settings.voice.engine = .kokoro
        settings.voice.voice = "af_heart"
        settings.turnTaking = .snappy
        settings.editor.theme = .dark
        settings.editor.fontSize = 18
        settings.editor.vimMode = true
        settings.editor.autocomplete = true
        settings.debug.showDrawer = true
        settings.debug.keepRecordings = true
        settings.interview.language = .cpp
        settings.interview.mode = .text
        settings.showCaptions = false
        try store.save(settings)

        #expect(FileManager.default.fileExists(atPath: temp.file("settings.json").path))
        #expect(try store.load() == settings)
        let text = try String(contentsOf: store.fileURL, encoding: .utf8)
        #expect(text.contains("\"version\" : 2"))
        #expect(text.contains("\"talker/anthropic\""), "the Claude talker it replaced is remembered")
        #expect(text.contains("\"turnTaking\" : \"snappy\""))
    }

    /// Settings → Models lists every provider for every role, and what a role is set to comes back as it was set after
    /// Settings, or the app, is closed and opened again. Looked at for the Teacher, which was reported to lose an entry.
    @Test func everyRoleKeepsEveryProviderAcrossASaveAndALoad() throws {
        let temp = TemporaryDirectory()
        let store = SettingsStore(paths: OpenGrindPaths(root: temp.url))
        for role in ModelRole.allCases {
            for provider in ModelProvider.allCases {
                var settings = OpenGrindSettings()
                settings.models.switchProvider(of: role, to: provider)
                try store.save(settings)
                let loaded = try store.load()
                #expect(loaded == settings, "\(role) on \(provider)")
                #expect(loaded.models[role].provider == provider, "\(role) on \(provider)")
            }
        }
    }

    /// The default font size went from 14 to the design's 15 on 30 Oct. Every saved settings
    /// file has the key (the app saves the whole struct), so it keeps whatever it says.
    @Test func aSavedFontSizeOutlivesTheNewDefault() throws {
        #expect(try SettingsStore.decode(Data(#"{"editor": {"fontSize": 14, "theme": "system"}}"#.utf8)).editor.fontSize == 14)
        #expect(try SettingsStore.decode(Data(#"{"editor": {"theme": "dark"}}"#.utf8)).editor.fontSize == 15)
        let older = try #require(try JSONValue.parse(OlderFilesTests.preSamplingConfig)["settings"])
        let data = try JSONEncoder().encode(older)
        #expect(try SettingsStore.decode(data).editor.fontSize == 14, "the first real session's settings")
    }

    /// The Autocomplete switch is new: a file without the key has it off, and a file that has it on keeps it.
    @Test func autocompleteIsOffInAFileThatLacksItAndKeepsWhatAFileSays() throws {
        #expect(try SettingsStore.decode(Data(#"{"editor": {"fontSize": 14, "theme": "system", "vimMode": true}}"#.utf8)).editor.autocomplete == false)
        #expect(try SettingsStore.decode(Data(#"{"editor": {"autocomplete": true}}"#.utf8)).editor.autocomplete == true)
        let older = try #require(try JSONValue.parse(OlderFilesTests.preSamplingConfig)["settings"])
        #expect(try SettingsStore.decode(try JSONEncoder().encode(older)).editor.autocomplete == false, "the first real session's settings")
    }

    /// The indent size is new: a file without it indents by four, one that says two keeps it, and anything else is four.
    @Test func indentIsFourInAFileThatLacksItAndKeepsTwo() throws {
        #expect(try SettingsStore.decode(Data(#"{"editor": {"fontSize": 14}}"#.utf8)).editor.clampedIndentSize == 4)
        #expect(try SettingsStore.decode(Data(#"{"editor": {"indentSize": 2}}"#.utf8)).editor.clampedIndentSize == 2)
        #expect(try SettingsStore.decode(Data(#"{"editor": {"indentSize": 3}}"#.utf8)).editor.clampedIndentSize == 4)
    }

    /// The speaking speed is new: a file without it speaks at Normal, and a file that has one keeps it.
    @Test func speakingSpeedIsNormalInAFileThatLacksItAndKeepsWhatAFileSays() throws {
        #expect(try SettingsStore.decode(Data(#"{"voice": {"engine": "pocket"}}"#.utf8)).speakingSpeed == .normal)
        #expect(try SettingsStore.decode(Data(#"{"speakingSpeed": "slower"}"#.utf8)).speakingSpeed == .slower)
    }

    /// A lesson at speed s: the voice at 0.8·s of its own pace, 0.4/s s between sentences; the interview setting plays no part.
    /// An interview or help speaks at the setting's speed with no added pause.
    @Test func aLessonsPaceScalesWithItsSpeedAndAnInterviewFollowsTheSetting() {
        #expect(SpeakingPace.lesson(speed: 1) == SpeakingPace(rate: 1, sentencePause: 0.32))
        #expect(SpeakingPace.lesson(speed: 2) == SpeakingPace(rate: 2, sentencePause: 0.16))
        #expect(SpeakingPace.lesson(speed: 0.75).rate == 0.75)
        var settings = OpenGrindSettings()
        settings.speakingSpeed = .faster
        settings.lessonSpeed = 1.5
        #expect(SpeakingPace.of(settings, purpose: .learn) == SpeakingPace.lesson(speed: 1.5))
        #expect(SpeakingPace.of(settings, purpose: .interview) == SpeakingPace(rate: 1.15))
        #expect(SpeakingPace.of(settings, purpose: .help) == SpeakingPace(rate: 1.15))
    }

    /// The slider's range and steps, and the keys' quarters either way, stopping at the ends; anything else in a file is taken
    /// to the nearest step within the range.
    @Test func theLessonSpeedSteps() {
        #expect(LessonSpeed.faster(than: 1) == 1.25)
        #expect(LessonSpeed.faster(than: 1.3) == 1.5)
        #expect(LessonSpeed.faster(than: 1.95) == 2)
        #expect(LessonSpeed.faster(than: 2) == 2)
        #expect(LessonSpeed.slower(than: 1) == 0.75)
        #expect(LessonSpeed.slower(than: 1.3) == 1.25)
        #expect(LessonSpeed.slower(than: 0.8) == 0.75)
        #expect(LessonSpeed.slower(than: 0.75) == 0.75)
        #expect(LessonSpeed.nearest(1.3) == 1.3)
        #expect(LessonSpeed.nearest(1.12) == 1.1)
        #expect(LessonSpeed.nearest(1.15) == 1.15)
        #expect(LessonSpeed.nearest(9) == 2)
        #expect(LessonSpeed.nearest(0.1) == 0.75)
        #expect(LessonSpeed.nearest(.nan) == 1)
        #expect([0.75, 1, 1.15, 1.5, 2].map(LessonSpeed.label) == ["0.75×", "1×", "1.15×", "1.5×", "2×"])
    }

    /// The lesson speed is kept in the settings file: a file without it starts lessons at 1×.
    @Test func theLessonSpeedIsKeptAndAFileWithoutItIsAt1x() throws {
        #expect(try SettingsStore.decode(Data(#"{"voice": {"engine": "pocket"}}"#.utf8)).lessonSpeed == 1)
        #expect(try SettingsStore.decode(Data(#"{"lessonSpeed": 1.5}"#.utf8)).lessonSpeed == 1.5)
    }

    /// The app is light until you choose, and a file that names an appearance keeps it, the system's included;
    /// the editor's `system` theme means "match the app" and resolves to the app's appearance.
    @Test func appearanceDefaultsToLightAndTheEditorMatchesTheApp() throws {
        #expect(OpenGrindSettings().appearance == .light)
        #expect(try SettingsStore.decode(Data(#"{"editor": {"theme": "system"}}"#.utf8)).appearance == .light)
        #expect(try SettingsStore.decode(Data(#"{"appearance": "system"}"#.utf8)).appearance == .system)
        #expect(try SettingsStore.decode(Data(#"{"appearance": "dark"}"#.utf8)).appearance == .dark)

        #expect(EditorTheme.system.resolved(appIsDark: true) == .dark)
        #expect(EditorTheme.system.resolved(appIsDark: false) == .light)
        #expect(EditorTheme.light.resolved(appIsDark: true) == .light, "a pinned theme stays pinned")
        #expect(EditorTheme.dark.resolved(appIsDark: false) == .dark)
    }

    /// The colour theme arrived on 27 Nov: older files have neither key and get
    /// no choice (the theme file's default, Indigo) with the icon following it; a saved choice is kept.
    @Test func aFileFromBeforeColourThemesGetsTheDefaultAndAMatchingIcon() throws {
        let old = try SettingsStore.decode(Data(#"{"appearance": "dark", "editor": {"theme": "system"}}"#.utf8))
        #expect(old.accent.isEmpty, "no choice: the app reads it as the theme file's default")
        #expect(old.appIconMatchesAccent)
        #expect(old.appearance == .dark, "the rest of the file still reads")
        let chosen = try SettingsStore.decode(Data(#"{"accent": "teal", "appIconMatchesAccent": false}"#.utf8))
        #expect(chosen.accent == "teal")
        #expect(!chosen.appIconMatchesAccent)
    }

    /// Reduce animations arrived on 10 Dec: an older file has no choice, so the machine decides; a saved choice wins on any machine.
    @Test func reduceAnimationsFollowsTheMachineUntilChosen() throws {
        let old = try SettingsStore.decode(Data(#"{"appearance": "dark"}"#.utf8))
        #expect(old.reduceAnimations == nil)
        #expect(old.reducesAnimations(lowEnd: true))
        #expect(!old.reducesAnimations(lowEnd: false))
        let on = try SettingsStore.decode(Data(#"{"reduceAnimations": true}"#.utf8))
        #expect(on.reducesAnimations(lowEnd: false))
        let off = try SettingsStore.decode(Data(#"{"reduceAnimations": false}"#.utf8))
        #expect(!off.reducesAnimations(lowEnd: true))
        #expect(!String(decoding: try SettingsStore.encode(old), as: UTF8.self).contains("reduceAnimations"))
    }

    @Test func aLowEndMachineHasFourCoresOrUnderSixGigabytes() {
        let gb: UInt64 = 1 << 30
        #expect(LowEndMachine.isLowEnd(processors: 4, memoryBytes: 16 * gb))
        #expect(LowEndMachine.isLowEnd(processors: 8, memoryBytes: 4 * gb))
        #expect(!LowEndMachine.isLowEnd(processors: 8, memoryBytes: 8 * gb))
        #expect(!LowEndMachine.isLowEnd(processors: 6, memoryBytes: 0), "memory unknown: the cores decide")
    }

    @Test func missingKeysAtAnyDepthKeepTheirDefaults() throws {
        let data = Data(#"{"turnTaking": "patient", "models": {"talker": {"model": "claude-haiku-5-5-20261015"}}, "future": 3}"#.utf8)
        let settings = try SettingsStore.decode(data)
        #expect(settings.turnTaking == .patient)
        #expect(settings.models.talker.model == "claude-haiku-5-5-20261015")
        #expect(settings.models.talker.effort == .low, "a missing nested field keeps its default")
        #expect(settings.models.thinker == ModelSettings().thinker)
        #expect(settings.voice == VoiceSettings())
        #expect(settings.version == OpenGrindSettings.currentVersion)
    }

    @Test func aFileFromBeforeLocalSamplingGetsTheDefaults() throws {
        // A version-1 file as the first release wrote it: no localSampling, no localSchemaInPrompt.
        let data = Data("""
            {"version": 1, "provider": {"kind": "localOpenAICompatible", "localBaseURL": "http://127.0.0.1:8091/v1",
             "localModel": "mlx-community/Qwen3-4B-Instruct-2507-4bit", "localRoles": ["talker"]}}
            """.utf8)
        let settings = try SettingsStore.decode(data)
        #expect(settings.models.talker == RoleModel(provider: .custom, model: "mlx-community/Qwen3-4B-Instruct-2507-4bit", effort: .low))
        #expect(settings.provider.localServerURL?.absoluteString == "http://127.0.0.1:8091/v1")
        #expect(settings.provider.localSampling == LocalSampling())
        #expect(settings.provider.localSampling.clientSampling == .qwen3Instruct)
        #expect(settings.provider.localSchemaInPrompt)
    }

    @Test func aSamplingFieldSwitchedOffStaysOff() throws {
        // A missing key takes its default on load, so "send nothing" has to be an explicit null.
        let temp = TemporaryDirectory()
        let store = SettingsStore(paths: OpenGrindPaths(root: temp.url))
        var settings = OpenGrindSettings()
        settings.provider.localSampling.topK = nil
        settings.provider.localSampling.temperature = 0.6
        settings.provider.localSchemaInPrompt = false
        try store.save(settings)
        let text = try String(contentsOf: store.fileURL, encoding: .utf8)
        #expect(text.contains("\"topK\" : null"))
        let loaded = try store.load()
        #expect(loaded.provider.localSampling == LocalSampling(temperature: 0.6, topP: 0.8, topK: nil))
        #expect(!loaded.provider.localSchemaInPrompt)
        #expect(loaded == settings)
    }

    @Test func aWrongTypeIsReportedWithItsPath() throws {
        let temp = TemporaryDirectory()
        let store = SettingsStore(fileURL: temp.file("settings.json"))
        try Data(#"{"editor": {"fontSize": "big"}}"#.utf8).write(to: store.fileURL)
        #expect {
            _ = try store.load()
        } throws: { error in
            guard case .corrupt(let reason) = error as? SettingsStore.LoadError else { return false }
            return reason.hasPrefix("editor.fontSize:")
        }
    }

    @Test func aCorruptFileIsSetAsideAndDefaultsAreUsed() throws {
        let temp = TemporaryDirectory()
        let store = SettingsStore(fileURL: temp.file("settings.json"))
        try Data("{ not json".utf8).write(to: store.fileURL)
        #expect(throws: SettingsStore.LoadError.self) { try store.load() }

        let (settings, problem) = store.loadOrDefaults()
        #expect(settings == OpenGrindSettings())
        #expect(problem?.contains("settings.corrupt-") == true)
        #expect(!FileManager.default.fileExists(atPath: store.fileURL.path))
        let aside = try FileManager.default.contentsOfDirectory(atPath: temp.url.path)
        #expect(aside.contains { $0.hasPrefix("settings.corrupt-") })
    }

    @Test func fontSizeIsClampedForTheEditor() {
        var editor = EditorSettings()
        editor.fontSize = 80
        #expect(editor.clampedFontSize == 36)
        editor.fontSize = 2
        #expect(editor.clampedFontSize == 9)
    }

    @Test func eachRolesProviderDecidesWhichKeysAreNeeded() {
        var settings = OpenGrindSettings()
        #expect(settings.requiredKeys == [.anthropic])
        for role in ModelRole.allCases { settings.models.switchProvider(of: role, to: .ollama) }
        #expect(settings.requiredKeys.isEmpty, "every role on a server you run")
        settings.models.switchProvider(of: .thinker, to: .gemini)
        settings.models.switchProvider(of: .report, to: .openai)
        #expect(settings.requiredKeys == [.gemini, .openai])
        settings.models.switchProvider(of: .talker, to: .custom)
        #expect(settings.requiredKeys == [.gemini, .openai], "a custom server's key is optional")

        var provider = ProviderSettings()
        #expect(provider.baseURL(for: .ollama)?.absoluteString == "http://127.0.0.1:11434/v1")
        #expect(provider.baseURL(for: .lmStudio)?.absoluteString == "http://127.0.0.1:1234/v1")
        #expect(provider.baseURL(for: .groq)?.absoluteString == "https://api.groq.com/openai/v1")
        provider.localBaseURL = "not a url"
        #expect(provider.localServerURL == nil)
        provider.localBaseURL = " http://127.0.0.1:8080/v1 "
        #expect(provider.localServerURL?.absoluteString == "http://127.0.0.1:8080/v1")
    }
}

@Suite("Engine settings mapping")
struct EngineSettingsMappingTests {
    @Test func balancedIsExactlyTheBehaviourSpec() {
        let engine = OpenGrindSettings().engineSettings()
        let spec = TurnPolicy()
        #expect(engine.turnPolicy == spec)
        #expect(engine.turnPolicy.highScoreSilence == 0.2)
        #expect(engine.turnPolicy.midScoreSilence == 0.7)
        #expect(engine.turnPolicy.lowScoreSilence == 1.6)
        #expect(engine.turnPolicy.lowScoreSilenceThinkingAloud == 2.5)
        #expect(engine.turnPolicy.continuationPenalty == 0.8)
        #expect(engine.turnPolicy.midThoughtSilence == 12)
        #expect(engine.turnPolicy.speculativeScore == 0.6)
    }

    @Test func modelsAndEffortsComeFromSettings() {
        var settings = OpenGrindSettings()
        settings.models.talker = RoleModel(model: "claude-haiku-5-5", effort: .medium)
        settings.models.thinker = RoleModel(model: "claude-opus-5-5", effort: .high)
        let engine = settings.engineSettings()
        #expect(engine.talkerModel == "claude-haiku-5-5")
        #expect(engine.talkerEffort == .medium)
        #expect(engine.talkerThinking == .disabled)
        #expect(engine.thinkerModel == "claude-opus-5-5")
        #expect(engine.thinkerEffort == .high)
        #expect(engine.thinkerThinking == .adaptive)
    }

    @Test func drawerFollowsTheThinkerUntilGivenItsOwn() {
        var settings = OpenGrindSettings()
        settings.models.thinker = RoleModel(model: "claude-opus-5-5", effort: .high)
        #expect(settings.models.drawer == nil)
        #expect(settings.models.drawerChoice == settings.models.thinker)
        var engine = settings.engineSettings()
        #expect(engine.drawerModel == nil)
        #expect(engine.drawerModelInUse == "claude-opus-5-5")
        #expect(engine.drawerEffortInUse == .high)
        // What --drawer-model does: the drawer keeps the thinker's provider and effort, with its own model.
        settings.models.setDrawer(model: "claude-sonnet-5-5")
        #expect(settings.models.drawer == RoleModel(model: "claude-sonnet-5-5", effort: .high))
        #expect(settings.models.thinker.model == "claude-opus-5-5")
        engine = settings.engineSettings()
        #expect(engine.drawerModelInUse == "claude-sonnet-5-5")
        #expect(engine.thinkerModel == "claude-opus-5-5")
        // A file written before the drawer existed reads with none.
        let old = try? Backfill.decode(OpenGrindSettings.self, from: JSONValue.object(["models": .object([:])]))
        #expect(old?.models.drawer == nil)
    }

    @Test func talkerEffortIsClampedToWhatThinkingOffAllows() {
        var settings = OpenGrindSettings()
        settings.models.talker = RoleModel(model: "claude-haiku-5-5", effort: .max)
        #expect(settings.engineSettings().talkerEffort == .high, "Haiku 5.5 rejects thinking off above high")
        settings.models.talker = RoleModel(model: "some-local-model", effort: .max)
        #expect(settings.engineSettings().talkerEffort == .max, "unknown models pass through")
        var base = EngineSettings()
        base.talkerThinking = .adaptive
        settings.models.talker = RoleModel(model: "claude-haiku-5-5", effort: .max)
        #expect(settings.engineSettings(base: base).talkerEffort == .max, "only thinking-off is limited")
    }

    /// Opus 5.5 can't turn thinking off, and its thinking counts toward max_tokens: with the
    /// talker's 250 the turn could end before any text, which the engine hears as [WAIT].
    @Test func aTalkerThatThinksGetsRoomToThink() {
        var settings = OpenGrindSettings()
        #expect(settings.engineSettings().talkerMaxTokens == 250, "Haiku with thinking off: one spoken line")
        settings.models.talker = RoleModel(model: "claude-opus-5-5", effort: .low)
        #expect(settings.engineSettings().talkerMaxTokens == 16_000)
        settings.models.talker.effort = .max
        #expect(settings.engineSettings().talkerMaxTokens == 64_000, "the API guide's minimum at xhigh and max")
        #expect(settings.engineSettings().talkerEffort == .max, "the effort is the user's to choose")

        var base = EngineSettings()
        base.talkerThinking = .adaptive
        settings.models.talker = RoleModel(model: "claude-haiku-5-5", effort: .low)
        #expect(settings.engineSettings(base: base).talkerMaxTokens == 16_000, "any talker asked to think")

        settings.models.talker = RoleModel(provider: .custom, model: "qwen3-4b", effort: .low)
        #expect(settings.engineSettings().talkerMaxTokens == 250, "nothing switches a local server's thinking on or off")
    }

    /// Reasoning counts toward the output limit on every provider, so a talker that can't turn
    /// it off gets the same room as Opus; one that can keeps the line-sized cap.
    @Test func otherProvidersTalkersGetRoomWhenTheyCantStopReasoning() {
        var settings = OpenGrindSettings()
        let cases: [(RoleModel, Int)] = [
            (RoleModel(provider: .gemini, model: "gemini-3.5-flash-lite", effort: .low), 16_000),  // minimal isn't off
            (RoleModel(provider: .gemini, model: "gemini-2.5-flash", effort: .low), 250),  // budget 0 is off
            (RoleModel(provider: .openai, model: "gpt-6.1-terra", effort: .low), 250),  // none
            (RoleModel(provider: .openai, model: "gpt-6.1-sol", effort: .low), 16_000),
            (RoleModel(provider: .groq, model: "openai/gpt-oss-20b", effort: .low), 16_000),
            (RoleModel(provider: .groq, model: "qwen/qwen3.8-27b", effort: .low), 250),
            (RoleModel(provider: .groq, model: "llama-3.3-70b-versatile", effort: .low), 250),
            (RoleModel(provider: .openrouter, model: "anthropic/claude-haiku-5.5", effort: .low), 250),
        ]
        for (talker, cap) in cases {
            settings.models.talker = talker
            #expect(settings.engineSettings().talkerMaxTokens == cap, "\(talker.model)")
            #expect(settings.engineSettings().talkerEffort == .low, "only Claude's effort is clamped")
        }
    }

    /// The thinker always reasons, and the drawer asks for thinking off, which Opus 5.5 can't do: 2,400 tokens of drawing would be
    /// spent thinking (27 Nov audit of every call's output limit).
    @Test func theThinkerAndTheDrawerGetRoomWhenTheirThinkingCountsAgainstTheLimit() {
        var settings = OpenGrindSettings()
        #expect(settings.engineSettings().thinkerMaxTokens == 16_000, "Sonnet, adaptive: room for the thinking and the notebook")
        #expect(settings.engineSettings().drawer.maxTokens == 2_400, "Sonnet 5.5's thinking is between tools only: the drawing keeps its own cap")
        settings.models.thinker = RoleModel(model: "claude-opus-5-5", effort: .max)
        #expect(settings.engineSettings().thinkerMaxTokens == 64_000)
        #expect(settings.engineSettings().drawer.maxTokens == 16_000, "the drawer rides on the thinker's model and can't turn its thinking off")
        #expect(settings.engineSettings().repairMaxTokens == nil, "a talker that turns thinking off: the repair keeps its one-tag cap")
        settings.models.talker = RoleModel(model: "claude-opus-5-5", effort: .low)
        #expect(settings.engineSettings().repairMaxTokens == 16_000, "a talker that reasons anyway: a repair would spend 200 tokens thinking")
        settings.models.talker = RoleModel(model: "claude-haiku-5-5", effort: .low)
        settings.models.drawer = RoleModel(model: "claude-haiku-5-5", effort: .low)
        #expect(settings.engineSettings().drawer.maxTokens == 2_400, "a drawer model that can turn thinking off keeps the small cap")
        settings.models.thinker = RoleModel(provider: .custom, model: "qwen3-4b", effort: .low)
        settings.models.drawer = nil
        #expect(settings.engineSettings().thinkerMaxTokens == 8_000, "a server of your own: nothing is sent to turn thinking on")
    }

    @Test func theReportHasRoomToThinkOnClaudeAndALimitLocally() throws {
        var settings = OpenGrindSettings()
        #expect(try settings.reportGenerator().maxTokens == 64_000)
        settings.models.report = RoleModel(provider: .lmStudio, model: "qwen3-30b", effort: .high)
        #expect(try settings.reportGenerator().maxTokens == 16_000)
        settings.models.talker = RoleModel(provider: .custom, model: "qwen3-4b", effort: .low)
        settings.models.report = RoleModel(provider: .gemini, model: "gemini-4-argon", effort: .high)
        #expect(try settings.reportGenerator().maxTokens == 64_000, "a cloud report keeps room to think")
    }

    @Test func otherEngineSettingsComeFromTheBase() {
        var base = EngineSettings()
        base.silence.codingNudgeAfter = 99
        base.thinkerSchedule.enabled = false
        var settings = OpenGrindSettings()
        settings.turnTaking = .snappy
        let engine = settings.engineSettings(base: base)
        #expect(engine.silence.codingNudgeAfter == 99)
        #expect(engine.thinkerSchedule.enabled == false)
        #expect(engine.bargeIn == BargeInPolicy(), "barge-in isn't part of turn-taking sensitivity")
    }

    @Test func everyThresholdMovesMonotonicallyFromPatientToSnappy() {
        let steps = TurnTakingSensitivity.allCases.map(\.thresholds)
        for (slower, faster) in zip(steps, steps.dropFirst()) {
            #expect(slower.highScoreSilence >= faster.highScoreSilence)
            #expect(slower.midScoreSilence > faster.midScoreSilence)
            #expect(slower.lowScoreSilence > faster.lowScoreSilence)
            #expect(slower.lowScoreSilenceThinkingAloud > faster.lowScoreSilenceThinkingAloud)
            #expect(slower.continuationPenalty > faster.continuationPenalty)
            #expect(slower.midThoughtSilence > faster.midThoughtSilence)
            #expect(slower.speculativeScore > faster.speculativeScore)
        }
        for t in steps {
            #expect(t.highScoreSilence >= 0.2, "below the ears' 200 ms pause debounce nothing changes")
            #expect(t.highScoreSilence < t.midScoreSilence)
            #expect(t.midScoreSilence < t.lowScoreSilence)
            #expect(t.lowScoreSilence < t.lowScoreSilenceThinkingAloud)
        }
    }

    @Test func applyingASensitivityLeavesWordListsAndScoreBandsAlone() {
        var policy = TurnPolicy()
        TurnTakingSensitivity.patient.apply(to: &policy)
        #expect(policy.highScore == 0.85)
        #expect(policy.midScore == 0.5)
        #expect(policy.continuationWords == TurnPolicy.defaultContinuationWords)
        #expect(policy.thinkingAloudPhases == [.coding, .testing])
        #expect(policy.highScoreSilence == 0.4)
        #expect(policy.lowScoreSilence == 2.2)
        // A low-score pause in discussion: 1.6 s balanced, 2.2 s patient, 1.1 s snappy.
        var snappy = TurnPolicy()
        TurnTakingSensitivity.snappy.apply(to: &snappy)
        #expect(snappy.requiredSilence(score: 0.2, text: "I would sort it", phase: .approach) == 1.1)
        #expect(policy.requiredSilence(score: 0.2, text: "I would sort it", phase: .approach) == 2.2)
    }
}
