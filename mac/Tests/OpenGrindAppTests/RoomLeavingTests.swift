import AppKit
import Foundation
import Observation
import OpenGrindCore
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// Passes every test, after a while: a run still going when Back is pressed.
private final class SlowPassingRunner: CodeRunner {
    let passing = RecordingRunner()
    func availableLanguages() async -> [CodeLanguage] { CodeLanguage.programming }
    func run(code: String, language: CodeLanguage, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
        try? await Task.sleep(for: .milliseconds(400))
        return await passing.run(code: code, language: language, dossier: dossier, tests: tests)
    }
}

/// Back in a room: at once with nothing done, asked first otherwise, and marked by the rules Finish and End have.
@MainActor
@Suite("Leaving a room")
struct RoomLeavingTests {
    private static let edited = "def has_pair_with_gap(nums, k):\n    return False\n"

    /// A practice room over the library, on the app's own store.
    private func practiceApp(_ temp: TemporaryDirectory, runner: any CodeRunner = RecordingRunner()) -> (AppModel, PracticeModel) {
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let model = PracticeFixtures.model(runner: runner, store: app.store)
        app.go(.history)
        app.showPractice(model)
        return (app, model)
    }

    private func asked(_ app: AppModel) async throws -> RoomLeaveWords {
        try await eventually { app.roomLeave != nil }
        return try #require(app.roomLeave)
    }

    // MARK: Practice

    @Test func practiceWithNothingDoneLeavesAtOnce() async throws {
        let temp = TemporaryDirectory()
        let (app, _) = practiceApp(temp)
        let before = app.place
        #expect(app.canGoBackFromRoom)
        app.backFromRoom()
        try await eventually { app.practice == nil }
        #expect(app.roomLeave == nil, "nothing to ask")
        #expect(app.place == before, "the page under the room, as it was")
        #expect(app.store.history().isEmpty, "nothing saved, nothing marked")
    }

    @Test func practiceWithCodeAsksAndBothAnswersDoWhatTheySay() async throws {
        let temp = TemporaryDirectory()
        let (app, model) = practiceApp(temp)
        let before = app.place
        model.handleEditorEvent(.change(Self.edited))
        app.backFromRoom()
        let words = try await asked(app)
        #expect(words.message.contains("counts as Tried"))
        #expect(words.message.contains("saved to History"))
        #expect(app.isSheetUp, "nothing else opens over it")
        #expect(!app.canGoBackFromRoom)

        app.cancelRoomLeave()
        #expect(app.roomLeave == nil)
        #expect(app.practice === model && !model.isFinished, "Keep practising changes nothing")
        #expect(app.store.history().isEmpty)

        app.backFromRoom()
        _ = try await asked(app)
        app.confirmRoomLeave()
        try await eventually { app.practice == nil && !app.isLeavingRoom }
        let history = app.store.history()
        #expect(history.count == 1, "saved as Finish saves it")
        #expect(QuestionStatus.from(history: history, mark: nil) == .attempted)
        #expect(history.first?.practice?.finalCode == Self.edited)
        #expect(app.place == before, "Back goes to the page under the room, not to History's report")
        #expect(app.historyPath.isEmpty)
    }

    @Test func aPassingRunIsSolvedAndAHintMakesItSolvedWithHelp() async throws {
        let temp = TemporaryDirectory()
        let (app, model) = practiceApp(temp)
        model.handleEditorEvent(.change(Self.edited))
        model.run()
        try await eventually { model.runs == 1 && !model.isRunningCode }
        app.backFromRoom()
        #expect(try await asked(app).message.contains("counts as Solved."))
        app.cancelRoomLeave()
        model.revealNextHint()
        app.backFromRoom()
        #expect(try await asked(app).message.contains("counts as Solved with help."))
        app.confirmRoomLeave()
        try await eventually { app.practice == nil && !app.isLeavingRoom }
        #expect(QuestionStatus.from(history: app.store.history(), mark: nil) == .solvedWithHelp)
    }

    @Test func aSaveThatFailsKeepsTheRoomOpenWithItsReason() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        // A file where the sessions folder should be: the save can't make its folder.
        let blocked = temp.url.appending(path: "blocked")
        try Data().write(to: blocked)
        let model = PracticeFixtures.model(store: SessionStore(root: blocked))
        app.showPractice(model)
        model.handleEditorEvent(.change(Self.edited))
        app.backFromRoom()
        _ = try await asked(app)
        app.confirmRoomLeave()
        try await eventually { !app.isLeavingRoom }
        #expect(app.practice === model, "the code isn't lost")
        #expect(model.saveProblem != nil)
        model.close()
    }

    @Test func aPracticeAlreadySavedLeavesAtOnce() async throws {
        let temp = TemporaryDirectory()
        let (app, model) = practiceApp(temp)
        model.handleEditorEvent(.change(Self.edited))
        _ = await model.finish()
        app.backFromRoom()
        try await eventually { app.practice == nil }
        #expect(app.roomLeave == nil)
        #expect(app.store.history().count == 1, "saved once")
    }

    @Test func backWaitsForARunStillGoing() async throws {
        let temp = TemporaryDirectory()
        let (app, model) = practiceApp(temp, runner: SlowPassingRunner())
        model.handleEditorEvent(.change(Self.edited))
        model.run()
        try await eventually { model.isRunningCode }
        #expect(!app.canGoBackFromRoom && !app.canGoBackCommand, "the mark the question would state isn't known yet")
        app.backFromRoom()
        #expect(app.roomLeave == nil && !app.isLeavingRoom)
        try await eventually { !model.isRunningCode }
        #expect(app.canGoBackFromRoom)
        app.backFromRoom()
        #expect(try await asked(app).message.contains("counts as Solved."), "worked out from the run that finished")
        app.cancelRoomLeave()
    }

    @Test func aHandoverOpenedAndLeftAsItCameLeavesAtOnceWithNoNewAttempt() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let clock = ManualClock(now: 500)
        let handover = PracticeHandover(
            problem: PracticeFixtures.dossier(), isRandom: false, language: .python, code: Self.edited,
            elapsed: 300, targetMinutes: 45, interviewSessionID: "2026-11-10-1200-pair-gap-abcdef")
        let model = PracticeFixtures.model(store: app.store, clock: clock, handover: handover)
        model.codeSource = { Self.edited }
        app.showPractice(model)
        clock.advance(by: 20)
        #expect(model.hasWork, "Finish would still save it as the interview's practice")
        app.backFromRoom()
        try await eventually { app.practice == nil }
        #expect(app.roomLeave == nil, "nothing typed, run or shown here: no question")
        #expect(app.store.history().isEmpty, "and no Tried attempt")

        let again = PracticeFixtures.model(store: app.store, clock: clock, handover: handover)
        again.codeSource = { Self.edited + "# more\n" }
        app.showPractice(again)
        app.backFromRoom()
        #expect(try await asked(app).message.contains("counts as Tried"), "code typed here is this sitting's work")
        app.cancelRoomLeave()
        again.pauseTimer()
        again.codeSource = { Self.edited }
        app.backFromRoom()
        _ = try await asked(app)
        app.cancelRoomLeave()
        again.close()
    }

    // MARK: Interview and Learn

    @Test(.timeLimit(.minutes(10)))
    func anInterviewWithNothingDoneLeavesNoTrace() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let (room, session) = try await RoomFixtures.startedRoom(store: app.store)
        room.codeSource = { nil }
        app.go(.history)
        let before = app.place
        app.enterRoom(room)
        #expect(await session.state.directory != nil, "the session's folder was made as it started")
        app.backFromRoom()
        try await eventually { app.interview == nil }
        #expect(app.roomLeave == nil)
        #expect(app.store.history().isEmpty, "no interview in History, no mark")
        #expect(app.place == before)
    }

    @Test(.timeLimit(.minutes(10)))
    func anInterviewWithALineSaidAsksPausesAndEndsWithoutAReport() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let (room, session) = try await RoomFixtures.startedRoom(store: app.store)
        room.codeSource = { nil }
        app.go(.history)
        let before = app.place
        app.enterRoom(room)
        room.draft = "Can the list be empty?"
        room.send()
        try await eventually { room.snapshot.transcript.contains { $0.speaker == .candidate } }

        app.backFromRoom()
        let words = try await asked(app)
        #expect(words.title == "End the interview and leave?")
        #expect(words.message.contains("this interview counts as Tried"))
        #expect(words.message.contains("write the report later from History"))
        #expect(room.isRoomCovered, "the clock and the interviewer wait while it asks")
        app.cancelRoomLeave()
        #expect(!room.isRoomCovered && room.isLive, "Keep going: the interview carries on")

        app.backFromRoom()
        _ = try await asked(app)
        app.confirmRoomLeave()
        try await eventually { app.interview == nil && !app.isLeavingRoom }
        guard case .finished(let result) = await session.state.status else {
            Issue.record("the session didn't finish")
            return
        }
        #expect(result.report == nil, "Back never writes the report itself")
        #expect(result.outcome.endReason == .userEnded, "ended early, as End ends it")
        let history = app.store.history()
        #expect(history.count == 1 && history.first?.isComplete == true)
        #expect(QuestionStatus.from(history: history, mark: nil) == .attempted)
        let saved = try app.store.load(id: try #require(history.first?.id))
        #expect(saved.transcript.contains { $0.text == "Can the list be empty?" }, "what was said is kept")
        #expect(ReportDocument(saved: saved).canWriteReport, "the report can still be written from History")
        #expect(app.place == before)
    }

    @Test(.timeLimit(.minutes(10)))
    func learnLeftEarlySaysSummaryAndCountsAsTried() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let (room, _) = try await RoomFixtures.startedRoom(store: app.store, kind: .learn)
        room.codeSource = { nil }
        app.enterRoom(room)
        room.draft = "Why a set?"
        room.send()
        try await eventually { room.snapshot.transcript.contains { $0.speaker == .candidate } }
        app.backFromRoom()
        let words = try await asked(app)
        #expect(words.title == "End the session and leave?")
        #expect(words.message.contains("this session counts as Tried"), "a lesson left before its end, with no passing code")
        #expect(words.message.contains("summary"))
        app.confirmRoomLeave()
        try await eventually { app.interview == nil && !app.isLeavingRoom }
        #expect(QuestionStatus.from(history: app.store.history(), mark: nil) == .attempted)
    }

    @Test(.timeLimit(.minutes(10)))
    func codeOfYourOwnIsWork() async throws {
        let (room, _) = try await RoomFixtures.startedRoom()
        defer { room.close() }
        room.codeSource = { nil }
        #expect(await !room.hasCandidateWork())
        room.draft = "   \n"
        #expect(await !room.hasCandidateWork(), "blank lines in the field aren't a reply")
        room.draft = "typed but not sent"
        #expect(await room.hasCandidateWork(), "a reply typed and not sent would be lost, so Back asks")
        room.draft = ""
        room.codeSource = { Self.edited }
        #expect(await room.hasCandidateWork())
    }

    @Test(.timeLimit(.minutes(10)))
    func anUnsentReplyAsksAndKeepGoingKeepsIt() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let (room, _) = try await RoomFixtures.startedRoom(store: app.store)
        room.codeSource = { nil }
        app.enterRoom(room)
        room.draft = "A long answer I haven't sent yet"
        app.backFromRoom()
        let words = try await asked(app)
        #expect(words.message.contains("The reply you haven't sent isn't kept."))
        app.cancelRoomLeave()
        #expect(app.interview === room && room.isLive)
        #expect(room.draft == "A long answer I haven't sent yet", "Keep going keeps the reply, ready to send")
        room.draft = ""
        app.backFromRoom()
        try await eventually { app.interview == nil }
        #expect(app.store.history().isEmpty, "with the field cleared there is nothing to ask about")
    }

    @Test(.timeLimit(.minutes(10)))
    func anInterviewThatEndsByItselfUnderTheQuestionIsKeptNotThrownAway() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let (room, session) = try await RoomFixtures.startedRoom(store: app.store, report: RoomFixtures.slowReport(delay: .seconds(30)))
        room.codeSource = { nil }
        app.enterRoom(room)
        room.draft = "Can the list be empty?"
        room.send()
        try await eventually { room.snapshot.transcript.contains { $0.speaker == .candidate } }
        app.backFromRoom()
        _ = try await asked(app)
        // The session ends on its own while the question is up (time up, the interviewer's close): its report is being written.
        let ending = Task { try await session.end() }
        try await eventually { room.isFinishing }
        app.confirmRoomLeave()
        try await eventually { app.interview == nil && !app.isLeavingRoom }
        _ = try? await ending.value
        let history = app.store.history()
        #expect(history.count == 1, "never discarded once something was said")
        let saved = try app.store.load(id: try #require(history.first?.id))
        #expect(saved.transcript.contains { $0.text == "Can the list be empty?" })
    }

    @Test func finishWaitsWhileBacksQuestionIsUp() async throws {
        let temp = TemporaryDirectory()
        let (app, model) = practiceApp(temp)
        model.handleEditorEvent(.change(Self.edited))
        app.backFromRoom()
        _ = try await asked(app)
        #expect(app.holdsRoomActions, "Run code, Finish practice and End interview rest under the question")
        await app.finishPractice()
        #expect(app.practice === model && !model.isFinished, "⌘. under the question saves nothing behind it")
        #expect(app.store.history().isEmpty)
        app.cancelRoomLeave()
        #expect(!app.holdsRoomActions)
        await app.finishPractice()
        try await eventually { app.practice == nil }
        #expect(app.store.history().count == 1)
    }

    // MARK: The way back

    @Test func leavingRestoresThePageWithItsChoices() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        app.go(.history)
        app.setMemo("tab", "solutions")
        app.setMemo("scroll.history", "412")
        let before = app.place
        for work in [false, true] {
            let model = PracticeFixtures.model(store: app.store)
            app.showPractice(model)
            #expect(app.roomBackTitle == app.title(of: before), "Back names the page under the room")
            if work { model.handleEditorEvent(.change(Self.edited)) }
            app.backFromRoom()
            if work {
                _ = try await asked(app)
                app.confirmRoomLeave()
            }
            try await eventually { app.practice == nil && !app.isLeavingRoom }
            #expect(app.place == before, work ? "after work" : "with nothing done")
            #expect(app.memo("tab") == "solutions" && app.memo("scroll.history") == "412", "its tab and its scroll")
        }
    }

    @Test func aRoomStartedFromAListGoesBackToTheListNotTheQuestionsPage() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        app.go(.history)
        app.setMemo("scroll.history", "412")
        let origin = app.place
        for work in [false, true] {
            // As starting from a list does: the question's page goes on top, and the room opens over it.
            app.navigate(to: LibraryPlace(section: .explore, path: [.question("pair-gap")]))
            app.roomStartedFrom = origin
            let model = PracticeFixtures.model(store: app.store)
            app.showPractice(model)
            #expect(app.roomBackTitle == app.title(of: origin), "Back names where the room was started from")
            if work { model.handleEditorEvent(.change(Self.edited)) }
            app.backFromRoom()
            if work {
                _ = try await asked(app)
                app.confirmRoomLeave()
            }
            try await eventually { app.practice == nil && !app.isLeavingRoom }
            #expect(app.place.isSame(as: origin), work ? "after work" : "with nothing done")
            #expect(app.memo("scroll.history") == "412", "with its scroll")
            #expect(app.roomStartedFrom == nil)
        }
    }

    @Test func aRoomOpenedOnTheQuestionsOwnPageGoesBackToIt() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        app.go(.history)
        let stale = app.place
        app.roomStartedFrom = stale
        app.navigate(to: LibraryPlace(section: .explore, path: [.question("pair-gap")]))
        #expect(app.roomStartedFrom == nil, "a move of the person's own forgets where an earlier room was started")
        let page = app.place
        app.showPractice(PracticeFixtures.model(store: app.store))
        #expect(app.roomOrigin == nil)
        app.backFromRoom()
        try await eventually { app.practice == nil }
        #expect(app.place == page)
    }

    @Test(.timeLimit(.minutes(10)), .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func aRoomFromAListsSetupNamesTheListAndReturnsToIt() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.repo != nil }
        let question = try #require(app.allEntries().first { $0.isPlayable && $0.supports(.learn) && !$0.isSQL }?.id)
        app.go(.lists)
        app.open(.list("dsa-essential-150"))
        app.setMemo("scroll.list", "300")
        let list = app.place
        app.startSession(on: question, kind: .learn)
        #expect(app.path == [.list("dsa-essential-150")] && app.setup != nil, "the start sheet goes over the list")
        // What the sheet's Start does: the question's page goes under, then the room opens.
        app.standOnQuestion(question)
        app.enterPractice(problem: PracticeFixtures.dossier(), language: .python, isRandom: false)
        let model = try #require(app.practice)
        model.codeSource = { nil }
        #expect(app.path == [.list("dsa-essential-150"), .question(question)], "the sheet goes; the question's page is under the room")
        #expect(app.roomBackTitle == app.title(of: list))
        app.backFromRoom()
        try await eventually { app.practice == nil && !app.isLeavingRoom }
        #expect(app.path == [.list("dsa-essential-150")])
        #expect(app.memo("scroll.list") == "300")
    }

    @Test func goBackInARoomIsTheRoomsBack() async throws {
        let temp = TemporaryDirectory()
        let (app, model) = practiceApp(temp)
        #expect(app.canGoBackCommand, "⌘[ works in a room")
        model.isFlagSheetOpen = true
        #expect(!app.canGoBackCommand, "not under the Flag sheet")
        model.isFlagSheetOpen = false
        app.practiceOpening = "next"
        #expect(!app.canGoBackCommand, "not while the next question loads")
        app.practiceOpening = nil
        let trail = app.trail
        app.goBackCommand()
        try await eventually { app.practice == nil }
        #expect(app.trail == trail, "the library's own Back didn't move")
        #expect(app.section == .history)
    }

    @Test(.timeLimit(.minutes(10)))
    func backIsOffWhileTheReportIsBeingWritten() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let (room, _) = try await RoomFixtures.startedRoom(store: app.store, report: RoomFixtures.slowReport(delay: .seconds(3600)))
        app.enterRoom(room)
        #expect(app.canGoBackFromRoom)
        room.isConfirmingEnd = true
        #expect(!app.canGoBackFromRoom, "not over End's own question")
        room.end()
        try await eventually { room.isFinishing }
        #expect(!app.canGoBackFromRoom)
        app.leaveRoomQuietly()
    }

    @Test(.timeLimit(.minutes(10)), .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func closingTheStartSheetWhileItConnectsGivesTheConnectionUp() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.repo != nil }
        let id = try #require(app.visibleProblems.first?.id)
        app.startSession(on: id, kind: .interview)
        let setup = try #require(app.setup)
        let start = Task { await setup.start() }
        while !setup.isBusy { await Task.yield() }
        #expect(app.isNavigationHeld, "the menu items wait")
        #expect(!app.canGoBackCommand, "Back waits under the sheet too")
        app.closeStartSheet()
        await start.value
        try await Task.sleep(for: .milliseconds(500))  // quiet: no room opened
        #expect(app.interview == nil, "no room opened")
        #expect(app.setup == nil && setup.isDiscarded)
    }

    // MARK: A sheet on the window

    /// Back was greyed out in a room opened as its start sheet was leaving, and nothing made it look again: AppKit's
    /// `attachedSheet` can't be observed. The sheet's coming and going is mirrored in `windowHasSheet`.
    @Test func backAsksAgainWhenTheWindowsSheetCloses() async throws {
        let temp = TemporaryDirectory()
        let (app, _) = practiceApp(temp)
        let window = NSWindow(contentRect: NSRect(x: 0, y: 0, width: 200, height: 100), styleMask: [.titled], backing: .buffered, defer: false)
        window.isReleasedWhenClosed = false
        app.libraryWindow = window
        defer { app.libraryWindow = nil }
        #expect(app.canGoBackFromRoom)

        NotificationCenter.default.post(name: NSWindow.willBeginSheetNotification, object: window)
        #expect(app.windowHasSheet)
        #expect(!app.canGoBackFromRoom, "no Back under a sheet")
        #expect(!app.canGoBackCommand)

        final class Fired: @unchecked Sendable { var value = false }
        let fired = Fired()
        withObservationTracking { _ = app.canGoBackFromRoom } onChange: { fired.value = true }
        NotificationCenter.default.post(name: NSWindow.didEndSheetNotification, object: window)
        #expect(fired.value, "what reads Back is told the sheet has gone")
        #expect(!app.windowHasSheet)
        #expect(app.canGoBackFromRoom)
    }

    @Test func aSheetOnAnotherWindowIsNotThisWindowsSheet() async throws {
        let temp = TemporaryDirectory()
        let (app, _) = practiceApp(temp)
        let window = NSWindow(contentRect: NSRect(x: 0, y: 0, width: 200, height: 100), styleMask: [.titled], backing: .buffered, defer: false)
        let other = NSWindow(contentRect: NSRect(x: 0, y: 0, width: 200, height: 100), styleMask: [.titled], backing: .buffered, defer: false)
        for each in [window, other] { each.isReleasedWhenClosed = false }
        app.libraryWindow = window
        defer { app.libraryWindow = nil }
        NotificationCenter.default.post(name: NSWindow.willBeginSheetNotification, object: other)
        #expect(!app.windowHasSheet)
        // A new window starts with its own state.
        NotificationCenter.default.post(name: NSWindow.willBeginSheetNotification, object: window)
        app.libraryWindow = other
        #expect(!app.windowHasSheet)
    }
}
