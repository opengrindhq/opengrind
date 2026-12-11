@preconcurrency import AVFoundation
import Foundation
import OpenGrindAudio
import OpenGrindCore
import Synchronization

/// Whether the app may use the microphone.
public enum MicrophoneAuthorization: String, Sendable, Hashable {
    case authorized
    /// Not asked yet: `SpeechStack.requestMicrophoneAccess()` shows the system prompt.
    case notDetermined
    /// The user said no; only System Settings can change it.
    case denied
    /// Blocked by policy (MDM, parental controls).
    case restricted
}

/// The TTS engine a session will speak with, and whether it is a fallback.
public struct VoiceChoice: Sendable {
    public var engine: any TTSEngine
    /// The engine the settings asked for.
    public var requested: VoiceEngine
    /// Set when `engine` isn't the requested one: why (for the UI).
    public var fallbackReason: String?
    /// The requested engine's model, when the fallback is because it isn't downloaded.
    public var missingModel: ModelManager.Model?

    public init(engine: any TTSEngine, requested: VoiceEngine, fallbackReason: String? = nil, missingModel: ModelManager.Model? = nil) {
        self.engine = engine
        self.requested = requested
        self.fallbackReason = fallbackReason
        self.missingModel = missingModel
    }

    public var isFallback: Bool { fallbackReason != nil }
}

/// The app's speech machinery, shared by every interview: the model manager, the phrase cache, and prepared TTS engines.
/// Models stay loaded and warm while anything holds them (`hold()`), and go a few minutes after the last use
/// (`SpeechIdleRelease`); `preload` loads them again ahead of a session, so its start doesn't wait.
///
/// One per app (or per CLI run). Each interview asks it for a `SpeechIO`: a fresh `AudioIO`
/// with the ears and mouth on it. Nothing here touches the microphone until a voice interview
/// starts its ears; text mode never creates a `SpeechStack` at all.
///
/// Model status: `ModelManager.updates` allows a single consumer, and this type is it.
/// Observe statuses with `modelStatusUpdates()`, which any number of views can subscribe to.
public actor SpeechStack {
    public typealias Model = ModelManager.Model
    public typealias Status = ModelManager.Status

    public nonisolated let modelManager: ModelManager
    public nonisolated let paths: OpenGrindPaths
    nonisolated let phraseCache: PhraseCache
    /// How fast this computer makes each voice's speech, learned in one session and used from the next one's first line. Windows keeps
    /// its own in `WindowsSpeechStack`, which builds the voice there.
    nonisolated let synthesisSpeed = SynthesisSpeed()
    private nonisolated let board: ModelStatusBoard
    /// When the models go: a few minutes after the last session lets go of them.
    public nonisolated let idle: SpeechIdleRelease
    /// A preload under way (`preload`), so a second one waits for nothing.
    private var preloading: Task<Void, Never>?
    private var engines: [String: any TTSEngine] = [:]
    /// The locale Apple's recogniser mapped `appleLocale` to, once seen installed.
    private var appleInstalledLocale: Locale?

    /// Apple's recogniser runs in US English, as on the interview bench (en-IN scored the same).
    public nonisolated static let appleLocale = Locale(identifier: "en-US")

    /// - Parameters:
    ///   - paths: where OpenGrind's own models, voices and phrase cache live.
    ///   - modelSettings: `ModelManager` options; its `paths` is replaced by `paths.audio`.
    ///   - releaseAfter: how long the models stay loaded once nothing uses them.
    public init(
        paths: OpenGrindPaths = .standard, modelSettings: ModelManager.Settings = .init(),
        releaseAfter: Duration = SpeechIdleRelease.defaultDelay
    ) {
        var settings = modelSettings
        settings.paths = paths.audio
        let manager = ModelManager(settings: settings)
        modelManager = manager
        self.paths = paths
        phraseCache = PhraseCache(directory: paths.audio.phraseCache)
        board = ModelStatusBoard(watching: manager)
        idle = SpeechIdleRelease(after: releaseAfter)
        idle.setRelease { [weak self] in await self?.releaseModels() }
    }

    // MARK: - Keeping the models

    /// Keeps the models loaded until the hold is released: a session takes one as it prepares and lets go as it ends.
    public nonisolated func hold() -> SpeechHold {
        idle.hold()
    }

    /// Starts loading, in the background, what a session in `mode` would load (the ears' models, the voice), so a session
    /// started soon after finds them warm. Only models on disk; a mode without speech loads nothing.
    public func preload(mode: IOMode, voice: VoiceSettings, recognition: RecognitionSettings) {
        guard mode != .text, preloading == nil else { return }
        let hold = idle.hold()
        preloading = Task(priority: .utility) { [weak self] in
            await self?.runPreload(mode: mode, voice: voice, recognition: recognition)
            await self?.preloaded()
            hold.release()
        }
    }

    private func runPreload(mode: IOMode, voice settings: VoiceSettings, recognition: RecognitionSettings) async {
        var recognizer = TurnRecognizer.recommended
        if mode.hearsSpeech {
            let choice = await self.recognizer(for: recognition)
            recognizer = choice.recognizer ?? choice.requested
            guard missingRequiredModels(for: mode, recognizer: recognizer).isEmpty else { return }
        }
        _ = await loadModels(for: mode, voice: settings, recognizer: recognizer)
        if mode.hearsSpeech, recognizer == .apple { try? await warmAppleSpeech() }
        if mode.speaksAloud { _ = await voice(for: settings) }
    }

    private func preloaded() { preloading = nil }

    /// Lets go of the models and the voices made from them, when nothing has held them for a while (`idle`).
    func releaseModels() async {
        guard idle.isIdle, preloading == nil else { return }
        engines = engines.filter { $0.key.hasPrefix("system|") }
        await modelManager.releaseAll()
    }

    // MARK: - Models

    /// Status of every model, now and on every change. Starts with the latest known statuses.
    /// `ModelManager` doesn't report "downloaded but not loaded" (that is `.idle`); combine
    /// with `isDownloaded(_:)` to show it.
    public nonisolated func modelStatusUpdates() -> AsyncStream<[Model: Status]> {
        board.subscribe()
    }

    public func modelStatuses() async -> [Model: Status] {
        await modelManager.allStatuses
    }

    /// Whether `model` is on disk (it may still need loading, which takes seconds, not minutes).
    public nonisolated func isDownloaded(_ model: Model) -> Bool {
        modelManager.isDownloaded(model)
    }

    /// Models a mode can't run without. Voice needs Silero (voice activity) and the turn
    /// recogniser's model (the transcript the talker reads; Apple's has none of ours); the
    /// streaming recogniser and Smart Turn make it better but the ears degrade without them
    /// (docs/mac/modules/audio.md § Degraded modes). Speech out falls back to the system voice, so
    /// no TTS model is ever required.
    public nonisolated func requiredModels(for mode: IOMode, recognizer: TurnRecognizer = .recommended) -> [Model] {
        Self.requiredModels(for: mode, recognizer: recognizer)
    }

    static func requiredModels(for mode: IOMode, recognizer: TurnRecognizer = .recommended) -> [Model] {
        guard mode.hearsSpeech else { return [] }
        return [.vad] + (recognizer.model.map { [$0] } ?? [])
    }

    /// Models that improve `mode` (and `voice`) but aren't required.
    public nonisolated func recommendedModels(for mode: IOMode, voice: VoiceSettings) -> [Model] {
        Self.recommendedModels(for: mode, voice: voice)
    }

    static func recommendedModels(for mode: IOMode, voice: VoiceSettings) -> [Model] {
        var models: [Model] = []
        if mode.hearsSpeech { models.append(.streamingASR) }
        if mode.speaksAloud, let tts = ttsModel(for: voice.engine) { models.append(tts) }
        return models
    }

    /// Required models that aren't on disk yet.
    public nonisolated func missingRequiredModels(for mode: IOMode, recognizer: TurnRecognizer = .recommended) -> [Model] {
        requiredModels(for: mode, recognizer: recognizer).filter { !isDownloaded($0) }
    }

    /// Downloads, loads and warms `models` (all essentials by default), reporting through
    /// `modelStatusUpdates()`. For the onboarding screen; can take minutes on first run.
    public func downloadModels(_ models: Set<Model> = Model.essential) async {
        await modelManager.prepare(models)
        idle.touch()
    }

    /// Downloads one model without loading it where FluidAudio allows (the Parakeet TDT
    /// models), reporting through `modelStatusUpdates()`. For a choice in Settings that may not
    /// be used soon: a loaded recogniser holds ~0.5 GB.
    public func download(_ model: Model) async throws {
        try await modelManager.download(model)
    }

    /// Loads (from disk, never downloading) the models `mode` uses, concurrently. Returns the
    /// ones that failed, with why; models that aren't on disk are reported as "not downloaded".
    /// Never downloading matters: an interview must not start a 500 MB download behind the
    /// candidate's back.
    func loadModels(
        for mode: IOMode, voice: VoiceSettings, recognizer: TurnRecognizer = .recommended,
        progress: @Sendable (_ done: Int, _ total: Int) async -> Void = { _, _ in }
    ) async -> [Model: String] {
        var failures: [Model: String] = [:]
        let wanted = Self.requiredModels(for: mode, recognizer: recognizer) + Self.recommendedModels(for: mode, voice: voice)
        let manager = modelManager
        var done = 0
        await withTaskGroup(of: (Model, String?).self) { group in
            for model in wanted {
                group.addTask {
                    guard manager.isDownloaded(model) else { return (model, "not downloaded") }
                    do {
                        try await manager.ensure(model)
                        return (model, nil)
                    } catch {
                        return (model, error.localizedDescription)
                    }
                }
            }
            for await (model, failure) in group {
                if let failure { failures[model] = failure }
                done += 1
                await progress(done, wanted.count)
            }
        }
        return failures
    }

    /// The model `engine` speaks with; nil for the system voice, which needs no download.
    public nonisolated static func ttsModel(for engine: VoiceEngine) -> Model? {
        switch engine {
        case .pocket: .pocketTTS
        case .kokoro: .kokoro
        case .system: nil
        }
    }

    // MARK: - Recognition

    /// The recogniser `settings` asks for if it can run now, else a stand-in (`RecognizerChoice`):
    /// a Parakeet model must be on disk, Apple's must be installed. Nothing is downloaded.
    public func recognizer(for settings: RecognitionSettings) async -> RecognizerChoice {
        var appleInstalled = false
        if settings.model == .apple, case .installed = await appleSpeechAvailability() { appleInstalled = true }
        return RecognizerChoice.resolve(settings.model) { recognizer in
            recognizer.model.map(isDownloaded) ?? appleInstalled
        }
    }

    /// Whether Apple's recogniser has its model on this Mac (`appleLocale`), without installing.
    public func appleSpeechAvailability() async -> AppleSpeechTranscriber.Availability {
        let availability = await AppleSpeechTranscriber.availability(locale: Self.appleLocale)
        if case .installed(let locale) = availability { appleInstalledLocale = locale }
        return availability
    }

    /// Asks macOS to install Apple's recogniser for `appleLocale` (a system download), with
    /// progress from 0 to 1.
    public func installAppleSpeech(progress: (@Sendable (Double) -> Void)? = nil) async throws {
        appleInstalledLocale = try await AppleSpeechTranscriber.install(locale: Self.appleLocale, progress: progress)
    }

    /// Runs Apple's recogniser once on a second of silence, so the first turn doesn't pay for
    /// loading its model (it stays loaded for the process: `modelRetention: .processLifetime`).
    func warmAppleSpeech() async throws {
        _ = try await makeAppleTranscriber().transcribe([Float](repeating: 0, count: 16_000))
    }

    private func makeAppleTranscriber() -> AppleSpeechTranscriber {
        AppleSpeechTranscriber(locale: appleInstalledLocale ?? Self.appleLocale)
    }

    // MARK: - Microphone

    public nonisolated static var microphoneAuthorization: MicrophoneAuthorization {
        switch AVCaptureDevice.authorizationStatus(for: .audio) {
        case .authorized: .authorized
        case .notDetermined: .notDetermined
        case .restricted: .restricted
        default: .denied
        }
    }

    /// Asks for microphone access if it hasn't been decided; true if granted. The prompt names
    /// the app (or, for the CLI, the terminal).
    public static func requestMicrophoneAccess() async -> Bool {
        await AudioIO.requestMicrophoneAccess()
    }

    // MARK: - Voice

    /// A prepared (loaded and warmed) TTS engine for `settings`. Falls back to the system
    /// voice, which needs no download, when the requested engine's model isn't on disk or
    /// fails to load. Engines are kept, so the second interview doesn't warm them again.
    ///
    /// A cloned voice whose clip is missing or won't load falls back to the default voice
    /// (Michael, `PocketVoices.defaultVoice`), never to silence, and says why.
    public func voice(for settings: VoiceSettings) async -> VoiceChoice {
        // A sample in Settings uses the voice without a hold; a session holds already, and this changes nothing for it.
        defer { idle.touch() }
        if settings.isClone { return await clonedVoice(for: settings) }
        let key = Self.engineKey(settings)
        if let engine = engines[key] { return VoiceChoice(engine: engine, requested: settings.engine) }

        var fallbackReason: String?
        var missingModel: Model?
        if let model = Self.ttsModel(for: settings.engine) {
            if isDownloaded(model) {
                do {
                    try await modelManager.ensure(model)
                    let engine = makeEngine(settings)
                    try await engine.prepare()
                    engines[key] = engine
                    return VoiceChoice(engine: engine, requested: settings.engine)
                } catch {
                    fallbackReason = "\(settings.engine.displayName) didn't load (\(error.localizedDescription)), so this uses the built-in system voice, which sounds flat and robotic."
                }
            } else {
                fallbackReason = "\(settings.engine.displayName) isn't downloaded, so this uses the built-in system voice, which sounds flat and robotic. Download it in Settings → Voice."
                missingModel = model
            }
        }
        // The system voice's own setting only applies when it was chosen; as a fallback it
        // uses the best installed voice.
        let systemVoice = settings.engine == .system ? settings.voice : nil
        let systemKey = "system|\(systemVoice ?? "")"
        if let engine = engines[systemKey] {
            return VoiceChoice(engine: engine, requested: settings.engine, fallbackReason: fallbackReason, missingModel: missingModel)
        }
        let system = SystemTTSEngine(voiceIdentifier: systemVoice)
        try? await system.prepare()
        engines[systemKey] = system
        return VoiceChoice(engine: system, requested: settings.engine, fallbackReason: fallbackReason, missingModel: missingModel)
    }

    private static func engineKey(_ settings: VoiceSettings) -> String {
        "\(settings.engine.rawValue)|\(settings.voice ?? "")"
    }

    // MARK: - Cloned voices

    nonisolated var clonedVoiceFiles: ClonedVoiceFiles { ClonedVoiceFiles(paths: paths.audio) }

    /// A prepared cloned voice, or the default voice and why. Never downloads: the encoder is
    /// needed only when the embedding cached at cloning time is gone.
    private func clonedVoice(for settings: VoiceSettings) async -> VoiceChoice {
        let key = Self.engineKey(settings)
        guard let id = settings.cloneID else {
            return await defaultVoice(insteadOf: "The chosen cloned voice isn't one OpenGrind knows")
        }
        let clip = clonedVoiceFiles.clip(for: id)
        guard FileManager.default.fileExists(atPath: clip.path) else {
            engines[key] = nil
            return await defaultVoice(insteadOf: "The cloned voice's recording is missing")
        }
        if let engine = engines[key] { return VoiceChoice(engine: engine, requested: .pocket) }
        // Without PocketTTS the default voice falls back too, and says it isn't downloaded.
        guard isDownloaded(.pocketTTS) else { return await voice(for: VoiceSettings()) }
        let embedded = FileManager.default.fileExists(atPath: PocketTTSEngine.embeddingURL(forClip: clip, paths: paths.audio).path)
        guard embedded || isDownloaded(.voiceEncoder) else {
            return await defaultVoice(insteadOf: "The cloned voice needs re-making: the voice cloning encoder isn't downloaded")
        }
        do {
            try await modelManager.ensure(.pocketTTS)
            let engine = PocketTTSEngine(voice: .cloned(from: clip), manager: modelManager.pocket, paths: paths.audio)
            try await engine.prepare()
            engines[key] = engine
            return VoiceChoice(engine: engine, requested: .pocket)
        } catch {
            return await defaultVoice(insteadOf: "The cloned voice didn't load (\(ErrorText.describe(error)))")
        }
    }

    /// The default voice (Michael, or the system voice if that falls back too), with
    /// `reason` first in the fallback reason.
    private func defaultVoice(insteadOf reason: String) async -> VoiceChoice {
        var choice = await voice(for: VoiceSettings())
        choice.requested = .pocket
        choice.fallbackReason = choice.fallbackReason.map { "\(reason). \($0)" } ?? "\(reason); using \(PocketVoices.named(PocketVoices.defaultVoice)?.name ?? "the default voice"), the default voice."
        return choice
    }

    /// Makes the cloned voice `id` from its clip (saved with `ClonedVoiceFiles.write`): the
    /// one-time encoder download (44 MB, with progress), then the Mimi encoder's pass over the
    /// clip, whose embedding is cached, then a warm-up line. The voice is kept for samples and
    /// interviews.
    ///
    /// - Throws: `VoiceCloneError` when PocketTTS isn't downloaded or the clip is missing, or
    ///   whatever the download or the encoder threw.
    @discardableResult
    public func cloneVoice(_ id: UUID, progress: @escaping @Sendable (VoiceCloneStep) async -> Void = { _ in }) async throws -> any TTSEngine {
        guard isDownloaded(.pocketTTS) else { throw VoiceCloneError.pocketNotDownloaded }
        let clip = clonedVoiceFiles.clip(for: id)
        guard FileManager.default.fileExists(atPath: clip.path) else { throw VoiceCloneError.clipMissing }
        if !isDownloaded(.voiceEncoder) {
            await progress(.downloadingEncoder(fraction: nil))
            let updates = board.subscribe()
            let watcher = Task {
                for await statuses in updates {
                    if case .downloading(let fraction) = statuses[.voiceEncoder] {
                        await progress(.downloadingEncoder(fraction: fraction))
                    }
                }
            }
            defer { watcher.cancel() }
            try await modelManager.ensure(.voiceEncoder)
        }
        await progress(.encoding)
        try await modelManager.ensure(.pocketTTS)
        let engine = PocketTTSEngine(voice: .cloned(from: clip), manager: modelManager.pocket, paths: paths.audio)
        try await engine.prepare()
        engines[Self.engineKey(.clone(id))] = engine
        idle.touch()
        return engine
    }

    /// Lets go of the cloned voice `id`'s engine (its files are `ClonedVoiceFiles.delete`'s).
    public func forgetClone(_ id: UUID) {
        engines[Self.engineKey(.clone(id))] = nil
    }

    private func makeEngine(_ settings: VoiceSettings) -> any TTSEngine {
        switch settings.engine {
        case .pocket:
            if let name = settings.voice {
                return PocketTTSEngine(voice: .named(name), manager: modelManager.pocket, paths: paths.audio)
            }
            return PocketTTSEngine(voice: .builtIn(PocketVoices.defaultVoice), manager: modelManager.pocket, paths: paths.audio)
        case .kokoro:
            if let name = settings.voice { return KokoroEngine(voice: name, manager: modelManager.kokoro) }
            return KokoroEngine(manager: modelManager.kokoro)
        case .system:
            return SystemTTSEngine(voiceIdentifier: settings.voice)
        }
    }

    /// Renders every phrase not yet in the phrase cache, one at a time so progress can be
    /// shown. Returns how many were rendered (the rest were cached already).
    ///
    /// Rendered with the same engine instance the interview will speak with, because cache keys
    /// include the engine and voice: a different voice would never hit.
    public func prerender(
        _ phrases: [String], with engine: any TTSEngine,
        progress: @Sendable (_ done: Int, _ total: Int) async -> Void = { _, _ in }
    ) async -> Int {
        var rendered = 0
        for (index, phrase) in phrases.enumerated() {
            if Task.isCancelled { break }
            rendered += await phraseCache.prepare([phrase], with: engine)
            await progress(index + 1, phrases.count)
        }
        return rendered
    }

    // MARK: - Per-interview audio

    /// A fresh audio engine with the mouth on it, and for `.voice` the ears too (behind a
    /// mute gate). Starts the audio engine for playback; the microphone opens only when the
    /// interview engine starts the ears. Only models already on disk are used.
    ///
    /// - Parameters:
    ///   - recognizer: transcribes each turn (`recognizer(for:)` resolved it); nil leaves the
    ///     ears without one, as when its model failed.
    ///   - clock: the interview engine's clock; ears, mouth and engine must share it.
    ///   - outputLevel: measures the voice as it plays (the session's, for the orb).
    ///   - listening: the ears' thresholds (`RoomSensitivity.inputConfiguration`).
    ///   - pace: how fast the mouth speaks, and its pause between sentences.
    func makeIO(
        mode: IOMode, voice: (any TTSEngine)?, recognizer: TurnRecognizer? = .recommended, clock: any InterviewClock,
        outputLevel: VoiceLevelMeter? = nil, listening: SpeechInputConfiguration = .init(), pace: SpeakingPace = .init()
    ) async throws -> SpeechIO {
        precondition(mode != .text, "text mode has no audio")
        precondition(!mode.speaksAloud || voice != nil, "a spoken reply needs a voice")
        let audio = AudioIO(outputLevel: outputLevel)
        try audio.start()
        // Talk and read has ears and no mouth.
        var configuration = LocalSpeechOutput.Configuration()
        configuration.speakingRate = pace.rate
        configuration.sentencePause = pace.sentencePause
        let output = mode.speaksAloud
            ? voice.map { LocalSpeechOutput(
                audio: audio, engine: $0, cache: phraseCache, clock: clock, configuration: configuration, speed: synthesisSpeed) } : nil
        var input: MicrophoneGate?
        if mode.hearsSpeech {
            let models = try await speechModels(recognizer: recognizer)
            input = MicrophoneGate(
                wrapping: LocalSpeechInput(audio: audio, models: models, clock: clock, configuration: listening), clock: clock)
        }
        return SpeechIO(audio: audio, input: input, output: output)
    }

    /// The ears' models, using only what is on disk: `ModelManager.speechModels()` would start
    /// downloads for missing optional models in the middle of an interview. Any other Parakeet
    /// recogniser loaded earlier is let go.
    private func speechModels(recognizer: TurnRecognizer?) async throws -> SpeechModels {
        let voice = try await modelManager.vadModel()
        let streaming = isDownloaded(.streamingASR) ? try? await modelManager.makeStreamingTranscriber() : nil
        let turnEnd = try? await modelManager.smartTurn()
        var transcriber: (any TurnTranscriber)?
        switch recognizer {
        case .apple:
            transcriber = makeAppleTranscriber()
        case .some(let recognizer):
            if let model = recognizer.model, isDownloaded(model) {
                transcriber = try? await modelManager.makeTurnTranscriber(model)
            }
        case nil:
            break
        }
        await modelManager.releaseTurnModels(keeping: recognizer?.model)
        return SpeechModels(voice: voice, streaming: streaming, turnEnd: turnEnd, transcriber: transcriber)
    }

    // MARK: - Voice samples

    /// Somewhere to play a voice sample (Settings → Voice, the setup screen): a fresh audio
    /// engine with an interview's own mouth on it, for playback only. The microphone is never
    /// opened: `AudioIO` touches the input only in `startCapture`, which nothing here calls.
    /// The sample's sentences aren't kept in the phrase cache. It speaks at `speed`, as an interview does.
    public func makeSampleOutput(voice: any TTSEngine, speed: SpeakingSpeed = .normal) throws -> VoiceSampleOutput {
        let audio = AudioIO()
        try audio.start()
        var configuration = LocalSpeechOutput.Configuration()
        configuration.cacheLiveSentences = false
        configuration.speakingRate = speed.rate
        let output = LocalSpeechOutput(
            audio: audio, engine: voice, cache: phraseCache, clock: SystemClock(), configuration: configuration, speed: synthesisSpeed)
        return VoiceSampleOutput(output: output) { audio.stop() }
    }
}

/// A voice sample's mouth (`SpeechStack.makeSampleOutput`), and what lets its audio go.
public final class VoiceSampleOutput: Sendable {
    public let output: any SpeechOutput
    private let onClose: @Sendable () -> Void

    public init(output: any SpeechOutput, onClose: @escaping @Sendable () -> Void = {}) {
        self.output = output
        self.onClose = onClose
    }

    /// Stops the audio engine behind it, if it has one.
    public func close() {
        onClose()
    }
}

/// One interview's audio: the engine, the mouth and (in voice mode) the ears. Either built on
/// a fresh `AudioIO` (`SpeechStack.makeIO`) or around ports the caller supplied
/// (`SessionServices.speechPorts`), which have no audio engine of ours to manage.
final class SpeechIO: Sendable {
    /// Nil for supplied ports.
    let audio: AudioIO?
    /// The ears behind a mute gate; nil in typed-input modes.
    let input: MicrophoneGate?
    /// The mouth; nil when the replies are read (talk and read).
    let output: (any SpeechOutput)?
    /// The route of supplied ports, which can't report changes.
    private let fixedRoute: OutputRoute?
    private let observer = Mutex<UUID?>(nil)

    init(audio: AudioIO, input: MicrophoneGate?, output: LocalSpeechOutput?) {
        self.audio = audio
        self.input = input
        self.output = output
        fixedRoute = nil
    }

    /// Supplied ports. The ears go behind a mute gate like the real microphone's, so the
    /// session's mute works the same; they are dropped outside `.voice`.
    init(ports: SpeechPorts, mode: IOMode, clock: any InterviewClock) {
        audio = nil
        input = mode.hearsSpeech ? ports.input.map { MicrophoneGate(wrapping: $0, clock: clock) } : nil
        output = mode.speaksAloud ? ports.output : nil
        fixedRoute = ports.route
    }

    /// Tells the engine the current route and every change: headphones allow quicker barge-in
    ///, and the engine assumes speakers until told otherwise.
    func attach(to engine: InterviewEngine) async {
        guard let audio else {
            if let fixedRoute { await engine.setOutputRoute(fixedRoute) }
            return
        }
        await engine.setOutputRoute(audio.route)
        let id = audio.observe { [weak engine] event in
            guard case .routeChanged(let route) = event, let engine else { return }
            Task { await engine.setOutputRoute(route) }
        }
        observer.withLock { $0 = id }
    }

    /// Releases the audio engine. The interview engine stops the ears itself when it ends.
    func shutdown() {
        guard let audio else { return }
        if let id = observer.withLock({ $0 }) { audio.removeObserver(id) }
        audio.stop()
    }
}

/// Keeps the latest model statuses and fans them out (see `SpeechStack`).
final class ModelStatusBoard: Sendable {
    private let broadcast = Broadcast<[ModelManager.Model: ModelManager.Status]>()
    private let task: Task<Void, Never>

    init(watching manager: ModelManager) {
        let broadcast = self.broadcast
        var initial: [ModelManager.Model: ModelManager.Status] = [:]
        for model in ModelManager.Model.allCases { initial[model] = .idle }
        broadcast.yield(initial)
        task = Task {
            var statuses = initial
            for await (model, status) in manager.updates {
                statuses[model] = status
                broadcast.yield(statuses)
            }
        }
    }

    deinit { task.cancel() }

    func subscribe() -> AsyncStream<[ModelManager.Model: ModelManager.Status]> { broadcast.subscribe() }
}
