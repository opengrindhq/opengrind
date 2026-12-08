import XCTest
@testable import OpenGrindData

/// The updater's feed is the address the held pointer names, read from files only, before any database opens.
final class UpdateAddressTests: XCTestCase {
    func release(_ w: World, seq: Int, update: String?) throws -> World.Release {
        .init(seq: seq, shards: [
            "core": try w.core(questions: SyncTests.questions),
            "content-05": try w.content(5, pages: [5: "two-sum", 69: "lru-cache"]),
            "content-06": try w.content(6, pages: [70: "lis"]),
            "evidence": try w.evidenceFull([(5, 10)]),
            "lists": try w.shard("lists") { _ in }, "loops": try w.shard("loops") { _ in }, "feed": try w.shard("feed") { _ in },
        ], update: update)
    }

    func testTheBundledPointerNamesTheFeedWithNoDatabase() throws {
        let w = try World()
        try w.bundle(try release(w, seq: 1, update: "https://downloads.example.invalid/appcast.xml"))
        let config = w.config()
        XCTAssertFalse(FileManager.default.fileExists(atPath: config.file.path), "no catalog.db was made")
        XCTAssertEqual(config.heldPointer()?.payload.mac?.update, "https://downloads.example.invalid/appcast.xml")
        XCTAssertFalse(FileManager.default.fileExists(atPath: config.file.path))
    }

    func testAPointerWithNoAddressOffersNoFeed() throws {
        let w = try World()
        try w.bundle(try release(w, seq: 1, update: nil))
        XCTAssertNotNil(w.config().heldPointer())
        XCTAssertNil(w.config().heldPointer()?.payload.mac?.update)
        XCTAssertNil(w.config(bundled: false).heldPointer(), "no bundle and no sync: no pointer at all")
    }

    func testASyncedPointerMovesTheFeedWithoutARelease() async throws {
        let w = try World()
        try w.bundle(try release(w, seq: 1, update: "https://old.example.invalid/appcast.xml"))
        try w.publish(try release(w, seq: 2, update: "https://new.example.invalid/appcast.xml"))
        let (client, file) = w.client()
        try file.ensureUsable()
        await client.sync()
        XCTAssertEqual(w.config().heldPointer()?.payload.seq, 2)
        XCTAssertEqual(w.config().heldPointer()?.payload.mac?.update, "https://new.example.invalid/appcast.xml")
        XCTAssertEqual(client.currentPointer(), w.config().heldPointer())
    }
}
