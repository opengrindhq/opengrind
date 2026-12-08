import Foundation
import OpenGrindAudio
import OpenGrindCore

/// A mouth that makes no sound: it runs each sentence through its engine, throws the audio
/// away, and reports the line as heard at the pace of that audio. The demo's voice sample (the
/// demo plays nothing) and, with a fake engine, the speakers in tests.
actor SilentSpeechOutput: SpeechOutput {
    nonisolated let events: AsyncStream<PlaybackEvent>
    private let continuation: AsyncStream<PlaybackEvent>.Continuation
    private let engine: any TTSEngine
    private let clock = SystemClock()
    private var line: (id: UUID, task: Task<Void, Never>)?
    private var heard: [String] = []

    init(engine: any TTSEngine) {
        self.engine = engine
        (events, continuation) = AsyncStream.makeStream(of: PlaybackEvent.self)
    }

    func prepare(phrases: [String]) async {}

    /// One line at a time: a new one replaces the one playing.
    func speak(id: UUID, chunks: AsyncStream<String>) async {
        await stop(id: nil)
        heard = []
        line = (id, Task { await self.play(id, chunks) })
    }

    func stop(id: UUID?) async {
        guard let line, id == nil || id == line.id else { return }
        line.task.cancel()
        self.line = nil
        continuation.yield(.finished(id: line.id, heardText: heard.joined(separator: " "), completed: false, at: clock.now))
    }

    private func play(_ id: UUID, _ chunks: AsyncStream<String>) async {
        var started = false
        for await text in chunks {
            do {
                for try await piece in engine.synthesize(text) {
                    try Task.checkCancellation()
                    if !started, !piece.isEmpty {
                        started = true
                        continuation.yield(.started(id: id, at: clock.now))
                    }
                    try await Task.sleep(for: .seconds(Double(piece.count) / engine.sampleRate))
                }
            } catch {
                if Task.isCancelled || error is CancellationError { return }  // `stop` said `finished`
                continue  // the engine failed on this sentence: it goes unheard
            }
            guard line?.id == id else { return }
            heard.append(text)
            continuation.yield(.progress(id: id, heardText: heard.joined(separator: " "), at: clock.now))
        }
        guard line?.id == id else { return }
        line = nil
        continuation.yield(.finished(id: id, heardText: heard.joined(separator: " "), completed: started, at: clock.now))
    }
}

/// The demo's voice: silence as long as the sentence would take to say (0.065 s a character,
/// the pace `HeardText` assumes).
struct SilentTTS: TTSEngine {
    let engineID = "silent"
    let voiceID = "silent"
    let sampleRate = 24_000.0

    func prepare() async throws {}

    func synthesize(_ text: String) -> AsyncThrowingStream<[Float], Error> {
        let samples = Int(Double(text.count) * 0.065 * sampleRate)
        return AsyncThrowingStream { continuation in
            // A tiny value, not zero, so "started" means what it does on a real mouth.
            continuation.yield([Float](repeating: 1e-4, count: samples))
            continuation.finish()
        }
    }
}
