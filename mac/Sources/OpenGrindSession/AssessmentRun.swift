import Foundation
import OpenGrindCore

/// `config.json`'s `run`: the online assessment an attempt was part of. Both parts carry the same `id`; `part` is 1 for the coding
/// question and 2 for the app task; `minutes` is the time that part had.
public struct AssessmentRunMark: Codable, Sendable, Hashable {
    public var id: UUID
    public var part: Int
    public var minutes: Double

    public init(id: UUID, part: Int, minutes: Double) {
        self.id = id
        self.part = part
        self.minutes = minutes
    }
}

/// Which two questions an online assessment draws: a Medium coding question with Practice and tests in the chosen language, then a
/// Medium app task in the chosen framework. Each part leans as a random interview does (`RandomPick`), and skips what was done
/// lately: a question tried in the last 30 days, in any kind of session, and one used in an earlier online assessment. When that
/// leaves nothing, the 30-day rule goes first, then the earlier runs, so history never empties a pool; only the filters can.
public enum AssessmentRunPick {
    /// Part 1's time, and part 2's.
    public static let codingMinutes = 45.0
    public static let appMinutes = 60.0
    /// How far back an attempt keeps a question out.
    public static let recentDays = 30
    /// The only difficulty drawn for now.
    public static let difficulty = Difficulty.medium

    /// A question a part could draw.
    public struct Candidate: Sendable, Hashable {
        public var id: String
        public var difficulty: Difficulty
        public var status: QuestionStatus
        /// It has what the run needs: Practice and tests in the chosen language (part 1), the chosen framework (part 2).
        public var fits: Bool

        public init(id: String, difficulty: Difficulty, status: QuestionStatus, fits: Bool = true) {
            self.id = id
            self.difficulty = difficulty
            self.status = status
            self.fits = fits
        }
    }

    /// A question History has: when it was attempted, and whether in an online assessment.
    public struct Past: Sendable, Hashable {
        public var id: String
        public var startedAt: Date
        public var inRun: Bool

        public init(id: String, startedAt: Date, inRun: Bool) {
            self.id = id
            self.startedAt = startedAt
            self.inRun = inRun
        }
    }

    /// History's sessions as the rules read them.
    public static func past(_ history: [SessionHistoryEntry]) -> [Past] {
        history.map { Past(id: $0.problem.id, startedAt: $0.date, inRun: $0.record.run != nil) }
    }

    /// What a part draws from: Medium questions that fit (and are among `ids`, when a list gives them), less the recent and the
    /// earlier runs' questions, with the fallbacks above. Empty only when nothing fits.
    public static func pool(_ candidates: [Candidate], past: [Past], now: Date, within ids: Set<String>? = nil) -> [Candidate] {
        let base = candidates.filter { candidate in
            candidate.fits && candidate.difficulty == difficulty && (ids.map { $0.contains(candidate.id) } ?? true)
        }
        let since = now.addingTimeInterval(-Double(recentDays) * 24 * 60 * 60)
        let recent = Set(past.filter { $0.startedAt >= since }.map(\.id))
        let used = Set(past.filter(\.inRun).map(\.id))
        let fresh = base.filter { !recent.contains($0.id) && !used.contains($0.id) }
        if !fresh.isEmpty { return fresh }
        let notUsed = base.filter { !used.contains($0.id) }
        return notUsed.isEmpty ? base : notUsed
    }

    public static func choose<G: RandomNumberGenerator>(
        from candidates: [Candidate], past: [Past], now: Date, within ids: Set<String>? = nil, using generator: inout G
    ) -> String? {
        let pool = pool(candidates, past: past, now: now, within: ids)
        return RandomPick.choose(from: pool.map { ($0.id, $0.status) }, for: .interview, last: nil, using: &generator)
    }

    public static func choose(from candidates: [Candidate], past: [Past], now: Date, within ids: Set<String>? = nil) -> String? {
        var generator = SystemRandomNumberGenerator()
        return choose(from: candidates, past: past, now: now, within: ids, using: &generator)
    }

    // MARK: - What the run draws from

    /// A coding question part 1 can be: a DSA question answered in code, with Practice.
    public static func isCoding(_ entry: CatalogEntry) -> Bool {
        entry.domain == "dsa" && entry.category == "dsa" && entry.answer == "code" && !entry.isBuild && entry.supports(.practice)
    }

    /// An app task part 2 can be: a Codebase app task with the Assessment format.
    public static func isApp(_ entry: CatalogEntry) -> Bool {
        entry.isCodebase && entry.isPlayable && entry.topics.first?.hasPrefix("apps/") == true && entry.codebaseFormats.contains(.assessment)
    }

    /// Every question a part can be, whatever Explore is filtered to: the catalog's Medium coding questions and app tasks, from every
    /// category.
    public static func entries(in repo: CatalogRepository) -> [CatalogEntry] {
        var query = CatalogRepository.ExploreQuery()
        query.difficulties = [difficulty]
        return repo.explore(query).filter { $0.domain == "dsa" || $0.domain == "codebase" }.compactMap { repo.entry(id: $0.id) }
            .filter { isCoding($0) || isApp($0) }
    }

    /// The two parts' picks from `entries`, by the rules above: a coding question, then an app task. `status` is a question's status.
    public static func pick(
        from entries: [CatalogEntry], past: [Past], now: Date, status: (String) -> QuestionStatus
    ) -> (part1: CatalogEntry, part2: CatalogEntry)? {
        func candidates(_ entries: [CatalogEntry]) -> [Candidate] {
            entries.map { Candidate(id: $0.id, difficulty: $0.difficulty, status: status($0.id)) }
        }
        let coding = entries.filter(isCoding)
        let apps = entries.filter(isApp)
        guard let one = choose(from: candidates(coding), past: past, now: now),
              let two = choose(from: candidates(apps), past: past, now: now),
              let part1 = coding.first(where: { $0.id == one }), let part2 = apps.first(where: { $0.id == two }) else { return nil }
        return (part1, part2)
    }
}

/// History's rows with an online assessment's two parts as one: each run's parts, part 1 first, where its first part would be; every
/// other session as it is.
public enum AssessmentRunRows {
    public enum Row: Sendable, Hashable, Identifiable {
        case session(SessionHistoryEntry)
        /// A run: its id and its two parts, either missing when it was never reached (or was deleted).
        case run(id: UUID, part1: SessionHistoryEntry?, part2: SessionHistoryEntry?)

        public var id: String {
            switch self {
            case .session(let entry): entry.id
            case .run(let id, _, _): "run-\(id.uuidString)"
            }
        }

        /// The row's newest date, for its place in the list.
        public var date: Date {
            switch self {
            case .session(let entry): entry.date
            case .run(_, let part1, let part2): (part1 ?? part2)?.date ?? .distantPast
            }
        }
    }

    /// `entries` in their order, a run's parts gathered at the first of them.
    public static func rows(_ entries: [SessionHistoryEntry]) -> [Row] {
        var parts: [UUID: (SessionHistoryEntry?, SessionHistoryEntry?)] = [:]
        for entry in entries {
            guard let run = entry.record.run else { continue }
            var pair = parts[run.id] ?? (nil, nil)
            if run.part == 1 { pair.0 = entry } else { pair.1 = entry }
            parts[run.id] = pair
        }
        var placed = Set<UUID>()
        var rows: [Row] = []
        for entry in entries {
            guard let run = entry.record.run else {
                rows.append(.session(entry))
                continue
            }
            guard placed.insert(run.id).inserted, let pair = parts[run.id] else { continue }
            rows.append(.run(id: run.id, part1: pair.0, part2: pair.1))
        }
        return rows
    }

    /// One part's line: the question, its tests as its own page reads them, and the time used of the time it had. "Not started" for
    /// a part never reached.
    public static func line(_ entry: SessionHistoryEntry?) -> String {
        guard let entry else { return "Not started" }
        var parts = [entry.problem.title]
        if let practice = entry.practice {
            if let tally = practice.finalTally {
                parts.append("\(tally.passed)/\(tally.total) passed")
            } else {
                parts.append("Not run")
            }
            let minutes = entry.record.run?.minutes ?? practice.targetMinutes
            parts.append("\(max(1, Int((practice.timeTaken / 60).rounded()))) of \(Int(minutes)) min")
        }
        return parts.joined(separator: " · ")
    }
}

/// The room's offers in an online assessment's part 1: none of the help Practice has.
public enum AssessmentRunRoom {
    public static let offersHints = false
    public static let offersSolution = false
    public static let offersAskSam = false
}
