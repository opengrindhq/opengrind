import Foundation
import OpenGrindCore
import OpenGrindDossier
import OpenGrindRunner

/// One question as the app lists it, from the catalog's index.
public struct CatalogEntry: Sendable, Hashable, Identifiable {
    public var id: String
    public var title: String
    public var difficulty: Difficulty
    /// Catalog topic ids (`group/subtopic`), primary first.
    /// Hidden by default in the app and never shown in the interview room: a topic like
    /// "dynamic programming" gives the approach away (docs/mac/modules/dossier.md § Limitations).
    public var topics: [String]
    /// One sentence on what is asked.
    public var summary: String
    /// Other names, for search.
    public var knownAs: [String]
    /// `reported`, `draft`, `verified`, `reviewed`.
    public var status: String
    public var related: [CatalogQuestion.Related]
    /// The rooms this question has. A core question ships no teaching content, so it is practice only; the
    /// question page offers just these, and random picks skip a question for a room it lacks.
    public var modes: Set<SessionKind>
    /// `dsa`, `sql` or `system-design`: the family of room it opens. A SQL question is answered in SQL, with no language to choose.
    public var domain: String
    /// The catalog's category (`dsa`, `build`, `sql`, ...), and how the question is answered (`code`, `query`, `design`, ...).
    public var category: String
    public var answer: String
    /// The Build formats this question offers, in the order they are offered; empty for every other question.
    public var formats: [BuildFormat]
    /// The Codebase formats this question offers; empty for every other question.
    public var codebaseFormats: [CodebaseFormat]

    public init(
        id: String, title: String, difficulty: Difficulty, topics: [String], summary: String = "", knownAs: [String] = [],
        status: String = "verified", related: [CatalogQuestion.Related] = [],
        modes: Set<SessionKind> = Set(SessionKind.allCases), domain: String = "dsa",
        category: String = "dsa", answer: String = "code", formats: [BuildFormat] = [], codebaseFormats: [CodebaseFormat] = []
    ) {
        self.id = id; self.title = title; self.difficulty = difficulty; self.topics = topics; self.summary = summary
        self.knownAs = knownAs; self.status = status; self.related = related
        self.modes = modes; self.domain = domain
        self.category = category; self.answer = answer; self.formats = formats; self.codebaseFormats = codebaseFormats
    }

    /// A design question is a discussion: no code, no judge. Only a question answered in code, SQL or a blueprint has tests to run.
    public var hasCodeJudge: Bool { answer == "code" || answer == "query" || answer == "build" || answer == "fix" }

    /// A low-level design question converted to a blueprint.
    public var isBuild: Bool { !formats.isEmpty }

    public var isSQL: Bool { domain == "sql" }

    /// A Codebase question: a small project someone else wrote, worked on in phases.
    public var isCodebase: Bool { domain == "codebase" }

    /// Whether any format it offers has the assistant in the room.
    public var offersAI: Bool { codebaseFormats.contains(where: \.withAI) }

    /// The summary shown as the question's Overview, above its description: on the question page and in its rooms. Only a question
    /// answered in code or SQL, and a Codebase task, has one. A behavioural or fundamentals summary is written for whoever asks the
    /// question, and a design question has none yet.
    public var overview: String? {
        guard !summary.isEmpty, domain == "dsa" || domain == "sql" || domain == "codebase" else { return nil }
        return summary
    }

    /// A Reported question has no content yet: it can be read about, not practised.
    public var isPlayable: Bool { status != "reported" }

    /// Whether the question has this room. Practice always, unless it isn't playable at all.
    public func supports(_ kind: SessionKind) -> Bool { isPlayable && modes.contains(kind) }

    /// The index's `modes` strings as kinds; no list (an older index) is every room, and practice is never missing.
    public static func modes(from names: [String]?) -> Set<SessionKind> {
        guard let names else { return Set(SessionKind.allCases) }
        return Set(names.compactMap(SessionKind.init(rawValue:))).union([.practice])
    }

    /// The topic group of the primary topic ("two-pointers"), for grouping and company pages.
    public var primaryGroup: String? { topics.first.map { String($0.split(separator: "/").first ?? Substring($0)) } }
}

/// What a list is narrowed to. Empty or nil fields don't filter.
public struct ProblemFilter: Sendable, Hashable {
    /// Any of these difficulties; empty means all.
    public var difficulties: Set<Difficulty>
    /// Words that must all match the title, another name, a topic or the id.
    public var search: String
    /// true: only problems with a past session; false: only problems without one.
    public var practiced: Bool?

    public init(difficulties: Set<Difficulty> = [], search: String = "", practiced: Bool? = nil) {
        self.difficulties = difficulties; self.search = search; self.practiced = practiced
    }

    /// Everything.
    public static let all = ProblemFilter()
}

/// The questions as the app and CLI browse them: listings, filters, a random pick for "Random
/// interview", dossiers and starter code.
///
/// A snapshot: `init` reads the library once (the library itself is stateless and re-reads
/// directories on every call); call `reload()` after it changes. Listings come from the
/// catalog's `index.json`; whole questions are loaded on demand, when a page or a room needs
/// one (tens of milliseconds for one with a large hidden test, so not on the main thread). A
/// catalog question's file may not be on disk yet: `CatalogStore.ensureReadable` fetches it.
public struct ProblemCatalog: Sendable {
    public let library: ProblemLibrary
    /// Difficulty, then title.
    public private(set) var entries: [CatalogEntry] = []

    public init(library: ProblemLibrary) {
        self.library = library
        reload()
    }

    /// The catalog's questions, from the built folder `--catalog-dir` names.
    public init(paths: OpenGrindPaths = .standard) {
        self.init(library: paths.problemLibrary())
    }

    /// Re-reads the library.
    public mutating func reload() {
        let index = Dictionary((library.catalogIndex()?.questions ?? []).map { ($0.id, $0) }, uniquingKeysWith: { a, _ in a })
        entries = library.list().problems.compactMap { summary in
            index[summary.id].map { item in
                CatalogEntry(
                    id: item.id, title: item.title, difficulty: item.difficulty, topics: item.topics.all, summary: item.summary,
                    knownAs: item.knownAs ?? [], status: item.status, related: item.related ?? [],
                    modes: CatalogEntry.modes(from: item.modes), domain: item.domain)
            }
        }
    }

    public func entry(id: String) -> CatalogEntry? {
        entries.first { $0.id == id }
    }

    /// Whether the question opens without a download: its file is on disk.
    public func isOnDisk(id: String) -> Bool {
        entry(id: id) != nil && library.catalogFile(id: id) != nil
    }

    /// The full dossier, read from the library now: tens of milliseconds for one with a large
    /// hidden test, so not on the main thread.
    public func dossier(id: String) throws -> ProblemDossier {
        try library.load(id: id)
    }

    // MARK: - Filtering

    /// Entries matching `filter`, in library order.
    ///
    /// - Parameter practiced: ids of problems with a past session (`SessionStore.practicedProblemIDs()`),
    ///   used by `filter.practiced`.
    public func entries(matching filter: ProblemFilter, practiced: Set<String> = []) -> [CatalogEntry] {
        let tokens = CatalogText.tokens(filter.search)
        return entries.filter { entry in
            if !filter.difficulties.isEmpty, !filter.difficulties.contains(entry.difficulty) { return false }
            if let wanted = filter.practiced, practiced.contains(entry.id) != wanted { return false }
            return tokens.allSatisfy { CatalogText.matches($0, entry) }
        }
    }

    /// A problem chosen at random from those matching `filter`, or nil if none match.
    ///
    /// Candidates are put in id order before picking, so a seeded generator gives the same
    /// problem whatever order the files were listed in (tests, `opengrind interview --seed`).
    public func randomPick<G: RandomNumberGenerator>(
        matching filter: ProblemFilter, practiced: Set<String> = [], using generator: inout G
    ) -> CatalogEntry? {
        entries(matching: filter, practiced: practiced).sorted { $0.id < $1.id }.randomElement(using: &generator)
    }

    /// A random pick with the system generator.
    public func randomPick(matching filter: ProblemFilter, practiced: Set<String> = []) -> CatalogEntry? {
        var generator = SystemRandomNumberGenerator()
        return randomPick(matching: filter, practiced: practiced, using: &generator)
    }

    // MARK: - Starter code

    /// The code the candidate starts from: the signature the tests call, with an empty body.
    public func starterCode(for id: String, language: CodeLanguage) throws -> String {
        Self.starterCode(for: try dossier(id: id), language: language)
    }

    public static func starterCode(for dossier: ProblemDossier, language: CodeLanguage) -> String {
        // A system design question, a card and a story have nothing to run and no code to start from; a Build round's editor
        // is a project.
        if let round = dossier.codebaseRound { return round.start }
        return dossier.isDesign || dossier.isTalk ? "" : dossier.isBuildRound ? buildRoundStarter(for: dossier, language: language)
            : LocalCodeRunner.starterCode(for: dossier, language: language)
    }

    /// What a Build Interview or Learn session's editor opens with, as one project text: the entry file with the methods of the
    /// stages open (`stage` and the ones before it; the first stage when nil) in a staged round, or a place to sketch in classic,
    /// where the methods come when they want to run.
    public static func buildRoundStarter(for dossier: ProblemDossier, language: CodeLanguage, through stage: String? = nil) -> String {
        let entry = BuildProject.entryFile(for: language, signature: dossier.signature)
        let code: String
        if dossier.buildRound?.staged == false {
            let comment = language == .python ? "#" : "//"
            code = "\(comment) Sketch your classes here. The tests call the class below when you run.\n\n"
                + LocalCodeRunner.starterCode(for: dossier.forBuildStage(through: nil), language: language)
        } else {
            code = LocalCodeRunner.starterCode(for: dossier.forBuildStage(through: stage ?? dossier.build?.stages.first?.id), language: language)
        }
        return BuildProjectText.text(BuildProject(language: language, files: [entry: code], entry: entry))
    }

    /// The named methods with empty bodies: what a newly opened Build stage adds to the class.
    public static func methodStubs(for dossier: ProblemDossier, methods: [String], language: CodeLanguage) -> String {
        LocalCodeRunner.methodStubs(for: dossier, methods: methods, language: language)
    }
}

/// Text matching for the library search.
enum CatalogText {
    /// Lowercased, diacritics removed, whitespace trimmed.
    static func fold(_ text: String) -> String {
        text.folding(options: [.caseInsensitive, .diacriticInsensitive], locale: Locale(identifier: "en_US_POSIX"))
            .trimmingCharacters(in: .whitespacesAndNewlines)
    }

    static func tokens(_ search: String) -> [String] {
        fold(search).split(whereSeparator: \.isWhitespace).map(String.init)
    }

    /// Whether one search word matches anything the list shows about `entry`.
    static func matches(_ token: String, _ entry: CatalogEntry) -> Bool {
        let fields = [entry.title, entry.id] + entry.knownAs + entry.topics.map { $0.replacingOccurrences(of: "-", with: " ") }
        return fields.contains { fold($0).contains(token) }
    }
}

/// A small, fast, seedable generator (SplitMix64) for reproducible random picks in tests and
/// CLI runs. Not for anything security-related.
public struct SeededRandomNumberGenerator: RandomNumberGenerator, Sendable {
    private var state: UInt64

    public init(seed: UInt64) {
        state = seed
    }

    public mutating func next() -> UInt64 {
        state &+= 0x9E37_79B9_7F4A_7C15
        var z = state
        z = (z ^ (z >> 30)) &* 0xBF58_476D_1CE4_E5B9
        z = (z ^ (z >> 27)) &* 0x94D0_49BB_1331_11EB
        return z ^ (z >> 31)
    }
}
