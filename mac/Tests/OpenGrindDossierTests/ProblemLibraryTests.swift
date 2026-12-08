import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindDossier

@Suite("Problem library")
struct ProblemLibraryTests {
    /// A fresh catalog directory under the system temp folder, removed afterwards.
    private func withLibrary(_ body: (ProblemLibrary, URL) throws -> Void) throws {
        let root = FileManager.default.temporaryDirectory.appending(path: "opengrind-library-\(UUID().uuidString)")
        let catalog = root.appending(path: "catalog")
        try FileManager.default.createDirectory(at: catalog, withIntermediateDirectories: true)
        defer { try? FileManager.default.removeItem(at: root) }
        try body(ProblemLibrary(catalogDirectories: [catalog]), catalog)
    }

    @Test("the first catalog directory with a file wins; the bundle fills in the rest")
    func catalogDirectoryOrder() throws {
        let root = FileManager.default.temporaryDirectory.appending(path: "opengrind-library-\(UUID().uuidString)")
        defer { try? FileManager.default.removeItem(at: root) }
        let downloaded = root.appending(path: "downloaded")
        let bundled = root.appending(path: "bundled")
        try CatalogFixtures.write(
            [CatalogFixtures.question(id: "add-up", title: "Add Up"), CatalogFixtures.question(id: "add-more", title: "Add More", difficulty: "hard")],
            to: bundled)
        // The download cache has a newer index and add-up's file; add-more hasn't been opened yet.
        try CatalogFixtures.write(
            [
                CatalogFixtures.question(id: "add-up", title: "Add Up (new)"),
                CatalogFixtures.Question(id: "add-more", title: "Add More", difficulty: "hard", file: nil),
            ],
            to: downloaded)
        let library = ProblemLibrary(catalogDirectories: [downloaded, bundled])

        #expect(library.list().problems.map(\.title) == ["Add Up (new)", "Add More"])
        #expect(try library.load(id: "add-up").title == "Add Up (new)")
        #expect(try library.load(id: "add-more").title == "Add More")
        #expect(library.catalogFile(id: "add-more")?.deletingLastPathComponent().deletingLastPathComponent().lastPathComponent == "bundled")
        #expect(throws: ProblemLibraryError.notFound(id: "missing")) { try library.load(id: "missing") }
    }

    @Test("a question listed without its file says it hasn't been downloaded")
    func listedButNotDownloaded() throws {
        try withLibrary { library, catalog in
            try CatalogFixtures.write(
                [CatalogFixtures.question(id: "add-up", title: "Add Up"), CatalogFixtures.Question(id: "add-more", title: "Add More", file: nil)],
                to: catalog)
            #expect(library.list().problems.map(\.id) == ["add-more", "add-up"], "both are listed")
            #expect(try library.load(id: "add-up").title == "Add Up")
            #expect(throws: ProblemLibraryError.notDownloaded(id: "add-more")) { try library.load(id: "add-more") }
            #expect(throws: ProblemLibraryError.notDownloaded(id: "add-more")) { try library.catalogQuestion(id: "add-more") }
            #expect(throws: ProblemLibraryError.notFound(id: "missing")) { try library.catalogQuestion(id: "missing") }
            #expect(ProblemLibraryError.notDownloaded(id: "add-more").errorDescription
                == "This question hasn't been downloaded yet. Connect to the internet to open it.")
        }
    }

    /// The app ships the catalog's small files and no question: each downloads when first
    /// opened. The listing is still whole.
    @Test("the bundle lists every question and holds none of their files", .enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first"))
    func bundleHasNoQuestions() async throws {
        let bundled = try #require(ProblemLibrary.bundledCatalogDirectory, "run scripts/bundle-catalog.sh first")
        #expect(!FileManager.default.fileExists(atPath: bundled.appending(path: "q").path))
        for name in ["manifest.json", "index.json", "topics.json", "companies.json", "lists.json"] {
            #expect(FileManager.default.fileExists(atPath: bundled.appending(path: name).path), "\(name)")
        }
        let library = ProblemLibrary(catalogDirectories: [bundled])
        let listed = library.list().problems.map(\.id).sorted()
        #expect(listed == BuiltCatalog.library().list().problems.map(\.id).sorted())
        #expect(Set(Self.bundledIDs).isSubset(of: listed))
        // Each load reads the whole listing to tell "not downloaded" from "not found", so the ids are spread over the cores.
        let lanes = max(1, ProcessInfo.processInfo.activeProcessorCount)
        await withTaskGroup(of: Void.self) { group in
            for lane in 0..<lanes {
                group.addTask {
                    for id in listed.enumerated().filter({ $0.offset % lanes == lane }).map(\.element) {
                        #expect(throws: ProblemLibraryError.notDownloaded(id: id)) { try library.load(id: id) }
                    }
                }
            }
        }
        // The manifest still names every question's file, so a download can be checked.
        let manifest = try String(decoding: Data(contentsOf: bundled.appending(path: "manifest.json")), as: UTF8.self)
        for id in listed { #expect(manifest.contains("\"q/\(id).json\"")) }
    }

    @Test("a Reported catalog question lists but doesn't load as a dossier")
    func reportedCatalogQuestion() throws {
        try withLibrary { library, catalog in
            var reported = CatalogFixtures.question(id: "rumoured", title: "Rumoured")
            reported.status = "reported"
            reported.file = #"{"id": "rumoured", "title": "Rumoured", "summary": "", "difficulty": "easy", "topics": {"primary": "arrays"}, "status": "reported", "stub": true}"#
            try CatalogFixtures.write([reported], to: catalog)
            #expect(library.list().problems.map(\.id) == ["rumoured"])
            #expect(try library.catalogQuestion(id: "rumoured").isPlayable == false)
            #expect(throws: ProblemLibraryError.self) { try library.load(id: "rumoured") }
        }
    }

    @Test("ids that aren't slugs are refused, so nothing escapes the directory")
    func invalidIDs() throws {
        try withLibrary { library, _ in
            #expect(throws: ProblemLibraryError.invalidID("../escape")) { try library.load(id: "../escape") }
            #expect(throws: ProblemLibraryError.invalidID("../escape")) { try library.catalogQuestion(id: "../escape") }
        }
    }

    @Test("slugs", arguments: [
        ("Two Sum II", "two-sum-ii"), ("  LRU   cache!! ", "lru-cache"), ("Naïve Café", "naive-cafe"),
        ("k-th largest (stream)", "k-th-largest-stream"), ("日本", ""), ("closest-pair-sum", "closest-pair-sum"),
    ])
    func slugs(text: String, slug: String) {
        #expect(ProblemLibrary.slug(text) == slug)
    }

    static let bundledIDs = [
        "best-time-to-buy-and-sell-stock", "coin-change", "coin-change-ii", "container-with-most-water",
        "kth-largest-element-in-a-stream", "trapping-rain-water",
    ]

    /// Runs on the built catalog (`scripts/bundle-catalog.sh` writes it to `build/catalog`): each
    /// question must convert to a dossier and pass the static invariants.
    @Test("every catalog question loads and has no invariant errors", .enabled(if: BuiltCatalog.exists, "run mac/scripts/bundle-catalog.sh first"))
    func bundledDossiers() async throws {
        #expect(FileManager.default.fileExists(atPath: BuiltCatalog.directory.appending(path: "index.json").path),
                "run scripts/bundle-catalog.sh first")
        let library = BuiltCatalog.library()
        let listing = library.list()
        #expect(Set(Self.bundledIDs).isSubset(of: listing.problems.map(\.id)))
        let found = try await BuiltCatalog.eachDossier(hiddenTests: true) { (id: $0.id, errors: CatalogSafety.issues(for: $0, rule: .invariants)) }
        for (id, errors) in found {
            #expect(errors.isEmpty, "\(id): \(errors)")
        }
    }
}
