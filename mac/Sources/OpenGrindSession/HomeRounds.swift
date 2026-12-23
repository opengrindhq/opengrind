import Foundation
import OpenGrindDossier

/// What Home and Lists make of `HomeFile`: pure, so both apps are tested on the same cases.
extension HomeFile {
    // MARK: Names

    /// What every screen calls a category. `catalogName` is for one this file doesn't have yet.
    public func name(ofCategory id: String, catalogName: String? = nil) -> String {
        names.first { $0.category == id }?.name ?? catalogName ?? id
    }

    /// A section's name as it is said now: a list of yours made before the categories got their names has the older ones.
    public func presentName(_ heading: String) -> String {
        names.first { $0.formerly?.contains(heading) == true }?.name ?? heading
    }

    /// What every screen calls a catalog list.
    public func name(ofList id: String, catalogName: String) -> String { lists[id]?.name ?? catalogName }

    /// Names in one sentence: "Coding, system design and SQL". The first keeps its capital, and so do words like SQL and GenAI.
    public static func joined(_ names: [String]) -> String {
        let words = names.enumerated().map { $0.offset == 0 ? $0.element : inSentence($0.element) }
        guard let last = words.last, words.count > 1 else { return words.first ?? "" }
        return words.dropLast().joined(separator: ", ") + " and " + last
    }

    /// A name inside a sentence: "system design", but "SQL", "ML design" and "GenAI".
    public static func inSentence(_ name: String) -> String {
        let first = name.prefix { $0 != " " && $0 != "-" }
        return first.filter(\.isUppercase).count > 1 ? name : name.prefix(1).lowercased() + name.dropFirst()
    }

    // MARK: What someone prepares for

    public func round(_ id: String) -> Round? { rounds.first { $0.id == id } }

    /// The choices made, in the order they are offered. An id this file doesn't have is left out.
    public func choices(of preparing: Preparing) -> [Choice] { choices.filter { preparing.choices.contains($0.id) } }

    public func years(of preparing: Preparing) -> Years? { years.first { $0.id == preparing.years } }

    /// Home's tabs. A round two choices bring is there once.
    public func tabs(for preparing: Preparing) -> [Round] {
        let made = choices(of: preparing).map(\.id)
        let chosen = Set(made.isEmpty ? undecided : made)
        let without = Set(years(of: preparing)?.without ?? [])
        var ids = everyone
        for step in plan where !chosen.isDisjoint(with: step.choices) {
            ids += step.tabs.filter { !ids.contains($0) && !without.contains($0) }
        }
        return ids.compactMap(round)
    }

    /// The line under Home's and Lists' titles: "Frontend and mobile, 3–5 years". Nil while nothing was chosen.
    public func line(for preparing: Preparing) -> String? {
        let made = choices(of: preparing).map(\.name)
        guard !made.isEmpty else { return nil }
        let who = switch made.count {
        case choices.count: "All \(Self.numbers[made.count] ?? String(made.count))"
        case 1...3: Self.joined(made)
        default: "\(made[0]), \(Self.inSentence(made[1])) and \(made.count - 2) more"
        }
        return years(of: preparing).map { "\(who), \($0.name) years" } ?? who
    }

    private static let numbers = [4: "four", 5: "five", 6: "six", 7: "seven", 8: "eight"]

    /// The roles and the level a company's page tries to open at, best first. Nil level while no years were chosen.
    public func companyStart(for preparing: Preparing) -> (families: [String], band: String?) {
        var families: [String] = []
        for choice in choices(of: preparing) where !families.contains(choice.family) { families.append(choice.family) }
        return (families, years(of: preparing)?.band)
    }

    private static let bands = ["intern", "entry", "mid", "senior", "staff", "principal"]

    /// The level a company's page opens at, of those it has (`bands`): the one wanted, else the nearest under it, else the nearest over it. Mid
    /// level when none is wanted, the level most people ask about.
    public static func level(near wanted: String?, of bands: [String]) -> String? {
        let next = (Self.bands.firstIndex(of: wanted ?? "mid") ?? -1) + 1
        return Self.bands.prefix(next).last(where: bands.contains) ?? Self.bands.dropFirst(next).first(where: bands.contains) ?? bands.first
    }

    /// Home's last line: the rounds with no tab.
    public func alsoHere(besides tabs: [Round]) -> [Round] {
        alsoHere.filter { id in !tabs.contains { $0.id == id } }.compactMap(round)
    }

    // MARK: Rounds of questions

    /// The round a question belongs to: its track's, else its category's. Nil for a category this file doesn't have.
    public func round(category: String, track: String) -> Round? {
        rounds.first { $0.category == category && $0.track == track } ?? rounds.first { $0.category == category && $0.track == nil }
            ?? rounds.first { $0.category == category }
    }

    /// How many tabs fit in `room`, given each one's width: all of them, or as many as leave room for More, never fewer than one. A
    /// tab picked under More takes More's place as its name, which can be the wider, so `more` is the widest it may be.
    public static func tabsThatFit(_ widths: [Double], gap: Double, more: Double, in room: Double) -> Int {
        guard widths.reduce(0, +) + gap * Double(max(0, widths.count - 1)) > room else { return widths.count }
        var used = more, count = 0
        for width in widths {
            used += width + gap
            if used > room { break }
            count += 1
        }
        return max(1, count)
    }

    // MARK: Ten questions to pick from

    /// The questions Home shows for a round: the first `count` of `lead`, then of `rest`. One you finished before today makes room for
    /// another, and one you finish today keeps its place and its tick until tomorrow. Only when nothing else is left do finished ones
    /// come back, so there are always `count` while the round has that many.
    public static func shown(lead: [String], rest: () -> [String], done: [String: Date], now: Date, calendar: Calendar = .current, count: Int = 10) -> [String] {
        func open(_ id: String) -> Bool { done[id].map { calendar.isDate($0, inSameDayAs: now) } ?? true }
        var shown = Array(lead.filter(open).prefix(count))
        guard shown.count < count else { return shown }
        let more = rest()
        for keep in [true, false] {
            for id in lead + more where shown.count < count && open(id) == keep && !shown.contains(id) { shown.append(id) }
        }
        return shown
    }

    /// Home's Random question: any of `ids` you haven't done, never the one on screen while there is another. All done: any.
    public static func random<G: RandomNumberGenerator>(from ids: [String], done: (String) -> Bool, current: String?, using generator: inout G) -> String? {
        let others = ids.filter { $0 != current }
        let open = others.filter { !done($0) }
        return (open.isEmpty ? others : open).randomElement(using: &generator) ?? ids.first
    }

    public static func random(from ids: [String], done: (String) -> Bool, current: String?) -> String? {
        var generator = SystemRandomNumberGenerator()
        return random(from: ids, done: done, current: current, using: &generator)
    }

    // MARK: Lists

    /// Why a list stands on a card at the top of Lists.
    public enum CardKind: String, Sendable { case goal, pinned, mine, pick }

    public struct Card: Sendable, Hashable, Identifiable {
        public var id: String
        public var kind: CardKind
        public init(id: String, kind: CardKind) { self.id = id; self.kind = kind }
    }

    /// How many cards show before See all.
    public static let cardsShown = 6
    static let cardsInARow = 3

    /// The first list of each tab.
    public func picks(for tabs: [Round]) -> [String] { Array(tabs.compactMap(\.lists.first).prefix(Self.cardsShown)) }

    /// The top of Lists: your goal's list, then pinned ones, then lists you made (`mine`, oldest first as they are kept, newest first
    /// here). Our picks fill what is left of the first row, or stand alone while you have none of your own.
    public static func shelf(goal: String?, pinned: [String], mine: [String], picks: [String]) -> [Card] {
        var cards: [Card] = []
        func add(_ ids: [String], _ kind: CardKind) {
            for id in ids where !cards.contains(where: { $0.id == id }) { cards.append(Card(id: id, kind: kind)) }
        }
        add([goal].compactMap(\.self), .goal)
        add(pinned, .pinned)
        add(mine.reversed(), .mine)
        guard !cards.isEmpty else { return picks.map { Card(id: $0, kind: .pick) } }
        let room = max(0, cardsInARow - cards.count)
        add(Array(picks.filter { id in !cards.contains { $0.id == id } }.prefix(room)), .pick)
        return cards
    }

    /// The groups under the cards, those with a round of yours first, in your tabs' order. `lists` are the catalog's, with each one's
    /// category: a list this file doesn't name goes last in the group of its category's rounds, unless `repeats` says it holds
    /// exactly the questions of a list already there. A group left with no list is left out.
    public func groups(of lists: [(id: String, category: String?)], for tabs: [Round], repeats: (_ list: String, _ of: String) -> Bool) -> (open: [Group], folded: [Group]) {
        let named = Set((groups + folded).flatMap(\.lists))
        let there = Set(lists.map(\.id))
        func filled(_ group: Group) -> Group? {
            var out = group
            out.lists = group.lists.filter(there.contains)
            for list in lists where !named.contains(list.id) && home(of: list.category) == group.name {
                if !out.lists.contains(where: { repeats(list.id, $0) }) { out.lists.append(list.id) }
            }
            return out.lists.isEmpty ? nil : out
        }
        let place = Dictionary(uniqueKeysWithValues: tabs.enumerated().map { ($0.element.id, $0.offset) })
        let order = groups.enumerated().sorted { a, b in
            let first = { (group: Group) in group.rounds.compactMap { place[$0] }.min() ?? Int.max }
            return (first(a.element), a.offset) < (first(b.element), b.offset)
        }
        return (order.compactMap { filled($0.element) }, folded.compactMap(filled))
    }

    /// The group a list no group names belongs to: that of its category's first round.
    private func home(of category: String?) -> String? {
        guard let category else { return nil }
        let own = rounds.first { $0.category == category && $0.track == nil } ?? rounds.first { $0.category == category }
        return own.flatMap { round in (groups + folded).first { $0.rounds.contains(round.id) }?.name }
    }
}

/// One round's share of a list or a goal.
public struct RoundTally: Sendable, Hashable, Identifiable {
    public var round: String
    public var questions: [String]
    public var done: Int
    public var id: String { round }
    public var total: Int { questions.count }

    /// The rounds a list's questions fall in, in `HomeFile.rounds`' order, each with its questions in the list's. A question listed twice
    /// counts once. `roundOf` is nil for a question not in the catalog, which is left out.
    public static func of(_ ids: [String], file: HomeFile = .shared, roundOf: (String) -> String?, isDone: (String) -> Bool) -> [RoundTally] {
        var questions: [String: [String]] = [:]
        var seen = Set<String>()
        for id in ids where seen.insert(id).inserted {
            if let round = roundOf(id) { questions[round, default: []].append(id) }
        }
        return file.rounds.compactMap { round in
            questions[round.id].map { RoundTally(round: round.id, questions: $0, done: $0.filter(isDone).count) }
        }
    }
}

// MARK: - Reads

extension CatalogRepository {
    /// Every question of a round, as Explore would list it.
    public static func query(for round: HomeFile.Round) -> ExploreQuery {
        var query = ExploreQuery()
        query.category = round.category
        query.track = round.track
        query.sort = .timesAsked
        query.countWindow = .ever
        return query
    }

    /// How many questions a round has: the number on Home's See all.
    public func questionCount(of round: HomeFile.Round) -> Int { exploreCount(Self.query(for: round)) }

    /// A round's own questions for Home, best first: what was asked lately, the most asked, or our picks that the catalog has.
    public func leadIDs(of round: HomeFile.Round) -> [String] {
        switch round.shows {
        case .lately:
            var query = Self.query(for: round)
            query.askedWithin = .months6
            query.countWindow = .months6
            return questionIDs(rids: exploreIDs(query))
        case .mostAsked, .none:
            return allIDs(of: round)
        case .picks:
            return (round.picks ?? []).filter { rid(of: $0) != nil }
        }
    }

    /// Every question of a round, the most asked first.
    public func allIDs(of round: HomeFile.Round) -> [String] { questionIDs(rids: exploreIDs(Self.query(for: round))) }

    /// The rows for a round's tab on Home (`HomeFile.shown`).
    public func homeRows(of round: HomeFile.Round, done: [String: Date], now: Date = Date()) -> [ExploreRow] {
        rows(ids: HomeFile.shown(lead: leadIDs(of: round), rest: { allIDs(of: round) }, done: done, now: now))
    }

    /// What Random question picks from on a round's tab: what was asked lately, else the whole round.
    public func randomPool(of round: HomeFile.Round) -> [String] {
        let lately = round.shows == .lately ? leadIDs(of: round) : []
        return lately.isEmpty ? allIDs(of: round) : lately
    }

    /// The rows of these questions, in their order; ones the catalog doesn't have are left out.
    public func rows(ids: [String]) -> [ExploreRow] {
        var query = ExploreQuery()
        query.everyCategory = true
        query.restrictTo = Set(ids)
        let found = Dictionary(explore(query).map { ($0.id, $0) }, uniquingKeysWith: { first, _ in first })
        return ids.compactMap { found[$0] }
    }

    /// Every question's round, read in one go, for a list's tabs and tallies.
    public func questionRounds(file: HomeFile = .shared) -> [String: String] {
        guard let db = try? reader().database else { return [:] }
        var rounds: [String: String] = [:]
        var known: [String: String?] = [:]
        try? db.forEachRow("SELECT id, category_id, COALESCE(track_id, '') FROM question") { row in
            let category = row.text(1), track = row.text(2), key = category + "/" + track
            let round = known[key] ?? file.round(category: category, track: track)?.id
            known[key] = .some(round)
            rounds[row.text(0)] = round
        }
        return rounds
    }
}
