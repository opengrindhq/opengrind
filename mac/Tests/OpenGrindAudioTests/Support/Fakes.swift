import Foundation
import Testing
import OpenGrindCore

/// How long a wait may take before the test is failed as hung. It is not a budget: a healthy run never comes near it, on a Mac with
/// every core busy too (docs/mac/testing.md). Wait for the thing itself; never pass a shorter deadline.
let hangLimit: Duration = .seconds(240)
@testable import OpenGrindAudio

/// "Speech" for pipeline tests: a 220 Hz tone at −20 dBFS. The fakes below treat it as voice.
func tone(seconds: Double, amplitude: Float = 0.14, frequency: Double = 220, rate: Double = 16_000) -> [Float] {
    (0..<Int(seconds * rate)).map { Float(sin(2 * .pi * frequency * Double($0) / rate)) * amplitude }
}

func silence(seconds: Double, rate: Double = 16_000) -> [Float] {
    [Float](repeating: 0, count: Int(seconds * rate))
}

/// Behaves like FluidAudio's Silero on the measured boundary cases: a window scores 1.0 once at
/// least ~70 ms of it is voice, 0.1 otherwise.
actor FakeVoice: VoiceProbabilityModel {
    nonisolated let windowSamples = 4096
    /// What a window holding enough tone scores (1.0: a voice; lower: something Silero doubts).
    let score: Float
    init(score: Float = 1.0) { self.score = score }
    func probability(window: [Float], stream: Int) async throws -> Float {
        // The test tone is above 0.02 for ~90% of its samples, so 1000 loud samples ≈ 70 ms of it.
        let loud = window.filter { abs($0) > 0.02 }.count
        return loud >= 1000 ? score : 0.1
    }
}

/// One word per 0.4 s of voice; end of utterance 0.3 s after the voice stops.
actor FakeStreaming: StreamingTranscriber {
    private var voiced = 0
    private var quietAfterVoice = 0
    private(set) var resets = 0
    private(set) var vocabulary: [String] = []

    func setVocabulary(_ terms: [String]) async { vocabulary = terms }

    func append(_ samples: [Float]) async throws -> StreamingTranscript {
        for chunk in stride(from: 0, to: samples.count, by: 160) {
            let slice = samples[chunk..<min(samples.count, chunk + 160)]
            if slice.contains(where: { abs($0) > 0.02 }) {
                voiced += slice.count
                quietAfterVoice = 0
            } else if voiced > 0 {
                quietAfterVoice += slice.count
            }
        }
        let words = voiced / 6_400
        return StreamingTranscript(
            text: Array(repeating: "word", count: words).joined(separator: " "),
            endOfUtterance: voiced > 0 && quietAfterVoice >= 4_800)
    }

    func reset() {
        voiced = 0
        quietAfterVoice = 0
        resets += 1
    }
}

struct FixedTurnEnd: TurnEndModel {
    var value: Double
    func probability(turnAudio: [Float]) async throws -> Double { value }
}

/// "Decodes" by reporting how much audio it was given, so tests can check what it saw.
actor FakeTranscriber: TurnTranscriber {
    private(set) var calls: [Int] = []
    private(set) var vocabulary: [String] = []

    func transcribe(_ samples: [Float]) async throws -> String {
        calls.append(samples.count)
        return "audio \(samples.count)"
    }

    func setVocabulary(_ terms: [String]) async { vocabulary = terms }
}

/// `FakeTranscriber`, but no call finishes until the test opens it, so a test decides when a
/// re-decode comes back. A call whose task is cancelled while it waits gives up.
actor GatedTranscriber: TurnTranscriber {
    private(set) var calls: [Int] = []
    private(set) var cancelled = 0
    private var isOpen = false

    func open() { isOpen = true }

    func transcribe(_ samples: [Float]) async throws -> String {
        calls.append(samples.count)
        do {
            while !isOpen { try await Task.sleep(for: .milliseconds(5)) }
        } catch {
            cancelled += 1
            throw error
        }
        return "audio \(samples.count)"
    }

    func setVocabulary(_ terms: [String]) async {}
}

/// `FakeTranscriber` taking `secondsPerSecond` of real time per second of audio, as a slow
/// machine's decoder does.
actor SlowTranscriber: TurnTranscriber {
    let secondsPerSecond: Double
    private(set) var calls: [Int] = []
    init(secondsPerSecond: Double) { self.secondsPerSecond = secondsPerSecond }

    func transcribe(_ samples: [Float]) async throws -> String {
        calls.append(samples.count)
        try await Task.sleep(for: .seconds(Double(samples.count) / 16_000 * secondsPerSecond))
        return "audio \(samples.count)"
    }

    func setVocabulary(_ terms: [String]) async {}
}

/// A TTS engine that "speaks" a 300 Hz tone, 60 ms per character, in 80 ms pieces like PocketTTS,
/// with 40 ms of leading silence.
struct ToneTTS: TTSEngine {
    var engineID = "tone"
    var voiceID = "a"
    var sampleRate: Double = 24_000
    var pieceDelay: Duration = .milliseconds(5)
    /// Seconds of audio in each piece, and in the first one (an engine that hands its first audio on sooner than the rest).
    var pieceSeconds = 0.08
    var firstPieceSeconds: Double?
    var shortestSentenceWords = 0
    /// Every text it was asked to say, in order.
    var said: Recorder<String>?

    func prepare() async throws {}

    func synthesize(_ text: String) -> AsyncThrowingStream<[Float], Error> {
        said?.append(text)
        let rate = sampleRate
        let delay = pieceDelay
        let piece = Int(pieceSeconds * rate), firstPiece = Int((firstPieceSeconds ?? pieceSeconds) * rate)
        return .producing { continuation in
            let lead = [Float](repeating: 0, count: Int(0.04 * rate))
            let body = tone(seconds: Double(text.count) * 0.06, amplitude: 0.3, frequency: 300, rate: rate)
            let all = lead + body
            var start = 0
            while start < all.count {
                try await Task.sleep(for: delay)
                let end = min(all.count, start + (start == 0 ? firstPiece : piece))
                continuation.yield(Array(all[start..<end]))
                start = end
            }
        }
    }
}

/// `ToneTTS`, except that the sentences in `failing` throw, after `secondsBeforeFailing` of tone:
/// a CoreML error, or PocketTTS running out of KV cache partway through a long sentence.
struct FlakyTTS: TTSEngine {
    struct Failure: Error {}
    var failing: Set<String>
    var secondsBeforeFailing = 0.0
    var engineID = "flaky"
    var voiceID = "a"
    var sampleRate: Double = 24_000

    func prepare() async throws {}

    func synthesize(_ text: String) -> AsyncThrowingStream<[Float], Error> {
        guard failing.contains(text) else { return ToneTTS(engineID: engineID, voiceID: voiceID, sampleRate: sampleRate).synthesize(text) }
        let rate = sampleRate
        let before = secondsBeforeFailing
        return .producing { continuation in
            if before > 0 { continuation.yield(tone(seconds: before, amplitude: 0.3, frequency: 300, rate: rate)) }
            try await Task.sleep(for: .milliseconds(5))
            throw Failure()
        }
    }
}

/// Collects values from any thread.
final class Recorder<Item>: @unchecked Sendable {
    private let lock = NSLock()
    private var stored: [Item] = []
    func append(_ item: Item) { lock.withLock { stored.append(item) } }
    var items: [Item] { lock.withLock { stored } }
    func reset() { lock.withLock { stored = [] } }
}

struct TimedOut: Error {}

/// Polls `condition` until it holds, failing the test as hung after `hangLimit`.
func eventually(
    _ message: @autoclosure () -> String = "condition",
    sourceLocation: SourceLocation = #_sourceLocation, _ condition: () async -> Bool
) async throws {
    let deadline = ContinuousClock.now + hangLimit
    while ContinuousClock.now < deadline {
        if await condition() { return }
        try await Task.sleep(for: .milliseconds(10))
    }
    Issue.record("Timed out waiting for \(message())", sourceLocation: sourceLocation)
    throw TimedOut()
}

/// A clock tests can read; it follows wall time from its creation.
final class TestClock: InterviewClock, @unchecked Sendable {
    private let start = Date()
    var now: TimeInterval { Date().timeIntervalSince(start) }
    func sleep(until deadline: TimeInterval) async throws {
        let wait = deadline - now
        if wait > 0 { try await Task.sleep(for: .milliseconds(Int(wait * 1000))) }
    }
}

/// Collects events from a stream in the background.
actor EventLog<Event: Sendable> {
    private(set) var events: [Event] = []
    private var task: Task<Void, Never>?

    init() {}

    func follow(_ stream: AsyncStream<Event>) {
        task = Task { [weak self] in
            for await event in stream { await self?.append(event) }
        }
    }

    private func append(_ event: Event) { events.append(event) }

    /// Waits until the log has seen `count` events: what a `FileSpeechInput` has sent (`eventsSent`), so nothing is still on its way.
    func catchUp(to count: Int) async {
        _ = await waitFor { $0.count >= count }
    }

    /// Waits until `predicate` holds, or the wait looks hung (`hangLimit`); returns the events either way.
    func waitFor(_ predicate: @Sendable ([Event]) -> Bool) async -> [Event] {
        let deadline = ContinuousClock.now + hangLimit
        while !predicate(events), ContinuousClock.now < deadline {
            try? await Task.sleep(for: .milliseconds(10))
        }
        return events
    }
}

extension SpeechInputEvent {
    /// The event without its payload, for checking order.
    var kind: String {
        switch self {
        case .speechStarted: "started"
        case .partial: "partial"
        case .paused: "paused"
        case .resumed: "resumed"
        case .turnScore: "score"
        case .transcript: "transcript"
        case .level: "level"
        case .problem: "problem"
        case .evidence: "evidence"
        case .roomMeasured: "room"
        }
    }
}
