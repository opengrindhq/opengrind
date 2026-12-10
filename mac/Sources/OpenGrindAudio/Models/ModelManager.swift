@preconcurrency import CoreML
import FluidAudio
import Foundation
import OSLog
import Synchronization

private let log = Logger(subsystem: "OpenGrind", category: "ModelManager")

/// Downloads, loads, warms and hands out every speech model, with per-model status for the
/// onboarding screen.
///
/// "Warm" means loaded *and* run once: CoreML specialises a model on its first prediction, which
/// cost 2.3 s for PocketTTS and 1.1 s for Kokoro on the M5 Pro, so a cold model would make the
/// interviewer's first line late. Loaded models stay referenced here until `releaseAll()`, which `SpeechStack` calls a few
/// minutes after the last voice session.
public actor ModelManager {
    public enum Model: String, CaseIterable, Sendable, Codable {
        /// Silero VAD (1 MB).
        case vad
        /// Parakeet EOU 120M, streaming partials and end-of-utterance (~220 MB per chunk size).
        case streamingASR
        /// Parakeet TDT 0.6B v2, English, the recommended re-decode (~443 MB). The name predates
        /// the choice of recogniser (Settings → Voice) and stays: onboarding downloads this one.
        case batchASR
        /// Parakeet TDT 0.6B v3, 25 European languages; the re-decode until 30 Oct (~461 MB).
        case batchASRv3
        /// Parakeet Ultra, moondream's post-training of v3, same languages (~614 MB).
        case batchASRUltra
        /// Parakeet CTC 110M for vocabulary boosting (~100 MB).
        case vocabularyBoost
        /// PocketTTS 100M (~530 MB).
        case pocketTTS
        /// Kokoro 82M (~90 MB), the fallback voice.
        case kokoro
        /// PocketTTS's Mimi encoder (`mimi_encoderv2`, 44 MB), fetched the first time a voice is
        /// cloned and only needed for cloning.
        case voiceEncoder

        public var displayName: String {
            switch self {
            case .vad: "Voice activity detection"
            case .streamingASR: "Live transcription"
            case .batchASR: "Accurate transcription"
            case .batchASRv3: "Accurate transcription (Parakeet TDT v3)"
            case .batchASRUltra: "Accurate transcription (Parakeet Ultra)"
            case .vocabularyBoost: "Technical vocabulary"
            case .pocketTTS: "Interviewer voice"
            case .kokoro: "Backup voice"
            case .voiceEncoder: "Voice cloning encoder"
            }
        }

        /// Rough download size for the onboarding screen.
        public var approximateBytes: Int64 {
            switch self {
            case .vad: 1_000_000
            case .streamingASR: 220_000_000
            case .batchASR: 443_000_000
            case .batchASRv3: 461_000_000
            case .batchASRUltra: 614_000_000
            case .vocabularyBoost: 98_000_000
            case .pocketTTS: 530_000_000
            case .kokoro: 91_000_000
            case .voiceEncoder: 44_400_000
            }
        }

        /// Needed for a voice interview; the rest improve it.
        public static let essential: Set<Model> = [.vad, .streamingASR, .batchASR, .pocketTTS]

        /// The Parakeet TDT models that can re-decode a turn, best first on the interview bench.
        public static let turnModels: [Model] = [.batchASR, .batchASRUltra, .batchASRv3]

        /// The Parakeet TDT version a turn model loads; nil for every other model.
        public var asrVersion: AsrModelVersion? {
            switch self {
            case .batchASR: .v2
            case .batchASRv3: .v3
            case .batchASRUltra: .ultra
            default: nil
            }
        }
    }

    public enum Status: Sendable, Equatable {
        case idle
        /// `progress` is nil when the source doesn't report it (FluidAudio's TTS and CTC loaders).
        case downloading(progress: Double?)
        case loading
        case ready
        case failed(String)
    }

    public struct Settings: Sendable {
        /// 160 ms chunks give partials ~0.3 s sooner and end-of-utterance ~0.8 s sooner than
        /// 320 ms (measured), at a higher streaming WER that the TDT re-decode makes irrelevant.
        public var streamingChunk: StreamingChunkSize = .ms160
        public var paths: AudioPaths = .standard
        public init() {}
    }

    public let settings: Settings
    /// Status changes, for one consumer (the onboarding UI or the CLI).
    public nonisolated let updates: AsyncStream<(Model, Status)>
    private let updatesContinuation: AsyncStream<(Model, Status)>.Continuation
    private var statuses: [Model: Status] = [:]
    private var loading: [Model: Task<Void, Error>] = [:]
    /// Fetches without a load (`download(_:)`), so `ensure` can wait for one before loading.
    private var downloads: [Model: Task<Void, Error>] = [:]

    private var vad: VadManager?
    private var streamingManager: StreamingEouAsrManager?
    private var streamingHandedOut = false
    /// Loaded TDT models by turn model. Usually one: `releaseTurnModels(keeping:)` drops the
    /// others when an interview picks its recogniser, since each holds ~0.5 GB.
    private var asr: [Model: AsrModels] = [:]
    private var ctc: CtcModels?
    /// Smart Turn ships in the app, so it is loaded on first use, not downloaded.
    private var turnDetector: Task<SmartTurnDetector, Error>?
    /// The voices' managers. Replaced by `releaseAll()`: FluidAudio's PocketTTS has no way to unload its models, so a new
    /// manager is how they go.
    private nonisolated let voices: Mutex<(pocket: PocketTtsManager, kokoro: KokoroAneManager)>
    public nonisolated var pocket: PocketTtsManager { voices.withLock { $0.pocket } }
    public nonisolated var kokoro: KokoroAneManager { voices.withLock { $0.kokoro } }

    public init(settings: Settings = .init()) {
        self.settings = settings
        (updates, updatesContinuation) = AsyncStream.makeStream(of: (Model, Status).self, bufferingPolicy: .bufferingNewest(64))
        voices = Mutex((pocket: PocketTtsManager(), kokoro: KokoroAneManager()))
    }

    public func status(of model: Model) -> Status { statuses[model] ?? .idle }
    public var allStatuses: [Model: Status] { Dictionary(uniqueKeysWithValues: Model.allCases.map { ($0, status(of: $0)) }) }

    /// Whether every file `model` needs to load without the network is on disk, so a download cut
    /// short (the app quit, the Mac slept) doesn't read as done. Only file checks, no loading:
    /// safe in a view body. What each model needs is in `ModelFiles`.
    public nonisolated func isDownloaded(_ model: Model) -> Bool {
        let fm = FileManager.default
        let support = fm.urls(for: .applicationSupportDirectory, in: .userDomainMask)[0]
            .appendingPathComponent("FluidAudio/Models", isDirectory: true)
        let ttsCache = fm.homeDirectoryForCurrentUser.appendingPathComponent(".cache/fluidaudio/Models", isDirectory: true)
        return ModelFiles.isComplete(ModelFiles.requirements(
            for: model, streamingChunk: settings.streamingChunk, support: support, ttsCache: ttsCache))
    }

    /// Where FluidAudio's PocketTTS looks for the shared (English) Mimi encoder.
    nonisolated static var voiceEncoderURL: URL {
        FileManager.default.homeDirectoryForCurrentUser
            .appendingPathComponent(".cache/fluidaudio/Models", isDirectory: true)
            .appendingPathComponent(Repo.pocketTts.folderName, isDirectory: true)
            .appendingPathComponent(ModelNames.PocketTTS.mimiEncoderFile, isDirectory: true)
    }

    // MARK: - Preparing

    /// Downloads, loads and warms `models` concurrently. Failures are reported through status,
    /// not thrown, so one bad download doesn't block the others.
    public func prepare(_ models: Set<Model> = Model.essential) async {
        await withTaskGroup(of: Void.self) { group in
            for model in models {
                group.addTask { try? await self.ensure(model) }
            }
        }
    }

    /// Loads one model if needed, waiting for an in-flight load.
    public func ensure(_ model: Model) async throws {
        // A download-only fetch of the same files is under way: let it finish (or fail) first.
        if let download = downloads[model] { _ = try? await download.value }
        if status(of: model) == .ready { return }
        if let task = loading[model] { return try await task.value }
        let task = Task { try await self.load(model) }
        loading[model] = task
        defer { loading[model] = nil }
        do {
            try await task.value
            set(model, .ready)
        } catch {
            set(model, .failed(error.localizedDescription))
            log.error("\(model.rawValue, privacy: .public) failed: \(error.localizedDescription, privacy: .public)")
            throw error
        }
    }

    /// Downloads `model` without loading it: for a recogniser picked in Settings, which may not
    /// be used for a while, since a loaded TDT model holds ~0.5 GB for the app's lifetime, and for
    /// the voice download in the background. Status goes `downloading` → `idle` (with
    /// `isDownloaded` now true), or `failed`.
    ///
    /// Only the Parakeet TDT models and the streaming recogniser have a fetch apart
    /// from their load (`fetchesWithoutLoading`). The rest are loaded instead (`ensure`): VAD
    /// (1 MB), PocketTTS and Kokoro, whose downloaders also fetch the voices a first line needs,
    /// and the vocabulary and cloning models.
    public func download(_ model: Model) async throws {
        if isDownloaded(model) || status(of: model) == .ready { return }
        if let task = loading[model] { return try await task.value }
        if let task = downloads[model] { return try await task.value }
        guard let fetch = fetchWithoutLoading(model) else { return try await ensure(model) }
        set(model, .downloading(progress: nil))
        let task = Task { try await fetch() }
        downloads[model] = task
        defer { downloads[model] = nil }
        do {
            try await task.value
            // An `ensure` that waited for this may already be loading it.
            if loading[model] == nil { set(model, .idle) }
        } catch {
            if loading[model] == nil { set(model, .failed(error.localizedDescription)) }
            log.error("\(model.rawValue, privacy: .public) download failed: \(error.localizedDescription, privacy: .public)")
            throw error
        }
    }

    /// Whether `download(_:)` fetches `model` without loading it into memory.
    public nonisolated static func fetchesWithoutLoading(_ model: Model) -> Bool {
        switch model {
        case .batchASR, .batchASRv3, .batchASRUltra, .streamingASR: true
        default: false
        }
    }

    /// The fetch a model's load starts with, on its own; nil for models FluidAudio only fetches
    /// as part of loading them. Each is the same call, to the same place, as the load's, so the
    /// load finds the files and doesn't fetch again.
    private func fetchWithoutLoading(_ model: Model) -> (@Sendable () async throws -> Void)? {
        guard Self.fetchesWithoutLoading(model) else { return nil }
        let progress = progressHandler(model)
        switch model {
        case .batchASR, .batchASRv3, .batchASRUltra:
            let version = model.asrVersion!
            return { _ = try await AsrModels.download(version: version, progressHandler: progress) }
        case .streamingASR:
            // `StreamingEouAsrManager.loadModels` fetches with `ModelHub.loadWithRecovery`, which
            // downloads the chunk size's repo into this root with these files.
            let root = Self.streamingRoot
            let repo = ModelFiles.streamingRepo(settings.streamingChunk)
            return {
                try await ModelHub.download(
                    repo, to: root, additionalModelNames: ModelNames.ParakeetEOU.requiredModels, progressHandler: progress)
            }
        default:
            return nil
        }
    }

    /// Where FluidAudio's streaming recogniser keeps its repos (its own default, which is private).
    private nonisolated static var streamingRoot: URL {
        ModelFiles.streamingRoot(support: FileManager.default.urls(for: .applicationSupportDirectory, in: .userDomainMask)[0]
            .appendingPathComponent("FluidAudio/Models", isDirectory: true))
    }

    private func set(_ model: Model, _ status: Status) {
        statuses[model] = status
        updatesContinuation.yield((model, status))
    }

    private func progressHandler(_ model: Model) -> ProgressHandler {
        { [weak self] progress in
            Task { await self?.reportProgress(model, progress) }
        }
    }

    private func reportProgress(_ model: Model, _ progress: DownloadProgress) {
        if case .compiling = progress.phase {
            // A download-only fetch compiles too, but nothing is being loaded for use.
            if status(of: model) != .ready, downloads[model] == nil { set(model, .loading) }
        } else {
            reportDownload(model, progress.fractionCompleted)
        }
    }

    /// Progress callbacks hop here through tasks, so a late one must not undo `loading`/`ready`.
    private func reportDownload(_ model: Model, _ fraction: Double) {
        switch status(of: model) {
        case .idle, .downloading: set(model, .downloading(progress: fraction))
        case .loading, .ready, .failed: break
        }
    }

    private func load(_ model: Model) async throws {
        set(model, isDownloaded(model) ? .loading : .downloading(progress: nil))
        let silence = [Float](repeating: 0, count: 16_000)
        switch model {
        case .vad:
            let manager = try await VadManager(config: .default, progressHandler: progressHandler(model))
            _ = try await manager.processStreamingChunk(Array(silence.prefix(VadManager.chunkSize)), state: VadStreamState.initial())
            vad = manager
        case .streamingASR:
            let manager = try await makeStreamingManager(progress: progressHandler(model))
            streamingManager = manager
            streamingHandedOut = false
        case .batchASR, .batchASRv3, .batchASRUltra:
            let models = try await AsrModels.downloadAndLoad(version: model.asrVersion!, progressHandler: progressHandler(model))
            let warm = ParakeetTDTTranscriber(models: models)
            _ = try? await warm.transcribe(silence)
            asr[model] = models
        case .vocabularyBoost:
            ctc = try await CtcModels.downloadAndLoad(variant: .ctc110m)
        case .pocketTTS:
            try await PocketTTSEngine(manager: pocket, paths: settings.paths).prepare()
        case .kokoro:
            try await KokoroEngine(manager: kokoro).prepare()
        case .voiceEncoder:
            // Fetched here rather than left to `PocketTtsManager.cloneVoice`, which downloads it
            // without progress. The manager finds it in the same place and loads it lazily.
            if !isDownloaded(.voiceEncoder) {
                let repo = Self.voiceEncoderURL.deletingLastPathComponent()
                try FileManager.default.createDirectory(at: repo, withIntermediateDirectories: true)
                try await ModelHub.download(
                    .pocketTts, subdirectory: ModelNames.PocketTTS.mimiEncoderFile, to: repo,
                    progressHandler: progressHandler(model))
            }
            guard isDownloaded(.voiceEncoder) else { throw PocketTTSError.downloadFailed("the voice encoder didn't download") }
        }
    }

    private func makeStreamingManager(progress: ProgressHandler?) async throws -> StreamingEouAsrManager {
        // Debounce 0: the flag reports the model's own end-of-utterance token; timing is ours.
        let manager = StreamingEouAsrManager(chunkSize: settings.streamingChunk, eouDebounceMs: 0)
        try await manager.loadModels(progressHandler: progress)
        let warm = ParakeetEOUTranscriber(manager: manager)
        _ = try await warm.append([Float](repeating: 0, count: 16_000))
        await warm.reset()
        return manager
    }

    // MARK: - Handing out

    public func vadModel() async throws -> SileroVoiceModel {
        try await ensure(.vad)
        return SileroVoiceModel(manager: vad!)
    }

    /// A streaming recogniser for one input. It is stateful, so every input gets its own: the
    /// first comes from the warm instance, later ones load another copy (fast once compiled).
    public func makeStreamingTranscriber() async throws -> ParakeetEOUTranscriber {
        try await ensure(.streamingASR)
        if !streamingHandedOut, let streamingManager {
            streamingHandedOut = true
            return ParakeetEOUTranscriber(manager: streamingManager)
        }
        return ParakeetEOUTranscriber(manager: try await makeStreamingManager(progress: nil))
    }

    /// A batch recogniser on `model` (one of `Model.turnModels`), optionally with CTC
    /// vocabulary boosting. Boosting is off everywhere: on the interview bench no setting of it
    /// beat plain TDT without rewriting ordinary words into terms ("log in" → "log n",
    /// "heap" → "heapq"); docs/mac/modules/audio.md § Recognition.
    public func makeTurnTranscriber(_ model: Model = .batchASR, vocabularyBoost: Bool = false) async throws -> ParakeetTDTTranscriber {
        precondition(model.asrVersion != nil, "\(model) isn't a turn model")
        try await ensure(model)
        if vocabularyBoost { try? await ensure(.vocabularyBoost) }
        guard let models = asr[model] else { throw ASRError.processingFailed("\(model.displayName) isn't loaded") }
        return ParakeetTDTTranscriber(models: models, ctcModels: vocabularyBoost ? ctc : nil)
    }

    /// Lets go of every loaded TDT model but `keeping` (nil: all of them), so switching
    /// recognisers doesn't keep several 0.5 GB models. A transcriber already handed out holds
    /// its own reference until it goes away. A model still loading is left alone.
    public func releaseTurnModels(keeping: Model?) {
        for model in Model.turnModels where model != keeping && asr[model] != nil && loading[model] == nil {
            asr[model] = nil
            set(model, .idle)
            log.notice("Released \(model.rawValue, privacy: .public)")
        }
    }

    /// Lets go of every model that is loaded and not loading now, so its memory goes back; the next `ensure` (or hand-out)
    /// loads it again, as the first did. Status goes back to `.idle`. Whatever was handed out keeps its own reference until
    /// it goes, so an engine still in use works on. The voice cloning encoder is files only and stays `.ready`.
    public func releaseAll() {
        var released: [Model] = []
        for model in Model.allCases where model != .voiceEncoder && status(of: model) == .ready && loading[model] == nil {
            switch model {
            case .vad: vad = nil
            case .streamingASR:
                streamingManager = nil
                streamingHandedOut = false
            case .batchASR, .batchASRv3, .batchASRUltra: asr[model] = nil
            case .vocabularyBoost: ctc = nil
            case .pocketTTS: voices.withLock { $0.pocket = PocketTtsManager() }
            case .kokoro: voices.withLock { $0.kokoro = KokoroAneManager() }
            case .voiceEncoder: break
            }
            set(model, .idle)
            released.append(model)
        }
        // Smart Turn has no status: it loads again on its next use.
        turnDetector = nil
        if !released.isEmpty {
            log.notice("Released \(released.map(\.rawValue).joined(separator: ", "), privacy: .public)")
        }
    }

    /// The turn-end model, loaded and run once (Core ML specialises it on its first prediction)
    /// the first time it is asked for. A failed load is tried again on the next call.
    public func smartTurn() async throws -> SmartTurnDetector {
        if let turnDetector, let detector = try? await turnDetector.value { return detector }
        let task = Task {
            let detector = try SmartTurnDetector()
            _ = try await detector.predict([Float](repeating: 0, count: 16_000))
            return detector
        }
        turnDetector = task
        do {
            return try await task.value
        } catch {
            log.error("Smart Turn failed: \(error.localizedDescription, privacy: .public)")
            throw error
        }
    }

    /// Everything the ears need, skipping models that fail to load (the pipeline degrades:
    /// see `SpeechModels`). Only Silero is required.
    public func speechModels(vocabularyBoost: Bool = false) async throws -> SpeechModels {
        let voice = try await vadModel()
        return SpeechModels(
            voice: voice,
            streaming: try? await makeStreamingTranscriber(),
            turnEnd: try? await smartTurn(),
            transcriber: try? await makeTurnTranscriber(vocabularyBoost: vocabularyBoost)
        )
    }

    /// The best TTS engine available: PocketTTS, then Kokoro, then the system voice.
    public func bestVoice(pocketVoice: PocketTTSEngine.Voice = .builtIn(PocketTtsConstants.defaultVoice)) async -> any TTSEngine {
        if (try? await ensure(.pocketTTS)) != nil {
            let engine = PocketTTSEngine(voice: pocketVoice, manager: pocket, paths: settings.paths)
            if (try? await engine.prepare()) != nil { return engine }
        }
        if (try? await ensure(.kokoro)) != nil {
            return KokoroEngine(manager: kokoro)
        }
        return SystemTTSEngine()
    }
}

