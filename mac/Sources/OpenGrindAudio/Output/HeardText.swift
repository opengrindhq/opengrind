import Foundation

/// What the candidate has heard of a line, estimated from how far playback has got through each
/// text chunk's audio.
///
/// Within a chunk, words are assumed to take time in proportion to their length in letters and
/// digits (plus one for the gap after each word), spread over the chunk's *speech* span (the
/// audio minus leading and trailing silence). A word counts as heard once playback is past its
/// middle: a word cut in half was still understood. Crude, but TTS speaks at an even pace, and
/// the engine only needs to know roughly where the line was cut off.
public enum HeardText {
    public struct Chunk: Sendable, Equatable {
        public var text: String
        /// Offset (samples) of the first and last audible sample in this chunk's audio.
        public var speechStart: Int
        public var speechEnd: Int
        /// Samples of this chunk played so far.
        public var heardSamples: Int
        /// The chunk's audio is complete (synthesis finished).
        public var complete: Bool
        /// Sample rate, for estimating unfinished chunks.
        public var sampleRate: Double
        /// The chunk's audio has a sound in it (`speechStart` means something).
        public var audible: Bool
        /// Synthesis failed: the audio, if any, stops partway through the words.
        public var failed: Bool
        /// The pace the audio plays at (`LocalSpeechOutput.Configuration.speakingRate`), for estimating unfinished chunks.
        public var speed: Double

        public init(text: String, speechStart: Int, speechEnd: Int, heardSamples: Int, complete: Bool, sampleRate: Double,
                    audible: Bool = true, failed: Bool = false, speed: Double = 1) {
            self.text = text
            self.speechStart = speechStart
            self.speechEnd = speechEnd
            self.heardSamples = heardSamples
            self.complete = complete
            self.sampleRate = sampleRate
            self.audible = audible
            self.failed = failed
            self.speed = speed
        }
    }

    /// Typical speaking pace of the TTS voices, used to guess the length of a chunk whose audio is
    /// still being synthesised (~15 characters per second).
    public static let secondsPerCharacter = 0.065

    public static func estimate(_ chunks: [Chunk]) -> String {
        var heard: [String] = []
        for chunk in chunks {
            // Nothing in it to hear (synthesis failed, or rendered silence). Skip it: stopping here
            // hid every sentence that played after it.
            if chunk.complete, !chunk.audible { continue }
            guard chunk.heardSamples > 0 else { break }
            let words = chunk.text.split(whereSeparator: \.isWhitespace).map(String.init)
            let allPlayed = chunk.complete && chunk.heardSamples >= chunk.speechEnd
            if allPlayed, !chunk.failed {
                heard += words
                continue
            }
            heard += heardWords(words, in: chunk)
            // A failed chunk's audio ran out partway through its words; the rest never comes.
            guard allPlayed else { break }
        }
        return heard.joined(separator: " ")
    }

    static func heardWords(_ words: [String], in chunk: Chunk) -> [String] {
        let weights = words.map { Double($0.filter { $0.isLetter || $0.isNumber }.count + 1) }
        let total = weights.reduce(0, +)
        guard total > 0 else { return [] }
        var end = Double(chunk.speechEnd)
        if !chunk.complete || chunk.failed {
            let characters = Double(chunk.text.count)
            end = max(end, Double(chunk.speechStart) + characters * secondsPerCharacter / chunk.speed * chunk.sampleRate)
        }
        let start = Double(chunk.speechStart)
        let span = max(1, end - start)
        var out: [String] = []
        var before = 0.0
        for (word, weight) in zip(words, weights) {
            let middle = start + (before + weight / 2) / total * span
            guard Double(chunk.heardSamples) >= middle else { break }
            out.append(word)
            before += weight
        }
        return out
    }
}

/// Where each line's audio sits on the player's timeline.
///
/// Every buffer is scheduled at an explicit sample time, after whatever is already scheduled and
/// never earlier than `lead` samples past the render position (so it is never in the past). The
/// played position then maps back to (line, chunk, offset) exactly, including any gaps where
/// synthesis fell behind playback.
struct PlaybackTimeline: Sendable {
    struct Segment: Sendable, Equatable {
        var chunk: Int
        var start: Int64
        var count: Int
        /// Offset of this segment within its chunk's audio.
        var offsetInChunk: Int
    }

    private(set) var segments: [Segment] = []
    private(set) var nextFree: Int64

    /// - Parameter after: where the previous line's audio ends; lines never overlap.
    init(after: Int64 = 0) {
        nextFree = after
    }

    /// Reserves `count` samples for `chunk`; returns where they start. A chunk's first samples
    /// start at least `gap` samples after what is already scheduled (a pause between sentences).
    mutating func reserve(_ count: Int, chunk: Int, renderPosition: Int64, lead: Int64, gap: Int64 = 0) -> Int64 {
        let ofChunk = segments.filter { $0.chunk == chunk }
        let after = ofChunk.isEmpty && !segments.isEmpty ? nextFree + gap : nextFree
        let start = max(after, renderPosition + lead)
        let offset = ofChunk.reduce(0) { $0 + $1.count }
        segments.append(Segment(chunk: chunk, start: start, count: count, offsetInChunk: offset))
        nextFree = start + Int64(count)
        return start
    }

    /// Samples of `chunk` played by `position`.
    func heard(chunk: Int, at position: Int64) -> Int {
        segments.filter { $0.chunk == chunk }.reduce(0) { sum, segment in
            sum + Int(max(0, min(Int64(segment.count), position - segment.start)))
        }
    }

    /// Where sample `offset` of `chunk`'s audio sits on the timeline, once it is scheduled.
    func position(of offset: Int, inChunk chunk: Int) -> Int64? {
        segments.first { $0.chunk == chunk && (0..<$0.count).contains(offset - $0.offsetInChunk) }
            .map { $0.start + Int64(offset - $0.offsetInChunk) }
    }

    var firstSample: Int64? { segments.first?.start }
    var endSample: Int64? { segments.last.map { $0.start + Int64($0.count) } }
}
