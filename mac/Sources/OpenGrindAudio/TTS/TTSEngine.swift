import Foundation

/// Mono PCM audio.
public struct TTSAudio: Sendable, Equatable {
    public var samples: [Float]
    public var sampleRate: Double

    public init(samples: [Float], sampleRate: Double) {
        self.samples = samples
        self.sampleRate = sampleRate
    }

    public var duration: TimeInterval { Double(samples.count) / sampleRate }
}

/// A text-to-speech engine that streams audio for one sentence at a time.
///
/// The output layer calls `synthesize` once per sentence as the talker streams, and schedules
/// each piece as soon as it arrives; engines that can't stream (Kokoro) yield one piece.
public protocol TTSEngine: Sendable {
    /// Stable short name, part of phrase-cache keys: "pocket", "kokoro", "system".
    var engineID: String { get }
    /// Identifies the voice (a built-in name, or a hash of a cloned voice's reference audio).
    var voiceID: String { get }
    /// The weights the voice is rendered with, when they can change under the same voice name
    /// (PocketTTS's English pack); part of phrase-cache keys, so audio from older weights is never
    /// replayed. Empty for engines whose voices don't change.
    var weightsID: String { get }
    /// Rate of the samples `synthesize` yields.
    var sampleRate: Double { get }
    /// Sentences with fewer words than this are joined to the next sentence of the line before
    /// they are synthesised, for an engine that says short sentences badly. 0: every sentence
    /// is synthesised on its own.
    var shortestSentenceWords: Int { get }
    /// Downloads/loads models and warms them up so the first real sentence is fast.
    func prepare() async throws
    /// Audio for `text`, in order, as soon as each piece is ready. Cancelling the consuming task
    /// stops synthesis.
    func synthesize(_ text: String) -> AsyncThrowingStream<[Float], Error>
}

extension TTSEngine {
    public var weightsID: String { "" }
    public var shortestSentenceWords: Int { 0 }

    /// Collects a whole sentence.
    public func render(_ text: String) async throws -> TTSAudio {
        var samples: [Float] = []
        for try await piece in synthesize(text) { samples += piece }
        return TTSAudio(samples: samples, sampleRate: sampleRate)
    }
}

extension AsyncThrowingStream where Element == [Float], Failure == Error {
    /// A stream fed by `body` on a task that is cancelled when the consumer goes away.
    static func producing(_ body: @escaping @Sendable (Continuation) async throws -> Void) -> Self {
        AsyncThrowingStream { continuation in
            let task = Task {
                do {
                    try await body(continuation)
                    continuation.finish()
                } catch {
                    continuation.finish(throwing: error)
                }
            }
            continuation.onTermination = { _ in task.cancel() }
        }
    }
}
