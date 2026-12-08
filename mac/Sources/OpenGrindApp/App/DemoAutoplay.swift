import AppKit
import Foundation
import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// `--demo --autoplay`: plays the candidate's side of the demo interview through the room's own
/// controls, then tours the other screens, so an unattended launch exercises what a person
/// would: typed turns, the editor bridge (`setCode`, then Run through `getCode`), the runner, a
/// failing and a passing run, the debug drawer, the Appearance setting switched to the other
/// appearance and back while the room is open (and again in Settings), the room as voice and
/// text-in-voice-out would draw it, the collapsed interviewer pane, the interviewer ending the
/// interview, the report, History, a problem's setup with its statement peeked and its dossier
/// open, the voice sample playing (silently: the demo's player makes no sound), a blocked
/// start, a random pick, practice (setup, the room, a hint, runs
/// and the solution's confirmation, then the attempt in History), every Settings pane, dropdown lists open (the library's Practised
/// filter, the Models pane's provider, model and effort lists, the voice engine), cloned voices
/// in Settings → Voice and Add a voice recording, uploading, cloning and previewing (all with
/// the demo's stand-ins: no microphone, no sound) and the first-run sheet.
/// The whiteboard is toured in the room and in practice: its tab, stacked, side by side and the
/// narrow fallback (DemoAutoplay+Board.swift). Each step is logged ("Autoplay: …") and followed by a
/// pause, so screenshots can be taken from outside.
@MainActor
enum DemoAutoplay {
    static func step(_ message: String) { Log.notice("Autoplay: \(message)") }
    static func pause(_ seconds: Double) async { try? await Task.sleep(for: .seconds(seconds)) }

    static func waitFor(_ what: String, timeout: Double = 30, _ condition: () -> Bool) async -> Bool {
        let deadline = Date().addingTimeInterval(timeout)
        while !condition() {
            if Date() > deadline {
                Log.error("Autoplay: timed out waiting for \(what)")
                return false
            }
            await pause(0.1)
        }
        return true
    }

    /// Where `--snapshots` saves pictures of each step; nil when not asked for.
    private static var snapshots: URL?

    /// Saves the app's windows when `--snapshots` was given.
    static func snap(_ name: String) async {
        guard let snapshots else { return }
        await pause(0.8)  // let SwiftUI and the editor settle
        await WindowSnapshot.saveAll(name, into: snapshots)
    }

    static func run(_ room: InterviewModel, app: AppModel) async {
        snapshots = app.options.snapshotDirectory
        if app.options.boardTourOnly {
            if await waitFor("the problem to be presented", { room.snapshot.problemRevealed }) {
                await pause(2)
                await boardTour(room, app: app, name: "room", sideKey: RoomDefaults.showInterviewerKey)
            }
            // A live interview holds up quitting; end it and leave first, as the failure tour does.
            room.end()
            _ = await waitFor("the demo room to finish", timeout: 60) { room.result != nil }
            app.leaveRoom()
            await pause(2)
        } else if app.options.reportTourOnly {
            await DemoReportTour.run(room, app: app, snap: snap)
        } else if app.options.learnTourOnly {
            // The demo's own interview isn't Learn: end it and leave, then tour Learn.
            room.end()
            _ = await waitFor("the demo room to finish", timeout: 60) { room.result != nil }
            app.leaveRoom()
            await pause(2)
            await DemoLearnTour.run(app, snap: snap)
        } else if app.options.helpTourOnly {
            room.end()
            _ = await waitFor("the demo room to finish", timeout: 60) { room.result != nil }
            app.leaveRoom()
            await pause(2)
            await DemoHelpTour.run(app, snap: snap)
        } else if app.options.settingsTourOnly {
            room.end()
            _ = await waitFor("the demo room to finish", timeout: 60) { room.result != nil }
            app.leaveRoom()
            await pause(2)
            await settingsPanes(app)
        } else if app.options.failureTourOnly {
            room.end()
            _ = await waitFor("the demo room to finish", timeout: 60) { room.result != nil }
            app.leaveRoom()
            await pause(2)
        } else {
            await interview(room, app: app)
            await tour(app)
        }
        if !app.options.reportTourOnly && !app.options.boardTourOnly && !app.options.learnTourOnly && !app.options.helpTourOnly && !app.options.settingsTourOnly {
            await DemoFailureTour.run(app, snap: snap)
        }
        if snapshots != nil {
            step("snapshots done; quitting")
            await pause(1.5)  // a sheet still closing makes AppKit ignore the terminate
            NSApp.terminate(nil)
            await pause(5)
            Log.error("Autoplay: still running 5 s after terminate; exiting")
            exit(0)
        }
    }

    private static func interview(_ room: InterviewModel, app: AppModel) async {
        func interviewerLines() -> Int {
            room.snapshot.transcript.filter { $0.speaker == .interviewer && $0.end != nil }.count
        }
        func say(_ text: String) async {
            let before = interviewerLines()
            room.draft = text
            room.send()
            step("sent “\(text)”")
            _ = await waitFor("the interviewer's reply") { interviewerLines() > before || !room.isLive }
        }

        guard await waitFor("the problem to be presented", { room.snapshot.problemRevealed }) else { return }
        step("problem revealed; phase \(room.snapshot.phase.displayName)")
        await pause(3)
        logHitTests()
        await snap("room-problem")
        await roomLayouts()
        await boardTour(room, app: app, name: "room", sideKey: RoomDefaults.showInterviewerKey)
        await say("Can the input be empty?")
        await pause(2)
        await say("I'd make one pass and keep the best answer so far, plus whatever I need to extend it.")
        await snap("room-approach")
        room.showDebugDrawer = true
        step("debug drawer open")
        await pause(2)
        await snap("room-debug-drawer")
        room.showDebugDrawer = false
        await say("What would the complexity be? Linear time, constant space I think.")
        await pause(2)

        // A failing run first: the starter code returns nothing.
        step("running the starter code")
        room.runCode()
        _ = await waitFor("the starter's run", timeout: 60) { room.snapshot.latestRun != nil && !room.isRunningCode }
        step("starter run: \(room.runSummary?.headline ?? "no result")")
        await pause(1.5)
        await snap("room-failing")

        let reference = room.setup.problem.solutionLadder.first(where: \.optimal)?.referencePython
        if room.setup.language == .python || room.setup.language == .sql, let reference {
            await room.editor.setCode(reference)
            step("editor set to the reference solution")
        }
        await pause(1.5)
        if snapshots == nil { await shortcuts(room) }
        let before = room.snapshot.latestRun
        // Three quick presses: one run, two dropped (the queued-runs fix).
        room.runCode()
        room.runCode()
        room.runCode()
        _ = await waitFor("the run's result", timeout: 60) { room.snapshot.latestRun != before && !room.isRunningCode }
        step("run finished: \(room.runSummary.map { $0.headline + ($0.hiddenSummary.map { "; " + $0 } ?? "") } ?? "no result"); runs started \(room.runsStarted) of \(room.runRequests) requests")
        await pause(3)
        await snap("room-tests")
        await flipAppearance(app, editor: room.editor, name: "room")
        await languageTour(room)

        room.previewMode = .voice
        step("drawing the room as voice mode would (the session stays text)")
        await snap("room-voice")
        await hearingRoom(room)
        room.previewMode = .textInVoiceOut
        await snap("room-text-voice-out")
        room.previewMode = nil
        UserDefaults.standard.set(false, forKey: RoomDefaults.showInterviewerKey)
        step("interviewer pane collapsed")
        await pause(1)
        await snap("room-interviewer-collapsed")
        UserDefaults.standard.set(true, forKey: RoomDefaults.showInterviewerKey)
        await pause(1)
        room.isConfirmingEnd = true
        await snap("room-end-confirmation")
        room.isConfirmingEnd = false

        // The interviewer's drawing switches tabs only in Tabs: the remembered
        // layout is set aside until the interview ends (`UserDefaults` is shared with other copies).
        let savedLayout = UserDefaults.standard.object(forKey: EditorPanelDefaults.layoutKey)
        EditorPanelCommands.setLayout(.tabs)
        room.showPane(.code)
        defer {
            if let savedLayout { UserDefaults.standard.set(savedLayout, forKey: EditorPanelDefaults.layoutKey) }
            else { UserDefaults.standard.removeObject(forKey: EditorPanelDefaults.layoutKey) }
        }
        var turn = 0
        var photographedDrawing = false
        while room.isLive, turn < 8 {
            turn += 1
            await say(turn == 1 ? "I think that's done." : "Okay.")
            await pause(1.5)
            // A question with no board data draws nothing, and this step is left out.
            if !photographedDrawing, !room.snapshot.boardDrawings.isEmpty {
                photographedDrawing = true
                await interviewerDrawingTour(room)
            }
        }
        step("interview over")
        // Settings → Interview asks by default: the tour photographs the question and writes it.
        if await waitFor("the end screen", timeout: 60, { room.isAskingForReport || room.result?.report != nil }), room.isAskingForReport {
            await snap("report-choice")
            await room.chooseWriteReport()
        }
        _ = await waitFor("the report", timeout: 60) { room.reportDocument?.report != nil }
        if let saved = room.savedSession {
            step("report shown: \(saved.report?.overall.displayName ?? "no report"); \(saved.transcript.count) transcript lines")
        }
        await pause(4)
        await snap("report")
    }

    /// The statement panel's page scrolled to its figure, the room resized by hand (a wider
    /// statement, the interviewer dragged down to its strip), and Read. The widths are put
    /// back as they were: they are shared with any other copy of the app through `UserDefaults`.
    private static func roomLayouts() async {
        if await scrollStatement(to: "figure") { await snap("room-figure") }
        await scrollStatement(to: "#doc > :first-child")
        let defaults = UserDefaults.standard
        let saved = [RoomDefaults.statementWidthKey, RoomDefaults.interviewerWidthKey].map { ($0, defaults.object(forKey: $0)) }
        defaults.set(540.0, forKey: RoomDefaults.statementWidthKey)
        defaults.set(Double(RoomColumnLayout.stripWidth), forKey: RoomDefaults.interviewerWidthKey)
        step("room resized: statement 540, interviewer as the strip")
        await pause(1)
        await snap("room-resized")
        for (key, value) in saved {
            if let value { defaults.set(value, forKey: key) } else { defaults.removeObject(forKey: key) }
        }
        await pause(0.5)
        RoomLayoutState.shown?.reading = true
        step("Read on")
        await pause(1)
        await snap("room-reading")
        if await scrollStatement(to: "figure") { await snap("room-reading-figure") }
        await scrollStatement(to: "#doc > :first-child")
        RoomLayoutState.shown?.reading = false
        step("Read off")
        await pause(1)
    }

    /// Scrolls the room's statement page so `selector` is in view, through the app's own
    /// script world (the page runs no script of its own). False when nothing matched.
    @discardableResult
    private static func scrollStatement(to selector: String) async -> Bool {
        guard let window = NSApp.windows.first(where: { $0.isVisible && $0.canBecomeMain }),
              let root = window.contentView?.superview,
              let page = descendants(of: root).compactMap({ $0 as? StatementWKWebView }).first(where: { !$0.passesScrollWheel })
        else { return false }
        let script = "(() => { const e = document.querySelector('\(selector)'); if (!e) return false; e.scrollIntoView({block: 'start'}); return true; })()"
        let found = (try? await page.evaluateJavaScript(script, in: nil, contentWorld: .defaultClient)) as? Bool ?? false
        step("statement page scrolled to \(selector): \(found)")
        await pause(0.4)
        return found
    }

    /// Scrolls the biggest scroll view of the front sheet (or window) by `offset` points.
    static func scrollFront(to offset: CGFloat) async {
        guard let window = NSApp.windows.last(where: { $0.isVisible && $0.isSheet }) ?? NSApp.windows.first(where: { $0.isVisible && $0.canBecomeMain }),
              let root = window.contentView,
              let scroll = descendants(of: root).compactMap({ $0 as? NSScrollView })
                .max(by: { $0.bounds.width * $0.bounds.height < $1.bounds.width * $1.bounds.height })
        else { return }
        let height = scroll.documentView?.bounds.height ?? 0
        let y = min(offset, max(0, height - scroll.contentView.bounds.height))
        scroll.contentView.scroll(to: NSPoint(x: 0, y: y))
        scroll.reflectScrolledClipView(scroll.contentView)
        step("scrolled \(type(of: scroll)) to \(Int(y)) of \(Int(height))")
        await pause(0.5)
    }

    /// The Appearance setting changed at runtime, the way a person changes it: to the other
    /// appearance and a picture, then back and another. Each picture must be wholly in the
    /// appearance it names, the editor's page included, whose theme and background are logged.
    static func flipAppearance(_ app: AppModel, editor: EditorController?, name: String) async {
        let original = app.appearance
        let wasDark = NSApp.effectiveAppearance.bestMatch(from: [.aqua, .darkAqua]) == .darkAqua
        app.appearance = wasDark ? .light : .dark
        step("appearance set to \(app.appearance.rawValue) at runtime")
        await pause(1)
        if let editor { step("editor page after the switch: \(await editor.pageTheme())") }
        await snap("\(name)-appearance-\(wasDark ? "light" : "dark")")
        app.appearance = original
        step("appearance set back to \(original.rawValue)")
        await pause(1)
        if let editor { step("editor page after switching back: \(await editor.pageTheme())") }
        await snap("\(name)-appearance-back")
    }

    /// The Models pane's lists, open: providers; Claude's and Gemini's models; effort on a Claude
    /// talker and a Gemini thinker; a server's models (not reachable unless one runs). The
    /// thinker and dossier are moved for the pictures and put back after.
    private static func modelLists(_ app: AppModel) async {
        let saved = app.settings.models
        await openList("models.talker.provider", name: "settings-models-provider-list")
        await openList("models.talker.model", name: "settings-models-claude-model-list")
        await openList("models.talker.effort", name: "settings-models-claude-effort-list")
        // The Teacher's provider list is the last on the pane: opened twice, to see the list whole each time.
        await openList("models.teacher.provider", name: "settings-models-teacher-provider-list")
        await openList("models.teacher.provider", name: "settings-models-teacher-provider-list-again")
        app.settings.models.switchProvider(of: .thinker, to: .gemini)
        step("thinker moved to Gemini: \(app.settings.models.thinker.model), \(app.settings.models.thinker.effort.rawValue)")
        await pause(1)
        await openList("models.thinker.model", name: "settings-models-gemini-model-list")
        await openList("models.thinker.effort", name: "settings-models-gemini-effort-list")
        // A talker on a model with named levels has a fixed line, not a list. Opening the
        // talker's provider list scrolls it back into view.
        app.settings.models.switchProvider(of: .talker, to: .openai)
        DropdownRegistry.open("models.talker.provider")
        await pause(0.5)
        DropdownRegistry.closeAll()
        await snap("settings-models-talker-fixed-effort")
        app.settings.models.switchProvider(of: .report, to: .ollama)
        step("report moved to Ollama")
        await pause(1)
        // The list asks the server as it opens; give a refused connection time to come back.
        await openList("models.report.model", name: "settings-models-server-model-list", settle: 3)
        app.settings.models = saved
        step("models put back")
        await pause(1)
    }

    /// A demo cloned voice in Settings → Voice and in its list, then Add a voice at each stage:
    /// recording (from `SyntheticRecordingInput`, never the microphone), the take, an upload
    /// with its 10 s window (made-up samples, no file), cloning and the preview (the demo's
    /// stand-in, which makes no voice). Everything added is deleted again.
    private static func clonedVoices(_ app: AppModel) async {
        guard app.options.demo else { return }
        let voiceBefore = app.settings.voice
        let demo = ClonedVoice(name: "Priya (demo)", created: Date().addingTimeInterval(-2 * 86_400), seconds: 9.4)
        do {
            try app.clonedVoiceFiles.write(DemoSpeech.samples(seconds: 9.4), for: demo.id)
        } catch {
            Log.error("Autoplay: couldn't write the demo voice's clip: \(error.localizedDescription)")
        }
        app.addClonedVoice(demo)
        step("added a demo cloned voice; voice is \(app.settings.voice.voice ?? "default")")
        await pause(1)
        await snap("settings-voice-clones")
        await openList("Voice", name: "settings-voice-list")

        app.presentAddVoice(host: nil)
        guard let sheet = app.addVoice else {
            Log.error("Autoplay: Add a voice didn't open")
            return
        }
        step("Add a voice open")
        await pause(1.2)
        await snap("add-voice-record")
        await sheet.recorder.record()
        step("recording from the demo's made-up input: \(sheet.recorder.phase)")
        _ = await waitFor("four seconds of recording", timeout: 10) { sheet.recorder.elapsed >= 4 }
        await snap("add-voice-recording")
        _ = await waitFor("seven seconds of recording", timeout: 10) { sheet.recorder.elapsed >= 7 }
        sheet.recorder.stop()
        step("recorded \(String(format: "%.1f", sheet.recorder.elapsed)) s: \(sheet.recorder.phase), \(sheet.recorder.problem ?? "no problem")")
        await snap("add-voice-recorded")

        sheet.source = .upload
        await snap("add-voice-upload-empty")
        sheet.setUpload(.init(fileName: "Priya_intro_call.m4a", samples: DemoSpeech.samples(seconds: 26.4)), start: 7.5)
        step("upload: 26.4 s, window \(sheet.window.map { "\($0)" } ?? "none"), problem \(sheet.clipProblem ?? "none")")
        await snap("add-voice-upload")

        let cloning = Task { await sheet.clone() }
        _ = await waitFor("the encoder download step", timeout: 10) {
            if case .cloning(.downloadingEncoder(let fraction)) = sheet.stage { return (fraction ?? 0) >= 0.3 }
            return false
        }
        await snap("add-voice-cloning")
        await cloning.value
        step("clone: \(sheet.stage)")
        await snap("add-voice-preview")
        if let made = sheet.pendingVoice {
            // The demo's sample player is silent.
            app.voiceSample.toggle(.clone(made.id), interviewer: app.settings.interview.interviewerName)
            _ = await waitFor("the cloned voice's sample to play", timeout: 10) { app.voiceSample.phase == .playing }
            step("cloned voice sample: \(app.voiceSample.phase)")
            await snap("add-voice-preview-sample")
            app.voiceSample.stop()
        }

        await sheet.cancel()
        app.closeAddVoice(saving: nil)
        await pause(1)
        app.deleteClonedVoice(demo.id)
        app.settings.voice = voiceBefore
        step("demo voice deleted; \(app.settings.clonedVoices.count) cloned voices left")
        await pause(0.5)
    }

    /// Opens a dropdown as a click would (`DropdownRegistry`), photographs it, closes it.
    static func openList(_ name: String, name picture: String, settle: Double = 0) async {
        guard DropdownRegistry.open(name) else {
            Log.error("Autoplay: no dropdown named \(name) on screen")
            return
        }
        step("opened the \(name) list")
        await pause(0.4 + settle)
        await snap(picture)
        DropdownRegistry.closeAll()
        await pause(0.4)
    }

    /// Whether a click at the centre of the views the design puts in the toolbar row reaches
    /// them, or the title bar takes it. In-process `hitTest`, no events posted.
    private static func logHitTests() {
        guard let window = NSApp.windows.first(where: { $0.isVisible && $0.canBecomeMain }),
              let frame = window.contentView?.superview else { return }
        for view in descendants(of: frame) where view is NSTextField || String(describing: type(of: view)).contains("WKWebView") {
            let center = frame.convert(NSPoint(x: view.bounds.midX, y: view.bounds.midY), from: view)
            let hit = frame.hitTest(center)
            let reaches = hit.map { $0 === view || $0.isDescendant(of: view) } ?? false
            step("hit test \(type(of: view)) at y \(Int(window.frame.height - center.y)): \(reaches ? "reaches it" : "taken by \(hit.map { String(describing: type(of: $0)) } ?? "nothing")")")
        }
    }

    private static func descendants(of view: NSView) -> [NSView] {
        view.subviews + view.subviews.flatMap(descendants(of:))
    }

    /// Presses the room's shortcuts as real key events posted to this process, and logs what
    /// happened: ⌘↩ should run exactly once with the editor focused (CodeMirror handles it, and
    /// the menu item must not fire too) and once without (the menu item); ⇧⌘D should toggle the
    /// drawer and ⌘. ask to end. Every ⌘-key press that reaches the app is logged too, because on
    /// a shared desktop a press can be swallowed before it arrives (another app's global hot key,
    /// the app losing focus), and then the check says nothing about the app.
    private static func shortcuts(_ room: InterviewModel) async {
        guard let window = NSApp.windows.first(where: { $0.isVisible && $0.canBecomeMain }) else {
            Log.error("Autoplay: no window for the shortcut check")
            return
        }
        // Menu key equivalents only reach an active app's menu.
        let wasActive = NSApp.isActive
        NSApp.activate()
        window.makeKeyAndOrderFront(nil)
        await pause(0.5)
        step("shortcut check: app active \(NSApp.isActive) (before activating: \(wasActive)), window key \(window.isKeyWindow)")

        func runs(_ what: String, expected: Int) async {
            let requests = room.runsStarted
            let before = room.snapshot.latestRun
            press("\r", keyCode: 36, [.command], in: window)
            _ = await waitFor("the run's result (\(what))", timeout: 10) { room.snapshot.latestRun != before && !room.isRunningCode }
            await pause(1)  // a second, unwanted run would have started by now
            let fired = room.runsStarted - requests
            step("⌘↩ \(what): \(fired) run\(fired == 1 ? "" : "s") (expected \(expected))\(fired == expected ? "" : " MISMATCH")")
        }

        // Which key presses actually reach the app (a global hot key elsewhere can swallow one).
        let monitor = NSEvent.addLocalMonitorForEvents(matching: .keyDown) { event in
            if event.modifierFlags.contains(.command) {
                step("key down reached the app: \(event.charactersIgnoringModifiers?.debugDescription ?? "?") keyCode \(event.keyCode)")
            }
            return event
        }
        defer { monitor.map(NSEvent.removeMonitor) }
        room.editor.focus()
        await pause(0.8)
        await runs("with the editor focused", expected: 1)
        window.makeFirstResponder(nil)
        await pause(0.5)
        await runs("with nothing focused", expected: 1)

        let drawer = room.showDebugDrawer
        press("d", keyCode: 2, [.command, .shift], in: window)
        await pause(0.5)
        step("⇧⌘D toggled the debug drawer: \(room.showDebugDrawer != drawer)")
        press("d", keyCode: 2, [.command, .shift], in: window)
        await pause(0.5)

        press(".", keyCode: 47, [.command], in: window)
        await pause(0.8)
        step("⌘. asked to end the interview: \(room.isConfirmingEnd)")
        room.isConfirmingEnd = false
        await pause(0.5)
    }

    /// A key press posted to this process through the window server (`CGEvent.postToPid`), so it
    /// arrives like a real one and takes AppKit's whole route: menu key equivalents, then the key
    /// window's first responder. It skips the window server's global hot keys, though: a
    /// shortcut the system owns (⌥⌘D hides the Dock) still "works" here.
    private static func press(_ key: String, keyCode: UInt16, _ modifiers: NSEvent.ModifierFlags, in window: NSWindow) {
        var flags = CGEventFlags()
        if modifiers.contains(.command) { flags.insert(.maskCommand) }
        if modifiers.contains(.option) { flags.insert(.maskAlternate) }
        if modifiers.contains(.shift) { flags.insert(.maskShift) }
        let source = CGEventSource(stateID: .combinedSessionState)
        for down in [true, false] {
            guard let event = CGEvent(keyboardEventSource: source, virtualKey: CGKeyCode(keyCode), keyDown: down) else { continue }
            event.flags = flags
            event.postToPid(ProcessInfo.processInfo.processIdentifier)
        }
    }

    /// Every Settings pane and what opens in it. `--settings-tour` plays only this.
    private static func settingsPanes(_ app: AppModel) async {
        for pane in SettingsPane.allCases {
            app.showSettings(pane)
            step("showing Settings → \(pane.title)")
            await pause(2)
            await snap("settings-\(pane.rawValue)")
            if pane == .appearance { await flipAppearance(app, editor: nil, name: "settings") }
            if pane == .models { await modelLists(app) }
            if pane == .voice {
                await openList("Engine", name: "settings-voice-engine-list")
                await hearingSettings(app)
                await clonedVoices(app)
            }
        }
    }

    private static func tour(_ app: AppModel) async {
        app.leaveRoom()
        _ = await waitFor("History", timeout: 10) { app.section == .history && !app.historyPath.isEmpty }
        step("showing the session's report in History")
        await pause(4)
        await snap("history-report")
        app.historyPath = []
        await pause(2)
        await snap("history")

        app.section = .explore
        app.selectedProblemID = app.visibleProblems.first?.id
        step("showing the setup for \(app.selectedProblemID ?? "nothing")")
        await pause(4)
        logHitTests()
        await snap("library-setup")
        await openList("library.practised", name: "library-practised-list")
        if let setup = app.setup {
            setup.kind = .interview
            await pause(1)
            await snap("start-sheet-interview")
            await setup.inspectDossier()
            await pause(1.5)
            await snap("dossier-inspector")
            await scrollFront(to: 420)
            await snap("dossier-inspector-figure")
            setup.inspectedDossier = nil
            await pause(1)
        }
        app.selectedProblemID = nil
        await pause(1)

        // A blocked start: text in, voice out needs speech, which the demo doesn't have. This
        // mode never asks for the microphone.
        app.selectedProblemID = app.visibleProblems.dropFirst().first?.id
        await pause(1)
        if let setup = app.setup {
            setup.mode = .textInVoiceOut
            await snap("setup-voice-modes")
            // The voice sample, pressed: the demo's player loads and "plays" without a sound.
            app.voiceSample.toggle(setup.voice, interviewer: setup.interviewerName)
            _ = await waitFor("the voice sample to play", timeout: 10) { app.voiceSample.phase == .playing }
            step("voice sample: \(app.voiceSample.phase)")
            await snap("setup-voice-sample")
            app.voiceSample.stop()
            await setup.start()
            step("start in text in, voice out: \(setup.stage)")
            await pause(1)
            await snap("setup-blocked")
            await setup.cancel()
            setup.mode = .text
        }

        app.filters.difficulties = [.medium, .hard]
        step("filtered to \(app.filters.randomScope(companyName: app.companyName)): \(app.visibleProblems.count) problems")
        await pause(2)
        app.startRandomInterview()
        step("showing a random pick's setup (\(app.setup?.title ?? "none"))")
        await pause(3)
        await snap("random-pick")
        app.filters = LibraryFilters()

        await practiceTour(app)
        await DemoLearnTour.run(app, snap: snap)

        await settingsPanes(app)

        app.section = .explore
        app.isOnboardingPresented = true
        step("showing the first-run sheet")
        await pause(4)
        await snap("first-run")
        app.isOnboardingPresented = false
        await pause(1.5)
        step("tour finished")
    }
}
