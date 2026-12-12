import OpenGrindCore
import OpenGrindSession
import OpenGrindDossier
import SwiftUI

/// The editor panel, where the candidate spends most of the interview: a tab row with the code's
/// tab (the language picker), the board's, the cursor and the layout control; the code and the
/// whiteboard as tabs, stacked or side by side (EditorPanel.swift); the floating dock over the
/// whole panel, and, once there is a run to report or the debug drawer is asked for, the results panel under the code.
struct EditorArea: View {
    @Bindable var model: InterviewModel
    let app: AppModel
    @Binding var showInterviewer: Bool
    /// The layout the person chose; nil until they choose one.
    @AppStorage(EditorPanelDefaults.layoutKey) private var chosenLayout: String?
    @AppStorage(EditorPanelDefaults.stackedBoardFirstKey) private var stackedBoardFirst = EditorPanelDefaults.stackedBoardFirstDefault
    @AppStorage(RoomDefaults.outputCollapsedKey) private var outputCollapsed = false
    @State private var width: CGFloat = 0
    /// The heights the code and the results share: the code's pane when the results are in it, else everything under the tab rows.
    @State private var paneHeight: CGFloat = 0
    @State private var footHeight: CGFloat = 0
    @State private var stripHeight: CGFloat = 46

    /// The layout in force, before side by side falls back for a narrow panel.
    private var layoutInForce: PanelLayout {
        PanelArrangement.inForce(chosen: chosenLayout.flatMap(PanelLayout.init(rawValue:)),
                                 codeStep: model.solutionShown != nil && !model.panel.boardOnly, width: width)
    }
    private var layout: PanelLayout { PanelArrangement.effective(layoutInForce, width: width) }
    private var codeShown: Bool { layout != .tabs || model.panel.shown == .code }
    /// The results strip sits under the code: across the panel's foot when the code is there
    /// (tabs, or stacked under the board), else inside the code's pane.
    private var stripInPane: Bool { layout == .sideBySide || (layout == .stacked && !stackedBoardFirst) }
    /// Side by side, the strip is the foot of the code's half; the dock floats above it.
    private var dockLift: CGFloat { layout == .sideBySide && results.hasNews ? stripHeight : 0 }

    var body: some View {
        VStack(spacing: 0) {
            EditorTabRow { showsLayout in
                HStack(spacing: 10) {
                    PanelTabs(model: model, layout: layout)
                    Spacer(minLength: 8)
                    if !showInterviewer {
                        MiniInterviewerTile(model: model) { showInterviewer = true }
                            .transition(.opacity.combined(with: .move(edge: .trailing)))
                    }
                    if showsLayout { PanelLayoutControl(effective: layout, inForce: layoutInForce) }
                    if !model.isDesign {
                        RunButton(isRunning: model.isRunningCode,
                                  help: model.solutionShown == nil ? "Run the tests (⌘↩)" : "Run comes on when it's your turn") { model.runCode() }
                            .disabled(!model.canRunCode)
                    }
                }
                .padding(.leading, 12)
                .padding(.trailing, 8)
            }
            .frame(height: 44)
            Hairline()
            LanguageSwitchBar(model: model)
            if let files = model.buildFiles, codeShown {
                BuildRoundFileTabs(model: model, files: files)
                    .frame(height: 34)
                Hairline()
            }
            VStack(spacing: 0) {
                ZStack(alignment: .bottom) {
                    EditorPanelBody(panel: model.panel, board: model.board, layout: layout,
                                    dockInset: PanelArrangement.dockInset + Double(dockLift),
                                    reachesBottom: stripInPane || !results.hasNews) { hidden, corners in
                        VStack(spacing: 0) {
                            EditorWebView(controller: model.editor, isHidden: hidden, corners: results.hasNews ? [] : corners)
                                .overlay(alignment: .topTrailing) {
                                    if let problem = model.editor.loadProblem {
                                        Label(problem, systemImage: "exclamationmark.triangle.fill")
                                            .font(.ui(12))
                                            .foregroundStyle(Palette.negative)
                                            .padding(12)
                                    }
                                }
                            EditorStatus(app: app, cursor: model.cursor)
                            if stripInPane, results.hasNews {
                                results
                                    .onGeometryChange(for: CGFloat.self) { $0.size.height } action: { stripHeight = $0 }
                            }
                        }
                        .onGeometryChange(for: CGFloat.self) { $0.size.height } action: { paneHeight = $0 }
                    }
                    if layout == .tabs, model.panel.shown == .board, model.panel.backToCode {
                        BackToCodeHint { model.showPane(.code) }
                            .padding(.bottom, CGFloat(PanelArrangement.dockInset) + 14)
                            .transition(.opacity.combined(with: .move(edge: .bottom)))
                            .task {
                                try? await Task.sleep(for: .seconds(BoardSwitchPolicy.backToCodeFor))
                                model.panel.backToCode = false
                            }
                    }
                    ControlDock(model: model)
                        .padding(.bottom, 16 + dockLift)
                }
                if !stripInPane, results.hasNews {
                    results
                        .transition(.move(edge: .bottom).combined(with: .opacity))
                }
            }
            .onGeometryChange(for: CGFloat.self) { $0.size.height } action: { footHeight = $0 }
        }
        .coordinateSpace(.named(EditorPanelSpace.name))
        .onGeometryChange(for: CGSize.self) { $0.size } action: { size in
            width = size.width
            EditorPanelSpace.size = size
        }
        // ⇧⌘D opens the drawer in the results panel, unfolding it.
        .onChange(of: model.showDebugDrawer) { _, shown in if shown { outputCollapsed = false } }
        .animation(.spring(duration: 0.3, bounce: 0.1), value: model.showDebugDrawer)
        .animation(.spring(duration: 0.25, bounce: 0.05), value: model.drafts.pending)
        .animation(.spring(duration: 0.35, bounce: 0.1), value: showInterviewer)
        .animation(.easeOut(duration: 0.25), value: model.panel.backToCode)
        .panelTabKeys(model)
    }

    private var results: ResultsStrip {
        ResultsStrip(summary: model.runSummary, isRunning: model.isRunningCode, ranAt: lastRunAt,
                     ranIn: model.snapshot.latestRun?.language, current: model.drafts.language,
                     available: stripInPane ? paneHeight : footHeight,
                     kept: ResultsPanelLayout.kept(boardAbove: !stripInPane && layout == .stacked),
                     orderedRows: model.setup.problem.sql?.ordered ?? false,
                     lineLinks: ResultsStrip.LineLinks(accepts: { [model] in model.linksErrorLine($0) }, open: { [model] in model.revealErrorLine($0) }),
                     debugDrawer: model.showDebugDrawer ? AnyView(DebugDrawer(model: model)) : nil,
                     cases: showsCases ? TestCaseInput.examples(of: model.setup.problem) : [],
                     problemSignature: model.setup.problem.signature,
                     hidesHidden: !model.isLearn && !model.isHelp, interviewer: model.setup.interviewerName,
                     passedAfter: "\(model.setup.interviewerName) has seen this run.")
    }

    /// The Tests tab lists the examples in an interview on a question with a judge; a lesson, a design round and a Build round
    /// keep the panel for runs.
    private var showsCases: Bool { !model.isDesign && !model.isLearn && model.buildFiles == nil }

    /// When the last run happened, in interview time: the transcript's last test-run event.
    private var lastRunAt: TimeInterval? {
        guard model.snapshot.latestRun != nil else { return nil }
        return model.snapshot.transcript.last { $0.speaker == .event && $0.text.hasPrefix("[ran the tests") }?.start
    }
}

/// At the board's foot, between its zoom and help buttons and above the dock, after the board was
/// shown for the interviewer's drawing: the way back, quietly. Gone once the code
/// is shown or after `BoardSwitchPolicy.backToCodeFor`.
private struct BackToCodeHint: View {
    let show: () -> Void
    @State private var hovering = false

    var body: some View {
        Button(action: show) {
            HStack(spacing: 7) {
                Image(systemName: "chevron.left.forwardslash.chevron.right")
                    .font(.ui(10.5, .semibold))
                Text("Back to code")
                    .font(.ui(12, .medium))
                Text("⌘1")
                    .font(.mono(10.5, .medium))
                    .foregroundStyle(Palette.label3)
                    .padding(.horizontal, 5)
                    .frame(height: 17)
                    .background(Palette.fill, in: RoundedRectangle(cornerRadius: 4, style: .continuous))
            }
            .foregroundStyle(hovering ? Palette.label : Palette.label2)
            .padding(.leading, 11)
            .padding(.trailing, 6)
            .frame(height: 28)
            .background(hovering ? Palette.raised2 : Palette.raised, in: Capsule())
            .overlay(Capsule().strokeBorder(Palette.line2, lineWidth: 1))
            .shadow(color: Palette.panelShadow, radius: 6, y: 2)
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .help("Show the code (⌘1)")
        .accessibilityLabel("Back to code")
    }
}

/// The interviewer when their panel is collapsed: the orb, time left and the caption on one
/// line, at the right of the editor's tab row (never over the code). Clicking it brings the
/// panel back.
private struct MiniInterviewerTile: View {
    let model: InterviewModel
    let expand: () -> Void
    @State private var hovering = false

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 8, style: .continuous)
        Button(action: expand) {
            HStack(spacing: 8) {
                SamOrb(mood: SamOrb.Mood(model.snapshot.interviewer, candidateSpeaking: model.snapshot.candidateSpeaking),
                       size: 18, level: model.microphoneLevel, voice: model.voiceLevel, showsAura: false)
                if let time = model.clockText {
                    Text(time)
                        .font(.mono(12.5, .semibold))
                        .foregroundStyle(ClockView.color(model.clockTone))
                }
                if model.drawingMention != nil {
                    Image(systemName: "pencil.and.scribble")
                        .font(.ui(11, .semibold))
                        .foregroundStyle(Palette.accentText)
                        .help(model.drawingMention ?? "")
                }
                Text(model.caption?.text ?? model.drawingMention ?? stateLine)
                    .font(.ui(12))
                    .foregroundStyle(Palette.label2)
                    .lineLimit(1)
                    .frame(maxWidth: 280, alignment: .leading)
                    .fixedSize(horizontal: true, vertical: false)
                Image(systemName: "sidebar.right")
                    .font(.ui(11))
                    .foregroundStyle(Palette.label3)
            }
            .padding(.leading, 6)
            .padding(.trailing, 10)
            .frame(height: 30)
            .background(hovering ? Palette.raised2 : Palette.raised, in: shape)
            .overlay(shape.strokeBorder(Palette.line, lineWidth: 1))
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .animation(.easeOut(duration: 0.12), value: hovering)
        .help("Show \(model.setup.interviewerName) (⌥⌘I)")
    }

    private var stateLine: String {
        switch model.snapshot.interviewer {
        case .speaking: "\(model.setup.interviewerName) is speaking"
        case .thinking: "\(model.setup.interviewerName) is thinking"
        case .listening, .idle: "\(model.setup.interviewerName) is listening"
        }
    }
}

/// The panel under the code, in the room's `ResultsPanel`, as two tabs. **Tests** lists the cases a run checks: a chip per example
/// ("Case 1"), the person's own after them, and the selected one's input in labelled boxes (`TestsTab`). **Result** shows the last
/// run: its verdict in colour ("Wrong answer"), "n of m tests" and its time, a chip per case with a tick or a cross (the first failing
/// hidden test as "Hidden test"), and the selected case's Input, Output and Expected, where Output and Expected part tinted; a test
/// that raised shows its error, "Line N" a link. A SQL case shows both tables. Run switches to Result. The interview room's debug
/// drawer (⇧⌘D) is a third tab while it is open.
struct ResultsStrip: View {
    let summary: RunSummary?
    let isRunning: Bool
    var ranAt: TimeInterval?
    /// The language that ran, when it isn't the one on screen any more. Its result isn't about
    /// this code, so the strip says where it came from instead of showing its errors (after a
    /// switch back from Java, Java's compile error sat under the Python code).
    var ranIn: CodeLanguage? = nil
    /// The language on screen, for that line.
    var current: CodeLanguage? = nil
    /// A Build run, by stage, beside the verdict.
    var stages: [BuildStageRow]? = nil
    /// Where the error is, when it names a line.
    var location: BuildErrorLocation? = nil
    var openLocation: ((BuildErrorLocation) -> Void)? = nil
    /// Said in place of a result.
    var notice: String? = nil
    /// Before the first run, when a run means something other than usual (a classic Build question's tests don't count).
    var idleLine: String? = nil
    /// The height the code's area and the results share, and what that area keeps (`ResultsPanelLayout.clamp`).
    var available: CGFloat = 0
    var kept = ResultsPanelLayout.editorLeast
    /// A SQL question fixes the order of its rows: the tables line up row by row, else as a bag.
    var orderedRows = false
    /// Which "Line N" in an error is a link, and where it goes.
    var lineLinks: LineLinks? = nil
    /// The interview room's debug drawer (⇧⌘D), as the panel's third tab.
    var debugDrawer: AnyView? = nil
    /// The person's own tests, on the Tests tab after the examples: Practice and the online assessment on a coding question. Nil elsewhere.
    var customTests: CustomTestBench? = nil
    /// The question's examples, for the Tests tab (`TestCaseInput.examples`). Empty in a room with none to show; without custom
    /// tests either, the panel has no Tests tab and waits for a run.
    var cases: [TestCaseInput] = []
    /// The Tests tab's name: a Build room's are "Stage tests".
    var testsTitle = "Tests"
    /// The question's signature, to name a case's inputs ("nums ="). A room with custom tests names them after the bench's.
    var problemSignature: Signature? = nil
    /// Practice's Accepted moment, on the Result tab in place of the plain verdict (`SolveSlot`). Never in an interview.
    var solve: SolveSlot? = nil
    /// An interview counts its failing hidden tests and shows none of them, as a real interviewer wouldn't. Practice and lessons show
    /// the first one's input once every example passes.
    var hidesHidden = false
    /// Who the interview's line about hidden tests points to.
    var interviewer = "Sam"
    /// What the all-passed card says after "Every test passed": "Sam has seen this run.", an assessment's "Submit part 1…".
    var passedAfter: String? = nil
    /// The tab the person picked; nil follows the room: Tests before the first run, Result from then on.
    @State private var chosenTab: ResultsTab?
    /// The case open on either tab.
    @State private var selected: CaseKey?
    /// The test whose input was just copied.
    @State private var copied: String?
    @State private var width: CGFloat = 640
    /// Under the Accepted moment a case opens only when its chip is pressed.
    @State private var caseTapped = false

    struct LineLinks {
        let accepts: (ErrorLineLink) -> Bool
        let open: (ErrorLineLink) -> Void
    }

    /// Rows past this many in a SQL table are counted, not drawn.
    static let tableRows = 50
    /// Narrower than this, a case's Output and Expected go under its Input.
    static let twoColumnsFrom: CGFloat = 560

    private var stale: Bool { ranIn != nil && ranIn != current }
    private var settled: Bool { !isRunning && !stale && notice == nil }
    private var hasTests: Bool { !cases.isEmpty || customTests != nil }
    private var hasRun: Bool { isRunning || stale || summary != nil || notice != nil }

    /// Something to show: cases to run, a run under way or finished, a notice, a line that changes what a run means, or the drawer.
    /// A room with none of them leaves the code the height.
    var hasNews: Bool { hasTests || isRunning || stale || summary != nil || notice != nil || idleLine != nil || debugDrawer != nil }

    private var tab: ResultsTab {
        switch chosenTab {
        case .debug? where debugDrawer != nil: .debug
        case .tests? where hasTests: .tests
        case .result?: .result
        default: hasTests && !hasRun ? .tests : .result
        }
    }

    var body: some View {
        ResultsPanel(available: available, kept: kept, hasDetails: hasNews, scrolls: tab != .debug,
                     glow: (solve != nil && tab == .result, solve?.animates ?? false)) {
            header
        } details: {
            Group {
                switch tab {
                case .debug: debugDrawer
                case .tests: TestsTab(cases: cases, bench: customTests, selected: $selected)
                case .result: resultBody
                }
            }
            .onGeometryChange(for: CGFloat.self) { $0.size.width } action: { width = $0 }
        }
        .animation(.spring(duration: 0.3), value: summary)
        .animation(.easeInOut(duration: 0.2), value: isRunning)
        .onChange(of: isRunning) { _, running in if running { chosenTab = .result } }
        .onChange(of: debugDrawer != nil) { _, shown in chosenTab = shown ? .debug : (chosenTab == .debug ? nil : chosenTab) }
        .onChange(of: summary) { _, summary in
            copied = nil
            caseTapped = false
            guard let summary else { return }
            selected = ResultsTabs.selection(after: summary, custom: customRows, kept: selected)
        }
    }

    // MARK: - Header

    private var header: some View {
        HStack(spacing: 14) {
            HStack(spacing: 20) {
                if hasTests { tabButton(.tests, testsTitle) }
                tabButton(.result, "Result", pip: pip, count: runCount)
                if debugDrawer != nil { tabButton(.debug, "Debug") }
            }
            Spacer(minLength: 12)
            if tab == .result, let location, settled {
                Button { openLocation?(location) } label: {
                    Label("\(location.path):\(location.line)", systemImage: "arrow.up.forward.square")
                        .font(.mono(11.5, .medium))
                        .lineLimit(1)
                }
                .buttonStyle(.opengrind(.ghost, .small))
                .help("Open \(location.path) at line \(location.line)")
            }
            if tab == .result, summary != nil, settled, let ranAt {
                Text("ran at \(Format.clock(ranAt))")
                    .font(.mono(11))
                    .foregroundStyle(Palette.label3)
                    .lineLimit(1)
                    .layoutPriority(-1)
            }
        }
        .frame(height: 40)
    }

    /// The Result tab's dot: the last run's colour, once there is one.
    private var pip: Color? {
        guard let summary, settled else { return nil }
        return color(summary.tone)
    }

    /// "19/19" beside the tab, in the run's colour, so a folded panel still says how the run went.
    private var runCount: (text: String, passed: Bool)? {
        guard let summary, settled, let text = summary.tabCount else { return nil }
        return (text, summary.tone == .success)
    }

    private func tabButton(_ which: ResultsTab, _ title: String, pip: Color? = nil, count: (text: String, passed: Bool)? = nil) -> some View {
        let on = tab == which
        return Button {
            withAnimation(.easeOut(duration: 0.15)) { chosenTab = which }
        } label: {
            HStack(spacing: 5) {
                Text(title)
                    .font(.ui(12.5, on ? .semibold : .medium))
                    .foregroundStyle(on ? Palette.label : Palette.label3)
                if let pip { Circle().fill(pip).frame(width: 5, height: 5) }
                if let count { CountBadge(text: count.text, passed: count.passed).padding(.leading, 3) }
            }
            .padding(.horizontal, 2)
            .frame(maxHeight: .infinity)
            .overlay(alignment: .bottom) {
                if on { Rectangle().fill(Palette.accent).frame(height: 2) }
            }
            .contentShape(Rectangle())
        }
        .buttonStyle(.plain)
        .accessibilityAddTraits(on ? .isSelected : [])
    }

    // MARK: - Result

    @ViewBuilder private var resultBody: some View {
        VStack(alignment: .leading, spacing: 14) {
            if isRunning {
                HStack(spacing: 8) {
                    ProgressView().controlSize(.small)
                    Text("Running the tests…")
                        .font(.ui(12.5, .medium))
                        .foregroundStyle(Palette.label2)
                }
            } else if let notice {
                quietLine(notice, icon: "text.badge.plus")
            } else if stale, let ranIn, let current {
                HStack(spacing: 8) {
                    quietLine("The last run was in \(ranIn.displayName). Run to check your \(current.displayName) code.", icon: "clock.arrow.circlepath")
                    KeyHint("⌘↩")
                }
            } else if let summary {
                run(summary)
            } else if let idleLine {
                quietLine(idleLine, icon: nil)
            } else {
                HStack(spacing: 8) {
                    quietLine("Run checks your code against every test, hidden ones included.", icon: nil)
                    KeyHint("⌘↩")
                }
            }
        }
        .padding(.horizontal, 16)
        .padding(.top, 14)
        .padding(.bottom, 16)
        .frame(maxWidth: .infinity, alignment: .leading)
        .environment(\.openURL, OpenURLAction { url in
            guard let link = Self.link(from: url) else { return .systemAction }
            lineLinks?.open(link)
            return .handled
        })
    }

    private func quietLine(_ text: String, icon: String?) -> some View {
        HStack(alignment: .firstTextBaseline, spacing: 8) {
            if let icon {
                Image(systemName: icon).font(.ui(13)).foregroundStyle(Palette.label3)
            }
            Text(text)
                .font(.ui(12.5))
                .foregroundStyle(Palette.label2)
                .fixedSize(horizontal: false, vertical: true)
        }
    }

    private func run(_ summary: RunSummary) -> some View {
        // Under the Accepted moment or the all-passed card, a case opens only when its chip is pressed: nothing is left to check.
        let quiet = solve != nil || (summary.allPassed && !customRows.contains(where: \.failed))
        let key = quiet && !caseTapped ? nil : shownKey(summary)
        return VStack(alignment: .leading, spacing: 14) {
            if let solve {
                solveMoment(solve, summary: summary)
            } else if summary.allPassed {
                passedCard(summary)
            } else {
                verdict(summary)
            }
            if solve == nil, let message = summary.message, !shownInCase(message, summary: summary, key: key) {
                errorBox(message)
            }
            let chips = chipKeys(summary)
            if !chips.isEmpty {
                ChipFlow(spacing: 6) {
                    ForEach(chips, id: \.self) { chip in resultChip(chip, summary: summary, on: chip == key) }
                }
            }
            if let key { caseView(key, summary: summary) }
        }
    }

    /// The Accepted moment: the check that draws itself, "Accepted" and the counts, then the card (or a Build stage's line). It plays once.
    @ViewBuilder private func solveMoment(_ solve: SolveSlot, summary: RunSummary) -> some View {
        let quiet = quietCounts(summary)
        Group {
            if let card = solve.card {
                VStack(alignment: .leading, spacing: 14) {
                    SolveHeadline(word: card.headline, quiet: quiet, animates: solve.animates)
                    SolveCardView(card: card, animates: solve.animates, isOpening: solve.isOpening,
                                  goNext: solve.goNext, compare: solve.compare, quiet: solve.quiet)
                }
            } else if let stage = solve.stage {
                StageDoneView(stage: stage, quiet: quiet, animates: solve.animates, read: solve.read)
            }
        }
        .onAppear { solve.drawn() }
    }

    private func quietCounts(_ summary: RunSummary) -> String? {
        // A Build run that passed says how many stages its tests cover.
        let stageCount = (stages?.count ?? 0) > 1 ? "\(stages?.count ?? 0) stages" : nil
        let quiet = [summary.counts, stageCount, summary.wallTimeMs > 0 ? Format.latency(summary.wallTimeMs / 1000) : nil].compactMap { $0 }
        return quiet.isEmpty ? nil : quiet.joined(separator: " · ")
    }

    /// Every test passed, outside Practice's moment: the check, "Accepted" and "All 19 tests passed", the counts by kind, and the room's
    /// line. Calm: no rise, no buttons, nothing opened.
    private func passedCard(_ summary: RunSummary) -> some View {
        HStack(alignment: .top, spacing: 14) {
            DrawnCheck(size: 26, animates: false)
            VStack(alignment: .leading, spacing: 8) {
                HStack(alignment: .firstTextBaseline, spacing: 12) {
                    Text(summary.verdict)
                        .font(.ui(19, .semibold))
                        .tracking(-0.3)
                        .foregroundStyle(Palette.positive)
                        .fixedSize()
                    if let line = summary.passedLine {
                        Text(line).font(.ui(13.5, .semibold)).foregroundStyle(Palette.label).lineLimit(1)
                    }
                    Spacer(minLength: 8)
                    time(summary)
                }
                tally(summary)
                Text(ResultsTabs.passedNote(hidden: summary.hiddenTotal, after: passedAfter))
                    .font(.ui(12.5))
                    .foregroundStyle(Palette.label2)
                    .fixedSize(horizontal: false, vertical: true)
                if let note = summary.note {
                    Text(note).font(.ui(12.5)).foregroundStyle(Palette.label2).fixedSize(horizontal: false, vertical: true)
                }
            }
        }
        .padding(.leading, 18)
        .padding(.trailing, 16)
        .padding(.vertical, 14)
        .frame(maxWidth: .infinity, alignment: .leading)
        .momentCard(animates: false)
        .accessibilityElement(children: .combine)
    }

    /// "Wrong answer" in its colour, "16 of 19 passed" and "3 remain", then the counts by kind; a line under them when the room has one.
    private func verdict(_ summary: RunSummary) -> some View {
        VStack(alignment: .leading, spacing: 8) {
            verdictWords(summary)
            if summary.tone != .neutral, summary.total > 0 { tally(summary) }
            if let note = summary.note {
                Text(note)
                    .font(.ui(12.5))
                    .foregroundStyle(Palette.label2)
                    .fixedSize(horizontal: false, vertical: true)
            }
        }
    }

    private func verdictWords(_ summary: RunSummary) -> some View {
        HStack(alignment: .firstTextBaseline, spacing: 12) {
            Text(summary.verdict)
                .font(.ui(19, .semibold))
                .tracking(-0.3)
                .foregroundStyle(summary.tone == .neutral ? Palette.label : color(summary.tone))
                .fixedSize()
            if summary.tone == .failure, let count = summary.passedOfTotal {
                Text(count).font(.ui(13.5, .semibold)).foregroundStyle(Palette.label).lineLimit(1)
                if let remain = summary.remainLine { RemainPill(text: remain) }
                Spacer(minLength: 8)
                time(summary)
            } else {
                // A run that is no verdict, or reached no test: its counts and time, quietly.
                let quiet = [summary.counts, summary.wallTimeMs > 0 ? Format.latency(summary.wallTimeMs / 1000) : nil].compactMap { $0 }
                if !quiet.isEmpty {
                    Text(quiet.joined(separator: " · "))
                        .font(.ui(12.5))
                        .foregroundStyle(Palette.label3)
                        .lineLimit(1)
                }
            }
        }
    }

    @ViewBuilder private func time(_ summary: RunSummary) -> some View {
        if summary.wallTimeMs > 0 {
            Text(Format.latency(summary.wallTimeMs / 1000)).font(.ui(12.5)).foregroundStyle(Palette.label3).fixedSize()
        }
    }

    /// The run's counts by kind, each with a tick per test: a Build run's stages, else the examples and the hidden tests.
    private func tally(_ summary: RunSummary) -> some View {
        ChipFlow(spacing: 14) {
            if let stages, !stages.isEmpty {
                ForEach(Array(stages.enumerated()), id: \.element.id) { index, stage in
                    TickGroup(label: "\(stage.number) · \(stage.passed)/\(stage.ticks.count)", ticks: stage.ticks, rule: index > 0)
                        .help(stage.title)
                }
            } else {
                if let examples = summary.examplesCount {
                    TickGroup(label: examples, ticks: summary.visible.map(\.passed), rule: false)
                }
                if let hidden = summary.hiddenCount {
                    TickGroup(label: hidden, ticks: summary.hiddenTicks, rule: summary.examplesCount != nil)
                }
            }
        }
    }

    // MARK: Cases

    /// The person's own tests that ran, edited examples aside (their result shows on the example's chip).
    private var customRows: [(id: String, failed: Bool)] {
        guard let bench = customTests else { return [] }
        return bench.ownTests.compactMap { test in
            bench.results[test.id].map { (test.id, $0.isJudged && !$0.result.passed) }
        }
    }

    private func chipKeys(_ summary: RunSummary) -> [CaseKey] {
        var keys = summary.visible.indices.map { CaseKey.example($0) }
        if let bench = customTests {
            keys += bench.ownTests.filter { bench.results[$0.id] != nil || bench.running.contains($0.id) }.map { .custom($0.id) }
        }
        if summary.hiddenPassed < summary.hiddenTotal { keys.append(.hidden) }
        return keys
    }

    private func shownKey(_ summary: RunSummary) -> CaseKey? {
        let keys = chipKeys(summary)
        if let selected, keys.contains(selected) { return selected }
        return ResultsTabs.selection(after: summary, custom: customRows, kept: nil).flatMap { keys.contains($0) ? $0 : keys.first }
    }

    private func caseNumber(_ key: CaseKey, _ summary: RunSummary) -> String {
        switch key {
        case .example(let index): return "Case \(index + 1)"
        case .custom(let id):
            let own = customTests?.ownTests.firstIndex { $0.id == id } ?? 0
            return "Case \(max(summary.visible.count, customTests?.examples.count ?? 0) + own + 1)"
        case .hidden: return hiddenIsTable(summary) ? "Hidden dataset" : "Hidden test"
        }
    }

    /// A SQL question's hidden tests are datasets.
    private func hiddenIsTable(_ summary: RunSummary) -> Bool {
        summary.visible.first.map { Self.isTable($0.expected) } ?? summary.firstFailure.map { Self.isTable($0.expected) } ?? false
    }

    /// An edited example's own run, which its chip shows in place of the question's.
    private func editedRun(_ index: Int) -> CustomTestResult? {
        guard let bench = customTests, bench.edited(example: index) != nil else { return nil }
        return bench.results[CustomTestBench.exampleID(index)]
    }

    private func resultChip(_ key: CaseKey, summary: RunSummary, on: Bool) -> some View {
        var mark: CaseChip.Mark?
        var edited = false
        switch key {
        case .example(let index):
            if let run = editedRun(index) {
                edited = true
                mark = run.isJudged ? (run.result.passed ? .passed : .failed) : .unjudged
            } else if summary.visible.indices.contains(index) {
                mark = summary.visible[index].passed ? .passed : .failed
            }
        case .custom(let id):
            if let bench = customTests, let test = bench.tests.first(where: { $0.id == id }) {
                let state = CustomRowState(bench: bench, test: test)
                mark = state.isRunning ? .running : bench.results[id].map { $0.isJudged ? ($0.result.passed ? .passed : .failed) : .unjudged }
            }
        case .hidden:
            mark = .failed
        }
        let title = key == .hidden
            ? ResultsTabs.hiddenChipTitle(failing: summary.hiddenTotal - summary.hiddenPassed, table: hiddenIsTable(summary), shows: !hidesHidden)
            : caseNumber(key, summary)
        return CaseChip(title: title, mark: mark, locked: key == .hidden, edited: edited, on: on) {
            withAnimation(.easeOut(duration: 0.12)) {
                selected = key
                caseTapped = true
            }
        }
    }

    @ViewBuilder private func caseView(_ key: CaseKey, summary: RunSummary) -> some View {
        switch key {
        case .example(let index):
            if let run = editedRun(index), let bench = customTests {
                caseDetail(run.result, fields: RunSummary.inputFields(of: run.result.args, signature: bench.problem.signature),
                           label: caseNumber(key, summary), fromReference: true, noExpected: run.noExpected)
            } else if summary.visible.indices.contains(index) {
                let test = summary.visible[index]
                caseDetail(test, fields: RunSummary.inputFields(of: test.args, signature: signature), label: caseNumber(key, summary))
            }
        case .custom(let id):
            if let bench = customTests, let run = bench.results[id] {
                caseDetail(run.result, fields: RunSummary.inputFields(of: run.result.args, signature: bench.problem.signature),
                           label: caseNumber(key, summary), fromReference: true, noExpected: run.noExpected)
            } else {
                quietLine("Running…", icon: nil)
            }
        case .hidden:
            if hidesHidden {
                quietLine(ResultsTabs.hiddenKept(failing: summary.hiddenTotal - summary.hiddenPassed, table: hiddenIsTable(summary),
                                                 interviewer: interviewer), icon: "lock")
            } else if let failure = summary.firstFailure, !failure.visible {
                if Self.isTable(failure.expected) {
                    // A hidden dataset is never shown, only the judge's sentence.
                    errorBox(failure.error ?? "The table is not the expected one.")
                } else {
                    caseDetail(failure, fields: RunSummary.inputFields(of: failure.args, signature: signature), label: caseNumber(key, summary),
                               showsPrinted: false, copyKey: "hidden")
                }
            } else {
                // Hidden tests are counted, never shown: the first failing one's input only once every example passes.
                quietLine("\(summary.hiddenPassed) of \(Format.count(summary.hiddenTotal, "hidden test")) passed. Once every example passes, "
                          + "the first failing hidden test shows its input here.", icon: "lock")
            }
        }
    }

    /// The signature the run's arguments are named after: the bench's question's, else the room's.
    private var signature: Signature? { customTests?.problem.signature ?? problemSignature }

    /// The message is the selected case's own error, so it isn't said twice.
    private func shownInCase(_ message: String, summary: RunSummary, key: CaseKey?) -> Bool {
        guard case .example(let index)? = key, summary.visible.indices.contains(index), let error = summary.visible[index].error else { return false }
        return error.trimmingCharacters(in: .whitespacesAndNewlines) == message.trimmingCharacters(in: .whitespacesAndNewlines)
    }

    /// One case: Input in labelled boxes on the left, Output and Expected on the right (under it in a narrow panel), where the two
    /// part tinted; its error and what it printed under them. A test that raised before answering shows its error, and its input in
    /// a line under it. A SQL case shows the person's table beside the expected one. A hidden test's prints stay out (`showsPrinted`):
    /// they could carry more of a test that is only counted.
    @ViewBuilder private func caseDetail(
        _ test: CaseResult, fields: [CaseField], label: String, fromReference: Bool = false, noExpected: String? = nil,
        showsPrinted: Bool = true, copyKey: String? = nil
    ) -> some View {
        if Self.isTable(test.expected) {
            sqlDetail(test)
        } else if test.actual == nil, let error = test.error, noExpected == nil {
            VStack(alignment: .leading, spacing: 8) {
                errorBox(error)
                Text(Self.caseLine(label, fields))
                    .font(.ui(11.5))
                    .foregroundStyle(Palette.label3)
                    .textSelection(.enabled)
                    .fixedSize(horizontal: false, vertical: true)
                if let copyKey { copyButton(fields.map(\.value).joined(separator: ", "), key: copyKey) }
            }
        } else {
            VStack(alignment: .leading, spacing: 12) {
                let wide = width >= Self.twoColumnsFrom
                let layout = wide ? AnyLayout(HStackLayout(alignment: .top, spacing: 28)) : AnyLayout(VStackLayout(alignment: .leading, spacing: 14))
                layout {
                    VStack(alignment: .leading, spacing: 6) {
                        SectionLabel("Input")
                        ForEach(Array(fields.enumerated()), id: \.offset) { index, field in
                            if let name = field.name { FieldName(name).padding(.top, index == 0 ? 0 : 4) }
                            ValueBox { valueText(Text(field.value)) }
                        }
                    }
                    .frame(maxWidth: .infinity, alignment: .leading)
                    VStack(alignment: .leading, spacing: 6) {
                        SectionLabel("Output")
                        ValueBox { output(test, noExpected: noExpected) }
                        HStack(alignment: .firstTextBaseline, spacing: 8) {
                            SectionLabel("Expected")
                            if fromReference {
                                Text("Expected comes from the reference solution")
                                    .font(.ui(11.5))
                                    .foregroundStyle(Palette.label3)
                                    .lineLimit(1)
                            }
                        }
                        .padding(.top, 8)
                        ValueBox { expected(test, noExpected: noExpected) }
                    }
                    .frame(maxWidth: .infinity, alignment: .leading)
                }
                if let error = test.error { errorBox(error) }
                let printed = showsPrinted ? test.stdout.trimmingCharacters(in: .whitespacesAndNewlines) : ""
                if !printed.isEmpty {
                    // In its own box, so a printed value doesn't read as the answer.
                    VStack(alignment: .leading, spacing: 6) {
                        SectionLabel("Printed")
                        ValueBox { valueText(Text(printed).foregroundStyle(Palette.label2)) }
                    }
                }
                if let copyKey, !test.passed { copyButton(fields.map(\.value).joined(separator: ", "), key: copyKey) }
            }
        }
    }

    /// "On Case 1 · nums = [5, -2, 8, 1], target = 9": which case raised, under its error.
    static func caseLine(_ label: String, _ fields: [CaseField]) -> String {
        let input = fields.map { field in field.name.map { "\($0) = \(field.value)" } ?? field.value }.joined(separator: ", ")
        return input.isEmpty ? "On \(label)" : "On \(label) · \(input)"
    }

    @ViewBuilder private func output(_ test: CaseResult, noExpected: String?) -> some View {
        if let actual = test.actual {
            if noExpected == nil {
                valueText(Text(Self.tinted(ValueComparison.compare(expected: test.expected, got: actual).got, tint: Palette.negative)))
            } else {
                valueText(Text(CatalogQuestion.render(actual)))
            }
        } else {
            valueText(Text(test.status == .notRun ? "not run" : "nothing").foregroundStyle(Palette.label3))
        }
    }

    @ViewBuilder private func expected(_ test: CaseResult, noExpected: String?) -> some View {
        if let noExpected {
            // A custom test the reference couldn't answer: what it got, and no verdict.
            valueText(Text("No expected answer: \(noExpected)").foregroundStyle(Palette.label3))
        } else if let actual = test.actual {
            valueText(Text(Self.tinted(ValueComparison.compare(expected: test.expected, got: actual).expected, tint: Palette.positive)))
        } else {
            valueText(Text(CatalogQuestion.render(test.expected)))
        }
    }

    /// An error, whole, in the negative colour on its tint, its "Line N" a link.
    private func errorBox(_ text: String) -> some View {
        Text(linked(text, tint: Palette.negative))
            .font(.mono(12))
            .foregroundStyle(Palette.negative)
            .textSelection(.enabled)
            .fixedSize(horizontal: false, vertical: true)
            .frame(maxWidth: .infinity, alignment: .leading)
            .padding(.horizontal, 12)
            .padding(.vertical, 10)
            .background(Palette.negativeFill, in: RoundedRectangle(cornerRadius: 7, style: .continuous))
            .overlay(RoundedRectangle(cornerRadius: 7, style: .continuous).strokeBorder(Palette.negative.opacity(0.2), lineWidth: 1))
    }

    @ViewBuilder private func sqlDetail(_ test: CaseResult) -> some View {
        VStack(alignment: .leading, spacing: 10) {
            // A wrong table's sentence ("returned 3 rows; expected 2") is said quietly: the tables show it. A query that failed is an error.
            if let error = test.error, test.status != .wrong { errorBox(error) }
            if let comparison = TableDiff.compare(expected: test.expected, actual: test.actual, ordered: orderedRows) {
                ViewThatFits(in: .horizontal) {
                    HStack(alignment: .top, spacing: 28) {
                        tables(comparison).fixedSize()
                        tableNote(comparison, test).frame(maxWidth: 260, alignment: .leading).padding(.top, 22)
                        Spacer(minLength: 0)
                    }
                    VStack(alignment: .leading, spacing: 12) {
                        tables(comparison)
                        tableNote(comparison, test)
                    }
                }
            }
        }
    }

    @ViewBuilder private func tables(_ comparison: TableComparison) -> some View {
        if let actual = comparison.actual { ResultTableView(title: "Output", table: actual, rows: Self.tableRows) }
        ResultTableView(title: "Expected", table: comparison.expected, rows: Self.tableRows)
    }

    private func tableNote(_ comparison: TableComparison, _ test: CaseResult) -> some View {
        Text(ResultsTabs.tableNote(comparison, ordered: orderedRows, judge: test.status == .wrong ? test.error : nil))
            .font(.ui(11.5))
            .foregroundStyle(Palette.label3)
            .lineSpacing(2)
            .fixedSize(horizontal: false, vertical: true)
    }

    private func valueText(_ text: Text) -> some View {
        text
            .font(.mono(12.5))
            .foregroundStyle(Palette.label)
            .textSelection(.enabled)
            .fixedSize(horizontal: false, vertical: true)
            .frame(maxWidth: .infinity, alignment: .leading)
    }

    private func copyButton(_ text: String, key: String) -> some View {
        Button {
            NSPasteboard.general.clearContents()
            NSPasteboard.general.setString(text, forType: .string)
            copied = key
        } label: {
            Label(copied == key ? "Input copied" : "Copy input", systemImage: copied == key ? "checkmark" : "doc.on.doc")
                .font(.ui(11.5, .medium))
        }
        .buttonStyle(.opengrind(.ghost, .small))
        .help("Copy this test's input")
    }

    /// Expected or got, the parts where the two differ in the side's colour on a tint of it.
    static func tinted(_ parts: [ValueComparison.Part], tint: Color) -> AttributedString {
        var text = AttributedString()
        for part in parts {
            var piece = AttributedString(part.text)
            if part.differs {
                piece.foregroundColor = tint
                piece.backgroundColor = tint.opacity(0.16)
            }
            text.append(piece)
        }
        return text
    }

    /// The text with each "Line N" the room can go to as a link (`LineLinks`), underlined in `tint`.
    private func linked(_ text: String, tint: Color = Palette.accentText) -> AttributedString {
        guard let lineLinks else { return AttributedString(text) }
        let whole = text as NSString
        var out = AttributedString()
        var at = 0
        for link in ErrorLines.links(in: text) where lineLinks.accepts(link) && link.start >= at {
            out.append(AttributedString(whole.substring(with: NSRange(location: at, length: link.start - at))))
            var words = AttributedString(whole.substring(with: NSRange(location: link.start, length: link.length)))
            words.link = Self.url(for: link)
            words.foregroundColor = tint
            words.underlineStyle = .single
            out.append(words)
            at = link.start + link.length
        }
        out.append(AttributedString(whole.substring(from: at)))
        return out
    }

    private static let scheme = "opengrind-line"

    private static func url(for link: ErrorLineLink) -> URL? {
        var parts = URLComponents()
        parts.scheme = scheme
        parts.host = "line"
        parts.queryItems = [URLQueryItem(name: "n", value: String(link.line))] + (link.path.map { [URLQueryItem(name: "path", value: $0)] } ?? [])
        return parts.url
    }

    private static func link(from url: URL) -> ErrorLineLink? {
        guard url.scheme == scheme, let items = URLComponents(url: url, resolvingAgainstBaseURL: false)?.queryItems,
              let line = items.first(where: { $0.name == "n" })?.value.flatMap(Int.init) else { return nil }
        return ErrorLineLink(start: 0, length: 0, path: items.first { $0.name == "path" }?.value, line: line)
    }

    /// "wrong answer", "error": how a test ended, in a few words.
    static func outcome(_ test: CaseResult) -> String {
        switch test.status {
        case .passed: "passed"
        case .wrong: "wrong answer"
        case .error: "error"
        case .timeout: "timed out"
        case .memoryLimit: "out of memory"
        case .outputLimit: "printed too much"
        case .notRun: "not run"
        }
    }

    /// A SQL answer: `{"columns": …, "rows": …}`.
    private static func isTable(_ value: JSONValue) -> Bool { TableDiff.table(value) != nil }

    private func color(_ tone: RunSummary.Tone) -> Color {
        switch tone {
        case .success: Palette.positive
        case .failure: Palette.negative
        case .neutral: Palette.label3
        }
    }
}

/// A case's chip on either tab: "Case 2", with a tick or a cross once it has run, a lock for the hidden test, a dot for an edited
/// example and × for a test of the person's own. The selected one is raised.
struct CaseChip: View {
    enum Mark { case passed, failed, unjudged, running }

    let title: String
    var mark: Mark? = nil
    var locked = false
    var edited = false
    let on: Bool
    var remove: (() -> Void)? = nil
    let select: () -> Void
    @State private var hovering = false

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 6, style: .continuous)
        HStack(spacing: 6) {
            Button(action: select) {
                HStack(spacing: 5) {
                    switch mark {
                    case .passed?: Image(systemName: "checkmark").font(.ui(9.5, .bold)).foregroundStyle(Palette.positive)
                    case .failed?: Image(systemName: "xmark").font(.ui(9.5, .bold)).foregroundStyle(Palette.negative)
                    case .unjudged?: Image(systemName: "minus").font(.ui(9.5, .bold)).foregroundStyle(Palette.label3)
                    case .running?: ProgressView().controlSize(.mini).frame(width: 10)
                    case nil: EmptyView()
                    }
                    if locked { Image(systemName: "lock").font(.ui(9)).foregroundStyle(Palette.label3) }
                    Text(title)
                        .font(.ui(12.5, on ? .medium : .regular))
                        .foregroundStyle(on ? Palette.label : Palette.label2)
                        .lineLimit(1)
                    if edited { Circle().fill(Palette.accent).frame(width: 5, height: 5).help("Edited. Restore example puts it back.") }
                }
                .contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            if let remove {
                Button(action: remove) {
                    Image(systemName: "xmark").font(.ui(8, .bold)).foregroundStyle(Palette.label3).frame(width: 12, height: 12).contentShape(Rectangle())
                }
                .buttonStyle(.plain)
                .help("Remove \(title)")
                .accessibilityLabel("Remove \(title)")
            }
        }
        .padding(.horizontal, 10)
        .frame(height: 26)
        .background(on ? Palette.raised : hovering ? Palette.fill : .clear, in: shape)
        .overlay(shape.strokeBorder(on ? Palette.line2 : .clear, lineWidth: 1))
        .onHover { hovering = $0 }
        .accessibilityElement(children: .combine)
        .accessibilityAddTraits(on ? .isSelected : [])
    }
}

/// "19/19" beside a results tab, in the run's colour on its tint: how the last run went, even with the panel folded.
struct CountBadge: View {
    let text: String
    let passed: Bool

    var body: some View {
        Text(text)
            .font(.mono(11, .semibold))
            .foregroundStyle(passed ? Palette.positive : Palette.negative)
            .padding(.horizontal, 6)
            .frame(height: 17)
            .background(passed ? Palette.positiveFill : Palette.negativeFill, in: RoundedRectangle(cornerRadius: 5, style: .continuous))
            .fixedSize()
            .accessibilityLabel("\(text) passed")
    }
}

/// "3 remain" beside a failing run's count, in the negative colour on its tint.
struct RemainPill: View {
    let text: String

    var body: some View {
        Text(text)
            .font(.ui(12, .semibold))
            .foregroundStyle(Palette.negative)
            .padding(.horizontal, 9)
            .padding(.vertical, 3)
            .background(Palette.negativeFill, in: Capsule())
            .fixedSize()
    }
}

/// "nums =" over a case's box.
struct FieldName: View {
    let name: String
    init(_ name: String) { self.name = name }

    var body: some View {
        Text("\(name) =")
            .font(.mono(11.5))
            .foregroundStyle(Palette.label3)
    }
}

/// A case's value in its box: raised, a hairline rim, the panel's mono type.
struct ValueBox<Content: View>: View {
    var stroke: Color = Palette.line2
    @ViewBuilder let content: () -> Content

    var body: some View {
        content()
            .padding(.horizontal, 12)
            .padding(.vertical, 7)
            .frame(maxWidth: .infinity, minHeight: 32, alignment: .leading)
            .background(Palette.raised, in: RoundedRectangle(cornerRadius: 6, style: .continuous))
            .overlay(RoundedRectangle(cornerRadius: 6, style: .continuous).strokeBorder(stroke, lineWidth: 1))
    }
}

/// A SQL table: its rows in the panel's mono type, NULL in grey, numbers to the right; a cell that differs from the other table, and a
/// row only one of them has, tinted. Titled "Output" and "Expected" with their counts, or a table's own name on the Tests tab.
struct ResultTableView: View {
    let title: String
    let table: ResultTable
    let rows: Int
    /// The title is a table's name, in the code's type, not a section's label.
    var named = false

    var body: some View {
        VStack(alignment: .leading, spacing: 6) {
            HStack(spacing: 6) {
                if named {
                    Text(title).font(.mono(11.5, .medium)).foregroundStyle(Palette.label2)
                } else {
                    SectionLabel(title)
                }
                Text(Format.count(table.rows.count, "row"))
                    .font(.ui(11))
                    .foregroundStyle(Palette.label3)
            }
            ScrollView(.horizontal) {
                Grid(alignment: .leading, horizontalSpacing: 0, verticalSpacing: 0) {
                    GridRow {
                        ForEach(Array(table.columns.enumerated()), id: \.offset) { index, name in
                            Text(name)
                                .font(.ui(11, .semibold))
                                .foregroundStyle(Palette.label2)
                                .padding(.horizontal, 10)
                                .padding(.vertical, 5)
                                .frame(maxWidth: .infinity, alignment: .leading)
                                .background(index < table.columnDiffers.count && table.columnDiffers[index] ? Palette.negative.opacity(0.16) : .clear)
                        }
                    }
                    .background(Palette.fill)
                    ForEach(Array(table.rows.prefix(rows).enumerated()), id: \.offset) { _, row in
                        GridRow {
                            ForEach(Array(row.cells.enumerated()), id: \.offset) { _, cell in
                                Text(cell.text)
                                    .font(.mono(11.5))
                                    .italic(cell.isNull)
                                    .foregroundStyle(cell.isNull ? Palette.label3 : row.mark == .extra || row.mark == .missing ? Palette.negative : Palette.label)
                                    .textSelection(.enabled)
                                    .padding(.horizontal, 10)
                                    .padding(.vertical, 4)
                                    .frame(maxWidth: .infinity, alignment: cell.isNumber ? .trailing : .leading)
                                    .background(cell.differs ? Palette.negative.opacity(0.16) : .clear)
                            }
                        }
                        .background(row.mark == .extra || row.mark == .missing ? Palette.negativeFill : .clear)
                        .help(row.mark == .extra ? "Only in your output" : row.mark == .missing ? "Missing from your output" : "")
                    }
                }
                .frame(minWidth: 150, alignment: .leading)
                .fixedSize()
                .background(Palette.raised, in: RoundedRectangle(cornerRadius: 6, style: .continuous))
                .overlay(RoundedRectangle(cornerRadius: 6, style: .continuous).strokeBorder(Palette.line2, lineWidth: 1))
            }
            .scrollIndicators(.automatic)
            if table.rows.count > rows {
                Text("\(Format.count(table.rows.count - rows, "more row")) not drawn")
                    .font(.ui(11))
                    .foregroundStyle(Palette.label3)
            }
        }
        .fixedSize(horizontal: false, vertical: true)
    }
}

/// "Hidden 22/22" with one thin tick per test, red for a failure, led by a short divider.
/// The shape of a run reads at a glance. With `tap`, a tick is a button for its test's row.
private struct TickGroup: View {
    let label: String
    let ticks: [Bool]
    /// The short divider before it; off for the first of a row.
    var rule = true
    var tap: ((Int) -> Void)? = nil

    var body: some View {
        HStack(spacing: 9) {
            if rule { Rectangle().fill(Palette.line2).frame(width: 1, height: 16) }
            Text(label)
                .font(.mono(11.5, .medium))
                .foregroundStyle(Palette.label2)
                .fixedSize()  // "Hidden 22/22" on one line in a narrow editor; the ticks give way
            HStack(spacing: tap == nil ? 2 : 0) {
                ForEach(Array(ticks.prefix(60).enumerated()), id: \.offset) { index, passed in
                    let bar = RoundedRectangle(cornerRadius: 1)
                        .fill(passed ? Palette.positive : Palette.negative)
                        .frame(width: 3, height: 11)
                    if let tap {
                        Button { tap(index) } label: {
                            bar.padding(.horizontal, 1.5).padding(.vertical, 4).contentShape(Rectangle())
                        }
                        .buttonStyle(.plain)
                        .help("Example \(index + 1)")
                    } else {
                        bar
                    }
                }
            }
            .accessibilityHidden(true)
        }
    }
}

/// The floating control dock: the microphone (or the reply field in typed modes) and captions, in
/// one raised bar over the editor. Run is in the tab row, as in Practice; End is in the room's top row.
struct ControlDock: View {
    @Bindable var model: InterviewModel
    @FocusState private var replyFocused: Bool

    var body: some View {
        let shape = RoundedRectangle(cornerRadius: 14, style: .continuous)
        HStack(spacing: 6) {
            if model.usesTypedInput {
                replyField
            } else {
                microphone
            }
            if model.walksNow {
                divider
                lessonControl
                LessonSpeedControl(model: model)
                if model.offersYourTurn { yourTurn }
            } else if model.hasLessonSpeed {
                divider
                LessonSpeedControl(model: model)
            }
            // Without a voice the captions are the replies, so there is nothing to switch off.
            if !model.readsReplies {
                divider
                IconButton(systemImage: "captions.bubble", label: "Captions", help: model.showCaptions ? "Hide captions (⇧⌘C)" : "Show captions (⇧⌘C)",
                           isOn: model.showCaptions, size: 36, iconSize: 15) {
                    model.showCaptions.toggle()
                }
                .accessibilityAddTraits(model.showCaptions ? .isSelected : [])
            }
        }
        .padding(7)
        .background(Palette.raised, in: shape)
        .overlay(shape.strokeBorder(Palette.line2, lineWidth: 1))
        .overlay(shape.inset(by: 1).stroke(LinearGradient(colors: [Palette.highlight, .clear], startPoint: .top, endPoint: .center), lineWidth: 1))
        .shadow(color: Palette.dropShadow.opacity(0.7), radius: 12, y: 6)
    }

    /// A walkthrough's Pause, which becomes Go on while the teacher is stopped: by Pause, by a hold, or, when the words are
    /// read, after each stretch.
    @ViewBuilder private var lessonControl: some View {
        if model.canGoOn {
            Button { model.goOn() } label: {
                Label("Go on", systemImage: "play.fill")
                    .labelStyle(.titleAndIcon)
                    .frame(height: 22)
            }
            .buttonStyle(.opengrind(.primary, .small))
            .help(model.usesTypedInput ? "Go on (↩ with nothing typed)" : "Go on")
        } else {
            IconButton(systemImage: "pause.fill", label: "Pause", help: "Pause: \(model.setup.interviewerName) stops until you go on",
                       size: 36, iconSize: 14) { model.pauseLesson() }
                .disabled(!model.isLive)
        }
    }

    /// From the code step on: write it yourself, from the starter code, with Run on.
    private var yourTurn: some View {
        Button { model.takeYourTurn() } label: {
            Label("Your turn", systemImage: "keyboard")
                .labelStyle(.titleAndIcon)
                .frame(height: 22)
        }
        .buttonStyle(.opengrind(.secondary, .small))
        .help("Write it yourself: the starter code comes back and Run comes on")
    }

    private var divider: some View {
        Rectangle().fill(Palette.line2).frame(width: 1, height: 22).padding(.horizontal, 3)
    }

    private var microphone: some View {
        HStack(spacing: 10) {
            let muted = model.state.isMicrophoneMuted
            Button {
                model.toggleMute()
            } label: {
                Image(systemName: muted ? "mic.slash.fill" : "mic.fill")
                    .font(.ui(14, .medium))
                    .foregroundStyle(muted ? Palette.end : Palette.label)
                    .frame(width: 36, height: 36)
                    .background(muted ? Palette.endFill : Palette.panel, in: RoundedRectangle(cornerRadius: 9, style: .continuous))
                    .overlay(RoundedRectangle(cornerRadius: 9, style: .continuous).strokeBorder(muted ? Palette.end.opacity(0.25) : Palette.line, lineWidth: 1))
            }
            .buttonStyle(.plain)
            .disabled(!model.isLive)
            .help(muted ? "Unmute (⌘M)" : "Mute (⌘M)")
            .accessibilityLabel(muted ? "Unmute microphone" : "Mute microphone")
            LevelMeterBars(level: model.microphoneLevel, color: Palette.accentText)
            if let key = model.talkKey {
                HoldToTalkControl(model: model, key: key)
            } else {
                stateBlock(muted: muted)
            }
        }
    }

    private func stateBlock(muted: Bool) -> some View {
        // Talking while muted: the line says so, in the mute's colour, until they stop or unmute.
        let talkingWhileMuted = muted && model.state.isTalkingWhileMuted
        return Group {
            VStack(alignment: .leading, spacing: 1) {
                Text(talkingWhileMuted ? "You're muted" : stateLine)
                    .font(.ui(12.5, .semibold))
                    .foregroundStyle(talkingWhileMuted ? Palette.end : Palette.label)
                HStack(spacing: 5) {
                    Text(talkingWhileMuted ? "Unmute" : muted ? "Muted" : "Mute")
                    KeyHint("⌘M", style: .plain, color: muted ? Palette.end : Palette.label3)
                }
                .font(.ui(11))
                .foregroundStyle(muted ? Palette.end : Palette.label3)
            }
            .frame(width: 132, alignment: .leading)
        }
    }

    private var stateLine: String {
        let name = model.setup.interviewerName
        if model.snapshot.candidateSpeaking { return "\(name) hears you" }
        switch model.snapshot.interviewer {
        case .speaking: return "\(name) is speaking"
        case .thinking: return "\(name) is thinking"
        case .listening, .idle: return "\(name) is listening"
        }
    }

    private var replyField: some View {
        let shape = RoundedRectangle(cornerRadius: 9, style: .continuous)
        return HStack(spacing: 8) {
            PromptedField("Reply to \(model.setup.interviewerName)…", text: $model.draft, prompt: "Reply to \(model.setup.interviewerName)…", axis: .vertical, well: false)
                .font(.ui(13))
                .lineLimit(1...4)
                .focused($replyFocused)
                // With nothing typed, Return is Go on when the lesson waits for it.
                .onSubmit { model.submitReply() }
                .disabled(!model.isLive)
            KeyHint("↩")
        }
        .padding(.leading, 12)
        .padding(.trailing, 8)
        .padding(.vertical, 9)
        // Gives way when the editor column is dragged narrow, so the dock still fits.
        .frame(minWidth: 170, maxWidth: 300)
        .frame(minHeight: 36)
        .background(Palette.panel, in: shape)
        .overlay(shape.strokeBorder(replyFocused ? Palette.accent : Palette.line, lineWidth: replyFocused ? 1.5 : 1))
        .animation(.easeOut(duration: 0.15), value: replyFocused)
    }
}

/// A lesson's speed, as a video player's: "1×", a slider from 0.75× to 2× heard as it moves, and ⌥⌘. and ⌥⌘, for a quarter
/// faster or slower (the Interview menu's). They have ⌘ in them so they never type into the reply box, the editor or the board.
struct LessonSpeedControl: View {
    @Bindable var model: InterviewModel
    @State private var open = false

    var body: some View {
        Button { open.toggle() } label: {
            Text(LessonSpeed.label(model.lessonSpeed))
                .font(.ui(12.5, .semibold).monospacedDigit())
                .foregroundStyle(Palette.label)
                .frame(minWidth: 40, minHeight: 36)
                .background(Palette.panel, in: RoundedRectangle(cornerRadius: 9, style: .continuous))
                .overlay(RoundedRectangle(cornerRadius: 9, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
        }
        .buttonStyle(.plain)
        .fixedSize()
        .disabled(!model.isLive)
        .help("Lesson speed: faster ⌥⌘. · slower ⌥⌘,")
        .accessibilityLabel("Lesson speed")
        .accessibilityValue(LessonSpeed.label(model.lessonSpeed))
        .popover(isPresented: $open, arrowEdge: .top) {
            LessonSpeedSlider(model: model)
        }
    }
}

/// The speed control's slider: the speed as it is heard, the range's ends, and back to 1×.
struct LessonSpeedSlider: View {
    @Bindable var model: InterviewModel

    var body: some View {
        VStack(alignment: .leading, spacing: 10) {
            HStack(alignment: .firstTextBaseline) {
                Text("Speed")
                    .font(.ui(12.5, .semibold))
                    .foregroundStyle(Palette.label)
                Spacer()
                Text(LessonSpeed.label(model.lessonSpeed))
                    .font(.ui(15, .semibold).monospacedDigit())
                    .foregroundStyle(Palette.accentText)
            }
            Slider(value: Binding(get: { model.lessonSpeed }, set: { model.setLessonSpeed($0) }),
                   in: LessonSpeed.slowest...LessonSpeed.fastest, step: LessonSpeed.step)
                .tint(Palette.accent)
                .accessibilityLabel("Lesson speed")
                .accessibilityValue(LessonSpeed.label(model.lessonSpeed))
            HStack {
                Text(LessonSpeed.label(LessonSpeed.slowest))
                Spacer()
                Button("Normal") { model.setLessonSpeed(1) }
                    .buttonStyle(.plain)
                    .foregroundStyle(model.lessonSpeed == 1 ? Palette.label3 : Palette.accentText)
                    .disabled(model.lessonSpeed == 1)
                Spacer()
                Text(LessonSpeed.label(LessonSpeed.fastest))
            }
            .font(.ui(11.5).monospacedDigit())
            .foregroundStyle(Palette.label3)
        }
        .padding(14)
        .frame(width: 240)
    }
}

/// "End the interview?", and what happens to the report. Return does nothing here: ending can't be undone, so it takes a click.
struct EndConfirmation: View {
    let message: String
    var learn = false
    let end: () -> Void
    let keepGoing: () -> Void

    var body: some View {
        VStack(alignment: .leading, spacing: 12) {
            Text(learn ? "End the session?" : "End the interview?")
                .font(.ui(15, .semibold))
                .tracking(-0.2)
                .foregroundStyle(Palette.label)
            Text(message)
                .font(.ui(12.5))
                .foregroundStyle(Palette.label2)
                .fixedSize(horizontal: false, vertical: true)
            HStack(spacing: 8) {
                Spacer()
                Button("Keep going", action: keepGoing)
                    .buttonStyle(.secondary)
                    .keyboardShortcut(.cancelAction)
                Button("End", role: .destructive, action: end)
                    .buttonStyle(OpenGrindButtonStyle(kind: .danger))
            }
        }
        .padding(18)
        .frame(width: 300)
    }
}
