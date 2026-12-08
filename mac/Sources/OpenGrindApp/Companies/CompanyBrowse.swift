import Foundation
import OpenGrindSession

/// What the Companies page lists in its Pinned card and its All companies card, in which order. Pure, so the
/// rules are tested without a window. `weight` only breaks ties; nobody sees it.
enum CompanyBrowse {
    struct Entry: Equatable, Identifiable {
        var id: String
        var name: String
        var questions: Int
        var weight = 0
    }

    /// The page's two orders. The same one applies to both cards.
    enum Order: String, CaseIterable, Hashable {
        case mostAsked, name

        var title: String {
            switch self {
            case .mostAsked: "Most asked first"
            case .name: "A to Z"
            }
        }
    }

    /// Every company, or only the pinned ones.
    enum Show: String, CaseIterable, Hashable {
        case all, pinned

        var title: String {
            switch self {
            case .all: "All"
            case .pinned: "Pinned"
            }
        }
    }

    /// What the page shows, kept in the page memo so Back and Forward find it as it was left.
    struct Choices: Equatable {
        var show = Show.all
        private(set) var order = Order.mostAsked
        private(set) var search = ""
        /// An order was picked during this search, so it sorts the matches. A search begun or cleared leads with the closest name
        /// again, as Explore's does: an order picked before the search sorted the whole list, not the search.
        private(set) var orderChosen = false

        init() {}

        init(memo: [String: String]) {
            show = memo["companyShow"].flatMap(Show.init(rawValue:)) ?? .all
            order = memo["companySort"].flatMap(Order.init(rawValue:)) ?? .mostAsked
            search = memo["companySearch"] ?? ""
            orderChosen = memo["companyOrderChosen"] == "1" && !query.isEmpty
        }

        /// The memo's keys for these choices; nil for each one left as a fresh visit has it.
        var memo: [String: String?] {
            ["companyShow": show == .all ? nil : show.rawValue, "companySort": order == .mostAsked ? nil : order.rawValue,
             "companySearch": search.isEmpty ? nil : search, "companyOrderChosen": orderChosen ? "1" : nil]
        }

        var query: String { search.trimmingCharacters(in: .whitespaces) }

        /// A search, and no order picked for it: the closest name comes first.
        var sortsByBestMatch: Bool { !query.isEmpty && !orderChosen }

        /// What the order menu's face says: the order the rows are in.
        var orderTitle: String { sortsByBestMatch ? "Best match" : order.title }

        mutating func type(_ text: String) {
            let wasBlank = query.isEmpty
            search = text
            if wasBlank != query.isEmpty { orderChosen = false }
        }

        mutating func pick(_ order: Order) {
            self.order = order
            orderChosen = !query.isEmpty
        }

        /// Back to the closest name first, during a search.
        mutating func pickBestMatch() { orderChosen = false }
    }

    /// What the two cards hold. An empty `pinned` has no card.
    struct Page: Equatable {
        var pinned: [Entry]
        var all: [Entry]
    }

    /// Most questions first, the number each row shows, so no row's number contradicts its place. Then by weight, then by name.
    static func byQuestions(_ entries: [Entry]) -> [Entry] {
        entries.sorted {
            if $0.questions != $1.questions { return $0.questions > $1.questions }
            if $0.weight != $1.weight { return $0.weight > $1.weight }
            return $0.name.localizedCaseInsensitiveCompare($1.name) == .orderedAscending
        }
    }

    /// What the Companies page's search lists: closest name first, most questions first within that. A company found by another of
    /// its names has no closeness to go by, so it comes after.
    static func searchResults(_ entries: [Entry], query: String) -> [Entry] {
        CatalogRepository.closestNamesFirst(byQuestions(entries), words: CatalogRepository.searchWords(query), keepingOthers: true, name: \.name)
    }

    /// `entries` in `order`. A to Z is by name in any case, then by id, so two companies of one name keep a place.
    static func ordered(_ entries: [Entry], by order: Order) -> [Entry] {
        switch order {
        case .mostAsked:
            return byQuestions(entries)
        case .name:
            return entries.sorted {
                let names = $0.name.localizedCaseInsensitiveCompare($1.name)
                return names == .orderedSame ? $0.id < $1.id : names == .orderedAscending
            }
        }
    }

    /// The page. `all` is every company with questions, already in `order` (the app keeps both orders made). `everyone` holds the
    /// companies with no questions too, so one pinned before its questions went still shows in Pinned. `matches` is what the search
    /// found, closest name first, nil with nothing typed: then both cards hold only matches, closest name first until an order is
    /// picked for the search. A pinned company is in All too, with its pin lit.
    static func page(all: [Entry], everyone: [Entry], pinned: Set<String>, choices: Choices, matches: [Entry]?) -> Page {
        let pinnedOnly = choices.show == .pinned
        if let matches {
            let found = choices.sortsByBestMatch ? matches : ordered(matches, by: choices.order)
            return Page(pinned: found.filter { pinned.contains($0.id) }, all: pinnedOnly ? [] : found)
        }
        return Page(pinned: ordered(everyone.filter { pinned.contains($0.id) }, by: choices.order), all: pinnedOnly ? [] : all)
    }

    /// The companies with questions that a search in Set a goal finds, by the rule every name search follows: the closest names first, each
    /// by weight then name, and a match inside a word is no match. Nothing is offered for an empty search.
    static func search(_ entries: [Entry], matching query: String) -> [Entry] {
        let words = CatalogRepository.searchWords(query)
        guard !words.isEmpty else { return [] }
        let byWeight = entries.filter { $0.questions > 0 }.sorted {
            if $0.weight != $1.weight { return $0.weight > $1.weight }
            return $0.name.localizedCaseInsensitiveCompare($1.name) == .orderedAscending
        }
        return CatalogRepository.closestNamesFirst(byWeight, words: words, name: \.name)
    }
}
