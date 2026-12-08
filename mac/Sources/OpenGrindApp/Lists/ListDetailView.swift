import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession
import SwiftUI

/// A list: its progress, filters, and its tree (0, 1 or 2 levels). A company list shows its
/// members ranked, and the solved ones that dropped out.
struct ListDetailView: View {
    /// The line under a list's name. A curated list says what it is; a list of yours is what you named it. Text saved on older lists of yours stays saved and isn't shown.
    static func shownDescription(_ list: ListView) -> String? {
        list.isMine || list.list.description.isEmpty ? nil : list.list.description
    }

    @Bindable var app: AppModel
    let id: String
    @State private var coreOnly: Bool
    @State private var hideDone: Bool
    /// Only the questions that open Learn and Interview, on a list where some do and some don't.
    @State private var lessonsOnly: Bool
    @State private var difficulty: DifficultyFilter
    /// The sections the person folded or opened.
    @State private var folding: ListFolding
    /// The sections around the next question, fixed when the page appears and when a filter changes. Marking a question done
    /// must not fold the section under the pointer. A held section that has gone from the page holds nothing, so it is worked out again.
    @State private var heldNext: Set<String>?
    /// The sections a card in the panel has been in on this visit. They are open whatever was folded, and stepping into one stores no fold.
    @State private var openCardSections: Set<String> = []
    @State private var confirmsDelete = false
    /// The line that was at the top when this page was left. Read once, as the page comes up, because the scroll view reports the page's own top first.
    @State private var placeLeft: String?
    /// How many questions go on a line: one (note of 11 Nov).
    private let columns = 1
    /// Set when the Goal page is drawing this list. The goal's heading then takes the list's header's place, and the Goal
    /// page draws the top row.
    var asGoal: AsGoal?

    /// How the Goal page draws the goal's list. Equal whatever `choose` is, so a redraw of the Goal page with the same goal and tile doesn't
    /// redraw the rows.
    struct AsGoal: Equatable {
        var goal: LocalProgress.Goal
        /// The tile chosen: only that kind's rows are on the page. Nil is all of them.
        var only: WorkKind?
        /// What a card opened here says it is stepping through.
        var title: String
        /// Picks a tile.
        var choose: (WorkKind?) -> Void = { _ in }

        static func == (a: AsGoal, b: AsGoal) -> Bool { a.goal == b.goal && a.only == b.only && a.title == b.title }
    }

    init(app: AppModel, id: String, asGoal: AsGoal? = nil) {
        self.app = app
        self.id = id
        self.asGoal = asGoal
        // Coming back to the list finds its filters as they were left. A list's page, the Goal page too, is a place of its own, so a plain name is enough.
        let memo = { (name: String) in app.memo(name) }
        _coreOnly = State(initialValue: memo("coreOnly") == "1")
        _hideDone = State(initialValue: memo("hideDone") == "1")
        _lessonsOnly = State(initialValue: memo("lessonsOnly") == "1")
        _difficulty = State(initialValue: memo("difficulty").flatMap(DifficultyFilter.init(rawValue:)) ?? .all)
        _folding = State(initialValue: ListFolding(remembered: ListFoldMemory.list(id).load(), all: memo("foldAll").map { $0 == "open" }))
        _placeLeft = State(initialValue: memo("topLine"))
    }

    enum DifficultyFilter: String, CaseIterable, Hashable {
        case all, easy, medium, hard
        var title: String { self == .all ? "Any difficulty" : rawValue.capitalized }
        var difficulty: Difficulty? { Difficulty(rawValue: rawValue) }
    }

    /// What the body draws from, worked out once for each drawing.
    struct Shape {
        var placements: [ListPlacement]
        var tree: ListOutline.Node
        var next: ListPlacement?
        /// The rows the filters leave, in the order the page shows them (folds don't count).
        var shown: [String]
        var showsDifficulty: Bool
        /// What the Difficulty control narrows to. Nothing where the control isn't on screen, so a Hard chosen on another tile can't empty this one.
        var wanted: Difficulty?
        /// Some of the list's questions open Learn and Interview and some don't, so the Learn & Interview chip is shown.
        var mixesLessons: Bool
        /// The chip is on and does something here. Off where the chip isn't shown, so a choice made on another list can't empty this one.
        var lessons: Bool
        /// A question that shows a difficulty can name companies. A list of only stories and cards has no such column to keep.
        var showsCompanies: Bool { showsDifficulty }
        var hasTiers: Bool
        /// How many of the rows the filters leave could be the timed interview.
        var interviews: Int
        /// Each question's number on a list with no sections, and how many digits the largest has. Empty, and 0, on a list with sections.
        var numbers: [String: Int] = [:]
        var numberDigits = 0
        var isEmpty: Bool { placements.isEmpty }
    }

    func shape(of list: ListView) -> Shape {
        // Before the tree, so section counts, what is empty, Next and every filter all follow the tile.
        let all = app.placements(in: list)
        let placements = all.filter(isOfChosenKind)
        let tree = ListOutline.tree(placements, under: asGoal?.only?.title)
        let showsDifficulty = Self.showsDifficulty(placements.map { app.workKind($0.item.id) })
        let wanted = showsDifficulty ? difficulty.difficulty : nil
        let taught = placements.lazy.filter { app.opensLessons($0.item.id) }.count
        let mixesLessons = taught > 0 && taught < placements.count
        let lessons = lessonsOnly && mixesLessons
        let visible = Self.shownRows(tree) { isVisible($0, wanted: wanted, lessons: lessons) }
        let numbers = ListOutline.numbers(of: all)
        return Shape(placements: placements, tree: tree, next: visible.first { !app.isDone($0.item.id) }, shown: visible.map(\.item.id),
                     showsDifficulty: showsDifficulty, wanted: wanted, mixesLessons: mixesLessons, lessons: lessons,
                     hasTiers: placements.contains { $0.item.tier == .stretch }, interviews: app.assessmentPool(visible.map(\.item.id)).count,
                     numbers: numbers, numberDigits: numbers.values.max().map { String($0).count } ?? 0)
    }

    private func isOfChosenKind(_ placement: ListPlacement) -> Bool { asGoal?.only == nil || app.workKind(placement.item.id) == asGoal?.only }

    /// The rows the filters leave, in the order the page shows them: those outside any section, then section by section.
    static func shownRows(_ tree: ListOutline.Node, isVisible: (ListPlacement) -> Bool) -> [ListPlacement] {
        func ordered(_ node: ListOutline.Node) -> [ListPlacement] { node.items + node.children.flatMap(ordered) }
        return ordered(tree).filter(isVisible)
    }

    /// Only a list with a row that shows a difficulty offers to narrow by one. A story or a card has none.
    static func showsDifficulty(_ kinds: [WorkKind?]) -> Bool { kinds.contains(where: rowShowsDifficulty) }

    static func rowShowsDifficulty(_ kind: WorkKind?) -> Bool { kind != nil && kind != .behavioural && kind != .fundamentals }

    /// With a difficulty chosen, only rows that show it stay: a story or a card has none, and page after page of them would not be "Hard".
    static func meets(_ wanted: Difficulty?, kind: WorkKind?, difficulty: @autoclosure () -> Difficulty?) -> Bool {
        guard let wanted else { return true }
        return rowShowsDifficulty(kind) && difficulty() == wanted
    }

    var body: some View {
        let list = app.list(id)
        let shape = list.map(shape(of:))
        let lines = ListOutline.rows(shape.map(lines(of:)) ?? [], columns: columns)
        VStack(alignment: .leading, spacing: 0) {
            if let list, let shape {
                if asGoal == nil { PageHeader(app: app) { actions(list) } }
                ScrollViewReader { proxy in
                    CardPanelSplit(app: app, changed: { cardMoved(to: $0, proxy: proxy) }) {
                        ScrollView {
                            if shape.isEmpty {
                                VStack(alignment: .leading, spacing: 0) {
                                    top(list, shape: shape)
                                    margins(noQuestions(list))
                                        .padding(.top, 11)
                                        .padding(.bottom, 26)
                                }
                            } else {
                                // The bar of filters stays at the top while the questions scroll under it.
                                LazyVStack(alignment: .leading, spacing: 0, pinnedViews: [.sectionHeaders]) {
                                    KeepsHeightBesidePanel { top(list, shape: shape) }
                                        .id(Self.pageTop)
                                    Section {
                                        rows(list, shape: shape, lines: lines)
                                    } header: {
                                        bar(list, shape: shape)
                                    }
                                }
                                .scrollTargetLayout()
                            }
                        }
                        .onScrollTargetVisibilityChange(idType: String.self, threshold: 0.01) { visible in
                            let top = Self.topLine(visible: visible, lines: lines.lazy.map(\.id))
                            if let top, top != app.memo("topLine") { app.setMemo("topLine", top) }
                        }
                        .onAppear { returnToPlaceLeft(proxy, rows: lines) }
                    }
                }
            } else {
                PageHeader(app: app)
                EmptyNote(systemImage: "square.stack.3d.up", title: "This list is gone", message: "It may have been deleted, or OpenGrind no longer has it.")
                Spacer()
            }
        }
        .onAppear { forgetFoldsOfAListWithNoSections(); holdNext() }
        .onChange(of: coreOnly) { app.setMemo("coreOnly", coreOnly ? "1" : nil); holdNext() }
        .onChange(of: hideDone) { app.setMemo("hideDone", hideDone ? "1" : nil); holdNext() }
        .onChange(of: lessonsOnly) { app.setMemo("lessonsOnly", lessonsOnly ? "1" : nil); holdNext() }
        .onChange(of: difficulty) { app.setMemo("difficulty", difficulty.rawValue); holdNext() }
        .onChange(of: asGoal?.only) { holdNext() }
        .onChange(of: shape?.placements.count ?? 0) { were, are in if Self.holdsNextAgain(questionsWere: were, questionsAre: are) { holdNext() } }
        .onChange(of: shape.map(heldSectionWent) ?? false) { _, went in if went { holdNext() } }
        .onChange(of: shape?.shown ?? [], initial: true) { _, shown in app.settleOpenCard(among: shown, title: list.map(deckTitle), places: shape?.numbers ?? [:]) }
        .onChange(of: folding.remembered) { ListFoldMemory.list(id).save(folding.remembered) }
        .onChange(of: folding.all) { app.setMemo("foldAll", folding.all.map { $0 ? "open" : "closed" }) }
        .deleteListDialog(app: app, listID: id, name: deleteName, isPresented: $confirmsDelete)
    }

    /// What heads the page above the filter bar: the list's own header, or on the Goal page the goal's heading. Either is beside an open card, so
    /// the card's panel starts at the top row on both.
    @ViewBuilder private func top(_ list: ListView, shape: Shape) -> some View {
        if let asGoal {
            margins(GoalHeading(app: app, goal: asGoal.goal, chosen: asGoal.only, choose: asGoal.choose))
                .padding(.top, GoalHeading.top)
                .padding(.bottom, GoalHeading.bottom)
        } else {
            margins(header(list, shape: shape))
                .padding(.top, 6)
                .padding(.bottom, 4)
        }
    }

    /// The name a card or a story opened from this page says it is stepping through.
    private func deckTitle(_ list: ListView) -> String { asGoal?.title ?? app.shortName(of: list) }

    /// The page's side margins, the same on the Goal page as on the list's own page.
    private func margins(_ content: some View) -> some View { content.pageMargins() }

    /// The header above the rows, as a place to have been.
    static let pageTop = "list-page-top"

    /// The line at the top of what's in sight, in the page's order.
    static func topLine(visible: [String], lines: some Sequence<String>) -> String? {
        if visible.contains(pageTop) { return pageTop }
        let inSight = Set(visible)
        return lines.first(where: inSight.contains)
    }

    /// Back finds the list where it was left: the same line at the very top, under the bar that stays, as it was. Twice, because a lazy stack only knows its
    /// real height near where it has been. An open card has its own place to be, and `cardMoved` goes there.
    private func returnToPlaceLeft(_ proxy: ScrollViewProxy, rows: [ListOutline.Row]) {
        guard let kept = placeLeft, kept != Self.pageTop, app.openCardID == nil else { return }
        placeLeft = nil
        // The window may have changed since, and with it which row the line is on.
        let line = rows.first { $0.holds(kept) }?.id ?? kept
        DispatchQueue.main.async {
            proxy.scrollTo(line, anchor: .top)
            DispatchQueue.main.async { proxy.scrollTo(line, anchor: .top) }
        }
    }

    /// The card in the panel moved: its section opens, and its row stays in sight. A row just clicked is in sight already, so that doesn't scroll.
    /// Closing the panel folds nothing back: the list stays where it is.
    private func cardMoved(to card: String?, proxy: ScrollViewProxy) {
        guard let card else { return }
        let groups = app.list(id).flatMap { view in app.placements(in: view).first { $0.item.id == card }?.groups } ?? []
        let sections = ListOutline.path(of: groups)
        if !sections.isSubset(of: openCardSections) { openCardSections.formUnion(sections) }
        // Once a section that has just opened is laid out. The line first, which reaches a row the page hasn't made yet; then the row, which leaves room
        // for the bar that stays at the top.
        DispatchQueue.main.async {
            let line = ListOutline.Line.questionID(card, groups: groups)
            let rows = app.list(id).map { ListOutline.rows(lines(of: shape(of: $0)), columns: columns) } ?? []
            proxy.scrollTo(rows.first { $0.holds(line) }?.id ?? line)
            DispatchQueue.main.async { proxy.scrollTo(ListItemRow.anchor(card)) }
        }
    }

    /// More questions can mean a new next question to open around. Taking one out doesn't: the section under the pointer stays open.
    static func holdsNextAgain(questionsWere: Int, questionsAre: Int) -> Bool { questionsAre > questionsWere }

    /// With Hide done on, finishing a section's last question takes the section away. The next question is then somewhere else.
    static func holdIsStale(held: Set<String>, showing: some Sequence<String>) -> Bool { !held.isSubset(of: showing) }

    private func heldSectionWent(_ shape: Shape) -> Bool {
        Self.holdIsStale(held: heldNext ?? [], showing: visibleSections(shape.tree, wanted: shape.wanted, lessons: shape.lessons))
    }

    /// Over the whole list, not the Goal page's tile, or one tile would forget the folds of the others.
    private func forgetFoldsOfAListWithNoSections() {
        guard let list = app.list(id), ListOutline.forgetsFolds(folding, placements: app.placements(in: list)) else { return }
        folding = ListFolding(remembered: ListFolds(), all: nil)
        ListFoldMemory.list(id).forget()
        app.setMemo("foldAll", nil)
    }

    private func holdNext() {
        heldNext = app.list(id).map { list in
            let shape = shape(of: list)
            return ListOutline.path(of: shape.next?.groups ?? []).subtracting(shape.tree.skipped.map { [$0] } ?? [])
        } ?? []
    }

    /// The name in the delete question. Only a list of your own can be deleted, so it comes from your lists and the body never
    /// reads the catalog for it.
    private var deleteName: String {
        confirmsDelete ? app.progress.myLists.first { $0.id == id }?.name ?? "this list" : ""
    }

    private func isGoal(_ list: ListView) -> Bool { app.progress.goal?.list == list.id }

    // MARK: Header

    /// Beside Back: Pin, Make this my goal and a More menu with the rest (co4-list). Never the goal's list: that draws as the Goal page, which has its own.
    @ViewBuilder private func actions(_ list: ListView) -> some View {
        PinButton(isPinned: app.isPinned(list: list.id), name: app.shortName(of: list)) { app.togglePin(list.id) }
        if app.canBeGoal(list) {
            Button("Make this my goal") { app.listSheet = .setGoal(list: list.id) }
                .buttonStyle(.opengrind(.secondary, .small))
                .disabled(app.progressIsReadOnly)
        }
        ListMoreMenu(app: app, list: list, confirmsDelete: $confirmsDelete)
    }

    private func header(_ list: ListView, shape: Shape) -> some View {
        let tally = app.tally(of: list)
        let core = app.catalogProgress(of: list, tier: .core)
        let stretch = app.catalogProgress(of: list, tier: .stretch)
        return VStack(alignment: .leading, spacing: 0) {
            HStack(alignment: .top, spacing: 24) {
                VStack(alignment: .leading, spacing: 8) {
                    SectionLabel(app.listLabel(list))
                    Text(app.shortName(of: list)).display(26, .bold).foregroundStyle(Palette.label)
                        .layoutPriority(1)
                    if !shape.isEmpty, let description = Self.shownDescription(list) {
                        Text(description)
                            .font(.ui(13)).foregroundStyle(Palette.label2)
                            .frame(maxWidth: 760, alignment: .leading)
                    }
                }
                Spacer(minLength: 16)
                if !shape.isEmpty { progress(tally, core: core, stretch: stretch).fixedSize() }
            }
        }
        .padding(.bottom, 14)
    }

    private func progress(_ tally: WorkTally, core: (solved: Int, total: Int), stretch: (solved: Int, total: Int)) -> some View {
        VStack(alignment: .leading, spacing: 5) {
            ProgressSummary(done: tally.done, total: tally.total)
            if stretch.total > 0 {
                Text("Core \(core.solved)/\(core.total) · Stretch \(stretch.solved)/\(stretch.total)")
                    .font(.mono(11)).foregroundStyle(Palette.label3)
            }
        }
        .padding(.top, 4)
    }

    // MARK: Bar

    /// The bar under the header, which stays while the list scrolls: Next (the one primary button; not on the goal's list, where the
    /// app suggests no order), the filters, folding, and the assessment.
    private func bar(_ list: ListView, shape: Shape) -> some View {
        let interviews = shape.interviews
        let next = isGoal(list) ? nil : shape.next?.item.id
        // A Group, so that on the goal's list, where it holds nothing, it takes no place in the row and the filters start on the margin.
        let leading = Group {
            if !isGoal(list) {
                HStack(spacing: 10) {
                    ListNextButton(app: app, next: next, listID: list.id, shown: shape.shown, listTitle: app.shortName(of: list), places: shape.numbers)
                    Rectangle().fill(Palette.line2).frame(width: 1, height: 20).padding(.horizontal, 6)
                }
            }
        }
        let difficultyWord = { (choice: DifficultyFilter) in choice == .all ? "Any" : choice.title }
        let choices = { (look: BarStep.Difficulty) in
            HStack(spacing: 6) {
                if shape.hasTiers {
                    Button { RowClick.onFirst { coreOnly.toggle() } } label: { Chip(selected: coreOnly, height: Metrics.filterHeight) { Text("Core only") } }.buttonStyle(.plain)
                }
                Button { RowClick.onFirst { hideDone.toggle() } } label: { Chip(selected: hideDone, height: Metrics.filterHeight) { Text("Hide done") } }.buttonStyle(.plain)
                if shape.mixesLessons {
                    Button { RowClick.onFirst { lessonsOnly.toggle() } } label: {
                        Chip(selected: lessonsOnly, height: Metrics.filterHeight) { Text(ExploreText.withLessons) }
                    }
                    .buttonStyle(.plain)
                    .help("Only the questions that open Learn and Interview")
                }
                if shape.showsDifficulty {
                    if look == .track {
                        ChoiceTrack(options: DifficultyFilter.allCases, selection: $difficulty, title: difficultyWord, compact: true)
                            .fixedSize()
                            .padding(.leading, 4)
                    } else {
                        FilterMenu(title: "Difficulty", value: difficultyWord(difficulty), showsTitle: look == .titledMenu) {
                            ForEach(DifficultyFilter.allCases, id: \.self) { choice in
                                Button(difficultyWord(choice)) { difficulty = choice }
                            }
                        }
                    }
                }
            }
        }
        let row = { (step: BarStep) in
            HStack(spacing: 6) {
                leading
                choices(step.difficulty)
                Spacer(minLength: 12)
                HStack(spacing: 8) {
                    foldAllButton(shape: shape, lastInBar: interviews == 0, icon: step.foldIcon)
                    assessmentButton(shape, interviews: interviews, words: step.assessment)
                }
                .fixedSize()
            }
        }
        // One row at every width, every control whole: a second row would push every question down when a card opens beside the list.
        return VStack(alignment: .leading, spacing: 0) {
            margins(ViewThatFits(in: .horizontal) {
                ForEach(BarStep.all, id: \.self) { row($0) }
            })
            .padding(.top, 14)
            .padding(.bottom, 11)
            margins(Hairline())
        }
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(Palette.panel)
    }

    /// The filter bar's layouts, roomiest first. Each step down gives up the fewest words it can and never a control, and the last fits the narrowest
    /// column the panel leaves. The Difficulty track is the widest thing in the bar, so it goes first, while both of the words that say what a control is stay.
    /// Fold all has an icon that says as much as its words; a bare "Any" says nothing about difficulty, so that is the very last thing given up.
    struct BarStep: Hashable {
        enum Difficulty: Hashable { case track, titledMenu, bareMenu }
        var assessment: String?
        var difficulty: Difficulty
        var foldIcon = false

        static let all = [
            BarStep(assessment: "Assessment from this list", difficulty: .track),
            BarStep(assessment: "Assessment", difficulty: .track),
            BarStep(assessment: "Assessment", difficulty: .titledMenu),
            BarStep(assessment: nil, difficulty: .titledMenu),
            BarStep(assessment: nil, difficulty: .titledMenu, foldIcon: true),
            BarStep(assessment: nil, difficulty: .bareMenu, foldIcon: true),
        ]
    }

    /// The timed interview from the rows on show; not there when none of them can be an interview. With no words it is its icon alone.
    @ViewBuilder private func assessmentButton(_ shape: Shape, interviews: Int, words: String?) -> some View {
        if interviews > 0 {
            Button { RowClick.onFirst { app.startAssessment(from: shape.shown) } } label: {
                if let words { Label(words, systemImage: "timer") } else { Image(systemName: "timer") }
            }
            .buttonStyle(.opengrind(.secondary, .small))
            .disabled(!app.canStartSomethingNew)
            .help(app.canStartSomethingNew ? Self.assessmentHelp(interviews: interviews) : "Finish the session that's open first.")
            .accessibilityLabel("Assessment from this list")
        }
    }

    static func assessmentHelp(interviews count: Int) -> String {
        let which = count == 1 ? "the one unsolved question here that works" : "one of the \(count.formatted()) unsolved questions here that work"
        return "A timed interview on \(which) as an interview. Its name stays hidden until the report."
    }

    /// The sections the filters leave showing, at every depth.
    private func visibleSections(_ node: ListOutline.Node, wanted: Difficulty?, lessons: Bool) -> [String] {
        node.children.flatMap { child in
            child.allItems.contains { isVisible($0, wanted: wanted, lessons: lessons) } ? [child.id] + visibleSections(child, wanted: wanted, lessons: lessons) : []
        }
    }

    /// Folds or opens every section, for this visit. Sized for the longer word, so the bar doesn't move when it changes.
    /// Last in the bar, its words end on the rows' right edge.
    /// With `icon` it is a symbol alone, for the narrowest column.
    @ViewBuilder private func foldAllButton(shape: Shape, lastInBar: Bool, icon: Bool) -> some View {
        let ids = visibleSections(shape.tree, wanted: shape.wanted, lessons: shape.lessons)
        if !ids.isEmpty {
            let holding = heldOrLive(shape)
            let allOpen = folding.allOpen(ids, rule: { holding.contains($0) }, holdsCard: { openCardSections.contains($0) })
            Button {
                RowClick.onFirst {
                    if allOpen { openCardSections = [] }
                    folding.foldAll(open: !allOpen)
                }
            } label: {
                if icon {
                    Image(systemName: allOpen ? "rectangle.compress.vertical" : "rectangle.expand.vertical")
                } else {
                    ZStack(alignment: .trailing) {
                        Text("Expand all").hidden()
                        Text("Collapse all").hidden()
                        Text(allOpen ? "Collapse all" : "Expand all")
                    }
                }
            }
            .buttonStyle(.opengrind(.ghost, .small))
            .fixedSize()
            .padding(.trailing, lastInBar ? -9 : 0)     // the style's own padding
            .help(allOpen ? "Collapse all" : "Expand all")
            .accessibilityLabel(allOpen ? "Collapse all" : "Expand all")
        }
    }

    private func heldOrLive(_ shape: Shape) -> Set<String> { heldNext ?? ListOutline.path(of: shape.next?.groups ?? []) }

    // MARK: Tree

    private func isWaitingForEvidence(_ list: ListView) -> Bool { list.list.kind == .company && list.members == nil }

    /// What a list with nothing to show says.
    @ViewBuilder private func noQuestions(_ list: ListView) -> some View {
        if isWaitingForEvidence(list) {
            EmptyNote(systemImage: "hourglass", title: "Waiting for evidence",
                      message: "It fills in once people have shared interviews at \(list.list.rule.map { app.companyName($0.company) } ?? "this company").")
        } else if list.isMine {
            EmptyNote(systemImage: "text.badge.plus", title: "No questions yet",
                      message: "Open any question and use Add to list on its page to put it here, or bring in another list.") {
                HStack(spacing: 8) {
                    Button("Explore questions") { app.show(.explore) }.buttonStyle(.opengrind(.secondary, .small))
                    Button("Add more lists") { app.listSheet = .addTo(list.id) }
                        .buttonStyle(.opengrind(.secondary, .small))
                        .disabled(app.progressIsReadOnly)
                }
            }
        } else {
            EmptyNote(systemImage: "square.stack.3d.up", title: "No questions in this list", message: Self.emptyCatalogListNote)
        }
    }

    /// What the page draws, in its order, with the folds and filters as they are.
    private func lines(of shape: Shape) -> [ListOutline.Line] {
        let holding = heldOrLive(shape)
        return ListOutline.lines(shape.tree, isVisible: { isVisible($0, wanted: shape.wanted, lessons: shape.lessons) }, isOpen: { node in
            folding.isOpen(node.id, rule: holding.contains(node.id), holdsCard: openCardSections.contains(node.id))
        })
    }

    /// The list's lines, each its own child of the page's lazy stack, so a section of hundreds makes only the rows on screen.
    @ViewBuilder private func rows(_ list: ListView, shape: Shape, lines: [ListOutline.Row]) -> some View {
        Color.clear.frame(height: 11)
        if isWaitingForEvidence(list) {
            margins(noQuestions(list))
        } else {
            let showTiers = list.list.mixesTiers
            let upNext = isGoal(list) ? nil : shape.next?.item.id
            let holding = heldOrLive(shape)
            ForEach(lines) { line in
                margins(self.line(line, list: list, showTiers: showTiers, upNext: upNext, holding: holding, shape: shape))
            }
            if !shape.tree.allItems.contains(where: { isVisible($0, wanted: shape.wanted, lessons: shape.lessons) }) {
                margins(Text(hideDone && shape.tree.allItems.allSatisfy({ app.isDone($0.item.id) }) ? "All done here." : "No questions match these filters.")
                    .font(.ui(13)).foregroundStyle(Palette.label2)
                    .padding(12))
            }
            margins(dropped(list))
        }
        Color.clear.frame(height: 26)
    }

    static let emptyCatalogListNote = "Pick another from Lists, or browse every question in Explore."

    private func isVisible(_ placement: ListPlacement, wanted: Difficulty?, lessons: Bool) -> Bool {
        if coreOnly, placement.item.resolvedTier != .core { return false }
        if hideDone, app.isDone(placement.item.id) { return false }
        if lessons, !app.opensLessons(placement.item.id) { return false }
        return Self.meets(wanted, kind: app.workKind(placement.item.id), difficulty: app.rowDifficulty(placement.item.id))
    }

    /// Every section at every depth follows one rule: it starts closed unless it holds the next question, and a click is remembered.
    @ViewBuilder private func line(_ line: ListOutline.Row, list: ListView, showTiers: Bool, upNext: String?, holding: Set<String>, shape: Shape) -> some View {
        switch line.lines[0].content {
        case .section(let node, let open):
            let top = node.depth == 1
            ListSectionRow(name: node.name, solved: node.allItems.filter { app.isDone($0.item.id) }.count, total: node.allItems.count, open: open, top: top) {
                withAnimation(.easeOut(duration: 0.15)) {
                    openCardSections.remove(node.id)
                    folding.set(node.id, open: !open, rule: holding.contains(node.id))
                }
            }
            .padding(.leading, top ? 0 : 18)
            .padding(.bottom, 2)
        case .question(_, let section?, _):
            // Each row draws its piece of the rule beside the section's questions, and the pieces join.
            questions(line, list: list, showTiers: showTiers, upNext: upNext, shape: shape)
                .padding(.leading, 10)
                .overlay(alignment: .leading) { Rectangle().fill(Palette.line2).frame(width: 1) }
                .padding(.leading, section.depth == 1 ? 24 : 42)
                .padding(.bottom, line.endsRun ? 8 : 0)
        case .question(_, nil, _):
            questions(line, list: list, showTiers: showTiers, upNext: upNext, shape: shape)
                .padding(.bottom, 2)
        }
    }

    /// A row's questions, in their places. A row with fewer than the page has columns for keeps them in line with the rows above.
    private func questions(_ line: ListOutline.Row, list: ListView, showTiers: Bool, upNext: String?, shape: Shape) -> some View {
        EqualColumns(count: columns, spacing: TableColumns.columnGap) {
            ForEach(line.lines) { question in
                if case .question(let placement, _, _) = question.content {
                    row(placement, list: list, showTiers: showTiers, upNext: upNext, shape: shape)
                }
            }
        }
    }

    private func row(_ placement: ListPlacement, list: ListView, showTiers: Bool, upNext: String?, shape: Shape) -> some View {
        ListItemRow(
            app: app, id: placement.item.id, tier: showTiers ? placement.item.resolvedTier : nil, isUpNext: placement.item.id == upNext, listID: list.id,
            showsCompanies: shape.showsCompanies, headings: placement.groups, shown: shape.shown, listTitle: deckTitle(list),
            places: shape.numbers, numberDigits: shape.numberDigits,
            onRemove: list.isMine && !app.progressIsReadOnly ? { app.removeFromMyList(list.id, question: placement.item.id) } : nil)
    }

    /// Questions that left a company list, kept because you've done them.
    @ViewBuilder private func dropped(_ list: ListView) -> some View {
        let ids = (list.members?.dropped ?? []).filter { id in
            app.workKind(id) != nil && app.isDone(id) && (asGoal?.only == nil || app.workKind(id) == asGoal?.only)
        }
        if !ids.isEmpty {
            VStack(alignment: .leading, spacing: 4) {
                HStack(spacing: 8) {
                    SectionLabel("Dropped")
                    Text("no longer in the list · kept because you've done them").font(.ui(11.5)).foregroundStyle(Palette.label3).lineLimit(1)
                }
                .padding(.horizontal, 12)
                .padding(.top, 18)
                // A plain stack: these rows are inside the page's lazy stack, where a lazy grid can draw nothing.
                ForEach(ids, id: \.self) { id in
                    ListItemRow(app: app, id: id, tier: nil, onRemove: nil)
                        .opacity(0.75)
                        .frame(maxWidth: .infinity)
                }
            }
        }
    }
}

/// The list's one primary button. On its own so that a step in the panel redraws this and not the page: it reads which card is open.
struct ListNextButton: View {
    let app: AppModel
    let next: String?
    let listID: String
    let shown: [String]
    let listTitle: String
    /// The rows' numbers on a list with no sections, which a card or story opened here counts by.
    var places: [String: Int] = [:]

    static func isEnabled(next: String?, open: String?) -> Bool { next != nil && next != open }

    static func help(next: String?, open: String?) -> String {
        if next == nil { return "Nothing left to do here" }
        return next == open ? "It's open beside the list" : "Open the first question you haven't done"
    }

    var body: some View {
        let open = app.openCardID
        Button {
            RowClick.onFirst {
                if let next { app.openListRow(next, listID: listID, among: shown, title: listTitle, toggles: false, places: places) }
            }
        } label: {
            HStack(spacing: 9) {
                Text("Next")
                Image(systemName: "arrow.right").font(.ui(11, .bold))
            }
        }
        .buttonStyle(.opengrind(.primary, .medium))
        .disabled(!Self.isEnabled(next: next, open: open))
        .help(Self.help(next: next, open: open))
    }
}

/// A question in a list: your status, title, tier, difficulty and who asks it.
struct ListItemRow: View {
    @Bindable var app: AppModel
    let id: String
    var tier: CatalogLists.Tier?
    /// The question Next opens.
    var isUpNext = false
    /// The list the row is on, which a finished practice steps on through.
    var listID: String?
    /// Whether the list has the column of companies at all. Decided for the list, so a row with no company to name still lines up with those that have one.
    var showsCompanies = true
    /// The section headings the row sits under. A row with no companies names its topic, except where a heading already says it.
    var headings: [String] = []
    static func showsTopic(_ topic: String, under headings: [String]) -> Bool {
        !headings.contains { $0.caseInsensitiveCompare(topic) == .orderedSame }
    }
    /// The rows on screen in their order, and the list's name: what a card or a story opened here steps through.
    var shown: [String] = []
    var listTitle: String?
    /// Each question's place on a list with no sections, and the digits of the largest place, which every row makes room for so
    /// the titles line up. A card or story opened here counts by them too.
    var places: [String: Int] = [:]
    var numberDigits = 0
    private var number: Int? { places[id] }
    var onRemove: (() -> Void)?
    @Environment(\.widthBesidePanel) private var pageBesidePanel
    @Environment(\.listPageWidth) private var pageWidth
    @State private var hovering = false

    /// The width a row lays out in: the page's, inside its margins.
    private var rowWidth: CGFloat { TableColumns.cell(rowWidth: max(0, pageWidth - 2 * Metrics.pageMargin)) }
    private var companiesWidth: CGFloat { TableColumns.listCompanies(rowWidth: rowWidth) }

    private static let namesFont = NSFont.systemFont(ofSize: 11.5)
    private static func width(of text: String) -> CGFloat {
        ceil((text as NSString).size(withAttributes: [.font: namesFont]).width)
    }

    /// As many whole names as `room` holds, written as Explore writes them: none is cut in the middle.
    static func companies(_ names: String, room: CGFloat) -> String {
        ExploreLayout.wholeNames(names, room: room) { width(of: $0) }
    }

    /// One digit of a row's number. The font is monospaced, so every digit is this wide.
    private static let digitWidth = ("0" as NSString).size(withAttributes: [.font: NSFont.monospacedSystemFont(ofSize: 11.5, weight: .regular)]).width

    /// Where the page scrolls to for this row: the row and room above it for the bar that stays at the top.
    static func anchor(_ id: String) -> String { "row-" + id }

    /// `toggles`: a click on the open card's row closes it. A menu's Open only ever opens.
    private func open(toggles: Bool = true) {
        if let listID { app.openListRow(id, listID: listID, among: shown, title: listTitle, toggles: toggles, places: places) } else { app.openQuestion(id) }
    }

    var body: some View {
        if let entry = app.entry(id) {
            let state = app.roomState(of: id, domain: entry.domain)
            Button { RowClick.onFirst { open() } } label: {
                HStack(spacing: 10) {
                    if let number {
                        // A place, not an amount: no thousands separator, so every digit is one digit wide.
                        let digits = String(number)
                        Text(verbatim: digits)
                            .font(.mono(11.5)).foregroundStyle(Palette.label3)
                            .fixedSize()
                            .frame(width: ceil(Self.digitWidth * CGFloat(max(numberDigits, digits.count))), alignment: .trailing)
                    }
                    QuestionGlyph(app: app, id: id, domain: entry.domain, reported: !entry.isPlayable)
                    HStack(spacing: 10) {
                        Text(entry.title).font(.ui(13, .medium)).foregroundStyle(Palette.label).lineLimit(1).layoutPriority(1).help(entry.title)
                        // Core is what most questions are; only a Stretch one is marked.
                        if tier == .stretch { TierTag(tier: .stretch) }
                        if entry.offersAI { WithAIMark(compact: true) }
                        if !entry.isPlayable { QuestionStatusTag(status: entry.status) }
                        if isUpNext { Tag("Up next", tone: .accent) }
                        Spacer(minLength: 0)
                    }
                    .frame(maxWidth: .infinity)
                    if showsCompanies {
                        shortColumn(state: state, entry: entry, alignment: .leading)
                        let names = app.topCompanies(id) ?? ""
                        wideColumn(Self.companies(names, room: companiesWidth), help: names)
                    } else {
                        // As Explore's table of the same questions: what it is about, and last where you stand, on the page's right edge under the sections' bars.
                        let topic = entry.topics.first.map(app.topicName) ?? ""
                        if Self.showsTopic(topic, under: headings) {
                            wideColumn(topic, help: topic)
                        }
                        shortColumn(state: state, entry: entry, alignment: .trailing)
                    }
                }
                .frame(maxWidth: .infinity, alignment: .leading)
                .padding(.horizontal, 10)
                .padding(.vertical, 8)
                .background { CardRowLight(app: app, id: id, isUpNext: isUpNext, hover: hovering ? Palette.fill : nil, cornerRadius: 7) }
                .contentShape(Rectangle())
            }
            .buttonStyle(.plain)
            .onHover { hovering = $0 }
            .background(Color.clear.padding(.top, -64).id(Self.anchor(id)))
            .contextMenu {
                QuestionContextMenu(app: app, id: id, entry: entry, open: { open(toggles: false) }, beforeSession: { open(toggles: false) }, onRemove: onRemove)
            }
        }
    }

    /// A column, as on Explore and a company's page, so the eye runs down it.
    private func shortColumn(state: RoomState?, entry: CatalogEntry, alignment: Alignment) -> some View {
        Group {
            if let state { RoomStateLabel(state: state) } else { DifficultyPill(difficulty: entry.difficulty) }
        }
        .frame(width: Metrics.difficultyColumn, alignment: alignment)
    }

    /// Beside a card's panel the title needs the room more than this column does. Closed to nothing, not taken away: a row made again
    /// is measured again, and the lazy stack's height, and every row under the pointer, would move as the panel opens.
    private func wideColumn(_ text: String, help: String) -> some View {
        Text(text)
            .font(.ui(11.5)).foregroundStyle(Palette.label3).lineLimit(1)
            .frame(width: pageBesidePanel == 0 ? companiesWidth : 0, alignment: .leading)
            .help(help)
            .opacity(pageBesidePanel == 0 ? 1 : 0)
            .padding(.leading, pageBesidePanel == 0 ? 0 : -10)     // the row's own spacing
    }
}
