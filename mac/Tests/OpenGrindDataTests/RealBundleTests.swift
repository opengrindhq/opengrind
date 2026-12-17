import XCTest
@testable import OpenGrindData

/// The Publisher's real output (`scripts/bundle-shards.sh`) through the app's first-launch path: signature against the keys in
/// formats/server.json, every shard, search. Skipped when the app was built without a bundle.
final class RealBundleTests: XCTestCase {
    static let root = URL(fileURLWithPath: #filePath).deletingLastPathComponent().deletingLastPathComponent().deletingLastPathComponent()
    static let shards = root.appending(path: "Sources/OpenGrindData/Resources/Shards")

    func testTheBundledShardsBuildACatalogThatSearchesAndReadsPages() throws {
        guard FileManager.default.fileExists(atPath: Self.shards.appending(path: "latest.json").path) else {
            // Under OPENGRIND_NO_SKIPS=1 (jobs/local/local.sh check, which makes the bundle first) a missing bundle fails.
            if ProcessInfo.processInfo.environment["OPENGRIND_NO_SKIPS"] == "1" { return XCTFail("no bundle: run mac/scripts/bundle-shards.sh") }
            FileHandle.standardError.write(Data("SKIPPED: the tests that need the bundled shards, for want of them. Run mac/scripts/bundle-shards.sh to make them.\n".utf8))
            throw XCTSkip("no bundle: run mac/scripts/bundle-shards.sh")
        }
        let server = try XCTUnwrap(ServerConfig.decode(Data(contentsOf: Self.root.deletingLastPathComponent().appending(path: "formats/server.json"))))
        let scratch = Scratch()
        let config = CatalogConfig(directory: scratch.url, server: server, schema: try .bundled(), rules: try .bundled(), bundled: BundledShards(folder: Self.shards))
        let file = CatalogFile(config: config)
        let started = ContinuousClock.now
        let seq = try file.ensureUsable()
        let elapsed = ContinuousClock.now - started
        XCTAssertNotNil(seq, "the bundled pointer verifies against the pinned keys")
        print("first-launch rebuild from the real bundle: \(elapsed)")
        let r = try file.openReader(userDatabase: nil)
        let questions = try r.database.scalarInt("SELECT count(*) FROM question")
        XCTAssertGreaterThan(questions, 4_000)
        XCTAssertEqual(try r.database.scalarInt("SELECT count(*) FROM question_page"), questions, "every question has its page")
        XCTAssertGreaterThan(try r.database.scalarInt("SELECT count(*) FROM company"), 1_000)
        // Every shard the bundle's own pointer names that the app keeps: the count changes with the catalog, so it is read, not written here.
        let pointer = try XCTUnwrap(config.bundled?.pointer(config.verifier))
        XCTAssertEqual(try r.database.scalarInt("SELECT count(*) FROM shard_state"), pointer.payload.shards.keys.filter { config.rules.rule(for: $0) != nil }.count)
        let hits = try r.database.query("SELECT q.id FROM question q WHERE q.rid IN (SELECT rowid FROM question_fts WHERE question_fts MATCH 'longest* sub*')")
        XCTAssertTrue(hits.contains { $0[0].text?.contains("subsequence") == true }, "\(hits)")
        // A page is JSON that names its question, with no hidden tests in it.
        let page = try XCTUnwrap(r.database.scalar("SELECT p.page FROM question_page p JOIN question q ON q.rid = p.rid WHERE q.id = 'two-sum'").blob)
        let object = try XCTUnwrap(JSONSerialization.jsonObject(with: page) as? [String: Any])
        XCTAssertEqual(object["id"] as? String, "two-sum")
        XCTAssertNil((object["tests"] as? [String: Any])?["hidden"])
        XCTAssertLessThan(page.count, 400_000, "its drawn pictures are most of it")
        let size = try FileManager.default.attributesOfItem(atPath: config.file.path)[.size] as? Int ?? 0
        print("catalog.db: \(size / 1_048_576) MB, \(questions) questions")
        XCTAssertNil(r.database.quickCheck())
    }
}
