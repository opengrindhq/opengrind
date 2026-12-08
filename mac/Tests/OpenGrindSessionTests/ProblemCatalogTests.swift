import Foundation
import OpenGrindCore
import OpenGrindDossier
import Testing
@testable import OpenGrindSession

@Suite("Problem catalog")
struct ProblemCatalogTests {
    /// Five problems shaped like the bundled set, listed in a temporary catalog folder. Only coin-change has its file.
    static let listings: [CatalogFixtures.Listing] = [
        .init(id: "best-time-to-buy-and-sell-stock", title: "Best Time to Buy and Sell Stock", difficulty: .easy, primary: "arrays/running-minimum"),
        .init(id: "kth-largest-element-in-a-stream", title: "Kth Largest Element in a Stream", difficulty: .easy, primary: "heap/design"),
        .init(id: "trapping-rain-water", title: "Trapping Rain Water", difficulty: .hard, primary: "two-pointers/monotonic-stack"),
        .init(id: "coin-change", title: "Coin Change", difficulty: .medium, primary: "dynamic-programming/coins"),
        .init(id: "coin-change-ii", title: "Coin Change II", difficulty: .medium, primary: "dynamic-programming/coins"),
    ]

    static func catalog(_ listings: [CatalogFixtures.Listing] = listings) throws -> (ProblemCatalog, TemporaryDirectory) {
        let temp = TemporaryDirectory()
        let directory = temp.url.appending(path: "catalog")
        try CatalogFixtures.writeIndex(listings, to: directory)
        try CatalogFixtures.writeQuestionFile(id: "coin-change", title: "Coin Change", to: directory)
        return (ProblemCatalog(library: ProblemLibrary(catalogDirectories: [directory])), temp)
    }

    /// The whole built catalog, questions included.
    static func bundled() throws -> (ProblemCatalog, TemporaryDirectory) {
        let temp = TemporaryDirectory()
        try #require(FileManager.default.fileExists(atPath: BuiltCatalog.directory.appending(path: "index.json").path),
                     "run scripts/bundle-catalog.sh first")
        return (ProblemCatalog(library: ProblemLibrary(catalogDirectories: [BuiltCatalog.directory])), temp)
    }

    @Test func listsSummariesInLibraryOrder() throws {
        let (catalog, _) = try Self.catalog()
        #expect(catalog.entries.map(\.id) == [
            "best-time-to-buy-and-sell-stock", "kth-largest-element-in-a-stream", "coin-change", "coin-change-ii",
            "trapping-rain-water",
        ])
        let stock = try #require(catalog.entry(id: "best-time-to-buy-and-sell-stock"))
        #expect(stock.difficulty == .easy)
        #expect(stock.topics == ["arrays/running-minimum"])
        #expect(stock.status == "verified")
        #expect(stock.isPlayable)
    }

    @Test(.enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first")) func catalogEntriesComeFromTheIndex() throws {
        let (catalog, _) = try Self.bundled()
        #expect(catalog.entries.count == BuiltCatalog.questionCount)
        let coins = try #require(catalog.entry(id: "coin-change"))
        let index = try #require(catalog.library.catalogIndex()?.questions.first { $0.id == "coin-change" })
        #expect(coins.title == index.title)
        #expect(coins.summary == index.summary && !coins.summary.isEmpty)
        #expect(coins.status == index.status)
        #expect(coins.topics == index.topics.all)
        #expect(coins.primaryGroup == index.topics.primary.split(separator: "/").first.map(String.init))
        #expect(coins.isPlayable)
        // Difficulty, then title.
        let order = Dictionary(uniqueKeysWithValues: Difficulty.allCases.enumerated().map { ($1, $0) })
        let keys = catalog.entries.map { (order[$0.difficulty]!, $0.title.lowercased()) }
        #expect(zip(keys, keys.dropFirst()).allSatisfy { $0 <= $1 })
    }

    @Test func aReportedQuestionListsButIsNotPlayable() throws {
        let temp = TemporaryDirectory()
        let catalogDirectory = temp.url.appending(path: "catalog")
        try CatalogFixtures.writeIndex([
            CatalogFixtures.Listing(
                id: "rumoured", title: "Rumoured", summary: "Someone was asked it.", knownAs: ["Whispers"], difficulty: .medium,
                primary: "graphs/bfs", also: ["arrays"], status: "reported", related: [("coin-change", "same-pattern")]),
        ], to: catalogDirectory)
        let catalog = ProblemCatalog(library: ProblemLibrary(catalogDirectories: [catalogDirectory]))
        let entry = try #require(catalog.entry(id: "rumoured"))
        #expect(!entry.isPlayable)
        #expect(entry.status == "reported")
        #expect(entry.knownAs == ["Whispers"])
        #expect(entry.related.map(\.id) == ["coin-change"])
        #expect(entry.topics == ["graphs/bfs", "arrays"])
        #expect(entry.primaryGroup == "graphs")
        #expect(throws: ProblemLibraryError.notDownloaded(id: "rumoured"), "listed, its file not on disk") {
            try catalog.dossier(id: "rumoured")
        }
    }

    /// What a random pick may land on while offline.
    @Test(.enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first")) func onlyDownloadedQuestionsAreOnDisk() throws {
        let temp = TemporaryDirectory()
        let bundled = try #require(ProblemLibrary.bundledCatalogDirectory, "run scripts/bundle-catalog.sh first")
        let cache = temp.url.appending(path: "catalog")
        try FileManager.default.createDirectory(at: cache.appending(path: "q"), withIntermediateDirectories: true)
        try FileManager.default.copyItem(
            at: BuiltCatalog.directory.appending(path: "q/coin-change.json"), to: cache.appending(path: "q/coin-change.json"))
        let catalog = ProblemCatalog(library: ProblemLibrary(catalogDirectories: [cache, bundled]))

        #expect(catalog.entries.count == BuiltCatalog.questionCount, "the bundle lists every question")
        #expect(catalog.entries.filter { catalog.isOnDisk(id: $0.id) }.map(\.id) == ["coin-change"])
        #expect(!catalog.isOnDisk(id: "not-a-question"))
        #expect(try catalog.dossier(id: "coin-change").id == "coin-change")
    }

    @Test func filtersByDifficulty() throws {
        let (catalog, _) = try Self.catalog()
        #expect(catalog.entries(matching: .all).count == 5)
        #expect(catalog.entries(matching: ProblemFilter(difficulties: [.medium])).map(\.id) == ["coin-change", "coin-change-ii"])
        #expect(catalog.entries(matching: ProblemFilter(difficulties: [.medium, .hard])).count == 3)
    }

    @Test func searchesTitlesIDsOtherNamesAndTopics() throws {
        let (catalog, _) = try Self.catalog()
        func ids(_ search: String) -> [String] { catalog.entries(matching: ProblemFilter(search: search)).map(\.id) }
        #expect(ids("rain") == ["trapping-rain-water"])
        #expect(ids("heap") == ["kth-largest-element-in-a-stream"])
        #expect(ids("COIN dynamic") == ["coin-change", "coin-change-ii"], "every word must match, any case")
        #expect(ids("coin ii") == ["coin-change-ii"])
        #expect(ids("change-ii") == ["coin-change-ii"], "the id matches too")
        #expect(ids("   ").count == 5)
        #expect(ids("graph").isEmpty)

        // Catalog topic ids match by their words; other names match too.
        let temp = TemporaryDirectory()
        let directory = temp.url.appending(path: "catalog")
        try CatalogFixtures.writeIndex([
            CatalogFixtures.Listing(id: "add-up", title: "Add Up", knownAs: ["Sum of Two"], primary: "math/running-total"),
        ], to: directory)
        let other = ProblemCatalog(library: ProblemLibrary(catalogDirectories: [directory]))
        #expect(other.entries(matching: ProblemFilter(search: "sum two")).map(\.id) == ["add-up"])
        #expect(other.entries(matching: ProblemFilter(search: "running total")).map(\.id) == ["add-up"])
        #expect(other.entries(matching: ProblemFilter(search: "naïve")).isEmpty)
    }

    @Test func filtersByPractice() throws {
        let (catalog, _) = try Self.catalog()
        let practiced: Set<String> = ["coin-change", "trapping-rain-water"]
        #expect(catalog.entries(matching: ProblemFilter(practiced: true), practiced: practiced).map(\.id)
            == ["coin-change", "trapping-rain-water"])
        #expect(catalog.entries(matching: ProblemFilter(practiced: false), practiced: practiced).count == 3)
    }

    @Test func randomPickIsDeterministicWithASeedAndStaysInTheFilter() throws {
        let (catalog, _) = try Self.catalog()
        let filter = ProblemFilter(difficulties: [.medium, .hard])
        let allowed = Set(catalog.entries(matching: filter).map(\.id))
        var picked = Set<String>()
        for seed in UInt64(0)..<64 {
            var a = SeededRandomNumberGenerator(seed: seed)
            var b = SeededRandomNumberGenerator(seed: seed)
            let first = try #require(catalog.randomPick(matching: filter, using: &a))
            let second = try #require(catalog.randomPick(matching: filter, using: &b))
            #expect(first.id == second.id, "same seed, same problem")
            #expect(allowed.contains(first.id))
            picked.insert(first.id)
        }
        #expect(picked == allowed, "every matching problem can come up")
        var generator = SeededRandomNumberGenerator(seed: 7)
        #expect(catalog.randomPick(matching: ProblemFilter(search: "netflix"), using: &generator) == nil)
        #expect(catalog.randomPick(matching: .all) != nil)
    }

    @Test func randomPickDoesNotDependOnListingOrder() throws {
        let (catalog, temp) = try Self.catalog()
        // The same problems, listed in the opposite order in another folder.
        let (reordered, other) = try Self.catalog(Self.listings.reversed())
        for seed in UInt64(0)..<16 {
            var a = SeededRandomNumberGenerator(seed: seed)
            var b = SeededRandomNumberGenerator(seed: seed)
            #expect(catalog.randomPick(matching: .all, using: &a)?.id == reordered.randomPick(matching: .all, using: &b)?.id)
        }
        withExtendedLifetime((temp, other)) {}
    }

    @Test func givesDossiersAndStarterCode() throws {
        // Dossiers are read when asked for, so the catalog folder must outlive the catalog's use.
        let (catalog, temp) = try Self.catalog()
        defer { withExtendedLifetime(temp) {} }
        #expect(try catalog.dossier(id: "coin-change").title == "Coin Change")
        #expect(throws: ProblemLibraryError.notFound(id: "nope")) { try catalog.dossier(id: "nope") }
        let python = try catalog.starterCode(for: "coin-change", language: .python)
        #expect(python.contains("def add_up("))
        let java = try catalog.starterCode(for: "coin-change", language: .java)
        #expect(java.contains("addUp"))
    }

    @Test(.enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first")) func aCatalogQuestionsStarterCodeFollowsItsSignature() throws {
        let (catalog, temp) = try Self.bundled()
        defer { withExtendedLifetime(temp) {} }
        #expect(try catalog.starterCode(for: "coin-change", language: .python).contains("def coin_change(coins"))
        #expect(try catalog.starterCode(for: "coin-change", language: .java).contains("coinChange(int[] coins, int amount)"))
        #expect(try catalog.starterCode(for: "kth-largest-element-in-a-stream", language: .python).contains("class KthLargest"))
    }

    @Test func reloadPicksUpNewProblems() throws {
        let (catalog, temp) = try Self.catalog()
        defer { withExtendedLifetime(temp) {} }
        var copy = catalog
        try CatalogFixtures.writeIndex(Self.listings + [.init(id: "two-sum", title: "Two Sum")], to: temp.url.appending(path: "catalog"))
        #expect(copy.entries.count == 5)
        copy.reload()
        #expect(copy.entries.count == 6)
        #expect(copy.entries(matching: ProblemFilter(search: "two sum")).map(\.id) == ["two-sum"])
    }

    // MARK: - Modes

    @Test func modesComeFromTheIndexAndPracticeIsNeverMissing() {
        // An older index has no list: every room.
        #expect(CatalogEntry.modes(from: nil) == Set(SessionKind.allCases))
        #expect(CatalogEntry.modes(from: ["practice"]) == [.practice])
        #expect(CatalogEntry.modes(from: ["practice", "learn"]) == [.practice, .learn])
        // A list that forgets practice, or names a room this build doesn't know, still opens in practice.
        #expect(CatalogEntry.modes(from: ["learn", "tour"]) == [.practice, .learn])
        #expect(CatalogEntry.modes(from: []) == [.practice])
    }

    @Test func aQuestionOffersOnlyItsRooms() {
        func entry(_ status: String, _ modes: [String]?) -> CatalogEntry {
            CatalogEntry(id: "q", title: "Q", difficulty: .easy, topics: ["arrays/scanning"], status: status,
                         modes: CatalogEntry.modes(from: modes))
        }
        let core = entry("verified", ["practice"])
        #expect(core.supports(.practice) && !core.supports(.learn) && !core.supports(.interview))
        let full = entry("verified", ["practice", "learn", "interview"])
        #expect(SessionKind.allCases.allSatisfy(full.supports))
        // A Reported question has no room at all, whatever its list says.
        let reported = entry("reported", ["practice", "learn", "interview"])
        #expect(!SessionKind.allCases.contains(where: reported.supports))
    }

    @Test func theIndexReadsWithAndWithoutModes() throws {
        let json = #"""
        {"questions": [
          {"id": "a", "title": "A", "summary": "s", "domain": "dsa", "difficulty": "easy",
           "topics": {"primary": "arrays/scanning"}, "status": "verified", "modes": ["practice"]},
          {"id": "b", "title": "B", "summary": "s", "domain": "dsa", "difficulty": "easy",
           "topics": {"primary": "arrays/scanning"}, "status": "verified"}
        ]}
        """#
        let index = try JSONDecoder().decode(CatalogIndex.self, from: Data(json.utf8))
        #expect(index.questions.map(\.modes) == [["practice"], nil])
    }
}
