@preconcurrency import AVFoundation
import Foundation
import OSLog

private let log = Logger(subsystem: "OpenGrind", category: "MicrophoneTap")

/// The default microphone through a plain `AVAudioEngine` input tap, with no voice processing:
/// the setup screen's level meter and Add a voice's recorder. The interview uses `AudioIO`.
///
/// A plain engine stops for good on any device change (plugging in a microphone, connecting
/// AirPods, picking another input), and opening the input can take seconds with Bluetooth
/// devices. So every engine call runs on a private queue, never the caller's thread, and a
/// configuration change builds a fresh engine on whatever the default input is now. A restart
/// that fails is tried again a few times, then reported.
public final class MicrophoneTap: @unchecked Sendable {
    /// Mono blocks and their sample rate, on an audio thread. The rate can change after a device
    /// change.
    public typealias BlockHandler = @Sendable (_ block: [Float], _ sampleRate: Double) -> Void
    /// The microphone stopped and couldn't come back.
    public typealias ProblemHandler = @Sendable (_ message: String) -> Void

    public enum Failure: Error, LocalizedError {
        case noMicrophone
        public var errorDescription: String? { "no microphone was found" }
    }

    /// Waits before each restart attempt after a device change; then it gives up and reports.
    static let restartDelays: [TimeInterval] = [0, 0.3, 1, 3]

    private let queue = DispatchQueue(label: "OpenGrind.MicrophoneTap", qos: .userInitiated)
    private let bufferSize: AVAudioFrameCount
    // Touched only on `queue`.
    private var engine: AVAudioEngine?
    private var observer: NSObjectProtocol?
    private var onBlock: BlockHandler?
    private var onProblem: ProblemHandler?
    /// Bumped by every start and stop; a restart scheduled for an older one does nothing.
    private var generation = 0

    public init(bufferSize: AVAudioFrameCount = 2048) {
        self.bufferSize = bufferSize
    }

    deinit {
        if let observer { NotificationCenter.default.removeObserver(observer) }
        engine?.inputNode.removeTap(onBus: 0)
        engine?.stop()
    }

    /// Opens the microphone. Returns once it is delivering, or throws.
    public func start(onBlock: @escaping BlockHandler, onProblem: @escaping ProblemHandler = { _ in }) async throws {
        try await withCheckedThrowingContinuation { (continuation: CheckedContinuation<Void, Error>) in
            queue.async {
                self.generation += 1
                self.onBlock = onBlock
                self.onProblem = onProblem
                do {
                    try self.openLocked()
                    continuation.resume()
                } catch {
                    self.closeLocked()
                    continuation.resume(throwing: error)
                }
            }
        }
    }

    /// Closes the microphone. Synchronous, so a caller can open another input right after.
    public func stop() {
        queue.sync {
            generation += 1
            onBlock = nil
            onProblem = nil
            closeLocked()
        }
    }

    public var isRunning: Bool { queue.sync { engine?.isRunning ?? false } }

    // MARK: - On the queue

    private func openLocked() throws {
        closeLocked()
        // A fresh engine each time: one that has seen a device change can keep the old device.
        let engine = AVAudioEngine()
        let input = engine.inputNode
        let format = input.outputFormat(forBus: 0)
        guard format.sampleRate > 0, format.channelCount > 0 else { throw Failure.noMicrophone }
        let rate = format.sampleRate
        let deliver = onBlock
        input.installTap(onBus: 0, bufferSize: bufferSize, format: format) { buffer, _ in
            guard let deliver, let block = Self.mono(buffer) else { return }
            deliver(block, rate)
        }
        do {
            try engine.start()
        } catch {
            input.removeTap(onBus: 0)
            throw error
        }
        self.engine = engine
        observer = NotificationCenter.default.addObserver(
            forName: .AVAudioEngineConfigurationChange, object: engine, queue: nil
        ) { [weak self] _ in
            guard let self else { return }
            self.queue.async { self.restartLocked(attempt: 0, generation: self.generation) }
        }
        log.notice("Microphone open: \(rate, privacy: .public) Hz, \(format.channelCount, privacy: .public) ch")
    }

    private func closeLocked() {
        if let observer { NotificationCenter.default.removeObserver(observer) }
        observer = nil
        engine?.inputNode.removeTap(onBus: 0)
        engine?.stop()
        engine = nil
    }

    private func restartLocked(attempt: Int, generation: Int) {
        guard generation == self.generation, onBlock != nil else { return }
        // A change stops the engine. One still running was already rebuilt for this change
        // (several notifications can arrive for one).
        if attempt == 0, let engine, engine.isRunning { return }
        do {
            try openLocked()
            if attempt > 0 { log.notice("Microphone back after \(attempt, privacy: .public) failed attempts") }
        } catch {
            closeLocked()
            let next = attempt + 1
            guard next < Self.restartDelays.count else {
                log.error("Microphone couldn't restart: \(error.localizedDescription, privacy: .public)")
                onProblem?("The microphone stopped after an audio device change: \(error.localizedDescription)")
                return
            }
            queue.asyncAfter(deadline: .now() + Self.restartDelays[next]) { [weak self] in
                self?.restartLocked(attempt: next, generation: generation)
            }
        }
    }

    /// The buffer's channels averaged into one.
    static func mono(_ buffer: AVAudioPCMBuffer) -> [Float]? {
        guard let channels = buffer.floatChannelData, buffer.frameLength > 0 else { return nil }
        let count = Int(buffer.frameLength)
        let channelCount = Int(buffer.format.channelCount)
        if channelCount == 1 { return Array(UnsafeBufferPointer(start: channels[0], count: count)) }
        var mono = [Float](repeating: 0, count: count)
        let scale = 1 / Float(channelCount)
        for c in 0..<channelCount {
            let channel = channels[c]
            for i in 0..<count { mono[i] += channel[i] * scale }
        }
        return mono
    }
}
