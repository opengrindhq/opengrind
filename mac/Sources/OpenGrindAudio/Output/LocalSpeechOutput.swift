import Foundation
import OpenGrindCore
import OSLog

private let log = Logger(subsystem: "OpenGrind", category: "SpeechOutput")

/// The interviewer's mouth: sentence chunks in, audio out through `AudioIO`'s player, with
/// `PlaybackEvent`s that say when the line was heard and how much of it.
///
/// - Each chunk is played from the phrase cache if it's there, otherwise synthesised with the
///   engine and scheduled piece by piece as audio arrives (~35 ms to the first PocketTTS frame).
/// - Lines play one after another; `speak` returns as soon as the line is queued.
/// - Audio is stretched to the pace and scheduled only `aheadSeconds` ahead of the speaker, so a new pace
///   (`setPace`) is heard within that, mid-sentence, as in a video player. Only the monitor, at high priority, stretches
///   and schedules once a line has begun: on a busy Windows PC a late tick or a producer holding the voice up ran the
///   speaker dry, and the Windows twin's fix keeps both apps alike.
/// - A sentence's first audio waits until its cushion is enough: what is already scheduled ahead of it and the sound already made
///   must outlast the longest wait between its pieces, plus what the speaker would gain on the engine over the rest of it at the
///   pace (`SynthesisSpeed`). A fast computer starts at once. A slow one starts a line a little later rather than break up inside
///   it, and one that makes speech more slowly than the pace plays each sentence once it is all made: pauses between sentences,
///   never breaks inside one.
/// - Every buffer is scheduled at an explicit sample time (`PlaybackTimeline`), so the player's
///   position says exactly which chunk and which part of it is coming out of the speaker. A 20 ms
///   monitor turns that into `started` (first audible sample), `progress` (heard text, word by
///   word) and `finished`.
/// - `stop` reports what was heard first (the engine is waiting on it to answer a barge-in), then
///   fades the player out over 50 ms.
/// - A sentence the engine fails to synthesise is spoken again, whole, by the fallback voice. A
///   line ends `completed` only if every sentence made a sound; otherwise its heard text is what
///   actually played.
public actor LocalSpeechOutput: SpeechOutput {
    public struct Configuration: Sendable {
        public var fadeSeconds = 0.05
        /// How often playback position is checked.
        public var tickSeconds = 0.02
        /// Scheduling margin past the render position. Two render quanta at 48 kHz is ~21 ms.
        public var leadSeconds = 0.03
        /// How far ahead of the render position audio is stretched and scheduled: how soon a new pace is heard. The rest
        /// waits as the engine made it. Ten ticks: a late tick never runs the player dry.
        public var aheadSeconds = 0.3
        /// Keep live-synthesised sentences in the memory cache (the talker repeats itself).
        public var cacheLiveSentences = true
        /// Silence kept before the first sound of a line. Engines pad the start (Kokoro by
        /// ~400 ms, measured); at the start of a line all of that is latency.
        public var lineLeadIn = 0.03
        /// Silence kept before the first sound of each later sentence: a natural gap, not a stall.
        public var sentenceLeadIn = 0.15
        /// The pace speech starts at, as a multiple of the engine's own: 0.85 is slower (`setPace` changes it mid-sentence). The pitch
        /// stays (`TimeStretcher`, on every engine's audio and on cached phrases alike), and heard
        /// text, the level meter and barge-in follow the stretched audio, since that is what is
        /// scheduled.
        public var speakingRate = 1.0
        /// Extra silence before each later sentence of a line, on top of `sentenceLeadIn`: a gap on
        /// the timeline, so a pause in a lesson is a real pause.
        public var sentencePause = 0.0
        /// A line whose audio is waiting while the player's position hasn't moved for this long is
        /// ended: the engine isn't rendering (a device change it couldn't come back from), and
        /// without this every line, and the interview with it, waited forever.
        public var stallSeconds = 1.0
        /// The longest wait between a sentence's pieces, before any sentence has measured it: a generous guess, so a session's first
        /// line on a slow computer doesn't break before its own pieces say how fast they come.
        public var firstWaitGuess = 0.15
        /// Whether a sentence waits for its cushion. Off only to measure what the cushion saves.
        public var cushioned = true
        public init() {}
    }

    public nonisolated let events: AsyncStream<PlaybackEvent>
    private let continuation: AsyncStream<PlaybackEvent>.Continuation
    private let audio: AudioIO
    private let engine: any TTSEngine
    /// Speaks a sentence the engine failed on. Nil: that sentence goes unspoken.
    private let fallback: (any TTSEngine)?
    private let cache: PhraseCache
    private let clock: any InterviewClock
    private let config: Configuration
    /// How fast the engine makes speech on this computer: the stack's, kept across sessions.
    private let speed: SynthesisSpeed
    /// The pace audio is stretched to as it is scheduled: the configuration's, until `setPace`.
    private var pace: (rate: Double, pause: Double)

    private struct ChunkState {
        var text: String
        /// Silence received before the chunk's first sound, held back until we know how much to
        /// keep; nil once the sound has started.
        var leading: [Float]? = []
        var samples = 0
        var speechStart: Int?
        var speechEnd = 0
        /// Every sample of the sentence is scheduled: synthesis finished and nothing waits.
        var complete = false
        /// Synthesis finished, the fallback's too if it spoke.
        var synthesized = false
        /// Synthesis failed, the fallback's too: what played, if anything, isn't the whole sentence.
        var failed = false
        /// The engine's audio at `sourceRate`; what is before `taken` is stretched and scheduled, the rest waits.
        var waiting: [Float] = []
        var taken = 0
        var hasWaiting: Bool { taken < waiting.count }
        var sourceRate: Double?
        /// Nil while the sentence plays at the engine's own pace; made, changeable, the first time it doesn't.
        var stretcher: TimeStretcher?
        var resampler: StreamingResampler?
        /// The engine's pieces as they arrived (its own voice only, not the fallback's or the cache's): how fast it makes them now.
        var arrivals: [SynthesisSpeed.Arrival] = []
        /// When the first audio came, and whether the cushion has let the sentence start.
        var firstAudioAt: TimeInterval?
        var opened = false
        /// Where the sound starts in `waiting`, once there is one.
        var onset: Int?
    }

    private struct Line {
        let id: UUID
        let epoch: Int
        let openedAt: TimeInterval
        var timeline: PlaybackTimeline
        var chunks: [ChunkState] = []
        var textDone = false
        var started = false
        var lastProgress = ""
        var producer: Task<Void, Never>?
        /// What went wrong for the speaker: silences inside a sentence where the voice ran dry, and sentences that started later
        /// than their pause; and how long the line's first sound waited for its cushion. Logged when the line ends.
        var breaks: [Double] = []
        var lateStarts: [Double] = []
        var held: Double = 0
    }

    private enum Synthesis {
        case spoke([Float])
        case spokeByFallback
        case cancelled
        case failed(Error)
    }

    private var pending: [(id: UUID, chunks: AsyncStream<String>)] = []
    private var current: Line?
    private var monitor: Task<Void, Never>?
    private var stopping = false
    private var lastEnd: (epoch: Int, sample: Int64) = (-1, 0)
    /// The player's render position as last seen, and when it last moved.
    private var render: (position: Int64?, movedAt: TimeInterval) = (nil, 0)
    private var reportedFailures: Set<String> = []

    /// - Parameters:
    ///   - fallback: the voice for a sentence `engine` fails on. The system voice by default: it needs no download and doesn't throw.
    ///   - speed: how fast this computer makes speech, kept by the caller across sessions; a fresh one learns from nothing.
    public init(audio: AudioIO, engine: any TTSEngine, cache: PhraseCache, clock: any InterviewClock, configuration: Configuration = .init(),
                fallback: (any TTSEngine)? = SystemTTSEngine(), speed: SynthesisSpeed = SynthesisSpeed()) {
        self.audio = audio
        self.engine = engine
        self.fallback = fallback.flatMap { $0.engineID == engine.engineID ? nil : $0 }
        self.cache = cache
        self.clock = clock
        config = configuration
        self.speed = speed
        pace = (configuration.speakingRate, configuration.sentencePause)
        (events, continuation) = AsyncStream.makeStream(of: PlaybackEvent.self)
    }

    deinit {
        continuation.finish()
    }

    // MARK: - SpeechOutput

    public func prepare(phrases: [String]) async {
        do {
            try await engine.prepare()
        } catch {
            log.error("TTS engine failed to prepare: \(error.localizedDescription, privacy: .public)")
            return
        }
        await cache.prepare(phrases, with: engine)
    }

    public func speak(id: UUID, chunks: AsyncStream<String>) async {
        pending.append((id, chunks))
        startNextLine()
    }

    /// The pace from the audio not yet scheduled on: heard within `aheadSeconds`, mid-sentence. What is already scheduled
    /// plays as it is. The pause is the next one between sentences.
    public func setPace(rate: Double, sentencePause: TimeInterval) async {
        guard rate > 0 else { return }
        pace = (rate, max(0, sentencePause))
    }

    /// Stops the current line (`id` nil or the current line's id) and, for `nil`, discards queued
    /// lines too: after a barge-in nothing the interviewer had lined up should still play. A
    /// queued line's id removes just that line.
    public func stop(id: UUID?) async {
        if let id, id != current?.id {
            if let index = pending.firstIndex(where: { $0.id == id }) {
                pending.remove(at: index)
                continuation.yield(.finished(id: id, heardText: "", completed: false, at: clock.now))
            }
            return
        }
        if id == nil {
            for line in pending { continuation.yield(.finished(id: line.id, heardText: "", completed: false, at: clock.now)) }
            pending = []
        }
        guard let line = current else { return }
        line.producer?.cancel()
        current = nil
        // Half the fade is roughly audible; count the words that land in it.
        let position = playedPosition() + Int64(config.fadeSeconds / 2 * rate)
        continuation.yield(.finished(id: line.id, heardText: heardText(line, at: position), completed: false, at: clock.now))
        logBreaks(line)
        stopping = true
        let epoch = await audio.stopPlayback(fade: config.fadeSeconds)
        lastEnd = (epoch, 0)
        stopping = false
        startNextLine()
    }

    // MARK: - Lines

    private var rate: Double { audio.playbackFormat.sampleRate }

    private func startNextLine() {
        guard current == nil, !stopping, !pending.isEmpty else { return }
        let next = pending.removeFirst()
        let epoch = audio.playbackEpoch
        let after = lastEnd.epoch == epoch ? lastEnd.sample : 0
        current = Line(id: next.id, epoch: epoch, openedAt: clock.now, timeline: PlaybackTimeline(after: after))
        current?.producer = Task { await self.produce(next.id, next.chunks) }
        if monitor == nil {
            monitor = Task(priority: .high) { await self.monitorLoop() }
        }
    }

    private func produce(_ id: UUID, _ chunks: AsyncStream<String>) async {
        // A short sentence the engine would say badly waits for the next one and is said with
        // it (`TTSEngine.shortestSentenceWords`). One already in the phrase cache plays alone:
        // its audio is ready, and waiting would only make the line start later.
        var held: String?
        for await text in chunks {
            guard !Task.isCancelled, current?.id == id else { return }
            let clean = PhraseCache.normalize(text)
            guard !clean.isEmpty else { continue }
            let joined = held.map { "\($0) \(clean)" } ?? clean
            held = nil
            if Self.wordCount(joined) < engine.shortestSentenceWords, !(await cache.contains(joined, engine: engine)) {
                held = joined
                continue
            }
            await speakChunk(joined, line: id)
        }
        guard !Task.isCancelled, current?.id == id else { return }
        if let held { await speakChunk(held, line: id) }
        guard current?.id == id else { return }
        current?.textDone = true
    }

    private static func wordCount(_ text: String) -> Int {
        text.split(whereSeparator: \.isWhitespace).count
    }

    private func speakChunk(_ text: String, line id: UUID) async {
        guard let index = appendChunk(text, line: id) else { return }
        if let cached = await cache.audio(for: text, engine: engine) {
            schedule(cached.samples, rate: cached.sampleRate, chunk: index, line: id)
            finishChunk(index, line: id)
            return
        }
        var outcome = await synthesize(text, with: engine, chunk: index, line: id)
        if case .failed(let error) = outcome {
            log.error("Synthesis failed for a sentence: \(error.localizedDescription, privacy: .public)")
            if let fallback, current?.id == id {
                // The whole sentence again: if the engine failed partway, a few repeated words
                // are better than a sentence that stops, or one the transcript says was said.
                drain(chunk: index)
                current!.chunks[index].opened = true
                current!.chunks[index].sourceRate = nil
                current!.chunks[index].stretcher = nil
                current!.chunks[index].resampler = nil
                report("The interviewer's voice failed on a sentence, so the system voice said it.")
                outcome = await synthesize(text, with: fallback, chunk: index, line: id)
                if case .spoke = outcome { outcome = .spokeByFallback }
            }
        }
        switch outcome {
        case .cancelled:
            return
        case .failed(let error):
            guard current?.id == id else { return }
            log.error("No voice could say the sentence: \(error.localizedDescription, privacy: .public)")
            report("The interviewer's voice failed, and a sentence couldn't be spoken.")
            current!.chunks[index].failed = true
            finishChunk(index, line: id)
        case .spokeByFallback:
            finishChunk(index, line: id)
        case .spoke(let samples):
            finishChunk(index, line: id)
            learnSpeed(chunk: index, text: text, line: id)
            if config.cacheLiveSentences, !samples.isEmpty, current?.id == id {
                await cache.store(TTSAudio(samples: samples, sampleRate: engine.sampleRate), for: text, engine: engine, persist: false)
            }
        }
    }

    /// Schedules `tts`'s audio for the sentence as it arrives.
    private func synthesize(_ text: String, with tts: any TTSEngine, chunk index: Int, line id: UUID) async -> Synthesis {
        var collected: [Float] = []
        do {
            for try await piece in tts.synthesize(text) {
                guard !Task.isCancelled, current?.id == id else { return .cancelled }
                if tts.engineID == engine.engineID, !piece.isEmpty {
                    current!.chunks[index].arrivals.append(.init(at: clock.now, seconds: Double(piece.count) / tts.sampleRate))
                }
                schedule(piece, rate: tts.sampleRate, chunk: index, line: id)
                if config.cacheLiveSentences { collected += piece }
            }
        } catch is CancellationError {
            return .cancelled
        } catch {
            guard !Task.isCancelled, current?.id == id else { return .cancelled }
            return .failed(error)
        }
        guard current?.id == id else { return .cancelled }
        return .spoke(collected)
    }

    /// Folds a sentence the engine made into what this computer's speed is known to be, and says once when the voice is made more
    /// slowly than it plays: the pauses between sentences then are the voice catching up.
    private func learnSpeed(chunk index: Int, text: String, line id: UUID) {
        guard current?.id == id else { return }
        speed.record(engine: engine.engineID, arrivals: current!.chunks[index].arrivals, characters: text.count)
        if let made = speed.estimate(engine: engine.engineID).rate, made < pace.rate * 0.95 {
            report(Self.tooSlow)
        }
    }

    static let tooSlow = "This computer makes the voice more slowly than it plays at this speed, so it pauses between sentences. "
        + "A slower speed plays without the pauses."

    /// Once per kind of failure. Goes out as one of `AudioIO`'s problems, which the ears forward
    /// to the engine as a notice.
    private func report(_ message: String) {
        guard reportedFailures.insert(message).inserted else { return }
        audio.reportProblem(message)
    }

    private func appendChunk(_ text: String, line id: UUID) -> Int? {
        guard current?.id == id else { return nil }
        current!.chunks.append(ChunkState(text: text))
        return current!.chunks.count - 1
    }

    /// Takes `tts`'s audio for the sentence: it waits, and the monitor's `feed` schedules it as the speaker nears it. A
    /// line's first audio is scheduled at once, so the line starts without waiting for a tick.
    private func schedule(_ samples: [Float], rate sourceRate: Double, chunk index: Int, line id: UUID) {
        guard current?.id == id, !samples.isEmpty else { return }
        if current!.chunks[index].firstAudioAt == nil { current!.chunks[index].firstAudioAt = clock.now }
        current!.chunks[index].sourceRate = sourceRate
        current!.chunks[index].waiting += samples
        if current!.timeline.endSample == nil { feed() }
    }

    /// Stretches and schedules waiting audio, sentence after sentence, until it reaches `aheadSeconds` past the render
    /// position; a sentence with nothing waiting and its synthesis done is closed. Runs on every tick, and for a line's first audio.
    private func feed() {
        guard current != nil else { return }
        let horizon = (audio.playbackSampleTime ?? 0) + Int64(config.aheadSeconds * rate)
        while let index = current!.chunks.firstIndex(where: { !$0.complete }) {
            if !current!.chunks[index].opened {
                guard !config.cushioned || mayStart(chunk: index) else { return }
                current!.chunks[index].opened = true
                if index == 0, let first = current!.chunks[index].firstAudioAt { current!.held = clock.now - first }
            }
            while current!.chunks[index].hasWaiting, current!.timeline.nextFree < horizon {
                // 20 ms of the engine's audio at a time: the pace is read for each piece.
                let chunk = current!.chunks[index]
                let end = min(chunk.waiting.count, chunk.taken + max(1, Int((chunk.sourceRate ?? rate) * 0.02)))
                current!.chunks[index].taken = end
                convert(Array(chunk.waiting[chunk.taken..<end]), chunk: index)
            }
            guard !current!.chunks[index].hasWaiting, current!.chunks[index].synthesized else { return }
            current!.chunks[index].waiting = []
            current!.chunks[index].taken = 0
            flushConversion(chunk: index)
            current!.chunks[index].complete = true
        }
    }

    /// Whether a sentence's first audio may be scheduled: once it is all made, or once its cushion (what is scheduled ahead of it,
    /// its lead-in and pause, and the sound already made, at the pace) covers the longest wait between pieces plus what the speaker
    /// would gain on the engine over the rest of the sentence. A tick's lateness and the scheduling lead are added on top.
    private func mayStart(chunk index: Int) -> Bool {
        let chunk = current!.chunks[index]
        if chunk.synthesized { return true }
        guard let sourceRate = chunk.sourceRate, !chunk.waiting.isEmpty else { return false }
        if chunk.onset == nil { current!.chunks[index].onset = SpeechTrimmer.speechSpan(chunk.waiting, sampleRate: sourceRate)?.lowerBound }
        // Still silence: nothing to play yet, and how much of it is kept is decided when the sound starts.
        guard let onset = current!.chunks[index].onset else { return false }
        let estimate = cushionEstimate(chunk)
        let timeline = current!.timeline
        var cushion = Double(max(0, timeline.nextFree - (audio.playbackSampleTime ?? 0))) / rate
        cushion += index == 0 ? config.lineLeadIn : config.sentenceLeadIn
        if index > 0, timeline.endSample != nil { cushion += pace.pause }
        cushion += Double(chunk.waiting.count - onset) / sourceRate / pace.rate
        let made = Double(chunk.waiting.count) / sourceRate
        let left = max(0, Double(chunk.text.count) * estimate.secondsPerCharacter * 1.1 - made)
        let falling = estimate.rate.map { max(0, left * (1 / $0 - 1 / pace.rate)) } ?? 0
        let needed = (estimate.longestWait ?? config.firstWaitGuess) + config.leadSeconds + 2 * config.tickSeconds + falling
        return cushion >= needed
    }

    /// What this computer's speed is known to be, made more careful by what the sentence's own pieces say: a computer that is busy
    /// now makes speech more slowly than it did.
    private func cushionEstimate(_ chunk: ChunkState) -> SynthesisSpeed.Estimate {
        var estimate = speed.estimate(engine: engine.engineID)
        if let live = SynthesisSpeed.rate(of: chunk.arrivals) { estimate.rate = min(estimate.rate ?? live, live) }
        if let wait = SynthesisSpeed.longestWait(of: chunk.arrivals) { estimate.longestWait = max(estimate.longestWait ?? wait, wait) }
        return estimate
    }

    /// Schedules all of a sentence's waiting audio now, at the pace now: before another voice says it again.
    private func drain(chunk index: Int) {
        let chunk = current!.chunks[index]
        convert(Array(chunk.waiting[chunk.taken...]), chunk: index)
        current!.chunks[index].waiting = []
        current!.chunks[index].taken = 0
        flushConversion(chunk: index)
    }

    /// Stretches a piece of the engine's audio to the pace and schedules it.
    private func convert(_ samples: [Float], chunk index: Int) {
        guard !samples.isEmpty, let sourceRate = current!.chunks[index].sourceRate else { return }
        var audioSamples = samples
        // Stretched at the engine's rate (fewer samples to search), then resampled for the player. A sentence at the engine's
        // own pace passes through until the pace changes; from then its stretcher follows every change.
        if let stretcher = current!.chunks[index].stretcher {
            stretcher.setSpeed(pace.rate)
        } else if pace.rate != 1 {
            current!.chunks[index].stretcher = TimeStretcher(speed: pace.rate, sampleRate: sourceRate, changeable: true)
        }
        if let stretcher = current!.chunks[index].stretcher {
            audioSamples = stretcher.process(audioSamples)
        }
        if sourceRate != rate {
            if current!.chunks[index].resampler == nil {
                current!.chunks[index].resampler = StreamingResampler(inputRate: sourceRate, outputRate: rate)
            }
            audioSamples = current!.chunks[index].resampler!.process(audioSamples)
        }
        scheduleConverted(audioSamples, chunk: index)
    }

    /// Schedules what the chunk's stretcher and resampler still hold, in that order.
    private func flushConversion(chunk index: Int) {
        var tail = current!.chunks[index].stretcher?.flush() ?? []
        if let resampler = current!.chunks[index].resampler { tail = resampler.process(tail) + resampler.flush() }
        scheduleConverted(tail, chunk: index)
    }

    private func scheduleConverted(_ incoming: [Float], chunk index: Int) {
        guard !incoming.isEmpty, current != nil else { return }
        var samples = incoming
        if let leading = current!.chunks[index].leading {
            let keep = Int((index == 0 ? config.lineLeadIn : config.sentenceLeadIn) * rate)
            let combined = leading + samples
            guard let onset = SpeechTrimmer.speechSpan(combined, sampleRate: rate)?.lowerBound else {
                // Still silent: hold at most what we'd keep.
                current!.chunks[index].leading = Array(combined.suffix(keep))
                return
            }
            current!.chunks[index].leading = nil
            samples = Array(combined[max(0, onset - keep)...])
        }
        let offset = current!.chunks[index].samples
        if let span = SpeechTrimmer.speechSpan(samples, sampleRate: rate) {
            if current!.chunks[index].speechStart == nil { current!.chunks[index].speechStart = offset + span.lowerBound }
            current!.chunks[index].speechEnd = offset + span.upperBound
        }
        current!.chunks[index].samples += samples.count
        let gap = index == 0 ? 0 : Int64(pace.pause * rate)
        // Where it goes if the voice kept up: right after what is scheduled, or after the pause for a sentence's first audio.
        let planned: Int64? = current!.timeline.endSample == nil ? nil : current!.timeline.nextFree + (offset == 0 ? gap : 0)
        let start = current!.timeline.reserve(
            samples.count, chunk: index, renderPosition: audio.playbackSampleTime ?? 0, lead: Int64(config.leadSeconds * rate), gap: gap)
        if let planned, start > planned {
            let late = Double(start - planned) / rate
            if offset == 0 { current!.lateStarts.append(late) } else { current!.breaks.append(late) }
        }
        audio.schedule(samples, at: start)
    }

    private func finishChunk(_ index: Int, line id: UUID) {
        guard current?.id == id else { return }
        current!.chunks[index].synthesized = true
    }

    // MARK: - Monitoring

    private func monitorLoop() async {
        while !Task.isCancelled {
            tick()
            if current == nil, pending.isEmpty, !stopping { break }
            try? await Task.sleep(nanoseconds: UInt64(config.tickSeconds * 1e9))
        }
        monitor = nil
        // A line may have arrived between the last tick and clearing `monitor`.
        if current != nil || !pending.isEmpty { monitor = Task(priority: .high) { await self.monitorLoop() } }
    }

    private func playedPosition() -> Int64 {
        (audio.playbackSampleTime ?? 0) - audio.playbackLatencySamples
    }

    private func tick() {
        feed()
        guard var line = current else { return }
        let rendered = audio.playbackSampleTime
        if rendered != render.position { render = (rendered, clock.now) }
        let position = (rendered ?? 0) - audio.playbackLatencySamples

        if audio.playbackEpoch != line.epoch {
            // The device changed under us and the player restarted; what was scheduled is gone.
            line.producer?.cancel()
            current = nil
            continuation.yield(.finished(id: line.id, heardText: line.lastProgress, completed: false, at: clock.now))
            logBreaks(line)
            lastEnd = (audio.playbackEpoch, 0)
            startNextLine()
            return
        }

        if !line.started, let audible = Self.audibleStart(of: line) {
            if position >= audible {
                line.started = true
                continuation.yield(.started(id: line.id, at: clock.now - Double(position - audible) / rate))
            }
        }
        if line.started {
            let heard = heardText(line, at: position)
            if heard != line.lastProgress {
                line.lastProgress = heard
                continuation.yield(.progress(id: line.id, heardText: heard, at: clock.now))
            }
        }
        // Every sentence made; scheduled too, but for what waits on a player that isn't moving.
        let synthesised = line.textDone && line.chunks.allSatisfy(\.synthesized)
        let scheduled = synthesised && line.chunks.allSatisfy(\.complete)
        // Audio is waiting but the player hasn't moved: the engine isn't rendering. The line is on
        // screen, so it counts as delivered; reported unheard, it would drop out of the transcript
        // and the talker's history, and so would every line after it.
        let stalled = line.timeline.endSample != nil && clock.now - max(render.movedAt, line.openedAt) > config.stallSeconds
        if synthesised && stalled || scheduled && position >= (line.timeline.endSample ?? Int64.min) {
            current = nil
            lastEnd = (line.epoch, line.timeline.nextFree)
            if stalled { log.error("Playback isn't advancing; ending the line without waiting for it") }
            // A sentence that made no sound wasn't heard, so neither was the whole line.
            let completed = stalled || line.chunks.allSatisfy { !$0.failed && $0.speechStart != nil }
            let text = completed ? line.chunks.map(\.text).joined(separator: " ") : heardText(line, at: position)
            continuation.yield(.finished(id: line.id, heardText: text, completed: completed, at: clock.now))
            logBreaks(line)
            startNextLine()
            return
        }
        current = line
    }

    /// One log line for a line the voice broke up in, or whose start waited for its cushion: what a report of a stutter needs.
    private func logBreaks(_ line: Line) {
        let breaks = line.breaks.filter { $0 > 0.005 }, late = line.lateStarts.filter { $0 > 0.005 }
        guard !breaks.isEmpty || !late.isEmpty || line.held > 0.05 else { return }
        let made = speed.estimate(engine: engine.engineID).rate.map { String(format: "%.1f", $0) } ?? "unmeasured"
        let text = "Voice line: \(breaks.count) breaks inside sentences (\(Self.ms(breaks.reduce(0, +))) ms, longest "
            + "\(Self.ms(breaks.max() ?? 0)) ms), \(late.count) sentences late (\(Self.ms(late.reduce(0, +))) ms), first sound held "
            + "\(Self.ms(line.held)) ms; voice made at \(made)x, speed \(pace.rate)x"
        log.notice("\(text, privacy: .public)")
    }

    private static func ms(_ seconds: Double) -> Int { Int((seconds * 1000).rounded()) }

    /// Where the line's first audible sample sits on the timeline: in the first sentence that has
    /// one. A first sentence that made no sound kept `started` from ever firing.
    private static func audibleStart(of line: Line) -> Int64? {
        guard let index = line.chunks.firstIndex(where: { $0.speechStart != nil }) else { return nil }
        return line.timeline.position(of: line.chunks[index].speechStart!, inChunk: index)
    }

    private func heardText(_ line: Line, at position: Int64) -> String {
        HeardText.estimate(line.chunks.enumerated().map { index, chunk in
            HeardText.Chunk(
                text: chunk.text, speechStart: chunk.speechStart ?? 0, speechEnd: chunk.speechEnd,
                heardSamples: line.timeline.heard(chunk: index, at: position), complete: chunk.complete, sampleRate: rate,
                audible: chunk.speechStart != nil, failed: chunk.failed, speed: pace.rate)
        })
    }
}
