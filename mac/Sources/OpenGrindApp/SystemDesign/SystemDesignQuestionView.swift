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
/// is always there, as on every question. A tab with nothing to show isn't: no Learn or Interview, so no
/// attempts to list (practice isn't recorded). A question with fewer ways in says so under its title, instead of offering controls that do nothing.
struct SystemDesignQuestionView: View {
    @Bindable var app: AppModel
    let id: String
    @State private var tab: QuestionTabRequest.Tab
    @AppStorage(QuestionAskedAtTab.windowKey) private var evidenceWindow = EvidenceWindow.months12
    @State private var page = SystemDesignQuestionPage()
    @State private var expanded: ExpandedFigure?
    /// Opens the solution across the window, at the place it was left: the Solution tile offers to continue there.
    @State private var opener: SolutionOpener
    /// Who asked it, for the Asked at tab and the variants beside the page. Nil while loading.
    @State private var sightings: [Sighting]?
    @State private var isTapPresented = false
    @State private var tapDraft = TapDraft()
    @Environment(\.colorScheme) private var colorScheme

    init(app: AppModel, id: String) {
        self.app = app
        self.id = id
        _tab = State(initialValue: app.memo("tab").flatMap(QuestionTabRequest.Tab.init(rawValue:)) ?? .problem)
        _opener = State(initialValue: SolutionOpener(place: SolutionPlace(app: app)))
    }

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            PageHeader(app: app) { DeckBar(app: app, id: id) }
            if let listing = app.systemDesign.listing(id) {
                SystemDesignQuestionHeader(app: app, listing: listing, solution: solutionTile(listing), resumesAt: opener.place.resumesAt)
                    .padding(.horizontal, 26)
                    .padding(.top, 6)
                    .padding(.bottom, 16)
                QuestionTabBar(tab: shownTab(listing), tabs: tabs(listing), counts: [.askedAt: QuestionAskedAtTab.tabCount(app.questionEvidence(id), stored: evidenceWindow), .attempts: attempts.count])
                let shown = shownTab(listing).wrappedValue
                if let entry = app.entry(id) {
                    // The problem is one written page; a table or a list of attempts has a use for the width.
                    ResizableSplit(width: shown == .askedAt || shown == .attempts ? .questionSide : .questionSideOfReading, name: "the side panel") {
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
        .modifier(SolutionRequests(app: app, opener: opener, open: readSolution))
        // Asked for before the question was read: it opens now.
        .onChange(of: page.reads) { opener.proceed(source, in: app) }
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
        // The tour picks a tab; otherwise the page keeps your choice.
        .onChange(of: QuestionTabRequest.shared.tab, initial: true) { _, requested in
            if let requested { tab = requested }
        }
        .navigationTitle(app.systemDesign.listing(id)?.title ?? "")
    }

    private func readSolution() {
        // A question that didn't open is tried again: the tile is how it is asked for.
        if case .failed = page.content {
            page.startAgain()
            Task { await page.load(id: id, repo: app.repo) }
        }
        opener.open(source, in: app)
    }

    private var source: SolutionOpener.Source {
        guard app.systemDesign.listing(id)?.hasSolution == true else { return .none }
        switch page.content {
        case .loading: return .reading
        case .failed(let message): return .failed(message)
        case .ready(let question):
            guard let kind = question.solutionKind else { return .none }
            return .ready(PageSolution(title: question.title, category: "System design", kind: kind, place: opener.place, practice: {
                guard app.canStartSomethingNew else { return }
                app.fullSolution = nil
                app.openSystemDesign(id)
            }))
        }
    }

    /// The strip's Solution tile. The list already says whether there is one, so it is there from the start, and pressed while the
    /// question is still being read it opens as soon as it is.
    private func solutionTile(_ listing: SystemDesignListing) -> SolutionTile? {
        guard listing.hasSolution else { return nil }
        return SolutionTile(isOpening: opener.isOpening, failure: opener.failure, open: readSolution)
    }

    private var attempts: [SessionHistoryEntry] { QuestionAttempts.rows(app.history, question: id) }

    private func tabs(_ listing: SystemDesignListing) -> [QuestionTabRequest.Tab] {
        var tabs: [QuestionTabRequest.Tab] = [.problem, .askedAt]
        if listing.hasRooms || !attempts.isEmpty { tabs.append(.attempts) }
        return tabs
    }

    /// The tab on screen: the one chosen, or Problem when this question doesn't offer it (a remembered or requested Attempts
    /// on a question with no rooms showed a blank page under a bar with no tab selected).
    private func shownTab(_ listing: SystemDesignListing) -> Binding<QuestionTabRequest.Tab> {
        Binding(get: { tabs(listing).contains(tab) ? tab : .problem }, set: { tab = $0 })
    }

    @ViewBuilder private func content(_ listing: SystemDesignListing) -> some View {
        switch shownTab(listing).wrappedValue {
        case .attempts:
            attemptsTab(listing)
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
    /// How many times it has been read, so the page knows when an answer came.
    private(set) var reads = 0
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
        reads += 1
    }

    func startAgain() { content = .loading }

    func cached(_ key: String, _ make: () -> String) -> String {
        if let page = pages[key] { return page }
        let page = make()
        pages[key] = page
        return page
    }
}

/// The difficulty pill, the track and the category; the title; Practice, Solution, Learn and Interview as a strip of tiles.
private struct SystemDesignQuestionHeader: View {
    @Bindable var app: AppModel
    let listing: SystemDesignListing
    let solution: SolutionTile?
    let resumesAt: String?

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

    /// Practice, Solution, Learn, Interview; Learn and Interview only where the question has rooms.
    private var startStrip: some View {
        let kinds = SessionKind.allCases.filter { $0 == .practice || listing.hasRooms }
        let rows = QuestionAttempts.rows(app.history, question: listing.id).map(\.record.kind)
        let nudge = StartNudge.nextOnDesign(rows: rows, supports: { _ in listing.hasRooms })
        return SessionStartStrip(
            kinds: kinds, facts: StartTile.Facts(interviewer: app.settings.interview.interviewerName, design: true, resumesAt: resumesAt),
            solution: solution, canStart: app.canStartSomethingNew, nudge: nudge,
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
    }

    /// What a button does, or why it is greyed.
    private func reason(_ help: String) -> String { app.canStartSomethingNew ? help : "Finish the session that's open first" }
}
