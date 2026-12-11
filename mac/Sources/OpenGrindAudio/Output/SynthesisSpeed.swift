import Foundation

/// How fast this computer makes each voice's speech, learned from the sentences it has made. The speech stack keeps one across
/// sessions, so a session's first line starts from what the last one learned. `LocalSpeechOutput` sizes the cushion a sentence
/// starts with from it: a voice made while it plays breaks up if the speaker catches up with it.
public final class SynthesisSpeed: @unchecked Sendable {
    /// A piece of a sentence's audio as it came from the engine: when, and how many seconds of speech.
    public struct Arrival: Sendable, Equatable {
        public var at: TimeInterval
        public var seconds: Double

        public init(at: TimeInterval, seconds: Double) {
            self.at = at
            self.seconds = seconds
        }
    }

    public struct Estimate: Sendable, Equatable {
        /// Seconds of speech made per second once a sentence's first audio is out. Nil until a sentence has measured it.
        public var rate: Double?
        /// The longest wait between two pieces of one sentence, in seconds.
        public var longestWait: Double?
        /// Seconds of speech per character of text, silence included: how long a sentence will be before it is made.
        public var secondsPerCharacter: Double
    }

    private struct Measured {
        var rate: Double?
        var longestWait: Double?
        var secondsPerCharacter = HeardText.secondsPerCharacter
    }

    /// How much each new sentence moves the estimates.
    static let weight = 0.3

    private let lock = NSLock()
    private var measured: [String: Measured] = [:]

    public init() {}

    public func estimate(engine: String) -> Estimate {
        lock.withLock {
            let known = measured[engine] ?? Measured()
            return Estimate(rate: known.rate, longestWait: known.longestWait, secondsPerCharacter: known.secondsPerCharacter)
        }
    }

    /// A sentence the engine made, whole: its pieces as they arrived, and its text's length.
    public func record(engine: String, arrivals: [Arrival], characters: Int) {
        let rate = Self.rate(of: arrivals)
        let wait = Self.longestWait(of: arrivals)
        let total = arrivals.reduce(0) { $0 + $1.seconds }
        lock.withLock {
            var known = measured[engine] ?? Measured()
            if let rate { known.rate = known.rate.map { $0 + Self.weight * (rate - $0) } ?? rate }
            if let wait { known.longestWait = known.longestWait.map { $0 + Self.weight * (wait - $0) } ?? wait }
            // A few words say little about the pace.
            if characters >= 20, total > 0 {
                known.secondsPerCharacter += Self.weight * (total / Double(characters) - known.secondsPerCharacter)
            }
            measured[engine] = known
        }
    }

    /// Seconds of speech made per second after the first piece. Nil with fewer than two pieces.
    public static func rate(of arrivals: [Arrival]) -> Double? {
        guard arrivals.count >= 2, let first = arrivals.first, let last = arrivals.last, last.at - first.at > 0.001 else { return nil }
        return arrivals.dropFirst().reduce(0) { $0 + $1.seconds } / (last.at - first.at)
    }

    /// The longest wait between two pieces. Nil with fewer than two pieces.
    public static func longestWait(of arrivals: [Arrival]) -> Double? {
        guard arrivals.count >= 2 else { return nil }
        return zip(arrivals, arrivals.dropFirst()).map { $1.at - $0.at }.max()
    }
}
