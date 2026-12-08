import Foundation

/// Measurements the CLI's `opengrind bench` prints and docs/mac/modules/audio.md records.
public enum AudioBench {
    // MARK: - TTS

    public struct TTSResult: Sendable {
        public var engineID: String
        public var voiceID: String
        public var text: String
        /// Call to first piece of audio.
        public var firstAudio: TimeInterval
        /// Call to the first piece containing audible sound (above −45 dBFS): what the listener
        /// actually waits for, since engines start with some silence.
        public var firstAudible: TimeInterval
        /// Call to the end of synthesis.
        public var total: TimeInterval
        /// Seconds of audio produced.
        public var audioDuration: TimeInterval
        /// Seconds of audio per second of compute (>1 is faster than real time).
        public var realTimeFactor: Double { total > 0 ? audioDuration / total : 0 }
    }

    /// Times each sentence on `engine` (after one untimed warm-up sentence).
    public static func tts(_ engine: any TTSEngine, sentences: [String]) async throws -> [TTSResult] {
        try await engine.prepare()
        _ = try await engine.render("Warm up.")
        var results: [TTSResult] = []
        for sentence in sentences {
            let start = DispatchTime.now().uptimeNanoseconds
            var firstAudio: TimeInterval?
            var firstAudible: TimeInterval?
            var samples = 0
            for try await piece in engine.synthesize(sentence) {
                let elapsed = seconds(since: start)
                if firstAudio == nil { firstAudio = elapsed }
                if firstAudible == nil, let first = firstAudio, let span = SpeechTrimmer.speechSpan(piece, sampleRate: engine.sampleRate) {
                    // Playback starts with the first piece; the sound starts this far into it.
                    firstAudible = max(elapsed, first + Double(samples + span.lowerBound) / engine.sampleRate)
                }
                samples += piece.count
            }
            let total = seconds(since: start)
            results.append(TTSResult(
                engineID: engine.engineID, voiceID: engine.voiceID, text: sentence,
                firstAudio: firstAudio ?? total, firstAudible: firstAudible ?? total, total: total,
                audioDuration: Double(samples) / engine.sampleRate))
        }
        return results
    }

    // MARK: - Recognition

    public struct RecognitionResult: Sendable {
        public var audioDuration: TimeInterval
        public var streamingText: String?
        /// Processing time of each streaming append (one 160/320 ms chunk's worth of audio).
        public var streamingChunkTimes: [TimeInterval]
        public var batchText: String?
        /// Time to re-decode the whole audio.
        public var batchTime: TimeInterval?
        public var streamingWER: Double?
        public var batchWER: Double?
    }

    /// Runs `audio` (16 kHz mono) through the streaming recogniser in `chunkSeconds` pieces and
    /// through the batch recogniser in one go, and compares both with `reference` if given.
    public static func recognition(
        audio: [Float], reference: String?, streaming: (any StreamingTranscriber)?, batch: (any TurnTranscriber)?,
        chunkSeconds: Double = 0.16
    ) async throws -> RecognitionResult {
        var result = RecognitionResult(audioDuration: Double(audio.count) / 16_000, streamingChunkTimes: [])
        if let streaming {
            await streaming.reset()
            let chunk = Int(chunkSeconds * 16_000)
            var text = ""
            var offset = 0
            while offset < audio.count {
                let piece = Array(audio[offset..<min(audio.count, offset + chunk)])
                let start = DispatchTime.now().uptimeNanoseconds
                text = try await streaming.append(piece).text
                result.streamingChunkTimes.append(seconds(since: start))
                offset += chunk
            }
            result.streamingText = text
            await streaming.reset()
        }
        if let batch {
            _ = try await batch.transcribe(Array(audio.prefix(16_000)))
            let start = DispatchTime.now().uptimeNanoseconds
            result.batchText = try await batch.transcribe(audio)
            result.batchTime = seconds(since: start)
        }
        if let reference {
            result.streamingWER = result.streamingText.map { wordErrorRate(reference: reference, hypothesis: $0) }
            result.batchWER = result.batchText.map { wordErrorRate(reference: reference, hypothesis: $0) }
        }
        return result
    }

    /// `recognition` on an audio file (any format AVFoundation reads), e.g. a recorded answer.
    public static func recognition(
        file: URL, reference: String?, streaming: (any StreamingTranscriber)?, batch: (any TurnTranscriber)?,
        chunkSeconds: Double = 0.16
    ) async throws -> RecognitionResult {
        try await recognition(
            audio: AudioFileReader.readMono(file, sampleRate: 16_000), reference: reference,
            streaming: streaming, batch: batch, chunkSeconds: chunkSeconds)
    }

    // MARK: - Smart Turn

    public struct SmartTurnResult: Sendable {
        public var probability: Double
        public var featureTimes: [TimeInterval]
        public var inferenceTimes: [TimeInterval]
        public var medianTotal: TimeInterval {
            let totals = zip(featureTimes, inferenceTimes).map(+).sorted()
            return totals.isEmpty ? 0 : totals[totals.count / 2]
        }
    }

    public static func smartTurn(_ detector: SmartTurnDetector, audio: [Float], runs: Int = 20) async throws -> SmartTurnResult {
        _ = try await detector.predict(audio)
        var result = SmartTurnResult(probability: 0, featureTimes: [], inferenceTimes: [])
        for _ in 0..<runs {
            let prediction = try await detector.predict(audio)
            result.probability = prediction.probability
            result.featureTimes.append(prediction.featureSeconds)
            result.inferenceTimes.append(prediction.inferenceSeconds)
        }
        return result
    }

    // MARK: - Word error rate

    /// Word-level Levenshtein distance over the reference length, after lower-casing and dropping
    /// punctuation (so "Okay." and "okay" match). Not a full text normaliser: numbers and
    /// spellings ("complement" vs "compliment") still count as errors, which is what we want.
    public static func wordErrorRate(reference: String, hypothesis: String) -> Double {
        let ref = normalizedWords(reference)
        let hyp = normalizedWords(hypothesis)
        guard !ref.isEmpty else { return hyp.isEmpty ? 0 : 1 }
        var previous = Array(0...hyp.count)
        for i in 1...ref.count {
            var row = [i] + Array(repeating: 0, count: hyp.count)
            for j in stride(from: 1, through: hyp.count, by: 1) {
                let substitution = previous[j - 1] + (ref[i - 1] == hyp[j - 1] ? 0 : 1)
                row[j] = min(substitution, previous[j] + 1, row[j - 1] + 1)
            }
            previous = row
        }
        return Double(previous[hyp.count]) / Double(ref.count)
    }

    public static func normalizedWords(_ text: String) -> [String] {
        let kept = text.lowercased().map { (c: Character) -> Character in
            c.isLetter || c.isNumber || c == "'" ? c : " "
        }
        return String(kept).split(separator: " ").map(String.init)
    }

    private static func seconds(since start: UInt64) -> TimeInterval {
        Double(DispatchTime.now().uptimeNanoseconds - start) / 1e9
    }
}
