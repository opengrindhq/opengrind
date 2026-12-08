import AppKit
import Foundation
import Observation
import OpenGrindCore
import OpenGrindDossier
import OpenGrindSession

/// One row of the search box.
struct SearchHit: Identifiable, Equatable {
    enum Kind: Equatable {
        case company, list, question, story, more

        var systemImage: String {
            switch self {
            case .more: "ellipsis"
            case .company: "building.2"
            case .list: "square.stack.3d.up"
            case .question: "doc.text"
            case .story: "text.bubble"
            }
        }
    }

    enum Target: Hashable {
        case question(String), list(String), company(String)
        /// The rest of a group, by the group's title: a row of the box that opens no page.
        case more(String)
    }

    var id: String
    var kind: Kind
    var target: Target
    var title: String
    /// A name the question is known by, shown when that is what matched.
    var knownAs: String?
    /// Right of the row: its category, or how many questions.
    var detail: String?
    var difficulty: Difficulty?
    var canPractice = false
}

struct SearchGroup: Identifiable, Equatable {
    var title: String
    var hits: [SearchHit]
    var id: String { title }
}

/// The places opened last, newest first, kept between launches. Only pages you can open again by name are kept.
struct RecentPlaces: Equatable {
    static let defaultsKey = "search.recentPlaces"
    static let limit = 8

    private(set) var targets: [SearchHit.Target] = []

    init(targets: [SearchHit.Target] = []) { self.targets = targets }

    init(stored: [String]) {
        targets = stored.compactMap { line in
            let parts = line.split(separator: ":", maxSplits: 1).map(String.init)
            guard parts.count == 2 else { return nil }
            switch parts[0] {
            case "q": return .question(parts[1])
            case "l": return .list(parts[1])
            case "c": return .company(parts[1])
            default: return nil
            }
        }
    }

    var stored: [String] {
        targets.compactMap {
            switch $0 {
            case .question(let id): "q:\(id)"
            case .list(let id): "l:\(id)"
            case .company(let id): "c:\(id)"
            case .more: nil
            }
        }
    }

    mutating func note(_ target: SearchHit.Target) {
        targets.removeAll { $0 == target }
        targets.insert(target, at: 0)
        if targets.count > Self.limit { targets.removeLast(targets.count - Self.limit) }
    }
}

extension AppModel.Route {
    /// The place a page is, for the search box's recent places.
    var searchTarget: SearchHit.Target? {
        switch self {
        case .question(let id), .systemDesignQuestion(let id), .story(let id): .question(id)
        case .list(let id): .list(id)
        case .company(let id): .company(id)
        case .experience: nil
        }
    }
}

/// What a key does while the search box is open.
enum SearchKey: Equatable {
    case up, down, open, practice, close
    /// A command of the app's own (⌘N, ⌘[): the box closes and the command goes on.
    case leave
    /// The field's, or the box's own toggle: nothing to do here.
    case none

    /// Key codes: 126 up, 125 down, 36 return, 76 keypad enter, 53 escape.
    static func of(keyCode: UInt16, command: Bool, characters: String?) -> SearchKey {
        switch keyCode {
        case 126: return .up
        case 125: return .down
        case 36, 76: return command ? .practice : .open
        case 53: return .close
        case 123, 124, 51, 117: return .none     // ⌘← ⌘→ ⌘⌫ ⌘⌦ move or clear within the line: the field's
        default:
            guard command else { return .none }
            // ⌘K is the box's own; the others are the field's editing keys.
            return ["a", "c", "v", "x", "z", "k"].contains(characters?.lowercased()) ? .none : .leave
        }
    }
}

/// The search box's text and results. Every keystroke asks the catalog off the main thread, the newest question wins, and the rows
/// on screen stay until its answer is in, so typing is never held up and the list doesn't flicker.
@MainActor @Observable
final class SearchBoxModel {
    static let companies = 3
    static let lists = 3
    static let questions = 6
    static let stories = 3
    /// A group opened with See all has no limit of its own: more than the catalog holds, and the rows are built as they scroll in.
    static let expandedLimit = 1 << 24

    var text = "" {
        didSet {
            guard text != oldValue else { return }
            expanded = []
            search()
        }
    }
    private(set) var groups: [SearchGroup] = []
    private(set) var selectedID: String?
    /// Rises when the selected row should be brought into sight: keys and new results do, the pointer doesn't.
    private(set) var reveals = 0
    /// The groups opened with See all, until the words change.
    private(set) var expanded: Set<String> = []
    /// Nothing matched the words on screen.
    private(set) var isEmptyResult = false

    @ObservationIgnored private weak var app: AppModel?
    @ObservationIgnored private let categoryNames: [String: String]
    @ObservationIgnored private var stories: [(story: Story, question: String)] = []
    @ObservationIgnored private var asked = 0
    @ObservationIgnored private var pointerSeen: CGPoint?
    /// The group just opened, and how many of its rows were showing: the selection goes to the first new one.
    @ObservationIgnored private var justExpanded: (group: String, shown: Int)?

    init(app: AppModel) {
        self.app = app
        categoryNames = Dictionary(app.shownCategories.map { ($0.id, $0.name) }, uniquingKeysWith: { first, _ in first })
        stories = app.rooms?.storiesInUse() ?? []
        showRecent()
        holdKeysUntilFieldIsLive()
    }

    deinit { if let keyCatcher { NSEvent.removeMonitor(keyCatcher) } }

    // MARK: - Keys typed before the field has the keyboard

    /// The field takes the keyboard only after the box has been drawn, a moment after the click or ⌘K. What is typed in that moment
    /// would go to the page under the box and be lost, so from the box's creation the model reads the typing itself, and the field
    /// starts with it.
    @ObservationIgnored private nonisolated(unsafe) var keyCatcher: Any?
    @ObservationIgnored private var fieldIsLive = false
    /// The key window; a test with no active app stands in for it.
    @ObservationIgnored var keyWindow: () -> NSWindow? = { NSApp.keyWindow }

    /// Typing before the field is live lands in the text; true when it did.
    @discardableResult
    func typeBeforeFieldIsLive(_ characters: String, keyCode: UInt16) -> Bool {
        guard !fieldIsLive else { return false }
        if keyCode == 51 {
            if !text.isEmpty { text.removeLast() }
            return true
        }
        // Return, Escape, the arrows and the function keys have no letters of their own (control codes and the private-use range).
        let typed = characters.unicodeScalars.filter { $0.value >= 0x20 && $0.value != 0x7F && !(0xF700...0xF8FF).contains($0.value) }
        guard !typed.isEmpty else { return false }
        text += String(String.UnicodeScalarView(typed))
        return true
    }

    /// The field has the keyboard: what it holds is its own from here.
    func fieldIsNowLive() {
        fieldIsLive = true
        if let keyCatcher { NSEvent.removeMonitor(keyCatcher) }
        keyCatcher = nil
    }

    private func holdKeysUntilFieldIsLive() {
        keyCatcher = NSEvent.addLocalMonitorForEvents(matching: .keyDown) { [weak self] event in
            nonisolated(unsafe) let key = event
            let took = MainActor.assumeIsolated { self?.takeEarlyKey(key) ?? false }
            return took ? nil : event
        }
    }

    /// What the monitor does with one key: true when it went into the text. Only a plain key is taken (no modifier but Shift),
    /// on the library's own key window with no sheet, and not while an input method is composing. Option, ⌘, ⌃, dead keys and
    /// composition are the field's own, so they go on untouched.
    func takeEarlyKey(_ event: NSEvent) -> Bool {
        guard event.type == .keyDown, !fieldIsLive, let app, app.searchBox === self,
              let window = event.window, window === app.libraryWindow, window === keyWindow(), window.attachedSheet == nil,
              event.modifierFlags.intersection(.deviceIndependentFlagsMask).subtracting([.shift, .capsLock]).isEmpty else { return false }
        if let editor = window.firstResponder as? NSTextView, editor.hasMarkedText() { return false }
        return typeBeforeFieldIsLive(event.characters ?? "", keyCode: event.keyCode)
    }

    var query: String { text.trimmingCharacters(in: .whitespacesAndNewlines) }
    var hits: [SearchHit] { groups.flatMap(\.hits) }
    /// Whether there is a row for the arrow keys to move through.
    var canMove: Bool { !groups.isEmpty }
    /// Words that found nothing leave the footer with nothing to say.
    var showsFooter: Bool { query.isEmpty || canMove }
    var selected: SearchHit? { hits.first { $0.id == selectedID } ?? hits.first }

    func move(by step: Int) {
        let all = hits
        guard !all.isEmpty else { return }
        let index = selectedID.flatMap { id in all.firstIndex { $0.id == id } } ?? 0
        selectedID = all[max(0, min(all.count - 1, index + step))].id
        reveals += 1
    }

    /// The pointer moved over a row. A list scrolled by the keys under a still pointer reports it too, and that must not take the selection.
    func pointerMoved(to location: CGPoint, over id: String) {
        defer { pointerSeen = location }
        guard let seen = pointerSeen, seen != location else { return }
        select(id: id)
    }

    func select(id: String) {
        if hits.contains(where: { $0.id == id }) { selectedID = id }
    }

    /// See all: the group's other rows, in place.
    func expand(_ group: String) {
        guard !expanded.contains(group) else { return }
        expanded.insert(group)
        justExpanded = (group, groups.first { $0.title == group }.map { $0.hits.count - 1 } ?? 0)
        search()
    }

    private func limit(_ group: String, _ shown: Int) -> Int { expanded.contains(group) ? Self.expandedLimit : shown }

    private func search() {
        asked &+= 1
        let turn = asked
        let query = query
        guard !query.isEmpty else { return showRecent() }
        let repo = app?.repo
        // One more than is shown, to know whether there is more.
        let companies = limit("Companies", Self.companies) + 1, lists = limit("Lists", Self.lists) + 1, questions = limit("Questions", Self.questions) + 1
        Task.detached(priority: .userInitiated) { [weak self] in
            let found = repo?.quickSearch(query, companies: companies, lists: lists, questions: questions)
            await self?.show(found ?? .init(), for: query, turn: turn)
        }
    }

    private func show(_ found: CatalogRepository.QuickSearch, for query: String, turn: Int) {
        guard turn == asked else { return }
        var result: [SearchGroup] = []
        func add(_ title: String, _ hits: [SearchHit], shows: Int) {
            guard !hits.isEmpty else { return }
            let limit = limit(title, shows)
            result.append(SearchGroup(title: title, hits: Array(hits.prefix(limit)) + (hits.count > limit && !expanded.contains(title) ? [Self.seeAll(title)] : [])))
        }
        add("Companies", found.companies.map(company), shows: Self.companies)
        add("Lists", lists(found.lists, query: query), shows: Self.lists)
        add("Questions", found.questions.map { question($0, query: query) }, shows: Self.questions)
        add("Your stories", storyHits(query), shows: Self.stories)
        groups = result
        isEmptyResult = result.isEmpty
        if let opened = justExpanded, let group = result.first(where: { $0.title == opened.group }), group.hits.indices.contains(opened.shown) {
            selectedID = group.hits[opened.shown].id
        } else {
            selectedID = result.first?.hits.first?.id
        }
        justExpanded = nil
        reveals += 1
    }

    /// The last row of a group with more to show. It moves and opens like any row.
    nonisolated static func seeAll(_ group: String) -> SearchHit {
        SearchHit(id: "more-\(group)", kind: .more, target: .more(group), title: "See all")
    }

    private func showRecent() {
        let hits = app?.recentHits() ?? []
        groups = hits.isEmpty ? [] : [SearchGroup(title: "Recent", hits: hits)]
        isEmptyResult = false
        selectedID = hits.first?.id
        reveals += 1
    }

    // MARK: - Rows

    private func company(_ row: CatalogRepository.CompanyRow) -> SearchHit {
        SearchHit(
            id: "company-\(row.id)", kind: .company, target: .company(row.id), title: row.name,
            detail: row.questions > 0 ? Format.count(row.questions, "question") : nil)
    }

    /// Yours first, then the catalog's.
    private func lists(_ catalog: [CatalogRepository.QuickSearch.List], query: String) -> [SearchHit] {
        let goal = app?.progress.goal?.list
        let mine = Self.yourLists(app?.progress.myLists ?? [], matching: query).map { list in
            SearchHit(
                id: "list-\(list.id)", kind: .list, target: .list(list.id), title: list.name,
                detail: Format.count(app?.questionCount(of: ListView(list: list, members: nil, isMine: true)) ?? list.allItems.count, "question"), canPractice: list.id != goal && !list.allItems.isEmpty)
        }
        let theirs = catalog.map { list in
            SearchHit(
                id: "list-\(list.id)", kind: .list, target: .list(list.id), title: list.name,
                detail: Format.count(list.questions, "question"), canPractice: list.id != goal)
        }
        return mine + theirs
    }

    private func question(_ found: CatalogRepository.QuickSearch.Question, query: String) -> SearchHit {
        let row = found.row
        let opensAPage = row.domain == "behavioural" || row.domain == "fundamentals"
        return SearchHit(
            id: "question-\(row.id)", kind: .question, target: .question(row.id), title: row.title,
            knownAs: Self.matchingName(found.knownAs, title: row.title, query: query), detail: categoryNames[row.category],
            difficulty: opensAPage ? nil : row.difficulty, canPractice: !opensAPage && row.modes.contains(.practice))
    }

    private func storyHits(_ query: String) -> [SearchHit] {
        let words = Self.words(query)
        guard !words.isEmpty else { return [] }
        let matching = stories.filter { Self.storyHolds($0.story, words: words) }
        return matching.prefix(limit("Your stories", Self.stories) + 1).map { item in
            SearchHit(
                id: "story-\(item.story.id)", kind: .story, target: .question(item.question), title: item.story.title,
                detail: app?.entry(item.question)?.title)
        }
    }

    // MARK: - Words

    /// Your lists named by the words, by the same rule as the catalog's: the closest names first, and a match inside a word is no match.
    nonisolated static func yourLists(_ lists: [CatalogLists.List], matching query: String) -> [CatalogLists.List] {
        CatalogRepository.closestNamesFirst(lists, words: words(query), name: \.name)
    }

    /// Whether a story has every word, anywhere in what it says, by the same rule as a name.
    nonisolated static func storyHolds(_ story: Story, words: [String]) -> Bool {
        CatalogRepository.nameMatch([story.title, story.situation, story.action, story.result].joined(separator: "\n"), words: words) != nil
    }

    nonisolated static func words(_ text: String) -> [String] { CatalogRepository.searchWords(text) }

    /// The name to show beside a title that doesn't hold what was typed.
    nonisolated static func matchingName(_ names: [String], title: String, query: String) -> String? {
        let words = words(query)
        func holds(_ text: String) -> Bool { words.contains { CatalogRepository.nameMatch(text, words: [$0]) != nil } }
        guard !words.isEmpty, !holds(title) else { return nil }
        return names.first(where: holds)
    }

    /// Where the typed words start a word in `text`, each word's first such place. A word found only inside a longer one is not marked:
    /// a row can be found by its summary while its title holds the letters in the middle of something else.
    nonisolated static func marks(in text: String, query: String) -> [Range<String.Index>] {
        var ranges: [Range<String.Index>] = []
        for word in words(query) {
            var from = text.startIndex
            while from < text.endIndex, let found = text.range(of: word, options: [.caseInsensitive, .diacriticInsensitive], range: from..<text.endIndex) {
                let before = found.lowerBound == text.startIndex ? nil : text[text.index(before: found.lowerBound)]
                if before.map({ !$0.isLetter && !$0.isNumber }) ?? true {
                    if !ranges.contains(where: { $0.overlaps(found) }) { ranges.append(found) }
                    break
                }
                from = found.upperBound
            }
        }
        return ranges.sorted { $0.lowerBound < $1.lowerBound }
    }
}
