import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// An open list, curated, yours or the goal's: its questions in sections, with a tab for each round when it has several, and beside them
/// the count done and a map of the list.
struct ListDetailView: View {
    @Bindable var app: AppModel
    let id: String
    @State private var coreOnly: Bool
    @State private var hideDone: Bool
    /// Only the questions that open Learn and Interview, on a list where some do and some don't.
    @State private var lessonsOnly: Bool
    @State private var difficulty: DifficultyFilter
    /// The tab chosen; nil, or one the list no longer has, is the first.
    @State private var round: String?
    @State private var choosesDifficulty = false
    @State private var confirmsDelete = false
    /// The line that was at the top when this page was left. Read once, as the page comes up, because the scroll view reports the page's own top first.
    @State private var placeLeft: String?
    @State private var place = ListPlace()
    /// The finder over the rows of a list of yours.
    @State private var isFinding = false
    @State private var finder = QuestionFinder()

    static let roundMemo = "listRound"

    init(app: AppModel, id: String) {
        self.app = app
        self.id = id
        // Coming back to the list finds its filters as they were left. A list's page is a place of its own, so a plain name is enough.
        let memo = { (name: String) in app.memo(name) }
        _coreOnly = State(initialValue: memo("coreOnly") == "1")
        _hideDone = State(initialValue: memo("hideDone") == "1")
        _lessonsOnly = State(initialValue: memo("lessonsOnly") == "1")
        _difficulty = State(initialValue: memo("difficulty").flatMap(DifficultyFilter.init(rawValue:)) ?? .all)
        _round = State(initialValue: memo(Self.roundMemo))
        _placeLeft = State(initialValue: memo("topLine"))
    }

    enum DifficultyFilter: String, CaseIterable, Hashable {
        case all, easy, medium, hard
        var title: String { self == .all ? "Any" : rawValue.capitalized }
        var difficulty: Difficulty? { Difficulty(rawValue: rawValue) }
    }

    // MARK: What the page draws

    /// What the body draws from, worked out once for each drawing.
    struct Shape {
        /// The rounds the whole list's questions fall in. More than one is a tab each.
        var rounds: [RoundTally]
        /// The tab on screen; nil when there are no tabs.
        var round: String?
        /// The tab's questions, in sections, whatever the filters hide.
        var tree: ListOutline.Node
        /// What the filters leave, top to bottom, and the questions among it.
        var lines: [ListOutline.Line]
        var shown: [String]
        /// Nothing in the whole list.
        var isEmpty: Bool
        var showsDifficulty: Bool
        /// Some of the questions open Learn and Interview and some don't, so the Learn & Interview chip is shown.
        var mixesLessons: Bool
        /// The chip is on and does something here. Off where the chip isn't shown, so a choice made on another tab can't empty this one.
        var lessons: Bool
        /// A question that shows a difficulty can name companies. A list of only stories and cards has no such column to keep.
        var showsCompanies: Bool { showsDifficulty }
        var hasTiers: Bool
        /// How many of the rows the filters leave could be the timed interview.
        var interviews: Int
        /// Each question's place on a list with no sections. Empty on a list with sections.
        var numbers: [String: Int]

        var sectionsShown: Set<String> {
            Set(lines.compactMap { if case .section(let node) = $0.content { node.id } else { nil } })
        }
    }

    func shape(of list: ListView) -> Shape {
        let all = app.placements(in: list)
        let rounds = RoundTally.of(all.map(\.item.id), roundOf: app.round(of:), isDone: app.isDone)
        let tab = rounds.count > 1 ? rounds.first { $0.round == round } ?? rounds[0] : nil
        // A question of a kind the rounds don't name yet stands under the first tab, so none is ever missing from the page.
        let placements = tab.map { tab in all.filter { (app.round(of: $0.item.id) ?? rounds[0].round) == tab.round } } ?? all
        let named = (tab ?? rounds.first).flatMap { HomeFile.shared.round($0.round) }
        let tree = ListOutline.tree(placements, under: named.map { [$0.name, HomeFile.shared.name(ofCategory: $0.category)] } ?? [])
        let showsDifficulty = Self.showsDifficulty(placements.map { app.workKind($0.item.id) })
        // Nothing where the control isn't on screen, so a Hard chosen on another tab can't empty this one.
        let wanted = showsDifficulty ? difficulty.difficulty : nil
        let taught = placements.lazy.filter { app.opensLessons($0.item.id) }.count
        let mixesLessons = taught > 0 && taught < placements.count
        let lessons = lessonsOnly && mixesLessons
        let hasTiers = placements.contains { $0.item.tier == .stretch }
        let lines = ListOutline.lines(tree) { isVisible($0, wanted: wanted, lessons: lessons, core: coreOnly && hasTiers) }
        let shown = lines.compactMap { if case .question(let placement, _, _) = $0.content { placement.item.id } else { nil } }
        return Shape(rounds: rounds, round: tab?.round, tree: tree, lines: lines, shown: shown, isEmpty: all.isEmpty, showsDifficulty: showsDifficulty,
                     mixesLessons: mixesLessons, lessons: lessons, hasTiers: hasTiers, interviews: app.assessmentPool(shown).count,
                     numbers: ListOutline.numbers(of: all))
    }

    private func isVisible(_ placement: ListPlacement, wanted: Difficulty?, lessons: Bool, core: Bool) -> Bool {
        if core, placement.item.resolvedTier != .core { return false }
        if hideDone, app.isDone(placement.item.id) { return false }
        if lessons, !app.opensLessons(placement.item.id) { return false }
        return Self.meets(wanted, kind: app.workKind(placement.item.id), difficulty: app.rowDifficulty(placement.item.id))
    }

    /// Only a list with a row that shows a difficulty offers to narrow by one. A story or a card has none.
    static func showsDifficulty(_ kinds: [WorkKind?]) -> Bool { kinds.contains(where: rowShowsDifficulty) }

    static func rowShowsDifficulty(_ kind: WorkKind?) -> Bool { kind != nil && kind != .behavioural && kind != .fundamentals }

    /// With a difficulty chosen, only rows that show it stay: a story or a card has none, and page after page of them would not be "Hard".
    static func meets(_ wanted: Difficulty?, kind: WorkKind?, difficulty: @autoclosure () -> Difficulty?) -> Bool {
        guard let wanted else { return true }
        return rowShowsDifficulty(kind) && difficulty() == wanted
    }

    // MARK: Page

    var body: some View {
        let list = app.list(id)
        let shape = list.map(shape(of:))
        VStack(alignment: .leading, spacing: 0) {
            if let list, let shape, shape.isEmpty, list.isMine {
                PageHeader(app: app) { ListHeaderActions(app: app, list: list, confirmsDelete: $confirmsDelete) }
                ScrollView {
                    EmptyOwnList(app: app, finder: finder, list: list, title: title(list)).pageMargins().padding(.top, 17).padding(.bottom, Metrics.pageMargin)
                }
                .scrollBounceBehavior(.basedOnSize)
                // The first question added makes this the usual page, with the finder still there.
                .onDisappear { if app.list(id)?.items.isEmpty == false { isFinding = true } }
            } else if let list, let shape {
                PageHeader(app: app) { ListHeaderActions(app: app, list: list, confirmsDelete: $confirmsDelete) }
                ScrollViewReader { proxy in
                    CardPanelSplit(app: app, changed: { cardMoved(to: $0, proxy: proxy) }) {
                        ListPageColumns(hasSide: !shape.isEmpty) {
                            questions(list, shape: shape, proxy: proxy)
                                .onAppear { returnToPlaceLeft(proxy) }
                        } side: { width in
                            ListSideColumn(app: app, list: list, tree: shape.tree, showsLevels: shape.showsDifficulty, reachable: shape.sectionsShown, place: place, width: width) { section in
                                place.go(to: section)
                                scroll(proxy, to: ListOutline.Line.sectionID(section))
                            }
                        }
                    }
                }
            } else if let goal = app.progress.goal, goal.list == id {
                PageHeader(app: app)
                GoalWithoutList(app: app, goal: goal)
                Spacer(minLength: 0)
            } else {
                PageHeader(app: app)
                EmptyNote(systemImage: "square.stack.3d.up", title: "This list is gone", message: "It may have been deleted, or OpenGrind no longer has it.")
                Spacer()
            }
        }
        .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
        .onChange(of: coreOnly) { app.setMemo("coreOnly", coreOnly ? "1" : nil) }
        .onChange(of: hideDone) { app.setMemo("hideDone", hideDone ? "1" : nil) }
        .onChange(of: lessonsOnly) { app.setMemo("lessonsOnly", lessonsOnly ? "1" : nil) }
        .onChange(of: difficulty) { app.setMemo("difficulty", difficulty.rawValue) }
        .onChange(of: round) { app.setMemo(Self.roundMemo, round) }
        .onChange(of: shape?.shown ?? [], initial: true) { _, shown in app.settleOpenCard(among: shown, title: list.map(title), places: shape?.numbers ?? [:]) }
        .deleteListDialog(app: app, listID: id, name: deleteName, isPresented: $confirmsDelete)
    }

    /// The page's name, which a card or a story opened from it says it is stepping through: the goal's own on the goal's list.
    private func title(_ list: ListView) -> String {
        if let goal = app.progress.goal, goal.list == list.id { return app.goalName(goal) }
        return app.shortName(of: list)
    }

    /// The name in the delete question. Only a list of your own can be deleted, so it comes from your lists and the body never
    /// reads the catalog for it.
    private var deleteName: String {
        confirmsDelete ? app.progress.myLists.first { $0.id == id }?.name ?? "this list" : ""
    }

    private func questions(_ list: ListView, shape: Shape, proxy: ScrollViewProxy) -> some View {
        ScrollView {
            LazyVStack(alignment: .leading, spacing: 0) {
                ListTop { top(list, shape: shape) }.id(Self.pageTop)
                if isFinding, list.isMine {
                    QuestionFinderView(app: app, finder: finder, listID: list.id, round: shape.round, add: { add($0, to: list) }, show: { show($0, in: list, proxy: proxy) },
                                       close: { isFinding = false })
                        .padding(.top, 16)
                }
                if shape.isEmpty {
                    noQuestions(list).padding(.top, 11)
                } else {
                    ForEach(shape.lines) { line($0, list: list, shape: shape) }
                    if shape.lines.isEmpty {
                        let isAllDone = hideDone && shape.tree.allItems.allSatisfy { app.isDone($0.item.id) }
                        HStack(spacing: 12) {
                            Text(isAllDone ? "All done here." : "No questions match these filters.").font(.ui(13)).foregroundStyle(Palette.label2)
                            HomeLink(isAllDone ? "Show done" : "Clear filters") {
                                hideDone = false
                                if !isAllDone { (coreOnly, lessonsOnly, difficulty) = (false, false, .all) }
                            }
                        }
                        .padding(.top, 20)
                    }
                    dropped(list, round: shape.round, first: shape.rounds.first?.round)
                }
            }
            .scrollTargetLayout()
            .modifier(ListColumnMargins())
            .padding(.bottom, Metrics.pageMargin)
        }
        .scrollBounceBehavior(.basedOnSize)
        .onScrollTargetVisibilityChange(idType: String.self, threshold: 0.01) { visible in
            place.saw(visible, of: shape.lines)
            let top = Self.topLine(visible: visible, lines: shape.lines.lazy.map(\.id))
            if let top, top != app.memo("topLine") { app.setMemo("topLine", top) }
        }
        .onScrollPhaseChange { _, phase in if phase == .interacting { place.scrolled() } }
    }

    /// Adds what the finder found. It is first in its tab (`ListMaking.adding(question:to:categoryOf:)`), right under the finder.
    private func add(_ question: String, to list: ListView) {
        app.addToMyList(list.id, question: question)
        uncover(question, in: list)
    }

    /// A question the finder says is in the list already: its row.
    private func show(_ question: String, in list: ListView, proxy: ScrollViewProxy) {
        uncover(question, in: list)
        guard let placement = app.placements(in: list).first(where: { $0.item.id == question }) else { return }
        scroll(proxy, to: ListOutline.Line.questionID(question, groups: placement.groups), anchor: .center)
    }

    /// The page goes to the question's tab, and a filter that would hide it goes off.
    private func uncover(_ question: String, in list: ListView) {
        if coreOnly, app.list(list.id)?.items.first(where: { $0.id == question })?.resolvedTier != .core { coreOnly = false }
        if hideDone, app.isDone(question) { hideDone = false }
        if lessonsOnly, !app.opensLessons(question) { lessonsOnly = false }
        if !Self.meets(difficulty.difficulty, kind: app.workKind(question), difficulty: app.rowDifficulty(question)) { difficulty = .all }
        guard let its = app.round(of: question) else { return }
        round = its
        let tabs = Set((app.list(list.id)?.items ?? []).compactMap { app.round(of: $0.id) }).count
        finder.stands(on: tabs > 1 ? its : nil)
    }

    // MARK: Scrolling

    /// What is above the rows, as a place to have been.
    static let pageTop = "list-page-top"

    /// The line at the top of what's in sight, in the page's order.
    static func topLine(visible: [String], lines: some Sequence<String>) -> String? {
        if visible.contains(pageTop) { return pageTop }
        let inSight = Set(visible)
        return lines.first(where: inSight.contains)
    }

    /// Twice, because a lazy stack only knows its real height near where it has been.
    private func scroll(_ proxy: ScrollViewProxy, to line: String, anchor: UnitPoint? = .top) {
        DispatchQueue.main.async {
            proxy.scrollTo(line, anchor: anchor)
            DispatchQueue.main.async { proxy.scrollTo(line, anchor: anchor) }
        }
    }

    /// Back finds the list where it was left: the same line at the very top. An open card has its own place to be, and `cardMoved` goes there.
    private func returnToPlaceLeft(_ proxy: ScrollViewProxy) {
        guard let kept = placeLeft, kept != Self.pageTop, app.openCardID == nil else { return }
        placeLeft = nil
        scroll(proxy, to: kept)
    }

    /// The card in the panel moved: its row stays in sight. A row just clicked is in sight already, so that doesn't scroll.
    private func cardMoved(to card: String?, proxy: ScrollViewProxy) {
        guard let card, let placement = app.list(id).flatMap({ app.placements(in: $0).first { $0.item.id == card } }) else { return }
        scroll(proxy, to: ListOutline.Line.questionID(card, groups: placement.groups), anchor: nil)
    }

    // MARK: Above the rows

    @ViewBuilder private func top(_ list: ListView, shape: Shape) -> some View {
        VStack(alignment: .leading, spacing: 0) {
            Text(title(list)).display(26, .bold).foregroundStyle(Palette.label).lineLimit(2).help(title(list))
                .accessibilityAddTraits(.isHeader)
            ListAbout(app: app, list: list, rounds: shape.rounds.compactMap { HomeFile.shared.round($0.round)?.name }).padding(.top, 6)
            if !shape.isEmpty {
                ListTotalsLine(app: app, list: list)
                if let chosen = shape.round {
                    RoundTabs(tabs: shape.rounds.map(Self.tab), selected: chosen) { round = $0 }.padding(.top, 16)
                }
                tools(list, shape: shape).padding(.top, shape.round == nil ? 20 : 13).padding(.bottom, 12)
                Hairline()
            }
        }
        .padding(.top, 16)
        .frame(maxWidth: .infinity, alignment: .leading)
    }

    static func tab(_ tally: RoundTally) -> RoundTab {
        RoundTab(id: tally.round, title: HomeFile.shared.round(tally.round)?.name ?? tally.round, detail: "\(tally.done.formatted()) of \(tally.total.formatted())")
    }

    /// The filters, and what can be done with the rows they leave. One row at every width, every control whole: a second row would push every
    /// question down when a card opens beside the list.
    private func tools(_ list: ListView, shape: Shape) -> some View {
        ListToolsRow { chips(shape) } actions: { words in
            if list.isMine {
                Button {
                    RowClick.onFirst {
                        if !isFinding { finder = QuestionFinder() }
                        isFinding.toggle()
                    }
                } label: {
                    switch words {
                    case .full: PlusLabel(title: "Add questions")
                    case .short: PlusLabel(title: "Add")
                    case .icons: ListHeaderIcon(systemImage: "plus")
                    }
                }
                .buttonStyle(.opengrind(isFinding ? .open : .secondary, .page))
                .disabled(app.progressIsReadOnly)
                .accessibilityLabel("Add questions")
            }
            assessmentButton(shape, words: words)
            Button {
                RowClick.onFirst {
                    guard let id = HomeFile.random(from: shape.shown, done: app.isDone, current: app.openCardID) else { return }
                    app.openListRow(id, listID: list.id, among: shape.shown, title: title(list), toggles: false, places: shape.numbers)
                }
            } label: {
                switch words {
                case .full: RandomLabel(title: "Random question")
                case .short: RandomLabel(title: "Random")
                case .icons: ListHeaderIcon(systemImage: "shuffle")
                }
            }
            .buttonStyle(.opengrind(.secondary, .page))
            .disabled(shape.shown.isEmpty)
            .help("One of the questions on show that you haven't done")
            .accessibilityLabel("Random question")
        }
    }

    @ViewBuilder private func chips(_ shape: Shape) -> some View {
        if shape.hasTiers { chip("Core only", isOn: coreOnly) { coreOnly.toggle() } }
        chip("Hide done", isOn: hideDone) { hideDone.toggle() }
        if shape.mixesLessons {
            chip(ExploreText.withLessons, isOn: lessonsOnly) { lessonsOnly.toggle() }
                .help("Only the questions that open Learn and Interview")
        }
        if shape.showsDifficulty {
            Button { choosesDifficulty.toggle() } label: {
                PillChip(name: difficulty == .all ? "Difficulty" : difficulty.title, isOn: difficulty != .all, height: 30, opensMenu: true)
            }
            .buttonStyle(.plain)
            .accessibilityLabel("Difficulty: \(difficulty.title)")
            .cardPopover(isPresented: $choosesDifficulty) {
                CardMenu(width: 160) {
                    ForEach(DifficultyFilter.allCases, id: \.self) { choice in
                        CardMenuItem(title: choice.title, isChosen: choice == difficulty) { choosesDifficulty = false; difficulty = choice }
                    }
                }
            }
        }
    }

    private func chip(_ title: String, isOn: Bool, toggle: @escaping () -> Void) -> some View {
        Button { RowClick.onFirst(toggle) } label: { PillChip(name: title, isOn: isOn, height: 30) }
            .buttonStyle(.plain)
            .accessibilityAddTraits(isOn ? [.isToggle, .isSelected] : .isToggle)
    }

    /// The timed interview from the rows on show; not there when none of them can be an interview.
    @ViewBuilder private func assessmentButton(_ shape: Shape, words: ListToolWords) -> some View {
        if shape.interviews > 0 {
            Button { RowClick.onFirst { app.startAssessment(from: shape.shown) } } label: {
                if words == .full {
                    HStack(spacing: 7) {
                        Image(systemName: "timer").font(.ui(12.5, .medium)).foregroundStyle(Palette.accentText)
                        Text("Assessment")
                    }
                } else {
                    ListHeaderIcon(systemImage: "timer")
                }
            }
            .buttonStyle(.opengrind(.secondary, .page))
            .disabled(!app.canStartSomethingNew)
            .help(app.canStartSomethingNew ? Self.assessmentHelp(interviews: shape.interviews) : "Finish the session that's open first.")
            .accessibilityLabel("Assessment")
        }
    }

    static func assessmentHelp(interviews count: Int) -> String {
        let which = count == 1 ? "the one unsolved question here that works" : "one of the \(count.formatted()) unsolved questions here that work"
        return "A timed interview on \(which) as an interview. Its name stays hidden until the report."
    }

    // MARK: Rows

    /// Each line is its own child of the page's lazy stack, so a list of a thousand makes only the rows on screen.
    @ViewBuilder private func line(_ line: ListOutline.Line, list: ListView, shape: Shape) -> some View {
        switch line.content {
        case .section(let node):
            SectionHeading(name: node.name, done: node.allItems.count { app.isDone($0.item.id) }, total: node.allItems.count)
        case .question(let placement, let section, let isFirst):
            ListItemRow(
                app: app, id: placement.item.id, tier: list.list.mixesTiers ? placement.item.resolvedTier : nil, listID: list.id,
                showsCompanies: shape.showsCompanies, topic: ListOutline.topic(of: placement, under: section), heading: section?.name, hasRule: !isFirst,
                shown: shape.shown, listTitle: title(list), places: shape.numbers, isMine: list.isMine,
                onRemove: list.isMine && !app.progressIsReadOnly ? { app.removeFromMyList(list.id, question: placement.item.id) } : nil)
            .padding(.horizontal, -ListItemRow.inset)
            .padding(.top, isFirst && section == nil ? 20 : 0)
        }
    }

    /// "Arrays  4 of 10 done", or the count alone while none is.
    private struct SectionHeading: View {
        let name: String
        let done: Int
        let total: Int

        var body: some View {
            HStack(alignment: .firstTextBaseline, spacing: 8) {
                Text(name).font(.ui(15, .semibold)).tracking(-0.24).foregroundStyle(Palette.label)
                Text(done > 0 ? "\(done.formatted()) of \(total.formatted()) done" : total.formatted())
                    .font(.ui(12.5)).monospacedDigit().foregroundStyle(Palette.label2)
            }
            .lineLimit(1)
            .padding(.top, 20)
            .padding(.bottom, 4)
            .accessibilityElement(children: .combine)
            .accessibilityAddTraits(.isHeader)
        }
    }

    // MARK: Nothing to show

    static let emptyCatalogListNote = "Pick another from Lists, or browse every question in Explore."

    @ViewBuilder private func noQuestions(_ list: ListView) -> some View {
        if list.list.kind == .company && list.members == nil {
            EmptyNote(systemImage: "hourglass", title: "Waiting for evidence",
                      message: "It fills in once people have shared interviews at \(list.list.rule.map { app.companyName($0.company) } ?? "this company").")
        } else {
            EmptyNote(systemImage: "square.stack.3d.up", title: "No questions in this list", message: Self.emptyCatalogListNote)
        }
    }

    /// Questions that left a company list, kept because you've done them.
    @ViewBuilder private func dropped(_ list: ListView, round: String?, first: String?) -> some View {
        let ids = (list.members?.dropped ?? []).filter { id in
            app.workKind(id) != nil && app.isDone(id) && (round == nil || (app.round(of: id) ?? first) == round)
        }
        if !ids.isEmpty {
            HStack(alignment: .firstTextBaseline, spacing: 8) {
                Text("Dropped").font(.ui(15, .semibold)).tracking(-0.24).foregroundStyle(Palette.label)
                Text("no longer in the list · kept because you've done them").font(.ui(12.5)).foregroundStyle(Palette.label2).lineLimit(1)
            }
            .padding(.top, 20)
            .padding(.bottom, 4)
            ForEach(ids, id: \.self) { id in
                ListItemRow(app: app, id: id, hasRule: id != ids.first).opacity(0.75).padding(.horizontal, -ListItemRow.inset)
            }
        }
    }
}

// MARK: - Layout

/// The list and, beside it while there is room, its side column, which stays as the list scrolls. An open card's panel takes the side
/// column's place when both don't fit.
private struct ListPageColumns<Main: View, Side: View>: View {
    let hasSide: Bool
    @ViewBuilder let main: Main
    @ViewBuilder let side: (CGFloat) -> Side
    @Environment(\.listPageWidth) private var page
    @State private var room: CGFloat = 0

    var body: some View {
        let layout = ListPageLayout(page: page > 0 ? page : 1204, room: room > 0 ? room : page > 0 ? page : 1204)
        HStack(alignment: .top, spacing: 0) {
            main.frame(maxWidth: .infinity, maxHeight: .infinity)
            if layout.side > 0 {
                // An empty list has nothing to count or map, and its page keeps the same column.
                Group { if hasSide { side(layout.side) } else { Color.clear.frame(width: layout.side + 2 * ListSideColumn.reach) } }
                    .padding(.trailing, Metrics.pageMargin - ListSideColumn.reach)
            }
        }
        .environment(\.listPageLayout, layout)
        .onGeometryChange(for: CGFloat.self) { $0.size.width } action: { room = $0 }
    }
}

/// The room beside the rows: the page's margin, and the gap before the side column, which the rows' hover and the scroll bar can use.
private struct ListColumnMargins: ViewModifier {
    @Environment(\.listPageLayout) private var layout

    func body(content: Content) -> some View {
        content
            .padding(.leading, Metrics.pageMargin)
            .padding(.trailing, layout.side > 0 ? layout.gap - ListSideColumn.reach : Metrics.pageMargin)
    }
}

/// What is above the rows, as tall as it is with no card open, so opening one moves no row under the pointer.
private struct ListTop<Content: View>: View {
    @Environment(\.widthBesidePanel) private var page
    @ViewBuilder let content: Content

    var body: some View {
        HeightAtWidth(width: page > 0 ? ListPageLayout(page: page, room: page).list : 0) { content }
    }
}

/// The count done as one line under the name, where the page is too narrow for the side column.
private struct ListTotalsLine: View {
    let app: AppModel
    let list: ListView
    @Environment(\.listPageLayout) private var layout

    var body: some View {
        if layout.showsTotals { ListDoneCount(app: app, list: list, isLine: true).padding(.top, 8) }
    }
}

/// How much the buttons over the rows say.
enum ListToolWords: CaseIterable {
    case full, short, icons
}

/// The chips and, at the end of the row, the buttons, saying as much as the width lets them.
private struct ListToolsRow<Chips: View, Actions: View>: View {
    @ViewBuilder let chips: Chips
    @ViewBuilder let actions: (ListToolWords) -> Actions
    @Environment(\.listPageLayout) private var layout

    var body: some View {
        ViewThatFits(in: .horizontal) {
            row(.full)
            row(.short)
            row(.icons)
            // A list of every kind of filter beside a card: the chips scroll, and no button is cut.
            HStack(spacing: 8) {
                ScrollView(.horizontal) { HStack(spacing: 8) { chips }.fixedSize() }.scrollIndicators(.never)
                HStack(spacing: 8) { actions(.icons) }.fixedSize()
            }
        }
        .frame(height: 32)
    }

    private func row(_ words: ListToolWords) -> some View {
        HStack(spacing: 8) {
            HStack(spacing: 8) { chips }.fixedSize()
            Spacer(minLength: 8)
            actions(words)
        }
    }
}
