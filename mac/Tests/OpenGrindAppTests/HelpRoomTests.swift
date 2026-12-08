import AppKit
import Foundation
import SwiftUI
import OpenGrindCore
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// Help when stuck in the coding practice room: the sheet's Start is the only way to a model, the room takes the
/// attempt and gives it back unchanged, one hint ladder, "with help" on a pass, and no History row for a help session.
@MainActor
@Suite("Help when stuck")
struct HelpRoomTests {
    /// Ask Sam and the sheet reach nothing; only the sheet's Start builds a session's models.
    @Test(.enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func onlyTheSheetsStartReachesAModel() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        let tripwire = Tripwire(fails: false)
        app.factories = tripwire.factories
        try await eventually { app.repo != nil }
        let id = try #require(app.allEntries(limit: 1).first?.id)
        let dossier = try await app.loadDossier(id: id)
        app.enterPractice(problem: dossier, language: .python, isRandom: false)
        let practice = try #require(app.practice)
        practice.codeSource = { nil }
        practice.revealNextHint()
        practice.openSolution()
        #expect(app.offersHelp(on: practice))

        app.askForHelp(practice)
        let sheet = try #require(app.helpStart)
        #expect(sheet.kind == .help && sheet.isHelp)
        sheet.mode = .text
        _ = app.sessionReadiness(kind: .help, mode: sheet.mode, speaksWithTeacher: true)
        #expect(tripwire.calls.isEmpty, "the button, the sheet and its checks call nothing")

        await sheet.start()
        #expect(tripwire.calls.contains { $0.hasPrefix("an interview's services") }, "Start does")
        #expect(app.settings.interview.kind != .help, "help is never remembered as the setup's kind")
        await app.closeHelpStart()
        if app.interview?.isHelp == true { await app.turnOffHelp() }
    }

    /// The room joins the attempt and gives it back: the same editor, every language's draft, the code as it is, the time; the
    /// hints are one ladder both ways; Finish then saves an attempt "with help", and the help session has no History row.
    @Test(.timeLimit(.minutes(10)))
    func helpTakesTheAttemptAndGivesItBack() async throws {
        let temp = TemporaryDirectory()
        let store = SessionStore(root: temp.url.appending(path: "sessions"))
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let practice = PracticeFixtures.model(runner: RecordingRunner(), store: store)
        app.showPractice(practice)
        // A Java draft left behind, and Python on screen.
        _ = practice.drafts.switchTo(.java, leaving: "def has_pair_with_gap(nums, k):\n    return 1\n", at: 5)
        let python = practice.drafts.switchTo(.python, leaving: "class Solution { boolean x; }", at: 9)
        practice.codeSource = { python }
        practice.handleEditorEvent(.change(python))
        practice.revealNextHint()
        let draftsBefore = practice.drafts

        // What the sheet's Start makes, on the demo's scripted teacher.
        var setup = InterviewSetup(problem: practice.problem, language: practice.language, mode: .text, kind: .help)
        setup.help = await practice.helpSeed(earlier: [], past: [])
        #expect(setup.help?.code == python && setup.help?.hints.map(\.level) == [1])
        #expect(setup.help?.drafts.map(\.language) == [.java])
        let session = InterviewSession(
            setup: setup, settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(DemoInterview.models(for: setup.problem, language: .python, learn: true)),
                                      runner: RecordingRunner(), store: store))
        await session.prepare()
        try await session.start()
        let room = InterviewModel(session: session, initialState: await session.state, settings: OpenGrindSettings(), isDemo: true,
                                  store: store, joining: (practice, practice.helpHandover))
        room.codeReadTimeout = hangLimit
        app.enterHelp(room, over: practice)
        #expect(app.interview === room && app.practice == nil && app.practiceUnderHelp === practice)
        #expect(room.editor === practice.editor, "the editor is handed across whole")
        #expect(room.drafts == draftsBefore)
        #expect(practice.isHelpOn && !app.offersHelp(on: practice))

        // One ladder: a hint opened in the room is told to the teacher; one the teacher gives moves the footer.
        practice.revealNextHint()
        try await eventually { room.snapshot.hintLevelGiven == 2 }
        practice.hintGiven(level: 2)
        #expect(practice.hintsShown.map(\.level) == [1, 2], "a hint already shown isn't shown twice")

        // Written and run in the room: the attempt's own.
        let edited = python + "    # tried something\n"
        room.codeSource = { edited }
        room.runCode()
        try await eventually { practice.runs == 1 }

        let back = await app.turnOffHelp()
        #expect(back === practice && app.practice === practice && app.interview == nil && app.practiceUnderHelp == nil)
        #expect(!practice.isHelpOn && practice.helpSessions.count == 1)
        #expect(practice.latestCode == edited)
        #expect(practice.drafts.code(for: .java) == draftsBefore.code(for: .java), "the other language's draft comes back unchanged")
        #expect(practice.drafts.language == .python)
        practice.handleEditorEvent(.change("typed after"))
        #expect(practice.latestCode == "typed after", "the editor's events are practice's again")

        practice.codeSource = { "typed after" }
        await app.finishPractice()
        let history = store.history()
        let attempt = try #require(history.first { $0.isPractice })
        let help = try #require(history.first { $0.isHelp })
        #expect(attempt.practice?.helpSessions == [help.id])
        #expect(attempt.hadHelp)
        #expect(!HistoryFilter.allCases.contains { $0.matches(help) }, "a help session has no row of its own")
        #expect(HistoryFilter.all.matches(attempt))
        #expect(HelpHistory.past(history, question: practice.problem.id).count == 1, "help isn't an attempt of its own")
        #expect(HelpHistory.earlierSessions(history, question: practice.problem.id).map(\.id) == [help.id])
    }

    /// Any help in a practice makes a pass "Solved with help", as a hint or the solution already does.
    @Test func helpMakesAPassSolvedWithHelp() {
        let pass = PracticeRunTally(AppFixtures.run([("ex1", true, true), ("h1", true, false)], status: .passed), at: 60)
        var outcome = PracticeOutcome(
            endedAt: Date(), timeTaken: 60, timerUsed: false, targetMinutes: 30, lastRun: pass, lastSubmit: nil, runs: 1, submits: 0,
            finalCode: "x", hintsRevealed: [], solutionShown: false, solutionShownAt: nil, continuedFrom: nil)
        #expect(QuestionStatus.of(practice: outcome) == .solved)
        outcome.helpSessions = ["help-1"]
        #expect(QuestionStatus.of(practice: outcome) == .solvedWithHelp)
        #expect(outcome.hadHelp)
    }

    /// Help reads as Learn's teacher everywhere a kind decides: readiness, the plan's estimate, the leave sheet's count.
    @Test func helpSpeaksWithTheTeacher() {
        #expect(SessionKind.help.speaksWithTeacher && SessionKind.learn.speaksWithTeacher)
        #expect(!SessionKind.interview.speaksWithTeacher && !SessionKind.practice.speaksWithTeacher)
        #expect(QuestionStatus.of(interviewKind: .help, lastRun: nil, lastPhase: nil) == .attempted, "a failed help attempt is not solved")
    }
}

/// The open item: whether the editor can be handed across whole. The practice room and the help room show the same
/// `EditorController`; SwiftUI takes its web view out of one window's view tree and puts it in another's. This checks, on the real
/// page, that an edit made before the move is still undone after it: the page, its undo history and its text survive the move.
@MainActor
@Suite("Help's editor hand-over")
struct HelpEditorHandoverTests {
    @Test(.timeLimit(.minutes(10)))
    func undoSurvivesMovingTheEditorToAnotherRoom() async throws {
        let editor = EditorController(configuration: EditorConfiguration(code: "a = 1\n", language: .python, settings: EditorSettings(), appIsDark: false))
        let window = NSWindow(contentRect: NSRect(x: 0, y: 0, width: 600, height: 400), styleMask: [.titled], backing: .buffered, defer: false)
        // Closed below while this test still holds it: released then, it crashed the next test in the same process.
        window.isReleasedWhenClosed = false
        let practiceRoom = NSHostingView(rootView: EditorWebView(controller: editor))
        window.contentView = practiceRoom
        try await eventually { editor.isReady }
        // Typed, as the person would: an edit the page's history records.
        window.makeFirstResponder(editor.webView)
        _ = try await editor.webView.callAsyncJavaScript(
            "const c = document.querySelector('.cm-content'); c.focus(); document.execCommand('insertText', false, 'typed '); return 1",
            contentWorld: .page)
        try await eventually { await editor.currentCode() == "typed a = 1\n" }

        // The help room takes the same controller: a new SwiftUI view in a new place, the old one gone.
        window.contentView = NSView()
        let helpRoom = NSHostingView(rootView: VStackHost(controller: editor))
        window.contentView = helpRoom
        try await eventually("the editor is in the help room's window") { editor.webView.superview != nil && editor.webView.window === window }
        #expect(await editor.currentCode() == "typed a = 1\n", "the text came across")
        _ = try await editor.webView.callAsyncJavaScript(
            "document.querySelector('.cm-content').dispatchEvent(new KeyboardEvent('keydown', {key: 'z', code: 'KeyZ', metaKey: true, bubbles: true, cancelable: true})); return 1",
            contentWorld: .page)
        try await eventually { await editor.currentCode() == "a = 1\n" }
        window.close()
    }

    /// The help room's editor sits deeper in its own view tree than practice's.
    private struct VStackHost: View {
        let controller: EditorController
        var body: some View { VStack { Text("Help"); EditorWebView(controller: controller) } }
    }
}
