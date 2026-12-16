import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// The tiles under a question's title: which a question shows, in which order, and what each says.
@Suite("The tiles under a question's title")
struct StartTileTests {
    @Test func theyAreInOneOrderAndAMissingOneIsLeftOut() {
        #expect(StartTile.shown(kinds: SessionKind.allCases, hasSolution: true) == [.practice, .solution, .learn, .interview])
        #expect(StartTile.shown(kinds: [.practice], hasSolution: true) == [.practice, .solution], "practice only")
        #expect(StartTile.shown(kinds: [.practice, .interview], hasSolution: true) == [.practice, .solution, .interview], "Codebase")
        #expect(StartTile.shown(kinds: [.practice], hasSolution: false) == [.practice])
        #expect(StartTile.shown(kinds: [], hasSolution: false) == [.practice], "Practice is always there")
    }

    @Test func eachSaysWhatItIsInAFewWords() {
        let facts = StartTile.Facts(interviewer: "Maya", hintsFirst: true)
        #expect(StartTile.allCases.map(\.title) == ["Practice", "Solution", "Learn", "Interview"])
        #expect(StartTile.allCases.map { $0.detail(facts) } == [
            "Just you and the tests", "Step by step, hints first", "Maya teaches, at your pace", "Maya asks, then reports",
        ])
        #expect(StartTile.practice.detail(.init(design: true)) == "Just you and the board")
        #expect(StartTile.practice.detail(.init(offersAI: true)) == "On your own, or with AI")
        #expect(StartTile.solution.detail(.init()) == "Step by step", "no hints in a design, Build or Codebase solution")
    }

    @Test func theSolutionContinuesWhereItWasLeft() {
        #expect(StartTile.solution.detail(.init(hintsFirst: true, resumesAt: "3")) == "Continue at step 3")
        #expect(StartTile.solution.detail(.init(resumesAt: "")) == "Continue where you stopped", "a page with no number")
    }

    @Test func onlyTheOnesAnAIRunsCarryItsMark() {
        #expect(StartTile.allCases.filter { $0.hasAI(.init()) } == [.learn, .interview])
        #expect(StartTile.allCases.filter { $0.hasAI(.init(offersAI: true)) } == [.practice, .learn, .interview])
        #expect(StartTile.spoken("Learn", hasAI: true) == "Learn, with AI")
        #expect(StartTile.spoken("Solution", hasAI: false) == "Solution")
        #expect(StartTile.learn.aiHelp(.init(interviewer: "Maya")).contains("Maya"))
    }

    @Test func theSolutionStartsNoSession() {
        #expect(StartTile.allCases.map(\.kind) == [.practice, nil, .learn, .interview])
    }
}
