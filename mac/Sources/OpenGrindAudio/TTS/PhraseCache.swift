@preconcurrency import AVFoundation
import CryptoKit
import Foundation
import OSLog

private let log = Logger(subsystem: "OpenGrind", category: "PhraseCache")

/// Pre-rendered interviewer lines: backchannels, stock lines, dossier hints and clarifications.
///
/// A hit plays with no synthesis at all (~0 ms instead of ~35 ms + the sentence), and stock lines
/// sound identical every time, which is what a person's "Okay." does too (and why a bad take is
/// heard for good). Two tiers: an LRU in memory and CAF files on disk under
/// `voices/cache/<engine>/`, keyed by engine + voice + text so a voice change never plays a
/// stale rendering.
public actor PhraseCache {
    private let directory: URL?
    private let memoryLimit: Int
    private var memory: [String: TTSAudio] = [:]
    private var order: [String] = []
    private var memoryBytes = 0

    /// - Parameters:
    ///   - directory: usually `AudioPaths.standard.phraseCache`; nil keeps the cache in memory only.
    ///   - memoryLimitBytes: 32 MB holds ~6 minutes of 24 kHz audio, far more than a dossier's stock lines.
    public init(directory: URL? = AudioPaths.standard.phraseCache, memoryLimitBytes: Int = 32 << 20) {
        self.directory = directory
        memoryLimit = memoryLimitBytes
    }

    /// The text as it is keyed: trimmed, runs of whitespace collapsed. Case and punctuation stay,
    /// because they change how the line is spoken ("Okay." vs "Okay?").
    public static func normalize(_ text: String) -> String {
        text.split(whereSeparator: \.isWhitespace).joined(separator: " ")
    }

    /// SHA-256 of `engine|voice|normalized text` (`engine|voice|weights|normalized text` when the
    /// engine names its weights), hex.
    public static func key(engineID: String, voiceID: String, weightsID: String = "", text: String) -> String {
        let voice = weightsID.isEmpty ? voiceID : "\(voiceID)|\(weightsID)"
        let material = "\(engineID)|\(voice)|\(normalize(text))"
        return SHA256.hash(data: Data(material.utf8)).map { String(format: "%02x", $0) }.joined()
    }

    public func audio(for text: String, engine: some TTSEngine) -> TTSAudio? {
        let key = Self.key(engineID: engine.engineID, voiceID: engine.voiceID, weightsID: engine.weightsID, text: text)
        if let hit = memory[key] {
            touch(key)
            return hit
        }
        guard let file = fileURL(key: key, engineID: engine.engineID), let audio = Self.read(file) else { return nil }
        remember(audio, key: key)
        return audio
    }

    public func contains(_ text: String, engine: some TTSEngine) -> Bool {
        audio(for: text, engine: engine) != nil
    }

    /// Stores `audio`; `persist` also writes it to disk (stock lines yes, one-off live lines no).
    public func store(_ audio: TTSAudio, for text: String, engine: some TTSEngine, persist: Bool = true) {
        let key = Self.key(engineID: engine.engineID, voiceID: engine.voiceID, weightsID: engine.weightsID, text: text)
        remember(audio, key: key)
        guard persist, let file = fileURL(key: key, engineID: engine.engineID) else { return }
        do {
            try Self.write(audio, to: file)
        } catch {
            log.error("Couldn't write cached phrase: \(error.localizedDescription, privacy: .public)")
        }
    }

    /// Renders every phrase that isn't cached yet. Returns how many were rendered.
    @discardableResult
    public func prepare(_ phrases: [String], with engine: some TTSEngine) async -> Int {
        var rendered = 0
        for phrase in Set(phrases.map(Self.normalize)).sorted() where !phrase.isEmpty {
            if Task.isCancelled { break }
            guard audio(for: phrase, engine: engine) == nil else { continue }
            do {
                let audio = try await engine.render(phrase)
                store(SpeechTrimmer.trim(audio), for: phrase, engine: engine)
                rendered += 1
            } catch {
                log.error("Couldn't pre-render “\(phrase, privacy: .public)”: \(error.localizedDescription, privacy: .public)")
            }
        }
        return rendered
    }

    // MARK: - Memory tier

    private func remember(_ audio: TTSAudio, key: String) {
        if memory[key] == nil { memoryBytes += audio.samples.count * 4 }
        memory[key] = audio
        touch(key)
        while memoryBytes > memoryLimit, let oldest = order.first {
            order.removeFirst()
            if let evicted = memory.removeValue(forKey: oldest) { memoryBytes -= evicted.samples.count * 4 }
        }
    }

    private func touch(_ key: String) {
        order.removeAll { $0 == key }
        order.append(key)
    }

    // MARK: - Disk tier

    private func fileURL(key: String, engineID: String) -> URL? {
        directory?.appendingPathComponent(engineID, isDirectory: true).appendingPathComponent("\(key).caf")
    }

    private static func write(_ audio: TTSAudio, to url: URL) throws {
        try AudioPaths.ensureDirectory(url.deletingLastPathComponent())
        let temporary = url.deletingLastPathComponent().appendingPathComponent(".\(UUID().uuidString).caf")
        try AudioFileReader.write(audio.samples, sampleRate: audio.sampleRate, to: temporary)
        _ = try? FileManager.default.removeItem(at: url)
        try FileManager.default.moveItem(at: temporary, to: url)
    }

    private static func read(_ url: URL) -> TTSAudio? {
        guard FileManager.default.fileExists(atPath: url.path),
            let file = try? AVAudioFile(forReading: url, commonFormat: .pcmFormatFloat32, interleaved: false),
            let buffer = AVAudioPCMBuffer(pcmFormat: file.processingFormat, frameCapacity: AVAudioFrameCount(file.length)),
            (try? file.read(into: buffer)) != nil
        else { return nil }
        return TTSAudio(samples: AudioFileReader.mixToMono(buffer), sampleRate: file.processingFormat.sampleRate)
    }
}

/// Removes leading and trailing near-silence from rendered speech, keeping a little margin.
///
/// TTS output starts and ends with silence (PocketTTS pads short texts with frames after EOS);
/// for a cached "Okay." every millisecond of leading silence is latency the candidate hears.
public enum SpeechTrimmer {
    public static func trim(_ audio: TTSAudio, thresholdDB: Float = -45, marginSeconds: Double = 0.03) -> TTSAudio {
        guard let span = speechSpan(audio.samples, sampleRate: audio.sampleRate, thresholdDB: thresholdDB) else { return audio }
        let margin = Int(marginSeconds * audio.sampleRate)
        let start = max(0, span.lowerBound - margin)
        let end = min(audio.samples.count, span.upperBound + margin)
        return TTSAudio(samples: Array(audio.samples[start..<end]), sampleRate: audio.sampleRate)
    }

    /// First and last sample of 10 ms windows louder than `thresholdDB` (peak), or nil if silent.
    public static func speechSpan(_ samples: [Float], sampleRate: Double, thresholdDB: Float = -45) -> Range<Int>? {
        let window = max(1, Int(sampleRate / 100))
        let threshold = powf(10, thresholdDB / 20)
        var first: Int?
        var last: Int?
        var start = 0
        while start < samples.count {
            let end = min(samples.count, start + window)
            var peak: Float = 0
            for i in start..<end { peak = max(peak, abs(samples[i])) }
            if peak >= threshold {
                if first == nil { first = start }
                last = end
            }
            start = end
        }
        guard let first, let last else { return nil }
        return first..<last
    }
}
