import FluidAudio
import Foundation

/// Kokoro 82M through FluidAudio's ANE pipeline. Clean and fast (~110–250 ms per sentence once
/// warm), but not streaming: each sentence arrives in one piece. The fallback when PocketTTS isn't
/// available, and a bake-off candidate.
public actor KokoroEngine: TTSEngine {
    public nonisolated let engineID = "kokoro"
    public nonisolated let voiceID: String
    public nonisolated let sampleRate = Double(KokoroAneConstants.sampleRate)

    private let manager: KokoroAneManager
    private var prepared = false

    /// - Parameter voice: one of `KokoroAneConstants.englishVoices`, e.g. `af_heart`, `am_michael`.
    public init(voice: String = KokoroAneConstants.defaultVoice, manager: KokoroAneManager? = nil) {
        voiceID = voice
        self.manager = manager ?? KokoroAneManager(defaultVoice: voice)
    }

    public func prepare() async throws {
        guard !prepared else { return }
        try await manager.initialize(preloadVoices: [voiceID])
        // First call compiles the ANE stages (~1.1 s measured).
        _ = try await manager.synthesizeDetailed(text: "Okay.", voice: voiceID)
        prepared = true
    }

    public nonisolated func synthesize(_ text: String) -> AsyncThrowingStream<[Float], Error> {
        .producing { continuation in
            continuation.yield(try await self.samples(for: text))
        }
    }

    private func samples(for text: String) async throws -> [Float] {
        if !prepared {
            try await manager.initialize(preloadVoices: [voiceID])
            prepared = true
        }
        return try await manager.synthesizeDetailed(text: text, voice: voiceID).samples
    }
}
