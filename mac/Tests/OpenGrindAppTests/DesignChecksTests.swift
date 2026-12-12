import OpenGrindDossier
import Testing
@testable import OpenGrindApp

@Suite("A story question's checkpoints at Finish")
struct DesignChecksTests {
    let checkpoints = [
        SystemDesignStory.Practice.Checkpoint(id: "burst", case: "A sudden burst of views.", passes: "Counts stay right.",
                                              steps: ["memory"], hints: ["Where do the views wait?", "Add them up in memory first."]),
        SystemDesignStory.Practice.Checkpoint(id: "late", case: "A view arrives late.", passes: "It lands in its own minute."),
    ]

    @Test("ticking counts the cases that pass, and ticking again takes one back")
    func ticks() {
        var checks = DesignChecks()
        #expect(checks.summary(of: checkpoints) == "Tick each case your board handles")
        checks.toggle("burst")
        #expect(checks.summary(of: checkpoints) == "1 of 2 pass")
        checks.toggle("late")
        #expect(checks.summary(of: checkpoints) == "2 of 2 pass")
        checks.toggle("burst")
        #expect(checks.summary(of: checkpoints) == "1 of 2 pass")
    }

    @Test("hints open one at a time, gentlest first, and stop at the last")
    func hints() {
        var checks = DesignChecks()
        let burst = checkpoints[0]
        #expect(checks.hints(burst).isEmpty)
        #expect(checks.hasMoreHints(burst))
        checks.nextHint(burst)
        #expect(checks.hints(burst) == ["Where do the views wait?"])
        checks.nextHint(burst)
        checks.nextHint(burst)
        #expect(checks.hints(burst) == burst.hints)
        #expect(!checks.hasMoreHints(burst))
        #expect(!checks.hasMoreHints(checkpoints[1]))
    }

    @Test("Sam is asked to check each case against what passing looks like")
    func helpLines() {
        #expect(DesignChecks.helpLines(checkpoints) == [
            "A sudden burst of views. Passes when: Counts stay right.",
            "A view arrives late. Passes when: It lands in its own minute.",
        ])
    }
}
