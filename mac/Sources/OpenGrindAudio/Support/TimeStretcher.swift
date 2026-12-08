import Foundation

/// Plays a continuous mono stream faster or slower without changing its pitch, in pieces.
///
/// WSOLA (waveform-similarity overlap-add): the output is built from 30 ms Hann-windowed frames
/// laid every 15 ms. Each frame is read from the input near where the speed puts it, shifted by up
/// to 7.5 ms to the place whose waveform best continues the frame before it (normalised
/// cross-correlation), so the overlaps add in phase and the voice's pitch period is kept. 7.5 ms is
/// half the longest pitch period of a low voice.
///
/// Fed in any block sizes, it gives exactly what one call with the whole signal gives: a frame is
/// only taken once all the input it may need has arrived, and output is returned once no later
/// frame can touch it. `flush()` ends the stream: it takes the last frames, with silence past the
/// end, and returns the rest, so the whole output is `input / speed` samples long, rounded.
///
/// A speed of 1 is a pass-through: the samples come back untouched. A changeable stretcher (`setSpeed`) never passes
/// through: its speed may change between any two frames, and the frames after the change are read at the new pace.
///
/// Not thread-safe; each stream owns one instance.
public final class TimeStretcher {
    /// Output pace as a multiple of the input's: 0.85 makes speech last 1/0.85 as long.
    public private(set) var speed: Double
    private let changeable: Bool
    private let frame: Int
    private let hop: Int
    private let tolerance: Int
    private let window: [Float]

    /// Input not yet needed by any later frame is dropped; `inputBase` is the stream index of `input[0]`.
    private var input: [Float] = []
    private var inputBase = 0
    private var inputCount = 0
    /// The next frame's number, and where in the input the last one was read.
    private var frameIndex = 0
    private var previous: Int?
    /// Where the pace last changed: the frame, and where in the input it was read. Later frames are read from there at `speed`.
    private var anchorFrame = 0
    private var anchorInput = 0.0
    /// Overlap-added output and the window weight under each sample, from stream index `outputBase`.
    private var output: [Float] = []
    private var weight: [Float] = []
    private var outputBase = 0

    /// - Parameter changeable: whether `setSpeed` may change the pace mid-stream.
    public init(speed: Double, sampleRate: Double, changeable: Bool = false) {
        precondition(speed > 0, "a speed must be positive")
        self.speed = speed
        self.changeable = changeable
        let length = max(16, Int(sampleRate * 0.03) / 2 * 2)
        frame = length
        hop = length / 2
        tolerance = max(1, Int(sampleRate * 0.0075))
        // A periodic Hann window: at half-frame hops the overlapping windows add up to exactly 1.
        window = (0..<length).map { Float(0.5 - 0.5 * cos(2 * Double.pi * Double($0) / Double(length))) }
    }

    public var isPassThrough: Bool { !changeable && speed == 1 }

    /// A new pace from the next frame on: what is already stretched stays as it is. Only a changeable stretcher.
    public func setSpeed(_ newSpeed: Double) {
        precondition(changeable, "a stretcher made with a fixed speed")
        precondition(newSpeed > 0, "a speed must be positive")
        guard newSpeed != speed else { return }
        anchorInput = exactNominal(frameIndex)
        anchorFrame = frameIndex
        speed = newSpeed
    }

    /// Stretches the next block of the stream.
    public func process(_ samples: [Float]) -> [Float] {
        if isPassThrough { return samples }
        input += samples
        inputCount += samples.count
        while let position = nextFrame(final: false) { add(position) }
        return emit(upTo: frameIndex * hop)
    }

    /// Ends the stream: returns the rest of the output and resets, ready for a new stream.
    public func flush() -> [Float] {
        if isPassThrough { return [] }
        // Silence past the end, as far as the last frames and their search can read.
        input += [Float](repeating: 0, count: frame + hop + tolerance)
        while let position = nextFrame(final: true) { add(position) }
        let target = Int((Double(anchorFrame * hop) + (Double(inputCount) - anchorInput) / speed).rounded())
        let emitted = outputBase
        var tail = emit(upTo: min(target, outputBase + output.count))
        if emitted + tail.count < target { tail += [Float](repeating: 0, count: target - emitted - tail.count) }
        input = []
        inputBase = 0
        inputCount = 0
        frameIndex = 0
        previous = nil
        anchorFrame = 0
        anchorInput = 0
        output = []
        weight = []
        outputBase = 0
        return tail
    }

    /// One-shot stretching of a whole signal.
    public static func stretch(_ samples: [Float], speed: Double, sampleRate: Double) -> [Float] {
        let stretcher = TimeStretcher(speed: speed, sampleRate: sampleRate)
        return stretcher.process(samples) + stretcher.flush()
    }

    // MARK: - Frames

    private func exactNominal(_ index: Int) -> Double {
        anchorInput + Double(index - anchorFrame) * Double(hop) * speed
    }

    private func nominal(_ index: Int) -> Int {
        Int(exactNominal(index).rounded())
    }

    /// Where the next frame is read from, or nil while the input it may need hasn't all arrived
    /// (`final`: past the end of the stream).
    private func nextFrame(final: Bool) -> Int? {
        let centre = nominal(frameIndex)
        if final {
            guard centre < inputCount else { return nil }
        } else {
            guard centre + tolerance + frame <= inputCount else { return nil }
            if let previous, previous + hop + frame > inputCount { return nil }
        }
        guard let previous else { return centre }
        // The frame that would naturally follow the last one: the next frame should sound like it.
        let template = previous + hop - inputBase
        let low = max(0, centre - tolerance), high = centre + tolerance
        let length = frame
        return input.withUnsafeBufferPointer { x in
            // Every other sample: half the work, and speech has little above a quarter of the rate.
            func score(_ candidate: Int) -> Float {
                let start = candidate - inputBase
                var dot: Float = 0
                var energy: Float = 0
                var n = 0
                while n < length {
                    let value = x[start + n]
                    dot += value * x[template + n]
                    energy += value * value
                    n += 2
                }
                return dot / (energy + 1e-9).squareRoot()
            }
            // Every other place first, then the two beside the best of those.
            var best = low
            var bestScore = -Float.infinity
            for candidate in stride(from: low, through: high, by: 2) {
                let value = score(candidate)
                if value > bestScore { (best, bestScore) = (candidate, value) }
            }
            for candidate in [best - 1, best + 1] where candidate >= low && candidate <= high {
                let value = score(candidate)
                if value > bestScore { (best, bestScore) = (candidate, value) }
            }
            return best
        }
    }

    private func add(_ position: Int) {
        let start = frameIndex * hop - outputBase
        let needed = start + frame
        if output.count < needed {
            output += [Float](repeating: 0, count: needed - output.count)
            weight += [Float](repeating: 0, count: needed - weight.count)
        }
        let from = position - inputBase
        for n in 0..<frame {
            // The first frame starts at full height: no frame before it to fade in against, and a stream that starts
            // mid-wave would otherwise begin with a jump from 0.
            let w = frameIndex == 0 && n < hop ? 1 : window[n]
            output[start + n] += w * input[from + n]
            weight[start + n] += w
        }
        previous = position
        frameIndex += 1
        // Nothing before the next frame's earliest read is needed again.
        let keep = min(position + hop, nominal(frameIndex) - tolerance)
        if keep > inputBase {
            let drop = min(keep - inputBase, input.count)
            input.removeFirst(drop)
            inputBase += drop
        }
    }

    /// Returns the finished output before stream index `end`, divided by the window weight under it.
    private func emit(upTo end: Int) -> [Float] {
        let count = min(max(0, end - outputBase), output.count)
        guard count > 0 else { return [] }
        var result = [Float](repeating: 0, count: count)
        for i in 0..<count where weight[i] > 1e-6 {
            result[i] = output[i] / weight[i]
        }
        output.removeFirst(count)
        weight.removeFirst(count)
        outputBase += count
        return result
    }
}
