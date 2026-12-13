import Foundation
import Testing
@testable import OpenGrindDossier

@Suite("System design: listing, filters and phases")
struct SystemDesignListingTests {
    static let listing: [SystemDesignListing] = [
        .init(id: "hld-ride-sharing", title: "Ride Sharing", knownAs: ["Uber", "Lyft"], track: "hld", category: "maps", difficulty: .hard, hasSolution: true),
        .init(id: "hld-url-shortener", title: "URL Shortener", knownAs: ["TinyURL"], track: "hld", category: "building", difficulty: .easy),
        .init(id: "hld-stock-exchange", title: "Stock Exchange", track: "hld", category: "money", difficulty: .expert),
        .init(id: "lld-parking-lot", title: "Parking Lot", track: "lld", category: "apps", difficulty: .easy),
        .init(id: "ml-churn", title: "Churn Prediction", track: "ml", category: "forecast", difficulty: .medium),
    ]

    @Test("No filter lists everything, easiest first and by title within a level")
    func order() {
        let rows = SystemDesignFilter().apply(to: Self.listing)
        #expect(rows.map(\.id) == ["lld-parking-lot", "hld-url-shortener", "ml-churn", "hld-ride-sharing", "hld-stock-exchange"])
        #expect(!SystemDesignFilter().isFiltering)
    }

    @Test("Expert is a level of its own, and levels combine")
    func levels() {
        #expect(SystemDesignFilter(difficulties: [.expert]).apply(to: Self.listing).map(\.id) == ["hld-stock-exchange"])
        #expect(SystemDesignFilter(difficulties: [.hard, .expert]).apply(to: Self.listing).count == 2)
        #expect(SystemDesignDifficulty.allCases.map(\.title) == ["Easy", "Medium", "Hard", "Expert"])
    }

    @Test("A track narrows, and works with a level")
    func tracks() {
        #expect(SystemDesignFilter(track: "hld").apply(to: Self.listing).count == 3)
        #expect(SystemDesignFilter(track: "hld", difficulties: [.easy]).apply(to: Self.listing).map(\.id) == ["hld-url-shortener"])
        #expect(SystemDesignFilter(track: "genai").apply(to: Self.listing).isEmpty)
    }

    @Test("Search matches the title and the other names, ignoring case and accents, every word")
    func search() {
        #expect(SystemDesignFilter(search: "uber").apply(to: Self.listing).map(\.id) == ["hld-ride-sharing"])
        #expect(SystemDesignFilter(search: "TINY").apply(to: Self.listing).map(\.id) == ["hld-url-shortener"])
        #expect(SystemDesignFilter(search: "stock exch").apply(to: Self.listing).map(\.id) == ["hld-stock-exchange"])
        #expect(SystemDesignFilter(search: "stock uber").apply(to: Self.listing).isEmpty)
        #expect(SystemDesignFilter(search: "  ").apply(to: Self.listing).count == 5)
        #expect(SystemDesignFilter(search: "  ").isFiltering == false)
    }

    @Test("Tracks are shown in the order of the catalog, an unknown one last", .enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first"))
    func trackOrder() {
        let tracks = ["mobile", "xyz", "hld", "ml"].reduce(into: [String: SystemDesignIndex.Track]()) { $0[$1] = .init(name: $1.uppercased(), categories: [:]) }
        let index = SystemDesignIndex(tracks: tracks, questions: [])
        #expect(index.orderedTracks.map(\.id) == ["hld", "ml", "mobile", "xyz"])
        #expect(index.trackName("hld") == "HLD" && index.trackName("none") == "none")
    }
}

/// The six solutions in the built catalog (`scripts/bundle-catalog.sh` writes `build/catalog`).
@Suite("System design: the built catalog")
struct BuiltSystemDesignTests {
    static var library: ProblemLibrary { BuiltCatalog.library() }
    static var available: Bool {
        TestInputs.need(FileManager.default.fileExists(atPath: BuiltCatalog.directory.appending(path: "system-design.json").path),
                        "the built catalog", run: "mac/scripts/bundle-catalog.sh")
    }

    @Test("The listing has every question, four levels, and the tracks", .enabled(if: BuiltSystemDesignTests.available))
    func listing() throws {
        let index = try #require(Self.library.systemDesignIndex())
        #expect(index.questions.count >= 436)
        #expect(index.questions.filter(\.hasSolution).count >= 6)
        #expect(Set(index.questions.map(\.difficulty)) == Set(SystemDesignDifficulty.allCases))
        #expect(index.orderedTracks.first?.id == "hld")
        for q in index.questions { #expect(index.tracks[q.track]?.categories[q.category] != nil, "\(q.id) has an unknown category") }
        #expect(Set(index.questions.map(\.id)).count == index.questions.count)
    }

    @Test("Every solution is a finished page: its steps in order, no placeholder left, nothing that loads", .enabled(if: BuiltSystemDesignTests.available))
    func solutions() throws {
        let index = try #require(Self.library.systemDesignIndex())
        // Build questions share the listing but are pages of their own, tested in the Build suites.
        for listing in index.questions where listing.hasSolution && listing.track != "lld" {
            let q = try Self.library.systemDesignQuestion(id: listing.id)
            let chapter = try #require(q.chapter, "\(listing.id) lists a solution but has no chapter")
            // Five steps, or more for a question written as a story: its question, its steps and what follows them.
            let steps = chapter.steps.map(\.step)
            #expect(steps.count >= 5, "\(listing.id) has \(steps.count) steps")
            #expect(steps == Array(1..<(steps.count + 1)), "\(listing.id)'s steps run \(steps)")
            let html = chapter.steps.map(\.html).joined()
            #expect(!html.contains("{{"), "\(listing.id) has an unreplaced number")
            // A story's pictures may be drawn by hand, as class "sd sketch".
            #expect(html.contains("<svg class=\"sd"), "\(listing.id) has no figure")
            #expect(!html.contains("<script") && !html.contains(" src="))
        }
    }

    @Test("A question without a solution opens with its statement alone", .enabled(if: BuiltSystemDesignTests.available))
    func statementOnly() throws {
        let index = try #require(Self.library.systemDesignIndex())
        let listing = try #require(index.questions.first { !$0.hasSolution })
        let q = try Self.library.systemDesignQuestion(id: listing.id)
        #expect(q.chapter == nil && !q.statement.isEmpty)
        #expect(throws: ProblemLibraryError.self) { try Self.library.systemDesignQuestion(id: "no-such-question") }
    }
}

@Suite("System design: Interview and Learn")
struct SystemDesignRoomTests {
    static let json = #"""
    {"id":"hld-sample","title":"Sample","track":"hld","category":"x","difficulty":"expert","statement":"Design it.","domain":"system-design",
     "dossier":{"scale":["A million a day."],"clarifications":[{"question":"q","answer":"a","volunteer":false}],
      "approaches":[{"id":"a","name":"Simple","idea":"i","keyInsight":"k"},{"id":"b","name":"Strong","idea":"i","keyInsight":"k","strong":true,"commonMistakes":["m"]}],
      "wrongApproaches":[{"id":"w","idea":"i","whyWrong":"y","counterexample":"c","probe":"p"}],
      "hints":[{"level":1,"text":"t","when":"w"}],"deepDives":[{"question":"q","goodAnswer":"g"}],"followUps":[{"question":"q","goodAnswer":"g"}],
      "rubric":[{"dimension":"deepDive","strong":"s","weak":"w"}],"neverReveal":["secret"],"interviewerNotes":"notes",
      "teaching":{"intuition":"i"},"referenceDesign":"the design","commonMistakes":["forgot"],"vocabulary":["cache"]}}
    """#

    @Test("A question's dossier becomes one the engine can run: nothing to run, level kept")
    func conversion() throws {
        let question = try JSONDecoder().decode(SystemDesignQuestion.self, from: Data(Self.json.utf8))
        let dossier = try #require(question.interviewDossier(trackName: "High-level design"))
        #expect(dossier.isDesign && dossier.format == .systemDesign)
        #expect(dossier.tests.isEmpty && dossier.examples.isEmpty)
        #expect(dossier.difficulty == .hard, "a session's record has three levels")
        #expect(dossier.design?.level == "expert")
        #expect(dossier.design?.track == "High-level design")
        #expect(dossier.solutionLadder.filter(\.optimal).map(\.id) == ["b"])
        #expect(dossier.interviewerNotes.contains("forgot"))
        #expect(dossier.timePlan.total == 45)
        #expect(dossier.teaching?.intuition == "i")
    }

    @Test("A question with no dossier has no rooms")
    func none() throws {
        let plain = #"{"id":"hld-a","title":"A","track":"hld","category":"x","difficulty":"easy","statement":"s"}"#
        let question = try JSONDecoder().decode(SystemDesignQuestion.self, from: Data(plain.utf8))
        #expect(question.interviewDossier() == nil)
        #expect(!SystemDesignListing(id: "a", title: "A", track: "hld", category: "x", difficulty: .easy, modes: ["practice"]).hasRooms)
        #expect(SystemDesignListing(id: "a", title: "A", track: "hld", category: "x", difficulty: .easy, modes: ["practice", "learn", "interview"]).hasRooms)
        #expect(!SystemDesignListing(id: "a", title: "A", track: "hld", category: "x", difficulty: .easy).hasRooms, "an older listing")
    }

    @Test("The library loads a system design question the way it loads any other")
    func library() throws {
        let root = FileManager.default.temporaryDirectory.appending(path: "sd-\(UUID().uuidString)")
        defer { try? FileManager.default.removeItem(at: root) }
        try FileManager.default.createDirectory(at: root.appending(path: "q"), withIntermediateDirectories: true)
        try Data(Self.json.utf8).write(to: root.appending(path: "q/hld-sample.json"))
        let library = ProblemLibrary(catalogDirectories: [root])
        #expect(try library.load(id: "hld-sample").isDesign)
    }
}
