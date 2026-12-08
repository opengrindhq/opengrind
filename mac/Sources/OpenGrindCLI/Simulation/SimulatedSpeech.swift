import Foundation
import OpenGrindCore
import Synchronization

/// Speaking rates for turning words into time. 150 words a minute is a typical conversational
/// rate for someone explaining an idea; TTS voices speak a little faster.
struct SpeechTiming: Sendable {
    var candidateWordsPerSecond = 2.5
    var interviewerWordsPerSecond = 2.75
    /// The silence between two sentences of one turn: a breath, long enough for the engine's
    /// breath-pause cut-in (≥ 0.3 s) and short of its end-of-turn thresholds.
    var breathSeconds = 0.35
    /// The gap the mouth leaves between two sentences of one interviewer line.
    var sentenceGapSeconds = 0.15

    func candidateDuration(_ text: String) -> TimeInterval {
        max(0.4, Double(Self.words(text)) / candidateWordsPerSecond)
    }

    func interviewerDuration(_ text: String) -> TimeInterval {
        max(0.3, Double(Self.words(text)) / interviewerWordsPerSecond)
    }

    static func words(_ text: String) -> Int {
        text.split(whereSeparator: { $0.isWhitespace }).count
    }

    /// Sentences as a speaker would pause between them: split after `.`, `?`, `!` followed by
    /// a space. Crude (no abbreviations), which is fine for timing.
    static func sentences(_ text: String) -> [String] {
        var out: [String] = []
        var current = ""
        let characters = Array(text)
        for (i, c) in characters.enumerated() {
            current.append(c)
            let next = i + 1 < characters.count ? characters[i + 1] : " "
            if ".?!".contains(c), next.isWhitespace {
                let trimmed = current.trimmingCharacters(in: .whitespacesAndNewlines)
                if !trimmed.isEmpty { out.append(trimmed) }
                current = ""
            }
        }
        let rest = current.trimmingCharacters(in: .whitespacesAndNewlines)
        if !rest.isEmpty { out.append(rest) }
        return out
    }
}

/// The ears in a simulation without audio: the driver says what the candidate says and when,
/// and this emits the events real ears would (speech started, partials, pauses with a turn
/// score, the re-decoded transcript). The engine's turn-taking then runs for real: end-of-turn
/// thresholds, speculative starts, breath-pause cut-ins.
///
/// What it does not simulate: recognition errors, Smart Turn's real scores (a finished
/// sentence scores high, a mid-turn breath low), echo, and backchannels.
actor SimulatedEars: SpeechInput {
    nonisolated let events: AsyncStream<SpeechInputEvent>
    private let continuation: AsyncStream<SpeechInputEvent>.Continuation
    /// How many times the engine has committed a turn (end of turn, or a cut-in that closed it).
    private(set) var commits = 0
    private(set) var interviewerSpeaking = false

    init() {
        (events, continuation) = AsyncStream.makeStream(of: SpeechInputEvent.self)
    }

    func emit(_ event: SpeechInputEvent) {
        continuation.yield(event)
    }

    func start() async throws {}
    func stop() async { continuation.finish() }
    func commitTurn() async { commits += 1 }
    func setInterviewerSpeaking(_ speaking: Bool) async { interviewerSpeaking = speaking }
    func setVocabulary(_ terms: [String]) async {}
}

/// The mouth in a simulation without audio: each sentence "plays" for as long as it would take
/// to say (`SpeechTiming`), on the interview clock, so virtual time passes while the
/// interviewer talks and `stop` reports a believable heard prefix.
actor SimulatedMouth: SpeechOutput {
    nonisolated let events: AsyncStream<PlaybackEvent>
    private let continuation: AsyncStream<PlaybackEvent>.Continuation
    private let clock: any InterviewClock
    private let timing: SpeechTiming

    private struct Playing {
        let id: UUID
        var task: Task<Void, Never>?
        /// Chunks fully played.
        var heard: [String] = []
        /// The chunk playing now and when it started.
        var current: (text: String, start: TimeInterval, duration: TimeInterval)?
    }

    private var queue: [(id: UUID, chunks: AsyncStream<String>)] = []
    private var playing: Playing?

    init(clock: any InterviewClock, timing: SpeechTiming) {
        self.clock = clock
        self.timing = timing
        (events, continuation) = AsyncStream.makeStream(of: PlaybackEvent.self)
    }

    func prepare(phrases: [String]) async {}

    func speak(id: UUID, chunks: AsyncStream<String>) async {
        queue.append((id, chunks))
        startNext()
    }

    func stop(id: UUID?) async {
        if let id, id != playing?.id {
            if let index = queue.firstIndex(where: { $0.id == id }) {
                queue.remove(at: index)
                continuation.yield(.finished(id: id, heardText: "", completed: false, at: clock.now))
            }
            return
        }
        if id == nil {
            for line in queue { continuation.yield(.finished(id: line.id, heardText: "", completed: false, at: clock.now)) }
            queue = []
        }
        guard let line = playing else { return }
        line.task?.cancel()
        playing = nil
        continuation.yield(.finished(id: line.id, heardText: heardText(line, at: clock.now), completed: false, at: clock.now))
        startNext()
    }

    private func startNext() {
        guard playing == nil, !queue.isEmpty else { return }
        let next = queue.removeFirst()
        playing = Playing(id: next.id)
        playing?.task = Task { await self.play(next.id, next.chunks) }
    }

    private func play(_ id: UUID, _ chunks: AsyncStream<String>) async {
        var cursor = clock.now
        var started = false
        for await chunk in chunks {
            let text = chunk.trimmingCharacters(in: .whitespacesAndNewlines)
            guard !text.isEmpty, playing?.id == id, !Task.isCancelled else { continue }
            let start = max(cursor, clock.now)
            let duration = timing.interviewerDuration(text)
            playing?.current = (text, start, duration)
            if !started {
                started = true
                continuation.yield(.started(id: id, at: start))
            }
            do {
                try await clock.sleep(until: start + duration)
            } catch {
                return
            }
            guard playing?.id == id, !Task.isCancelled else { return }
            playing?.heard.append(text)
            playing?.current = nil
            continuation.yield(.progress(id: id, heardText: playing?.heard.joined(separator: " ") ?? text, at: clock.now))
            cursor = start + duration + timing.sentenceGapSeconds
        }
        guard let line = playing, line.id == id, !Task.isCancelled else { return }
        playing = nil
        continuation.yield(.finished(id: id, heardText: line.heard.joined(separator: " "), completed: true, at: clock.now))
        startNext()
    }

    /// Whole chunks played, plus the words of the current chunk whose time has passed.
    private func heardText(_ line: Playing, at now: TimeInterval) -> String {
        var parts = line.heard
        if let current = line.current, current.duration > 0 {
            let words = current.text.split(separator: " ")
            let fraction = min(1, max(0, (now - current.start) / current.duration))
            let count = Int((fraction * Double(words.count)).rounded(.down))
            if count > 0 { parts.append(words.prefix(count).joined(separator: " ")) }
        }
        return parts.joined(separator: " ")
    }
}
