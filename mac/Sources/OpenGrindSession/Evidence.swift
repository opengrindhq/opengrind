import Foundation

/// Dates in the evidence: `2026-10-30`, `2026-10`, or a full ISO timestamp.
public enum EvidenceDate {
    public static func parse(_ text: String) -> Date? {
        if let date = try? Date(text, strategy: .iso8601) { return date }
        let parts = text.split(separator: "-").compactMap { Int($0) }
        var components = DateComponents(calendar: Calendar(identifier: .gregorian), timeZone: TimeZone(identifier: "UTC"))
        guard let year = parts.first else { return nil }
        components.year = year
        components.month = parts.count > 1 ? parts[1] : 1
        components.day = parts.count > 2 ? parts[2] : 1
        return components.date
    }

    /// `yyyy-mm` for a date, in UTC: the month buckets the job counts in.
    public static func month(_ date: Date) -> String {
        var calendar = Calendar(identifier: .gregorian)
        calendar.timeZone = TimeZone(identifier: "UTC")!
        let c = calendar.dateComponents([.year, .month], from: date)
        return String(format: "%04d-%02d", c.year ?? 0, c.month ?? 0)
    }

    /// The last `count` months, oldest first, ending with the current one.
    public static func recentMonths(_ count: Int, now: Date = Date()) -> [String] {
        var calendar = Calendar(identifier: .gregorian)
        calendar.timeZone = TimeZone(identifier: "UTC")!
        return (0..<count).reversed().compactMap { back in
            calendar.date(byAdding: .month, value: -back, to: now).map(month)
        }
    }
}

/// How far back "asked within" looks.
public enum EvidenceWindow: String, Sendable, Hashable, CaseIterable, Identifiable, Codable {
    case days30 = "30d", days90 = "90d", months6 = "6mo", months12 = "12mo", ever = "all"
    public var id: String { rawValue }

    public var title: String {
        switch self {
        case .days30: "30 days"
        case .days90: "90 days"
        case .months6: "6 months"
        case .months12: "1 year"
        case .ever: "Ever"
        }
    }

    public var shortTitle: String {
        switch self {
        case .days30: "30 d"
        case .days90: "90 d"
        case .months6: "6 mo"
        case .months12: "12 mo"
        case .ever: "All"
        }
    }

    /// Months counted: the current one plus the ones before it. Counts are kept per month, so
    /// "30 days" is this month and the last.
    public var months: Int? {
        switch self {
        case .days30: 2
        case .days90: 3
        case .months6: 6
        case .months12: 12
        case .ever: nil
        }
    }

    public func includes(month: String, now: Date = Date()) -> Bool {
        guard let months else { return true }
        return month >= (EvidenceDate.recentMonths(months, now: now).first ?? "")
    }

    public func includes(_ date: Date, now: Date = Date()) -> Bool {
        includes(month: EvidenceDate.month(date), now: now)
    }
}

/// One question's counts: overall and per company, per month.
public struct QuestionEvidence: Codable, Sendable, Hashable {
    public var total: Int
    public var last: Date?
    public var months: [String: Int]
    public var companies: [String: CompanyCount]
    /// Reports in each window as `q_stats` counts them (`90d`, `6mo`, `12mo`, `all`). When present they answer `times(in:)`.
    public var windowCounts: [String: Int]?

    public init(total: Int, last: Date?, months: [String: Int], companies: [String: CompanyCount], windowCounts: [String: Int]? = nil) {
        self.total = total; self.last = last; self.months = months; self.companies = companies; self.windowCounts = windowCounts
    }

    public struct CompanyCount: Codable, Sendable, Hashable {
        public var n: Int
        public var last: Date?
        public var months: [String: Int]
        /// Reports in each window as `qc` counts them (`6mo`, `12mo`, `all`).
        public var windowCounts: [String: Int]?

        public init(n: Int, last: Date?, months: [String: Int], windowCounts: [String: Int]? = nil) {
            self.n = n; self.last = last; self.months = months; self.windowCounts = windowCounts
        }

        /// The window's count, or one made from the months. A window neither holds (`qc` keeps no 90-day count) is never answered
        /// with another window's count: it counts what the months show, which is none when they weren't read.
        public func times(in window: EvidenceWindow, now: Date = Date()) -> Int {
            if let counted = windowCounts?[window.rawValue] { return counted }
            return window == .ever ? n : months.filter { window.includes(month: $0.key, now: now) }.values.reduce(0, +)
        }

        /// The months of the window, each with its count, when they add up to the company's count for it. Nil when there is no
        /// split by month or it disagrees with the count: nothing is drawn from a split that does not match the figure beside it.
        public func monthSplit(in window: EvidenceWindow, now: Date = Date()) -> [String: Int]? {
            let inside = months.filter { window.includes(month: $0.key, now: now) }
            let sum = inside.values.reduce(0, +)
            return sum > 0 && sum == times(in: window, now: now) ? inside : nil
        }
    }

    /// The window's count, or one made from the months, never another window's.
    public func times(in window: EvidenceWindow, now: Date = Date()) -> Int {
        if let counted = windowCounts?[window.rawValue] { return counted }
        return window == .ever ? total : months.filter { window.includes(month: $0.key, now: now) }.values.reduce(0, +)
    }

    /// Companies that asked it within `window`, most times first.
    public func companies(in window: EvidenceWindow, now: Date = Date()) -> [(id: String, count: CompanyCount, times: Int)] {
        companies.compactMap { id, count in
            let times = count.times(in: window, now: now)
            return times > 0 ? (id, count, times) : nil
        }
        .sorted { $0.times != $1.times ? $0.times > $1.times : ($0.count.last ?? .distantPast) > ($1.count.last ?? .distantPast) }
    }
}

/// One time a company asked a question.
public struct Sighting: Codable, Sendable, Hashable {
    public var company: String
    public var date: Date
    /// `day`, `month`, `quarter`, or `reported` (only the post's date is known).
    public var precision: String
    public var round: String?
    public var roundPosition: Int?
    public var level: String?
    public var location: String?
    public var variant: String?
    /// The OpenGrind post it came from, if any.
    public var experience: Int?

    public init(
        company: String, date: Date, precision: String, round: String? = nil, roundPosition: Int? = nil, level: String? = nil,
        location: String? = nil, variant: String? = nil, experience: Int? = nil
    ) {
        self.company = company; self.date = date; self.precision = precision; self.round = round
        self.roundPosition = roundPosition; self.level = level; self.location = location; self.variant = variant
        self.experience = experience
    }
}

/// What a company asks, in sum.
public struct CompanyEvidence: Codable, Sendable, Hashable {
    public var questions: Int
    public var times: Int
    public var last: Date?
    /// Round kind → sightings, over the last six months.
    public var rounds: [String: Int]
    public var experiences: Int

    public init(questions: Int, times: Int, last: Date?, rounds: [String: Int], experiences: Int) {
        self.questions = questions; self.times = times; self.last = last; self.rounds = rounds; self.experiences = experiences
    }
}

/// A company list's members as of the last weekly rebuild, with what changed.
public struct CompanyListMembers: Codable, Sendable, Hashable {
    public var builtAt: Date?
    public var items: [Member]
    public var added: [String]?
    /// Questions that left the list at the last rebuild. Solved ones stay visible under "Dropped".
    public var dropped: [String]?

    public struct Member: Codable, Sendable, Hashable {
        public var id: String
        public var times: Int
        public var group: String?
    }
}

/// An interview experience posted on OpenGrind.
public struct Experience: Codable, Sendable, Hashable, Identifiable {
    public var id: Int
    public var company: String
    public var role: String?
    public var level: String?
    public var location: String?
    /// The interview date, at `precision`.
    public var date: Date
    public var precision: String
    public var outcome: String?
    public var notes: String?
    /// The name the poster chose to show; nil when posted anonymously.
    public var name: String?
    public var helpful: Int
    public var postedAt: Date
    public var rounds: [Round]
    /// The role family and level band, when they were picked from the company's ladder; `role` and `level` then hold the
    /// ladder's words for showing.
    public var family: String?
    public var band: String?

    public init(
        id: Int, company: String, role: String? = nil, level: String? = nil, location: String? = nil, date: Date, precision: String,
        outcome: String? = nil, notes: String? = nil, name: String? = nil, helpful: Int = 0, postedAt: Date, rounds: [Round]
    ) {
        self.id = id; self.company = company; self.role = role; self.level = level; self.location = location; self.date = date
        self.precision = precision; self.outcome = outcome; self.notes = notes; self.name = name; self.helpful = helpful
        self.postedAt = postedAt; self.rounds = rounds
    }

    public struct Round: Codable, Sendable, Hashable {
        public var position: Int
        /// The older word for the round (`RoundWords.importWord`), which the older screens show.
        public var kind: String
        public var minutes: Int?
        public var notes: String?
        public var questions: [QuestionRef]
        /// Where in the process (oa, phone, take-home, loop, team-match) and which of the seven categories, as the share form
        /// picks them. Nil on a round that came in with only a word.
        public var stage: String?
        public var category: String?

        public init(position: Int, kind: String, minutes: Int? = nil, notes: String? = nil, questions: [QuestionRef] = [],
                    stage: String? = nil, category: String? = nil) {
            self.position = position; self.kind = kind; self.minutes = minutes; self.notes = notes; self.questions = questions
            self.stage = stage; self.category = category
        }

        /// The stage, read from the older word when that is all the round has.
        public var roundStage: String { stage ?? RoundWords.legacy(kind).stage }
        /// Which of the seven categories it was about; nil for none of them.
        public var roundCategory: String? { stage == nil ? RoundWords.category(forKind: RoundWords.legacy(kind).kind) : category }
    }

    /// A catalog question, or one the catalog doesn't have yet (Reported).
    public struct QuestionRef: Codable, Sendable, Hashable {
        public var id: String?
        public var title: String?
        public var description: String?
        public var variant: String?

        public init(id: String? = nil, title: String? = nil, description: String? = nil, variant: String? = nil) {
            self.id = id; self.title = title; self.description = description; self.variant = variant
        }
    }

    /// Every catalog question asked, in round order.
    public var questionIDs: [String] { rounds.flatMap { $0.questions.compactMap(\.id) } }

    /// What the whole interview was, when one word is true of all of it: a lone round's own word, or the stage every round shared.
    /// Nil when the rounds were at different stages. Only the rounds can say then, and no label stands in for them.
    public var shape: String? {
        guard let first = rounds.first else { return nil }
        if rounds.count == 1 { return RoundWords.shape(of: first) }
        return rounds.allSatisfy { $0.roundStage == first.roundStage } ? RoundWords.title(ofStage: first.roundStage) : nil
    }
}

/// Round kinds as the API stores them.
public enum RoundKind: String, CaseIterable, Sendable, Hashable, Codable, Identifiable {
    case onlineAssessment = "online-assessment", phone, coding, systemDesign = "system-design", behavioral, other
    public var id: String { rawValue }

    public static func title(_ raw: String) -> String {
        RoundKind(rawValue: raw)?.title ?? raw
    }

    public var title: String {
        switch self {
        case .onlineAssessment: "Online assessment"
        case .phone: "Phone screen"
        case .coding: WorkKind.coding.title
        case .systemDesign: WorkKind.systemDesign.title
        case .behavioral: "Behavioural"  // the app's spelling; the stored word stays the API's
        case .other: "Other"
        }
    }

    /// Whether questions from the catalog are asked in it.
    public var takesQuestions: Bool { self != .behavioral }
}
