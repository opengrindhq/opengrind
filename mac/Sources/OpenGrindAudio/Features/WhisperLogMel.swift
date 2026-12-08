import Accelerate
import Foundation

/// Whisper's log-mel front end, as Hugging Face `WhisperFeatureExtractor` computes it.
///
/// Smart Turn v3 is a Whisper-tiny encoder with a classifier head, so its input must match the
/// extractor it was trained with bit-for-bit in spirit: 80 Slaney mel bands from 0–8 kHz,
/// a 400-sample periodic Hann window, hop 160, centred frames with reflect padding, power
/// spectrum, `log10(max(mel, 1e-10))`, the last frame dropped, a floor 8 below the maximum,
/// and finally `(x + 4) / 4`. The optional zero-mean/unit-variance step mirrors `do_normalize=True`.
///
/// The FFT size is 400, which is not a size vDSP's FFT or DFT supports (it needs 2ⁿ·{1,3,5,15}),
/// and zero-padding to 512 would change the bins. The DFT is therefore done as a matrix product
/// against precomputed cosine and sine tables with `vDSP_mmul`, which runs on the AMX units and
/// takes a few milliseconds for 8 s of audio. Verified against the Python reference in
/// `Tests/OpenGrindAudioTests/Fixtures`.
public struct WhisperLogMel: Sendable {
    public let sampleRate = 16_000
    public let fftSize = 400
    public let hopLength = 160
    public let melBands: Int
    /// Bins of the one-sided spectrum (`fftSize / 2 + 1`).
    public var frequencyBins: Int { fftSize / 2 + 1 }

    /// `[frequencyBins × melBands]`, row-major: the transpose of Whisper's `mel_filters`.
    let melFilters: [Float]
    /// `[fftSize × frequencyBins]` row-major cosine and (negated) sine tables, window folded in.
    private let windowedCos: [Float]
    private let windowedSin: [Float]

    public init(melBands: Int = 80) {
        self.melBands = melBands
        let n = 400
        let bins = n / 2 + 1
        // Periodic Hann, as `window_function(400, "hann")` (np.hanning(401)[:-1]).
        let window = (0..<n).map { 0.5 - 0.5 * cos(2 * Double.pi * Double($0) / Double(n)) }
        var cosTable = [Float](repeating: 0, count: n * bins)
        var sinTable = [Float](repeating: 0, count: n * bins)
        for t in 0..<n {
            for k in 0..<bins {
                // Reduce the angle modulo n in integers so large t·k products stay exact.
                let angle = 2 * Double.pi * Double((t * k) % n) / Double(n)
                cosTable[t * bins + k] = Float(window[t] * cos(angle))
                sinTable[t * bins + k] = Float(-window[t] * sin(angle))
            }
        }
        windowedCos = cosTable
        windowedSin = sinTable
        melFilters = Self.slaneyMelFilters(fftSize: n, sampleRate: 16_000, melBands: melBands, maxFrequency: 8_000)
    }

    /// Number of output frames for `sampleCount` samples (centred frames, last one dropped).
    public func frameCount(forSamples sampleCount: Int) -> Int {
        sampleCount / hopLength
    }

    /// Zero-mean, unit-variance normalisation over the whole signal (`do_normalize=True` with no padding mask).
    public static func normalize(_ samples: [Float]) -> [Float] {
        guard !samples.isEmpty else { return samples }
        var mean: Float = 0
        var meanSquare: Float = 0
        vDSP_meanv(samples, 1, &mean, vDSP_Length(samples.count))
        vDSP_measqv(samples, 1, &meanSquare, vDSP_Length(samples.count))
        let variance = max(0, meanSquare - mean * mean)
        var scale = 1 / (variance + 1e-7).squareRoot()
        var offset = -mean * scale
        var out = [Float](repeating: 0, count: samples.count)
        vDSP_vsmsa(samples, 1, &scale, &offset, &out, 1, vDSP_Length(samples.count))
        return out
    }

    /// Log-mel features, `[melBands × frames]` row-major (Whisper's `input_features` layout).
    public func features(_ samples: [Float]) -> [Float] {
        let frames = frameCount(forSamples: samples.count)
        guard frames > 0 else { return [] }
        let bins = frequencyBins
        let half = fftSize / 2

        // Centre padding with reflection: x[-i] = x[i], x[n-1+i] = x[n-1-i].
        let count = samples.count
        var padded = [Float](repeating: 0, count: count + fftSize)
        for i in 0..<half {
            padded[i] = samples[min(count - 1, half - i)]
            padded[half + count + i] = samples[max(0, count - 2 - i)]
        }
        padded.withUnsafeMutableBufferPointer { dst in
            samples.withUnsafeBufferPointer { src in
                (dst.baseAddress! + half).update(from: src.baseAddress!, count: count)
            }
        }

        // Frame matrix [frames × fftSize]; frames overlap, so copy rather than stride.
        var frameMatrix = [Float](repeating: 0, count: frames * fftSize)
        padded.withUnsafeBufferPointer { src in
            frameMatrix.withUnsafeMutableBufferPointer { dst in
                for f in 0..<frames {
                    (dst.baseAddress! + f * fftSize).update(from: src.baseAddress! + f * hopLength, count: fftSize)
                }
            }
        }

        // Real and imaginary parts: [frames × fftSize] · [fftSize × bins].
        var real = [Float](repeating: 0, count: frames * bins)
        var imag = [Float](repeating: 0, count: frames * bins)
        vDSP_mmul(frameMatrix, 1, windowedCos, 1, &real, 1, vDSP_Length(frames), vDSP_Length(bins), vDSP_Length(fftSize))
        vDSP_mmul(frameMatrix, 1, windowedSin, 1, &imag, 1, vDSP_Length(frames), vDSP_Length(bins), vDSP_Length(fftSize))

        // Power spectrum: re·re + im·im.
        var power = [Float](repeating: 0, count: frames * bins)
        vDSP_vmma(real, 1, real, 1, imag, 1, imag, 1, &power, 1, vDSP_Length(frames * bins))

        // Mel energies [frames × melBands], then transposed to Whisper's [melBands × frames].
        var melByFrame = [Float](repeating: 0, count: frames * melBands)
        vDSP_mmul(power, 1, melFilters, 1, &melByFrame, 1, vDSP_Length(frames), vDSP_Length(melBands), vDSP_Length(bins))
        var mel = [Float](repeating: 0, count: melBands * frames)
        vDSP_mtrans(melByFrame, 1, &mel, 1, vDSP_Length(melBands), vDSP_Length(frames))

        // log10(max(mel, 1e-10)), then floor at max − 8, then (x + 4) / 4.
        var floorValue: Float = 1e-10
        vDSP_vthr(mel, 1, &floorValue, &mel, 1, vDSP_Length(mel.count))
        var n32 = Int32(mel.count)
        vvlog10f(&mel, mel, &n32)
        var maxValue: Float = 0
        vDSP_maxv(mel, 1, &maxValue, vDSP_Length(mel.count))
        var lower = maxValue - 8
        vDSP_vthr(mel, 1, &lower, &mel, 1, vDSP_Length(mel.count))
        var scale: Float = 0.25
        var offset: Float = 1
        vDSP_vsmsa(mel, 1, &scale, &offset, &mel, 1, vDSP_Length(mel.count))
        return mel
    }

    // MARK: - Mel filter bank

    /// Slaney-scale triangular filters with Slaney area normalisation, `[bins × melBands]` row-major.
    /// A direct port of `transformers.audio_utils.mel_filter_bank(norm="slaney", mel_scale="slaney")`.
    static func slaneyMelFilters(fftSize: Int, sampleRate: Int, melBands: Int, maxFrequency: Double) -> [Float] {
        let bins = fftSize / 2 + 1
        let melMin = hertzToMel(0)
        let melMax = hertzToMel(maxFrequency)
        let filterFrequencies = (0..<(melBands + 2)).map { i in
            melToHertz(melMin + (melMax - melMin) * Double(i) / Double(melBands + 1))
        }
        let fftFrequencies = (0..<bins).map { Double($0) * Double(sampleRate / 2) / Double(bins - 1) }
        var filters = [Float](repeating: 0, count: bins * melBands)
        for m in 0..<melBands {
            let lower = filterFrequencies[m]
            let centre = filterFrequencies[m + 1]
            let upper = filterFrequencies[m + 2]
            let norm = 2 / (upper - lower)
            for b in 0..<bins {
                let f = fftFrequencies[b]
                let down = (f - lower) / (centre - lower)
                let up = (upper - f) / (upper - centre)
                filters[b * melBands + m] = Float(max(0, min(down, up)) * norm)
            }
        }
        return filters
    }

    static func hertzToMel(_ frequency: Double) -> Double {
        let minLogHertz = 1000.0, minLogMel = 15.0, logStep = 27.0 / log(6.4)
        return frequency >= minLogHertz
            ? minLogMel + log(frequency / minLogHertz) * logStep
            : 3.0 * frequency / 200.0
    }

    static func melToHertz(_ mel: Double) -> Double {
        let minLogHertz = 1000.0, minLogMel = 15.0, logStep = log(6.4) / 27.0
        return mel >= minLogMel
            ? minLogHertz * exp(logStep * (mel - minLogMel))
            : 200.0 * mel / 3.0
    }
}
