@preconcurrency import AVFoundation
import Foundation

/// Converts a continuous mono `Float32` stream from one sample rate to another, in pieces.
///
/// It wraps `AVAudioConverter`, which keeps its filter state between calls, so feeding a signal in
/// arbitrary block sizes gives the same output as converting it in one go (up to the converter's
/// latency, which `flush()` drains). Buffers are allocated once and grown only when a larger block
/// arrives, so steady-state conversion does not allocate apart from the returned array.
///
/// Not thread-safe; each stream owns one instance.
public final class StreamingResampler {
    public let inputRate: Double
    public let outputRate: Double
    private let converter: AVAudioConverter?
    private let inputFormat: AVAudioFormat
    private let outputFormat: AVAudioFormat
    private var inputBuffer: AVAudioPCMBuffer
    private var outputBuffer: AVAudioPCMBuffer

    public init(inputRate: Double, outputRate: Double) {
        self.inputRate = inputRate
        self.outputRate = outputRate
        inputFormat = AVAudioFormat(commonFormat: .pcmFormatFloat32, sampleRate: inputRate, channels: 1, interleaved: false)!
        outputFormat = AVAudioFormat(commonFormat: .pcmFormatFloat32, sampleRate: outputRate, channels: 1, interleaved: false)!
        if inputRate == outputRate {
            converter = nil
        } else {
            let converter = AVAudioConverter(from: inputFormat, to: outputFormat)!
            // Mastering quality costs ~5 ms per second of 48 kHz audio (0.5% of a core, measured)
            // and keeps the 8 kHz band edge clean, which matters to the recognisers more than CPU.
            converter.sampleRateConverterQuality = AVAudioQuality.max.rawValue
            converter.sampleRateConverterAlgorithm = AVSampleRateConverterAlgorithm_Mastering
            self.converter = converter
        }
        inputBuffer = AVAudioPCMBuffer(pcmFormat: inputFormat, frameCapacity: 4096)!
        outputBuffer = AVAudioPCMBuffer(pcmFormat: outputFormat, frameCapacity: 4096)!
    }

    /// Converts the next block of the stream.
    public func process(_ samples: UnsafeBufferPointer<Float>) -> [Float] {
        guard let converter else { return Array(samples) }
        guard !samples.isEmpty else { return [] }
        ensureCapacity(input: samples.count)
        inputBuffer.floatChannelData![0].update(from: samples.baseAddress!, count: samples.count)
        inputBuffer.frameLength = AVAudioFrameCount(samples.count)
        return drain(converter: converter, endOfStream: false)
    }

    /// Converts the next block of the stream.
    public func process(_ samples: [Float]) -> [Float] {
        samples.withUnsafeBufferPointer { process($0) }
    }

    /// Ends the stream: returns the samples still held in the converter's filter and resets it.
    public func flush() -> [Float] {
        guard let converter else { return [] }
        inputBuffer.frameLength = 0
        let tail = drain(converter: converter, endOfStream: true)
        converter.reset()
        return tail
    }

    private func drain(converter: AVAudioConverter, endOfStream: Bool) -> [Float] {
        var result: [Float] = []
        var consumed = false
        let input = inputBuffer
        while true {
            outputBuffer.frameLength = 0
            var error: NSError?
            let status = converter.convert(to: outputBuffer, error: &error) { _, outStatus in
                if consumed || input.frameLength == 0 {
                    outStatus.pointee = endOfStream ? .endOfStream : .noDataNow
                    return nil
                }
                consumed = true
                outStatus.pointee = .haveData
                return input
            }
            let produced = Int(outputBuffer.frameLength)
            if produced > 0 {
                result.append(contentsOf: UnsafeBufferPointer(start: outputBuffer.floatChannelData![0], count: produced))
            }
            // `.haveData` means the output buffer filled up and there may be more; anything else
            // means the converter wants more input (or the stream ended).
            if status != .haveData || error != nil { break }
        }
        return result
    }

    private func ensureCapacity(input count: Int) {
        if inputBuffer.frameCapacity < count {
            inputBuffer = AVAudioPCMBuffer(pcmFormat: inputFormat, frameCapacity: AVAudioFrameCount(count))!
        }
        let needed = AVAudioFrameCount((Double(count) * outputRate / inputRate).rounded(.up)) + 64
        if outputBuffer.frameCapacity < needed {
            outputBuffer = AVAudioPCMBuffer(pcmFormat: outputFormat, frameCapacity: needed)!
        }
    }

    /// One-shot conversion of a whole signal, including the converter's tail.
    public static func resample(_ samples: [Float], from inputRate: Double, to outputRate: Double) -> [Float] {
        guard inputRate != outputRate else { return samples }
        let resampler = StreamingResampler(inputRate: inputRate, outputRate: outputRate)
        return resampler.process(samples) + resampler.flush()
    }
}

/// Reading audio files into mono `Float32` at a chosen rate.
public enum AudioFileReader {
    public enum Failure: Error, LocalizedError {
        case unreadable(URL, String)
        public var errorDescription: String? {
            switch self {
            case .unreadable(let url, let reason): "Can't read audio file \(url.lastPathComponent): \(reason)"
            }
        }
    }

    /// Decodes any format AVFoundation can read, mixes to mono by averaging channels, and resamples.
    public static func readMono(_ url: URL, sampleRate: Double = 16_000) throws -> [Float] {
        let file: AVAudioFile
        do {
            file = try AVAudioFile(forReading: url, commonFormat: .pcmFormatFloat32, interleaved: false)
        } catch {
            throw Failure.unreadable(url, error.localizedDescription)
        }
        let format = file.processingFormat
        guard file.length > 0 else { return [] }
        // In chunks until the end: one `read(into:)` of the whole length can stop short. A
        // 141,840-frame float WAV came back as 141,312 frames, its last partial 2048-frame
        // block missing.
        let chunk: AVAudioFrameCount = 1 << 16
        guard let buffer = AVAudioPCMBuffer(pcmFormat: format, frameCapacity: chunk) else {
            throw Failure.unreadable(url, "buffer allocation failed")
        }
        var mono: [Float] = []
        mono.reserveCapacity(Int(file.length))
        while file.framePosition < file.length {
            do {
                try file.read(into: buffer, frameCount: min(chunk, AVAudioFrameCount(file.length - file.framePosition)))
            } catch {
                throw Failure.unreadable(url, error.localizedDescription)
            }
            guard buffer.frameLength > 0 else { break }
            mono += mixToMono(buffer)
        }
        return StreamingResampler.resample(mono, from: format.sampleRate, to: sampleRate)
    }

    static func mixToMono(_ buffer: AVAudioPCMBuffer) -> [Float] {
        let count = Int(buffer.frameLength)
        let channels = Int(buffer.format.channelCount)
        guard let data = buffer.floatChannelData, count > 0 else { return [] }
        if channels == 1 { return Array(UnsafeBufferPointer(start: data[0], count: count)) }
        var mono = [Float](repeating: 0, count: count)
        let scale = 1 / Float(channels)
        for c in 0..<channels {
            let channel = data[c]
            for i in 0..<count { mono[i] += channel[i] * scale }
        }
        return mono
    }

    /// Writes mono `Float32` samples; the container (WAV, CAF, AIFF) follows the file extension.
    ///
    /// Closed before returning, so whatever reads it next (the voice cloner, its fingerprint)
    /// never depends on when the file object goes away.
    public static func write(_ samples: [Float], sampleRate: Double, to url: URL) throws {
        let format = AVAudioFormat(commonFormat: .pcmFormatFloat32, sampleRate: sampleRate, channels: 1, interleaved: false)!
        let file = try AVAudioFile(forWriting: url, settings: format.settings, commonFormat: .pcmFormatFloat32, interleaved: false)
        defer { file.close() }
        guard !samples.isEmpty, let buffer = AVAudioPCMBuffer(pcmFormat: format, frameCapacity: AVAudioFrameCount(samples.count)) else { return }
        buffer.frameLength = AVAudioFrameCount(samples.count)
        samples.withUnsafeBufferPointer { buffer.floatChannelData![0].update(from: $0.baseAddress!, count: samples.count) }
        try file.write(from: buffer)
    }
}
