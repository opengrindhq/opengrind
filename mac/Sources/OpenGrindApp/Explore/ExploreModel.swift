import Foundation
import Observation
import OpenGrindCore
import OpenGrindSession
import SwiftUI

/// What narrows and orders Explore's list, and how far down it was. A place on the trail keeps this, so that a card opened from
/// outside, which puts Explore on the card's own track, doesn't lose the list you left.
struct ExploreChoices: Hashable {
    var category: String
    var track: String?
    var level: Int?
    var status: CatalogRepository.ExploreQuery.Status
    var company: CatalogRepository.CompanyRow?
    var search: String
    var withAIOnly = false
    var withLessonsOnly = false
    var column: ExploreModel.Column
    var reversed: Bool
    var columnChosen: Bool
    var scrolled: CGFloat

    /// The same rows in the same order, however far down.
    func isSameList(as other: ExploreChoices) -> Bool {
        var same = other
        same.scrolled = scrolled
        return same == self
    }
}

/// The subject each category with a column of subjects was last on: a preference of this Mac, kept across launches. Without
/// `defaults` (any launch on a data folder of its own, so every test and tour) it lasts only as long as the model.
struct ExploreSubjectMemory {
    var defaults: UserDefaults?
    private static let key = "explore.subjects"

    /// The Mac's own preferences for a launch on the standard data folder, and nothing for any other.
    static func forData(at root: URL) -> ExploreSubjectMemory {
        ExploreSubjectMemory(defaults: root.standardizedFileURL == OpenGrindPaths.standard.root.standardizedFileURL ? .standard : nil)
    }

    func load() -> [String: String] { defaults?.dictionary(forKey: Self.key) as? [String: String] ?? [:] }
    func save(_ subjects: [String: String]) { defaults?.set(subjects, forKey: Self.key) }
}

/// Part of a column of subjects: a name, when the column has groups, and its subjects.
struct ExploreSubjectGroup: Equatable, Identifiable {
    var name: String?
    var subjects: [CatalogRepository.Track]
    var id: String { name ?? "" }
}

/// Explore's state: which category, track and filters, the order, and the list of matching ids.
/// It lives as long as the app, so leaving Explore and coming back keeps the place, the filters
/// and the scroll. Rows aren't held here: the table asks for them near the screen.
@MainActor @Observable
final class ExploreModel {
    enum Column: Hashable {
        /// `mostAsked` is the default order. No column title shows it: the title row names it (`orderNote`).
        case title, level, lastAsked, mostAsked

        var sort: CatalogRepository.ExploreQuery.Sort {
            switch self {
            case .title: .title
            case .level: .difficulty
            case .lastAsked: .lastAsked
            case .mostAsked: .timesAsked
            }
        }
    }

    var category = "dsa" { didSet { if category != oldValue { categoryChanged(from: oldValue) } } }
    var track: String? {
        didSet {
            rememberSubject()
            if track != oldValue { reload(resetScroll: true) }
        }
    }
    /// 1 easy, 2 medium, 3 hard (hard takes in expert).
    var level: Int? { didSet { if level != oldValue { reload(resetScroll: true) } } }
    var status = CatalogRepository.ExploreQuery.Status.any { didSet { if status != oldValue { reload(resetScroll: true) } } }
    var company: CatalogRepository.CompanyRow? { didSet { if company?.id != oldValue?.id { reload(resetScroll: true) } } }
    /// Codebase only: just the questions that offer a With AI format. The category opens with it on, since those are what's new
    ///, and the Format filter turns it off.
    var withAIOnly = false { didSet { if withAIOnly != oldValue { reload(resetScroll: true) } } }
    /// The category has a Format filter: Codebase, whose questions may offer an AI format or not.
    var hasFormatFilter: Bool { category == Self.codebaseCategory }
    static let codebaseCategory = "debug-review"
    /// Only questions that open Learn and Interview. Offered where some of the category's questions do and some don't (DSA and
    /// System Design today); elsewhere it filters nothing, so the menu isn't shown and the choice is ignored.
    var withLessonsOnly = false { didSet { if withLessonsOnly != oldValue { reload(resetScroll: true) } } }
    /// The category mixes questions with Learn and Interview and questions without, so the Includes menu is shown.
    private(set) var offersLessonFilter = false
    /// Whether each category mixes them, read once per catalog: it doesn't change with the other filters, so the menu
    /// never comes and goes while you narrow the list.
    @ObservationIgnored private var lessonMix: (revision: Int, byCategory: [String: Bool]) = (-1, [:])
    var search = "" {
        didSet {
            guard search != oldValue else { return }
            // A new search starts at the best match, until a column is picked: one begun, or one cleared. A column picked before
            // the search began sorted the whole list, not this search.
            if Self.isBlank(search) || Self.isBlank(oldValue) { columnChosen = false }
            reload(resetScroll: true)
        }
    }
    /// The column the list is sorted by, and whether it is turned around.
    private(set) var column = Column.mostAsked
    private(set) var reversed = false
    /// A column title was clicked: it sorts even while searching.
    private(set) var columnChosen = false

    /// The categories that have questions (`AppModel.shownCategories`).
    private(set) var categories: [CatalogRepository.Category] = []
    /// The categories have been read at least once.
    private(set) var categoriesRead = false
    /// The catalog has no questions at all, so there is nothing to browse (not a filter that matches nothing).
    var hasNoQuestions: Bool { categoriesRead && categories.isEmpty }
    private(set) var tracks: [CatalogRepository.Track] = []
    /// The tracks that get a chip. A category's only track holds what All holds, so its chip would filter nothing.
    static func trackChips(_ tracks: [CatalogRepository.Track], chosen: String?) -> [CatalogRepository.Track] {
        tracks.count > 1 || tracks.contains { $0.id == chosen } ? tracks : []
    }
    /// All alone would be a chip that can never change anything. A category with a column of subjects has no chips.
    var showsTrackChips: Bool { !usesSubjectColumn && Self.showsTrackChips(tracks, chosen: track) }

    static func showsTrackChips(_ tracks: [CatalogRepository.Track], chosen: String?) -> Bool {
        chosen != nil || !trackChips(tracks, chosen: chosen).isEmpty
    }
    /// How many questions match.
    private(set) var count = 0
    /// The rooms some playable question on the list has. Random offers only these: a list of core questions has no interview.
    private(set) var listedModes: Set<SessionKind> = []
    /// The width the table lays its columns out in, so the header above it lines up.
    var tableWidth: CGFloat = 0
    /// How many cards you have marked. None is Review with nothing in it yet.
    private(set) var reviewCount = 0

    @ObservationIgnored let table = ExploreTableController()
    @ObservationIgnored weak var app: AppModel?
    @ObservationIgnored private var loadedRevision = -1
    /// Set while several filters change at once, so the list is read once at the end.
    @ObservationIgnored private var holdsReload = false
    /// The ids on the list now, once something has asked. A step through cards must not read them again.
    @ObservationIgnored private var listedCache: [String]?
    /// Review's order, fixed when it is opened: a card you mark stays where it is until you come back.
    @ObservationIgnored private var heldReview: (ids: [Int], catalog: Int)?
    @ObservationIgnored let subjectMemory: ExploreSubjectMemory
    /// The subject last chosen in each category with a column. Checked against the catalog when read, not when written.
    @ObservationIgnored private var rememberedSubjects: [String: String]

    /// The cards you have marked, on their own and in the order they come back.
    static let reviewTrack = "review"
    static let cardsCategory = "fundamentals"

    init(app: AppModel, subjectMemory: ExploreSubjectMemory = ExploreSubjectMemory()) {
        self.app = app
        self.subjectMemory = subjectMemory
        rememberedSubjects = subjectMemory.load()
        table.load = { [weak self] rids in self?.rows(rids) ?? [] }
        table.open = { [weak self] row in self?.open(row) }
        table.menuForRow = { [weak self] row in self?.menu(for: row) }
        // A table moved into a page that is coming up is laid out at no width for a moment: that
        // isn't its width, and would shuffle the rows above it while the page arrives.
        table.widthChanged = { [weak self] width in
            guard let self, width > 1, abs(self.tableWidth - width) > 0.5 else { return }
            self.tableWidth = width
        }
    }

    var query: CatalogRepository.ExploreQuery {
        var query = CatalogRepository.ExploreQuery()
        query.category = category
        query.track = isReview ? nil : track
        query.status = status
        query.company = company?.id
        query.search = search
        query.withAI = hasFormatFilter && withAIOnly
        if offersLessonFilter && withLessonsOnly { query.modes = [.learn, .interview] }
        if let level { query.difficulties = [level == 1 ? .easy : level == 2 ? .medium : .hard] }
        // Typing a search puts the best match first, unless a column was picked.
        query.sort = sortsByBestMatch ? .relevance : column.sort
        query.reversed = reversed
        return query
    }

    var categoryName: String { categories.first { $0.id == category }?.name ?? "" }

    /// Review is on: the marked cards, in their own order. A search looks only through them.
    var isReview: Bool { track == Self.reviewTrack }

    /// A column of subjects instead of chips and an All: these categories are read one subject at a time.
    var usesSubjectColumn: Bool { Self.usesSubjectColumn(category) }
    static func usesSubjectColumn(_ category: String) -> Bool { category == "system-design" || category == cardsCategory }
    /// Each subject's count under the search and the filters (a company, a difficulty, a status): what clicking it would list.
    /// Always counted the way the list is: the catalog's own number counts only a question's main topic, so Arrays said 650 over a
    /// list of 1,908 that also holds the questions with Arrays as a second topic.
    private(set) var filteredCounts: [String: Int] = [:]
    /// The whole category under the same search and filters, for the All chip: with Google chosen, how many of Google's questions there
    /// are.
    private(set) var allCount = 0
    /// The number shown beside a subject or on a chip: what clicking it would list.
    func shownCount(_ track: CatalogRepository.Track) -> Int { filteredCounts[track.id] ?? track.count }

    /// The tracks the column lists.
    var subjects: [CatalogRepository.Track] { tracks.filter { $0.count > 0 } }
    /// A catalog with no subjects in the category falls back to the whole of it, with no column.
    var showsSubjectColumn: Bool { usesSubjectColumn && !subjects.isEmpty }
    var subjectGroups: [ExploreSubjectGroup] { Self.subjectGroups(category: category, tracks: subjects) }
    /// Where a first visit starts: the column's top subject. Review is above it, but it is empty until you mark a card.
    var firstSubject: String? { subjectGroups.first?.subjects.first?.id }
    /// The row lit in the column. A search looks only through it; the column's numbers say where else it finds something.
    var selectedSubject: String? { track }
    /// A search that finds nothing in the subject lit but something in another, which the column's numbers show.
    var searchMatchesElsewhere: Bool {
        guard showsSubjectColumn, !Self.isBlank(search), count == 0 else { return false }
        return subjects.contains { $0.id != track && shownCount($0) > 0 }
    }
    /// Cards from more than one subject on the list, which no lit row in the column names: Review. Their rows say their subject.
    var mixesSubjects: Bool { kind == .cards && isReview }
    /// Review with no card marked yet, which is a different thing from a filter emptying it.
    var isReviewUnused: Bool { isReview && reviewCount == 0 }

    /// What the table is headed with beside the column.
    var heading: String {
        if isReview { return "Review" }
        return tracks.first { $0.id == track }?.name ?? categoryName
    }

    /// Fundamentals' subjects under the headings they are read by. The ids come from the taxonomy, and this is how the app shows them, so it
    /// is kept here. A subject not named here joins the last group, so a new one is never out of reach.
    private static let fundamentalsGroups: [(name: String, ids: [String])] = [
        ("CS BASICS", ["os", "networks", "databases", "oop", "concepts"]),
        ("LANGUAGES", ["python", "java", "javascript", "c-cpp", "go", "kotlin", "csharp"]),
        ("WEB AND PRACTICE", ["web", "engineering"]),
        ("DATA AND ML", ["ml-theory", "stats", "data-tools"]),
    ]

    static func subjectGroups(category: String, tracks: [CatalogRepository.Track]) -> [ExploreSubjectGroup] {
        guard category == cardsCategory else { return tracks.isEmpty ? [] : [ExploreSubjectGroup(name: nil, subjects: tracks)] }
        let named = Set(fundamentalsGroups.flatMap(\.ids))
        let others = tracks.filter { !named.contains($0.id) }
        let last = fundamentalsGroups.count - 1
        return fundamentalsGroups.enumerated().compactMap { index, group in
            let listed = group.ids.compactMap { id in tracks.first { $0.id == id } } + (index == last ? others : [])
            return listed.isEmpty ? nil : ExploreSubjectGroup(name: group.name, subjects: listed)
        }
    }

    /// A subject chosen in the column. A search carries on in it.
    func chooseSubject(_ id: String) {
        guard track != id else { return }
        track = id
    }

    private func rememberSubject() {
        guard usesSubjectColumn, let track, rememberedSubjects[category] != track else { return }
        rememberedSubjects[category] = track
        subjectMemory.save(rememberedSubjects)
    }

    private func isSubject(_ id: String?) -> Bool {
        id == Self.reviewTrack ? kind == .cards : subjects.contains { $0.id == id }
    }

    /// What the category's questions are answered with, which decides the columns and the filters.
    var kind: ExploreLayout.Kind { ExploreLayout.Kind(category: category) }

    /// Another category: its own tracks, and no filter left over that it has no use for (a
    /// difficulty on stories, a solved status on cards, a story status on code). A company suits every kind.
    private func categoryChanged(from old: String) {
        batch {
            track = nil
            withAIOnly = hasFormatFilter
            if ExploreLayout.Kind(category: old) != kind {
                level = nil
                status = .any
                // A name sorts anything; any other order is the old kind's own or a column the new kind may not have.
                if column != .title { column = Self.defaultColumn(kind); reversed = false; columnChosen = false }
            }
            table.kind = kind
            table.wide = ExploreLayout.Wide(category: category)
        }
    }

    var choices: ExploreChoices {
        ExploreChoices(category: category, track: track, level: level, status: status, company: company, search: search, withAIOnly: withAIOnly,
                       withLessonsOnly: withLessonsOnly, column: column,
                       reversed: reversed, columnChosen: columnChosen, scrolled: table.scrollTop)
    }

    /// Back to a list left earlier. The list already on screen keeps its scroll and isn't read again.
    func restore(_ saved: ExploreChoices) {
        guard !saved.isSameList(as: choices) else { return }
        batch {
            category = saved.category
            track = saved.track
            level = saved.level
            status = saved.status
            company = saved.company
            search = saved.search
            withAIOnly = saved.withAIOnly
            withLessonsOnly = saved.withLessonsOnly
            column = saved.column
            reversed = saved.reversed
            columnChosen = saved.columnChosen
        }
        table.scrollTop = saved.scrolled
    }

    /// Several changes, and the list read once after them.
    private func batch(_ changes: () -> Void) {
        let outer = holdsReload
        holdsReload = true
        changes()
        holdsReload = outer
        if !outer { reload(resetScroll: true) }
    }

    /// A category opened from outside Explore (a card on Home): with no search, company, level or status left from before. A category
    /// with chips shows all of it; one with a column shows the subject it was last on. Codebase opens on its With AI questions.
    func show(category id: String) {
        batch {
            clearFilters()
            category = id
            withAIOnly = hasFormatFilter
        }
    }

    /// A round, whole, from Home: its category, on the round's own subject where it has one, with nothing narrowing it, so the list is
    /// as long as Home said.
    func show(round: HomeFile.Round) {
        batch {
            clearFilters()
            category = round.category
            track = round.track
            withAIOnly = false
        }
    }

    /// The list is in best-match order: a search, and no column picked.
    var sortsByBestMatch: Bool { !Self.isBlank(search) && !columnChosen }

    static func isBlank(_ text: String) -> Bool { text.trimmingCharacters(in: .whitespaces).isEmpty }

    /// Click a column's title: sort by it, turn it around if it already is, and a third click goes back to the list's own order. While
    /// the best match leads, the first click picks the column, whichever it is.
    func sort(by column: Column) {
        guard !isReview else { return }
        if self.column == column, !sortsByBestMatch {
            if reversed { return useDefaultOrder() }
            reversed = true
        } else {
            self.column = column
            reversed = false
        }
        columnChosen = true
        reload(resetScroll: true)
    }

    /// What a column's title says it does under the pointer. The list's own order has no third state to go back to.
    func sortHelp(_ column: Column, name: String) -> String {
        column == Self.defaultColumn(kind)
            ? "Sort by \(name). The list starts this way. Click again to turn it around."
            : "Sort by \(name). Click again to turn it around, and a third time to put it back."
    }

    /// The list's own order: most asked first, or the best match during a search.
    func useDefaultOrder() {
        column = Self.defaultColumn(kind)
        reversed = false
        columnChosen = false
        reload(resetScroll: true)
    }

    /// The order a list of this kind is in until a title is clicked. Cards have no reports to rank by, so they go easiest first, and that
    /// is the Difficulty title's own order: its first click turns it around rather than choosing what is already there.
    static func defaultColumn(_ kind: ExploreLayout.Kind) -> Column { kind == .cards ? .level : .mostAsked }

    /// The list is sorted by a column whose title the table is too narrow to show, so no arrow can say what order it is in.
    var sortsByHiddenColumn: Bool {
        guard column == .lastAsked, !sortsByBestMatch, !isReview else { return false }
        return !ExploreGrid(width: tableWidth, kind: kind).cell.showsLastAsked
    }

    /// The order named beside the first column's title, when no arrow says it. Stories and cards have no reports yet, so most asked would say
    /// nothing true about them.
    var orderNote: String? {
        if sortsByBestMatch { return "best match first" }
        if sortsByHiddenColumn { return reversed ? "asked longest ago first" : "asked most recently first" }
        return column == .mostAsked && !reversed && kind == .questions ? "most asked first" : nil
    }

    /// The order a column shows when it is the sort, as an arrow; none while the best match leads.
    func arrow(for column: Column) -> String? {
        guard self.column == column, !sortsByBestMatch, !isReview else { return nil }
        let naturallyDown = column == .lastAsked
        return naturallyDown != reversed ? "↓" : "↑"
    }

    /// Reads the categories and ids again if the catalog or anyone's progress changed since.
    func refreshIfNeeded() {
        guard let app else { return }
        let revision = app.catalogRevision &* 1_000_003 &+ app.statusRevision
        guard revision != loadedRevision else { return }
        loadedRevision = revision
        categories = app.shownCategories
        categoriesRead = true
        if keepsToShownCategory() { reload(resetScroll: false) }
    }

    /// A category with no questions isn't shown: one that had none (or lost them) gives way to the
    /// first that has some. False when that change has read the list already.
    private func keepsToShownCategory() -> Bool {
        guard !categories.isEmpty, !categories.contains(where: { $0.id == category }), let first = categories.first else { return true }
        category = first.id
        return false
    }

    func reload(resetScroll: Bool) {
        guard !holdsReload, let app, let repo = app.repo else { return }
        if categories.isEmpty {
            categories = app.shownCategories
            guard keepsToShownCategory() else { return }
        }
        tracks = repo.tracks().filter { $0.categoryID == category }
        offersLessonFilter = mixesLessons(app, repo)
        filteredCounts = Dictionary(uniqueKeysWithValues: tracks.map { track in
            var each = query
            each.track = track.id
            each.sort = .title
            return (track.id, repo.exploreCount(each))
        })
        var whole = query
        whole.track = nil
        whole.sort = .title
        allCount = repo.exploreCount(whole)
        reviewCount = kind == .cards ? markedCards(app, repo).count : 0
        // A category with a column is always on one of its subjects, however it was reached. Setting the track reads the list again.
        if usesSubjectColumn, !isSubject(track) {
            let next = rememberedSubjects[category].flatMap { isSubject($0) ? $0 : nil } ?? firstSubject
            if next != track {
                track = next
                return
            }
        }
        let ids = isReview ? reviewIDs(app, repo, reread: resetScroll) : repo.exploreIDs(query)
        if !isReview { heldReview = nil }
        count = ids.count
        listedModes = repo.exploreModes(query)
        // Before the rows are drawn, so they are drawn once with the columns they need.
        table.mixesSubjects = mixesSubjects
        table.kind = kind
        table.wide = ExploreLayout.Wide(category: category)
        table.show(ids: ids, resetScroll: resetScroll)
        listedCache = nil
        settleOpenCard(app)
    }

    /// The rows changed under an open card: it closes if it has gone from the list, and otherwise steps through the new order. A mark can
    /// take a row off a list filtered by mark. Review holds its rows still while you mark, so its order doesn't change.
    private func settleOpenCard(_ app: AppModel) {
        guard app.section == .explore, app.path.isEmpty, app.openCardID != nil else { return }
        app.settleOpenCard(among: kind == .cards ? listedIDs() : [], title: categoryName)
    }

    /// Some of the category's questions open Learn and Interview and some don't. Two counts over the category alone, once per catalog.
    private func mixesLessons(_ app: AppModel, _ repo: CatalogRepository) -> Bool {
        if lessonMix.revision != app.catalogRevision { lessonMix = (app.catalogRevision, [:]) }
        if let known = lessonMix.byCategory[category] { return known }
        var whole = CatalogRepository.ExploreQuery()
        whole.category = category
        whole.sort = .title
        let total = repo.exploreCount(whole)
        whole.modes = [.learn, .interview]
        let taught = repo.exploreCount(whole)
        let mixes = taught > 0 && taught < total
        lessonMix.byCategory[category] = mixes
        return mixes
    }

    /// Every marked card this category has, whatever else narrows the list.
    private func markedCards(_ app: AppModel, _ repo: CatalogRepository) -> [Int] {
        var marked = CatalogRepository.ExploreQuery()
        marked.category = category
        marked.restrictTo = Set(app.rooms.marks.keys)
        return repo.exploreIDs(marked)
    }

    /// Review: what the filters let through, Didn't know first, then Partly, then the ones you knew, each group oldest first.
    private func reviewIDs(_ app: AppModel, _ repo: CatalogRepository, reread: Bool) -> [Int] {
        if !reread, let held = heldReview, held.catalog == app.catalogRevision { return held.ids }
        var marked = query
        marked.restrictTo = Set(app.rooms.marks.keys)
        let rids = repo.exploreIDs(marked)
        let ids = repo.questionIDs(rids: rids)
        guard ids.count == rids.count else { return rids }
        let ridOf = Dictionary(zip(ids, rids), uniquingKeysWith: { first, _ in first })
        let ordered = CardReview.shelves(marks: app.rooms.marks, among: Set(ids)).flatMap(\.ids).compactMap { ridOf[$0] }
        heldReview = (ordered, app.catalogRevision)
        return ordered
    }

    /// A card opened from outside Explore: Fundamentals on the card's own track, with nothing left from before.
    func showCard(_ id: String) {
        guard let app else { return }
        let main = app.entry(id)?.topics.first?.split(separator: "/").first.map(String.init)
        let known = app.repo?.tracks().contains { $0.categoryID == Self.cardsCategory && $0.id == main } == true
        batch {
            clearFilters()
            category = Self.cardsCategory
            track = known ? main : nil
        }
    }

    /// The set a card steps through here, for the set's card at its end: the subject lit in the column, and the next one down it that
    /// lists a card.
    func cardSet() -> CardSetNaming {
        guard kind == .cards else { return CardSetNaming() }
        if isReview { return CardSetNaming(name: heading) }
        let subjects = subjectGroups.flatMap(\.subjects)
        var next: CardNextSet?
        if let index = subjects.firstIndex(where: { $0.id == track }),
           let after = subjects[(index + 1)...].first(where: { shownCount($0) > 0 }) {
            next = CardNextSet(name: after.name) { [weak self] in self?.openSet(after.id) }
        }
        return CardSetNaming(name: heading, next: next)
    }

    /// Next set: that subject's list, with its first card you don't know yet open beside it.
    func openSet(_ id: String) {
        guard let app else { return }
        chooseSubject(id)
        let ids = listedIDs()
        guard let first = ids.first(where: { app.rooms.marks[$0]?.mark != .knew }) ?? ids.first else { return }
        app.showCard(first, among: ids, title: categoryName)
    }

    /// The card in the panel changed: its row is lit and kept in sight.
    func panelMoved(to id: String?) {
        table.setCurrent(id.flatMap { app?.repo?.rid(of: $0) })
    }

    private func rows(_ rids: [Int]) -> [CatalogRepository.ExploreRow] {
        rids.isEmpty ? [] : app?.repo?.exploreRows(rids: rids, for: query) ?? []
    }

    /// A question opens where it is answered: its page, or a story's. A card opens beside the list, and a story steps through the stories listed.
    func open(_ row: CatalogRepository.ExploreRow, toggles: Bool = true) {
        guard let app else { return }
        switch kind {
        case .cards, .stories: app.openRow(row.id, among: listedIDs(), title: categoryName, toggles: toggles)
        case .questions: app.openQuestion(row.id)
        }
    }

    /// The questions listed now, in the list's order.
    func listedIDs() -> [String] {
        if let listedCache { return listedCache }
        let listed = app?.repo?.questionIDs(rids: table.ids) ?? []
        listedCache = listed
        return listed
    }

    /// The questions listed now, as a random pick wants them: read in one go with each row's rooms,
    /// not one read per question.
    func listedEntries() -> [CatalogEntry] {
        guard let repo = app?.repo else { return [] }
        return repo.explore(query).map(CatalogEntry.init(row:))
    }

    /// Takes off what narrows the list. A subject in the column doesn't narrow anything: there is no whole list to go back to.
    func clearFilters() {
        batch {
            if !usesSubjectColumn { track = nil }
            level = nil
            status = .any
            company = nil
            search = ""
            withAIOnly = false
            withLessonsOnly = false
        }
    }
}
