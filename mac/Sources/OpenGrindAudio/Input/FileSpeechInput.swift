import Foundation
import Synchronization
import OpenGrindCore

/// The ears fed from files or injected samples instead of a microphone: the same pipeline,
/// models and events as `LocalSpeechInput`. Used by tests, the bench, and the CLI's simulated
/// candidate ("speak" a synthesised answer into the interview with `inject`).
///
/// Audio is fed in 20 ms blocks. Between injections the input is either silent (`.unpaced`:
/// time stands still until more audio arrives) or keeps feeding silence in real time
/// (`.realTime` / `.accelerated`), the way a quiet room would.
public actor FileSpeechInput: SpeechInput {
    public enum Pace: Sendable, Equatable {
        /// As fast as the models go; event times are audio time (`origin` + samples / 16 kHz).
        case unpaced
        /// Wall-clock pace.
        case realTime
        /// `factor` × real time.
        case accelerated(Double)
    }

    public nonisolated let events: AsyncStream<SpeechInputEvent>
    private let continuation: AsyncStream<SpeechInputEvent>.Continuation
    private let pipeline: SpeechPipeline
    private let pace: Pace
    private let clock: (any InterviewClock)?
    private let origin: TimeInterval
    private let blockSamples = 320
    public nonisolated let measuresRoom: Bool

    /// Samples waiting to be fed: `queued[queuedOffset...]`. Consumed by offset, compacted
    /// occasionally, because removing 320 samples from the front of a minute of audio is O(n).
    private var queued: [Float] = []
    private var queuedOffset = 0
    private var queuedCount: Int { queued.count - queuedOffset }
    private var fed = 0
    private var blocksSinceDrain = 0
    private var running = false
    private var feeder: Task<Void, Never>?
    private var wakeFeeder: CheckedContinuation<Void, Never>?
    private var idleWaiters: [CheckedContinuation<Void, Never>] = []

    /// - Parameters:
    ///   - configuration: defaults to inline pause analysis, so results don't depend on how fast
    ///     this machine runs the models.
    ///   - clock: when set, event times come from it (use with `.realTime` and the engine's clock);
    ///     otherwise they are audio time starting at `origin`.
    public init(
        models: SpeechModels, configuration: SpeechInputConfiguration = .fileInput, pace: Pace = .unpaced,
        clock: (any InterviewClock)? = nil, origin: TimeInterval = 0
    ) {
        (events, continuation) = AsyncStream.makeStream(of: SpeechInputEvent.self)
        let continuation = self.continuation
        let sent = sentCount
        pipeline = SpeechPipeline(models: models, configuration: configuration) { event in
            sent.count.withLock { $0 += 1 }
            continuation.yield(event)
        }
        measuresRoom = configuration.roomMeasurement != nil
        self.pace = pace
        self.clock = clock
        self.origin = origin
    }

    deinit {
        feeder?.cancel()
        continuation.finish()
    }

    // MARK: - Feeding

    /// Queues 16 kHz mono samples to be "heard" after whatever is already queued.
    public func inject(samples: [Float]) {
        if queuedOffset > 0 {
            queued.removeFirst(queuedOffset)
            queuedOffset = 0
        }
        queued += samples
        wakeFeeder?.resume()
        wakeFeeder = nil
    }

    /// Queues `seconds` of silence.
    public func injectSilence(seconds: Double) {
        inject(samples: [Float](repeating: 0, count: Int(seconds * 16_000)))
    }

    /// Queues an audio file (any format AVFoundation reads), converted to 16 kHz mono.
    public func inject(file url: URL) throws {
        inject(samples: try AudioFileReader.readMono(url, sampleRate: 16_000))
    }

    /// How many events have been put on `events` so far: a reader that has seen this many has seen everything sent.
    public nonisolated var eventsSent: Int { sentCount.count.withLock { $0 } }
    private nonisolated let sentCount = SentCount()

    private final class SentCount: Sendable {
        let count = Mutex(0)
    }

    /// Seconds of audio fed so far.
    public var elapsedAudio: TimeInterval { Double(fed) / 16_000 }

    /// Returns when everything queued has been fed and processed (including pause analysis).
    public func waitUntilIdle() async {
        if queuedCount > 0 {
            await withCheckedContinuation { idleWaiters.append($0) }
        }
        await pipeline.drain()
    }

    // MARK: - SpeechInput

    public func start() async throws {
        guard !running else { return }
        running = true
        feeder = Task { await self.feedLoop() }
    }

    public func stop() async {
        running = false
        feeder?.cancel()
        feeder = nil
        wakeFeeder?.resume()
        wakeFeeder = nil
        resumeIdleWaiters()
    }

    public func commitTurn() async { pipeline.commitTurn() }
    public func endSpeech() async { pipeline.endSpeech() }
    public func setInterviewerSpeaking(_ speaking: Bool) async { pipeline.setInterviewerSpeaking(speaking) }
    public func setVocabulary(_ terms: [String]) async { pipeline.setVocabulary(terms) }

    private func feedLoop() async {
        let wallStart = Date()
        let startFed = fed
        while running, !Task.isCancelled {
            let block: [Float]
            if queuedCount > 0 {
                let n = min(blockSamples, queuedCount)
                block = Array(queued[queuedOffset..<(queuedOffset + n)])
                queuedOffset += n
            } else if pace == .unpaced {
                resumeIdleWaiters()
                await withCheckedContinuation { wakeFeeder = $0 }
                continue
            } else {
                block = [Float](repeating: 0, count: blockSamples)
            }
            fed += block.count
            let captured = clock?.now ?? origin + Double(fed) / 16_000
            pipeline.ingest(block, capturedBy: captured)
            if queuedCount == 0 { resumeIdleWaiters() }

            let speed: Double? = switch pace {
            case .unpaced: nil
            case .realTime: 1
            case .accelerated(let factor): factor
            }
            if let speed {
                let due = Double(fed - startFed) / 16_000 / speed
                let wait = due - Date().timeIntervalSince(wallStart)
                if wait > 0 { try? await Task.sleep(nanoseconds: UInt64(wait * 1e9)) }
            } else {
                // Keep the pipeline's queue short so memory stays flat on long files.
                blocksSinceDrain += 1
                if blocksSinceDrain == 50 {
                    blocksSinceDrain = 0
                    await pipeline.drain()
                }
            }
        }
    }

    private func resumeIdleWaiters() {
        let waiters = idleWaiters
        idleWaiters = []
        for waiter in waiters { waiter.resume() }
    }
}

extension SpeechInputConfiguration {
    /// File input: pause analysis inline and a fixed re-decode window, so a test's events are
    /// the same on any machine, and no room measurement, so the gate is the same in every test.
    public static var fileInput: SpeechInputConfiguration {
        var configuration = SpeechInputConfiguration()
        configuration.analysis = .inline
        configuration.redecodeBudgetSeconds = nil
        configuration.roomMeasurement = nil
        return configuration
    }
}
