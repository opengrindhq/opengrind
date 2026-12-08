import AppKit
import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// History: the list of past interviews, or the report that was opened from it (the last id
/// in `historyPath`; or a page's token, `HistoryPage`), sliding in from the right. Not a `NavigationStack`: its pushed pages
/// put their controls in the window's toolbar, and the report's live on its own panel.
struct HistoryStack: View {
    @Bindable var app: AppModel

    var body: some View {
        ZStack {
            if let id = app.historyPath.last {
                Group {
                    if let page = HistoryPage(token: id) {
                        switch page {
                        case .progress: ProgressPage(app: app)
                        case .run(let runID): AssessmentRunPage(app: app, runID: runID)
                        }
                    } else if let entry = app.history.first(where: { $0.id == id }) {
                        if entry.isPractice {
                            PracticeAttemptView(app: app, sessionID: id)
                        } else {
                            HistoryDetailView(app: app, sessionID: id)
                        }
                    } else {
                        // Just out of a room: the list is being read again, and it says which page this is.
                        LoadingSkeleton(shape: .page)
                    }
                }
                .id(id)
                .transition(.move(edge: .trailing).combined(with: .opacity))
            } else {
                HistoryListPage(app: app)
                    .transition(.move(edge: .leading).combined(with: .opacity))
            }
        }
        .animation(.spring(duration: 0.35, bounce: 0.06), value: app.historyPath.last)
    }
}

/// History's filter: every session, or one kind, in the order Learn, Practice, Interview.
enum HistoryFilter: String, CaseIterable, Hashable {
    case all, learn, practice, interview

    var kind: SessionKind? { SessionKind(rawValue: rawValue) }

    var title: String {
        switch self {
        case .all: "All"
        case .learn: "Learn"
        case .practice: "Practice"
        case .interview: "Interview"
        }
    }

    /// A help session has no row of its own: its practice's row says "with help" and its page lists it. A Codebase
    /// Interview is kept as a Codebase attempt marked as an interview, so it is listed under Interview, not Practice.
    func matches(_ entry: SessionHistoryEntry) -> Bool {
        guard entry.hasOwnRow, let kind else { return entry.hasOwnRow }
        return entry.kind == kind
    }
}

/// Past sessions, newest first, as a page: the signal (or the pattern learned, or the tests) is
/// the first thing on each row.
private struct HistoryListPage: View {
    @Bindable var app: AppModel
    @State private var pendingDelete: SessionHistoryEntry?
    /// Kept with the page's place, as Lists' is: the sidebar opens History on All, and Back
    /// finds the filter as it was. (It was in the app's defaults, which every launch shares.)
    @State private var filter: HistoryFilter

    init(app: AppModel) {
        self.app = app
        _filter = State(initialValue: app.memo("filter").flatMap(HistoryFilter.init(rawValue:)) ?? .all)
    }

    private var entries: [SessionHistoryEntry] { app.history.filter(\.hasOwnRow) }
    private var rows: [SessionHistoryEntry] { entries.filter(filter.matches) }
    /// The rows as listed: an online assessment's two parts as one.
    private var listed: [AssessmentRunRows.Row] { AssessmentRunRows.rows(rows) }
    /// System design has nothing saved from Practice: its filter is Learn and Interview.
    private var filters: [HistoryFilter] {
        HistoryFilter.allCases
    }

    var body: some View {
        Group {
            if !app.historyRead || app.loadingHold == .content {
                LoadingSkeleton(shape: .rows)
            } else if entries.isEmpty { nothingYet } else { sessions }
        }
        .onChange(of: filter) { app.setMemo("filter", filter == .all ? nil : filter.rawValue) }
        .task { await app.reloadHistory() }
        .confirmationDialog(
            "Delete this session?", isPresented: Binding(get: { pendingDelete != nil }, set: { if !$0 { pendingDelete = nil } }),
            presenting: pendingDelete
        ) { entry in
            Button("Delete", role: .destructive) { app.deleteSession(entry.id) }
        } message: { entry in
            Text("\(entry.problem.title), \(Format.dateTime(entry.date)). The transcript, code and \(entry.isLearn ? "summary" : "report") are removed from disk.")
        }
    }

    /// As the feed's empty page: the title in its place, the note centred under it.
    private var nothingYet: some View {
        VStack(alignment: .leading, spacing: 0) {
            ScreenTitle(title: "History")
                .pageMargins()
                .padding(.top, Metrics.pageTop)
            Spacer()
            EmptyNote(systemImage: "clock.arrow.circlepath", title: "No sessions yet",
                      message: "Finished sessions are kept here: Learn summaries, practice attempts and interview reports.")
                .frame(maxWidth: .infinity)
            Spacer()
            Spacer()
        }
    }

    private var sessions: some View {
        ScrollView {
            VStack(alignment: .leading, spacing: 0) {
                HStack(alignment: .firstTextBaseline) {
                    ScreenTitle(title: "History")
                    if HistoryPage.showsProgress {
                        Spacer(minLength: 12)
                        Button { app.openHistoryPage(.progress) } label: {
                            Label("Your progress", systemImage: PageKind.progress.symbol)
                        }
                        .buttonStyle(.secondary)
                        .help("Your skills and verdicts over time")
                    }
                }
                .padding(.bottom, 18)
                ChoiceTrack(options: filters, selection: $filter, title: \.title, compact: true)
                    .fixedSize()
                    .padding(.bottom, 16)
                if let count = FilteredCount.line(shown: rows.count, total: entries.count, noun: "session") {
                    Text(count).font(.ui(12)).foregroundStyle(Palette.label3).padding(.bottom, 10)
                }
                if rows.isEmpty {
                    Text("No \(filter.title.lowercased()) sessions yet.")
                        .font(.ui(13))
                        .foregroundStyle(Palette.label2)
                        .padding(.top, 8)
                } else {
                    // One list at every width: two columns in one card read across as one row with two
                    // sessions in it, and a dated list is read down, not across.
                    RowGrid(items: listed, id: \.id, maxColumns: 1) { row in
                        switch row {
                        case .run(let runID, let part1, let part2):
                            AssessmentRunHistoryRow(part1: part1, part2: part2, open: { app.openReport($0.id) }, delete: { pendingDelete = $0 },
                                                    openRun: HistoryPage.opensRunPage ? { app.openHistoryPage(.run(runID)) } : nil)
                        case .session(let entry):
                            sessionRow(entry)
                        }
                    }
                    .padding(4)
                    .background(Palette.card, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
                    .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
                }
            }
            .pageMargins()
            .padding(.top, Metrics.pageTop)
            .pageTopAsTitleBar()
            .padding(.bottom, 40)
        }
        .scrollEdgeEffectStyle(.soft, for: .top)
        .keepsScrollPlace(app, key: "scrollY.history")
    }

    private func sessionRow(_ entry: SessionHistoryEntry) -> some View {
                        Group {
                            if entry.isPractice {
                                PracticeHistoryRow(entry: entry, isGone: app.isGone(entry.problem.id), open: { app.openReport(entry.id) }, delete: { pendingDelete = entry })
                            } else {
                                HistoryRow(entry: entry, isGone: app.isGone(entry.problem.id), open: { app.openReport(entry.id) }, delete: { pendingDelete = entry })
                            }
                        }
                        .contextMenu {
                            Button(entry.openLabel) {
                                app.openReport(entry.id)
                            }
                            Button("Show in Finder") { NSWorkspace.shared.activateFileViewerSelecting([entry.directory]) }
                            Divider()
                            Button("Delete…", role: .destructive) { pendingDelete = entry }
                        }
    }

}

private struct HistoryRow: View {
    let entry: SessionHistoryEntry
    /// The question is no longer in the catalog (it was removed or merged away). The attempt stays.
    var isGone = false
    let open: () -> Void
    let delete: () -> Void
    @State private var hovering = false

    var body: some View {
        Button(action: open) {
            HStack(alignment: .center, spacing: 16) {
                VStack(alignment: .leading, spacing: 4) {
                    HStack(spacing: 6) {
                        Text(entry.problem.title)
                            .font(.ui(14, .semibold))
                            .foregroundStyle(Palette.label)
                            .lineLimit(1)
                            .help(entry.problem.title)
                        if entry.isLearn { KindTag(kind: .learn) }
                        if isGone {
                            Text("No longer in Explore")
                                .font(.ui(11, .medium))
                                .foregroundStyle(Palette.label3)
                        }
                        if entry.record.isRandom {
                            Image(systemName: "dice")
                                .font(.ui(12))
                                .foregroundStyle(Palette.label2)
                                .help("Random interview")
                                .accessibilityLabel("Random interview")
                        }
                    }
                    Text(details)
                        .font(.ui(12))
                        .foregroundStyle(Palette.label3)
                        .lineLimit(1)
                        .help(Format.dateTime(entry.date))
                }
                Spacer(minLength: 12)
                if entry.isLearn, let pattern = entry.outcome?.pattern {
                    // What was learned, where an interview has its signal: Learn has none.
                    Text(pattern)
                        .font(.ui(12.5, .medium))
                        .foregroundStyle(Palette.label)
                        .lineLimit(1)
                        .frame(width: 120, alignment: .leading)
                        .help("The pattern: \(pattern)")
                } else if let overall = entry.overall {
                    SignalLabel(signal: overall)
                        .frame(width: 120, alignment: .leading)
                } else {
                    Text(entry.isComplete ? (entry.record.kind.speaksWithTeacher ? "No summary" : "No report") : "Interrupted")
                        .font(.ui(12.5))
                        .foregroundStyle(Palette.label3)
                        .frame(width: 120, alignment: .leading)
                }
                RowDeleteButton.Slot()
                Image(systemName: "chevron.right")
                    .font(.ui(11, .semibold))
                    .foregroundStyle(Palette.label3)
                    .frame(width: 10)
            }
            .padding(.horizontal, 14)
            .padding(.vertical, 12)
            .background { RowBackground(selected: false, hovering: hovering, radius: 10) }
            .contentShape(RoundedRectangle(cornerRadius: 10, style: .continuous))
        }
        .buttonStyle(.plain)
        .accessibilityAction(named: "Delete", delete)
        .overlay(alignment: .trailing) { RowDeleteButton(hovering: hovering, action: delete) }
        .onHover { hovering = $0 }
    }

    private var details: String {
        var parts: [String] = []
        parts.append(Ago.day(entry.date))
        if let elapsed = entry.duration {
            parts.append(entry.record.kind.speaksWithTeacher ? Format.duration(elapsed) : Format.minutesUsed(elapsed, of: entry.record.durationMinutes))
        }
        if entry.problem.sessionFormat != .systemDesign { parts.append(entry.languageLabel) }
        parts.append(Format.mode(entry.record.mode))
        return parts.joined(separator: " · ")
    }
}

/// One saved session's report, read from disk.
struct HistoryDetailView: View {
    let app: AppModel
    let sessionID: String
    @State private var document: ReportDocument?
    @State private var loadProblem: String?
    @State private var isWriting = false
    @State private var writeProblem: String?
    /// What writing the missing report would cost with today's report model.
    @State private var estimate: ReportCostEstimate?

    var body: some View {
        Group {
            if let document {
                ReportView(document: document, actions: ReportActions(
                    backTitle: app.backTitle, back: { app.back() },
                    // Only for a question still in the catalog: a gone one has nothing to open.
                    practiseAgain: document.isDesign ? app.systemDesign.listing(document.problem.id).map { _ in {
                        app.openSystemDesign(document.problem.id)
                    } } : app.entry(document.problem.id) == nil ? nil : document.isLearn ? {
                        app.practiseNow(problemID: document.problem.id, language: document.language)
                    } : {
                        app.practiseAgain(problemID: document.problem.id, sessionID: document.sessionID)
                    },
                    interviewOnThis: !document.isLearn ? nil : document.isDesign ? app.systemDesign.listing(document.problem.id).map { _ in {
                        app.startSystemDesignSession(document.problem.id, kind: .interview)
                    } } : app.entry(document.problem.id) == nil ? nil : {
                        app.interviewOn(problemID: document.problem.id)
                    },
                    writeReport: { await write() }, isWritingReport: isWriting, writeProblem: writeProblem,
                    failureCard: document.outcome?.reportFailure.map { failure in
                        AnyView(ReportFailureCard(
                            failure: failure, app: app, current: app.settings.models.report, isRetrying: isWriting,
                            problem: writeProblem, retry: { Task { await write() } },
                            // The switcher has saved the choice in Settings; History writes with it.
                            switchTo: { _ in Task { await write() } }, onPlan: app.usesPlan))
                    },
                    estimate: document.report == nil ? app.planned(estimate, learn: document.isLearn) : nil,
                    skillHistory: { await app.skillHistory(format: document.format, round: document.designRound, before: document.startedAt) },
                    earlierScores: { await app.earlierInterviewScores(before: document.sessionID, date: document.startedAt, problemID: document.problem.id) },
                    referenceFigure: { await app.referenceFigure(for: document) }))
            } else if let loadProblem {
                VStack(spacing: 0) {
                    HStack {
                        BackButton(app: app)
                        Spacer()
                    }
                    .padding(.horizontal, 14)
                    .frame(height: 48)
                    Hairline()
                    EmptyDetail(title: "Couldn't open this session", systemImage: "exclamationmark.triangle", message: loadProblem)
                }
            } else {
                LoadingSkeleton(shape: .page)
            }
        }
        .task { await load() }
    }

    private func load() async {
        let store = app.store
        let id = sessionID
        do {
            // Built off the main thread: it reads the session log and may compare a project's files.
            let (saved, built) = try await Task.detached { () throws -> (SavedSession, ReportDocument) in
                let saved = try store.load(id: id)
                return (saved, ReportDocument(saved: saved))
            }.value
            document = built
            if saved.report == nil, saved.summary == nil, let input = saved.reportInput {
                // Written with today's settings (`writeReport`), so the estimate is for what they use; on the plan, no amount.
                estimate = ReportCostEstimator.estimate(
                    for: input, settings: app.settings, onPlan: app.usesPlan)
                // The plan's own words under the button come from its use as it stands now.
                if estimate?.price == .onPlan { await app.refreshPlan() }
            }
        } catch {
            loadProblem = error.localizedDescription
        }
    }

    private func write() async {
        isWriting = true
        writeProblem = nil
        defer { isWriting = false }
        do {
            try await app.writeReport(sessionID: sessionID)
            await load()
            await app.reloadHistory()
        } catch {
            // A failed call is saved on the outcome (`reportFailure`), which the card shows.
            await load()
            writeProblem = document?.outcome?.reportFailure == nil ? error.localizedDescription : nil
        }
    }
}

/// The report right after an interview, in the room's window, with the way on to it in History.
struct FinishedInterviewView: View {
    let model: InterviewModel
    let app: AppModel

    var body: some View {
        VStack(spacing: 0) {
            let problems = model.state.saveProblems + (model.reportLoadProblem.map { [$0] } ?? [])
            if !problems.isEmpty {
                Banner(text: problems.joined(separator: "\n") + "\nShowing the report kept in memory; it isn't in History.")
                    .frame(maxWidth: 720)
            }
            Group {
                if let document = model.reportDocument {
                    ReportView(document: document, actions: ReportActions(
                        backTitle: "History", back: { app.leaveRoom() },
                        practiseAgain: document.isDesign ? {
                            let id = document.problem.id
                            app.leaveRoomQuietly()
                            app.openSystemDesign(id)
                        } : document.isLearn && !document.isRandom ? {
                            app.practiseNow(problemID: document.problem.id, language: document.language)
                        } : nil,
                        interviewOnThis: document.isLearn && document.isDesign ? {
                            let id = document.problem.id
                            app.leaveRoomQuietly()
                            app.startSystemDesignSession(id, kind: .interview)
                        } : document.isLearn && !document.isRandom ? {
                            app.interviewOn(problemID: document.problem.id)
                        } : nil,
                        writeReport: { await model.retryReport() }, isWritingReport: model.isRetryingReport,
                        writeProblem: model.reportRetryProblem,
                        failureCard: model.reportFailure.map { failure in
                            AnyView(ReportFailureCard(
                                failure: failure, app: app, current: model.failures.models.report,
                                isRetrying: model.isRetryingReport || model.failures.isSwitching,
                                problem: model.failures.problem,
                                retry: { Task { await model.retryReport() } },
                                switchTo: { model.switchModel(.report, to: $0) }, onPlan: model.runsOnPlan && app.usesPlan))
                        },
                        choiceCard: model.isAskingForReport ? AnyView(ReportChoiceCard(
                            interviewer: model.setup.interviewerName, learn: model.isLearn, estimate: app.planned(model.reportEstimate, learn: model.isLearn),
                            write: { Task { await model.chooseWriteReport() } }, skip: { model.chooseSkipReport() })) : nil,
                        estimate: app.planned(model.reportEstimate, learn: model.isLearn), missingReason: model.missingReportReason,
                        skillHistory: { await app.skillHistory(format: document.format, round: document.designRound, before: document.startedAt) },
                    earlierScores: { await app.earlierInterviewScores(before: document.sessionID, date: document.startedAt, problemID: document.problem.id) },
                    referenceFigure: { await app.referenceFigure(for: document) }))
                } else {
                    VStack(spacing: 18) {
                        SamOrb(mood: .thinking, size: 56)
                        Text(model.setup.isLearn ? "Opening the summary…" : "Opening the report…").font(.ui(13)).foregroundStyle(Palette.label2)
                    }
                    .frame(maxWidth: .infinity, maxHeight: .infinity)
                }
            }
            .panel()
            .padding(.horizontal, Metrics.gutter)
            .padding(.bottom, Metrics.gutter)
        }
        .padding(.top, Metrics.toolbarHeight)
        // Nothing of the report is drawn in the top row: all of it is the window's title bar.
        .background(alignment: .top) { Color.clear.titleBarRow() }
        .background(Palette.base)
        .ignoresSafeArea()
        // The button's "Uses about N% of this month (A% → B%)" starts from the plan's use as it stands when the question comes up.
        .task(id: model.isAskingForReport) {
            if model.isAskingForReport, model.reportEstimate?.price == .onPlan { await app.refreshPlan() }
        }
        .windowChrome {
            HStack(spacing: 8) {
                BrandMark(size: 15)
                Text(model.state.problem.title)
                    .font(.ui(12.5, .medium))
                    .foregroundStyle(Palette.label2)
                    .lineLimit(1)
            }
            .padding(.leading, 6)
            .fixedSize()
        }
    }
}

/// An online assessment in History: one row, tagged ONLINE ASSESSMENT, with a line per part under the date. Each line opens its
/// own attempt's page; a part never reached reads "Not started". No score of the run: nothing real to base one on.
private struct AssessmentRunHistoryRow: View {
    let part1: SessionHistoryEntry?
    let part2: SessionHistoryEntry?
    let open: (SessionHistoryEntry) -> Void
    let delete: (SessionHistoryEntry) -> Void
    /// Opens the run's own page from its title; nil leaves the title as text.
    var openRun: (() -> Void)? = nil

    /// The row's name says what was done, as a question's row names the question; the tag says it was an online assessment.
    static let title = "Coding, then App task"
    static let tag = "ONLINE ASSESSMENT"

    var body: some View {
        VStack(alignment: .leading, spacing: 6) {
            HStack(spacing: 8) {
                if let openRun {
                    Button(action: openRun) {
                        HStack(spacing: 6) {
                            Text(Self.title).font(.ui(14, .semibold)).foregroundStyle(Palette.label)
                            Image(systemName: "chevron.right").font(.ui(10.5, .semibold)).foregroundStyle(Palette.label3)
                        }
                        .contentShape(Rectangle())
                    }
                    .buttonStyle(.plain)
                    .help("Open this assessment")
                } else {
                    Text(Self.title)
                        .font(.ui(14, .semibold))
                        .foregroundStyle(Palette.label)
                }
                HStack(spacing: 4) {
                    Image(systemName: "timer").font(.ui(9, .semibold))
                    Text(Self.tag).font(.ui(9.5, .semibold)).tracking(0.6)
                }
                    .foregroundStyle(Palette.label2)
                    .padding(.horizontal, 6)
                    .frame(height: 18)
                    .background(Palette.sunken, in: RoundedRectangle(cornerRadius: 5, style: .continuous))
                    .overlay(RoundedRectangle(cornerRadius: 5, style: .continuous).strokeBorder(Palette.line2, lineWidth: 1))
            }
            if let date = (part1 ?? part2)?.date {
                Text(Ago.day(date))
                    .font(.ui(12))
                    .foregroundStyle(Palette.label3)
                    .help(Format.dateTime(date))
            }
            line(1, part1)
            line(2, part2)
        }
        // The part lines' own inset brings their chevrons under the other rows' chevrons.
        .padding(.leading, 14)
        .padding(.trailing, 6)
        .padding(.vertical, 12)
        .frame(maxWidth: .infinity, alignment: .leading)
    }

    @ViewBuilder private func line(_ part: Int, _ entry: SessionHistoryEntry?) -> some View {
        let text = "Part \(part): " + AssessmentRunRows.line(entry)
        if let entry {
            PartLine(text: text) { open(entry) }
                .contextMenu {
                    Button(entry.openLabel) { open(entry) }
                    Button("Show in Finder") { NSWorkspace.shared.activateFileViewerSelecting([entry.directory]) }
                    Divider()
                    Button("Delete…", role: .destructive) { delete(entry) }
                }
        } else {
            Text(text)
                .font(.ui(12.5))
                .foregroundStyle(Palette.label3)
                .padding(.vertical, 4)
                .padding(.horizontal, 8)
        }
    }

    private struct PartLine: View {
        let text: String
        let open: () -> Void
        @State private var hovering = false

        var body: some View {
            Button(action: open) {
                HStack(spacing: 8) {
                    Text(text)
                        .font(.ui(12.5))
                        .foregroundStyle(Palette.label)
                        .lineLimit(1)
                    Spacer(minLength: 8)
                    Image(systemName: "chevron.right")
                        .font(.ui(10.5, .semibold))
                        .foregroundStyle(Palette.label3)
                }
                .padding(.vertical, 4)
                .padding(.horizontal, 8)
                .background { RowBackground(selected: false, hovering: hovering, radius: 8) }
                .contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            .onHover { hovering = $0 }
        }
    }
}
