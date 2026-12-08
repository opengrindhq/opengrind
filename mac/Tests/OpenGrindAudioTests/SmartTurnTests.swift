import CoreML
import Foundation
import Testing
@testable import OpenGrindAudio

/// Smart Turn ships in the app, so these run on every `swift test`, with no download.
@Suite struct SmartTurnTests {
    @Test(arguments: [MLComputeUnits.all, .cpuOnly])
    func matchesThePythonReference(units: MLComputeUnits) async throws {
        let detector = try SmartTurnDetector(computeUnits: units)
        let prediction = try await detector.predict(SmartTurnFixture.signal())
        // The fixture's score is ONNX Runtime's on the published file; the Core ML conversion
        // matched it to 1e-7 on the CPU and the GPU when it was made.
        #expect(abs(prediction.probability - Double(SmartTurnFixture.probabilityFP32)) < 1e-4,
                "Core ML \(prediction.probability) vs ONNX Runtime \(SmartTurnFixture.probabilityFP32)")
    }

    @Test func theManagerHandsOutOneWarmDetector() async throws {
        let manager = ModelManager()
        let first = try await manager.smartTurn()
        let second = try await manager.smartTurn()
        #expect(first === second)
        let score = try await first.predict([Float](repeating: 0, count: 16_000)).probability
        #expect((0...1).contains(score))
    }

    @Test func refusesFeaturesOfTheWrongSize() async throws {
        let detector = try SmartTurnDetector()
        await #expect(throws: SmartTurnDetector.Failure.self) { try await detector.run(features: [Float](repeating: 0, count: 80 * 799)) }
    }
}
