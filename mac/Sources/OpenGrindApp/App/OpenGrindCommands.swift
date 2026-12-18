import OpenGrindSession
import SwiftUI

/// What the Interview menu needs from the room, published by the room as a focused scene value.
///
/// A value snapshot rather than the `InterviewModel` alone: a menu item's title and enabled
/// state must change when the interview starts, a run begins or the microphone is muted, and
/// SwiftUI re-evaluates `Commands` when a focused value changes, which is the documented way to
/// drive menu state.
///
/// The model is held weakly. SwiftUI keeps the last focused value, and the menu items' actions that captured it, after the room
/// has gone; held strongly, they kept the whole room alive (its two web pages, the session and the audio engine) until the next
/// interview.
struct RoomCommandState {
    weak var model: InterviewModel?
    var isLive: Bool
    var isRunningCode: Bool
    var usesMicrophone: Bool
    var isMuted: Bool
    var showCaptions: Bool
    var showDebugDrawer: Bool
    var hasLessonSpeed: Bool
    var lessonSpeed: Double

    @MainActor init(_ model: InterviewModel) {
        self.model = model
        isLive = model.isLive
        isRunningCode = model.isRunningCode
        usesMicrophone = model.usesMicrophone
        isMuted = model.state.isMicrophoneMuted
        showCaptions = model.showCaptions
        showDebugDrawer = model.showDebugDrawer
        hasLessonSpeed = model.hasLessonSpeed
        lessonSpeed = model.lessonSpeed
    }
}

private struct InterviewRoomKey: FocusedValueKey {
    typealias Value = RoomCommandState
}

extension FocusedValues {
    var interviewRoom: RoomCommandState? {
        get { self[InterviewRoomKey.self] }
        set { self[InterviewRoomKey.self] = newValue }
    }
}

/// View choices in the room that are remembered between interviews.
enum RoomDefaults {
    static let showInterviewerKey = "room.showInterviewer"
    static let showTranscriptKey = "room.showTranscript"
    static let showStatementKey = "room.showStatement"
    /// A With AI Codebase room's right column, the assistant (and an Interview's interviewer above it).
    static let showAssistantKey = "room.showAssistant"
    /// Learn's optional timer: off until the learner turns it on.
    static let learnTimerKey = "room.learnTimer"
}

/// Menu commands and their shortcuts (docs/mac/ui.md § Shortcuts worth knowing).
///
/// The Interview menu sits before the Window menu, so while an interview runs its ⌘M is found
/// first and mutes rather than minimising. Run's ⌘↩ also works inside the editor: CodeMirror
/// handles Cmd+Enter itself and stops the event, so the menu item doesn't fire a second run.
///
/// Items that start something new (Random interview, Welcome) are disabled from the
/// app model, not from the room's focused value, which is nil while a sheet has the keyboard.
struct OpenGrindCommands: Commands {
    let app: AppModel
    @FocusedValue(\.interviewRoom) private var focusedRoom
    @AppStorage(LibraryDefaults.showTopicsKey) private var showTopics = false
    @AppStorage(RoomDefaults.showInterviewerKey) private var showInterviewer = true
    @AppStorage(RoomDefaults.showTranscriptKey) private var showTranscript = true
    @AppStorage(LibraryDefaults.showSidebarKey) private var showSidebar = true
    @AppStorage(RoomDefaults.showStatementKey) private var showStatement = true
    @AppStorage(RoomDefaults.outputCollapsedKey) private var outputCollapsed = false
    @AppStorage(RoomDefaults.showAssistantKey) private var showAssistant = true
    @AppStorage(EditorPanelDefaults.layoutKey) private var panelLayout = PanelLayout.tabs

    /// Something takes the window: an interview, a practice or a System Design board. The
    /// library's commands rest under it.
    private var roomOpen: Bool { problemRoom || app.systemDesignPractice != nil }
    /// A room with a problem panel to hide: an interview or a practice. A
    /// System Design board has its own Hide board.
    private var problemRoom: Bool { room != nil || app.interview != nil || app.practice != nil }
    /// The open room, Learn or Interview. The room's focused value, else the app's room: SwiftUI publishes no focused value
    /// while the keyboard is in a page of the room (the editor or the board are web views), and the items that wait on it did
    /// nothing then. A stale focused value (its room gone) doesn't win over the app's room. Nil while a sheet covers the room.
    private var room: RoomCommandState? {
        // A focused value outlives its room: one whose room has gone, or isn't the app's room, is no room.
        if let focusedRoom, let model = focusedRoom.model, app.interview == nil || model === app.interview { return focusedRoom }
        guard let interview = app.interview, !interview.isRoomCovered else { return nil }
        return RoomCommandState(interview)
    }
    /// Practice has no focused value of its own: there is one practice room at most, and the
    /// app model holds it.
    private var practice: PracticeModel? { app.practice }
    /// The room whose editor panel the code, board and layout items act on.
    private var panelHost: (any EditorPanelHost)? { practice ?? room?.model ?? app.interview }
    /// A Codebase room's call: an Interview's interviewer, or help's teacher while help is on. Mute, captions and the transcript act on
    /// it as they do on the interview room's (2 Dec).
    private var call: CodebaseInterviewLink? { practice.flatMap { $0.codebaseHelp ?? $0.codebaseInterview } }

    var body: some Commands {
        // Sparkle's own check, which shows what it finds. Off in a development build, until the pointer names a feed,
        // and in a room: installing relaunches the app, which would end the session.
        CommandGroup(after: .appInfo) {
            Button("Check for Updates…") { app.updater.checkNow() }
                .disabled(!app.updater.canUpdate || roomOpen)
        }

        // Settings is a page of the window. With a room open it waits, as Back and Forward do; a paused interview's card opens the key it needs.
        CommandGroup(replacing: .appSettings) {
            Button("Settings…") { app.whenNoSheetIsUp { app.showSettings(app.settingsPane) } }
                .keyboardShortcut(",")
                .disabled(roomOpen || app.isNavigationHeld || app.isSheetUp)
        }

        // Replaces the system's sidebar item, which targets a split view the app doesn't use:
        // the library's sidebar and the room's problem panel are laid out by hand.
        CommandGroup(replacing: .sidebar) {
            if problemRoom {
                Button(showStatement ? "Hide problem" : "Show problem") { showStatement.toggle() }
                    .keyboardShortcut("s", modifiers: [.command, .control])
            } else {
                Button(showSidebar ? "Hide sidebar" : "Show sidebar") { showSidebar.toggle() }
                    .keyboardShortcut("s", modifiers: [.command, .control])
                    .disabled(roomOpen)
            }
            Picker("Appearance", selection: Binding(get: { app.appearance }, set: { app.appearance = $0 })) {
                ForEach(AppAppearance.allCases) { Text($0.title).tag($0) }
            }
            // The rooms' switch: works everywhere, a room included (the editor leaves ⌥⌘L alone; its ⇧⌘L selects every match).
            Button("Switch Light and Dark") { app.switchTheme() }
                .keyboardShortcut("l", modifiers: [.command, .option])
            // The colour theme, as Settings → Appearance → Colour lists it.
            Picker("Colour", selection: Binding(get: { app.colorTheme.id }, set: { app.colorTheme = ColorTheme.named($0) })) {
                ForEach(ColorTheme.all) { Text($0.name).tag($0.id) }
            }
            // An expanded diagram's zoom: its modal's keys, the whiteboard's (whose page answers them itself when it has the keyboard).
            // Only while one is open, so these keys stay a room's own (the board's) the rest of the time.
            if let figure = FigureZoom.Open.shared.zoom {
                Divider()
                Button("Zoom In") { figure.key(.zoomIn) }
                    .keyboardShortcut("=", modifiers: .command)
                    .disabled(!figure.canZoomIn)
                Button("Zoom Out") { figure.key(.zoomOut) }
                    .keyboardShortcut("-", modifiers: .command)
                    .disabled(!figure.canZoomOut)
                Button("Actual Size") { figure.key(.actual) }
                    .keyboardShortcut("0", modifiers: .command)
                // ⇧1 has no ⌘, so the menu takes it before the page sees it, or the page answers it and the menu never does: one zoom.
                Button("Zoom to Fit") { figure.go(.fit) }
                    .keyboardShortcut("1", modifiers: .shift)
                    .disabled(figure.fitted)
            }
            Divider()
            Toggle("Show topics", isOn: $showTopics)
                .keyboardShortcut("t", modifiers: [.command, .option])
            Divider()
            if practice?.codebase?.format.withAI == true {
                // A With AI Codebase room's right column hides and comes back (the Codebase room's designs, 21 Nov).
                Toggle("Show assistant", isOn: $showAssistant)
                    .keyboardShortcut("i", modifiers: [.command, .option])
            } else {
                // Practice has nobody on the right and no panel there.
                Toggle("Show interviewer", isOn: $showInterviewer)
                    .keyboardShortcut("i", modifiers: [.command, .option])
                    .disabled(!problemRoom || practice != nil)
            }
        }

        CommandGroup(replacing: .newItem) {
            Button("Random practice") { app.startRandom(.practice) }
                .keyboardShortcut("r", modifiers: [.command, .option])
                .disabled(roomOpen || !app.canStartRandom(.practice))
            Button("Random learn") { app.startRandom(.learn) }
                .keyboardShortcut("r", modifiers: [.command, .control])
                .disabled(roomOpen || !app.canStartRandom(.learn))
            // On a question's page ⌘R reads its solution, so there this one lets the key go.
            Button("Random interview") { app.startRandomInterview() }
                .keyboardShortcut(app.pageReadsSolution ? nil : KeyboardShortcut("r", modifiers: .command))
                .disabled(roomOpen || !app.canStartRandom(.interview))
            // A coding question, then an app task, each on its own clock: from every question.
            Button("Online assessment…") { app.startAssessmentRun() }
                .keyboardShortcut("r", modifiers: [.command, .shift])
                .disabled(roomOpen || !app.canStartAssessmentRun())
            // Like the sidebar's button: a draft can't be kept while nothing saves.
            Button("Share your interview…") { app.whenNoSheetIsUp { app.show(.share) } }
                .keyboardShortcut("p", modifiers: [.command, .shift])
                .disabled(roomOpen || app.isNavigationHeld || app.isSheetUp || app.progressIsReadOnly)
            Divider()
            Button(app.searchesCompanies ? "Search companies" : "Search questions") { app.focusSearch() }
                .keyboardShortcut("f", modifiers: .command)
                .disabled(roomOpen || app.isNavigationHeld || app.isSheetUp)
        }

        // The way back and forward. Back works in a room too, and leaves it: the editor and the
        // board let ⌘[ through. Forward rests in a room, which opens on top of the page you are on, so nothing is ahead; a
        // disabled item lets ⌘] through to the editor's indent and the board's bring forward.
        CommandMenu("Go") {
            // A Codebase room's ⌘K asks the assistant about the selected lines, so in a room Search lets the key go.
            Button("Search…") { app.toggleSearch() }
                .keyboardShortcut(roomOpen ? nil : KeyboardShortcut("k", modifiers: .command))
                .disabled(roomOpen)
            // Only once the attempt is saved and the editor is read-only: ⌘→ is the editor's end of line until then. In a system design
            // room, only while the finished card is up, with the board stepped aside.
            let designNext = app.systemDesignPractice.map { $0.finishCardUp && app.designCard(for: $0)?.next != nil } ?? false
            Button("Next question") { if designNext { app.designGoNext() } else { app.practiceGoNext() } }
                .keyboardShortcut(.rightArrow, modifiers: .command)
                .disabled(!designNext && (app.practiceStep?.next == nil || app.practiceOpening != nil || practice?.isFlagSheetOpen == true))
            Divider()
            Button("Back") { app.goBackCommand() }
                .keyboardShortcut("[", modifiers: .command)
                .disabled(!app.canGoBackCommand)
            Button("Forward") { app.whenNoSheetIsUp { app.forward() } }
                .keyboardShortcut("]", modifiers: .command)
                .disabled(roomOpen || app.isNavigationHeld || !app.canGoForward)
        }

        CommandMenu("Interview") {
            Button("Run code") {
                if let practice { practice.run() } else { room?.model?.runCode() }
            }
            .keyboardShortcut(.return, modifiers: .command)
            // Not under Back's question, which has already said how the attempt counts.
            .disabled(app.holdsRoomActions
                || (practice.map { $0.isRunningCode || $0.isFinished || $0.isFlagSheetOpen } ?? (room?.isLive != true || room?.isRunningCode == true || room?.model?.isDesign == true || room?.model?.talk != nil || room?.model?.solutionShown != nil)))
            if let call {
                Button(call.isMuted ? "Unmute microphone" : "Mute microphone") { call.toggleMute() }
                    .keyboardShortcut("m", modifiers: .command)
                    .disabled(!call.isLive || !call.usesMicrophone || practice?.isFinished == true)
            } else {
                Button(room?.isMuted == true ? "Unmute microphone" : "Mute microphone") { room?.model?.toggleMute() }
                    .keyboardShortcut("m", modifiers: .command)
                    .disabled(room?.isLive != true || room?.usesMicrophone != true)
            }
            Divider()
            if let call {
                Button(call.showCaptions ? "Hide captions" : "Show captions") { call.showCaptions.toggle() }
                    .keyboardShortcut("c", modifiers: [.command, .shift])
                    .disabled(call.readsReplies)
                // On the call's bar it opens the call; otherwise the transcript folds or opens.
                Button(call.column.callIsBar ? "Open the call" : call.showTranscript ? "Collapse transcript" : "Expand transcript") {
                    call.transcriptKey()
                }
                .keyboardShortcut("t", modifiers: .command)
            } else {
                Button(room?.showCaptions == false ? "Show captions" : "Hide captions") { room?.model?.showCaptions.toggle() }
                    .keyboardShortcut("c", modifiers: [.command, .shift])
                    .disabled(room == nil)
                Button(showTranscript ? "Collapse transcript" : "Expand transcript") { showTranscript.toggle() }
                    .keyboardShortcut("t", modifiers: .command)
                    .disabled(room == nil)
            }
            // A lesson's speed (the room's control). With ⌘, so typing never changes it; ⇧⌘. and ⇧⌘, are the board's font size.
            Button("Speak faster") { room?.model?.speedUp() }
                .keyboardShortcut(".", modifiers: [.command, .option])
                .disabled(room?.hasLessonSpeed != true || room?.isLive != true || room?.lessonSpeed == LessonSpeed.fastest)
            Button("Speak slower") { room?.model?.slowDown() }
                .keyboardShortcut(",", modifiers: [.command, .option])
                .disabled(room?.hasLessonSpeed != true || room?.isLive != true || room?.lessonSpeed == LessonSpeed.slowest)
            // ⇧⌘D, not ⌥⌘D: ⌥⌘D is the system's "Turn Dock Hiding On/Off", which the window
            // server takes before any app sees it.
            Button(room?.showDebugDrawer == true ? "Hide debug drawer" : "Show debug drawer") { room?.model?.showDebugDrawer.toggle() }
                .keyboardShortcut("d", modifiers: [.command, .shift])
                .disabled(room == nil)
            // The results panel under the code, in every coding room: folded to its one line, or open.
            Button(outputCollapsed ? "Show results" : "Hide results") { outputCollapsed.toggle() }
                .keyboardShortcut("j", modifiers: .command)
                .disabled(!problemRoom || room?.model?.isDesign == true)
            Divider()
            // The editor panel (docs/mac/ui.md § The whiteboard). ⌃Tab and ⌃⇧Tab also switch, from a
            // key monitor in the room (EditorPanel.swift says why they aren't here).
            Button("Show code") { panelHost?.showPane(.code) }
                .keyboardShortcut("1", modifiers: .command)
                .disabled(panelHost == nil)
            Button("Show board") { panelHost?.showPane(.board) }
                .keyboardShortcut("2", modifiers: .command)
                .disabled(panelHost == nil)
            Button("Next tab") { panelHost?.showNextPane() }
                .keyboardShortcut("]", modifiers: [.command, .shift])
                .disabled(panelHost == nil)
            Button("Previous tab") { panelHost?.showPreviousPane() }
                .keyboardShortcut("[", modifiers: [.command, .shift])
                .disabled(panelHost == nil)
            Picker("Code and board", selection: $panelLayout) {
                ForEach(PanelLayout.allCases) { Text($0.title).tag($0) }
            }
            Button("Next layout") { EditorPanelCommands.cycleLayout() }
                .keyboardShortcut("\\", modifiers: .command)
            Button("Swap code and board") { EditorPanelCommands.swapSides(panelLayout == .tabs ? .stacked : panelLayout) }
                .disabled(panelLayout == .tabs)
            Divider()
            // A project room's Search view and Go to file (docs/mac/ui.md § Search in a project). ⌘F stays the editor's find.
            if let practice, practice.projectFiles != nil {
                Button("Search in files") { practice.showProjectSearch() }
                    .keyboardShortcut("f", modifiers: [.command, .shift])
                    .disabled(practice.isFlagSheetOpen)
                Button("Go to file…") { practice.showQuickOpen() }
                    .keyboardShortcut("p", modifiers: .command)
                    .disabled(practice.isFlagSheetOpen)
                // Moving by names (docs/mac/ui.md § Search in a project). The editor's page takes the same keys while it has the
                // keyboard; these act at its cursor from anywhere else in the room.
                Button("Go to definition") { practice.editor.goToDefinition() }
                    .keyboardShortcut(KeyEquivalent(Character(UnicodeScalar(NSF12FunctionKey)!)), modifiers: [])
                    .disabled(practice.isFlagSheetOpen)
                Button("Find usages") { practice.editor.findUsages() }
                    .keyboardShortcut(KeyEquivalent(Character(UnicodeScalar(NSF12FunctionKey)!)), modifiers: .shift)
                    .disabled(practice.isFlagSheetOpen)
                Button("Back") { practice.goBack() }
                    .keyboardShortcut("-", modifiers: .control)
                    .disabled(!practice.navigation.canGoBack)
                Button("Forward") { practice.goForward() }
                    .keyboardShortcut("-", modifiers: [.control, .shift])
                    .disabled(!practice.navigation.canGoForward)
                Divider()
            }
            // A Codebase room's selected lines: cited in the open answer, or asked about (docs/mac/ui.md § Codebase rooms).
            if let codebase = practice?.codebase, !codebase.questionIDs.isEmpty || codebase.format.withAI {
                if !codebase.questionIDs.isEmpty {
                    Button("Cite the selected lines") { practice?.citeSelection() }
                        .keyboardShortcut("l", modifiers: .command)
                        .disabled(!codebase.canCite || practice?.isFinished == true)
                }
                if codebase.format.withAI {
                    Button("Ask about these lines") { practice?.askAboutSelection() }
                        .keyboardShortcut("k", modifiers: .command)
                        .disabled(codebase.selection == nil || practice?.isFinished == true)
                }
                Divider()
            }
            if let run = practice?.assessment {
                Button(run.stage == .part1 ? "Submit part 1…" : "End assessment") { Task { await app.finishPractice() } }
                    .keyboardShortcut(".", modifiers: .command)
                    .disabled(!(run.stage == .part1 || run.stage == .part2) || run.isHandingIn || practice?.isRunningCode == true || app.holdsRoomActions)
            } else if practice != nil {
                Button("Finish practice") { Task { await app.finishPractice() } }
                    .keyboardShortcut(".", modifiers: .command)
                    .disabled(practice?.isFinished == true || practice?.isFlagSheetOpen == true || app.holdsRoomActions)
            } else if let design = app.systemDesignPractice, room == nil {
                Button("Finish practice") { Task { await app.finishSystemDesign() } }
                    .keyboardShortcut(".", modifiers: .command)
                    .disabled(design.finished != nil || design.question == nil || app.holdsRoomActions)
            } else {
                // Learn's or the interview's End, behind the same confirmation as the room's button.
                Button(room?.model?.isLearn == true ? "End session…" : "End interview…") {
                    // In help it is the room's Finish: help off, then the practice finished.
                    if let help = room?.model?.helpActions { help.finish() } else { room?.model?.isConfirmingEnd = true }
                }
                    .keyboardShortcut(".", modifiers: .command)
                    .disabled(room?.isLive != true || app.holdsRoomActions)
            }
        }

        // Nothing in the app prints; ⌘P is Go to file in a project room.
        CommandGroup(replacing: .printItem) {}

        CommandGroup(replacing: .help) {
            Button("Welcome to OpenGrind…") { app.presentWelcome() }
                .disabled(roomOpen || app.isNavigationHeld || app.isSheetUp)
        }
    }
}
