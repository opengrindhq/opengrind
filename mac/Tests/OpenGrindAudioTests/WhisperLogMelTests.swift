import Foundation
import Testing
@testable import OpenGrindAudio

@Suite struct WhisperLogMelTests {
    let extractor = WhisperLogMel()

    @Test func syntheticSignalMatchesThePythonGenerator() {
        let signal = SmartTurnFixture.signal()
        #expect(signal.count == SmartTurnFixture.signalSampleCount)
        for (index, expected) in zip(SmartTurnFixture.signalSpotIndices, SmartTurnFixture.signalSpotValues) {
            #expect(abs(signal[index] - expected) < 1e-6, "sample \(index)")
        }
    }

    @Test func melFilterBankMatchesTransformers() {
        // Column sums of the [201 × 80] filter bank; catches scale, edge and normalisation mistakes.
        let bins = extractor.frequencyBins
        for m in 0..<80 {
            var sum: Float = 0
            for b in 0..<bins { sum += extractor.melFilters[b * 80 + m] }
            #expect(abs(sum - SmartTurnFixture.melFilterSums[m]) < 1e-6, "filter \(m)")
        }
    }

    @Test func featuresMatchTheWhisperFeatureExtractor() {
        let features = extractor.features(WhisperLogMel.normalize(SmartTurnDetector.window(SmartTurnFixture.signal())))
        #expect(features.count == 80 * 800)
        let frames = 800

        var maxError: Float = 0
        for (k, frame) in SmartTurnFixture.frameIndices.enumerated() {
            for m in 0..<80 {
                maxError = max(maxError, abs(features[m * frames + frame] - SmartTurnFixture.frames[k][m]))
            }
        }
        // Log-mel values are O(1); 1e-4 is ~10 dB below the int8 model's own quantisation noise.
        #expect(maxError < 1e-4, "max abs error on spot frames: \(maxError)")

        var meanError: Float = 0
        for f in 0..<frames {
            var mean: Float = 0
            for m in 0..<80 { mean += features[m * frames + f] }
            meanError = max(meanError, abs(mean / 80 - SmartTurnFixture.frameMeans[f]))
        }
        #expect(meanError < 1e-4, "max abs error on frame means: \(meanError)")
        #expect(abs(features.max()! - SmartTurnFixture.featureMax) < 1e-4)
        #expect(abs(features.reduce(0, +) / Float(features.count) - SmartTurnFixture.featureMean) < 1e-4)
    }

    @Test func windowKeepsTheTailAndPadsAtTheFront() {
        let short: [Float] = [1, 2, 3]
        let padded = SmartTurnDetector.window(short)
        #expect(padded.count == SmartTurnDetector.windowSamples)
        #expect(padded.suffix(3) == [1, 2, 3])
        #expect(padded.prefix(10).allSatisfy { $0 == 0 })

        let long = (0..<(SmartTurnDetector.windowSamples + 500)).map(Float.init)
        let truncated = SmartTurnDetector.window(long)
        #expect(truncated.count == SmartTurnDetector.windowSamples)
        #expect(truncated.first == 500)
        #expect(truncated.last == Float(SmartTurnDetector.windowSamples + 499))
    }

    @Test func normalisationGivesZeroMeanUnitVariance() {
        let samples = (0..<1000).map { Float(sin(Double($0) * 0.1)) * 0.3 + 0.2 }
        let normalised = WhisperLogMel.normalize(samples)
        let mean = normalised.reduce(0, +) / Float(normalised.count)
        let variance = normalised.map { ($0 - mean) * ($0 - mean) }.reduce(0, +) / Float(normalised.count)
        #expect(abs(mean) < 1e-5)
        #expect(abs(variance - 1) < 1e-3)
    }

    @Test func extractingEightSecondsIsFast() {
        let window = SmartTurnDetector.window(SmartTurnFixture.signal())
        _ = extractor.features(window)
        let start = Date()
        for _ in 0..<5 { _ = extractor.features(WhisperLogMel.normalize(window)) }
        let perCall = Date().timeIntervalSince(start) / 5
        // Debug builds included; the point is that features never dominate the ~10 ms model run.
        withinBudget(perCall < 0.05, "\(perCall * 1000) ms per 8 s window")
    }
}
