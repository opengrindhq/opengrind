import Foundation
import OpenGrindCore
import OpenGrindDossier

/// Where you stand on a question. It belongs to the question, not a list: solving it once ticks
/// it in every list that has it.
public enum QuestionStatus: String, Codable, Sendable, Hashable, CaseIterable {
    case none, attempted, solvedWithHelp, solved

    public var title: String {
        switch self {
        case .none: "Not started"
        case .attempted: "Tried"
        case .solvedWithHelp: "Solved with help"
        case .solved: "Solved"
        }
    }

    public var isSolved: Bool { self == .solved || self == .solvedWithHelp }
}

/// Everything the app keeps about you besides History: marks you set by hand, your lists, your
/// pinned lists and companies, saved and voted posts, your own posts as you sent them, the
/// interview-sharing draft and your goal. Saved in user.db (`UserProgressStore`); it never leaves this Mac.
public struct LocalProgress: Codable, Sendable, Hashable {
    public var marks: [String: Mark] = [:]
    public var myLists: [CatalogLists.List] = []
    public var pinnedLists: [String] = []
    /// Saved in the `follow` table: the table keeps its old name, the word on every screen is Pin.
    public var pinnedCompanies: [String] = []
    public var savedExperiences: [Int] = []
    public var helpfulExperiences: [Int] = []
    public var reportedExperiences: [Int] = []
    public var myPosts: [MyPost] = []
    public var taps: [Tap] = []
    public var draft: ShareDraft?
    public var goal: Goal?
    /// The list you last worked in: what "Continue" walks when there is no goal to walk.
    public var lastList: String?

    public init() {}

    // The two old words stay as keys: `progress.json` is read once, by the import, and has them.
    enum CodingKeys: String, CodingKey {
        case marks, myLists, pinnedLists, savedExperiences, helpfulExperiences, reportedExperiences, myPosts, taps, draft, goal
        case pinnedCompanies = "followedCompanies"
        case lastList = "activeList"
    }

    public struct Mark: Codable, Sendable, Hashable {
        public var status: QuestionStatus
        public var at: Date
        public init(status: QuestionStatus, at: Date = Date()) { self.status = status; self.at = at }
    }

    /// A post as it was sent, so it shows at once (the feed catches up within the hour).
    public struct MyPost: Codable, Sendable, Hashable {
        public var experience: Experience
        /// `held` until the hourly review reads it, then `live`, or `hidden` when it wasn't published.
        public var status: String
        /// Why it wasn't published, in a sentence to you.
        public var reason: String?
        /// The id the post is sent under, so a lost reply doesn't send it twice. Nil on a post from before user.db.
        public var clientID: String?
        public init(experience: Experience, status: String, reason: String? = nil, clientID: String? = nil) {
            self.experience = experience; self.status = status; self.reason = reason; self.clientID = clientID
        }
    }

    /// An "I was asked this too".
    public struct Tap: Codable, Sendable, Hashable {
        public var question: String
        public var company: String
        public var month: String
        public var round: String?
        public var at: Date
        public init(question: String, company: String, month: String, round: String?, at: Date = Date()) {
            self.question = question; self.company = company; self.month = month; self.round = round; self.at = at
        }
    }

    /// The one interview you are preparing for. It points at exactly one list of any kind; `list` is nil only when a goal from
    /// before lists had no list to take and its screen asks for one.
    public struct Goal: Codable, Sendable, Hashable {
        public var title: String
        public var date: Date?
        public var company: String?
        /// The role and the level on the company's ladder.
        public var family: String?
        public var band: String?
        public var list: String?

        public init(title: String, date: Date?, company: String?, family: String? = nil, band: String? = nil, list: String? = nil) {
            self.title = title; self.date = date; self.company = company; self.family = family; self.band = band; self.list = list
        }
    }

    public var savedPosts: Set<Int> { Set(savedExperiences) }

    /// `progress.json` kept an active list beside the goal. A goal keeps that list; with no goal it stays the list you last worked in.
    mutating func adoptActiveList() {
        guard var kept = goal, kept.list == nil, let lastList else { return }
        kept.list = lastList
        goal = kept
        self.lastList = nil
    }

}

/// The share-your-interview form, kept between visits.
public struct ShareDraft: Codable, Sendable, Hashable {
    public var company: String = ""
    public var role: String = ""
    public var level: String = ""
    public var location: String = ""
    public var date: Date = Date()
    /// `day` or `month`.
    public var precision: String = "month"
    public var outcome: String?
    public var notes: String = ""
    public var anonymous = true
    /// Shown instead of Anonymous when `anonymous` is off; the GitHub username by default.
    public var shownName: String = ""
    public var rounds: [DraftRound] = [DraftRound()]
    /// Picked from the company's ladder (`role` and `level` then hold its words); nil when typed.
    public var family: String?
    public var band: String?
    /// The post this draft was put back from, which the new one takes the place of. Nil on any other draft.
    public var reopened: Int?
    /// The step of the three the form is on: 0 the interview, 1 what they asked, 2 review. Nil in a draft from before the steps,
    /// which opens on the first.
    public var step: Int?
    /// Which parts of the process the person did (`oa`, `phone`, `loop`), in that order: each round's stage follows from them.
    public var parts: [String]?

    public init() {}

    /// A post put back in the form, to change and send again. `shownName` is the name offered if it went out anonymously.
    public init(reopening post: Experience, shownName name: String) {
        reopened = post.id
        company = post.company
        role = post.role ?? ""
        level = post.level ?? ""
        location = post.location ?? ""
        date = post.date
        precision = post.precision
        outcome = post.outcome
        notes = post.notes ?? ""
        anonymous = post.name == nil
        shownName = post.name ?? name
        family = post.family
        band = post.band
        if !post.rounds.isEmpty { rounds = post.rounds.sorted { $0.position < $1.position }.map(DraftRound.init(reopening:)) }
    }

    public struct DraftRound: Codable, Sendable, Hashable, Identifiable {
        public var id = UUID()
        /// The older form's round kind, kept so a draft saved by it still opens; `roundStage` and `roundCategory` read it.
        public var kind: String = RoundKind.coding.rawValue
        public var minutes: Int? = 60
        public var notes: String = ""
        public var questions: [Experience.QuestionRef] = []
        /// Where in the process, and which of the seven categories. Nil in a draft the older form saved.
        public var stage: String? = "loop"
        public var category: String? = "dsa"
        /// The stage was picked from the round's own menu, so the parts ticked in step 1 no longer set it.
        public var stageChosen: Bool?
        public init() {}

        init(reopening round: Experience.Round) {
            kind = round.kind
            minutes = round.minutes
            notes = round.notes ?? ""
            questions = round.questions
            stage = round.stage
            category = round.category
        }

        public var roundStage: String { stage ?? RoundWords.legacy(kind).stage }
        /// Nil for a round that is about something other than the seven categories.
        public var roundCategory: String? { stage == nil ? RoundWords.category(forKind: RoundWords.legacy(kind).kind) : category }

        /// Whether removing it would lose something typed or picked.
        public var hasContent: Bool { !questions.isEmpty || !notes.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty }
    }

    public var isEmpty: Bool {
        company.isEmpty && role.isEmpty && level.isEmpty && location.isEmpty && outcome == nil && notes.isEmpty && (parts ?? []).isEmpty
            && rounds.count <= 1 && rounds.allSatisfy { !$0.hasContent }
    }

    /// The company changed, and another company has another ladder: words picked from the old one go, words you typed stay.
    public mutating func leaveLadder() {
        if family != nil || band != nil {
            role = ""
            level = ""
        }
        family = nil
        band = nil
    }
}

/// Reads `progress.json`, which user.db replaced: read once, at the first launch with user.db (`LegacyImport`).
public struct LocalProgressStore: Sendable {
    public let file: URL

    public init(file: URL) { self.file = file }

    public func load() -> LocalProgress {
        guard let data = try? Data(contentsOf: file) else { return LocalProgress() }
        let decoder = JSONDecoder()
        decoder.dateDecodingStrategy = .iso8601
        return (try? decoder.decode(LocalProgress.self, from: data)) ?? LocalProgress()
    }

    /// Nil when there is no file; throws when there is one that can't be read, so nothing mistakes it for an empty one.
    public func loadStrict() throws -> LocalProgress? {
        guard FileManager.default.fileExists(atPath: file.path) else { return nil }
        let decoder = JSONDecoder()
        decoder.dateDecodingStrategy = .iso8601
        return try decoder.decode(LocalProgress.self, from: Data(contentsOf: file))
    }

    public func save(_ progress: LocalProgress) throws {
        let encoder = JSONEncoder()
        encoder.dateEncodingStrategy = .iso8601
        encoder.outputFormatting = [.prettyPrinted, .sortedKeys]
        try FileManager.default.createDirectory(at: file.deletingLastPathComponent(), withIntermediateDirectories: true)
        try encoder.encode(progress).write(to: file, options: .atomic)
    }
}

extension QuestionStatus {
    /// A question's status from History: a practice run that passed every test is Solved, or
    /// Solved with help if a hint or the solution was shown; an interview whose last run passed
    /// every test is Solved; a Learn session that reached its end, or whose own code passed, is
    /// Solved with help; anything else finished is Attempted. A mark set by hand stands until a
    /// session after it does strictly better; sessions before it never count against it.
    public static func from(history: [SessionHistoryEntry], mark: LocalProgress.Mark?) -> QuestionStatus {
        var best = QuestionStatus.none
        // A help session is no attempt of its own: the practice it joined carries "with help", so its runs never count.
        for entry in history where entry.isComplete && !entry.isHelp {
            if let mark, entry.date <= mark.at { continue }
            let status = of(entry)
            if status.rank > best.rank { best = status }
        }
        if let mark, best.rank <= mark.status.rank { return mark.status }
        return best
    }

    /// What one finished session counts as, by the rule `from(history:mark:)` applies.
    public static func of(_ entry: SessionHistoryEntry) -> QuestionStatus {
        if let practice = entry.practice { return of(practice: practice) }
        return of(interviewKind: entry.record.kind, lastRun: entry.outcome?.lastRun, lastPhase: entry.outcome?.lastPhase)
    }

    /// A practice attempt: every test passing (hidden ones included; an older attempt's Run
    /// checked the examples only) is Solved, or Solved with help after a hint, the solution or help.
    public static func of(practice: PracticeOutcome) -> QuestionStatus {
        guard let run = practice.finalTally, run.total > 0, run.passed == run.total else { return .attempted }
        return practice.hintsRevealed.isEmpty && !practice.solutionShown && !practice.hadHelp ? .solved : .solvedWithHelp
    }

    /// An interview or a Learn session: an interview whose last run passed every test is Solved,
    /// anything else is Tried. Learn is Solved with help when the lesson reached its end (its
    /// wrap-up, the recap step) or its last run passed every test; a lesson left early is Tried.
    /// Help whose last run passed is Solved with help.
    public static func of(interviewKind kind: SessionKind, lastRun run: TestTally?, lastPhase: Phase?) -> QuestionStatus {
        let passed = run.map { $0.total > 0 && $0.passed == $0.total } ?? false
        if kind == .learn { return passed || (lastPhase ?? .notStarted) >= .wrapUp ? .solvedWithHelp : .attempted }
        if passed { return kind == .help ? .solvedWithHelp : .solved }
        return .attempted
    }

    var rank: Int {
        switch self {
        case .none: 0
        case .attempted: 1
        case .solvedWithHelp: 2
        case .solved: 3
        }
    }
}
