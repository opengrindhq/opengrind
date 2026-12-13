import Foundation
import OpenGrindCore

/// System design questions, as the build publishes them: `system-design.json`
/// lists them, `q/<id>.json` holds one. They are a second domain beside DSA and have their own
/// types because their difficulty has four levels and they have nothing to run.

public enum SystemDesignDifficulty: String, Codable, Sendable, Hashable, CaseIterable, Comparable {
    case easy, medium, hard, expert

    public var title: String { rawValue.capitalized }

    public static func < (a: Self, b: Self) -> Bool {
        (allCases.firstIndex(of: a) ?? 0) < (allCases.firstIndex(of: b) ?? 0)
    }
}

/// One row of the listing.
public struct SystemDesignListing: Codable, Sendable, Hashable, Identifiable {
    public var id: String
    public var title: String
    public var knownAs: [String]?
    public var track: String
    public var category: String
    public var difficulty: SystemDesignDifficulty
    public var hasSolution: Bool
    /// The rooms it has, from which files it ships: `learn` and `interview` need a dossier.
    public var modes: [String]?

    public init(id: String, title: String, knownAs: [String]? = nil, track: String, category: String,
                difficulty: SystemDesignDifficulty, hasSolution: Bool = false, modes: [String]? = nil) {
        self.id = id; self.title = title; self.knownAs = knownAs; self.track = track
        self.category = category; self.difficulty = difficulty; self.hasSolution = hasSolution; self.modes = modes
    }

    /// Whether Learn and Interview can open it.
    public var hasRooms: Bool { modes?.contains("interview") == true || modes?.contains("learn") == true }
}

/// `system-design.json`: the tracks, each with its categories, and the listing.
public struct SystemDesignIndex: Decodable, Sendable {
    public struct Track: Decodable, Sendable, Hashable {
        public var name: String
        public var categories: [String: String]
        public init(name: String, categories: [String: String]) { self.name = name; self.categories = categories }
    }

    public var tracks: [String: Track]
    public var questions: [SystemDesignListing]

    public init(tracks: [String: Track], questions: [SystemDesignListing]) {
        self.tracks = tracks; self.questions = questions
    }

    /// The order the tracks are shown in; a track the app doesn't know yet follows by name.
    public static let trackOrder = ["hld", "lld", "ml", "genai", "aiinfra", "data", "mobile", "frontend", "embedded"]

    public var orderedTracks: [(id: String, name: String)] {
        tracks.keys.sorted { a, b in
            let (ia, ib) = (Self.trackOrder.firstIndex(of: a) ?? .max, Self.trackOrder.firstIndex(of: b) ?? .max)
            return ia == ib ? a < b : ia < ib
        }.map { ($0, tracks[$0]?.name ?? $0) }
    }

    public func trackName(_ id: String) -> String { tracks[id]?.name ?? id }

    public func categoryName(track: String, category: String) -> String { tracks[track]?.categories[category] ?? category }
}

/// Explore's filters. Search looks at the title and the other names a question is known by.
public struct SystemDesignFilter: Sendable, Hashable {
    public var track: String?
    public var difficulties: Set<SystemDesignDifficulty> = []
    public var search = ""

    public init(track: String? = nil, difficulties: Set<SystemDesignDifficulty> = [], search: String = "") {
        self.track = track; self.difficulties = difficulties; self.search = search
    }

    public var isFiltering: Bool { track != nil || !difficulties.isEmpty || !search.trimmingCharacters(in: .whitespaces).isEmpty }

    /// The matches, easiest first and by title within a level.
    public func apply(to questions: [SystemDesignListing]) -> [SystemDesignListing] {
        let tokens = Self.fold(search).split(separator: " ").map(String.init)
        return questions.filter { q in
            if let track, q.track != track { return false }
            if !difficulties.isEmpty, !difficulties.contains(q.difficulty) { return false }
            guard !tokens.isEmpty else { return true }
            let names = ([q.title] + (q.knownAs ?? [])).map(Self.fold)
            return tokens.allSatisfy { token in names.contains { $0.contains(token) } }
        }.sorted { a, b in
            a.difficulty == b.difficulty ? a.title.localizedStandardCompare(b.title) == .orderedAscending : a.difficulty < b.difficulty
        }
    }

    static func fold(_ text: String) -> String {
        text.folding(options: [.caseInsensitive, .diacriticInsensitive], locale: nil).trimmingCharacters(in: .whitespaces)
    }
}

// MARK: - A question

public struct SystemDesignQuestion: Decodable, Sendable, Hashable {
    public var id: String
    public var title: String
    public var knownAs: [String]?
    public var track: String
    public var category: String
    public var difficulty: SystemDesignDifficulty
    public var statement: String
    /// The solution as the build publishes it: finished HTML, with its figures drawn and its
    /// numbers computed. Nil for a question that has no solution yet.
    public var chapter: SystemDesignChapterHTML?
    /// The solution written as a story, which the reader shows in place of the chapter. Nil on a question written as a chapter
    /// (whose page then carries no story) or that has no solution yet.
    public var story: SystemDesignStory?
    /// What Interview and Learn read; nil for a question that has neither yet.
    public var dossier: SystemDesignDossier?
}

/// A system design question's `dossier.yaml`, as the build publishes it.
public struct SystemDesignDossier: Decodable, Sendable, Hashable {
    public struct Approach: Decodable, Sendable, Hashable {
        public var id: String
        public var name: String
        public var idea: String
        public var keyInsight: String
        public var strong: Bool?
        public var commonMistakes: [String]?
    }

    public var scale: [String]
    public var clarifications: [Clarification]
    public var approaches: [Approach]
    public var wrongApproaches: [WrongApproach]
    public var hints: [Hint]
    public var deepDives: [FollowUp]
    public var followUps: [FollowUp]
    public var rubric: [RubricItem]
    public var neverReveal: [String]
    public var interviewerNotes: String
    public var teaching: TeachingNotes?
    public var safeWords: [SafeWord]?
    public var referenceDesign: String?
    public var commonMistakes: [String]?
    public var vocabulary: [String]?
}

extension SystemDesignQuestion {
    /// The minutes of a 45-minute HLD interview. Requirements take the intro and clarify steps, and
    /// the deep dive gets the most, which is where a system design interview is decided. Another kind of
    /// round has its own (`DesignRound.timePlan`).
    public static let timePlan = DesignRound.hld.timePlan

    /// The question as the engine takes it: a dossier with nothing to run. A story question's comes from its written lesson,
    /// interview and practice (`SystemDesignStory.dossier`). Nil without either.
    public func interviewDossier(trackName: String? = nil) -> ProblemDossier? {
        if let story, story.hasRooms { return story.dossier(question: self, trackName: trackName) }
        guard let d = dossier else { return nil }
        let steps = d.approaches.map { a in
            SolutionStep(id: a.id, name: a.name, idea: a.idea, timeComplexity: "", spaceComplexity: "", optimal: a.strong == true,
                         keyInsight: a.keyInsight, commonBugs: a.commonMistakes ?? [])
        }
        let mistakes = (d.commonMistakes ?? []).map { "- \($0)" }.joined(separator: "\n")
        let notes = d.interviewerNotes + (mistakes.isEmpty ? "" : "\n\nMistakes candidates often make:\n\(mistakes)")
        var out = ProblemDossier(
            id: id, title: title, difficulty: difficulty.commonLevel, topics: [], statement: statement, examples: [], constraints: [],
            // The engine and the session store want a signature; nothing ever calls it.
            signature: .function(FunctionSignature(name: "design", params: [], returns: .void)),
            clarifications: d.clarifications, solutionLadder: steps, wrongApproaches: d.wrongApproaches, hints: d.hints, tests: [],
            followUps: d.followUps, timePlan: DesignRound(trackID: track).timePlan, rubric: d.rubric, neverReveal: d.neverReveal,
            vocabulary: d.vocabulary ?? [], interviewerNotes: notes, provenance: "catalog")
        out.teaching = d.teaching
        out.safeWords = d.safeWords
        out.design = DesignNotes(
            level: difficulty.rawValue, track: trackName ?? track, referenceDesign: d.referenceDesign ?? "", scale: d.scale,
            deepDives: d.deepDives, trackID: track)
        return out
    }
}

extension SystemDesignDifficulty {
    /// The three-level scale a session's record uses: expert reads as hard there.
    public var commonLevel: Difficulty {
        switch self {
        case .easy: .easy
        case .medium: .medium
        case .hard, .expert: .hard
        }
    }
}

/// A solution's five steps, each finished HTML, shown one at a time or all together.
public struct SystemDesignChapterHTML: Decodable, Sendable, Hashable {
    public struct Step: Decodable, Sendable, Hashable, Identifiable {
        public var step: Int
        public var title: String
        public var minutes: String
        public var html: String
        public var id: Int { step }

        public init(step: Int, title: String, minutes: String, html: String) {
            self.step = step; self.title = title; self.minutes = minutes; self.html = html
        }
    }

    public var steps: [Step]

    public init(steps: [Step]) { self.steps = steps }
}

// MARK: - Reading the files

extension ProblemLibrary {
    /// The listing and tracks, from the first catalog directory that has `system-design.json`.
    public func systemDesignIndex() -> SystemDesignIndex? {
        for directory in catalogDirectories {
            if let data = try? Data(contentsOf: directory.appending(path: "system-design.json")),
               let index = try? JSONDecoder().decode(SystemDesignIndex.self, from: data) {
                return index
            }
        }
        return nil
    }

    /// Whether a catalog file on this Mac holds a system design question. Its `domain` is found by a scan that stops there, near
    /// the top: parsing the whole file for it was a whole extra parse of every question opened.
    func isSystemDesignFile(_ file: URL) -> Bool {
        guard let data = try? Data(contentsOf: file), let domain = CatalogQuestion.valueRange(at: ["domain"], in: data) else { return false }
        return data[data.startIndex + domain.lowerBound ..< data.startIndex + domain.upperBound].elementsEqual(#""system-design""#.utf8)
    }

    /// One question as published. `notDownloaded` when it is listed but its file isn't on disk.
    public func systemDesignQuestion(id: String) throws -> SystemDesignQuestion {
        guard DossierInvariants.isSlug(id) else { throw ProblemLibraryError.invalidID(id) }
        guard let file = catalogFile(id: id) else {
            let listed = systemDesignIndex()?.questions.contains { $0.id == id } ?? false
            throw listed ? ProblemLibraryError.notDownloaded(id: id) : ProblemLibraryError.notFound(id: id)
        }
        do {
            return try JSONDecoder().decode(SystemDesignQuestion.self, from: Data(contentsOf: file))
        } catch {
            throw ProblemLibraryError.unreadable(file: file.lastPathComponent, reason: error.localizedDescription)
        }
    }
}
