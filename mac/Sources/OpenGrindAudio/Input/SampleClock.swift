import Foundation

/// Maps sample indices of the 16 kHz stream to the engine's clock.
///
/// The microphone delivers blocks late and with jitter, never early, so each observation
/// "sample *n* had been captured by time *t*" bounds the stream's origin from above:
/// origin ≤ t − n/rate. The best estimate is the smallest such bound over recent blocks. Keeping
/// only a window of recent observations lets the estimate follow slow drift between the audio
/// device's crystal and the system clock (tens of ppm, ~0.1 s over a 45-minute interview).
struct SampleClock: Sendable {
    let sampleRate: Double
    private var bounds: [(time: Double, origin: Double)] = []
    private let window: Double
    private(set) var origin: Double?

    init(sampleRate: Double = 16_000, window: TimeInterval = 10) {
        self.sampleRate = sampleRate
        self.window = window
    }

    /// The first `sampleCount` samples had all been captured by `time`.
    mutating func observe(sampleCount: Int, at time: TimeInterval) {
        bounds.append((time, time - Double(sampleCount) / sampleRate))
        if let first = bounds.first, time - first.time > window {
            bounds.removeAll { time - $0.time > window }
        }
        origin = bounds.map(\.origin).min()
    }

    /// Capture stopped and started again (a device change). The sample count carries on but
    /// skips the gap, so every bound from before it is too early by the gap and, being the
    /// minimum, would win for a whole window: a breath pause would read as seconds of silence.
    mutating func restart() {
        bounds.removeAll()
        origin = nil
    }

    /// Engine time at which `sample` was captured.
    func time(ofSample sample: Int) -> TimeInterval {
        (origin ?? 0) + Double(sample) / sampleRate
    }
}
