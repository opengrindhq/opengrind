import OpenGrindCore
import OpenGrindSession
import SwiftUI

extension PracticeModel: StatementSource {
    var statementProblem: ProblemPresentation { presentation }
    /// Nobody presents the problem in practice: it is there from the start.
    var isStatementRevealed: Bool { true }
    var presenterName: String { "Practice" }
    var flagSubject: QuestionFlagSubject? {
        flagOffer?.inRoom(isIdentityHidden: presentation.isIdentityHidden, lastFailedTest: lastResult?.result.firstFailedTest, openedAt: startedAt)
    }
}

/// The practice room: the interview room's layout without anyone in it. The statement and the
/// editor are the room's own views; the hints and the solution are under the problem, and nothing
/// sits on the right, except in a Codebase room: With AI's assistant, an Interview's interviewer, help's teacher. Nothing else on screen talks, listens or writes a report.
struct PracticeScreen: View {
    @Bindable var model: PracticeModel
    let app: AppModel
    @Environment(\.colorScheme) private var colorScheme
    @AppStorage(RoomDefaults.showStatementKey) private var showStatement = true
    @AppStorage(RoomDefaults.showAssistantKey) private var showAssistant = true

    var body: some View {
        VStack(spacing: 0) {
            PracticeTopBar(model: model, app: app)
                .titleBarRow()
            // The room's columns, so the problem is as wide here as the person made it there.
            Group {
                if let codebase = model.codebase, codebase.format.withAI {
                    // With AI (the Codebase room's designs, 21 Nov): the brief on the left at its own width, the assistant on the right,
                    // which hides (a tile in the editor's tab row brings it back) or narrows to a strip. An Interview puts the
                    // interviewer above the assistant in the same column.
                    RoomColumns(statementSource: model, showStatement: showStatement, showSide: $showAssistant, sideName: "the assistant",
                                sideWidthKey: RoomDefaults.assistantWidthKey, sideCanBeStrip: true,
                                statementWidthKey: RoomDefaults.codebaseStatementWidthKey,
                                statementDefault: RoomColumnLayout.codebaseStatementDefault) {
                        PracticeEditorArea(model: model, app: app)
                    } side: { isStrip in
                        if isStrip {
                            CodebaseSideStrip(model: model, codebase: codebase)
                        } else {
                            CodebaseSidePanel(model: model, codebase: codebase)
                        }
                    }
                } else if let codebase = model.codebase, model.codebaseInterview != nil || model.codebaseHelp != nil {
                    // On your own keeps its task on the left; an Interview's interviewer, or help's teacher while help is on, takes the
                    // right whole, as the interviewer does, under a width key of its own that is never a strip.
                    RoomColumns(statementSource: model, showStatement: showStatement, showSide: .constant(true),
                                sideName: model.codebaseHelp != nil ? "the teacher" : "the interviewer",
                                sideWidthKey: RoomDefaults.codebasePanelWidthKey, sideCanBeStrip: false) {
                        PracticeEditorArea(model: model, app: app)
                    } side: { _ in
                        CodebaseSidePanel(model: model, codebase: codebase)
                    }
                } else {
                    RoomColumns(statementSource: model, showStatement: showStatement) {
                        if let run = model.assessment, run.stage == .between {
                            // Part 1 handed in: the card takes the editor's place until part 2 starts.
                            AssessmentBetweenCard(run: run) { app.startAssessmentPart2() }
                        } else {
                            PracticeEditorArea(model: model, app: app)
                        }
                    }
                }
            }
            .padding([.horizontal, .bottom], Metrics.gutter)
        }
        .animation(.spring(duration: 0.35, bounce: 0.08), value: showStatement)
        .animation(.spring(duration: 0.35, bounce: 0.08), value: showAssistant)
        // Under a solution read across the window the room waits as it was, out of reach: its shortcuts are off while it is covered.
        .disabled(readsSolution)
        .accessibilityHidden(readsSolution)
        // Out of sight too: a field the room draws with AppKit would otherwise show through the reader.
        .opacity(readsSolution ? 0 : 1)
        .background(Palette.base)
        .overlay {
            if readsSolution {
                PracticeSolutionWindow(model: model, app: app)
                    .transition(.opacity)
            }
        }
        .animation(.easeOut(duration: 0.15), value: readsSolution)
        .ignoresSafeArea()
        .modifier(PracticeChrome(showStatement: $showStatement, showAssistant: $showAssistant,
                                 hasAssistant: model.codebase?.format.withAI == true, problemToggle: !readsSolution))
        .navigationTitle(model.presentation.title)
        .overlay(alignment: .top) {
            if let problem = model.saveProblem {
                Banner(text: problem)
                    .frame(maxWidth: 560)
                    .padding(.top, Metrics.toolbarHeight)
            }
        }
        .roomFlagging(app: app, subject: { model.flagSubject }, changed: { model.isFlagSheetOpen = $0 })
        // Ask Sam's start sheet.
        .sheet(item: Binding(get: { app.helpStart }, set: { if $0 == nil { Task { await app.closeHelpStart() } } })) { sheet in
            HelpStartSheet(model: sheet, app: app)
        }
        // The teacher closed the help session itself ("it's yours again"): help leaves as Turn off help would.
        .onChange(of: model.codebaseHelp?.ended ?? false) { _, ended in
            if ended { Task { await app.turnOffCodebaseHelp(model) } }
        }
        // A question of a list that passed every test steps on from here (`AppModel.practicePassed`).
        .onChange(of: model.runs) {
            // A Codebase run of the round judges no hidden test, so passing it isn't solving: Finish stays the person's.
            if model.lastRunSolves { Task { await app.practicePassed(model) } }
        }
        // The language the next Practice opens in, now that the menu is in the room.
        .onChange(of: model.drafts.language) { _, language in
            if language != .sql { app.settings.interview.language = language }
        }
        // The editor's page follows the app's appearance and its own settings, as in the room.
        .onChange(of: app.settings.editor) { _, settings in model.editor.apply(settings, appIsDark: colorScheme == .dark) }
        .onChange(of: colorScheme) { _, scheme in
            model.editor.apply(app.settings.editor, appIsDark: scheme == .dark)
            model.board.apply(appIsDark: scheme == .dark)
        }
    }

    /// A DSA or SQL solution is open, across the whole window.
    private var readsSolution: Bool { model.codebase == nil && (model.build?.solutionOpen ?? model.solutionOpen) }
}

/// The window row's toggles: the problem's at the left, and in a With AI room the assistant's at the right, over its column. A room
/// with no right column gets no toolbar item there at all.
private struct PracticeChrome: ViewModifier {
    @Binding var showStatement: Bool
    @Binding var showAssistant: Bool
    let hasAssistant: Bool
    /// The problem's toggle, which a solution read across the window leaves out.
    var problemToggle = true

    @ViewBuilder func body(content: Content) -> some View {
        if hasAssistant {
            content.roomChrome(showStatement: $showStatement, problemToggle: problemToggle) {
                IconButton(systemImage: "sidebar.right", label: showAssistant ? "Hide the assistant" : "Show the assistant",
                           help: showAssistant ? "Hide the assistant and give the editor the width (⌥⌘I)" : "Show the assistant (⌥⌘I)",
                           isOn: showAssistant) { showAssistant.toggle() }
            }
        } else {
            content.roomChrome(showStatement: $showStatement, problemToggle: problemToggle)
        }
    }
}

/// The top row beside the traffic lights: Back, and Finish at the right, where nothing else is.
private struct PracticeTopBar: View {
    let model: PracticeModel
    let app: AppModel

    var body: some View {
        RoomTopRow(trailingReserve: Metrics.roomTrailingReserve(toggles: model.codebase?.format.withAI == true ? 1 : 0), leadingToggle: true) {
            RoomBackLink(app: app)
        } centre: {
            if let codebase = model.codebase { CodebasePhaseSteps(model: model, codebase: codebase) } else { EmptyView() }
        } trailing: {
            ThemeSwitchButton(app: app)
            if let run = model.assessment {
                AssessmentRunControls(run: run, model: model, app: app)
            } else {
                PracticeFinishButton(model: model, app: app)
            }
        }
    }
}

/// Practice's Finish: saves the attempt to History and leaves for it. Once a passing run of a list's question has saved it, it says so.
private struct PracticeFinishButton: View {
    let model: PracticeModel
    let app: AppModel

    var body: some View {
        let saved = model.isFinished && model.savedSessionID != nil
        let interview = model.codebaseInterview != nil
        // One filled button, the next thing to do: in a Codebase room Finish is filled only once every step is open and done.
        // While the solve card shows, its own next step is the filled one, and Finish steps back.
        let filled = !saved && (model.codebase?.session.progress.nextAction.fillsFinish ?? true) && app.solveCard(for: model) == nil
        Button {
            Task { await app.finishPractice() }
        } label: {
            HStack(spacing: 7) {
                Image(systemName: saved ? "checkmark" : "flag.checkered").font(.ui(11.5))
                Text(saved ? "Saved to History" : interview ? "Finish interview" : "Finish practice")
                if !saved { KeyHint("⌘.", style: filled ? .onAccent : .cap) }
            }
            .fixedSize()
        }
        .buttonStyle(.opengrind(filled ? .primary : .secondary, .medium))
        .disabled(model.isFinished || model.isFlagSheetOpen)
        .help(saved ? "This attempt is saved to History"
              : interview ? "Finish the interview and save it to History (⌘.)" : "Finish and save this attempt to History (⌘.)")
    }
}

/// The editor panel: the room's code and board tabs and layouts, Run in the tab row (nothing
/// floats over the code), and, once there is a run to report, the room's results panel under the code.
private struct PracticeEditorArea: View {
    @Bindable var model: PracticeModel
    let app: AppModel
    @AppStorage(EditorPanelDefaults.layoutKey) private var layoutSetting = PanelLayout.tabs
    @AppStorage(EditorPanelDefaults.stackedBoardFirstKey) private var stackedBoardFirst = EditorPanelDefaults.stackedBoardFirstDefault
    @AppStorage(RoomDefaults.showAssistantKey) private var showAssistant = true
    @AppStorage(RoomDefaults.showStatementKey) private var showStatement = true
    @Environment(\.reducesMotion) private var reduceMotion
    @State private var width: CGFloat = 0
    /// The heights the code and the results share: the code's pane when the results are in it, else everything under the tab rows.
    @State private var paneHeight: CGFloat = 0
    @State private var footHeight: CGFloat = 0

    private var layout: PanelLayout { PanelArrangement.effective(layoutSetting, width: width) }
    private var codeShown: Bool { layout != .tabs || model.panel.shown == .code }
    private var stripInPane: Bool { layout == .sideBySide || (layout == .stacked && !stackedBoardFirst) }

    var body: some View {
        VStack(spacing: 0) {
            EditorTabRow { showsLayout in
                HStack(spacing: 10) {
                    PanelTabs(model: model, layout: layout)
                    Spacer(minLength: 8)
                    // With AI's assistant hidden: its tile, where the Interview room keeps its interviewer's (nothing floats over the code).
                    if let codebase = model.codebase, codebase.format.withAI, !showAssistant {
                        MiniAssistantTile(model: model, codebase: codebase) { showAssistant = true }
                            .transition(.opacity.combined(with: .move(edge: .trailing)))
                    }
                    if showsLayout { PanelLayoutControl(effective: layout) }
                    if model.build != nil { BuildStartOverButton(model: model) }
                    // A Codebase room's Run is in the top row, beside its phases.
                    if model.codebase == nil {
                        RunButton(isRunning: model.isRunningCode, help: runHelp) { model.run() }
                            .disabled(model.isRunningCode || model.isFinished)
                    }
                }
                .padding(.leading, 12)
                .padding(.trailing, 8)
            }
            .frame(height: 44)
            Hairline()
            LanguageSwitchBar(model: model)
            // A step just opened (Submit or a Run): a row above the code, never over it.
            if let codebase = model.codebase { CodebaseStepNotice(model: model, codebase: codebase) }
            VStack(spacing: 0) {
                EditorPanelBody(panel: model.panel, board: model.board, layout: layout, dockInset: 0,
                                reachesBottom: stripInPane || !hasNews) { hidden, corners in
                    VStack(spacing: 0) {
                        if let codebase = model.codebase {
                            BuildCodePane(model: model, files: codebase.files, codebase: codebase, isHidden: hidden || codebase.showsKickoff,
                                          corners: hasNews ? [] : corners)
                        } else if let build = model.build {
                            BuildCodePane(model: model, files: build.files, isHidden: hidden, corners: results.hasNews ? [] : corners)
                        } else {
                            EditorWebView(controller: model.editor, isHidden: hidden, corners: results.hasNews ? [] : corners)
                                .overlay(alignment: .topTrailing) {
                                    if let problem = model.editor.loadProblem {
                                        Label(problem, systemImage: "exclamationmark.triangle.fill")
                                            .font(.ui(12))
                                            .foregroundStyle(Palette.negative)
                                            .padding(12)
                                    }
                                }
                        }
                        EditorStatus(app: app, cursor: model.cursor, saved: savedNow)
                        if stripInPane, hasNews {
                            output
                        }
                    }
                    .onGeometryChange(for: CGFloat.self) { $0.size.height } action: { paneHeight = $0 }
                }
                // The kickoff card takes the editor's place; the editor stays loaded under it, as under the tests view.
                .overlay {
                    if let codebase = model.codebase, codebase.showsKickoff, let plan = model.kickoffPlan(settings: app.settings) {
                        CodebaseKickoffView(plan: plan) {
                            codebase.kickoffClosed = true
                            codebase.showsKickoff = false
                            model.editor.focus()
                        }
                    }
                }
                if !stripInPane, hasNews {
                    output
                }
            }
            .onGeometryChange(for: CGFloat.self) { $0.size.height } action: { footHeight = $0 }
        }
        .animation(.spring(duration: 0.35, bounce: 0.1), value: showAssistant)
        .coordinateSpace(.named(EditorPanelSpace.name))
        .onGeometryChange(for: CGSize.self) { $0.size } action: { size in
            width = size.width
            EditorPanelSpace.size = size
        }
        .animation(.spring(duration: 0.25, bounce: 0.05), value: model.drafts.pending)
        .panelTabKeys(model)
    }

    private var shared: CGFloat { stripInPane ? paneHeight : footHeight }
    /// A project's file tabs are over the code inside that area, so they come off it too.
    private var kept: Double {
        ResultsPanelLayout.kept(boardAbove: !stripInPane && layout == .stacked)
            + (model.build != nil || model.codebase != nil ? ResultsPanelLayout.fileTabsRow : 0)
    }

    private var hasNews: Bool {
        if let codebase = model.codebase { return CodebaseOutput(model: model, codebase: codebase, available: shared, kept: kept).hasNews }
        return results.hasNews
    }

    @ViewBuilder private var output: some View {
        if let codebase = model.codebase {
            CodebaseOutput(model: model, codebase: codebase, available: shared, kept: kept, solve: solveSlot)
        } else {
            results
        }
    }

    /// The Accepted moment, while the last run solved the question, or a Build stage's small one while a passing run opened the next.
    private var solveSlot: SolveSlot? {
        let card = app.solveCard(for: model)
        let stage = card == nil ? stageDone : nil
        guard card != nil || stage != nil else { return nil }
        return SolveSlot(
            card: card, stage: stage,
            animates: !reduceMotion && SolveMoment.animates(
                card: card != nil, solveCelebrated: model.solveCelebrated, celebratedRun: model.celebratedRun, runs: model.runs),
            isOpening: app.practiceOpening != nil,
            drawn: { [model, card] in
                model.celebratedRun = model.runs
                if card != nil { model.solveCelebrated = true }
            },
            goNext: { app.practiceGoNext() },
            compare: { app.solveCardCompare(model) },
            quiet: { app.solveCardQuiet(model) },
            read: {
                model.hideSolution()
                showStatement = true
            })
    }

    /// A Build stage passed and the next one opened (implementation): "Stage 1 of 3 done".
    private var stageDone: StageDone? {
        guard let build = model.build, model.assessment == nil, case .opened(let next) = build.lastChange,
              let index = build.blueprint.stages.firstIndex(where: { $0.id == next }), index > 0 else { return nil }
        let stage = build.blueprint.stages[index]
        return StageDone(passed: index, total: build.blueprint.stages.count, next: "Stage \(index + 1) · \(stage.title)", nextNumber: index + 1)
    }

    private var results: ResultsStrip {
        ResultsStrip(
            summary: model.isRunningCode ? nil : model.runSummary, isRunning: model.isRunningCode,
            ranAt: model.lastResult?.at,
            ranIn: model.lastResult?.result.language, current: model.drafts.language,
            stages: stageRows, location: model.buildErrorLocation, openLocation: { model.openLocation($0) }, notice: model.build?.notice,
            idleLine: model.build?.format == .classic ? "Try your code if you like. It isn't part of the verdict." : nil,
            available: shared, kept: kept, orderedRows: model.problem.sql?.ordered ?? false,
            lineLinks: ResultsStrip.LineLinks(accepts: { [model] in model.linksErrorLine($0) }, open: { [model] in model.revealErrorLine($0) }),
            customTests: model.customTests,
            cases: cases, testsTitle: model.build != nil ? "Stage tests" : "Tests", problemSignature: (model.build?.runDossier ?? model.problem).signature,
            solve: model.isRunningCode ? nil : solveSlot, passedAfter: passedAfter)
    }

    /// What the all-passed card adds: an assessment's next step, or that the hidden tests weren't there to run.
    private var passedAfter: String? {
        if model.testsMissing { return "The hidden tests aren't downloaded yet, so this run checked the examples only." }
        return model.assessment != nil ? "Submit part 1 when you're ready." : nil
    }

    /// The Tests tab's examples: a Build room's for the stages Run checks, else the question's.
    private var cases: [TestCaseInput] {
        if let build = model.build {
            guard build.format.testsJudge, let dossier = build.runDossier else { return [] }
            return TestCaseInput.examples(of: dossier)
        }
        return TestCaseInput.examples(of: model.problem)
    }

    /// "Saved" under the code where the room keeps a draft as it is typed (a Build room's, a few seconds after each change), while
    /// its saves work.
    private var savedNow: Bool? {
        guard let build = model.build, build.store != nil else { return nil }
        return model.saveProblem == nil
    }

    /// A coding format's results by stage. Classic's are for information, so no test is ticked off at all.
    private var stageRows: [BuildStageRow]? {
        guard let build = model.build, let result = model.lastResult?.result else { return nil }
        return build.format.testsJudge ? build.stageRows(of: result) : []
    }
}

extension PracticeEditorArea {
    private var runHelp: String {
        switch model.build?.format {
        case .implementation?: "Run this stage and the ones before it (⌘↩)"
        case .machineCoding?: "Run every stage (⌘↩)"
        case .classic?: "Try your code. It isn't part of the verdict (⌘↩)"
        case nil: "Run every test, hidden ones included (⌘↩)"
        }
    }
}
