import Foundation
import OpenGrindCore
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// Learn in the app: the room without the interview's
/// pressure, the summary page and History's filter.
@MainActor @Suite("Learn in the app", .serialized)
struct LearnAppTests {
    @Test func stagesFoldTheEnginesPhases() {
        #expect(LearnStage(.intro) == .problem && LearnStage(.clarify) == .problem)
        #expect(LearnStage(.approach) == .idea && LearnStage(.coding) == .code && LearnStage(.testing) == .test)
        #expect(LearnStage(.followUps) == .further && LearnStage(.wrapUp) == .recap)
        #expect(LearnStage.allCases.map(\.title) == ["Problem", "Idea", "Code", "Test", "Further", "Recap"])
    }

    @Test func historyFiltersByKindInTheKindsOrder() {
        #expect(HistoryFilter.allCases.map(\.title) == ["All", "Learn", "Practice", "Interview"])
    }

    @Test(.timeLimit(.minutes(10)))
    func aLearnRoomHasNoClockAndEndsOnItsSummary() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url)
        let (room, _) = try await RoomFixtures.startedRoom(store: store, kind: .learn)
        defer { room.close() }
        #expect(room.isLearn && room.voiceRole == .teacher)
        #expect(room.reportPolicy == OpenGrindSettings().reportAfterInterview, "Learn's summary follows the report setting (amended)")
        #expect(room.clockText == nil, "the timer is off by default")
        room.showsLearnTimer = true
        #expect(room.clockText?.contains(":") == true)
        room.showsLearnTimer = false
        #expect(room.clockTone == .normal)

        room.end()
        try await eventually { room.reportDocument?.summary != nil }
        let document = try #require(room.reportDocument)
        #expect(document.isLearn && document.report == nil)
        let markdown = ReportMarkdown.render(document)
        #expect(markdown.contains("Learn, no time limit") && markdown.contains("## Key insight"))
        #expect(!markdown.contains("## Time plan") && !markdown.contains("Overall"))
    }

    @Test(.timeLimit(.minutes(10)), .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func practiseThisOpensPracticeOnTheSameProblemFromTheStarter() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.repo != nil }
        let id = try #require(app.allEntries(limit: 1).first?.id)
        app.practiseNow(problemID: id, language: .python)
        // The start sheet with Practice and the session's language chosen; one Return opens the room.
        let sheet = try #require(app.setup)
        #expect(sheet.kind == .practice && sheet.language == .python && app.practice == nil)
        await sheet.start()
        try await eventually { app.practice != nil }
        let practice = try #require(app.practice)
        #expect(practice.problem.id == id && practice.language == .python)
        #expect(app.interview == nil)
        practice.close()
        app.clearPractice()

        app.interviewOn(problemID: id)
        try await eventually { app.setup != nil }
        #expect(app.setup?.kind == .interview && app.setup?.entry.id == id)
    }
}
