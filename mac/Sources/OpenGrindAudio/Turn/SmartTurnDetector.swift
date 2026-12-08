@preconcurrency import CoreML
import Foundation

/// Smart Turn v3.2: the probability that a speaker has finished their turn, from the audio alone.
///
/// The model is Whisper-tiny's encoder plus a linear head, in fp32, run by Core ML.
/// It ships inside the app, converted from the published ONNX file by
/// `tools/smart-turn-coreml/convert.py`, so there is nothing to download. Preprocessing follows
/// pipecat-ai/smart-turn `inference.py` exactly: the last 8 s of 16 kHz audio, zero-padded at the
/// *front* when shorter, normalised to zero mean and unit variance over the whole 8 s window
/// (padding included), then Whisper log-mel features `[1, 80, 800]`. The output is already a
/// sigmoid probability.
public actor SmartTurnDetector {
    public static let sampleRate = 16_000
    public static let windowSamples = 8 * 16_000
    /// Feature frames in the window: the model's input is fixed at `[1, 80, 800]`.
    public static let frames = 800

    /// The compiled model in this module's resources.
    public static var bundledModelURL: URL? {
        Bundle.module.url(forResource: "smart-turn-v3.2", withExtension: "mlmodelc", subdirectory: "SmartTurn")
    }

    public struct Prediction: Sendable, Equatable {
        /// Probability that the turn is complete, 0…1.
        public var probability: Double
        /// Time spent computing features.
        public var featureSeconds: Double
        /// Time spent in Core ML.
        public var inferenceSeconds: Double
    }

    public enum Failure: Error, LocalizedError {
        case runtime(String)
        public var errorDescription: String? {
            switch self {
            case .runtime(let message): "Smart Turn: \(message)"
            }
        }
    }

    private let model: MLModel
    private let input: MLMultiArray
    private let extractor = WhisperLogMel(melBands: 80)

    /// Loads the model.
    ///
    /// - Parameter computeUnits: `.all` lets Core ML place it; for this fp32 model that is the GPU
    ///   (the Neural Engine runs only fp16), measured 2.3 ms against 6.1 ms on the CPU, and it held
    ///   up best with the CPU or the GPU busy. fp16, which the Neural Engine would take, changed
    ///   decisions, so it isn't used.
    public init(modelURL: URL? = SmartTurnDetector.bundledModelURL, computeUnits: MLComputeUnits = .all) throws {
        guard let modelURL else { throw Failure.runtime("the model isn't in the app") }
        do {
            let configuration = MLModelConfiguration()
            configuration.computeUnits = computeUnits
            model = try MLModel(contentsOf: modelURL, configuration: configuration)
            input = try MLMultiArray(shape: [1, 80, NSNumber(value: Self.frames)], dataType: .float32)
        } catch {
            throw Failure.runtime("couldn't load \(modelURL.lastPathComponent): \(error.localizedDescription)")
        }
        guard input.strides.map(\.intValue) == [80 * Self.frames, Self.frames, 1] else {
            throw Failure.runtime("the input array isn't contiguous")
        }
    }

    /// The 8 s window the model sees: the tail of `samples`, left-padded with zeros.
    public static func window(_ samples: [Float]) -> [Float] {
        if samples.count >= windowSamples { return Array(samples.suffix(windowSamples)) }
        return [Float](repeating: 0, count: windowSamples - samples.count) + samples
    }

    /// Scores the turn so far. Pass the whole turn (or at least its last 8 s), ending at the pause.
    public func predict(_ samples: [Float]) throws -> Prediction {
        let start = DispatchTime.now().uptimeNanoseconds
        let features = extractor.features(WhisperLogMel.normalize(Self.window(samples)))
        let featuresDone = DispatchTime.now().uptimeNanoseconds
        let probability = try run(features: features)
        let end = DispatchTime.now().uptimeNanoseconds
        return Prediction(
            probability: probability,
            featureSeconds: Double(featuresDone - start) / 1e9,
            inferenceSeconds: Double(end - featuresDone) / 1e9
        )
    }

    /// Runs the model on precomputed `[80 × 800]` features, mel band major.
    public func run(features: [Float]) throws -> Double {
        guard features.count == 80 * Self.frames else {
            throw Failure.runtime("expected \(80 * Self.frames) feature values, got \(features.count)")
        }
        do {
            // The array is contiguous and row-major in the input's own shape, so one copy fills it.
            features.withUnsafeBytes { source in
                input.withUnsafeMutableBytes { destination, _ in destination.copyMemory(from: source) }
            }
            let output = try model.prediction(from: MLDictionaryFeatureProvider(dictionary: ["input_features": input]))
            guard let logits = output.featureValue(for: "logits")?.multiArrayValue, logits.count > 0 else {
                throw Failure.runtime("no output")
            }
            return logits[0].doubleValue
        } catch let failure as Failure {
            throw failure
        } catch {
            throw Failure.runtime(error.localizedDescription)
        }
    }
}
