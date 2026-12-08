@preconcurrency import AVFoundation
import Foundation

/// macOS's own voices through `AVSpeechSynthesizer.write`, which renders to buffers instead of the
/// speakers so the audio goes through our player (and therefore through echo cancellation).
/// Always available, no download: what the app speaks with before any model has arrived.
public final class SystemTTSEngine: TTSEngine, @unchecked Sendable {
    public let engineID = "system"
    public let voiceID: String
    /// Output rate after conversion. System voices render at 22.05 kHz (compact) or 24 kHz+
    /// (enhanced/premium) depending on the voice; everything is converted to this.
    public let sampleRate: Double = 24_000

    private let voice: AVSpeechSynthesisVoice?

    /// - Parameter voiceIdentifier: an `AVSpeechSynthesisVoice` identifier; nil picks the best
    ///   installed voice for `language` (premium, then enhanced, then default; never novelty voices).
    public init(voiceIdentifier: String? = nil, language: String = "en-US") {
        let chosen = voiceIdentifier.flatMap(AVSpeechSynthesisVoice.init(identifier:)) ?? Self.bestVoice(language: language)
        voice = chosen
        voiceID = chosen?.identifier ?? "default-\(language)"
    }

    /// Installed voices for `language`, best first.
    public static func voices(language: String = "en-US") -> [AVSpeechSynthesisVoice] {
        AVSpeechSynthesisVoice.speechVoices()
            .filter { $0.language == language && !$0.voiceTraits.contains(.isNoveltyVoice) }
            .sorted { $0.quality.rawValue > $1.quality.rawValue }
    }

    static func bestVoice(language: String) -> AVSpeechSynthesisVoice? {
        voices(language: language).first ?? AVSpeechSynthesisVoice(language: language)
    }

    public func prepare() async throws {
        _ = try await render("Okay.")
    }

    public func synthesize(_ text: String) -> AsyncThrowingStream<[Float], Error> {
        let voice = self.voice
        let outputRate = sampleRate
        return AsyncThrowingStream { continuation in
            let holder = SynthesizerHolder()
            let utterance = AVSpeechUtterance(string: text)
            utterance.voice = voice
            let converter = BufferConverter(outputRate: outputRate)
            // The synthesizer must outlive the callbacks; the termination handler keeps it alive.
            continuation.onTermination = { _ in holder.synthesizer.stopSpeaking(at: .immediate) }
            holder.synthesizer.write(utterance) { buffer in
                guard let pcm = buffer as? AVAudioPCMBuffer else { return }
                // A zero-length buffer marks the end of the utterance.
                if pcm.frameLength == 0 {
                    let tail = converter.flush()
                    if !tail.isEmpty { continuation.yield(tail) }
                    continuation.finish()
                    return
                }
                let samples = converter.convert(pcm)
                if !samples.isEmpty { continuation.yield(samples) }
            }
        }
    }
}

/// `AVSpeechSynthesizer` isn't Sendable; it is only touched to start and to stop.
private final class SynthesizerHolder: @unchecked Sendable {
    let synthesizer = AVSpeechSynthesizer()
}

/// Converts whatever the system synthesizer hands out (Int16 or Float32, any rate) to mono
/// Float32 at a fixed rate, continuously across buffers.
private final class BufferConverter: @unchecked Sendable {
    private let outputRate: Double
    private var resampler: StreamingResampler?

    init(outputRate: Double) {
        self.outputRate = outputRate
    }

    func convert(_ buffer: AVAudioPCMBuffer) -> [Float] {
        let format = buffer.format
        let count = Int(buffer.frameLength)
        let mono: [Float]
        if let floats = buffer.floatChannelData {
            mono = Array(UnsafeBufferPointer(start: floats[0], count: count))
        } else if let ints = buffer.int16ChannelData {
            mono = (0..<count).map { Float(ints[0][$0]) / 32768 }
        } else if let ints = buffer.int32ChannelData {
            mono = (0..<count).map { Float(ints[0][$0]) / 2_147_483_648 }
        } else {
            return []
        }
        if resampler == nil { resampler = StreamingResampler(inputRate: format.sampleRate, outputRate: outputRate) }
        return resampler!.process(mono)
    }

    func flush() -> [Float] {
        resampler?.flush() ?? []
    }
}
