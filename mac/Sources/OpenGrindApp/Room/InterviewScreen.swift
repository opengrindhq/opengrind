import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// The room while the interview runs; the report once it has finished.
struct InterviewScreen: View {
    @Bindable var model: InterviewModel
    let app: AppModel
    @Environment(\.colorScheme) private var colorScheme

    var body: some View {
        Group {
            if model.result != nil, !model.isLeaving {
                FinishedInterviewView(model: model, app: app)
                    .transition(.opacity)
            } else {
                InterviewRoomView(model: model, app: app)
            }
        }
        .animation(.easeInOut(duration: 0.3), value: model.result != nil)
        // The editor's page is told about every change that affects it: its own settings, and
        // the app switching appearance (a theme that matches the app follows it).
        .onChange(of: app.settings.editor) { _, settings in model.editor.apply(settings, appIsDark: colorScheme == .dark) }
        .onChange(of: colorScheme) { _, scheme in
            model.editor.apply(app.settings.editor, appIsDark: scheme == .dark)
            // The board follows the app, not the editor's own theme: it is the panel.
            model.board.apply(appIsDark: scheme == .dark)
        }
        // With a sheet up the room waits, and its menu items wait with it: ⌘↩ is the Flag sheet's Send.
        .focusedSceneValue(\.interviewRoom, model.isRoomCovered ? nil : RoomCommandState(model))
        .talkKey(model)
    }
}

/// The interview room: a top bar with the phases, then three panels on the window's base, the
/// statement, the editor (the widest, where the candidate spends the interview) and the
/// interviewer. The side panels collapse and the editor takes the width, and the dividers
/// between them drag; the choices are remembered.
///
/// Laid out by hand: `NavigationSplitView` drew the statement as the system's glass sidebar,
/// and `.inspector` beside it crashed the window on macOS 27 (docs/mac/modules/app.md § Observed).
struct InterviewRoomView: View {
    @Bindable var model: InterviewModel
    let app: AppModel
    @AppStorage(RoomDefaults.showInterviewerKey) private var showInterviewer = true
    @AppStorage(RoomDefaults.showStatementKey) private var showStatement = true

    var body: some View {
        VStack(spacing: 0) {
            RoomTopBar(model: model, app: app)
                .titleBarRow()
            // Resizable columns, a Read mode and the interviewer's strip: RoomColumns.swift.
            // Help keeps the practice's problem panel, its hints and its Show solution as they were. A card is its own problem, so
            // help on one has no problem panel.
            RoomColumns(
                statementSource: model.helpHandover?.statement ?? model, showStatement: showStatement && !model.isCardHelp, showSide: $showInterviewer,
                sideName: model.setup.interviewerName, sideWidthKey: RoomDefaults.interviewerWidthKey, sideCanBeStrip: true,
                statementWidthKey: model.isDesign ? RoomDefaults.designStatementWidthKey : RoomDefaults.statementWidthKey,
                statementDefault: model.isDesign ? RoomColumnLayout.designStatementDefault : RoomColumnLayout.statementDefault
            ) {
                Group {
                    if let talk = model.talk {
                        TalkHelpArea(place: talk, model: model)
                    } else if model.isDesign {
                        DesignBoardArea(model: model, showInterviewer: $showInterviewer)
                    } else {
                        EditorArea(model: model, app: app, showInterviewer: $showInterviewer)
                    }
                }
                .overlay { AnalysisFailureLayer(model: model, app: app) }
            } side: { isStrip in
                if isStrip { SamStrip(model: model) } else { SamPane(model: model) }
            }
            // A room with no code editor reads its question larger; a coding room keeps the page's own size.
            .environment(\.statementSize, model.isDesign || model.setup.problem.isTalk || model.talk != nil ? .reading : .regular)
            .padding([.horizontal, .bottom], Metrics.gutter)
        }
        .animation(.spring(duration: 0.35, bounce: 0.08), value: showInterviewer)
        .animation(.spring(duration: 0.35, bounce: 0.08), value: showStatement)
        .background(Palette.base)
        .ignoresSafeArea()
        .roomChrome(showStatement: $showStatement, problemToggle: !model.isCardHelp) {
            IconButton(systemImage: "sidebar.right", label: showInterviewer ? "Hide \(model.setup.interviewerName)" : "Show \(model.setup.interviewerName)",
                       help: showInterviewer
                           ? "Hide \(model.setup.interviewerName) and give the editor the width (⌥⌘I)"
                           : "Show \(model.setup.interviewerName) (⌥⌘I)") { showInterviewer.toggle() }
        }
        .navigationTitle(model.state.problem.title)
        .overlay { RoomFailureLayer(model: model, app: app) }
        .overlay {
            if model.isFinishing, !model.isLeaving {
                FinishingOverlay(
                    interviewer: model.setup.interviewerName, writesReport: model.writesReportAtEnd, estimate: model.reportEstimate,
                    learn: model.isLearn)
                    .transition(.opacity)
            }
        }
        .animation(.easeInOut(duration: 0.3), value: model.isFinishing)
        .overlay(alignment: .topTrailing) { RoomEndConfirmationLayer(model: model) }
        .animation(.easeOut(duration: 0.15), value: model.isConfirmingEnd)
        .roomFlagging(app: app, subject: { model.flagSubject }, changed: { model.roomCoverChanged(.flag, open: $0) })
    }
}

/// The room's top row, on the base beside the traffic lights: Back, the phases in the middle, and End.
private struct RoomTopBar: View {
    @Bindable var model: InterviewModel
    let app: AppModel

    var body: some View {
        RoomTopRow(trailingReserve: Metrics.roomTrailingReserve(toggles: 1), leadingToggle: !model.isCardHelp) {
            RoomBackLink(app: app)
        } centre: {
            // Help on a card or a story has no stages to show: the row says what help is on.
            if let talk = model.talk {
                TalkHelpCapsule(place: talk)
            } else {
                PhaseCapsule(current: model.snapshot.phase, progress: model.phaseProgress, learn: model.isLearn, format: model.format,
                             round: model.designRound, lesson: model.lesson)
                    // Words only: a double-click on it goes to the title bar behind.
                    .allowsHitTesting(false)
            }
        } trailing: {
            ThemeSwitchButton(app: app)
            RoomEndButton(model: model)
        }
    }
}

/// A room's top row: Back alone on the left, where a page's Back is, something centred on the window, and the room's Finish on the right. Back leaves early; Finish completes. Nothing sits beside Back, so it reads as the way back and nothing else.
struct RoomTopRow<Back: View, Centre: View, Trailing: View>: View {
    /// Room kept at the right for the toolbar's panel toggles; 12 where there are none.
    var trailingReserve: CGFloat = Metrics.roomTrailingReserve(toggles: 0)
    /// The problem's toggle is at the leading edge, before Back, so Back starts a gap past it.
    var leadingToggle = false
    @ViewBuilder let back: Back
    @ViewBuilder let centre: Centre
    @ViewBuilder let trailing: Trailing
    @Environment(\.windowIsFullScreen) private var isFullScreen

    var body: some View {
        HStack(spacing: 0) {
            back
            .padding(.leading, leading)
            .padding(.trailing, 14)
            .frame(minWidth: sideMinimum, maxWidth: .infinity, alignment: .leading)
            centre.layoutPriority(2)
            // As wide as the left side, so the middle stays the window's middle.
            HStack(spacing: 8) { trailing }
                .padding(.leading, 14)
                .padding(.trailing, trailingReserve)
                .frame(minWidth: sideMinimum, maxWidth: .infinity, alignment: .trailing)
        }
    }

    private var leading: CGFloat {
        leadingToggle ? Metrics.topRowLeadingPastToggle(fullScreen: isFullScreen) : Metrics.topRowLeading(fullScreen: isFullScreen)
    }

    /// Each side keeps room for Back to name a page of ordinary length; the centre goes compact before Back shortens to nothing.
    private var sideMinimum: CGFloat { leading + 14 + 140 }
}

/// The problem panel's toggle, at the window's left before Back, over the panel it shows and hides, where a Mac app keeps its
/// sidebar's toggle and the library keeps its own.
struct RoomProblemToggle: View {
    @Binding var showStatement: Bool

    var body: some View {
        IconButton(systemImage: "sidebar.left", label: showStatement ? "Hide the problem" : "Show the problem",
                   help: showStatement ? "Hide the problem (⌃⌘S)" : "Show the problem (⌃⌘S)", isOn: showStatement) { showStatement.toggle() }
    }
}

extension View {
    /// A room's window row: the problem's toggle is the toolbar's item at the leading edge, beside the traffic lights, and the
    /// room's side panel toggle, if it has one, sits at the trailing edge over that panel. In full screen the row draws them itself.
    /// `problemToggle` is off where the room has no problem panel (help on a card): the row keeps its height with an empty item.
    func roomChrome<Side: View>(showStatement: Binding<Bool>, problemToggle: Bool = true, @ViewBuilder side: () -> Side = { EmptyView() }) -> some View {
        let side = side()
        return windowChrome { if problemToggle { RoomProblemToggle(showStatement: showStatement) } else { RoomChromeSpace() } }
            .toolbar {
                if !(side is EmptyView) {
                    // `.primaryAction` alone lands beside the navigation item on macOS 26; the spacer takes it to the trailing edge.
                    ToolbarSpacer(.flexible)
                    ToolbarItem { side }
                        .sharedBackgroundVisibility(.hidden)
                }
            }
            .fullScreenRowItem(.leading) { if problemToggle { RoomProblemToggle(showStatement: showStatement) } }
            .fullScreenRowItem(.trailing) { side }
    }
}

/// The toolbar's one real item in a room, holding the row's height. Back is drawn in the row, past it.
struct RoomChromeSpace: View {
    var body: some View { Color.clear.frame(width: 28, height: 28).accessibilityHidden(true) }
}

/// Back in a room: "‹ Two Sum", the page the room was opened from, as every page names its way back. Go → Back (⌘[) does the same.
struct RoomBackLink: View {
    @Bindable var app: AppModel

    var body: some View {
        BackLink(title: app.roomBackTitle, shortcut: "⌘[", compresses: true) { app.goBackCommand() }
            .disabled(!app.canGoBackFromRoom)
    }
}

/// An interview's Finish: End interview (End session in Learn), behind the confirmation it always had. In the last five minutes it
/// drops its red, so only the clock is red. In help it is the practice's own Finish, as the practice room has it.
private struct RoomEndButton: View {
    @Bindable var model: InterviewModel

    var body: some View {
        if model.isHelp { helpFinish } else { end }
    }

    private var helpFinish: some View {
        Button {
            model.end()
        } label: {
            HStack(spacing: 7) {
                Image(systemName: "flag.checkered").font(.ui(11.5))
                Text(model.helpFinishLabel)
                KeyHint("⌘.", style: .onAccent)
            }
            .fixedSize()
        }
        .buttonStyle(.opengrind(.primary, .medium))
        .help(model.helpFinishTip)
    }

    private var end: some View {
        let critical = model.clockTone == .critical
        return Button {
            model.isConfirmingEnd = true
        } label: {
            HStack(spacing: 7) {
                Image(systemName: "phone.down.fill").font(.ui(11))
                Text(model.isLearn ? "End session" : "End interview")
                KeyHint("⌘.", style: .plain, color: critical ? Palette.label3 : Palette.end.opacity(0.75))
            }
            .fixedSize()
        }
        .buttonStyle(OpenGrindButtonStyle(kind: critical ? .secondary : .danger, size: .medium))
        .disabled(!model.isLive)
        .help(model.isLearn ? "End the session (⌘.)" : "End the interview (⌘.)")
    }
}

/// The End confirmation, drawn in the window under the End button with its right edge on the button's. A popover hung from
/// the button ran past the window's right edge in a window as wide as the screen and cut End in half; drawn in the window, it
/// can't. A click anywhere else is Keep going, as it was for the popover.
private struct RoomEndConfirmationLayer: View {
    @Bindable var model: InterviewModel

    var body: some View {
        if model.isConfirmingEnd {
            ZStack(alignment: .topTrailing) {
                Color.clear
                    .contentShape(Rectangle())
                    .onTapGesture { model.isConfirmingEnd = false }
                EndConfirmation(
                    message: InterviewModel.endWarning(policy: model.reportPolicy, interviewer: model.setup.interviewerName, isLearn: model.isLearn),
                    learn: model.isLearn
                ) {
                    model.end()
                } keepGoing: {
                    model.isConfirmingEnd = false
                }
                .panel(radius: 14)
                .padding(.top, Metrics.toolbarHeight + 2)
                .padding(.trailing, Metrics.roomTrailingReserve(toggles: 1))
                .transition(.opacity.combined(with: .offset(y: -4)))
            }
            .ignoresSafeArea()
        }
    }
}

/// The toolbar's title over the editor: the file name over the language (fixed at setup).
/// Practice's editor shows the same tab.
struct RoomTitle: View {
    let language: CodeLanguage
    /// The file to name, when it isn't the language's usual one.
    var file: String? = nil

    var body: some View {
        HStack(spacing: 7) {
            RoundedRectangle(cornerRadius: 2, style: .continuous)
                .fill(LinearGradient(colors: [Self.color(language), Self.color(language).opacity(0.6)],
                                     startPoint: .topLeading, endPoint: .bottomTrailing))
                .frame(width: 8, height: 8)
            Text(fileName)
                .font(.mono(12, .medium))
                .foregroundStyle(Palette.label)
        }
        .padding(.horizontal, 10)
        .frame(height: 28)
        .background(Palette.raised, in: RoundedRectangle(cornerRadius: 7, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 7, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
        .fixedSize()
    }

    private var fileName: String { file ?? Self.fileName(language) }

    static func fileName(_ language: CodeLanguage) -> String {
        "solution." + SessionDirectory.fileExtension(for: language)
    }

    /// The language's own colour, as editor tabs mark files.
    static func color(_ language: CodeLanguage) -> Color {
        switch language {
        case .python: Color(red: 0.23, green: 0.48, blue: 0.84)
        case .cpp: Color(red: 0.0, green: 0.35, blue: 0.61)
        case .java: Color(red: 0.89, green: 0.45, blue: 0.13)
        case .javascript: Color(red: 0.94, green: 0.79, blue: 0.2)
        case .sql: Color(red: 0.2, green: 0.55, blue: 0.62)
        }
    }
}

/// Intro → Wrap-up in a sunken track: done phases with a green dot, the current one on the
/// accent gradient with its minutes, upcoming ones quiet. The accent pill slides between phases.
///
/// In Learn the same track names Learn's stages (`LearnStage`) and has no minutes: nothing in
/// Learn runs to a clock, so the track says where you are on the path, not how long is left.
struct PhaseCapsule: View {
    let current: Phase
    let progress: (spent: Int, planned: Int)?
    var learn = false
    var format = SessionFormat.coding
    var round = DesignRound.hld
    /// A walkthrough: the track gives way to the step being taught, its number on the accent pill and its question beside it.
    var lesson: LessonProgress? = nil
    @Namespace private var namespace

    static let phases: [Phase] = [.intro, .clarify, .approach, .coding, .testing, .followUps, .wrapUp]

    /// The track's steps, in order, and the current one's index. System design has one track for
    /// Learn and Interview: its stages are the same either way.
    private var steps: [String] {
        if format == .systemDesign { return DesignStage.allCases.map { $0.title(round) } }
        // A Build round names its steps as a low-level design does, in Learn and Interview alike.
        if format == .build { return Self.phases.map { $0.name(for: .build) } }
        return learn ? LearnStage.allCases.map(\.title) : Self.phases.map(Self.name)
    }
    private var currentIndex: Int {
        if format == .systemDesign { return DesignStage(current).rawValue }
        if format == .build { return Self.phases.firstIndex(of: current) ?? (current < .intro ? -1 : Self.phases.count) }
        return learn ? LearnStage(current).index : (Self.phases.firstIndex(of: current) ?? (current < .intro ? -1 : Self.phases.count))
    }

    var body: some View {
        if let lesson {
            lessonCapsule(lesson)
        } else {
            track
        }
    }

    /// "Step 4 of 12" on the accent, then the step's question, cut to fit.
    private func lessonCapsule(_ lesson: LessonProgress) -> some View {
        let title = lesson.current.flatMap { lesson.titles.indices.contains($0) ? lesson.titles[$0] : nil }
        return HStack(spacing: 8) {
            Text(LessonStepList.heading(lesson))
                .font(.ui(12, .semibold))
                .foregroundStyle(Palette.onAccent)
                .padding(.horizontal, 10)
                .frame(height: 24)
                .background {
                    RoundedRectangle(cornerRadius: 6, style: .continuous)
                        .fill(Palette.accentGradient)
                        .shadow(color: Palette.accentRing, radius: 6, y: 2)
                }
                .fixedSize()
            if let title {
                Text(title)
                    .font(.ui(12, .medium))
                    .foregroundStyle(Palette.label2)
                    .lineLimit(1)
                    .truncationMode(.tail)
                    .frame(maxWidth: 340, alignment: .leading)
                    .padding(.trailing, 7)
                    .contentTransition(.opacity)
            }
        }
        .padding(3)
        .background(Palette.sunken, in: RoundedRectangle(cornerRadius: 9, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 9, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
        .fixedSize(horizontal: false, vertical: true)
        .animation(.easeInOut(duration: 0.3), value: lesson.current)
        .accessibilityElement(children: .ignore)
        .accessibilityLabel([LessonStepList.heading(lesson), title].compactMap { $0 }.joined(separator: ": "))
    }

    private var track: some View {
        // Narrower steps first, then the current step without its minutes; every step keeps its name at every width.
        ViewThatFits(in: .horizontal) {
            capsule(inset: 10, minutes: true)
            capsule(inset: 6, minutes: true)
            capsule(inset: 6, minutes: false)
        }
        .animation(.spring(duration: 0.4, bounce: 0.15), value: current)
        .accessibilityElement(children: .ignore)
        .accessibilityLabel(learn ? "Stage: \(LearnStage(current).title)" : "Phase: \(current.displayName)")
    }

    private func capsule(inset: CGFloat, minutes: Bool) -> some View {
        HStack(spacing: 1) {
            ForEach(Array(steps.enumerated()), id: \.offset) { index, name in
                label(name, index: index, inset: inset, minutes: minutes)
            }
        }
        .padding(3)
        .background(Palette.sunken, in: RoundedRectangle(cornerRadius: 9, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 9, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
        .fixedSize()
    }

    @ViewBuilder private func label(_ name: String, index: Int, inset: CGFloat, minutes: Bool) -> some View {
        if index == currentIndex {
            HStack(spacing: 6) {
                Text(name).font(.ui(12, .semibold))
                if let progress, !learn, minutes {
                    Text("\(progress.spent) of \(progress.planned) min").font(.mono(10.5, .medium)).opacity(0.85)
                }
            }
            .foregroundStyle(Palette.onAccent)
            .padding(.horizontal, inset)
            .frame(height: 24)
            .background {
                RoundedRectangle(cornerRadius: 6, style: .continuous)
                    .fill(Palette.accentGradient)
                    .overlay(RoundedRectangle(cornerRadius: 6, style: .continuous).inset(by: 0.5)
                        .stroke(LinearGradient(colors: [.white.opacity(0.25), .clear], startPoint: .top, endPoint: .center), lineWidth: 1))
                    .shadow(color: Palette.accentRing, radius: 6, y: 2)
                    .matchedGeometryEffect(id: "current", in: namespace)
            }
        } else if index < currentIndex {
            HStack(spacing: inset == 10 ? 6 : 4) {
                Circle().fill(Palette.positive).frame(width: 5, height: 5)
                Text(name).font(.ui(12, .medium))
            }
            .foregroundStyle(Palette.label2)
            .padding(.horizontal, inset)
            .frame(height: 24)
        } else {
            Text(name)
                .font(.ui(12, .medium))
                .foregroundStyle(Palette.label3)
                .padding(.horizontal, inset)
                .frame(height: 24)
        }
    }

    /// "Clarify", not the engine's "Clarifying": the capsule names the phases as a plan.
    private static func name(_ phase: Phase) -> String {
        phase == .clarify ? "Clarify" : phase.displayName
    }
}

/// The room's middle panel in a system design session: the board and the dock, and nothing about
/// code. The editor stays loaded out of sight, because the session reads "the code on screen" when
/// it ends, and here that is correctly nothing.
struct DesignBoardArea: View {
    @Bindable var model: InterviewModel
    @Binding var showInterviewer: Bool

    var body: some View {
        VStack(spacing: 0) {
            ZStack(alignment: .bottom) {
                EditorWebView(controller: model.editor, isHidden: true)
                    .frame(width: 0, height: 0)
                BoardWebView(controller: model.board, isHidden: false)
                    .frame(maxWidth: .infinity, maxHeight: .infinity)
                    .overlay(alignment: .topTrailing) {
                        HStack(spacing: 8) {
                            if let problem = model.board.loadProblem {
                                Label(problem, systemImage: "exclamationmark.triangle.fill")
                                    .font(.ui(12))
                                    .foregroundStyle(Palette.negative)
                            }
                            if !showInterviewer {
                                Button { showInterviewer = true } label: {
                                    Label(model.setup.interviewerName, systemImage: "sidebar.right")
                                }
                                .buttonStyle(.opengrind(.secondary, .small))
                            }
                        }
                        .padding(12)
                    }
                ControlDock(model: model)
                    .padding(.bottom, 16)
            }
            if model.showDebugDrawer {
                Hairline()
                DebugDrawer(model: model)
                    .frame(height: 250)
                    .transition(.move(edge: .bottom).combined(with: .opacity))
            }
        }
        .animation(.spring(duration: 0.3, bounce: 0.1), value: model.showDebugDrawer)
    }
}

/// Shown while the session saves and the report model writes the report (up to a minute).
private struct FinishingOverlay: View {
    let interviewer: String
    /// Settings → Interview says Always: the report is being written (and paid for) now.
    var writesReport = true
    var estimate: ReportCostEstimate?
    /// Learn: the session is over and its summary is being written.
    var learn = false

    var body: some View {
        ZStack {
            Rectangle().fill(Palette.base.opacity(0.82))
                // The room's controls are blocked; the window can still be moved and zoomed from its row.
                .titleBarOverDim()
            VStack(spacing: 14) {
                SamOrb(mood: .thinking, size: 72)
                    .padding(.bottom, 14)
                Text(learn ? "Session over" : "Interview over")
                    .display(26, .bold)
                    .foregroundStyle(Palette.label)
                Text(!writesReport ? (learn ? "Saving the session…" : "Saving the interview…")
                     : learn ? "\(interviewer) is writing your summary. This can take a minute."
                     : "\(interviewer) is writing your report. This can take a minute.")
                    .font(.ui(14))
                    .foregroundStyle(Palette.label2)
                if writesReport, let estimate {
                    Text("\(estimate.modelName) · \(estimate.short)")
                        .font(.mono(11))
                        .foregroundStyle(Palette.label3)
                        .help(estimate.detail)
                }
            }
            .padding(.horizontal, 48)
            .padding(.vertical, 40)
            .panel(radius: 20)
        }
        .ignoresSafeArea()
    }
}
