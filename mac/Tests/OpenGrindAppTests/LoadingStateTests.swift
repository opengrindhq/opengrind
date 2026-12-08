import Foundation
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
}
