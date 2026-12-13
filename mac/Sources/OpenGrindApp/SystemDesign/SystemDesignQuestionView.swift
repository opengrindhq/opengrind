import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// The line under a question's title when it has fewer ways in than most.
enum SystemDesignPageWords {
    static func note(hasRooms: Bool, hasSolution: Bool) -> String? {
        switch (hasRooms, hasSolution) {
        case (true, true): nil
        case (false, true): "You can draw this on a board and compare it with the solution. It has no Learn or Interview."
        case (false, false): "You can draw this on a board. It has no solution, Learn or Interview."
        case (true, false): "It has no written solution."
        }
    }
}

/// A System Design question's page, the same shape as a DSA question's: what it is and the ways
/// into it, then its tabs, and beside them your status, its lists and the variants asked. Asked at
/// is always there, as on every question. A tab with nothing else to show isn't: no solution, no
/// Solutions tab; no Learn or Interview, so no attempts to list (practice isn't recorded).
/// A question with fewer ways in says so under its title, instead of offering controls that do nothing.
struct SystemDesignQuestionView: View {
    @Bindable var app: AppModel
    let id: String
    @State private var tab: QuestionTabRequest.Tab
    @AppStorage(QuestionAskedAtTab.windowKey) private var evidenceWindow = EvidenceWindow.months12
    @State private var page = SystemDesignQuestionPage()
    /// The solution once shown stays shown for this question: leaving the tab, or the page and coming Back, doesn't hide it.
    @State private var revealed: Bool
    @State private var expanded: ExpandedFigure?
    /// Where the solution is being read, across the window: the Solutions tab's card offers to continue there.
    @State private var solutionPlace: SolutionPlace
    /// Who asked it, for the Asked at tab and the variants beside the page. Nil while loading.
    @State private var sightings: [Sighting]?
    @State private var isTapPresented = false
    @State private var tapDraft = TapDraft()
    @Environment(\.colorScheme) private var colorScheme

    init(app: AppModel, id: String) {
        self.app = app
        self.id = id
        _tab = State(initialValue: app.memo("tab").flatMap(QuestionTabRequest.Tab.init(rawValue:)) ?? .problem)
        _revealed = State(initialValue: app.memo("revealed") == "1")
        _solutionPlace = State(initialValue: SolutionPlace(app: app))
    }

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            PageHeader(app: app) { DeckBar(app: app, id: id) }
            if let listing = app.systemDesign.listing(id) {
                SystemDesignQuestionHeader(app: app, listing: listing)
                    .padding(.horizontal, 26)
                    .padding(.top, 6)
                    .padding(.bottom, 16)
                QuestionTabBar(tab: shownTab(listing), tabs: tabs(listing), counts: [.askedAt: QuestionAskedAtTab.tabCount(app.questionEvidence(id), stored: evidenceWindow), .attempts: attempts.count])
                let shown = shownTab(listing).wrappedValue
                if let entry = app.entry(id) {
                    // The problem is one written page; a table or a list of attempts has a use for the width. The solutions are read without the panel.
                    ResizableSplit(width: shown == .askedAt || shown == .attempts ? .questionSide : .questionSideOfReading, showsSide: shown != .solutions, name: "the side panel") {
                        content(listing)
                            .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
                    } side: {
                        ScrollView {
                            QuestionSidePanel(app: app, entry: entry, sightings: sightings)
                                .padding(.horizontal, 20)
                                .padding(.vertical, 22)
                                .frame(maxWidth: .infinity, alignment: .topLeading)
                        }
                    }
                } else {
                    content(listing)
                        .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
                }
            } else {
                EmptyNote(systemImage: "questionmark.square.dashed", title: "This question isn't here",
                          message: "It may have been renamed or removed since this page was opened.")
                    .padding(.top, 60)
                Spacer()
            }
        }
        .overlay {
            if let expanded {
                ExpandedFigureView(figure: expanded) { self.expanded = nil }
                    .ignoresSafeArea()
            }
        }
        .onChange(of: tab) { app.setMemo("tab", tab.rawValue) }
        .onChange(of: revealed) { app.setMemo("revealed", revealed ? "1" : nil) }
        // Again when the catalog is replaced: an update to this question shows without leaving the page.
        .task(id: "\(id)@\(app.catalogRevision)") {
            await app.pagesReady()
            await page.load(id: id, repo: app.repo)
        }
        .task(id: id) { sightings = await app.sightings(for: id, fetch: false) }
        .onChange(of: QuestionTabRequest.shared.showsTapSheet) { _, shows in
            isTapPresented = shows
        }
        .sheet(isPresented: $isTapPresented, onDismiss: { QuestionTabRequest.shared.showsTapSheet = false }) {
            QuestionTapSheet(app: app, questionID: id, draft: $tapDraft)
        }
        // The tour picks a tab and opens the solution; otherwise the page keeps your choice.
        .onChange(of: QuestionTabRequest.shared.tab, initial: true) { _, requested in
            if let requested { tab = requested }
        }
        .onChange(of: QuestionTabRequest.shared.revealsSolutions, initial: true) { _, reveals in
            if reveals { revealed = true }
        }
        .navigationTitle(app.systemDesign.listing(id)?.title ?? "")
    }

    private var attempts: [SessionHistoryEntry] { QuestionAttempts.rows(app.history, question: id) }

    private func tabs(_ listing: SystemDesignListing) -> [QuestionTabRequest.Tab] {
        var tabs: [QuestionTabRequest.Tab] = [.problem, .askedAt]
        if listing.hasSolution { tabs.append(.solutions) }
        if listing.hasRooms || !attempts.isEmpty { tabs.append(.attempts) }
        return tabs
    }

    /// The tab on screen: the one chosen, or Problem when this question doesn't offer it (a remembered or requested Solutions
    /// on a statement-only question showed a blank page under a bar with no tab selected).
    private func shownTab(_ listing: SystemDesignListing) -> Binding<QuestionTabRequest.Tab> {
        Binding(get: { tabs(listing).contains(tab) ? tab : .problem }, set: { tab = $0 })
    }

    @ViewBuilder private func content(_ listing: SystemDesignListing) -> some View {
        switch shownTab(listing).wrappedValue {
        case .attempts:
            attemptsTab(listing)
        case .solutions:
            loaded { question in
                if let kind = question.solutionKind {
                    let solution = PageSolution(title: question.title, category: "System design", kind: kind,
                                                place: solutionPlace, practice: { guard app.canStartSomethingNew else { return }; app.fullSolution = nil; app.openSystemDesign(id) })
                    let figures = question.story.flatMap { $0.sections.isEmpty ? nil : $0.sections.reduce(0) { $0 + $1.figures.count } }
                        ?? question.chapter.map(SystemDesignChapter.figureCount) ?? 0
                    SolutionCard(category: "System design", steps: question.solutionSteps,
                                 place: solutionPlace, fine: figures > 0 ? "\(figures) figure\(figures == 1 ? "" : "s"), each opens large." : nil) {
                        revealed = true
                        app.fullSolution = solution
                    }
                }
            }
        case .askedAt:
            ScrollView {
                QuestionAskedAtTab(app: app, id: id, sightings: sightings) { isTapPresented = true }
                    .padding(.horizontal, 26)
                    .padding(.top, 22)
                    .padding(.bottom, 32)
                    .frame(maxWidth: .infinity, alignment: .topLeading)
            }
        case .problem:
            loaded { question in
                reader(page.cached("question") { SystemDesignChapter.questionPage(question) })
            }
        }
    }

    private func reader(_ html: String) -> some View {
        SystemDesignPageView(html: html, dark: colorScheme == .dark) { expanded = $0 }
            .frame(maxWidth: .infinity, maxHeight: .infinity)
    }

    @ViewBuilder private func loaded(@ViewBuilder _ show: (SystemDesignQuestion) -> some View) -> some View {
        switch page.content {
        case .loading:
            LoadingSkeleton(shape: .text, inset: false).padding(.horizontal, 26).padding(.top, 22)
        case .failed(let message):
            EmptyNote(systemImage: "exclamationmark.triangle", title: "This question didn't open", message: message) {
                Button("Try again") { Task { await page.load(id: id, repo: app.repo) } }
                    .buttonStyle(.secondary)
            }
                .padding(.top, 60)
                .frame(maxWidth: .infinity)
        case .ready(let question):
            show(question)
        }
    }

    @ViewBuilder private func attemptsTab(_ listing: SystemDesignListing) -> some View {
        ScrollView {
            Group {
                if attempts.isEmpty {
                    EmptyNote(systemImage: "clock.arrow.circlepath", title: "No attempts yet",
                              message: "Your Learn and Interview sessions on this question will be listed here.")
                        .padding(.top, 20)
                } else {
                    QuestionAttemptsList(app: app, rows: attempts)
                }
            }
            .padding(.horizontal, 26)
            .padding(.top, 22)
            .padding(.bottom, 32)
            .frame(maxWidth: .infinity, alignment: .topLeading)
        }
    }
}

/// What the page reads once it opens, from the catalog on this Mac.
@MainActor @Observable
private final class SystemDesignQuestionPage {
    typealias Content = SystemDesignPractice.Content

    private(set) var content = Content.loading
    /// The pages already written for the question shown: a tab switched back to doesn't write its page again. Emptied when a
    /// load brings a different question (another id, or this one updated by the catalog).
    @ObservationIgnored private var pages: [String: String] = [:]

    func load(id: String, repo: CatalogRepository?) async {
        do {
            guard let repo else { throw ProblemLibraryError.notFound(id: id) }
            let question = try await Task.detached { try repo.systemDesignQuestion(id: id) }.value
            // The pages were written from what was read before; a changed question writes them again.
            if case .ready(let shown) = content, shown != question { pages = [:] }
            content = .ready(question)
        } catch {
            content = .failed(error.localizedDescription)
        }
    }

    func cached(_ key: String, _ make: () -> String) -> String {
        if let page = pages[key] { return page }
        let page = make()
        pages[key] = page
        return page
    }
}

/// The difficulty pill, the track and the category; the title; Learn, Practice and Interview as a strip of tiles.
private struct SystemDesignQuestionHeader: View {
    @Bindable var app: AppModel
    let listing: SystemDesignListing

    var body: some View {
        let flagSubject = QuestionFlagSubject(listing: listing)
        VStack(alignment: .leading, spacing: 12) {
            HStack(spacing: 8) {
                DifficultyPill(difficulty: listing.difficulty)
                Tag(app.systemDesign.shownTrackName(listing.track))
                Tag(app.systemDesign.categoryName(of: listing))
                Spacer(minLength: 12)
                QuestionFlagButton(app: app, subject: flagSubject, flush: .trailing)
            }
            HStack(alignment: .top, spacing: 24) {
                VStack(alignment: .leading, spacing: 7) {
                    Text(listing.title)
                        .display(30, .bold)
                        .foregroundStyle(Palette.label)
                        .fixedSize(horizontal: false, vertical: true)
                        .textSelection(.enabled)
                    QuestionFlagLine(app: app, subject: flagSubject)
                    if let note = SystemDesignPageWords.note(hasRooms: listing.hasRooms, hasSolution: listing.hasSolution) {
                        HStack(alignment: .firstTextBaseline, spacing: 6) {
                            Image(systemName: "info.circle").foregroundStyle(Palette.label3)
                            Text(note)
                                .foregroundStyle(Palette.label2)
                                .fixedSize(horizontal: false, vertical: true)
                        }
                        .font(.ui(12.5))
                    }
                }
                .frame(maxWidth: 720, alignment: .leading)
            }
            startStrip
                .padding(.top, 4)
        }
    }

    /// Learn, Practice, Interview; Learn and Interview only where the question has rooms.
    private var startStrip: some View {
        let kinds = SessionKind.allCases.filter { $0 == .practice || listing.hasRooms }
        let rows = QuestionAttempts.rows(app.history, question: listing.id).map(\.record.kind)
        let nudge = StartNudge.nextOnDesign(rows: rows, supports: { _ in listing.hasRooms })
        return SessionStartStrip(
            kinds: kinds, interviewer: app.settings.interview.interviewerName, design: true, nudge: nudge,
            help: { kind in
                switch kind {
                case .practice: reason("Draw it on a board and compare with the solution. Nothing is graded.")
                case .learn: reason("Learn it with a mentor, at the board")
                default: reason("A mock interview on it")
                }
            }
        ) { kind in
            if kind == .practice { app.openSystemDesign(listing.id) } else { app.startSystemDesignSession(listing.id, kind: kind) }
        }
        .disabled(!app.canStartSomethingNew)
    }

    /// What a button does, or why it is greyed.
    private func reason(_ help: String) -> String { app.canStartSomethingNew ? help : "Finish the session that's open first" }
}
