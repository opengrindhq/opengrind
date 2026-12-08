import Foundation
import OpenGrindCore
import OpenGrindLLM
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// The review's confirmed app findings, each pinned by the behaviour that was wrong.
@Suite("Review fixes", .serialized)
@MainActor
struct ReviewFixesTests {
    /// run-requests-queued-not-ignored: ⌘↩ pressed again during a run used to queue another run.
    @Test(.timeLimit(.minutes(10)))
    func extraRunRequestsDuringARunAreDroppedNotQueued() async throws {
        let runner = SlowRunner(delay: .milliseconds(700))
        let (room, _) = try await RoomFixtures.startedRoom(runner: runner)
        defer { room.close() }
        room.handleEditorEvent(.run("def has_pair_with_gap(nums, k):\n    return True\n"))
        room.handleEditorEvent(.run("def has_pair_with_gap(nums, k):\n    return True\n"))
        room.runCode()
        #expect(room.isRunningCode, "the run slot is taken the moment the first request is accepted")
        try await eventually { runner.calls >= 1 }
        try await eventually { !room.isRunningCode }
        try await Task.sleep(for: .milliseconds(400))  // quiet: nothing more happens
        #expect(runner.calls == 1)
        #expect(room.runRequests == 3)
        #expect(room.runsStarted == 1)

        room.handleEditorEvent(.run("def has_pair_with_gap(nums, k):\n    return False\n"))
        try await eventually { runner.calls == 2 }
    }

    /// final-edits-not-flushed-at-end: ending used to save the last debounced change, not the
    /// code on screen.
    @Test(.timeLimit(.minutes(10)))
    func endingSavesTheCodeOnScreen() async throws {
        let temp = TemporaryDirectory()
        let (room, _) = try await RoomFixtures.startedRoom(store: SessionStore(root: temp.url))
        defer { room.close() }
        room.handleEditorEvent(.change("def has_pair_with_gap(nums, k):\n    return 1\n"))
        room.codeSource = { "def has_pair_with_gap(nums, k):\n    return 2\n" }
        room.end()
        try await eventually { room.result != nil }
        #expect(room.result?.finalCode == "def has_pair_with_gap(nums, k):\n    return 2\n")
    }

    /// report-spinner-forever: with nothing on disk the report screen used to spin forever.
    @Test(.timeLimit(.minutes(10)))
    func aReportThatWasntSavedIsShownFromMemory() async throws {
        let (room, _) = try await RoomFixtures.startedRoom(store: nil)
        defer { room.close() }
        room.end()
        try await eventually { room.reportDocument != nil }
        #expect(room.savedSession == nil)
        #expect(room.reportLoadProblem != nil, "the screen says why it isn't in History")
        #expect(room.reportDocument?.report == room.result?.report)
        #expect(room.reportDocument?.report?.overall == .leanHire)
        #expect(room.reportDocument?.canWriteReport == true, "the session still holds the report input")
    }

    /// quit-during-report-loses-session (the app's half): a quit while the report is written
    /// used to exit with no outcome, so History said "interrupted" and offered nothing.
    @Test(.timeLimit(.minutes(10)))
    func quittingWhileTheReportIsWrittenSavesTheOutcome() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        let (room, session) = try await RoomFixtures.startedRoom(store: app.store, report: RoomFixtures.slowReport(delay: .seconds(3600)))
        defer { room.close() }
        Task { _ = try? await session.end() }
        try await eventually { room.isFinishing }
        try await eventually { room.sessionDirectoryID != nil }
        let started = ContinuousClock.now
        await room.endForQuit(grace: .milliseconds(300))
        #expect(ContinuousClock.now - started < .seconds(60), "the quit waits a moment, not the report's hour")

        let id = try #require(room.sessionDirectoryID)
        var saved = try app.store.load(id: id)
        #expect(saved.entry.outcome?.reportError == SessionOutcome.reportSkippedAtQuit, "the session abandoned the report")
        // The room hears the outcome a moment after it's on disk; under a full parallel run that
        // moment was sometimes later than this line.
        try await eventually { room.result != nil }
        #expect(room.result?.outcome.reportError == SessionOutcome.reportSkippedAtQuit)
        #expect(saved.entry.isComplete, "History shows it as finished")
        #expect(ReportDocument(saved: saved).canWriteReport)

        // And the report can be written later, even when outcome.json never made it to disk.
        try FileManager.default.removeItem(at: saved.directory.outcomeURL)
        saved = try app.store.load(id: id)
        #expect(ReportDocument(saved: saved).canWriteReport, "the report input alone is enough")
        try await app.writeReport(sessionID: id)
        saved = try app.store.load(id: id)
        #expect(saved.report?.overall == .leanHire)
        #expect(saved.entry.outcome?.overall == .leanHire)
        #expect(saved.entry.outcome?.reportError == nil)
        #expect(saved.entry.outcome?.cost.lines.first { $0.purpose == .report }?.calls == 1, "the call is in the saved cost")
    }

    /// start-not-cancelled-on-navigate-away: picking another problem while one was starting
    /// used to open the first one's room anyway.
    @Test(.timeLimit(.minutes(10)), .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func pickingAnotherProblemWhileStartingNeverOpensTheOldRoom() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.repo != nil }
        let ids = app.visibleProblems.map(\.id)
        try #require(ids.count >= 2)
        app.selectedProblemID = ids[0]
        let first = try #require(app.setup)
        let start = Task { await first.start() }
        while !first.isBusy { await Task.yield() }
        app.selectedProblemID = ids[1]
        await start.value
        try await Task.sleep(for: .milliseconds(500))  // quiet: no room opened for the problem that was left
        #expect(app.interview == nil, "no room opened for the problem that was left")
        #expect(app.setup?.entry.id == ids[1])
        #expect(first.isDiscarded)
        #expect(app.store.history().isEmpty, "nothing was saved for it either")
    }

    /// Back and search wait while a setup connects, but the sidebar doesn't: the room used to open over the page chosen instead.
    @Test(.timeLimit(.minutes(10)), .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func goingElsewhereFromTheSidebarWhileStartingNeverOpensTheRoom() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.repo != nil }
        let id = try #require(app.visibleProblems.first?.id)
        app.selectedProblemID = id
        let setup = try #require(app.setup)
        let start = Task { await setup.start() }
        while !setup.isBusy { await Task.yield() }
        app.go(.history)
        await start.value
        try await Task.sleep(for: .milliseconds(500))  // quiet: no room opened over History
        #expect(app.interview == nil, "no room opened over History")
        #expect(app.section == .history)
        #expect(setup.isDiscarded)
        #expect(app.store.history().isEmpty, "nothing was saved for it either")
    }

    /// A delete that failed leaves the report open and in the trail; one that worked closes it.
    @Test(.timeLimit(.minutes(10)))
    func aSessionThatCouldNotBeDeletedStaysOpen() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        try await eventually { app.repo != nil }
        app.go(.history)
        app.historyPath = ["no-such-session"]
        app.deleteSession("no-such-session")
        #expect(app.appProblem?.hasPrefix("The session couldn't be deleted") == true)
        #expect(app.historyPath == ["no-such-session"], "the report is still open")
        #expect(app.section == .history)
    }

    /// Choosing a question that is not on the path opens its page, which makes its setup: that one setup is the only one made.
    @Test(.timeLimit(.minutes(10)), .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func choosingAQuestionOffThePathMakesOneSetup() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.repo != nil }
        let id = try #require(app.visibleProblems.first?.id)
        #expect(!app.path.contains(.question(id)))
        let before = app.setupsMade
        app.selectedProblemID = id
        #expect(app.path.contains(.question(id)))
        #expect(app.setup?.entry.id == id)
        #expect(app.setupsMade == before + 1, "one setup for one choice, not one for the page and one for the choice")
        let first = try #require(app.setup)
        #expect(!first.isDiscarded)
    }

    /// menus-enabled-from-settings-window: with Settings key, Random Interview and
    /// Welcome used to act on the window behind a live room. The guards are now in the model.
    @Test(.timeLimit(.minutes(10)), .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func nothingNewStartsOverAnOpenRoom() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url, startsInterview: true)
        try await eventually { app.interview != nil }
        defer { app.interview?.close() }
        #expect(!app.canStartSomethingNew)
        app.startRandomInterview()
        #expect(app.setup == nil)
        app.presentWelcome()
        #expect(!app.isOnboardingPresented)
    }

    /// mic-meter-open-during-start: the level meter's input could be opened while the
    /// interview's own input was coming up.
    @Test func theMicrophoneCheckIsClosedWhileStarting() {
        #expect(SetupModel.allowsAudioCheck(in: .choosing))
        #expect(SetupModel.allowsAudioCheck(in: .failed("x")))
        #expect(SetupModel.allowsAudioCheck(in: .blocked(.microphoneDenied)))
        for busy: SetupModel.Stage in [.loading, .preparing, .starting, .ready(warnings: ["w"])] {
            #expect(!SetupModel.allowsAudioCheck(in: busy), "\(busy)")
        }
    }

    @Test func aProvisionalOutcomeComesFromTheReportInput() throws {
        let dossier = AppFixtures.dossier()
        let config = InterviewSetup(problem: dossier, language: .python, durationMinutes: 45, mode: .text).engineConfig
        let run = TestRunRecord(at: 600, code: "x", result: AppFixtures.run([("ex1", true, true)], status: .passed))
        let input = ReportInput(
            config: config, transcript: [], codeTimeline: [], testRuns: [run], evidence: [], finalNotebook: nil,
            phaseTimeline: [PhaseMark(phase: .intro, at: 0), PhaseMark(phase: .coding, at: 300), PhaseMark(phase: .ended, at: 900)],
            hintLevelGiven: 0, endReason: .userEnded, elapsed: 900)
        let outcome = SessionOutcome.provisional(from: input, endedAt: Date(timeIntervalSince1970: 0), reportError: "quit")
        #expect(outcome.elapsed == 900)
        #expect(outcome.endReason == .userEnded)
        #expect(outcome.lastPhase == .coding, "the ended mark is not a phase")
        #expect(outcome.lastRun?.passed == 1)
        #expect(outcome.overall == nil && outcome.reportError == "quit")
    }
}
