import Foundation
import OpenGrindCore
@testable import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// A Learn summary's pictures, from lessons saved to disk and read back: the report-look tour's
/// synthetic samples, so nothing here is a real session.
@Suite("Learn pictures in the app")
@MainActor
struct LearnPicturesAppTests {
    private func lessons() throws -> (store: SessionStore, full: String, short: String) {
        let store = SessionStore(paths: OpenGrindPaths(root: TemporaryDirectory("opengrind-learn-pictures").url))
        let samples = Dictionary(uniqueKeysWithValues: ReportLookTour.saveLearnSamples(store).map { ($0.name, $0.id) })
        return (store, try #require(samples["learn"]), try #require(samples["learn-short"]))
    }

    @Test func aLessonsTimelineHasItsStagesLanesAndWrongTurns() throws {
        let (store, id, _) = try lessons()
        let document = ReportDocument(saved: try store.load(id: id))
        #expect(document.isLearn)
        let timeline = SessionTimeline.learn(document)
        #expect(timeline.bands.map(\.title) == ["Problem", "Idea", "Code", "Test", "Further", "Recap"], "intro and clarifying are one stage")
        #expect(timeline.bands.first?.start == 0 && timeline.bands.first?.end == 230 && timeline.bands.last?.end == 1_680)
        #expect(timeline.lanes.map(\.id) == ["talk", "board", "code", "runs"])
        #expect(timeline.lanes.first { $0.id == "talk" }?.title == "You · Sam", "the strip's key names the teacher")
        #expect(timeline.lanes.first { $0.id == "talk" }?.marks.first?.help.hasPrefix("Sam, ") == true, "the teacher's turns carry their name")
        #expect(timeline.lanes.first { $0.id == "runs" }?.marks.map(\.passed) == [3, 5, 6])
        let board = try #require(timeline.lanes.first { $0.id == "board" })
        #expect(board.marks.filter { $0.tone == .other }.count == 8 && board.marks.filter { $0.tone == .neutral }.count == 4)
        #expect(timeline.pins.map(\.number) == [1, 2, 3] && timeline.pins.map(\.at) == [330, 780, 1_170])
        #expect(timeline.pins.map(\.topic) == ["Idea", "Code", "Test"])
        #expect(timeline.seconds == 1_680 && timeline.used == 1_680)
        #expect(timeline.summary.hasPrefix("28:00 · 6 of 6 stages · 3 runs"))
    }

    @Test func eachStepShowsTheBoardItEndedWithAndItsWrongTurns() throws {
        let (store, id, _) = try lessons()
        let document = ReportDocument(saved: try store.load(id: id))
        let steps = LearnStep.steps(document, pins: SessionTimeline.learn(document).pins)
        #expect(steps.map(\.title) == ["Problem", "Idea", "Code", "Test", "Further", "Recap"])
        let boards = document.stageBoards
        func picture(_ phase: Phase, unchanged: Bool) -> LearnStep.Board { .picture(boards[phase]!, unchanged: unchanged) }
        #expect(steps[0].board == picture(.clarify, unchanged: false), "Problem ends with clarifying's board")
        #expect(steps[1].board == picture(.approach, unchanged: false))
        #expect(steps[2].board == picture(.approach, unchanged: true), "nothing drawn while coding: the board as Idea left it")
        #expect(steps[3].board == picture(.testing, unchanged: false) && steps[4].board == picture(.followUps, unchanged: false))
        #expect(steps[5].board == picture(.followUps, unchanged: true))
        #expect(steps.map { $0.pins.map(\.number) } == [[], [1], [2], [3], [], []])

        // A board cleared in a step reads as cleared, not as the step before.
        var cleared = document
        cleared.stageBoards[.testing] = Data()
        let after = LearnStep.steps(cleared, pins: [])
        #expect(after[3].board == .cleared && after[4].board == picture(.followUps, unchanged: false))
        #expect(LearnStep.steps(cleared, pins: [])[0].board != .none)

        // Before the first picture there is nothing to show yet.
        var late = document
        late.stageBoards = [.testing: boards[.testing]!]
        #expect(LearnStep.steps(late, pins: []).prefix(3).allSatisfy { $0.board == .none })
    }

    @Test func aShortLessonWithNoBoardHasNoStepsRowAndNoBoardLane() throws {
        let (store, _, id) = try lessons()
        let document = ReportDocument(saved: try store.load(id: id))
        let timeline = SessionTimeline.learn(document)
        #expect(timeline.bands.map(\.title) == ["Problem", "Idea"] && timeline.bandsTitle == "Stages")
        #expect(!timeline.summary.contains("run"), "no runs to count")
        #expect(timeline.lanes.map(\.id) == ["talk"], "nothing drawn, written or run")
        #expect(timeline.pins.count == 1 && timeline.seconds == 150)
        #expect(TimelineGeometry.secondsStep(150) == nil && TimelineGeometry.secondsStep(27) == 5 && TimelineGeometry.secondsStep(100) == 15,
                "under two minutes the scale counts seconds")
        #expect(LearnStep.steps(document, pins: timeline.pins).isEmpty, "no pictures: the row is left out")
    }

    @Test func aBoardChangeTheInterviewerMadeAloneIsNotYours() throws {
        let (store, id, _) = try lessons()
        let saved = try store.load(id: id)
        let yours = SessionEvent(t: 1_500, clock: 1_500, kind: .boardChanged(width: 1, height: 1, elementCount: 1, hash: "a", byCandidate: true))
        let theirs = SessionEvent(t: 1_510, clock: 1_510, kind: .boardChanged(width: 1, height: 1, elementCount: 2, hash: "b", byCandidate: false))
        // A line from before the field was written: whose it was isn't known, and it is drawn as yours, as it always was.
        let old = try yours.jsonLine().replacingOccurrences(of: #""byCandidate":true,"#, with: "").replacingOccurrences(of: "1500", with: "1520")
        #expect(!old.contains("byCandidate"))
        let handle = try FileHandle(forWritingTo: saved.directory.eventsURL)
        handle.seekToEndOfFile()
        handle.write(Data(([try yours.jsonLine(), try theirs.jsonLine(), old].joined(separator: "\n") + "\n").utf8))
        try handle.close()
        let document = ReportDocument(saved: try store.load(id: id))
        #expect(document.boardChanges.suffix(2) == [1_500, 1_520], "the interviewer's own change at 1510 is left out")
        #expect(document.boardChanges.count == 6)
    }

    /// An interrupted lesson keeps its stage pictures but has no phase marks (they are saved at the end): no steps, so the page
    /// shows the last board below the fold instead of no board at all.
    @Test func anInterruptedLessonHasNoStepsAndKeepsItsLastBoard() throws {
        let (store, id, _) = try lessons()
        let saved = try store.load(id: id)
        try FileManager.default.removeItem(at: saved.directory.reportInputURL)
        let document = ReportDocument(saved: try store.load(id: id))
        #expect(!document.stageBoards.isEmpty && document.boardImage != nil)
        #expect(LearnStep.steps(document, pins: []).isEmpty)
    }

    /// A walkthrough's strip is its lesson steps from the log, each with the board it ended with, kept by step number beside the
    /// phases' pictures; a step gone back to shows again where it came.
    @Test func aWalkthroughsStepsComeFromItsLessonStepEvents() throws {
        let (store, id, _) = try lessons()
        let saved = try store.load(id: id)
        let png = try #require(saved.directory.readStageBoards().values.first { !$0.isEmpty })
        try png.write(to: saved.directory.stageBoardsDirectory.appending(path: ReportDocument.stepBoardName(1)))
        try Data().write(to: saved.directory.stageBoardsDirectory.appending(path: ReportDocument.stepBoardName(2)))
        let moves = [(60.0, 1, "What must it keep?"), (300, 2, "What breaks at peak?"), (310, 2, "What breaks at peak?"),
                     (700, 1, "What must it keep?"), (900, 3, "Recap")]
        let handle = try FileHandle(forWritingTo: saved.directory.eventsURL)
        handle.seekToEndOfFile()
        for (t, number, title) in moves {
            handle.write(Data((try SessionEvent(t: t, clock: t, kind: .lessonStep(number: number, title: title)).jsonLine() + "\n").utf8))
        }
        try handle.close()
        let document = ReportDocument(saved: try store.load(id: id))
        #expect(document.lessonSteps.count == 5 && document.stepBoards.keys.sorted() == [1, 2])
        let steps = LearnStep.steps(document, pins: [])
        #expect(steps.map(\.number) == [1, 2, 1, 3], "a repeated move to the open step is one step")
        #expect(steps.map(\.start) == [60, 300, 700, 900] && steps[1].end == 700)
        #expect(steps[0].board == .picture(png, unchanged: false) && steps[1].board == .cleared)
        #expect(steps[2].board == .picture(png, unchanged: false) && steps[3].board == .picture(png, unchanged: true))
        #expect(Set(steps.map(\.id)).count == 4)
        let timeline = SessionTimeline.learn(document)
        #expect(timeline.bandsTitle == "Steps" && timeline.bands.map(\.title).first == "What must it keep?")
        #expect(timeline.summary.contains("3 steps"))
    }

    @Test func theHeadlinesFirstSentenceEndsAtAQuestionOrAnExclamationToo() {
        #expect(CodebaseAttemptReview.firstSentence("Why does it work? Because the minimum carries.") == "Why does it work?")
        #expect(CodebaseAttemptReview.firstSentence("Nice work! You found it.") == "Nice work!")
        #expect(CodebaseAttemptReview.firstSentence("One line.\nAnother.") == "One line.")
        #expect(CodebaseAttemptReview.firstSentence("  Only one sentence.  ") == "Only one sentence.")
        #expect(CodebaseAttemptReview.firstSentence("O(n) time. Then space.") == "O(n) time.")
    }

    @Test func aStagesBoardIsKeptAndAClearedOneLeftEmpty() throws {
        let directory = SessionDirectory(url: TemporaryDirectory("opengrind-stage-boards").url)
        try directory.writeStageBoard(BoardSnapshot(png: Data([1, 2, 3]), width: 1, height: 1, elementCount: 1), phase: .approach)
        try directory.writeStageBoard(BoardSnapshot(png: Data([4, 5]), width: 1, height: 1, elementCount: 2), phase: .approach)
        try directory.writeStageBoard(BoardSnapshot(png: Data([9]), width: 1, height: 1, elementCount: 0), phase: .coding)
        #expect(directory.readStageBoards() == [.approach: Data([4, 5]), .coding: Data()], "the last picture of a phase, and a cleared one empty")
    }
}
