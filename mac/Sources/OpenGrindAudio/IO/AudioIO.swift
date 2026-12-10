@preconcurrency import AVFoundation
import Foundation
import OpenGrindCore
import OSLog

private let log = Logger(subsystem: "OpenGrind", category: "AudioIO")

/// The one `AVAudioEngine` that both listens and speaks.
///
/// Microphone and player share an engine so that, with voice processing on, Apple's echo canceller
/// (VPIO) gets the interviewer's voice as its reference signal and removes it from the microphone.
/// A second engine for playback would leave the canceller blind.
///
/// Capture path: an input-node tap copies channel 0 into a preallocated lock-free ring and wakes a
/// dedicated thread, which resamples to 16 kHz mono and hands blocks to the capture handler. The
/// tap block runs on a CoreAudio-owned thread and does no allocation or locking.
///
/// Playback path: one `AVAudioPlayerNode` at a fixed format (24 kHz mono Float32, what PocketTTS
/// and Kokoro produce); buffers are scheduled at explicit sample times on the player's timeline so
/// the played position maps exactly onto what was scheduled (see `LocalSpeechOutput`).
///
/// Thread-safety: graph changes happen on a private serial queue; the class is `@unchecked
/// Sendable` because AVAudioEngine itself is not annotated.
public final class AudioIO: @unchecked Sendable {
    public struct Configuration: Sendable {
        /// Echo cancellation, noise suppression and AGC on the microphone (VPIO).
        public var voiceProcessing = true
        /// Let other apps' audio play at full volume while we're listening. VPIO ducks it by default.
        public var duckOtherAudio = false
        /// The player node's format; TTS audio at other rates is resampled before scheduling.
        public var playbackSampleRate: Double = 24_000
        /// Requested tap size in hardware frames. macOS usually honours small requests; larger
        /// deliveries only add latency, never lose audio.
        public var tapBufferFrames: AVAudioFrameCount = 512
        public init() {}
    }

    public enum Event: Sendable {
        case routeChanged(OutputRoute)
        /// The engine was rebuilt after a device or format change. The player's timeline restarted
        /// and anything scheduled on it is gone.
        case graphRebuilt
        case problem(String)
    }

    public enum Mode: Sendable, Equatable {
        /// Real devices.
        case device
        /// No devices: the engine renders on demand (`renderOffline`). For tests and the bench.
        case offline(sampleRate: Double)
    }

    public let configuration: Configuration
    public let mode: Mode
    public let playbackFormat: AVAudioFormat

    private let queue = DispatchQueue(label: "OpenGrind.AudioIO", qos: .userInteractive)
    private let notifications = DispatchQueue(label: "OpenGrind.AudioIO.events")
    /// Receives 16 kHz mono blocks on the capture thread, in order. `afterGap` is true for the
    /// first block after capture (re)started: the samples before it and it are not contiguous.
    public typealias CaptureHandler = @Sendable (_ block: [Float], _ afterGap: Bool) -> Void

    private let engine = AVAudioEngine()
    private let player = AVAudioPlayerNode()
    // What the engine is doing now…
    private var running = false
    private var capturing = false
    // …and what its owner asked for, which survives device changes and failed restarts.
    private var wantRunning = false
    private var wantedCapture: CaptureHandler?
    private var restartFailures = 0
    /// Waits between attempts to restart the engine after a device change failed it; the last
    /// repeats. Every configuration change also tries again at once.
    static let restartRetryDelays: [TimeInterval] = [0.3, 1, 3, 10]
    /// Tests: engine starts that should fail, the way one can during a device switch.
    private var failingStarts = 0
    private var observers: [UUID: @Sendable (Event) -> Void] = [:]
    private let observersLock = NSLock()
    private var configurationObserver: NSObjectProtocol?
    private var routeMonitor: OutputRouteMonitor?
    private var offlineBuffer: AVAudioPCMBuffer?

    // Capture state. `ring` and `wake` are touched by the tap; the rest only by the capture thread
    // or under `queue`.
    private let ring = SampleRingBuffer(minimumCapacity: 1 << 18)  // ~5 s at 48 kHz
    private let wake = DispatchSemaphore(value: 0)
    private var captureThread: Thread?
    private var captureHandler: CaptureHandler?
    private let captureState = NSLock()
    private var resampler: StreamingResampler?
    private var playerEpoch = 0 {
        // The timeline restarted: what was scheduled on it won't play.
        didSet { outputLevel.reset() }
    }

    /// The voice's level as it leaves the speaker, from every buffer scheduled here.
    public let outputLevel: VoiceLevelMeter

    /// - Parameter outputLevel: a meter that outlives this engine (the session's, which the
    ///   room reads); a fresh one by default.
    public init(configuration: Configuration = .init(), mode: Mode = .device, outputLevel: VoiceLevelMeter? = nil) {
        self.configuration = configuration
        self.mode = mode
        playbackFormat = AVAudioFormat(commonFormat: .pcmFormatFloat32, sampleRate: configuration.playbackSampleRate, channels: 1, interleaved: false)!
        self.outputLevel = outputLevel ?? VoiceLevelMeter(sampleRate: configuration.playbackSampleRate)
        engine.attach(player)
        self.outputLevel.reset()
        self.outputLevel.setPositionSource { [weak self] now in self?.playedSampleTime(atHostSeconds: now) }
        if case .device = mode {
            routeMonitor = OutputRouteMonitor { [weak self] route in self?.publish(.routeChanged(route)) }
        }
    }

    deinit {
        if let configurationObserver { NotificationCenter.default.removeObserver(configurationObserver) }
        captureThread?.cancel()
        wake.signal()
        engine.stop()
    }

    // MARK: - Observers

    /// Registers for route, rebuild and problem events (delivered on an arbitrary queue).
    @discardableResult
    public func observe(_ handler: @escaping @Sendable (Event) -> Void) -> UUID {
        let id = UUID()
        observersLock.withLock { observers[id] = handler }
        return id
    }

    public func removeObserver(_ id: UUID) {
        observersLock.withLock { _ = observers.removeValue(forKey: id) }
    }

    /// Delivered on a separate serial queue: handlers may call back into AudioIO, which would
    /// deadlock if they ran inside a graph change on `queue`.
    private func publish(_ event: Event) {
        let handlers = observersLock.withLock { Array(observers.values) }
        notifications.async { for handler in handlers { handler(event) } }
    }

    /// Where playback goes right now.
    public var route: OutputRoute {
        switch mode {
        case .device: routeMonitor?.route ?? .unknown
        case .offline: .unknown
        }
    }

    // MARK: - Lifecycle

    /// Starts the engine. Playback is always available once started; the microphone only after
    /// `startCapture` (which needs microphone permission and turns on voice processing).
    public func start() throws {
        try queue.sync {
            wantRunning = true
            try startLocked()
        }
    }

    public func stop() {
        queue.sync {
            wantRunning = false
            wantedCapture = nil
            restartFailures = 0
            stopCaptureLocked()
            engine.stop()
            // Voice processing left on holds the microphone for the whole process: a plain input
            // opened afterwards (the level meter, Add a voice) starts but hears nothing.
            if case .device = mode, engine.inputNode.isVoiceProcessingEnabled {
                try? engine.inputNode.setVoiceProcessingEnabled(false)
            }
            running = false
            playerEpoch += 1
        }
    }

    /// Something the user should know that isn't the graph's own doing (a voice that failed).
    /// Delivered to observers like the graph's problems.
    public func reportProblem(_ message: String) {
        publish(.problem(message))
    }

    private func startLocked() throws {
        guard !running else { return }
        if failingStarts > 0 {
            failingStarts -= 1
            throw SimulatedStartFailure()
        }
        if configurationObserver == nil, case .device = mode {
            configurationObserver = NotificationCenter.default.addObserver(
                forName: .AVAudioEngineConfigurationChange, object: engine, queue: nil
            ) { [weak self] _ in
                self?.queue.async { self?.rebuildLocked() }
            }
        }
        if case .offline(let rate) = mode, !engine.isInManualRenderingMode {
            let format = AVAudioFormat(standardFormatWithSampleRate: rate, channels: 2)!
            try engine.enableManualRenderingMode(.offline, format: format, maximumFrameCount: 4096)
            offlineBuffer = AVAudioPCMBuffer(pcmFormat: engine.manualRenderingFormat, frameCapacity: 4096)
        }
        engine.connect(player, to: engine.mainMixerNode, format: playbackFormat)
        engine.prepare()
        try engine.start()
        player.play()
        running = true
    }

    /// After a device change the engine has stopped and formats may differ (VPIO in particular
    /// renegotiates its channel layout). Rebuild the taps and restart.
    private func rebuildLocked() {
        // Not `running`: after a restart that failed the engine isn't running, and this
        // change may be the device settling.
        guard wantRunning else { return }
        log.notice("Audio configuration changed; rebuilding the graph")
        stopCaptureLocked()
        engine.stop()
        running = false
        playerEpoch += 1
        restoreLocked()
    }

    /// Brings the engine back, and the microphone if it's wanted. An engine that won't start is
    /// tried again with backoff; while it's down, nothing plays and nothing is heard. A
    /// microphone that won't start while the engine runs waits for the next configuration
    /// change instead: each attempt stops the engine to switch voice processing on.
    private func restoreLocked() {
        guard wantRunning else { return }
        do {
            try startLocked()
        } catch {
            retryLaterLocked(after: error)
            return
        }
        if restartFailures > 0 { log.notice("Audio engine restarted after \(self.restartFailures, privacy: .public) failed attempts") }
        restartFailures = 0
        if let handler = wantedCapture, !capturing {
            do {
                try startCaptureLocked(handler)
            } catch {
                publish(.problem("The audio device changed and the microphone couldn't restart: \(error.localizedDescription)"))
                if !running { retryLaterLocked(after: error) }
                return
            }
        }
        publish(.graphRebuilt)
    }

    private func retryLaterLocked(after error: Error) {
        restartFailures += 1
        let attempt = restartFailures
        let delay = Self.restartRetryDelays[min(attempt, Self.restartRetryDelays.count) - 1]
        log.error("Audio engine restart failed (attempt \(attempt, privacy: .public)): \(error.localizedDescription, privacy: .public)")
        if attempt == 1 {
            publish(.problem("The audio device changed and the audio engine couldn't restart (\(error.localizedDescription)). Trying again."))
        }
        queue.asyncAfter(deadline: .now() + delay) { [weak self] in
            // A configuration change or another attempt since then has taken over.
            guard let self, self.restartFailures == attempt else { return }
            self.restoreLocked()
        }
    }

    // MARK: - Test hooks

    /// The next `count` engine starts fail.
    func failNextStarts(_ count: Int) {
        queue.sync { failingStarts = count }
    }

    /// What `AVAudioEngineConfigurationChange` does on a real device.
    func simulateConfigurationChange() {
        queue.async { self.rebuildLocked() }
    }

    var isRunning: Bool { queue.sync { running } }

    // MARK: - Capture

    /// Whether the user has allowed microphone access, asking the first time. The prompt names
    /// the app (its Info.plist `NSMicrophoneUsageDescription`), or the terminal for the CLI.
    public static func requestMicrophoneAccess() async -> Bool {
        switch AVCaptureDevice.authorizationStatus(for: .audio) {
        case .authorized: return true
        case .notDetermined: return await AVCaptureDevice.requestAccess(for: .audio)
        default: return false
        }
    }

    /// Starts the microphone. Capture comes back by itself after device changes until `stopCapture`.
    public func startCapture(_ handler: @escaping CaptureHandler) throws {
        try queue.sync {
            wantRunning = true
            wantedCapture = handler
            do {
                if !running { try startLocked() }
                try startCaptureLocked(handler)
            } catch {
                // Without the microphone the interviewer can still speak; keep trying for that.
                if !running { retryLaterLocked(after: error) }
                throw error
            }
        }
    }

    public func stopCapture() {
        queue.sync {
            wantedCapture = nil
            stopCaptureLocked()
        }
    }

    private func startCaptureLocked(_ handler: @escaping CaptureHandler) throws {
        guard case .device = mode else { throw AudioIOError.noMicrophoneOffline }
        guard !capturing else { return }
        let input = engine.inputNode
        if configuration.voiceProcessing, !input.isVoiceProcessingEnabled {
            // Voice processing must be switched on with the engine stopped; it also switches the
            // output node to VPIO so the player's audio becomes the canceller's reference.
            engine.stop()
            playerEpoch += 1
            do {
                try input.setVoiceProcessingEnabled(true)
                if !configuration.duckOtherAudio {
                    input.voiceProcessingOtherAudioDuckingConfiguration = AVAudioVoiceProcessingOtherAudioDuckingConfiguration(
                        enableAdvancedDucking: false, duckingLevel: .min)
                }
                try startPlayerLocked()
            } catch {
                // Some input devices can't take voice processing. The microphone still opens
                // without it: the pipeline's echo filter is the net, and on speakers the room
                // warns that the mic can hear the interviewer. The engine was stopped for this;
                // leaving it stopped would silence the interviewer along with the microphone.
                log.error("Voice processing couldn't start, so the microphone opens without echo cancellation: \(error.localizedDescription, privacy: .public)")
                try? input.setVoiceProcessingEnabled(false)
                do { try startPlayerLocked() } catch { running = false; throw error }
            }
            publish(.graphRebuilt)
        }
        let format = input.outputFormat(forBus: 0)
        guard format.sampleRate > 0, format.channelCount > 0 else { throw AudioIOError.noInputDevice }
        captureState.withLock {
            resampler = StreamingResampler(inputRate: format.sampleRate, outputRate: 16_000)
            captureHandler = handler
        }
        let ring = self.ring
        let wake = self.wake
        // The tap's buffer holds VPIO's output; with voice processing on, macOS can report several
        // channels, and channel 0 is the processed voice.
        input.installTap(onBus: 0, bufferSize: configuration.tapBufferFrames, format: format) { buffer, _ in
            guard let channel = buffer.floatChannelData?[0] else { return }
            ring.write(channel, count: Int(buffer.frameLength))
            wake.signal()
        }
        capturing = true
        let thread = Thread { [weak self, ring, wake] in
            Self.captureLoop(ring: ring, wake: wake) { [weak self] in
                self?.captureState.withLock { (self?.resampler, self?.captureHandler) } ?? (nil, nil)
            }
        }
        thread.name = "OpenGrind.Capture"
        thread.qualityOfService = .userInteractive
        captureThread = thread
        thread.start()
        log.notice("Capture started: \(format.sampleRate, privacy: .public) Hz, \(format.channelCount, privacy: .public) ch, voice processing \(input.isVoiceProcessingEnabled, privacy: .public)")
    }

    private func startPlayerLocked() throws {
        engine.connect(player, to: engine.mainMixerNode, format: playbackFormat)
        engine.prepare()
        try engine.start()
        player.play()
    }

    private func stopCaptureLocked() {
        guard capturing else { return }
        engine.inputNode.removeTap(onBus: 0)
        capturing = false
        captureThread?.cancel()
        wake.signal()
        captureThread = nil
        captureState.withLock { captureHandler = nil }
    }

    /// Runs on the capture thread until it is cancelled. Holds the `AudioIO` only weakly (through
    /// `state`), so dropping the last reference to it ends capture instead of leaking. Each start
    /// of capture runs a new loop, so its first block is the one after a gap.
    static func captureLoop(
        ring: SampleRingBuffer, wake: DispatchSemaphore,
        state: () -> (StreamingResampler?, CaptureHandler?)
    ) {
        let scratchCount = 8192
        let scratch = UnsafeMutablePointer<Float>.allocate(capacity: scratchCount)
        defer { scratch.deallocate() }
        var first = true
        while !Thread.current.isCancelled {
            _ = wake.wait(timeout: .now() + .milliseconds(100))
            while true {
                let n = ring.read(into: scratch, maxCount: scratchCount)
                guard n > 0 else { break }
                let (resampler, handler) = state()
                guard let resampler, let handler else { continue }
                let block = resampler.process(UnsafeBufferPointer(start: scratch, count: n))
                if !block.isEmpty {
                    handler(block, first)
                    first = false
                }
            }
        }
    }

    /// Samples dropped because the capture thread fell behind (should stay 0).
    public var droppedCaptureSamples: Int { ring.dropped }

    // MARK: - Playback

    /// Identifies the player's current timeline; it changes whenever the timeline restarts.
    public var playbackEpoch: Int { queue.sync { playerEpoch } }

    /// The player's render position in samples at `playbackFormat`'s rate, or nil before the
    /// first render.
    public var playbackSampleTime: Int64? {
        guard let nodeTime = player.lastRenderTime, nodeTime.isSampleTimeValid,
            let playerTime = player.playerTime(forNodeTime: nodeTime)
        else { return nil }
        return playerTime.sampleTime
    }

    /// Where the speaker is on the player's timeline at host time `now` (seconds): the last
    /// render's position, moved on by the host time since it, less the output latency. Between
    /// renders (10 ms or more apart) the position would otherwise stand still and jump.
    func playedSampleTime(atHostSeconds now: Double) -> Double? {
        guard let nodeTime = player.lastRenderTime, nodeTime.isSampleTimeValid,
            let playerTime = player.playerTime(forNodeTime: nodeTime)
        else { return nil }
        var position = Double(playerTime.sampleTime)
        if nodeTime.isHostTimeValid {
            let elapsed = now - AVAudioTime.seconds(forHostTime: nodeTime.hostTime)
            position += min(max(elapsed, -0.05), 0.1) * playbackFormat.sampleRate
        }
        return position - Double(playbackLatencySamples)
    }

    /// Samples between the render position and what is actually coming out of the speaker.
    public var playbackLatencySamples: Int64 {
        guard case .device = mode else { return 0 }
        // Everything downstream of the player: mixer, output node and the device itself. The
        // output node's `presentationLatency` is the device's latency again, not something to add.
        let seconds = player.outputPresentationLatency
        return Int64((seconds * playbackFormat.sampleRate).rounded())
    }

    /// Schedules mono samples (at `playbackFormat`'s rate) to start at `sampleTime` on the
    /// player's timeline. `completion` runs when the player has finished rendering them.
    public func schedule(_ samples: [Float], at sampleTime: Int64, completion: (@Sendable () -> Void)? = nil) {
        guard !samples.isEmpty, let buffer = AVAudioPCMBuffer(pcmFormat: playbackFormat, frameCapacity: AVAudioFrameCount(samples.count)) else { return }
        buffer.frameLength = AVAudioFrameCount(samples.count)
        samples.withUnsafeBufferPointer {
            buffer.floatChannelData![0].update(from: $0.baseAddress!, count: samples.count)
            outputLevel.record($0, at: sampleTime)
        }
        let when = AVAudioTime(sampleTime: sampleTime, atRate: playbackFormat.sampleRate)
        player.scheduleBuffer(buffer, at: when, options: [], completionCallbackType: .dataRendered) { _ in completion?() }
    }

    /// Ramps the player down over `fade` seconds, drops everything scheduled, and restarts the
    /// player on a new timeline (the returned epoch).
    @discardableResult
    public func stopPlayback(fade: TimeInterval = 0.05) async -> Int {
        let steps = 10
        if fade > 0 {
            for step in 1...steps {
                // Equal-power-ish curve: most of the drop happens early, so the cut sounds intentional.
                let x = Float(step) / Float(steps)
                player.volume = (1 - x) * (1 - x)
                try? await Task.sleep(nanoseconds: UInt64(fade / Double(steps) * 1e9))
            }
        }
        return queue.sync {
            player.stop()
            player.volume = 1
            if running { player.play() }
            playerEpoch += 1
            return playerEpoch
        }
    }

    // MARK: - Offline rendering

    /// Renders `frames` of output in offline mode and returns channel 0. For tests and the bench.
    public func renderOffline(frames: Int) throws -> [Float] {
        guard case .offline = mode, let buffer = offlineBuffer else { throw AudioIOError.notOffline }
        var out: [Float] = []
        var remaining = frames
        while remaining > 0 {
            let n = AVAudioFrameCount(min(remaining, Int(buffer.frameCapacity)))
            let status = try engine.renderOffline(n, to: buffer)
            guard status == .success else { throw AudioIOError.render(status.rawValue) }
            out.append(contentsOf: UnsafeBufferPointer(start: buffer.floatChannelData![0], count: Int(buffer.frameLength)))
            remaining -= Int(n)
        }
        return out
    }
}

struct SimulatedStartFailure: Error, LocalizedError {
    var errorDescription: String? { "simulated engine start failure" }
}

public enum AudioIOError: Error, LocalizedError {
    case noInputDevice
    case noMicrophoneOffline
    case notOffline
    case render(Int)

    public var errorDescription: String? {
        switch self {
        case .noInputDevice: "No microphone is available."
        case .noMicrophoneOffline: "The offline audio engine has no microphone."
        case .notOffline: "Offline rendering needs an engine created in offline mode."
        case .render(let status): "Offline render failed (status \(status))."
        }
    }
}
