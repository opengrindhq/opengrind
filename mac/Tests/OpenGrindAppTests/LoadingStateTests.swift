import Foundation
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// The loading states: the skeleton's sweep and the orb's breath keep their timing, and a session connecting says how far it has got
/// from the rows it really has.
@Suite("Loading states")
struct LoadingStateTests {
    @Test func theSweepCrossesOncePerPeriodEasedAtBothEnds() {
        #expect(LoadingTiming.sweepPhase(at: 0) == -1)
        #expect(abs(LoadingTiming.sweepPhase(at: LoadingTiming.sweep / 2)) < 1e-9)
        #expect(LoadingTiming.sweepPhase(at: LoadingTiming.sweep * 0.999) > 0.99)
        #expect(abs(LoadingTiming.sweepPhase(at: LoadingTiming.sweep * 3.25) - LoadingTiming.sweepPhase(at: LoadingTiming.sweep * 0.25)) < 1e-9)
        // Eased: slower near the ends than through the middle.
        let start = LoadingTiming.sweepPhase(at: 0.05) - LoadingTiming.sweepPhase(at: 0)
        let middle = LoadingTiming.sweepPhase(at: 0.75) - LoadingTiming.sweepPhase(at: 0.7)
        #expect(start < middle)
    }

    @Test func theOrbBreathesInAndOutOncePerBreath() {
        #expect(LoadingTiming.breathLevel(at: 0) < 1e-9)
        #expect(abs(LoadingTiming.breathLevel(at: LoadingTiming.breath / 2) - 1) < 1e-9)
        #expect(LoadingTiming.breathLevel(at: LoadingTiming.breath) < 1e-9)
    }

    @Test func connectingCountsTheRowsThatApplyAtTheOneRunning() {
        let rows = [
            ConnectingRow(kind: .speech, state: .skipped("Not needed in text mode")),
            ConnectingRow(kind: .claude, state: .running, modelsName: "OpenGrind plan"),
            ConnectingRow(kind: .runner, state: .pending),
        ]
        #expect(ConnectingRow.stepLine(rows) == "Step 1 of 2 · OpenGrind plan")
        let later = [
            ConnectingRow(kind: .speech, state: .done),
            ConnectingRow(kind: .claude, state: .done),
            ConnectingRow(kind: .runner, state: .running),
        ]
        #expect(ConnectingRow.stepLine(later) == "Step 3 of 3 · Code runner")
        #expect(ConnectingRow.stepLine(later.map { ConnectingRow(kind: $0.kind, state: .done) }) == nil)
    }

    @Test func speechShowsItsPartsAndClockOnlyOnceItHasRunAWhile() {
        let running = ConnectingRow(kind: .speech, state: .running)
        #expect(!ConnectingRow.showsParts(running, elapsed: 1.9))
        #expect(ConnectingRow.showsParts(running, elapsed: ConnectingRow.partsAfter))
        #expect(!ConnectingRow.showsParts(ConnectingRow(kind: .speech, state: .done), elapsed: 30))
        #expect(!ConnectingRow.showsParts(ConnectingRow(kind: .claude, state: .running), elapsed: 30))
        #expect(ConnectingRow.elapsedText(0) == "0:00")
        #expect(ConnectingRow.elapsedText(7.9) == "0:07")
        #expect(ConnectingRow.elapsedText(75) == "1:15")
    }

    @Test func speechPartsFollowTheirStepsAndLeaveOutSkippedOnes() {
        var progress = PreparationProgress(mode: .voice)
        progress[.speechModels] = .done("Parakeet")
        progress[.voice] = .running(fraction: nil)
        progress[.phrases] = .running(fraction: 0.425)
        let parts = ConnectingRow.speechParts(for: progress)
        #expect(parts.map(\.step) == [.speechModels, .voice, .phrases, .microphone])
        #expect(parts.map(\.state) == [.done, .running, .running, .pending])
        #expect(parts.map(\.percent) == [nil, nil, 42, nil])
        #expect(parts[0].title == "Loading the speech models")
        progress[.voice] = .skipped("Supplied")
        #expect(ConnectingRow.speechParts(for: progress).map(\.step) == [.speechModels, .phrases, .microphone])
        #expect(ConnectingRow.speechParts(for: PreparationProgress(mode: .text)).isEmpty)
    }
}
