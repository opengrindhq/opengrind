import Foundation
import OpenGrindCore
import OSLog

private let log = Logger(subsystem: "OpenGrind", category: "SpeechPipeline")

/// Tunables for the ears. Defaults are the measured-good values described in docs/mac/modules/audio.md.
public struct SpeechInputConfiguration: Sendable {
    public var voiceActivity = VoiceActivityConfiguration()
    /// Interleaved Silero streams. 4 gives a fresh probability every 64 ms for ~1 ms of ANE time
    /// per 256 ms of audio, which takes ~130 ms off onset confirmation compared with 1.
    public var vadStreams = 4
    /// Audio kept before a confirmed onset and handed to the recognisers, so the first phoneme
    /// isn't clipped by the energy gate's 60 ms run requirement.
    public var prerollSeconds = 0.3
    /// After a pause the streaming recogniser keeps getting audio this long, so its end-of-utterance
    /// head (which fires ~300 ms after the last word at 160 ms chunks) can still speak.
    public var streamingTailSeconds = 0.6
    /// Level meter rate (15 Hz).
    public var levelIntervalSeconds = 1.0 / 15
    /// Turns longer than this re-decode only the audio since the last pause and reuse the text
    /// decoded before it, which bounds the re-decode to a fraction of a second. Live, a decoder
    /// too slow for that much makes the window shorter (`redecodeBudgetSeconds`).
    public var maxRedecodeSeconds = 30.0
    /// How long a whole re-decode may take. The engine waits 0.5 s after a pause for its
    /// transcript (`EngineSettings.transcriptWait`) before it takes the streaming text instead,
    /// so the window shrinks until, at the decoder's measured speed, a full re-decode fits in
    /// this. nil keeps `maxRedecodeSeconds` (file input: results don't depend on machine speed).
    public var redecodeBudgetSeconds: Double? = 0.4
    /// The shortest the window gets: shorter pieces lose more context than the time they save.
    public var minRedecodeSeconds = 3.0
    /// Audio kept for one turn. A turn longer than this (no commit, no pause to anchor on) keeps
    /// only its most recent part; ten minutes of monologue is 38 MB of samples.
    public var maxTurnSeconds = 600.0
    /// How much an end-of-utterance token from Parakeet EOU raises the Smart Turn score:
    /// p' = p + (1 − p) · weight.
    public var endOfUtteranceWeight = 0.5
    /// Score used when Smart Turn isn't available.
    public var fallbackTurnScore = 0.5
    /// Whether pause analysis (Smart Turn + re-decode) runs alongside the audio (live input) or
    /// holds the audio until it finishes (file input: results then don't depend on machine speed).
    public var analysis: AnalysisMode = .concurrent
    /// The interviewer's raised thresholds (`VoiceActivityConfiguration.interviewer…`) stay this
    /// long after their line stops: the room and the echo canceller still carry its tail. Two
    /// of six fragments flagged in recorded sessions began within 0.15 s of a line ending.
    public var interviewerTailSeconds = 0.5
    /// Measure the room's background before the interviewer first speaks and start the energy
    /// gate from it; nil keeps the fixed defaults (file input, so tests see the same gate).
    public var roomMeasurement: RoomMeasurementConfiguration? = RoomMeasurementConfiguration()

    public enum AnalysisMode: Sendable { case concurrent, inline }

    public init() {}
}

/// How the room is measured when listening begins (docs/mac/modules/audio.md § Measuring the room).
public struct RoomMeasurementConfiguration: Sendable, Equatable {
    /// Audio skipped first: voice processing's noise suppressor and gain settle in the first
    /// few hundred milliseconds after capture starts.
    public var settleSeconds = 0.25
    /// How much is measured, at most.
    public var seconds = 2.0
    /// The interviewer may start before `seconds`; with less than this measured, the defaults stand.
    public var minimumSeconds = 0.75
    /// The margin is at least the room's own spread (95th − 10th percentile frame) plus this,
    /// so the noise's own peaks stay under the gate.
    public var headroomDB: Float = 4
    /// …and at most this, so a very uneven room can't make the gate deaf.
    public var maximumMarginDB: Float = 20

    public init() {}
}

/// The models the pipeline composes. Everything but `voice` is optional so the ears degrade
/// gracefully while models download: no Smart Turn → a neutral score; no batch recogniser →
/// the streaming text becomes the transcript.
public struct SpeechModels: Sendable {
    public var voice: any VoiceProbabilityModel
    public var streaming: (any StreamingTranscriber)?
    public var turnEnd: (any TurnEndModel)?
    public var transcriber: (any TurnTranscriber)?

    public init(voice: any VoiceProbabilityModel, streaming: (any StreamingTranscriber)?, turnEnd: (any TurnEndModel)?, transcriber: (any TurnTranscriber)?) {
        self.voice = voice
        self.streaming = streaming
        self.turnEnd = turnEnd
        self.transcriber = transcriber
    }
}

/// The ears' logic, independent of where audio comes from: 16 kHz mono blocks in,
/// `SpeechInputEvent`s out. `LocalSpeechInput` feeds it from the microphone and
/// `FileSpeechInput` from files or injected samples.
///
/// Every command (audio, commit, settings) goes through one queue and is handled by one loop,
/// so model calls can suspend without another command observing half-updated state.
actor SpeechPipeline {
    enum Command: Sendable {
        case audio([Float], capturedBy: TimeInterval, afterGap: Bool)
        case commit
        case endSpeech
        case interviewerSpeaking(Bool)
        case vocabulary([String])
        case scored(generation: Int, Double?)
        case transcribed(generation: Int, turn: Int, analysedUntil: Int, Recognition?)
        case barrier(@Sendable () -> Void)
    }

    /// A pause's transcript, and how long the recogniser took over how many samples when it ran.
    struct Recognition: Sendable {
        var text: RecognizedTurn
        var timing: (samples: Int, seconds: Double)?
    }

    private let models: SpeechModels
    private let config: SpeechInputConfiguration
    private let emit: @Sendable (SpeechInputEvent) -> Void
    private let commands: AsyncStream<Command>.Continuation

    private let rate = 16_000
    private var clock = SampleClock()
    private var tracker: VoiceActivityTracker

    // All audio since `historyStart`, trimmed to what the turn, the recognisers and pre-roll need.
    private var history: [Float] = []
    private var historyStart = 0
    private var total: Int { historyStart + history.count }

    private var nextFrameEnd: Int
    private var nextWindowEnd: Int
    private let windowHop: Int

    // Turn.
    /// Counts turns, so a re-decode that finishes after its turn has ended is known.
    private var turnNumber = 0
    private var turnStart: Int?
    private var turnSpeechStart = 0
    private var stretchStart = 0
    private var anchors: [(sample: Int, text: String)] = []

    // Streaming recogniser.
    private var streamingActive = false
    private var streamingFedUntil = 0
    private var streamingStopAt: Int?
    private var finishedSegments: [String] = []
    private var segmentText = ""
    /// Where the streaming recogniser first flagged end of utterance in this segment (it doesn't
    /// re-arm until the segment is reset).
    private var endOfUtteranceAt: Int?
    private var lastPartial = ""

    // Pause analysis.
    private var generation = 0
    private var pauseSample: Int?
    private var pauseScore: Double?
    private var scoreDelivered = false
    /// A transcript that finished before its pause's score; held so the order stays
    /// paused → turnScore → transcript.
    private var heldTranscript: (analysedUntil: Int, text: RecognizedTurn?)?
    private var scoredWithEndOfUtterance = false
    /// The re-decodes started in this turn (live input). They stop when it ends: their text is
    /// no use to the next turn.
    private var turnDecodes: [Task<Void, Never>] = []
    /// The re-decode's measured speed: seconds taken over seconds of audio, summed over recent
    /// decodes with older ones fading, so the window follows the machine's load.
    private var decodeSpeed: (audioSeconds: Double, seconds: Double)?

    // Evidence (`SpeechEvidence`): the turn's stretches of speech, and recent Silero windows and
    // frame levels, from which each transcript's evidence is computed.
    private var stretches: [(start: Int, end: Int?)] = []
    private var recentWindows: [(start: Int, end: Int, probability: Float)] = []
    private var recentFrames: [(end: Int, aboveFloor: Float)] = []

    /// The turn was ended by `endSpeech` (push-to-talk released, or muted mid-turn): its pause's
    /// analysis still comes, but speech after it isn't part of it. A resumption would have started
    /// a new pause and thrown that analysis away, and the turn's transcript with it. Until the next
    /// commit, an onset only moves `stretchStart` (so a commit mid-speech opens the next turn there)
    /// and is reported as speech started, which opens nothing here: only the microphone gate calls
    /// `endSpeech`, and it stays shut until it commits, so the report only ever tells a muted gate
    /// that the candidate is talking.
    private var turnEnded = false

    // Room measurement: frame levels and the highest Silero probability since capture began,
    // until it is done (`room` nil while measuring, or when not measuring at all).
    private var roomFrames: [Float] = []
    private var roomPeakVoice: Float = 0
    private var roomDone: Bool
    /// Where the interviewer's tail ends (`interviewerTailSeconds`), while it lasts.
    private var interviewerTailEnd: Int?

    // Level meter.
    private var levelPeakDB: Float = -100
    private var nextLevelAt = 0
    private var reportedProblems = Set<String>()

    init(models: SpeechModels, configuration: SpeechInputConfiguration, emit: @escaping @Sendable (SpeechInputEvent) -> Void) {
        self.models = models
        config = configuration
        self.emit = emit
        tracker = VoiceActivityTracker(configuration: configuration.voiceActivity, sampleRate: 16_000)
        roomDone = configuration.roomMeasurement == nil
        nextFrameEnd = tracker.frameLength
        windowHop = models.voice.windowSamples / max(1, configuration.vadStreams)
        nextWindowEnd = models.voice.windowSamples
        let (stream, continuation) = AsyncStream.makeStream(of: Command.self)
        commands = continuation
        // The loop holds the pipeline only while handling a command; when the last owner lets go,
        // `deinit` finishes the stream and the loop ends.
        Task { [weak self] in
            for await command in stream {
                guard let self else { return }
                await self.handle(command)
            }
        }
    }

    deinit {
        commands.finish()
    }

    /// Where the turn's anchors are, for tests.
    var anchorSamples: [Int] { anchors.map(\.sample) }

    // MARK: - Commands (callable from anywhere, applied in order)

    /// - Parameter afterGap: capture restarted before this block (see `AudioIO.CaptureHandler`).
    nonisolated func ingest(_ samples: [Float], capturedBy time: TimeInterval, afterGap: Bool = false) {
        commands.yield(.audio(samples, capturedBy: time, afterGap: afterGap))
    }

    nonisolated func commitTurn() { commands.yield(.commit) }
    nonisolated func endSpeech() { commands.yield(.endSpeech) }
    nonisolated func setInterviewerSpeaking(_ speaking: Bool) { commands.yield(.interviewerSpeaking(speaking)) }
    nonisolated func setVocabulary(_ terms: [String]) { commands.yield(.vocabulary(terms)) }

    /// Returns once every command queued before it has been handled (and, in inline mode, analysed).
    nonisolated func drain() async {
        await withCheckedContinuation { (continuation: CheckedContinuation<Void, Never>) in
            commands.yield(.barrier { continuation.resume() })
        }
    }

    private func handle(_ command: Command) async {
        switch command {
        case .audio(let samples, let time, let afterGap):
            if afterGap { clock.restart() }
            await process(samples, capturedBy: time)
        case .commit:
            await commit()
        case .endSpeech:
            if let transition = tracker.forcePause(at: total) { await apply(transition, at: total) }
            if turnStart != nil { turnEnded = true }
        case .interviewerSpeaking(let speaking):
            if speaking {
                tracker.interviewerSpeaking = true
                interviewerTailEnd = nil
            } else if tracker.interviewerSpeaking {
                interviewerTailEnd = total + samples(config.interviewerTailSeconds)
            }
            // The interviewer's voice isn't the room: measuring stops at their first line.
            if speaking, !roomDone { finishRoomMeasurement(speechHeard: false) }
        case .vocabulary(let terms):
            await models.streaming?.setVocabulary(terms)
            await models.transcriber?.setVocabulary(terms)
        case .scored(let generation, let score):
            deliverScore(score, generation: generation)
        case .transcribed(let generation, let turn, let end, let recognition):
            receive(recognition, analysedUntil: end, generation: generation, turn: turn)
        case .barrier(let done):
            done()
        }
    }

    // MARK: - Audio

    private func process(_ samples: [Float], capturedBy time: TimeInterval) async {
        guard !samples.isEmpty else { return }
        history.append(contentsOf: samples)
        clock.observe(sampleCount: total, at: time)

        // Frames and VAD windows in sample order, so transitions come out in time order.
        while min(nextFrameEnd, nextWindowEnd) <= total {
            if nextFrameEnd <= nextWindowEnd {
                let end = nextFrameEnd
                nextFrameEnd += tracker.frameLength
                if let tail = interviewerTailEnd, end > tail {
                    tracker.endInterviewerTail()
                    interviewerTailEnd = nil
                }
                let energy = energyDB(endingAt: end, count: tracker.frameLength)
                meter(energy, at: end)
                let transitions = tracker.ingestFrame(energyDB: energy, endSample: end)
                recentFrames.append((end, energy - tracker.noiseFloorDB))
                if !roomDone { measureRoom(frame: energy, at: end) }
                for transition in transitions {
                    await apply(transition, at: end)
                }
            } else {
                let end = nextWindowEnd
                nextWindowEnd += windowHop
                let window = Array(history[(end - models.voice.windowSamples - historyStart)..<(end - historyStart)])
                let stream = ((end - models.voice.windowSamples) / windowHop) % max(1, config.vadStreams)
                do {
                    let probability = try await models.voice.probability(window: window, stream: stream)
                    recentWindows.append((end - window.count, end, probability))
                    if !roomDone, end - window.count >= self.samples(config.roomMeasurement?.settleSeconds ?? 0) {
                        roomPeakVoice = max(roomPeakVoice, probability)
                        if probability >= tracker.currentSpeechThreshold { finishRoomMeasurement(speechHeard: true) }
                    }
                    for transition in tracker.ingestVAD(probability: probability, startSample: end - window.count, endSample: end) {
                        await apply(transition, at: end)
                    }
                } catch {
                    report("Voice detection failed: \(error.localizedDescription)")
                }
            }
        }
        await feedStreaming(until: total)
        trimHistory()
    }

    private func apply(_ transition: VoiceActivityTracker.Transition, at position: Int) async {
        if turnEnded {
            switch transition {
            case .speechStarted(let sample), .resumed(let sample):
                stretchStart = sample
                emit(.speechStarted(at: clock.time(ofSample: sample)))
            case .paused: break
            }
            return
        }
        switch transition {
        case .speechStarted(let sample):
            generation += 1
            endTurnDecodes()
            pauseSample = nil
            stretchStart = sample
            turnSpeechStart = sample
            turnStart = max(historyStart, sample - samples(config.prerollSeconds))
            anchors = []
            stretches = [(sample, nil)]
            if !roomDone { finishRoomMeasurement(speechHeard: true) }
            emit(.speechStarted(at: clock.time(ofSample: sample)))
            await restartStreaming(from: turnStart!, newTurn: true)
        case .resumed(let sample):
            generation += 1
            pauseSample = nil
            stretchStart = sample
            if turnStart == nil {
                turnStart = max(historyStart, sample - samples(config.prerollSeconds))
                turnSpeechStart = sample
                stretches = []
            }
            stretches.append((sample, nil))
            if !roomDone { finishRoomMeasurement(speechHeard: true) }
            emit(.resumed(at: clock.time(ofSample: sample)))
            let from = sample - samples(config.prerollSeconds)
            if streamingStopAt != nil, from <= streamingFedUntil {
                // The new speech begins inside audio the recogniser has already heard (a short
                // pause): carry on with the same segment so nothing is skipped or heard twice.
                streamingActive = models.streaming != nil
                streamingStopAt = nil
            } else {
                await restartStreaming(from: from, newTurn: false)
            }
        case .paused(let sample):
            generation += 1
            pauseSample = sample
            pauseScore = nil
            scoreDelivered = false
            heldTranscript = nil
            scoredWithEndOfUtterance = false
            if let last = stretches.indices.last, stretches[last].end == nil { stretches[last].end = sample }
            emit(.paused(at: clock.time(ofSample: sample)))
            streamingStopAt = position + samples(config.streamingTailSeconds)
            // The streaming text is the transcript's fallback, so bring it up to the pause first.
            await feedStreaming(until: position)
            await analysePause(at: sample, analysedUntil: position)
        }
    }

    // MARK: - Streaming recogniser

    private func restartStreaming(from sample: Int, newTurn: Bool) async {
        guard let streaming = models.streaming else { return }
        if newTurn {
            finishedSegments = []
            lastPartial = ""
        } else if !segmentText.isEmpty {
            finishedSegments.append(segmentText)
        }
        segmentText = ""
        endOfUtteranceAt = nil
        await streaming.reset()
        streamingActive = true
        streamingStopAt = nil
        streamingFedUntil = max(sample, historyStart)
    }

    private func feedStreaming(until limit: Int) async {
        guard streamingActive, let streaming = models.streaming else { return }
        let end = min(limit, streamingStopAt ?? limit)
        guard end > streamingFedUntil else { return }
        let chunk = Array(history[(streamingFedUntil - historyStart)..<(end - historyStart)])
        streamingFedUntil = end
        if let stop = streamingStopAt, end >= stop { streamingActive = false }
        do {
            let update = try await streaming.append(chunk)
            segmentText = update.text
            let partial = currentStreamingText
            if partial != lastPartial, !partial.isEmpty {
                lastPartial = partial
                emit(.partial(text: partial, at: clock.time(ofSample: end)))
            }
            if update.endOfUtterance, endOfUtteranceAt == nil {
                endOfUtteranceAt = end
                rescoreForEndOfUtterance()
            }
        } catch {
            report("Speech recognition failed: \(error.localizedDescription)")
        }
    }

    private var currentStreamingText: String {
        (finishedSegments + [segmentText]).filter { !$0.isEmpty }.joined(separator: " ")
    }

    // MARK: - Pause analysis

    private func analysePause(at sample: Int, analysedUntil end: Int) async {
        guard turnStart != nil else { return }
        // Smart Turn looks at the last 8 s only; no need to copy a long turn for it.
        let turnAudio = Array(history[max(turnStart!, end - SmartTurnDetector.windowSamples) - historyStart..<(end - historyStart)])
        let (decodeFrom, prefix) = decodeStart(at: end)
        let decodeAudio = Array(history[(decodeFrom - historyStart)..<(end - historyStart)])
        let job = AnalysisJob(
            turnAudio: turnAudio, decodeAudio: decodeAudio, prefix: prefix, streamingText: currentStreamingText,
            turnEnd: models.turnEnd, transcriber: models.transcriber
        )
        let generation = self.generation, turn = turnNumber
        let report: @Sendable (String) async -> Void = { [self] in await self.report($0) }
        switch config.analysis {
        case .inline:
            async let score = job.score(report: report)
            async let text = job.recognized(report: report)
            deliverScore(await score, generation: generation)
            receive(await text, analysedUntil: end, generation: generation, turn: turn)
        case .concurrent:
            // Separate tasks: the score (~10 ms) shouldn't wait for the re-decode (~50–150 ms).
            let commands = self.commands
            Task.detached(priority: .userInitiated) {
                commands.yield(.scored(generation: generation, await job.score(report: report)))
            }
            turnDecodes.append(Task.detached(priority: .userInitiated) {
                commands.yield(.transcribed(generation: generation, turn: turn, analysedUntil: end, await job.recognized(report: report)))
            })
        }
    }

    /// Long turns decode only since the latest pause and reuse the text decoded up to it: pauses
    /// are silence, so no word straddles the seam. So does a turn whose start has left the
    /// history, which a window that has since grown back can't reach.
    private func decodeStart(at end: Int) -> (sample: Int, prefix: String) {
        guard let turnStart else { return (end, "") }
        if Double(end - turnStart) / Double(rate) > redecodeWindowSeconds || turnStart < historyStart,
            let anchor = anchors.last, anchor.sample > turnStart
        {
            return (anchor.sample, anchor.text)
        }
        return (turnStart, "")
    }

    /// The configured window, or less where the decoder measured too slow to re-decode that much
    /// within the budget. Until a decode has finished it can't matter: no anchor exists yet.
    private var redecodeWindowSeconds: Double {
        guard let budget = config.redecodeBudgetSeconds, let speed = decodeSpeed, speed.seconds > 0 else {
            return config.maxRedecodeSeconds
        }
        return min(config.maxRedecodeSeconds, max(config.minRedecodeSeconds, budget * speed.audioSeconds / speed.seconds))
    }

    /// Each decode's weight in the speed falls by this at every later one, so a change in load
    /// shows within a few pauses.
    private static let decodeSpeedFade = 0.7

    /// A re-decode finished. Its text anchors later decodes even if its pause is over (the
    /// speaker went on before it came): it covers the turn up to a pause just as one in time
    /// does. Only a pause still going on gets it as its transcript.
    private func receive(_ recognition: Recognition?, analysedUntil end: Int, generation analysed: Int, turn: Int) {
        guard let recognition else { return }
        if let timing = recognition.timing {
            let fade = Self.decodeSpeedFade
            decodeSpeed = (
                audioSeconds: (decodeSpeed?.audioSeconds ?? 0) * fade + Double(timing.samples) / Double(rate),
                seconds: (decodeSpeed?.seconds ?? 0) * fade + timing.seconds)
        }
        guard turn == turnNumber else { return }
        if let turnStart, end > turnStart {
            // Decodes can finish out of order, so the anchors stay in sample order.
            anchors.insert((end, recognition.text.text), at: anchors.firstIndex { $0.sample > end } ?? anchors.count)
        }
        deliverTranscript(recognition.text, analysedUntil: end, generation: analysed)
    }

    /// The turn ended (a commit, or speech after one): its re-decodes can't help the next, so
    /// they stop. The Neural Engine can't be stopped mid-prediction, so on the Mac this skips
    /// only work that hasn't started.
    private func endTurnDecodes() {
        turnNumber += 1
        for decode in turnDecodes { decode.cancel() }
        turnDecodes = []
    }

    private func deliverScore(_ score: Double?, generation analysed: Int) {
        // A pause that has since ended (resume, commit) gets no score or transcript.
        guard analysed == generation, let pauseSample else { return }
        pauseScore = score
        scoreDelivered = true
        scoredWithEndOfUtterance = endOfUtteranceCountsForPause
        emit(.turnScore(probability: fusedScore(), at: clock.time(ofSample: pauseSample)))
        if let held = heldTranscript {
            heldTranscript = nil
            deliverTranscript(held.text, analysedUntil: held.analysedUntil, generation: analysed)
        }
    }

    private func deliverTranscript(_ recognized: RecognizedTurn?, analysedUntil end: Int, generation analysed: Int) {
        guard analysed == generation, let turnStart, let pauseSample else { return }
        guard scoreDelivered else {
            heldTranscript = (end, recognized)
            return
        }
        guard let recognized else { return }
        emit(.evidence(evidence(confidence: recognized.confidence)))
        emit(.transcript(
            text: recognized.text, start: clock.time(ofSample: max(turnStart, turnSpeechStart)), end: clock.time(ofSample: pauseSample)))
    }

    // MARK: - Evidence

    /// How voice-like the turn's speech so far was. Silero windows count where at least ~70 ms
    /// of them overlaps speech (the amount that makes Silero score a window of speech high), so
    /// the windows half-past a short word don't dilute it.
    private func evidence(confidence: Float?) -> SpeechEvidence {
        let spans = stretches.map { ($0.start, $0.end ?? pauseSample ?? total) }
        let speech = spans.reduce(0) { $0 + max(0, $1.1 - $1.0) }
        let overlapNeeded = samples(0.07)
        let windows = recentWindows.filter { w in
            spans.contains { min(w.end, $0.1) - max(w.start, $0.0) >= overlapNeeded }
        }
        let threshold = tracker.currentSpeechThreshold
        let high = windows.filter { $0.probability >= threshold }.count
        // A stretch of speech D long is in ≥ 70 ms of the windows ending from 70 ms after it
        // starts to (window − 70 ms) after it stops: n = (D + window − 140 ms) / hop + 1 of
        // them score high, so D ≈ (n − 1)·hop − window + 140 ms.
        let voiced = max(0, Double((high - 1) * windowHop - models.voice.windowSamples + 2 * overlapNeeded))
        let frames = recentFrames.filter { f in spans.contains { f.end > $0.0 && f.end <= $0.1 + tracker.frameLength } }
        return SpeechEvidence(
            speechSeconds: Double(speech) / Double(rate),
            voicedSeconds: voiced / Double(rate),
            peakVoice: windows.map(\.probability).max() ?? 0,
            meanVoice: windows.isEmpty ? 0 : windows.map(\.probability).reduce(0, +) / Float(windows.count),
            peakAboveFloorDB: frames.map(\.aboveFloor).max() ?? 0,
            recognizerConfidence: confidence,
            streamingHeard: models.streaming == nil || !currentStreamingText.isEmpty || !lastPartial.isEmpty)
    }

    // MARK: - Room measurement

    private func measureRoom(frame energy: Float, at end: Int) {
        guard let room = config.roomMeasurement, end - tracker.frameLength >= samples(room.settleSeconds) else { return }
        roomFrames.append(energy)
        if Double(roomFrames.count * tracker.frameLength) / Double(rate) >= room.seconds {
            finishRoomMeasurement(speechHeard: false)
        }
    }

    /// Stops measuring: speech heard (or the room too briefly heard) leaves the defaults;
    /// otherwise the gate starts from the room's floor with a margin above its own spread.
    private func finishRoomMeasurement(speechHeard: Bool) {
        guard !roomDone, let room = config.roomMeasurement else { return }
        roomDone = true
        let sorted = roomFrames.sorted()
        let measured = Double(sorted.count * tracker.frameLength) / Double(rate)
        func percentile(_ p: Double) -> Float {
            sorted.isEmpty ? -100 : sorted[min(sorted.count - 1, Int((Double(sorted.count - 1) * p).rounded()))]
        }
        let floor = percentile(0.10), noise = percentile(0.95)
        let outcome: RoomMeasurement.Outcome = speechHeard ? .speechHeard : measured < room.minimumSeconds ? .tooShort : .measured
        if outcome == .measured {
            let base = config.voiceActivity.marginDB
            let margin = min(max(base, noise - floor + room.headroomDB), max(base, room.maximumMarginDB))
            tracker.calibrate(floorDB: floor, marginDB: margin)
        }
        emit(.roomMeasured(RoomMeasurement(
            outcome: outcome, seconds: measured, floorDB: floor, noiseDB: noise, peakVoice: roomPeakVoice,
            marginDB: tracker.marginDB, thresholdDB: tracker.thresholdDB)))
        roomFrames = []
    }

    /// The flag counts only if it was raised after the speech stopped; a flag left over from an
    /// earlier gap in the same segment says nothing about this pause.
    private var endOfUtteranceCountsForPause: Bool {
        guard let pauseSample, let flagged = endOfUtteranceAt else { return false }
        return flagged >= pauseSample
    }

    /// End-of-utterance arrived after the pause's score went out: send the raised score.
    private func rescoreForEndOfUtterance() {
        guard let pauseSample, tracker.state == .paused, scoreDelivered, !scoredWithEndOfUtterance,
            endOfUtteranceCountsForPause
        else { return }
        scoredWithEndOfUtterance = true
        emit(.turnScore(probability: fusedScore(), at: clock.time(ofSample: pauseSample)))
    }

    private func fusedScore() -> Double {
        let base = pauseScore ?? config.fallbackTurnScore
        return endOfUtteranceCountsForPause ? base + (1 - base) * config.endOfUtteranceWeight : base
    }

    // MARK: - Commit

    private func commit() async {
        turnEnded = false
        generation += 1
        endTurnDecodes()
        tracker.commitTurn()
        anchors = []
        pauseSample = nil
        if tracker.state == .speaking {
            // The candidate is mid-speech: that stretch opens the new turn.
            turnSpeechStart = stretchStart
            turnStart = max(historyStart, stretchStart - samples(config.prerollSeconds))
            stretches = [(stretchStart, nil)]
            emit(.speechStarted(at: clock.time(ofSample: stretchStart)))
            await restartStreaming(from: turnStart!, newTurn: true)
            await feedStreaming(until: total)
        } else {
            turnStart = nil
            stretches = []
            finishedSegments = []
            segmentText = ""
            lastPartial = ""
            streamingActive = false
            await models.streaming?.reset()
        }
    }

    // MARK: - Helpers

    private func samples(_ seconds: Double) -> Int { Int((seconds * Double(rate)).rounded()) }

    private func energyDB(endingAt end: Int, count: Int) -> Float {
        history.withUnsafeBufferPointer { buffer in
            VoiceActivityTracker.energyDB(buffer.baseAddress! + (end - count - historyStart), count: count)
        }
    }

    private func meter(_ energyDB: Float, at sample: Int) {
        levelPeakDB = max(levelPeakDB, energyDB)
        guard sample >= nextLevelAt else { return }
        nextLevelAt = max(nextLevelAt + samples(config.levelIntervalSeconds), sample)
        // −60…−10 dBFS onto 0…1: speech into a laptop mic after VPIO sits around −35…−20.
        emit(.level(Float(min(1, max(0, (levelPeakDB + 60) / 50)))))
        levelPeakDB = -100
    }

    private func trimHistory() {
        // Evidence looks back over the turn (and a second before it, for the windows that
        // confirmed its onset); a turn's evidence matters only while it is a word or two.
        let keepFrom = max(min(turnStart ?? total, total) - rate, total - samples(30))
        if let first = recentWindows.first, first.end < keepFrom - rate * 5 {
            recentWindows.removeAll { $0.end < keepFrom }
            recentFrames.removeAll { $0.end < keepFrom }
        }
        if let start = turnStart, total - start > samples(config.maxTurnSeconds) {
            turnStart = total - samples(config.maxTurnSeconds)
            anchors.removeAll { $0.sample <= turnStart! }
        }
        var keep = total - samples(config.prerollSeconds + 2)
        keep = min(keep, nextWindowEnd - models.voice.windowSamples, nextFrameEnd - tracker.frameLength)
        if turnStart != nil { keep = min(keep, decodeStart(at: total).sample, total - SmartTurnDetector.windowSamples) }
        if streamingActive { keep = min(keep, streamingFedUntil) }
        let drop = keep - historyStart
        // Trim in large steps; removing from the front of an array is O(n).
        guard drop > rate * 5 else { return }
        history.removeFirst(drop)
        historyStart += drop
    }

    private func report(_ message: String) {
        log.error("\(message, privacy: .public)")
        if reportedProblems.insert(message).inserted {
            emit(.problem(message: message))
        }
    }
}

/// One pause's analysis, runnable off the pipeline's actor.
private struct AnalysisJob: Sendable {
    var turnAudio: [Float]
    var decodeAudio: [Float]
    var prefix: String
    var streamingText: String
    var turnEnd: (any TurnEndModel)?
    var transcriber: (any TurnTranscriber)?

    func score(report: @Sendable (String) async -> Void) async -> Double? {
        guard let turnEnd else { return nil }
        do {
            return try await turnEnd.probability(turnAudio: turnAudio)
        } catch {
            await report("Turn detection failed: \(error.localizedDescription)")
            return nil
        }
    }

    /// nil when its turn ended first (the task was cancelled).
    func recognized(report: @Sendable (String) async -> Void) async -> SpeechPipeline.Recognition? {
        guard let transcriber else { return .init(text: RecognizedTurn(text: streamingText, confidence: nil), timing: nil) }
        guard !Task.isCancelled else { return nil }
        let started = ContinuousClock.now
        do {
            let decoded = try await transcriber.recognize(decodeAudio)
            let took = started.duration(to: .now).components
            return .init(
                text: RecognizedTurn(text: [prefix, decoded.text].filter { !$0.isEmpty }.joined(separator: " "), confidence: decoded.confidence),
                timing: (decodeAudio.count, Double(took.seconds) + Double(took.attoseconds) / 1e18))
        } catch {
            if Task.isCancelled { return nil }
            await report("Transcription failed: \(error.localizedDescription)")
            return .init(text: RecognizedTurn(text: streamingText, confidence: nil), timing: nil)
        }
    }
}
