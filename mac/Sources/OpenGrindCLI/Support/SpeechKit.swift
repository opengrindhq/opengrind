import ArgumentParser
import FluidAudio
import Foundation
import OpenGrindAudio
import OpenGrindSession

/// The TTS engines the CLI can speak with.
enum VoiceEngineChoice: String, ExpressibleByArgument, CaseIterable {
    case pocket, kokoro, system, phonon
}

/// Speech models and voices for the CLI's speech commands, from the app's data directory.
/// Models already on disk are loaded; `allowDownload` decides what happens to missing ones.
struct SpeechKit {
    let manager: ModelManager
    let paths: OpenGrindPaths

    init(paths: OpenGrindPaths) {
        Self.quietFluidAudio()
        var settings = ModelManager.Settings()
        settings.paths = paths.audio
        manager = ModelManager(settings: settings)
        self.paths = paths
    }

    /// A prepared TTS engine. `voice` is the engine's voice name (PocketTTS `alba`, Kokoro
    /// `af_heart`, a system voice identifier); nil is the engine's default.
    func voice(_ choice: VoiceEngineChoice, voice: String?, temperature: Float? = nil, allowDownload: Bool = false) async throws -> any TTSEngine {
        let engine: any TTSEngine
        switch choice {
        case .pocket:
            try requireDownloaded(.pocketTTS, allowDownload: allowDownload)
            try await manager.ensure(.pocketTTS)
            let name = PocketTTSEngine.Voice.named(voice ?? PocketVoices.defaultVoice)
            engine = temperature.map { PocketTTSEngine(voice: name, manager: manager.pocket, paths: paths.audio, temperature: $0) }
                ?? PocketTTSEngine(voice: name, manager: manager.pocket, paths: paths.audio)
        case .kokoro:
            try requireDownloaded(.kokoro, allowDownload: allowDownload)
            try await manager.ensure(.kokoro)
            engine = voice.map { KokoroEngine(voice: $0, manager: manager.kokoro) } ?? KokoroEngine(manager: manager.kokoro)
        case .system:
            engine = SystemTTSEngine(voiceIdentifier: voice)
        case .phonon:
            engine = PhononEngine(voice: voice)
        }
        try await engine.prepare()
        return engine
    }

    /// The ears' models from disk: Silero is required, the rest are used when present.
    func speechModels() async throws -> SpeechModels {
        try requireDownloaded(.vad, allowDownload: false)
        return SpeechModels(
            voice: try await manager.vadModel(),
            streaming: manager.isDownloaded(.streamingASR) ? try? await manager.makeStreamingTranscriber() : nil,
            turnEnd: try? await manager.smartTurn(),
            transcriber: manager.isDownloaded(.batchASR) ? try? await manager.makeTurnTranscriber() : nil)
    }

    /// FluidAudio's debug builds mirror every log line (each TTS chunk, each KV prefill) to the
    /// console, which buries a command's own output. Warnings and errors still show;
    /// `OPENGRIND_AUDIO_LOG=1` keeps everything.
    static func quietFluidAudio() {
        guard ProcessInfo.processInfo.environment["OPENGRIND_AUDIO_LOG"] != "1" else { return }
        AppLogger.minimumLevel = .warning
    }

    func requireDownloaded(_ model: ModelManager.Model, allowDownload: Bool) throws {
        guard allowDownload || manager.isDownloaded(model) else {
            throw ValidationError("\(model.displayName) isn't downloaded. Download it in the app (or pass --download).")
        }
    }
}
