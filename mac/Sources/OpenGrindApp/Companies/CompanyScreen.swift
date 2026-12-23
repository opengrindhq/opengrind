import OpenGrindSession
import SwiftUI

/// A company's page: what its interviews look like for a role and level (the Loop page), the questions it asks,
/// and what people shared. Read from catalog.db when the page opens and when the role or level changes.
///
/// The name, the tabs and the role and level stay at the top; under them each tab scrolls on its own. Questions shows one kind of
/// question at a time, picked with a tile for each kind, as one list of rows that are all the same height: a lazy list of rows of
/// one height knows its whole length, so its scroll bar never jumps and it never leaves a row it shows undrawn.
struct CompanyScreen: View {
    @Bindable var app: AppModel
    let id: String

    init(app: AppModel, id: String) {
        self.app = app
        self.id = id
        // Coming back to the page finds the tab, role, level and kind it was left on.
        let tab = app.memo("tab").flatMap(Tab.init(rawValue:)) ?? .expect
        _tab = State(initialValue: tab)
        _family = State(initialValue: app.memo("family"))
        _band = State(initialValue: app.memo("band"))
        _kind = State(initialValue: app.memo("kind"))
    }

    /// How far a tab was scrolled is kept for each tab, and on Questions for each kind at each role and level.
    private static func offsetKey(_ tab: Tab) -> String { "scrollY." + tab.rawValue }
    private func questionsKey(_ section: String) -> String { Self.offsetKey(.questions) + "." + [section, family ?? "", band ?? ""].joined(separator: ".") }

    enum Tab: String, CaseIterable, Identifiable {
        case expect = "What to expect", questions = "Questions", posts = "Posts"
        var id: String { rawValue }
    }

    @State private var tab = Tab.expect
    @State private var ladder: [(family: CatalogRepository.Family, rungs: [CatalogRepository.Rung])] = []
    @State private var family: String?
    @State private var band: String?
    @State private var page: CatalogRepository.LoopPage?
    /// The questions at this role and level by kind, all of them.
    @State private var questions: [String: [CatalogRepository.CompanyQuestion]] = [:]
    @State private var sections: [WorkKindSection] = []
    @State private var questionsAtLevel = false
    @State private var questionCounts: [String: Int] = [:]
    /// The kind of question the Questions tab shows. Nil, or one this level doesn't have, is the first.
    @State private var kind: String?
    @State private var categories: [CatalogRepository.Category] = []
    @State private var posts: (rows: [Experience], total: Int) = ([], 0)
    @State private var postLimit = CompanyScreen.postPage
    private static let postPage = 100
    /// Whether the tab under the top has scrolled, which a hairline under the top shows.
    @State private var isScrolled = false
    /// Counts the times the page was opened afresh while on screen: the tabs' scroll views start again at their tops.
    @State private var landed = 0
    /// The kind tiles' width, for how many go to a row.
    @State private var tilesWidth: CGFloat = 0

    private var name: String { app.companyName(id) }
    private var rungs: [CatalogRepository.Rung] { ladder.first { $0.family.id == family }?.rungs ?? [] }
    private var levelName: String { rungs.first { $0.band == band }?.label ?? familyName }
    private var familyName: String { ladder.first { $0.family.id == family }?.family.name ?? "" }
    private var hasQuestions: Bool { questionCounts.values.contains { $0 > 0 } }
    private var shownSection: WorkKindSection? { sections.first { $0.id == kind } ?? sections.first }

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            PageHeader(app: app) {
                PinButton(isPinned: app.isPinned(company: id), name: name, flush: .trailing) { app.togglePin(company: id) }
            }
            top
            tabContent
                .id(landed)
        }
        .animation(.easeOut(duration: 0.15), value: tab)
        .onAppear(perform: load)
        .onChange(of: CompanyTourRequest.shared.revision) {
            if let asked = CompanyTourRequest.tab { tab = asked } else { tab = .expect }
            if let asked = CompanyTourRequest.band { band = asked }
        }
        .onChange(of: CompanyTourRequest.shared.seeAll) {
            guard let asked = CompanyTourRequest.shared.seeAll else { return }
            CompanyTourRequest.shared.seeAll = nil
            seeAll(asked)
        }
        .onChange(of: app.companyLandings) {
            tab = app.memo("tab").flatMap(Tab.init(rawValue:)) ?? .expect
            family = app.memo("family")
            band = app.memo("band")
            kind = app.memo("kind")
            for key in [Self.offsetKey(.expect), Self.offsetKey(.posts)] + sections.map({ questionsKey($0.id) }) { app.setMemo(key, nil) }
            load()
            landed += 1
        }
        .onChange(of: app.catalogRevision) { load() }
        .onChange(of: app.progress.myPosts) { readPosts() }
        .onChange(of: postLimit) { readPosts() }
        .onChange(of: family) { scopeChanged() }
        .onChange(of: band) { scopeChanged() }
        .onChange(of: tab) {
            app.setMemo("tab", tab.rawValue)
            isScrolled = false
        }
        .onChange(of: kind) { app.setMemo("kind", kind) }
    }

    // MARK: Reading

    private func load() {
        guard let repo = app.repo else { return }
        ladder = repo.ladder(company: id)
        categories = repo.categories()
        // The role and level someone said they are preparing for, where this company has them.
        let start = HomeFile.shared.companyStart(for: app.settings.preparing)
        if family == nil || !ladder.contains(where: { $0.family.id == family }) {
            family = start.families.first { id in ladder.contains { $0.family.id == id } } ?? ladder.first?.family.id
            band = nil
        }
        // Else mid level when the ladder has it: the level most people ask about.
        if !rungs.contains(where: { $0.band == band }) {
            band = [start.band, "mid"].compactMap(\.self).first { band in rungs.contains { $0.band == band } } ?? rungs.first?.band
        }
        readPage()
        readQuestions()
        readPosts()
    }

    private func readPosts() {
        posts = app.posts(about: id, limit: postLimit)
    }

    private func readPage() {
        guard let repo = app.repo else { return }
        page = repo.loopPage(company: id, family: family, band: band)
    }

    private func scopeChanged() {
        app.setMemo("family", family)
        app.setMemo("band", band)
        readPage()
        readQuestions()
    }

    /// Each kind's questions at the chosen level, or the company's when no report names it. All of them: a kind's tile says how many
    /// are done, and its list holds every one.
    private func readQuestions() {
        guard let repo = app.repo else { return }
        var read: [String: [CatalogRepository.CompanyQuestion]] = [:]
        var atLevel = false
        questionCounts = repo.companyQuestionCounts(company: id, family: family, band: band)
        sections = WorkKind.sections(of: categories, counts: questionCounts)
        for section in sections {
            for category in section.categories {
                let result = repo.companyQuestions(company: id, category: category, family: family, band: band, limit: nil)
                read[section.id, default: []] += result.rows
                atLevel = atLevel || result.atLevel
            }
        }
        questions = read
        questionsAtLevel = atLevel
    }

    /// A round's way to the questions: the Questions tab, on that round's kind.
    private func seeAll(_ category: String?) {
        if let section = sections.first(where: { $0.categories.contains(category ?? "") }) { kind = section.id }
        tab = .questions
    }

    /// The goal's level in this company's own words, when this page can show it.
    private func goalLevel(_ goal: LocalProgress.Goal) -> String? {
        ladder.first { $0.family.id == goal.family }?.rungs.first { $0.band == goal.band }?.label
    }

    /// To the goal's role and level when this page has them, otherwise to the goal's list.
    private func showGoal(_ goal: LocalProgress.Goal) {
        if goalLevel(goal) != nil {
            family = goal.family
            band = goal.band
            tab = Self.tabShowingGoal(from: tab)
        } else if let list = app.goalList {
            app.open(.list(list.id))
        }
    }

    /// Posts don't depend on the level, so going to the goal from there would change nothing you can see.
    static func tabShowingGoal(from tab: Tab) -> Tab { tab == .posts ? .questions : tab }

    private func openSheet(makeGoal: Bool) {
        app.listSheet = app.companyListDraft(company: id, family: family, band: band, makeGoal: makeGoal).map(ListSheet.company)
    }

    // MARK: Pieces

    private var header: some View {
        HStack(alignment: .center, spacing: 14) {
            CompanyTile(name: name, size: 42)
            Text(name)
                .font(.ui(24, .semibold))
                .tracking(-0.5)
                .foregroundStyle(Palette.label)
            Spacer(minLength: 16)
            if let goal = app.goal(forCompany: id), !app.isGoal(company: id, family: family, band: band) {
                let level = goalLevel(goal)
                Button { showGoal(goal) } label: {
                    Label(CompanyPageWords.goalElsewhere(level: level), systemImage: "flag.fill")
                }
                .buttonStyle(.opengrind(.secondary))
                .fixedSize()
                .help(CompanyPageWords.goalElsewhereHelp(company: name, level: level))
            }
        }
    }

    /// What stays at the top: the name, the tabs, the role and level with what you can do with them, and on Questions the kinds and the
    /// list's column labels.
    private var top: some View {
        VStack(alignment: .leading, spacing: 0) {
            header
                .padding(.top, 4)
                .padding(.bottom, 14)
            // While the goal's notice for this company shows, it asks the same thing: the card waits.
            if let goal = app.progress.goal, goal.company == id, !app.shareNotices.contains(where: { $0.isGoalAsk(for: id) }) {
                ShareGoalCard(company: name) { app.shareInterview(company: id, family: goal.family, band: goal.band) }
                    .padding(.bottom, 14)
            }
            VStack(alignment: .leading, spacing: 12) {
                tabs
                if !ladder.isEmpty || hasQuestions { scopeRow }
                if tab == .questions, !sections.isEmpty { kindTiles }
            }
            if tab == .questions, let section = shownSection {
                CompanyQuestionsHeading(app: app, company: name, levelName: ladder.isEmpty ? "" : levelName, atLevel: questionsAtLevel,
                                        rows: questions[section.id] ?? [])
                    .padding(.top, 14)
            }
        }
        .pageMargins()
        .padding(.bottom, tab == .questions && shownSection != nil ? 0 : 12)
        .overlay(alignment: .bottom) { if isScrolled, tab != .questions { Hairline() } }
    }

    /// Under the top, the tab's own scroll view.
    @ViewBuilder private var tabContent: some View {
        Group {
            switch tab {
            case .expect:
                ScrollView {
                    CompanyExpectTab(app: app, company: name, levelName: levelName, familyName: familyName, page: page, counts: questionCounts, seeAll: seeAll)
                        .pageMargins()
                        .padding(.top, 8)
                        .padding(.bottom, 28)
                }
                .keepsScrollPlace(app, key: Self.offsetKey(.expect))
                .onScrollGeometryChange(for: Bool.self) { $0.contentOffset.y + $0.contentInsets.top > 0.5 } action: { _, scrolled in isScrolled = scrolled }
            case .questions:
                if let section = shownSection {
                    CompanyQuestionList(app: app, company: name, section: section, rows: questions[section.id] ?? [], placeKey: questionsKey(section.id))
                        .id(questionsKey(section.id))
                } else {
                    EmptyNote(systemImage: "doc.text.magnifyingglass", title: "No questions for \(name) yet", message: "They appear here as people share them.")
                        .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .top)
                        .padding(.top, 40)
                }
            case .posts:
                ScrollView {
                    CompanyPostsTab(app: app, name: name, posts: posts.rows, total: posts.total) { postLimit += Self.postPage }
                        .pageMargins()
                        .padding(.top, 8)
                        .padding(.bottom, 28)
                }
                .keepsScrollPlace(app, key: Self.offsetKey(.posts))
                .onScrollGeometryChange(for: Bool.self) { $0.contentOffset.y + $0.contentInsets.top > 0.5 } action: { _, scrolled in isScrolled = scrolled }
            }
        }
        .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .top)
        .transition(.opacity)
    }

    /// A tile for each kind of question at this role and level, with how many are done: the Goal page's tiles. One is chosen.
    private var kindTiles: some View {
        let facts = app.workFacts
        let columns = HomeProgress.tileColumns(tiles: sections.count, width: tilesWidth)
        let compact = HomeProgress.tilesAreCompact(columns: columns, width: tilesWidth)
        return ColumnGrid(columns: .fixed(columns), spacing: 10, rowSpacing: 10, alignment: .top) {
            ForEach(sections) { section in
                let rows = questions[section.id] ?? []
                KindTile(title: section.name, count: (rows.count { facts.done[$0.id] != nil }, rows.count), selected: section.id == shownSection?.id,
                         compact: compact) { kind = section.id }
            }
        }
        .padding(.top, 4)
        .onGeometryChange(for: CGFloat.self) { $0.size.width } action: { tilesWidth = $0 }
    }

    private var tabs: some View {
        HStack(spacing: 22) {
            ForEach(Tab.allCases) { item in
                let on = item == tab
                Button { tab = item } label: {
                    Text(item.rawValue)
                        .font(.ui(13, on ? .semibold : .medium))
                        .foregroundStyle(on ? Palette.label : Palette.label3)
                        .padding(.vertical, 8)
                        .overlay(alignment: .bottom) {
                            Rectangle().fill(on ? Palette.accent : .clear).frame(height: 2).offset(y: 1)
                        }
                        .contentShape(Rectangle())
                }
                .buttonStyle(HoverLift())
                .accessibilityAddTraits(on ? .isSelected : [])
            }
            Spacer()
        }
        .overlay(alignment: .bottom) { Hairline() }
    }

    /// The role and level, and at the right end what you can make of them. The level strip gives way; the buttons never do.
    private var scopeRow: some View {
        HStack(spacing: 12) {
            if ladder.isEmpty { Spacer(minLength: 0) } else { picker }
            scopeActions
                .fixedSize()
                .layoutPriority(1)
        }
    }

    /// The role, then the level in the company's own words.
    @ViewBuilder private var picker: some View {
        if ladder.count > 1 {
            FilterMenu(title: "Role", value: familyName) {
                ForEach(ladder, id: \.family.id) { entry in
                    Button(entry.family.name) {
                        family = entry.family.id
                        band = rungs.first { $0.band == band }?.band ?? entry.rungs.first?.band
                    }
                }
            }
        } else {
            Text(familyName)
                .font(.ui(13, .semibold))
                .foregroundStyle(Palette.label)
        }
        // The whole ladder when it fits, a menu when it doesn't: a level's name is never cut.
        ViewThatFits(in: .horizontal) {
            ChoiceTrack(options: rungs.map(\.band), selection: Binding(get: { band ?? "" }, set: { band = $0 }),
                        title: { value in rungs.first { $0.band == value }?.label ?? value }, compact: true)
                .fixedSize()
            FilterMenu(title: "Level", value: levelName) {
                ForEach(rungs, id: \.band) { rung in
                    Button(rung.label) { band = rung.band }
                }
            }
        }
        .frame(maxWidth: .infinity, alignment: .leading)
    }

    /// Make a list or a goal of what's on screen; once this level is the goal, a way to it instead.
    @ViewBuilder private var scopeActions: some View {
        HStack(spacing: 8) {
            if app.isGoal(company: id, family: family, band: band), let list = app.goalList {
                Label("Your goal", systemImage: "flag")
                    .font(.ui(12.5, .semibold))
                    .foregroundStyle(Palette.accentText)
                    .padding(.horizontal, 10)
                    .frame(height: 26)
                    .background(Palette.accentTint, in: RoundedRectangle(cornerRadius: 7, style: .continuous))
                Button("Open goal") { app.open(.list(list.id)) }
                    .buttonStyle(.opengrind(.secondary))
            } else if hasQuestions {
                Button { openSheet(makeGoal: false) } label: { Label("Create a list", systemImage: "plus") }
                    .buttonStyle(.opengrind(.secondary))
                    .disabled(app.progressIsReadOnly)
                // With a goal for this company elsewhere, moving it here is an option, not the thing to do next.
                Button { openSheet(makeGoal: true) } label: { Label("Make this my goal", systemImage: "flag") }
                    .buttonStyle(.opengrind(app.goal(forCompany: id) == nil ? .primary : .secondary))
                    .disabled(app.progressIsReadOnly)
            }
        }
    }
}

// MARK: - What to expect

private struct CompanyExpectTab: View {
    let app: AppModel
    let company: String
    let levelName: String
    let familyName: String
    let page: CatalogRepository.LoopPage?
    /// How many questions the Questions tab has in each category at this role and level.
    let counts: [String: Int]
    let seeAll: (String?) -> Void

    var body: some View {
        content
            .frame(maxWidth: .infinity, alignment: .leading)
    }

    @ViewBuilder private var content: some View {
        if let page {
            VStack(alignment: .leading, spacing: 16) {
                provenance(page)
                if page.isWider {
                    NoticeBar(tone: .warning, text: widerText(page)) { EmptyView() }
                }
                main(page)
            }
        } else {
            EmptyNote(systemImage: "building.2", title: levelName.isEmpty ? "No page yet for \(company)" : "No page yet for \(levelName) at \(company)",
                      message: "Yours could be the first.") {
                Button("Share your interview") { app.show(.share) }
                    .buttonStyle(.opengrind(.secondary))
            }
            .frame(maxWidth: .infinity)
            .padding(.top, 40)
        }
    }

    private func provenance(_ page: CatalogRepository.LoopPage) -> some View {
        HStack(spacing: 8) {
            if page.basis == .contributed {
                Text("Contributed")
                    .font(.ui(11.5, .semibold))
                    .foregroundStyle(Palette.accentText)
                    .padding(.horizontal, 8)
                    .frame(height: 20)
                    .background(Palette.accentTint, in: RoundedRectangle(cornerRadius: 5, style: .continuous))
                Text("Written by people who went through this loop.")
            } else {
                Text("Built from people's reports")
            }
        }
        .font(.ui(12.5))
        .foregroundStyle(Palette.label2)
    }

    private func widerText(_ page: CatalogRepository.LoopPage) -> String {
        let family = familyName.isEmpty ? "engineers" : familyName.lowercased()
        let shows = page.scope == .company || page.family == nil ? "everyone who interviewed at \(company)" : "every level of \(family) at \(company)"
        return "Not enough interviews at this level yet. This page shows \(shows)."
    }

    // MARK: Main column

    private func main(_ page: CatalogRepository.LoopPage) -> some View {
        VStack(alignment: .leading, spacing: 18) {
            hero(page)
            VStack(alignment: .leading, spacing: 0) {
                ForEach(Array(page.stages.enumerated()), id: \.element.id) { index, stage in
                    StageView(app: app, stage: stage, number: index + 1, last: index == page.stages.count - 1, counts: counts, seeAll: seeAll)
                }
            }
        }
    }

    /// The loop at a glance: what an average loop holds, in words, then each kind of round and how often it comes up.
    private func hero(_ page: CatalogRepository.LoopPage) -> some View {
        // "Other" says nothing to prepare for.
        let loopRounds = (page.stages.first { $0.id == "loop" }?.rounds ?? []).filter { $0.kind != "other" }
        let mix = loopRounds.compactMap { round in round.perLoop.map { (name: round.kindName, perLoop: $0) } }
        // Questions asked inside other rounds count too: Amazon's leadership questions come in the coding and design rounds.
        let inside = LoopWords.inside(kinds: loopRounds.compactMap { round in round.perLoop.map { (name: round.kindName, perLoop: $0, also: round.also) } })
        let insideFloor = Dictionary(inside.map { ($0.name, $0.perLoop) }, uniquingKeysWith: { max($0, $1) })
        let headline = LoopWords.headline(kinds: mix)
            ?? page.rounds.map { "Usually \(LoopWords.roundsText($0)) \(LoopWords.roundsText($0) == "1" ? "round" : "rounds")" }
            ?? Self.stageLine(page.stages)
        let detail = LoopWords.detail(rounds: LoopWords.headline(kinds: mix) == nil ? nil : page.rounds, kinds: mix, inside: inside)
        return VStack(alignment: .leading, spacing: 0) {
            Text(headline)
                .font(.ui(24, .semibold))
                .tracking(-0.6)
                .foregroundStyle(Palette.label)
                .fixedSize(horizontal: false, vertical: true)
                .frame(maxWidth: Metrics.readingWidth, alignment: .leading)
            if let detail {
                Text(detail)
                    .font(.ui(13))
                    .foregroundStyle(Palette.label2)
                    .fixedSize(horizontal: false, vertical: true)
                    .frame(maxWidth: Metrics.readingWidth, alignment: .leading)
                    .padding(.top, 6)
            }
            if !mix.isEmpty {
                // A grid, so no entry is left alone on a line at any width.
                ColumnGrid(columns: .adaptive(minimum: 170), spacing: 16, rowSpacing: 8, alignment: .leading) {
                    ForEach(mix, id: \.name) { part in
                        HStack(spacing: 7) {
                            Text(part.name).font(.ui(12.5, .semibold)).foregroundStyle(Palette.label)
                            Text(LoopWords.legend(part.perLoop, inside: insideFloor[part.name])).font(.ui(12.5)).foregroundStyle(Palette.label2)
                        }
                    }
                }
                .padding(.top, 16)
            }
        }
        .padding(.horizontal, 20)
        .padding(.vertical, 18)
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(Palette.raised, in: RoundedRectangle(cornerRadius: 12, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 12, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
    }

    /// "Phone screen, then the loop": the stages in order, when there is no count of rounds to lead with.
    static func stageLine(_ stages: [CatalogRepository.LoopPage.Stage]) -> String {
        guard let first = stages.first else { return "No stages described yet" }
        return ([first.name] + stages.dropFirst().map { $0.name.prefix(1).lowercased() + $0.name.dropFirst() }).joined(separator: ", then ")
    }

}

/// One stage of the loop: a numbered pin on a line, then its rounds.
private struct StageView: View {
    let app: AppModel
    let stage: CatalogRepository.LoopPage.Stage
    let number: Int
    let last: Bool
    let counts: [String: Int]
    let seeAll: (String?) -> Void

    /// Only the kinds of round that have questions to open are rows.
    private var linked: [CatalogRepository.LoopPage.Round] { stage.rounds.filter { !$0.questions.isEmpty } }

    /// Nothing to open under it: a short step on the line, not a section with nothing in it.
    private var isStep: Bool { linked.isEmpty }

    var body: some View {
        HStack(alignment: .top, spacing: 12) {
            VStack(spacing: 0) {
                Text("\(number)")
                    .font(.mono(11, stage.id == "loop" ? .bold : .medium))
                    .foregroundStyle(stage.id == "loop" ? Palette.accentText : Palette.label2)
                    .frame(width: 24, height: 24)
                    .background(stage.id == "loop" ? Palette.accentTint : Palette.raised2, in: Circle())
                    .overlay(Circle().strokeBorder(stage.id == "loop" ? .clear : Palette.line2, lineWidth: 1))
                if !last {
                    Rectangle().fill(Palette.line2).frame(width: 1).frame(maxHeight: .infinity)
                }
            }
            .frame(width: 26)
            VStack(alignment: .leading, spacing: 10) {
                if isStep {
                    Text(stage.name).font(.ui(13.5, .medium)).foregroundStyle(Palette.label2).frame(minHeight: 24)
                } else {
                    Text(stage.name).font(.ui(15, .semibold)).tracking(-0.2).foregroundStyle(Palette.label)
                    VStack(spacing: 0) {
                        ForEach(Array(linked.enumerated()), id: \.element.id) { index, round in
                            if index > 0 { Hairline() }
                            RoundRow(app: app, stage: stage, round: round, counts: counts, seeAll: seeAll)
                        }
                    }
                    .background(Palette.panel, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
                    .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
                }
            }
            .padding(.bottom, last ? 0 : isStep ? 10 : 20)
        }
    }
}

/// A kind of round in a stage: its name, the questions it asked, and the way to the rest of them.
private struct RoundRow: View {
    let app: AppModel
    let stage: CatalogRepository.LoopPage.Stage
    let round: CatalogRepository.LoopPage.Round
    let counts: [String: Int]
    let seeAll: (String?) -> Void

    var body: some View {
        HStack(alignment: .top, spacing: 16) {
            VStack(alignment: .leading, spacing: 3) {
                Text(round.kindName)
                    .font(.ui(13, .semibold))
                    .foregroundStyle(Palette.label)
                if let also = LoopWords.alsoAsks(round.also) {
                    Text(also)
                        .font(.ui(11.5))
                        .foregroundStyle(Palette.label2)
                        .fixedSize(horizontal: false, vertical: true)
                }
            }
            .frame(width: 184, alignment: .leading)
            // Its first line sits level with the text in the 26 pt chips.
            .padding(.top, 5)
            VStack(alignment: .leading, spacing: 7) {
                ChipFlow(spacing: 6) {
                    ForEach(round.questions) { question in
                        Button { open(question) } label: {
                            HStack(spacing: 5) {
                                if app.isDone(question.id) { QuestionGlyph(app: app, id: question.id, domain: app.entry(question.id)?.domain, size: 13) }
                                Text(question.title)
                                    .font(.ui(12.5, .medium))
                                    .foregroundStyle(Palette.label)
                                    .lineLimit(1)
                            }
                                .padding(.horizontal, 9)
                                .frame(height: 26)
                                .background(Palette.sunken, in: RoundedRectangle(cornerRadius: 5, style: .continuous))
                                .overlay(RoundedRectangle(cornerRadius: 5, style: .continuous).strokeBorder(Palette.line2, lineWidth: 1))
                                .contentShape(Rectangle())
                        }
                        .buttonStyle(HoverLift())
                        .help(question.title)
                        .contextMenu {
                            if let entry = app.entry(question.id) {
                                QuestionContextMenu(app: app, id: question.id, entry: entry, open: { open(question) }, beforeSession: { open(question) })
                            }
                        }
                    }
                }
            }
            .frame(maxWidth: .infinity, alignment: .leading)
            // Only where the Questions tab has a section for this kind at this role and level.
            if !round.questions.isEmpty, let category = round.category, (counts[category] ?? 0) > 0 {
                Button("See all questions") { seeAll(round.category) }
                    .buttonStyle(.opengrind(.secondary, .small))
                    .help("Open the Questions tab at this kind of round")
            }
        }
        .padding(14)
    }

    private func open(_ question: CatalogRepository.LoopPage.Question) {
        app.openCompanyQuestion(question.id, among: round.questions.map(\.id), title: deckTitle, inRound: true)
    }

    /// What the deck is called on the question's page: "DSA" in the loop, "Phone screen, DSA" before it.
    private var deckTitle: String {
        stage.id == "loop" ? round.kindName : "\(stage.name), \(LoopWords.lowered(round.kindName))"
    }
}

/// A small card on the page's right rail.
struct RailCard<Content: View>: View {
    let eyebrow: String
    @ViewBuilder var content: Content

    var body: some View {
        VStack(alignment: .leading, spacing: 10) {
            SectionLabel(eyebrow)
            content
        }
        .padding(14)
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(Palette.raised, in: RoundedRectangle(cornerRadius: 10, style: .continuous))
        .overlay(RoundedRectangle(cornerRadius: 10, style: .continuous).strokeBorder(Palette.line, lineWidth: 1))
    }
}

// MARK: - Questions

/// Over the list, and staying put while it scrolls: what the list is, then its column labels.
private struct CompanyQuestionsHeading: View {
    let app: AppModel
    let company: String
    let levelName: String
    let atLevel: Bool
    /// The kind's rows, for what its middle column says.
    let rows: [CatalogRepository.CompanyQuestion]

    var body: some View {
        let state = rows.lazy.compactMap { app.roomState(of: $0.id, domain: $0.domain) }.first
        let last = rows.contains { $0.lastOn != nil } ? "Last asked" : ""
        VStack(alignment: .leading, spacing: 0) {
            Text(CompanyPageWords.questionsCaption(company: company, level: levelName, atLevel: atLevel))
                .font(.ui(12.5))
                .foregroundStyle(Palette.label2)
                .fixedSize(horizontal: false, vertical: true)
                .frame(maxWidth: .infinity, alignment: .leading)
            // Over the row's columns: the title starts past the row's glyph.
            HStack(alignment: .firstTextBaseline, spacing: 12) {
                SectionLabel("Question").padding(.leading, CompanyQuestionRow.glyph + 12)
                Spacer(minLength: 12)
                SectionLabel(CompanyPageWords.middleColumn(state)).frame(width: Metrics.difficultyColumn, alignment: .leading)
                SectionLabel(last).frame(width: CompanyQuestionRow.lastAskedWidth, alignment: .leading)
            }
            .padding(.top, 12)
            .padding(.bottom, 8)
            Hairline()
        }
    }
}

/// One kind's questions, every one, likeliest first. A lazy stack whose rows are all one height, alone in its scroll view: it knows its whole
/// length from the start, so the scroll bar never jumps, and it draws every row it shows. Never a lazy grid or stack inside another lazy stack:
/// that is what left rows blank and made the old page's scroll bar jump.
private struct CompanyQuestionList: View {
    let app: AppModel
    let company: String
    let section: WorkKindSection
    let rows: [CatalogRepository.CompanyQuestion]
    /// Where its scroll place is kept: a kind at a role and level.
    let placeKey: String

    var body: some View {
        let shown = rows.map(\.id)
        ScrollView {
            LazyVStack(alignment: .leading, spacing: 0) {
                ForEach(rows) { row in
                    VStack(spacing: 0) {
                        CompanyQuestionRow(app: app, row: row, shown: shown, listTitle: "\(company), \(section.name)")
                            .padding(.horizontal, -CompanyQuestionRow.inset)
                        Hairline()
                    }
                }
            }
            .pageMargins()
            .padding(.bottom, 28)
        }
        .keepsScrollPlace(app, key: placeKey)
    }
}

private struct CompanyQuestionRow: View {
    /// The last column, which the list's heading names.
    static let lastAskedWidth: CGFloat = 104
    /// The glyph at the row's start, which the heading's first label starts past.
    static let glyph: CGFloat = 16
    /// The hover's reach past the page's column on each side, so the glyphs start on the page's margin.
    static let inset: CGFloat = 9

    let app: AppModel
    let row: CatalogRepository.CompanyQuestion
    /// The section's rows on screen and its name: what a story opened here steps through.
    let shown: [String]
    let listTitle: String
    @State private var hovering = false

    var body: some View {
        Button(action: open) {
            HStack(spacing: 12) {
                QuestionGlyph(app: app, id: row.id, domain: row.domain)
                Text(row.title)
                    .font(.ui(13, .medium))
                    .foregroundStyle(Palette.label)
                    .lineLimit(1)
                    .frame(maxWidth: .infinity, alignment: .leading)
                    .help(row.title)
                if let state = app.roomState(of: row.id, domain: row.domain) {
                    RoomStateLabel(state: state).frame(width: Metrics.difficultyColumn, alignment: .leading)
                } else {
                    DifficultyPill(level: row.level).frame(width: Metrics.difficultyColumn, alignment: .leading)
                }
                Text(ExploreText.month(row.lastOn) ?? "")
                    .font(.ui(12.5))
                    .foregroundStyle(Palette.label2)
                    .lineLimit(1)
                    .frame(width: Self.lastAskedWidth, alignment: .leading)
            }
            .padding(.horizontal, Self.inset)
            .frame(minHeight: 39)
            .background(hovering ? Palette.raised : .clear)
            .contentShape(Rectangle())
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
        .contextMenu {
            if let entry = app.entry(row.id) {
                QuestionContextMenu(app: app, id: row.id, entry: entry, open: open, beforeSession: open)
            }
        }
    }

    private func open() { app.openCompanyQuestion(row.id, among: shown, title: listTitle) }
}

/// What a company's Questions tab says about the questions under it.
enum CompanyPageWords {
    /// The button on a company's page whose goal is at another role or level. It says where it goes: to that level on this page, or,
    /// when the page can't show it (`level` nil), to the goal's list.
    static func goalElsewhere(level: String?) -> String { level.map { "Open goal: \($0)" } ?? "Open goal" }

    static func goalElsewhereHelp(company: String, level: String?) -> String {
        level.map { "Your goal is for \($0) at \(company). This page shows a different level." } ?? "Your goal is for \(company) at another level. This opens its list."
    }

    /// The heading of the column after the title, in Explore's words for it.
    static func middleColumn(_ state: RoomState?) -> String {
        switch state {
        case .story: "Story"
        case .card: "Mark"
        case nil: "Difficulty"
        }
    }

    static func questionsCaption(company: String, level: String, atLevel: Bool) -> String {
        if level.isEmpty { return "These are all of \(company)'s questions, the likeliest to come up first." }
        return atLevel ? "The ones likeliest to come up at \(level) first." : "No report names \(level) at \(company) yet, so these are all its questions."
    }
}

// MARK: - Posts

private struct CompanyPostsTab: View {
    @Bindable var app: AppModel
    let name: String
    let posts: [Experience]
    let total: Int
    let showMore: () -> Void

    var body: some View {
        if posts.isEmpty {
            EmptyNote(systemImage: "text.bubble", title: "No posts about \(name) yet", message: "Yours could be the first.") {
                Button("Share your interview") { app.show(.share) }
                    .buttonStyle(.opengrind(.secondary))
            }
            .frame(maxWidth: .infinity)
            .padding(.top, 40)
        } else {
            VStack(alignment: .leading, spacing: 6) {
                // Laid out at once, 100 at a time: a post's height is its own, which a lazy list would have to guess.
                ColumnGrid(columns: .adaptive(minimum: Metrics.rowColumnMinimum), spacing: Metrics.rowColumnGap, rowSpacing: 6) {
                    ForEach(posts) { post in
                        FeedRow(app: app, experience: post, showsCompany: false) { app.open(.experience(post.id)) }
                            .padding(.horizontal, -FeedRow.inset)
                    }
                }
                if total > posts.count {
                    Button("Show more, \(posts.count.formatted()) of \(total.formatted()) so far", action: showMore)
                        .buttonStyle(.opengrind(.ghost, .small, flush: .leading))
                        .padding(.top, 4)
                }
            }
            .frame(maxWidth: .infinity, alignment: .leading)
        }
    }
}

/// The shell tour's way to show a tab or a level of the page on screen. Nothing else sets it.
@MainActor @Observable
final class CompanyTourRequest {
    static let shared = CompanyTourRequest()
    var revision = 0
    static var tab: CompanyScreen.Tab? { didSet { shared.revision += 1 } }
    static var band: String? { didSet { shared.revision += 1 } }
    /// A round's "See all questions", for this category.
    var seeAll: String?
}
