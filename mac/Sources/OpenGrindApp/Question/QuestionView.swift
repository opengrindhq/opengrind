import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// A question's page: what it is and the ways into it, its solution among them, then its tabs (the statement, who
/// asked it and when, your attempts), and beside them your status, its lists, the variants asked and related questions.
///
/// The header and the tabs stay put; each tab and the side panel scroll on their own, so the
/// rule between them runs the panel's full height.
struct QuestionView: View {
    @Bindable var app: AppModel
    let id: String
    @State private var tab: QuestionTabRequest.Tab
    /// The tabs shown since the page opened: their scroll views are kept, each where it was left.
    @State private var shownTabs: Set<QuestionTabRequest.Tab> = []
    @AppStorage(QuestionAskedAtTab.windowKey) private var evidenceWindow = EvidenceWindow.months12
    @State private var page = QuestionPageData()
    @State private var isTapPresented = false
    @State private var tapDraft = TapDraft()
    /// Opens the solution across the window, at the place it was left: the Solution tile offers to continue there.
    @State private var opener: SolutionOpener

    init(app: AppModel, id: String) {
        self.app = app
        self.id = id
        let first = app.memo("tab").flatMap(QuestionTabRequest.Tab.init(rawValue:)) ?? .problem
        _tab = State(initialValue: first)
        _shownTabs = State(initialValue: [first])
        _opener = State(initialValue: SolutionOpener(place: SolutionPlace(app: app)))
    }

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            PageHeader(app: app) { DeckBar(app: app, id: id) }
            if let entry = app.entry(id) {
                QuestionHeader(app: app, entry: entry, solution: solutionTile(entry), hintsFirst: !entry.isBuild && !entry.isCodebase,
                               resumesAt: opener.place.resumesAt == nil ? nil : opener.place.resumes(in: app.solutionFormat(of: entry)))
                    .padding(.horizontal, 26)
                    .padding(.top, 6)
                    .padding(.bottom, 16)
                QuestionTabBar(tab: $tab, counts: counts)
                ResizableSplit(width: .questionSide, name: "the side panel") {
                    // Each tab has its own scroll view, kept once it has been shown, so it stays where it was left.
                    ZStack(alignment: .topLeading) {
                        ForEach(kept, id: \.self) { item in
                            let shown = item == tab
                            ScrollView {
                                content(entry, item)
                                    .padding(.horizontal, 26)
                                    .padding(.top, 22)
                                    .padding(.bottom, 32)
                                    .frame(maxWidth: .infinity, alignment: .topLeading)
                            }
                            .scrollEdgeEffectStyle(.soft, for: .top)
                            .opacity(shown ? 1 : 0)
                            .allowsHitTesting(shown)
                            .accessibilityHidden(!shown)
                        }
                    }
                } side: {
                    ScrollView {
                        QuestionSidePanel(app: app, entry: entry, sightings: page.sightings)
                            .padding(.horizontal, 20)
                            .padding(.vertical, 22)
                            .frame(maxWidth: .infinity, alignment: .topLeading)
                    }
                }
            } else {
                EmptyNote(systemImage: "questionmark.square.dashed", title: "This question isn't here",
                          message: "It may have been renamed or removed since this page was opened.")
                    .padding(.top, 60)
                Spacer()
            }
        }
        .task(id: id) { await page.load(app: app, id: id) }
        .modifier(SolutionRequests(app: app, opener: opener) { if let entry = app.entry(id) { readSolution(entry) } })
        // Asked for before the question was read: it opens now.
        .onChange(of: page.reads) { if let entry = app.entry(id) { opener.proceed(source(entry), in: app) } }
        // The brief names files and methods, so it follows the language the room would open in.
        .onChange(of: app.settings.interview.codebaseLanguage) {
            page.codebaseLanguage = page.codebase.map(app.codebaseLanguage(for:))
        }
        .onChange(of: tab) {
            app.setMemo("tab", tab.rawValue)
            shownTabs.insert(tab)
        }
        // The screens tour picks a tab; otherwise the page keeps the one you chose.
        .onChange(of: QuestionTabRequest.shared.tab, initial: true) { _, requested in
            if let requested { tab = requested }
        }
        .onChange(of: QuestionTabRequest.shared.showsTapSheet) { _, shows in
            isTapPresented = shows
        }
        .sheet(isPresented: $isTapPresented, onDismiss: { QuestionTabRequest.shared.showsTapSheet = false }) {
            QuestionTapSheet(app: app, questionID: id, draft: $tapDraft)
        }
    }

    private func retry() {
        page.startAgain()
        // Asked for before it failed: its tile turns the spinner again.
        opener.proceed(.reading, in: app)
        Task { await page.load(app: app, id: id) }
    }

    private func readSolution(_ entry: CatalogEntry) {
        // A question that didn't open is tried again: the tile is how it is asked for.
        if case .failed = source(entry), !app.isPageCovered { retry() }
        opener.place.startAgain(in: app.solutionFormat(of: entry))
        opener.open(source(entry), in: app)
    }

    private func source(_ entry: CatalogEntry) -> SolutionOpener.Source {
        QuestionSolutions.source(app: app, entry: entry, page: page, place: opener.place)
    }

    /// The strip's Solution tile; nil where there is nothing to read.
    private func solutionTile(_ entry: CatalogEntry) -> SolutionTile? {
        guard entry.listsSolution else { return nil }
        var tile = SolutionTile(isOpening: opener.isOpening, failure: opener.failure) { readSolution(entry) }
        switch source(entry) {
        case .none: return nil
        // Already asked for, it shows its spinner.
        case .reading: tile.isReading = !opener.isOpening
        // One that didn't open can be asked for again, and ⌘R is the tile's.
        case .ready, .heldBack, .failed: break
        }
        return tile
    }

    private var counts: [QuestionTabRequest.Tab: Int] {
        [.askedAt: QuestionAskedAtTab.tabCount(app.questionEvidence(id), stored: evidenceWindow), .attempts: QuestionAttempts.rows(app.history, question: id).count]
    }

    /// The tab on screen and those shown before it, in the tab bar's order.
    private var kept: [QuestionTabRequest.Tab] {
        QuestionTabRequest.Tab.allCases.filter { $0 == tab || shownTabs.contains($0) }
    }

    @ViewBuilder private func content(_ entry: CatalogEntry, _ tab: QuestionTabRequest.Tab) -> some View {
        switch tab {
        case .problem:
            ProblemAndAskedAt {
                QuestionProblemTab(entry: entry, page: page, retry: retry)
            } askedAt: {
                QuestionAskedAtTab(app: app, id: id, sightings: page.sightings) { isTapPresented = true }
            }
        case .askedAt:
            QuestionAskedAtTab(app: app, id: id, sightings: page.sightings) { isTapPresented = true }
        case .attempts:
            QuestionAttemptsTab(app: app, entry: entry)
        }
    }
}

/// What the page reads once it opens: the sightings, the question as published, the dossier
/// (statement with its examples, figures and constraints). A catalog question not on this Mac
/// is downloaded first, once; if that fails the page says why and offers to try again.
@MainActor @Observable
final class QuestionPageData {
    /// Why the question couldn't be opened.
    enum Failure: Equatable {
        /// Not on this Mac, and the server couldn't be reached.
        case notDownloaded
        case other(String)

        init(_ error: Error) {
            if case ProblemLibraryError.notDownloaded = error { self = .notDownloaded } else { self = .other(error.localizedDescription) }
        }

        /// What went wrong, or what to do about it, in a sentence.
        var message: String {
            switch self {
            case .notDownloaded: "Connect to the internet to open it."
            case .other(let message): message
            }
        }
    }

    var sightings: [Sighting]?
    var question: CatalogQuestion?
    var dossier: ProblemDossier?
    /// A Codebase question as the room may read it: its brief for the page, with its names not yet filled in.
    var codebase: CodebaseQuestion?
    /// The language the brief reads in: the one the room would open in, which follows the last language chosen in a room.
    var codebaseLanguage: CodeLanguage?
    var failure: Failure?
    var isLoading = true
    /// How many times it has been read, so the page knows when an answer came.
    private(set) var reads = 0
    /// When the page last began to load: its statement's skeleton keeps the one wait before it shows, through both steps.
    private var loadStarted = Date()

    func load(app: AppModel, id: String) async {
        loadStarted = Date()
        // The page opens loading: only a retry has anything to put back.
        if !isLoading || failure != nil { startAgain() }
        // A tour's picture of the page as a slow machine shows it.
        if app.loadingHold == .content { return }
        let isListed = app.entry(id) != nil
        do {
            try await app.ensureQuestion(id)
        } catch {
            failure = Failure(error)
        }
        sightings = await app.sightings(for: id, fetch: false)
        if failure == nil, QuestionPageSource.of(app.entry(id)) == .codebase {
            do {
                // The brief names files and methods, so the page reads it in the language the room would open in.
                let read = try await app.loadCodebaseQuestion(id: id)
                codebase = read
                codebaseLanguage = app.codebaseLanguage(for: read)
            } catch { failure = Failure(error) }
        } else if failure == nil {
            do {
                question = try await app.loadCatalogQuestion(id, fetch: false)
            } catch {
                // A question the catalog lists must have its page.
                question = nil
                if isListed { failure = Failure(error) }
            }
            if failure == nil, app.entry(id)?.isPlayable == true { dossier = try? await app.loadDossier(id: id, fetch: false) }
        }
        if failure != nil {
            question = nil
            dossier = nil
            codebase = nil
        }
        isLoading = false
        reads += 1
    }

    /// Reading once more, after it failed.
    func startAgain() {
        isLoading = true
        failure = nil
    }

    /// How long the statement's skeleton still waits before it shows (`LoadingTiming.appearsAfter`, counted from the load's start), so a page
    /// that reads its question and draws its statement quickly never flashes one.
    var skeletonDelay: Double { max(0, LoadingTiming.appearsAfter - Date().timeIntervalSince(loadStarted)) }

    /// The statement as the setup's peek draws it, from the dossier when there is one.
    var statement: StatementContent? {
        // A Build question's examples belong to its stages, which the page mustn't show ahead of the room.
        if let codebase {
            return StatementContent(markdown: (codebaseLanguage.map(codebase.rendered(in:)) ?? codebase).statement)
        }
        if let dossier { return dossier.isBuild ? StatementContent(markdown: dossier.statement) : StatementContent(dossier) }
        if let text = question?.statement, !text.isEmpty { return StatementContent(markdown: text) }
        return nil
    }
}

/// Which file a question's page reads: a Codebase question's own, or the catalog question every other kind is. A Codebase app task's
/// tests aren't a catalog question's, so it can't be read as one. Pure, so a test loads every listed question the way its page does.
enum QuestionPageSource: Equatable {
    case codebase
    case catalogQuestion

    static func of(_ entry: CatalogEntry?) -> QuestionPageSource { entry?.isCodebase == true ? .codebase : .catalogQuestion }
}

// MARK: - Header

/// The question's Overview: what is asked, in one sentence, read before the tiles and the statement. The rooms show the same
/// sentence at the top of their statement (`StatementHTML`).
struct QuestionOverview: View {
    let text: String

    var body: some View {
        VStack(alignment: .leading, spacing: 5) {
            SectionLabel("Overview", color: Palette.accentText)
            Text(text)
                .font(.ui(15.5, .medium))
                .foregroundStyle(Palette.label)
                .fixedSize(horizontal: false, vertical: true)
                .textSelection(.enabled)
        }
        .padding(.horizontal, 16)
        .padding(.top, 11)
        .padding(.bottom, 12)
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(Palette.accentTint, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.accentTint, lineWidth: 1))
    }
}

/// Difficulty, catalog status and (on request) topics; the title and the Overview (or the summary); Practice, Solution, Learn and
/// Interview as a strip of tiles.
private struct QuestionHeader: View {
    @Bindable var app: AppModel
    let entry: CatalogEntry
    let solution: SolutionTile?
    let hintsFirst: Bool
    let resumesAt: String?
    @AppStorage(LibraryDefaults.showTopicsKey) private var showTopics = false

    var body: some View {
        let flagSubject = app.flagSubject(entry.id)
        VStack(alignment: .leading, spacing: 0) {
            HStack(spacing: 8) {
                DifficultyPill(difficulty: entry.difficulty)
                QuestionStatusTag(status: entry.status)
                if entry.offersAI { WithAIMark() }
                if showTopics {
                    ForEach(entry.topics, id: \.self) { topic in
                        Tag(app.topicName(topic))
                            .help(app.topicGroupName(topic))
                            .transition(.opacity)
                    }
                }
                Spacer(minLength: 12)
                if let flagSubject {
                    QuestionFlagButton(app: app, subject: flagSubject, flush: entry.topics.isEmpty ? Edge.Set.trailing : Edge.Set())
                }
                if !entry.topics.isEmpty {
                    Button {
                        withAnimation(.easeOut(duration: 0.15)) { showTopics.toggle() }
                    } label: {
                        HStack(spacing: 5) {
                            Image(systemName: showTopics ? "eye.slash" : "eye").font(.ui(11))
                            Text(showTopics ? "Hide topics" : "Show topics")
                        }
                    }
                    .buttonStyle(.opengrind(.ghost, .small, flush: .trailing))
                    .help("Topics can give the approach away")
                }
            }
            // The formats are chosen on the start sheet, beside the session they run as.
            titleBlock(flagSubject: flagSubject)
                .frame(maxWidth: 720, alignment: .leading)
                .padding(.top, 12)
            startStrip
                .padding(.top, 16)
        }
    }

    private func titleBlock(flagSubject: QuestionFlagSubject?) -> some View {
        VStack(alignment: .leading, spacing: 7) {
            Text(entry.title)
                .display(30, .bold)
                .foregroundStyle(Palette.label)
                .fixedSize(horizontal: false, vertical: true)
                .textSelection(.enabled)
            if let overview = entry.overview {
                QuestionOverview(text: overview)
                    .padding(.top, 7)
            } else if !entry.summary.isEmpty {
                Text(entry.summary)
                    .font(.ui(13.5))
                    .foregroundStyle(Palette.label2)
                    .fixedSize(horizontal: false, vertical: true)
            }
            if let flagSubject { QuestionFlagLine(app: app, subject: flagSubject) }
            if !entry.isPlayable {
                HStack(alignment: .firstTextBaseline, spacing: 6) {
                    Image(systemName: "info.circle").foregroundStyle(Palette.warning)
                    Text("Seen in interviews, not written up yet.")
                        .foregroundStyle(Palette.label2)
                        .fixedSize(horizontal: false, vertical: true)
                }
                .font(.ui(12))
                .padding(.top, 2)
            }
        }
    }

    /// "Continue" while the format a Build question opens on has unfinished work.
    private var practiceTitle: String {
        guard let format = app.buildFormat(forQuestion: entry.id, offered: entry.formats), app.hasBuildDraft(question: entry.id, format: format) else {
            return "Practice"
        }
        return "Continue"
    }

    /// Practice, Solution, Learn, Interview. Practice is always there, greyed with its reason when the question isn't written up. A
    /// session's tile opens the start sheet with that session chosen; Solution opens the reader.
    private var startStrip: some View {
        let kinds = SessionKind.allCases.filter { kind in kind == .practice || kind != .help && entry.supports(kind) }
        let rows = QuestionAttempts.rows(app.history, question: entry.id).map(\.kind)
        let nudge = entry.isPlayable ? StartNudge.next(status: app.status(of: entry.id), rows: rows, supports: entry.supports) : nil
        return SessionStartStrip(
            kinds: kinds,
            facts: StartTile.Facts(interviewer: app.settings.interview.interviewerName, offersAI: entry.offersAI, hintsFirst: hintsFirst, resumesAt: resumesAt),
            solution: solution, practiceTitle: practiceTitle, practiceIsOpening: app.practiceOpening == entry.id,
            canStart: entry.isPlayable && app.canStartSomethingNew && app.practiceOpening == nil, nudge: nudge,
            help: { _ in
                !entry.isPlayable ? "Not written up yet, so it can't be practiced"
                : !app.canStartSomethingNew ? "Finish the session that's open first" : nil
            }
        ) { app.startSession(on: entry.id, kind: $0) }
    }
}

// MARK: - Tabs

struct QuestionTabBar: View {
    @Binding var tab: QuestionTabRequest.Tab
    var tabs = QuestionTabRequest.Tab.allCases
    let counts: [QuestionTabRequest.Tab: Int]
    @Namespace private var namespace

    var body: some View {
        HStack(spacing: 22) {
            ForEach(tabs, id: \.self) { item in
                UnderlineTabButton(title: item.title, count: counts[item], selected: item == tab, namespace: namespace) {
                    withAnimation(.spring(duration: 0.28, bounce: 0.1)) { tab = item }
                }
            }
        }
        .padding(.horizontal, 26)
        .frame(maxWidth: .infinity, alignment: .leading)
        // It stops where the page's content stops, as every other rule does.
        .overlay(alignment: .bottom) { Hairline().padding(.horizontal, Metrics.pageMargin) }
    }
}

extension QuestionTabRequest.Tab {
    var title: String {
        switch self {
        case .problem: "Problem"
        case .askedAt: "Asked at"
        case .attempts: "Attempts"
        }
    }
}

// MARK: - Problem

private struct QuestionProblemTab: View {
    let entry: CatalogEntry
    let page: QuestionPageData
    let retry: () -> Void
    /// The statement whose page has drawn. Until the one on screen has, the skeleton stays over it: the web view is clear while it loads.
    @State private var drawn: StatementContent?

    var body: some View {
        // One skeleton from the page's open until its statement has drawn, through both steps, so it neither restarts nor flashes.
        ZStack(alignment: .topLeading) {
            if let statement = page.statement {
                StatementView(content: statement, onDrawn: { drawn = statement })
                    .environment(\.statementSize, .reading)
                    .frame(maxWidth: Metrics.readingWidth, alignment: .leading)
            } else if page.isLoading {
                Color.clear.frame(height: 0)
            } else if let failure = page.failure {
                QuestionUnavailableNote(failure: failure, retry: retry)
            } else if !entry.isPlayable {
                EmptyNote(systemImage: "doc.text.magnifyingglass", title: "No statement yet",
                          message: "This question was seen in interviews but hasn't been written up. The Asked at tab shows what is known about it.")
            } else {
                EmptyNote(systemImage: "exclamationmark.triangle", title: "Couldn't open the statement",
                          message: "The question's file on this Mac has no statement that can be shown.") {
                    Button("Try again", action: retry).buttonStyle(.secondary)
                }
            }
            if waiting {
                LoadingSkeleton(shape: .text, inset: false, delay: page.skeletonDelay)
            }
        }
    }

    /// Still reading the question, or its statement's page hasn't drawn yet.
    private var waiting: Bool {
        if let statement = page.statement { return drawn != statement }
        return page.isLoading
    }
}

/// The statement keeps its reading width. Where the page has room for a second column, who asked it stands beside it, so a wide window has something to show
/// and nobody has to switch tabs to see it.
private struct ProblemAndAskedAt<Problem: View, AskedAt: View>: View {
    @ViewBuilder let problem: Problem
    @ViewBuilder let askedAt: AskedAt
    @State private var width: CGFloat = 0

    var body: some View {
        let beside = QuestionColumns.showsAskedAtBeside(width: width)
        HStack(alignment: .top, spacing: QuestionColumns.gap) {
            problem
                .frame(width: beside ? Metrics.readingWidth : nil, alignment: .topLeading)
            if beside {
                askedAt
                    .frame(maxWidth: .infinity, alignment: .topLeading)
            }
        }
        .frame(maxWidth: .infinity, alignment: .topLeading)
        .onGeometryChange(for: CGFloat.self) { $0.size.width } action: { width = $0 }
    }
}

/// What a question's page does with a wide main column. Pure, so the rule is tested without a window.
enum QuestionColumns {
    static let gap: CGFloat = 40
    /// A table of who asked it is usable from here.
    static let besideMinimum: CGFloat = 400

    static func showsAskedAtBeside(width: CGFloat) -> Bool { width >= Metrics.readingWidth + gap + besideMinimum }
}

/// The question couldn't be opened: not downloaded and offline, or its file couldn't be read.
struct QuestionUnavailableNote: View {
    let failure: QuestionPageData.Failure
    let retry: () -> Void

    var body: some View {
        switch failure {
        case .notDownloaded:
            // ProblemLibraryError.notDownloaded's sentence, split into a title and a line.
            EmptyNote(systemImage: "arrow.down.circle", title: "This question hasn't been downloaded yet",
                      message: failure.message) { tryAgain }
        case .other:
            EmptyNote(systemImage: "exclamationmark.triangle", title: "Couldn't open this question", message: failure.message) { tryAgain }
        }
    }

    private var tryAgain: some View {
        Button("Try again", action: retry).buttonStyle(.secondary)
    }
}

/// A button on the accent's tint with its ring: a contribution, quieter than the page's one
/// primary action ("+ I was asked this too").
struct TintButtonStyle: ButtonStyle {
    func makeBody(configuration: Configuration) -> some View {
        TintButton(configuration: configuration)
    }

    private struct TintButton: View {
        let configuration: Configuration
        @Environment(\.isEnabled) private var isEnabled
        @State private var hovering = false

        var body: some View {
            let shape = RoundedRectangle(cornerRadius: 8, style: .continuous)
            configuration.label
                .font(.ui(12.5, .semibold))
                .lineLimit(1)
                .foregroundStyle(Palette.accentText)
                .padding(.horizontal, 12)
                .frame(height: 30)
                .background(shape.fill(Palette.accentTint).overlay(shape.fill(Palette.accent.opacity(hovering ? 0.06 : 0))))
                .overlay(shape.strokeBorder(Palette.accentRing, lineWidth: 1))
                .contentShape(shape)
                .scaleEffect(configuration.isPressed ? 0.97 : 1)
                .opacity(isEnabled ? 1 : 0.45)
                .onHover { hovering = $0 && isEnabled }
                .animation(.easeOut(duration: 0.12), value: hovering)
                .animation(.spring(duration: 0.18, bounce: 0.35), value: configuration.isPressed)
        }
    }
}
