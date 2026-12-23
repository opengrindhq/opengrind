import Foundation
import OpenGrindData

/// The six kinds of work a list or a goal is counted by, named as Explore names its categories. AI-assisted rounds count
/// as Coding. The raw values are stored, so they keep their older words. The cases are in the order every page shows categories.
public enum WorkKind: String, CaseIterable, Sendable, Hashable, Identifiable {
    case coding, systemDesign, lowLevelDesign, sql, behavioural, fundamentals

    public var id: String { rawValue }

    public var title: String {
        HomeFile.shared.name(ofCategory: category)
    }

    /// The category it is named after.
    var category: String {
        switch self {
        case .coding: "dsa"
        case .sql: "sql"
        case .systemDesign: "system-design"
        case .lowLevelDesign: "build"
        case .behavioural: "behavioural"
        case .fundamentals: "fundamentals"
        }
    }

    /// `build` comes first: its questions are answered as a design, and `domain` would call them system design.
    public static func of(category: String, answer: String) -> WorkKind {
        if category == "build" { return .lowLevelDesign }
        switch CatalogRepository.domain(category: category, answer: answer) {
        case "sql": return .sql
        case "system-design": return .systemDesign
        case "behavioural": return .behavioural
        case "fundamentals": return .fundamentals
        default: return .coding
        }
    }
}

/// A kind of work's share of a company's questions: the categories that are that kind, and how many questions they hold.
public struct WorkKindSection: Sendable, Hashable, Identifiable {
    public var kind: WorkKind
    /// In the order the catalog sorts them. AI-assisted rounds and Coding are one kind.
    public var categories: [String]
    public var count: Int

    public init(kind: WorkKind, categories: [String], count: Int) {
        self.kind = kind
        self.categories = categories
        self.count = count
    }

    public var id: String { kind.rawValue }
    public var name: String { kind.title }
}

extension WorkKind {
    /// The kinds with questions, in the categories' order, each with the categories that make it up.
    public static func sections(of categories: [CatalogRepository.Category], counts: [String: Int]) -> [WorkKindSection] {
        let withQuestions = categories.filter { (counts[$0.id] ?? 0) > 0 }
        return allCases.compactMap { kind in
            let own = withQuestions.filter { of(category: $0.id, answer: $0.answer) == kind }
            return own.isEmpty ? nil : WorkKindSection(kind: kind, categories: own.map(\.id), count: own.reduce(0) { $0 + (counts[$1.id] ?? 0) })
        }
    }
}

/// What you have done, read once from History, your marks, your stories and your cards, so a page never scans them row by row.
/// A question is done when it is solved, with help or not, when a story of yours answers it, or when you knew its card.
public struct WorkFacts: Sendable, Hashable {
    public private(set) var statuses: [String: QuestionStatus] = [:]
    public private(set) var done: [String: Date] = [:]

    public init() {}

    /// `stories` is when a story was put on each question; a question with a story and no time is `.distantPast`.
    public init(history: [SessionHistoryEntry], marks: [String: LocalProgress.Mark], stories: [String: Date], cards: [String: CardMarkRecord]) {
        let sessions = Dictionary(grouping: history, by: \.problem.id)
        for id in Set(sessions.keys).union(marks.keys) {
            let entries = sessions[id] ?? []
            let status = QuestionStatus.from(history: entries, mark: marks[id])
            statuses[id] = status
            if status.isSolved { note(id, LegacyImport.lastSolved(entries: entries, mark: marks[id], status: status) ?? .distantPast) }
        }
        for (id, at) in stories { note(id, at) }
        for (id, card) in cards where card.mark == .knew { note(id, card.at) }
    }

    private mutating func note(_ id: String, _ at: Date) {
        done[id] = max(done[id] ?? .distantPast, at)
    }

    public func status(of id: String) -> QuestionStatus { statuses[id] ?? .none }
    public func isDone(_ id: String) -> Bool { done[id] != nil }
    /// When a question was last solved, which is not the same as done: a story or a card is never solved.
    public func lastSolved(_ id: String, history: [SessionHistoryEntry], mark: LocalProgress.Mark?) -> Date? {
        LegacyImport.lastSolved(entries: history.filter { $0.problem.id == id }, mark: mark, status: status(of: id))
    }
}

/// One kind's count in a list or a goal.
public struct KindTally: Sendable, Hashable, Identifiable {
    public var kind: WorkKind
    public var done = 0
    public var total = 0
    public var id: WorkKind { kind }
}

/// How far along a list or a goal is. Every page that shows a count of done questions reads this, so two pages can't disagree.
public struct WorkTally: Sendable, Hashable {
    /// The kinds this list has, in the order of `WorkKind.allCases`; a kind with no questions is left out.
    public var kinds: [KindTally] = []
    public var done: Int { kinds.reduce(0) { $0 + $1.done } }
    public var total: Int { kinds.reduce(0) { $0 + $1.total } }
    public var fraction: Double { total == 0 ? 0 : Double(done) / Double(total) }

    public init() {}

    /// A question listed twice counts once. `kind` is nil for a question not in the catalog, which is left out.
    public init(ids: some Sequence<String>, kind: (String) -> WorkKind?, facts: WorkFacts) {
        var counts: [WorkKind: KindTally] = [:]
        var seen = Set<String>()
        for id in ids where seen.insert(id).inserted {
            guard let k = kind(id) else { continue }
            var tally = counts[k] ?? KindTally(kind: k)
            tally.total += 1
            if facts.isDone(id) { tally.done += 1 }
            counts[k] = tally
        }
        kinds = WorkKind.allCases.compactMap { counts[$0] }
    }

    public subscript(kind: WorkKind) -> KindTally { kinds.first { $0.kind == kind } ?? KindTally(kind: kind) }
}
