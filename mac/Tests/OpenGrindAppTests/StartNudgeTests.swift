import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// The line under a question's start strip: each rule, the order they win in, and when there is nothing to say.
@Suite("Start nudge")
struct StartNudgeTests {
    private let all: (SessionKind) -> Bool = { _ in true }

    @Test func solvedOnYourOwnPointsToTheInterview() {
        let line = StartNudge.next(status: .solved, rows: [.practice], supports: all)
        #expect(line?.kind == .interview)
        #expect(line?.text == "Solved on your own. Next: try it as an interview.")
    }

    @Test func solvedAndAlreadyInterviewedSaysNothing() {
        #expect(StartNudge.next(status: .solved, rows: [.interview, .practice], supports: all) == nil)
    }

    @Test func solvedWithoutAnInterviewRoomSaysNothing() {
        #expect(StartNudge.next(status: .solved, rows: [.practice], supports: { $0 != .interview }) == nil)
    }

    @Test func aLessonLastPointsToPractice() {
        let line = StartNudge.next(status: .none, rows: [.learn], supports: all)
        #expect(line?.kind == .practice)
        #expect(line?.text == "You learned this. Next: practice it on your own.")
        // Tried and then learned: the lesson is the newest, so practice is next.
        #expect(StartNudge.next(status: .attempted, rows: [.learn, .practice], supports: all)?.kind == .practice)
    }

    @Test func aLessonThatIsNotTheNewestRowDoesNotCount() {
        #expect(StartNudge.next(status: .attempted, rows: [.practice, .learn], supports: all) == nil)
    }

    @Test func aLessonOnASolvedQuestionLeavesTheInterviewRule() {
        // Solved wins first while no interview has been done; once there is one, a lesson row doesn't ask for practice again.
        #expect(StartNudge.next(status: .solved, rows: [.learn], supports: all)?.kind == .interview)
        #expect(StartNudge.next(status: .solved, rows: [.learn, .interview], supports: all) == nil)
    }

    @Test func solvedWithHelpPointsToPractice() {
        let line = StartNudge.next(status: .solvedWithHelp, rows: [.practice], supports: all)
        #expect(line?.kind == .practice)
        #expect(line?.text == "Solved with help. Next: solve it on your own.")
    }

    @Test func aLessonLastBeatsSolvedWithHelp() {
        let line = StartNudge.next(status: .solvedWithHelp, rows: [.learn, .practice], supports: all)
        #expect(line?.kind == .practice)
        #expect(line?.text == "You learned this. Next: practice it on your own.")
    }

    @Test func triedWithoutALessonPointsToLearn() {
        let line = StartNudge.next(status: .attempted, rows: [.practice], supports: all)
        #expect(line?.kind == .learn)
        #expect(line?.text == "Tried, not solved yet. Next: learn it with a mentor.")
    }

    @Test func triedWithoutALearnRoomSaysNothing() {
        #expect(StartNudge.next(status: .attempted, rows: [.practice], supports: { $0 != .learn }) == nil)
    }

    @Test func triedAfterALessonSaysNothing() {
        #expect(StartNudge.next(status: .attempted, rows: [.practice, .learn, .practice], supports: all) == nil)
    }

    @Test func aQuestionNotStartedSaysNothing() {
        #expect(StartNudge.next(status: .none, rows: [], supports: all) == nil)
    }

    @Test func practiceMissingStopsThePracticeRules() {
        #expect(StartNudge.next(status: .solvedWithHelp, rows: [.learn], supports: { $0 != .practice }) == nil)
    }

    @Test func aDesignLessonWithoutAnInterviewPointsToTheInterview() {
        let line = StartNudge.nextOnDesign(rows: [.learn], supports: all)
        #expect(line?.kind == .interview)
        #expect(line?.text == "You learned this. Next: try it as an interview.")
    }

    @Test func aDesignQuestionOtherwiseSaysNothing() {
        #expect(StartNudge.nextOnDesign(rows: [], supports: all) == nil)
        #expect(StartNudge.nextOnDesign(rows: [.interview, .learn], supports: all) == nil)
        #expect(StartNudge.nextOnDesign(rows: [.learn], supports: { _ in false }) == nil)
    }

    @Test func theTilesAreInTheFixedOrderWithOneSymbolEach() {
        #expect(SessionKind.allCases == [.learn, .practice, .interview])
        #expect(SessionKindTiles.symbol(.practice) == "pencil.and.scribble")
        #expect(SessionKindTiles.detail(.practice, interviewer: "Sam", design: true) == "Just you and the board, no AI")
        #expect(SessionKindTiles.detail(.practice, interviewer: "Sam") == "Just you and the tests, no AI")
    }
}
