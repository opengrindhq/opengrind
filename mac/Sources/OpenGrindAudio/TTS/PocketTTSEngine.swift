import CryptoKit
import FluidAudio
import Foundation

/// Kyutai PocketTTS (100M) through FluidAudio: streaming 80 ms frames at 24 kHz, ~35 ms to the
/// first frame once warm on an M5 Pro, and voice cloning from a few seconds of reference audio.
public actor PocketTTSEngine: TTSEngine {
    public enum Voice: Sendable, Hashable {
        /// One of PocketTTS's own voices (`eve`, `michael`, `paul`, …).
        case builtIn(String)
        /// A voice cloned from a recording of clean speech (`VoiceClip`). Only its first 10 s
        /// are heard: the encoder's input is fixed at 10 s.
        case cloned(from: URL)

        /// The voice a settings name means: PocketTTS's own, or the default for one the app doesn't
        /// speak with (`PocketVoices.retired`).
        public static func named(_ name: String) -> Voice {
            .builtIn(PocketVoices.retired.contains(name) ? PocketVoices.defaultVoice : name)
        }
    }

    public nonisolated let engineID = "pocket"
    public nonisolated let voiceID: String
    /// The English pack FluidAudio loads (Kyutai's `english_2026-10` since FluidAudio 0.18.2).
    /// A cloned embedding is conditioning in one pack's space, and cached lines are that pack's
    /// audio, so both are keyed by it.
    public nonisolated let weightsID = PocketTTSEngine.pack
    public static let pack = "english_2026-10"
    public nonisolated let sampleRate = Double(PocketTtsConstants.audioSampleRate)
    public nonisolated let voice: Voice
    /// PocketTTS repeats words in a short sentence crowded with names it doesn't know: a greeting
    /// like "Hi <name>, I'm Pooja." alone came out with the name or "I'm Pooja" said twice in most
    /// takes, and cleanly with the next sentence after it.
    public nonisolated let shortestSentenceWords = 6

    private let manager: PocketTtsManager
    private let paths: AudioPaths
    /// `nil`: the temperature the pack was tuned for (0.3 for the English pack).
    private let temperature: Float?
    private var clonedVoice: PocketTtsVoiceData?
    private var prepared = false

    /// - Parameter manager: share one manager (and its loaded models) between engines.
    public init(
        voice: Voice = .builtIn(PocketTtsConstants.defaultVoice), manager: PocketTtsManager = PocketTtsManager(),
        paths: AudioPaths = .standard, temperature: Float? = nil
    ) {
        self.voice = voice
        self.manager = manager
        self.paths = paths
        self.temperature = temperature
        switch voice {
        case .builtIn(let name): voiceID = name
        case .cloned(let url): voiceID = Self.clonedVoiceID(forClip: url)
        }
    }

    /// A cloned voice's ID: "clone-" and a fingerprint of the clip's bytes, so phrase-cache
    /// entries and the cached embedding follow the recording, not its file name.
    public static func clonedVoiceID(forClip url: URL) -> String {
        "clone-" + fingerprint(of: url)
    }

    /// Where the embedding cloned from `clip` is cached (written on the first `prepare`).
    public static func embeddingURL(forClip clip: URL, paths: AudioPaths) -> URL {
        paths.voices.appendingPathComponent("\(clonedVoiceID(forClip: clip))-\(pack).bin")
    }

    /// Embeddings cached before the pack was part of the name (FluidAudio's April pack), which
    /// the current pack can't use; removed with the clip.
    public static func legacyEmbeddingURL(forClip clip: URL, paths: AudioPaths) -> URL {
        paths.voices.appendingPathComponent("\(clonedVoiceID(forClip: clip)).bin")
    }

    public func prepare() async throws {
        guard !prepared else { return }
        try await manager.initialize()
        switch voice {
        case .cloned(let url):
            clonedVoice = try await loadOrClone(url)
        case .builtIn:
            break
        }
        // The first synthesis after loading pays CoreML's per-model specialisation (~2.3 s
        // measured); do it now rather than on the interviewer's first line.
        _ = try await render("Okay.")
        prepared = true
    }

    public nonisolated func synthesize(_ text: String) -> AsyncThrowingStream<[Float], Error> {
        .producing { continuation in
            for try await frame in try await self.frames(for: text) {
                try Task.checkCancellation()
                continuation.yield(frame.samples)
            }
        }
    }

    private func frames(for text: String) async throws -> AsyncThrowingStream<PocketTtsSynthesizer.AudioFrame, Error> {
        if !(await manager.isAvailable) { try await manager.initialize() }
        if let clonedVoice {
            return try await manager.synthesizeStreaming(text: text, voiceData: clonedVoice, temperature: temperature)
        }
        if case .builtIn(let name) = voice {
            return try await manager.synthesizeStreaming(text: text, voice: name, temperature: temperature)
        }
        throw TTSFailure.notPrepared("the cloned voice hasn't been prepared")
    }

    /// Cloned embeddings are cached under `voices/`, keyed by the reference file's content, so
    /// cloning (a Mimi-encoder pass) happens once per reference recording.
    private func loadOrClone(_ url: URL) async throws -> PocketTtsVoiceData {
        let cached = Self.embeddingURL(forClip: url, paths: paths)
        if FileManager.default.fileExists(atPath: cached.path) {
            return try manager.loadClonedVoice(from: cached)
        }
        let data = try await manager.cloneVoice(from: url)
        try AudioPaths.ensureDirectory(paths.voices)
        try manager.saveClonedVoice(data, to: cached)
        return data
    }

    static func fingerprint(of url: URL) -> String {
        guard let data = try? Data(contentsOf: url) else { return url.lastPathComponent }
        return SHA256.hash(data: data).prefix(8).map { String(format: "%02x", $0) }.joined()
    }
}

public enum TTSFailure: Error, LocalizedError {
    case notPrepared(String)

    public var errorDescription: String? {
        switch self {
        case .notPrepared(let detail): "Text-to-speech isn't ready: \(detail)."
        }
    }
}
