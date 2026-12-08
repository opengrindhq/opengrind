import Foundation
import OpenGrindCore
import OpenGrindSession

/// Explore's filters and sort: difficulty, how recently a question was asked, company, topic,
/// your status, list, search. A value type so the rules are unit-tested.
struct LibraryFilters: Equatable {
    enum StatusFilter: String, CaseIterable, Identifiable {
        case any, notStarted, attempted, solved
        var id: String { rawValue }
        var title: String {
            switch self {
            case .any: "Any status"
            case .notStarted: "Not started"
            case .attempted: "Tried"
            case .solved: "Solved"
            }
        }

        func matches(_ status: QuestionStatus) -> Bool {
            switch self {
            case .any: true
            case .notStarted: status == .none
            case .attempted: status == .attempted
            case .solved: status.isSolved
            }
        }
    }

    /// Which rooms a question must have. Practice is on every question, so it has no option here.
    enum ModeFilter: String, CaseIterable, Identifiable {
        case any, learn, interview, both
        var id: String { rawValue }
        var title: String {
            switch self {
            case .any: "Any mode"
            case .learn: "Has Learn"
            case .interview: "Has Interview"
            case .both: "Has Learn and Interview"
            }
        }

        func matches(_ entry: CatalogEntry) -> Bool {
            switch self {
            case .any: true
            case .learn: entry.supports(.learn)
            case .interview: entry.supports(.interview)
            case .both: entry.supports(.learn) && entry.supports(.interview)
            }
        }
    }

    enum Sort: String, CaseIterable, Identifiable {
        case lastAsked, timesAsked, difficulty, title
        var id: String { rawValue }
        var title: String {
            switch self {
            case .lastAsked: "Last asked"
            case .timesAsked: "Times asked"
            case .difficulty: "Difficulty"
            case .title: "Title"
            }
        }
    }

    var difficulties: Set<Difficulty> = []
    /// `dsa` or `sql` (the catalog's `domain`); nil is both.
    var domain: String?
    /// Only questions asked within this window (by `company`, when one is chosen).
    var askedWithin: EvidenceWindow?
    /// The window the "Times" column counts over.
    var countWindow = EvidenceWindow.months6
    var company: String?
    /// A topic group id ("graphs").
    var topic: String?
    var status = StatusFilter.any
    var modes = ModeFilter.any
    var list: String?
    var search = ""
    var sort = Sort.lastAsked

    var isFiltering: Bool {
        !difficulties.isEmpty || domain != nil || askedWithin != nil || company != nil || topic != nil || status != .any || modes != .any || list != nil || !search.isEmpty
    }

    /// The part `ProblemCatalog.entries(matching:)` applies; the rest needs evidence and progress.
    var problemFilter: ProblemFilter {
        ProblemFilter(difficulties: difficulties, search: search)
    }

    /// The random interview's description of what it picks from, e.g. "Medium or Hard, asked
    /// at Google". Search text is left out: it is visible in the field.
    func randomScope(companyName: (String) -> String) -> String {
        var parts: [String] = []
        let chosen = Difficulty.allCases.filter(difficulties.contains)
        if !chosen.isEmpty, chosen.count < Difficulty.allCases.count {
            let names = chosen.map(Format.difficulty)
            parts.append(names.count == 1 ? names[0] : names.dropLast().joined(separator: ", ") + " or " + names.last!)
        }
        if let company {
            parts.append("asked at \(companyName(company))" + (askedWithin.map { $0 == .ever ? "" : " in the last \($0.title)" } ?? ""))
        } else if let askedWithin, askedWithin != .ever {
            parts.append("asked in the last \(askedWithin.title)")
        }
        switch status {
        case .any: break
        case .notStarted: parts.append("not started")
        case .attempted: parts.append("tried")
        case .solved: parts.append("done before")
        }
        return parts.isEmpty ? "Any question" : parts.joined(separator: ", ")
    }

    /// Whether the evidence lets `id` through the company and asked-within filters.
    func matchesEvidence(_ evidence: QuestionEvidence?, now: Date = Date()) -> Bool {
        if let company {
            guard let count = evidence?.companies[company] else { return false }
            if let askedWithin { return count.times(in: askedWithin, now: now) > 0 }
            return count.n > 0
        }
        if let askedWithin {
            return (evidence?.times(in: askedWithin, now: now) ?? 0) > 0
        }
        return true
    }
}

/// View choices kept in user defaults (not settings that change an interview).
enum LibraryDefaults {
    static let showTopicsKey = "library.showTopics"
    static let showSidebarKey = "library.showSidebar"
}
