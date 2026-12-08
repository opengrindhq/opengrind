import AppKit
import Foundation
import SwiftUI
import Synchronization
import OpenGrindCore
import OpenGrindLLM
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// The practice's editor back on screen after help, however help ends. The editor area once stayed blank after the
/// teacher ended help herself ([END]); Turn off help never showed it. These run the whole window (`RootView`) on a scripted teacher.
@MainActor
@Suite("Help gives the editor back", .serialized)
struct HelpEditorReturnTests {
    /// The teacher: the help room's opening line, then a close with [END] whatever the person says.
    private static func models() -> ChatModels {
        let lines = [
            "Hi, I'm Sam. Let's look at where you are. What's tripping you up?",
            "[END] Glad it clicked. Good luck with the rest.",
        ]
        let counter = Mutex(0)
        let talker = ScriptedChatModel(
            script: .handler { _, _ in
                let index = counter.withLock { n in defer { n += 1 }; return n }
                return ScriptedChatModel.Response(lines[min(index, lines.count - 1)], usage: Usage(inputTokens: 10, outputTokens: 10))
            },
            pacing: .instant, providerName: "fake-teacher")
        let thinker = ScriptedChatModel(
            script: .handler { _, _ in ScriptedChatModel.Response("{}", usage: Usage(inputTokens: 1, outputTokens: 1)) },
            pacing: .instant, providerName: "fake-thinker")
        return ChatModels(talker: talker, thinker: thinker, report: thinker)
    }

    private struct Window {
        let app: AppModel
        let practice: PracticeModel
        let window: NSWindow
    }

    /// A practice room in a real window, with its editor loaded and code typed.
    private func practiceInAWindow(_ temp: TemporaryDirectory, build: Bool = false) async throws -> Window {
        let app = RoomFixtures.app(root: temp.url, questionsOnDisk: false)
        let practice = build ? HelpBuildRoomTests.model(.implementation) : PracticeFixtures.model(runner: RecordingRunner(), store: app.store)
        app.showPractice(practice)
        let window = NSWindow(contentRect: NSRect(x: 0, y: 0, width: 1400, height: 900), styleMask: [.titled, .resizable],
                              backing: .buffered, defer: false)
        window.isReleasedWhenClosed = false
        window.contentView = NSHostingView(rootView: RootView(app: app))
        window.orderFront(nil)
        try await eventually { practice.editor.isReady }
        if !build { await practice.editor.setCode("def has_pair_with_gap(nums, k):\n    return 'mine'\n") }
        practice.codeSource = { [editor = practice.editor] in await editor.currentCode() }
        return Window(app: app, practice: practice, window: window)
    }

    /// Help joined over the practice, on the fake teacher, its first line said.
    private func joinHelp(_ w: Window) async throws -> InterviewModel {
        let problem = w.practice.build != nil ? try #require(w.practice.helpDossier) : w.practice.problem
        var setup = InterviewSetup(problem: problem, language: w.practice.language, mode: .text, kind: .help)
        setup.help = await w.practice.helpSeed(earlier: [], past: [])
        let session = InterviewSession(
            setup: setup, settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(Self.models()), runner: RecordingRunner(), store: w.app.store,
                                      baseEngineSettings: DemoInterview.engineSettings))
        await session.prepare()
        try await session.start()
        let room = InterviewModel(session: session, initialState: await session.state, settings: OpenGrindSettings(), isDemo: true,
                                  store: w.app.store, joining: (w.practice, w.practice.helpHandover))
        room.codeReadTimeout = hangLimit
        w.app.enterHelp(room, over: w.practice)
        try await eventually { room.snapshot.transcript.contains { $0.speaker == .interviewer && $0.end != nil } }
        try await showing(w.practice.editor.webView, in: w.window, "the help room shows the editor")
        return room
    }

    /// Lets the windows lay out what changed. A check that the editor is showing waits for it with `showing`, not on this.
    private func settle() async throws {
        for _ in 0..<6 {  // waits: lays the windows out; the check that waits uses showing(_:in:)
            try await Task.sleep(for: .milliseconds(50))
            NSApp?.windows.forEach { $0.contentView?.layoutSubtreeIfNeeded() }
        }
    }

    /// Waits, laying the windows out, until `view` shows in `window`.
    private func showing(_ view: NSView, in window: NSWindow, _ message: String) async throws {
        try await eventually(message) {
            NSApp?.windows.forEach { $0.contentView?.layoutSubtreeIfNeeded() }
            return Self.isShowing(view, in: window)
        }
    }

    /// In the window, not hidden itself or by anything above it, with a size.
    static func isShowing(_ view: NSView, in window: NSWindow) -> Bool {
        guard view.window === window, !view.isHiddenOrHasHiddenAncestor else { return false }
        return view.frame.width > 100 && view.frame.height > 100
    }

    private func expectEditorBack(_ w: Window, _ how: String, code: String = "def has_pair_with_gap(nums, k):\n    return 'mine'\n") async throws {
        #expect(w.app.practice === w.practice && w.app.interview == nil && !w.practice.isHelpOn, "\(how): back in practice")
        try await showing(w.practice.editor.webView, in: w.window, "\(how): editor shown")
        #expect(await w.practice.editor.currentCode() == code, "\(how): the code")
        #expect(w.practice.panel.shown == .code, "\(how): the practice's own pane")
    }

    /// The bug: the teacher closes with [END] and the practice room comes back with no editor.
    @Test(.timeLimit(.minutes(10)))
    func theTeachersEndGivesTheEditorBack() async throws {
        let temp = TemporaryDirectory()
        let w = try await practiceInAWindow(temp)
        defer { w.window.close() }
        let room = try await joinHelp(w)
        room.draft = "I've got it now, I don't need help anymore."
        room.send()
        try await eventually { w.app.practice === w.practice && w.app.interview == nil && !w.app.isTurningOffHelp }
        try await expectEditorBack(w, "[END]")
    }

    /// Turn off help (and Back, which calls it) does the same.
    @Test(.timeLimit(.minutes(10)))
    func turnOffHelpGivesTheEditorBack() async throws {
        let temp = TemporaryDirectory()
        let w = try await practiceInAWindow(temp)
        defer { w.window.close() }
        _ = try await joinHelp(w)
        await w.app.turnOffHelp()
        try await expectEditorBack(w, "Turn off help")
    }

    /// The help room on its board when help ends: the practice comes back on the pane it had, with the editor shown.
    @Test(.timeLimit(.minutes(10)))
    func endingOnTheBoardGivesTheEditorBack() async throws {
        let temp = TemporaryDirectory()
        let w = try await practiceInAWindow(temp)
        defer { w.window.close() }
        let room = try await joinHelp(w)
        room.showPane(.board)
        try await settle()
        room.draft = "Thanks, that's all."
        room.send()
        try await eventually { w.app.practice === w.practice && w.app.interview == nil && !w.app.isTurningOffHelp }
        try await expectEditorBack(w, "[END] on the board")
    }

    /// Turn off help from the board.
    @Test(.timeLimit(.minutes(10)))
    func turnOffOnTheBoardGivesTheEditorBack() async throws {
        let temp = TemporaryDirectory()
        let w = try await practiceInAWindow(temp)
        defer { w.window.close() }
        let room = try await joinHelp(w)
        room.showPane(.board)
        try await settle()
        await w.app.turnOffHelp()
        try await expectEditorBack(w, "Turn off help on the board")
    }

    /// Continue as practice: the interview's drawing opens on the practice's board, not a blank one.
    @Test func continuingAsPracticeKeepsTheDrawing() {
        let handover = PracticeHandover(
            problem: PracticeFixtures.dossier(), isRandom: false, language: .python, code: "x = 1\n", elapsed: 60, targetMinutes: 45,
            boardScene: #"{"elements":[{"id":"a"}]}"#, pane: .board)
        let practice = PracticeFixtures.model(handover: handover)
        #expect(practice.board.latestScene == handover.boardScene)
        #expect(practice.panel.shown == .board)
    }

    /// A Build room: its files' editor comes back shown too, from the help room's board.
    @Test(.timeLimit(.minutes(10)))
    func aBuildRoomGetsItsEditorBack() async throws {
        let temp = TemporaryDirectory()
        let w = try await practiceInAWindow(temp, build: true)
        defer { w.window.close() }
        let code = try #require(await w.practice.editor.currentCode())
        let room = try await joinHelp(w)
        room.showPane(.board)
        try await settle()
        await w.app.turnOffHelp()
        try await expectEditorBack(w, "Build", code: code)
    }
}
