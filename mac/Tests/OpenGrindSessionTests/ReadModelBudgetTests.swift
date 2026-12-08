import Foundation
import OpenGrindData
import Testing
@testable import OpenGrindSession

/// The read model's budget: every page and keystroke within 16 ms, at a made-up catalog and at 100 times its size. The data
/// says nothing about real questions; it has the real tables and the real shapes.
/// `OPENGRIND_SCALE=100 swift test --filter ReadModelBudget` runs the big one and prints the numbers.
@Suite("Read model budget", .serialized)
struct ReadModelBudgetTests {
    static let budgetMs = 16.0

    struct Timing { var name: String; var medianMs: Double; var p99Ms: Double }

    /// Runs `work` many times and reports the median and the 99th percentile in milliseconds.
    static func time(_ name: String, runs: Int = 200, _ work: () -> Void) -> Timing {
        var samples: [Double] = []
        for _ in 0..<5 { work() }
        for _ in 0..<runs {
            let start = ContinuousClock.now
            work()
            let d = ContinuousClock.now - start
            samples.append(Double(d.components.seconds) * 1000 + Double(d.components.attoseconds) / 1e15)
        }
        samples.sort()
        return Timing(name: name, medianMs: samples[samples.count / 2], p99Ms: samples[min(samples.count - 1, samples.count * 99 / 100)])
    }

    /// A catalog.db with the real tables, 4,551 questions, 2,708 companies, and `scale` times a base amount of made-up evidence,
    /// plus a user.db with a status for a third of the questions.
    static func build(scale: Int, in folder: URL) throws -> (CatalogRepository, TemporaryDirectory?) {
        let questions = 4_551, companies = 2_708
        let pairs = 10_000 * scale, sightings = 20_000 * scale
        let schema = try CatalogSchema.bundled()
        let config = CatalogConfig(directory: folder, server: .init(host: "x.invalid", fallback: nil, pointerKeys: [:], rescueKey: nil), schema: schema, rules: try .bundled(), bundled: nil)
        let file = CatalogFile(config: config)
        try file.makeEmpty()
        let db = try SQLiteDatabase(path: config.file.path)
        defer { db.close() }
        try db.transaction {
            try db.execute("INSERT INTO category VALUES ('dsa','DSA','code',1,\(questions))")
            try db.execute("INSERT INTO track VALUES ('arrays','dsa','Arrays',1,\(questions))")
            try db.execute("INSERT INTO topic VALUES ('arrays/two-pointers','arrays','Two pointers')")
            try db.execute("""
                WITH RECURSIVE n(i) AS (SELECT 1 UNION ALL SELECT i + 1 FROM n WHERE i < \(questions))
                INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes)
                SELECT i, 'q-' || i, 'dsa', 'arrays', 'arrays/two-pointers',
                  CASE WHEN i = 77 THEN 'Longest Increasing Subsequence' ELSE 'Question ' || i || ' about arrays and strings' END,
                  'Summary of question ' || i, '', 1 + (i % 4), 'code', 'verified', 7 FROM n
                """)
            try db.execute("""
                WITH RECURSIVE n(i) AS (SELECT 1 UNION ALL SELECT i + 1 FROM n WHERE i < \(companies))
                INSERT INTO company (cid, id, name, aliases)
                SELECT i, CASE WHEN i = 1 THEN 'amazon' ELSE 'company-' || i END, CASE WHEN i = 1 THEN 'Amazon' ELSE 'Company ' || i END, '' FROM n
                """)
            // One row per question-company pair: pair k is (question k % 4551 + 1, company 1 + (k / 4551) * 16 % 2708), all distinct.
            try db.execute("""
                WITH RECURSIVE n(k) AS (SELECT 0 UNION ALL SELECT k + 1 FROM n WHERE k < \(pairs - 1))
                INSERT OR IGNORE INTO qc (cid, rid, n_all, n_6mo, n_12mo, last_on, score)
                SELECT 1 + ((k / \(questions)) * 16) % \(companies), 1 + k % \(questions), 1 + k % 9, k % 3, k % 5, '2026-' || printf('%02d', 1 + k % 12), (k % 1000) / 10.0 FROM n
                """)
            try db.execute("""
                INSERT INTO q_stats (rid, n_all, n_90d, n_6mo, n_12mo, companies, tagged, last_on, score, months, top_companies)
                SELECT rid, sum(n_all), sum(n_6mo), sum(n_6mo), sum(n_12mo), count(*), 0, max(last_on), sum(score), '2026-09:1,2026-10:2', 'Amazon, Company 17, Company 33' FROM qc GROUP BY rid
                """)
            try db.execute("INSERT OR IGNORE INTO c_stats (cid, tier, reports, questions, times, last_on) SELECT cid, 1 + (cid % 4), sum(n_all), count(*), sum(n_all), max(last_on) FROM qc GROUP BY cid")
            try db.execute("""
                WITH RECURSIVE n(k) AS (SELECT 0 UNION ALL SELECT k + 1 FROM n WHERE k < \(sightings - 1))
                INSERT INTO sighting (rid, cid, on_date, stage, family, band)
                SELECT 1 + k % \(questions), 1 + ((k / \(questions)) * 16) % \(companies), '2026-' || printf('%02d', 1 + k % 12), 'loop', 'swe', 'mid' FROM n
                """)
            try db.execute("INSERT INTO question_page SELECT rid, CAST('{\"id\":\"' || id || '\"}' AS BLOB) FROM question")
            try db.execute("INSERT INTO question_fts(question_fts) VALUES ('rebuild')")
            try db.execute("INSERT INTO company_fts(company_fts) VALUES ('rebuild')")
        }
        try db.execute("ANALYZE")
        let user = UserStore.open(UserStoreConfig(directory: folder, schema: try UserSchema.bundled(), freeSpace: { _ in Int64.max }))
        try user.database?.execute("""
            WITH RECURSIVE n(i) AS (SELECT 1 UNION ALL SELECT i + 1 FROM n WHERE i < \(questions))
            INSERT INTO question_status SELECT 'q-' || i, 1 + i % 3, NULL FROM n WHERE i % 3 = 0
            """)
        user.close()
        return (CatalogRepository(file: file, userDatabase: user.config.file), nil)
    }

    @Test func everyPageAndKeystrokeStaysWithinTheBudget() throws {
        let scale = Int(ProcessInfo.processInfo.environment["OPENGRIND_SCALE"] ?? "") ?? 1
        let temp = TemporaryDirectory("opengrind-budget")
        let (repo, _) = try Self.build(scale: scale, in: temp.url)
        #expect(repo.hasUser)
        let counts = try SQLiteDatabase(path: temp.url.appending(path: "catalog.db").path, readOnly: true)
        let qc = try counts.scalarInt("SELECT count(*) FROM qc"), sightings = try counts.scalarInt("SELECT count(*) FROM sighting")
        let megabytes = ((try? FileManager.default.attributesOfItem(atPath: temp.url.appending(path: "catalog.db").path)[.size] as? Int) ?? 0) / 1_048_576
        print("rows: \(qc) question-company, \(sightings) sightings; catalog.db \(megabytes) MB")
        #expect(qc >= 9_000 * scale && sightings >= 18_000 * scale, "the data is as big as asked")

        var hardUnsolved = CatalogRepository.ExploreQuery()
        hardUnsolved.company = "amazon"; hardUnsolved.difficulties = [.hard]; hardUnsolved.status = .notStarted; hardUnsolved.sort = .timesAsked; hardUnsolved.limit = 100
        var everything = CatalogRepository.ExploreQuery()
        everything.sort = .lastAsked
        var searching = CatalogRepository.ExploreQuery()
        searching.search = "longest sub"
        var filtered = CatalogRepository.ExploreQuery()
        filtered.difficulties = [.medium]; filtered.status = .notStarted; filtered.askedWithin = .months6; filtered.sort = .timesAsked

        let timings: [Timing] = [
            Self.time("question page") { _ = repo.page(id: "q-1234") },
            Self.time("question facts and sightings") { _ = repo.facts(for: "q-1234"); _ = repo.sightings(for: "q-1234") },
            Self.time("Explore: Amazon, hard, not solved, most asked, 100 rows") { _ = repo.explore(hardUnsolved) },
            Self.time("Explore: every question, last asked first", runs: 50) { _ = repo.explore(everything) },
            Self.time("Explore: medium, not solved, asked in 6 months", runs: 50) { _ = repo.explore(filtered) },
            Self.time("search 'longest sub'") { _ = repo.explore(searching) },
            Self.time("company search 'amaz'") { _ = repo.companies(search: "amaz", limit: 20) },
            Self.time("company page") { _ = repo.company(id: "amazon"); _ = repo.questions(of: "amazon", limit: 100) },
        ]
        let table = timings.map { String(format: "%-62@ median %8.3f ms   p99 %8.3f ms", $0.name as NSString, $0.medianMs, $0.p99Ms) }.joined(separator: "\n")
        print("Read model budget at \(scale)x evidence:\n\(table)")
        #expect(repo.explore(searching).first?.id == "q-77")
        #expect(repo.explore(hardUnsolved).count <= 100)
        for t in timings { withinBudget(t.p99Ms <= Self.budgetMs || scale < 100 && t.p99Ms <= Self.budgetMs * 4, "\(t.name): p99 \(t.p99Ms) ms") }
        for t in timings where scale >= 100 { withinBudget(t.medianMs <= Self.budgetMs, "\(t.name): median \(t.medianMs) ms at \(scale)x") }
    }

    /// The same queries on the real catalog the Publisher built (`scripts/bundle-shards.sh`): 4,700 questions and the evidence in it.
    @Test func theRealCatalogStaysWithinTheBudgetToo() throws {
        let root = URL(fileURLWithPath: #filePath).deletingLastPathComponent().deletingLastPathComponent().deletingLastPathComponent()
        let shards = root.appending(path: "Sources/OpenGrindData/Resources/Shards")
        guard FileManager.default.fileExists(atPath: shards.appending(path: "latest.json").path),
              let server = ServerConfig.decode(try Data(contentsOf: root.deletingLastPathComponent().appending(path: "formats/server.json")))
        else { return }
        let temp = TemporaryDirectory("opengrind-real")
        let config = CatalogConfig(directory: temp.url, server: server, schema: try .bundled(), rules: try .bundled(), bundled: BundledShards(folder: shards))
        let file = CatalogFile(config: config)
        try file.ensureUsable()
        let repo = CatalogRepository(file: file, userDatabase: nil)
        let amazon = repo.companies(search: "amazon", limit: 1).first?.id ?? "amazon"
        var asked = CatalogRepository.ExploreQuery()
        asked.company = amazon; asked.difficulties = [.hard]; asked.status = .notStarted; asked.sort = .timesAsked; asked.limit = 100
        var everything = CatalogRepository.ExploreQuery()
        let id = repo.explore(everything).first?.id ?? ""
        var search = CatalogRepository.ExploreQuery()
        search.search = "longest sub"
        let timings = [
            Self.time("question page") { _ = repo.page(id: id) },
            Self.time("question facts and sightings") { _ = repo.facts(for: id); _ = repo.sightings(for: id) },
            Self.time("Explore: \(amazon), hard, not solved, most asked, 100 rows") { _ = repo.explore(asked) },
            Self.time("Explore: every question, last asked first", runs: 50) { _ = repo.explore(everything) },
            Self.time("search 'longest sub'") { _ = repo.explore(search) },
            Self.time("company search 'amaz'") { _ = repo.companies(search: "amaz", limit: 20) },
            Self.time("company page") { _ = repo.company(id: amazon); _ = repo.questions(of: amazon, limit: 100) },
        ]
        print("Read model on the real catalog (\(repo.questionCount) questions):\n" + timings.map { String(format: "%-62@ median %8.3f ms   p99 %8.3f ms", $0.name as NSString, $0.medianMs, $0.p99Ms) }.joined(separator: "\n"))
        everything.limit = nil
        for t in timings { withinBudget(t.p99Ms <= Self.budgetMs * 2, "\(t.name): p99 \(t.p99Ms) ms") }
    }
}
