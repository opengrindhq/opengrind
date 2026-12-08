import FluidAudio
import Foundation

/// The small PocketTTS-architecture models FluidAudio added on 20 Oct 2026, by default Gradium's
/// Phonon 31M (Apache-2.0, 25 English voices, its own text normaliser for numbers, emails and
/// symbols). A bake-off candidate against PocketTTS 100M: smaller and faster on paper, but the
/// FlowLM runs on the Neural Engine (first load compiles for tens of seconds) and voice cloning
/// isn't wired for these models yet.
public actor PhononEngine: TTSEngine {
    public nonisolated let engineID: String
    public nonisolated let voiceID: String
    public nonisolated let sampleRate = Double(PocketTtsConstants.audioSampleRate)

    private let manager: PocketTtsSmallManager
    private var prepared = false

    public init(model: PocketTtsSmallModel = .phonon31m, voice: String? = nil) {
        manager = PocketTtsSmallManager(model: model, defaultVoice: voice)
        engineID = model == .phonon31m ? "phonon" : "pocket-small-\(model.rawValue)"
        voiceID = voice ?? model.defaultVoice
    }

    public func prepare() async throws {
        guard !prepared else { return }
        if !(await manager.isInitialized) { try await manager.initialize() }
        _ = try await manager.synthesizeSamples(text: "Okay.", voice: voiceID, deEss: false)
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
        if !(await manager.isInitialized) { try await manager.initialize() }
        return try await manager.synthesizeStreaming(text: text, voice: voiceID)
    }
}
