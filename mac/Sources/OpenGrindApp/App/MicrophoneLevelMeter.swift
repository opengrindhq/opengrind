import Foundation
import Observation
import OpenGrindAudio
import OpenGrindSession

/// The "say something" level meter on the first-run and setup screens.
///
/// A plain input tap (`MicrophoneTap`), deliberately not the interview's `AudioIO`: the meter only
/// needs a level, and voice processing (echo cancellation) would duck other audio and build a
/// VPIO graph for nothing. It opens the microphone **only when `start()` is called**, which the
/// views do from a button, never on appear: a screen that silently opens the microphone is
/// creepy, and automated launches (`--demo`) must never touch it.
@MainActor @Observable
final class MicrophoneLevelMeter {
    /// 0…1, smoothed for display.
    private(set) var level: Double = 0
    private(set) var isRunning = false
    private(set) var problem: String?

    @ObservationIgnored private var microphone: MicrophoneTap?
    /// Bumped by every start and stop; a start that finishes after a stop closes again.
    @ObservationIgnored private var generation = 0

    /// Asks for permission if it hasn't been decided, then starts metering. The microphone opens
    /// off the main thread (a Bluetooth input can take seconds) and survives device changes.
    func start() async {
        guard !isRunning, microphone == nil else { return }
        generation += 1
        let generation = generation
        problem = nil
        if let refusal = await MicrophonePermission.problem() {
            problem = refusal
            return
        }
        guard generation == self.generation else { return }
        let microphone = MicrophoneTap()
        self.microphone = microphone
        do {
            try await microphone.start(
                onBlock: { [weak self] block, _ in
                    let rms = Self.rms(block)
                    Task { @MainActor in self?.receive(rms: rms) }
                },
                onProblem: { [weak self] message in
                    Task { @MainActor in self?.lost(message, generation: generation) }
                })
        } catch {
            guard generation == self.generation else { return }
            self.microphone = nil
            problem = "The microphone couldn't start: \(error.localizedDescription)"
            return
        }
        // Stopped, or the screen went away, while it was opening.
        guard generation == self.generation else {
            microphone.stop()
            return
        }
        isRunning = true
    }

    func stop() {
        generation += 1
        microphone?.stop()
        microphone = nil
        isRunning = false
        level = 0
    }

    private func lost(_ message: String, generation: Int) {
        guard generation == self.generation else { return }
        stop()
        problem = message
    }

    private func receive(rms: Float) {
        guard isRunning else { return }
        level = Self.smoothed(previous: level, new: Self.normalizedLevel(rms: rms))
    }

    nonisolated static func rms(_ block: [Float]) -> Float {
        guard !block.isEmpty else { return 0 }
        var sum: Float = 0
        for sample in block { sum += sample * sample }
        return (sum / Float(block.count)).squareRoot()
    }

    /// Maps RMS to 0…1 on a dB scale: −60 dBFS (a quiet room) is empty, −12 dBFS (speaking
    /// close to the microphone) is full. A linear scale would sit near zero for normal speech.
    nonisolated static func normalizedLevel(rms: Float) -> Double {
        let db = 20 * log10(Double(max(rms, 1e-7)))
        return min(1, max(0, (db + 60) / 48))
    }

    /// Fast attack, slow release, like a hardware meter: it jumps up with a syllable and
    /// falls back over a few hundred milliseconds instead of flickering.
    nonisolated static func smoothed(previous: Double, new: Double) -> Double {
        new >= previous ? new : max(new, previous * 0.8)
    }
}
