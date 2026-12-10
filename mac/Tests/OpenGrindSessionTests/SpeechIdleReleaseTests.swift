import Foundation
import Synchronization
import Testing
@testable import OpenGrindSession

@Suite("Speech idle release")
struct SpeechIdleReleaseTests {
    final class Releases: Sendable {
        private let count = Mutex(0)
        var value: Int { count.withLock { $0 } }
        func add() { count.withLock { $0 += 1 } }
    }

    let releases = Releases()

    func idle(after delay: Duration = .milliseconds(20)) -> SpeechIdleRelease {
        let idle = SpeechIdleRelease(after: delay)
        let releases = releases
        idle.setRelease { releases.add() }
        return idle
    }

    @Test func releasesOnceTheLastHoldGoes() async throws {
        let idle = idle()
        let first = idle.hold()
        let second = idle.hold()
        first.release()
        await settle(80) // quiet: one hold is still out, so nothing may be released
        #expect(releases.value == 0)
        #expect(!idle.isIdle)
        second.release()
        try await eventually("the release") { releases.value == 1 }
        #expect(idle.isIdle)
    }

    @Test func aNewHoldStopsAPendingRelease() async {
        let idle = idle()
        idle.hold().release()
        let again = idle.hold()
        await settle(80) // quiet: the new hold must stop the pending release
        #expect(releases.value == 0)
        again.release()
    }

    @Test func aHoldReleasedTwiceCountsOnce() async throws {
        let idle = idle()
        let first = idle.hold()
        let second = idle.hold()
        first.release()
        first.release()
        await settle(80) // quiet: the second hold is still out, so nothing may be released
        #expect(releases.value == 0)
        second.release()
        try await eventually("the release") { releases.value == 1 }
        #expect(idle.isIdle)
    }

    @Test func aTouchWithoutAHoldStartsTheClock() async throws {
        let idle = idle()
        idle.touch()
        try await eventually("the release") { releases.value == 1 }
        #expect(idle.isIdle)
    }

    @Test func aTouchWhileHeldChangesNothing() async {
        let idle = idle()
        let hold = idle.hold()
        idle.touch()
        await settle(80) // quiet: a touch while held must not release
        #expect(releases.value == 0)
        hold.release()
    }

    @Test func nothingIsReleasedBeforeTheDelay() async {
        let idle = idle(after: .seconds(60))
        idle.touch()
        await settle(80) // quiet: nothing may be released before the delay
        #expect(releases.value == 0)
    }
}
