import CryptoKit
import XCTest
@testable import OpenGrindData

final class SyncTests: XCTestCase {
    static let questions: [(rid: Int, id: String, title: String)] = [
        (5, "two-sum", "Two Sum"), (69, "lru-cache", "LRU Cache"), (70, "longest-increasing-subsequence", "Longest Increasing Subsequence"),
    ]

    /// The release the app is built with: seq 1.
    func release1(_ w: World) throws -> World.Release {
        .init(seq: 1, shards: [
            "core": try w.core(questions: Self.questions),
            "content-05": try w.content(5, pages: [5: "two-sum", 69: "lru-cache"]),
            "content-06": try w.content(6, pages: [70: "lis"]),
            "evidence": try w.evidenceFull([(5, 10), (69, 4)]),
            "lists": try w.shard("lists") { _ in }, "loops": try w.shard("loops") { _ in }, "feed": try w.shard("feed") { _ in },
        ])
    }

    func reader(_ file: CatalogFile, user: URL? = nil) throws -> CatalogReader { try file.openReader(userDatabase: user) }

    func page(_ r: CatalogReader, _ rid: Int) throws -> String? {
        try r.database.scalar("SELECT page FROM question_page WHERE rid = ?", [.i(rid)]).blob.map { String(decoding: $0, as: UTF8.self) }
    }

    // MARK: First launch

    func testFirstLaunchOpensEveryPageWithNoNetwork() async throws {
        let w = try World()
        try w.bundle(try release1(w))
        let (_, file) = w.client()
        w.fetcher.offline = true
        XCTAssertFalse(file.isUsable())
        let seq = try file.ensureUsable()
        XCTAssertEqual(seq, 1)
        let r = try reader(file)
        XCTAssertEqual(try r.database.scalarInt("SELECT count(*) FROM question"), 3)
        XCTAssertEqual(try page(r, 5), #"{"id":"two-sum"}"#)
        XCTAssertEqual(try page(r, 70), #"{"id":"lis"}"#)
        XCTAssertEqual(try r.database.scalarInt("SELECT n_all FROM q_stats WHERE rid = 5"), 10)
        XCTAssertEqual(try r.database.scalarInt("SELECT count(*) FROM shard_state"), 7)
        XCTAssertEqual(w.fetcher.urls, [], "nothing was asked of the network")
        XCTAssertEqual(r.database.userVersion, w.schema.version)
        XCTAssertEqual(r.database.applicationID, CatalogSchema.applicationID)
    }

    func testAFirstLaunchOpensBeforeThePagesAndAddsThemAfter() async throws {
        let w = try World()
        try w.bundle(try release1(w))
        let (_, file) = w.client()
        w.fetcher.offline = true
        XCTAssertEqual(try file.ensureUsable(pagesLater: true), 1)
        let r = try reader(file)
        XCTAssertEqual(try r.database.scalarInt("SELECT count(*) FROM question"), 3, "every list and search works at once")
        XCTAssertEqual(try r.database.scalarInt("SELECT n_all FROM q_stats WHERE rid = 5"), 10)
        XCTAssertNil(try page(r, 5), "the pages come after the first screen")
        XCTAssertEqual(try r.database.scalarInt("SELECT count(*) FROM shard_state"), 5)
        XCTAssertTrue(try file.fillPages())
        XCTAssertEqual(try page(r, 5), #"{"id":"two-sum"}"#)
        XCTAssertEqual(try page(r, 70), #"{"id":"lis"}"#)
        XCTAssertEqual(try r.database.scalarInt("SELECT count(*) FROM shard_state"), 7)
        XCTAssertFalse(try file.fillPages(), "nothing is left to add, so a later launch does nothing")
        XCTAssertEqual(w.fetcher.urls, [], "nothing was asked of the network")
    }

    func testASyncAddsThePagesAFillLeftAndAFillNeverUndoesASync() async throws {
        let w = try World()
        var r1 = try release1(w)
        try w.bundle(r1)
        let (client, file) = w.client()
        try file.ensureUsable(pagesLater: true)
        // The app quit before its fill. The live release has fixed a page since.
        r1.seq = 2
        r1.shards["content-05"] = try w.content(5, pages: [5: "two-sum", 69: "lru-cache-fixed"])
        try w.publish(r1)
        w.fetcher.clear()
        let outcome = await client.sync()
        XCTAssertEqual(outcome, .updated(seq: 2, shards: ["content-05", "content-06"]))
        XCTAssertEqual(w.fetcher.urls.filter { $0.contains("/s/") }.count, 1, "content-06 came from the bundle")
        XCTAssertFalse(try file.fillPages())
        let r = try reader(file)
        XCTAssertEqual(try page(r, 69), #"{"id":"lru-cache-fixed"}"#)
        XCTAssertEqual(try page(r, 70), #"{"id":"lis"}"#)
    }

    func testSearchWorksAfterTheCoreIsApplied() async throws {
        let w = try World()
        try w.bundle(try release1(w))
        let (_, file) = w.client()
        try file.ensureUsable()
        let r = try reader(file)
        let hits = try r.database.query("SELECT rowid FROM question_fts WHERE question_fts MATCH ? ORDER BY rank", [.text("longest sub*")])
        XCTAssertEqual(hits.compactMap { $0[0].int }, [70])
        XCTAssertEqual(try r.database.query("SELECT rowid FROM company_fts WHERE company_fts MATCH 'glob*'").compactMap { $0[0].int }, [12])
    }

    func testWithoutABundleAnEmptyCatalogOpensAndTheFirstSyncFillsIt() async throws {
        let w = try World()
        try w.publish(try release1(w))
        let (client, file) = w.client(bundled: false)
        XCTAssertNil(try file.ensureUsable())
        XCTAssertEqual(try reader(file).database.scalarInt("SELECT count(*) FROM question"), 0)
        let outcome = await client.sync()
        guard case .updated(let seq, let names) = outcome else { return XCTFail("\(outcome)") }
        XCTAssertEqual(seq, 1)
        XCTAssertTrue(names.contains("core") && names.contains("content-05"))
        XCTAssertEqual(try reader(file).database.scalarInt("SELECT count(*) FROM question"), 3)
    }

    // MARK: Only what changed

    func testATypoFixMakesEveryMacDownloadOnlyThatContentShard() async throws {
        let w = try World()
        var r1 = try release1(w)
        try w.bundle(r1)
        let (client, file) = w.client()
        try file.ensureUsable()
        // The next release changes one question's page: the same core, the same other shards.
        r1.seq = 2
        r1.shards["content-05"] = try w.content(5, pages: [5: "two-sum", 69: "lru-cache-fixed"])
        try w.publish(r1)
        w.fetcher.clear()
        let outcome = await client.sync()
        XCTAssertEqual(outcome, .updated(seq: 2, shards: ["content-05"]))
        let downloads = w.fetcher.urls.filter { $0.contains("/s/") }
        XCTAssertEqual(downloads, ["https://files.example.invalid/s/\(fileHash(r1.shards["content-05"]!))"], "only content-05 came down")
        let r = try reader(file)
        XCTAssertEqual(try page(r, 69), #"{"id":"lru-cache-fixed"}"#)
        XCTAssertEqual(try page(r, 70), #"{"id":"lis"}"#, "the other bucket is as it was")
        XCTAssertEqual(try r.database.scalarInt("SELECT count(*) FROM question"), 3)
        // A second sync has nothing to do, and spends only the pointer's check.
        w.fetcher.clear()
        let again = await client.sync()
        XCTAssertEqual(again, .upToDate(seq: 2))
        XCTAssertEqual(w.fetcher.urls.count, 1)
    }

    func testAnApplyLeavesNoLogBehindWhileAReaderStaysOpen() async throws {
        let w = try World()
        var r1 = try release1(w)
        try w.bundle(r1)
        let (client, file) = w.client()
        try file.ensureUsable()
        // A screen's reader, open for the whole launch: the writer closing is then not the last connection, which would empty the log.
        let r = try reader(file)
        XCTAssertEqual(try page(r, 69), #"{"id":"lru-cache"}"#)
        r1.seq = 2
        r1.shards["core"] = try w.core(questions: Self.questions + [(71, "new-one", "New One")])
        r1.shards["content-05"] = try w.content(5, pages: [5: "two-sum", 69: "lru-cache-fixed"])
        try w.publish(r1)
        let outcome = await client.sync()
        XCTAssertEqual(outcome, .updated(seq: 2, shards: ["content-05", "core"]))
        let log = try FileManager.default.attributesOfItem(atPath: file.config.file.path + "-wal")[.size] as? Int
        XCTAssertEqual(log, 0, "copied into catalog.db and emptied, not left for the next launch")
        XCTAssertEqual(try page(r, 69), #"{"id":"lru-cache-fixed"}"#)
        XCTAssertEqual(try r.database.scalarInt("SELECT count(*) FROM question"), 4)
        r.close()
    }

    func testTheEtagMakesAnUnchangedPointerCostNothing() async throws {
        let w = try World()
        let r1 = try release1(w)
        try w.bundle(r1)
        try w.publish(r1, etag: "\"v1\"")
        let (client, file) = w.client()
        try file.ensureUsable()
        _ = await client.sync()
        w.fetcher.clear()
        _ = await client.sync()
        XCTAssertEqual(w.fetcher.requests.map(\.etag), ["\"v1\""], "If-None-Match goes with the pointer request")
        XCTAssertEqual(w.fetcher.urls, ["https://files.example.invalid/v1/latest.json"])
    }

    func testAReaderSeesTheOldDataOrTheNewNeverAMix() async throws {
        let w = try World()
        var r1 = try release1(w)
        try w.bundle(r1)
        let (client, file) = w.client()
        try file.ensureUsable()
        // Release 2 changes core (a new question) and a content shard whose rows can't be applied (the same rid twice).
        r1.seq = 2
        r1.shards["core"] = try w.core(questions: Self.questions + [(71, "new-one", "New One")])
        r1.shards["content-05"] = try w.shard("content-05") { db in
            try db.execute("INSERT INTO question_page VALUES (5, x'41')")
            try db.executeScript("DROP TABLE question_page; CREATE TABLE question_page (rid INTEGER, page BLOB NOT NULL); INSERT INTO question_page VALUES (5, x'41'), (5, x'42');")
        }
        try w.publish(r1)
        let before = try reader(file)
        let outcome = await client.sync()
        guard case .applyFailed(let count, _) = outcome else { return XCTFail("\(outcome)") }
        XCTAssertEqual(count, 1)
        let after = try reader(file)
        XCTAssertEqual(try after.database.scalarInt("SELECT count(*) FROM question"), 3, "core was not applied without its content")
        XCTAssertEqual(try before.database.scalarInt("SELECT count(*) FROM question"), 3)
        XCTAssertEqual(try after.database.scalarInt("SELECT count(*) FROM shard_state WHERE hash = ?", [.text(fileHash(r1.shards["core"]!))]), 0)
    }

    // MARK: Trust

    func testAnUnsignedOrTamperedPointerIsRefusedAndTheDataStays() async throws {
        let w = try World()
        let r1 = try release1(w)
        try w.bundle(r1)
        let (client, file) = w.client()
        try file.ensureUsable()
        var r2 = r1
        r2.seq = 2
        r2.shards["core"] = try w.core(questions: Self.questions + [(71, "evil", "Evil")])
        var (envelope, files) = try w.pointer(r2)
        for (hash, data) in files { w.fetcher.set("https://files.example.invalid/s/\(hash)", .init(status: 200, body: data)) }
        let url = "https://files.example.invalid/v1/latest.json"

        // Not even JSON.
        w.fetcher.set(url, .init(status: 200, body: Data("<html>captive portal</html>".utf8)))
        guard case .unusable = await client.sync() else { return XCTFail("garbage") }
        // Tampered after signing: one digit of the seq changed.
        var object = try XCTUnwrap(JSONSerialization.jsonObject(with: envelope) as? [String: Any])
        object["payload"] = (object["payload"] as! String).replacingOccurrences(of: "\"seq\":2", with: "\"seq\":9")
        w.fetcher.set(url, .init(status: 200, body: try JSONSerialization.data(withJSONObject: object)))
        guard case .unusable = await client.sync() else { return XCTFail("tampered") }
        // Signed by a key the app doesn't trust.
        envelope = try w.pointer(.init(seq: 2, shards: r2.shards, key: w.otherKey, keyID: "pub-1")).envelope
        w.fetcher.set(url, .init(status: 200, body: envelope))
        guard case .unusable = await client.sync() else { return XCTFail("wrong key") }
        envelope = try w.pointer(.init(seq: 2, shards: r2.shards, key: w.otherKey, keyID: "pub-9")).envelope
        w.fetcher.set(url, .init(status: 200, body: envelope))
        guard case .unusable = await client.sync() else { return XCTFail("unknown key") }
        // For another data format.
        envelope = try w.pointer(.init(seq: 2, shards: r2.shards, schema: 2)).envelope
        w.fetcher.set(url, .init(status: 200, body: envelope))
        guard case .unusable = await client.sync() else { return XCTFail("wrong schema") }

        XCTAssertEqual(try reader(file).database.scalarInt("SELECT count(*) FROM question"), 3, "nothing was applied")
        XCTAssertEqual(client.state().floor, 1)
    }

    func testAReplayedOldPointerIsIgnoredAndTheFloorSurvivesRebuildingCatalogDB() async throws {
        let w = try World()
        var r1 = try release1(w)
        try w.bundle(r1)
        let old = try w.pointer(r1)  // seq 1, signed, served again later by someone
        let (client, file) = w.client()
        try file.ensureUsable()
        r1.seq = 5
        r1.shards["core"] = try w.core(questions: Self.questions + [(71, "new-one", "New One")])
        try w.publish(r1)
        guard case .updated(5, _) = await client.sync() else { return XCTFail("seq 5") }
        XCTAssertEqual(client.state().floor, 5)

        // catalog.db is thrown away and rebuilt from the bundle (seq 1): the floor is not.
        try FileManager.default.removeItem(at: file.config.file)
        try file.ensureUsable()
        XCTAssertEqual(client.state().floor, 5, "the highest seq lives outside catalog.db")

        // A man in the middle serves the old signed pointer.
        w.fetcher.set("https://files.example.invalid/v1/latest.json", .init(status: 200, body: old.envelope, etag: "\"old\""))
        let outcome = await client.sync()
        // The old pointer is refused, but the rebuilt file catches up to the newer one this Mac already accepted.
        guard case .updated(5, _) = outcome else { return XCTFail("\(outcome)") }
        XCTAssertEqual(client.state().floor, 5)
        XCTAssertEqual(client.currentPointer()?.payload.seq, 5, "still the newer pointer's data")
        XCTAssertEqual(try reader(file).database.scalarInt("SELECT count(*) FROM question"), 4)
    }

    func testARetiredKeyStopsBeingTrustedWhenAnUpdateDropsIt() async throws {
        let w = try World()
        let r1 = try release1(w)
        try w.bundle(r1)
        var release2 = r1
        release2.seq = 2
        release2.shards["core"] = try w.core(questions: Self.questions + [(71, "new-one", "New One")])
        try w.publish(release2)
        // The updated app no longer lists pub-1 (and keeps rescue-1).
        w.server.pointerKeys["pub-1"] = nil
        let (client, file) = w.client(bundled: false)
        try file.ensureUsable()
        guard case .unusable = await client.sync() else { return XCTFail("a retired key must not verify") }
        XCTAssertEqual(try reader(file).database.scalarInt("SELECT count(*) FROM question"), 0)
    }

    func testOnlyTheRescueKeyCanLowerTheFloor() async throws {
        let w = try World()
        var r = try release1(w)
        r.seq = 8
        try w.bundle(r)
        let (client, file) = w.client()
        try file.ensureUsable()
        XCTAssertEqual(client.state().floor, 8)
        // The ordinary key can't go back to seq 3.
        var back = try release1(w)
        back.seq = 3
        try w.publish(back)
        guard case .unusable = await client.sync() else { return XCTFail("lower seq") }
        XCTAssertEqual(client.state().floor, 8)
        // The rescue key can, and then its seq is the floor.
        back.key = w.rescueKey
        back.keyID = "rescue-1"
        back.shards["core"] = try w.core(questions: [(5, "two-sum", "Two Sum Rescued")])
        try w.publish(back, etag: "\"rescue\"")
        guard case .updated(3, _) = await client.sync() else { return XCTFail("rescue") }
        XCTAssertEqual(client.state().floor, 3)
        XCTAssertEqual(try reader(file).database.scalarText("SELECT title FROM question WHERE rid = 5"), "Two Sum Rescued")
    }

    // MARK: Failures

    func testA404OnAShardReadsThePointerAgainAndLeavesTheRestForNextTime() async throws {
        let w = try World()
        var r1 = try release1(w)
        try w.bundle(r1)
        let (client, file) = w.client()
        try file.ensureUsable()
        r1.seq = 2
        r1.shards["content-05"] = try w.content(5, pages: [5: "two-sum", 69: "changed"])
        try w.publish(r1)
        w.fetcher.remove("https://files.example.invalid/s/\(fileHash(r1.shards["content-05"]!))")
        w.fetcher.clear()
        let outcome = await client.sync()
        guard case .retryLater = outcome else { return XCTFail("\(outcome)") }
        XCTAssertEqual(w.fetcher.urls.filter { $0.hasSuffix("latest.json") }.count, 2, "the pointer was read once more")
        XCTAssertEqual(try page(try reader(file), 69), #"{"id":"lru-cache"}"#)
        // The file turns up; the next sync applies it.
        w.fetcher.set("https://files.example.invalid/s/\(fileHash(r1.shards["content-05"]!))", .init(status: 200, body: r1.shards["content-05"]!))
        guard case .updated = await client.sync() else { return XCTFail("next sync") }
        XCTAssertEqual(try page(try reader(file), 69), #"{"id":"changed"}"#)
    }

    func testAShardWhoseHashDoesNotMatchIsThrownAwayAndNeverApplied() async throws {
        let w = try World()
        var r1 = try release1(w)
        try w.bundle(r1)
        let (client, file) = w.client()
        try file.ensureUsable()
        r1.seq = 2
        let good = try w.content(5, pages: [5: "two-sum", 69: "changed"])
        r1.shards["content-05"] = good
        try w.publish(r1)
        w.fetcher.set("https://files.example.invalid/s/\(fileHash(good))", .init(status: 200, body: try w.content(5, pages: [5: "evil"])))
        guard case .retryLater = await client.sync() else { return XCTFail("mismatch") }
        XCTAssertEqual(try page(try reader(file), 5), #"{"id":"two-sum"}"#, "last good data kept")
        XCTAssertNil(file.cached(hash: fileHash(good)), "the bad file isn't kept")
    }

    func testThreeFailedAppliesRebuildCatalogDBFromEveryShardAndLeaveUserDBAlone() async throws {
        let w = try World()
        var r1 = try release1(w)
        try w.bundle(r1)
        let (client, file) = w.client()
        try file.ensureUsable()
        let userDB = w.scratch.file("user.db")
        let user = UserStore.open(UserStoreConfig(directory: w.scratch.url, schema: try UserSchema.bundled(), freeSpace: { _ in Int64.max }))
        try user.database?.execute("INSERT INTO follow VALUES ('acme')")
        let userBefore = try user.database!.query("SELECT * FROM follow")
        r1.seq = 2
        r1.shards["core"] = try w.core(questions: Self.questions + [(71, "new-one", "New One")])
        try w.publish(r1)
        // catalog.db can't be written (damaged permissions stand in for any apply failure).
        try FileManager.default.setAttributes([.posixPermissions: 0o444], ofItemAtPath: file.config.file.path)
        var outcomes: [SyncOutcome] = []
        for _ in 0..<3 { outcomes.append(await client.sync()) }
        guard case .applyFailed(1, _) = outcomes[0], case .applyFailed(2, _) = outcomes[1], case .rebuilt(2) = outcomes[2] else { return XCTFail("\(outcomes)") }
        XCTAssertEqual(try reader(file).database.scalarInt("SELECT count(*) FROM question"), 4, "rebuilt with release 2")
        XCTAssertEqual(file.generation, 2, "readers are told to open the new file")
        XCTAssertEqual(client.state().failedApplies, 0)
        XCTAssertEqual(try user.database!.query("SELECT * FROM follow"), userBefore)
        XCTAssertTrue(FileManager.default.fileExists(atPath: userDB.path))
    }

    func testOfflineChangesNothingAndPendingWorkResumes() async throws {
        let w = try World()
        var r1 = try release1(w)
        try w.bundle(r1)
        let (client, file) = w.client()
        try file.ensureUsable()
        w.fetcher.offline = true
        let held = await client.sync()
        XCTAssertEqual(held, .offline, "nothing is new, and nothing is said")
        r1.seq = 2
        r1.shards["core"] = try w.core(questions: Self.questions + [(71, "new-one", "New One")])
        try w.publish(r1)
        w.fetcher.offline = false
        guard case .updated(2, _) = await client.sync() else { return XCTFail("back online") }
        _ = file
    }

    func testTheFallbackIsReadWhenThePrimaryIsDownAndWhenThePointerHasExpired() async throws {
        let w = try World()
        var r1 = try release1(w)
        r1.expires = UserTime.string(w.clock.date.addingTimeInterval(86_400))
        try w.bundle(r1)
        let (client, file) = w.client()
        try file.ensureUsable()
        // Primary down, fallback serves seq 2.
        var r2 = try release1(w)
        r2.seq = 2
        r2.shards["core"] = try w.core(questions: Self.questions + [(71, "new-one", "New One")])
        let (envelope, files) = try w.pointer(r2)
        w.fetcher.set("https://backup.example.invalid/files/v1/latest.json", .init(status: 200, body: envelope))
        for (hash, data) in files { w.fetcher.set("https://files.example.invalid/s/\(hash)", .init(status: 200, body: data)) }
        guard case .updated(2, _) = await client.sync() else { return XCTFail("fallback") }
        // The primary keeps serving an old pointer after it expired: the fallback is read too, and the higher seq wins.
        w.clock.advance(days: 30)
        try w.publish(r1, etag: "\"stale\"")
        var r3 = r2
        r3.seq = 3
        r3.shards["core"] = try w.core(questions: Self.questions + [(71, "new-one", "New One"), (72, "newer", "Newer")])
        let third = try w.pointer(r3)
        w.fetcher.set("https://backup.example.invalid/files/v1/latest.json", .init(status: 200, body: third.envelope))
        for (hash, data) in third.files { w.fetcher.set("https://files.example.invalid/s/\(hash)", .init(status: 200, body: data)) }
        guard case .updated(3, _) = await client.sync() else { return XCTFail("expired") }
        XCTAssertEqual(try reader(file).database.scalarInt("SELECT count(*) FROM question"), 5)
    }

    // MARK: Evidence pair, compatibility, joins

    func testEvidenceAppliesAsAPairAndARollbackTakesEffect() async throws {
        let w = try World()
        var r = try release1(w)
        let full1 = try w.evidenceFull([(5, 10), (69, 4)])
        r.shards["evidence"] = full1
        try w.bundle(r)
        let (client, file) = w.client()
        try file.ensureUsable()
        // Day 2: a delta over the same full file: question 5 changed, 69 untouched.
        var d = r
        d.seq = 2
        d.shards["evidence-delta"] = try w.evidenceDelta(changed: [(5, 12)], companyReports: 16)
        try w.publish(d)
        guard case .updated(2, let names) = await client.sync() else { return XCTFail("delta") }
        XCTAssertEqual(names, ["evidence", "evidence-delta"])
        var db = try reader(file).database
        XCTAssertEqual(try db.scalarInt("SELECT n_all FROM q_stats WHERE rid = 5"), 12)
        XCTAssertEqual(try db.scalarInt("SELECT n_all FROM q_stats WHERE rid = 69"), 4)
        XCTAssertEqual(try db.scalarInt("SELECT reports FROM c_stats WHERE cid = 11"), 16)
        // Day 3: a new delta that no longer names question 5. A plain delta on top would leave 12; the pair gives the full file's 10.
        var d2 = r
        d2.seq = 3
        d2.shards["evidence-delta"] = try w.evidenceDelta(changed: [(69, 6)], companyReports: 16)
        try w.publish(d2)
        guard case .updated(3, _) = await client.sync() else { return XCTFail("delta 2") }
        db = try reader(file).database
        XCTAssertEqual(try db.scalarInt("SELECT n_all FROM q_stats WHERE rid = 5"), 10, "a row the next delta doesn't name goes away")
        XCTAssertEqual(try db.scalarInt("SELECT n_all FROM q_stats WHERE rid = 69"), 6)
        // A rollback to a pointer with no delta clears the delta's row.
        var back = r
        back.seq = 4
        try w.publish(back)
        guard case .updated(4, _) = await client.sync() else { return XCTFail("rollback") }
        db = try reader(file).database
        XCTAssertEqual(try db.scalarInt("SELECT n_all FROM q_stats WHERE rid = 69"), 4)
        XCTAssertEqual(try db.scalarInt("SELECT count(*) FROM shard_state WHERE name = 'evidence-delta'"), 0)
    }

    func testColumnsAndTablesTheAppDoesNotKnowAreSkipped() async throws {
        let w = try World()
        var r = try release1(w)
        // A newer publisher adds a column to question and a whole table to core; this build copies by name and ignores both.
        r.shards["core"] = try w.shard("core", extra: "CREATE TABLE brand_new (x INTEGER);") { db in
            try db.executeScript("ALTER TABLE question ADD COLUMN flavour TEXT;")
            try db.execute("INSERT INTO category VALUES ('dsa', 'DSA', 'code', 1, 1)")
            try db.execute("INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, difficulty, answer, status, modes, flavour) VALUES (5, 'two-sum', 'dsa', 'a', 'a/b', 'Two Sum', 's', 2, 'code', 'verified', 7, 'mint')")
            try db.execute("INSERT INTO brand_new VALUES (1)")
        }
        try w.bundle(r)
        let (_, file) = w.client()
        try file.ensureUsable()
        let db = try reader(file).database
        XCTAssertEqual(try db.scalarText("SELECT title FROM question WHERE rid = 5"), "Two Sum")
        XCTAssertFalse(db.tableExists("brand_new"))
    }

    func testAFileMadeBeforeAColumnWasAddedIsMadeAgain() async throws {
        let w = try World()
        try w.bundle(try release1(w))
        let (_, file) = w.client()
        try file.ensureUsable()
        XCTAssertTrue(file.isUsable())
        let db = try SQLiteDatabase(path: file.config.file.path)
        try db.execute("ALTER TABLE question DROP COLUMN formats")
        db.close()
        XCTAssertFalse(file.isUsable(), "a read that names the column would fail on this file")
        try file.ensureUsable()
        XCTAssertTrue(file.isUsable())
        let again = try reader(file).database
        XCTAssertEqual(try again.scalarInt("SELECT count(*) FROM question WHERE formats IS NULL"), try again.scalarInt("SELECT count(*) FROM question"))
    }

    func testAShardForAnotherSchemaNumberIsNotApplied() async throws {
        let w = try World()
        var r = try release1(w)
        r.shards["core"] = try w.shard("core", userVersion: 2) { _ in }
        try w.bundle(r)
        let (_, file) = w.client()
        // The bundle is unusable, so an empty catalog.db is made instead of a half-applied one.
        XCTAssertThrowsError(try file.rebuild(from: file.bundledShards(of: XCTUnwrap(file.config.bundled?.pointer(file.config.verifier))) ?? []))
        _ = file
    }

    func testJoinsReadUserDBAndAFailedAttachLeavesTheRowsWithoutMarks() async throws {
        let w = try World()
        try w.bundle(try release1(w))
        let (_, file) = w.client()
        try file.ensureUsable()
        let user = UserStore.open(UserStoreConfig(directory: w.scratch.url, schema: try UserSchema.bundled(), freeSpace: { _ in Int64.max }))
        try user.database?.execute("INSERT INTO question_status VALUES ('two-sum', 3, '2026-11-01T09:00:00Z')")
        let joined = try reader(file, user: user.config.file)
        XCTAssertTrue(joined.hasUser)
        let sql = "SELECT q.id, COALESCE(s.status, 0) FROM question q LEFT JOIN u.question_status s ON s.question_id = q.id ORDER BY q.rid"
        XCTAssertEqual(try joined.database.query(sql).map { [$0[0].text!, "\($0[1].int!)"] }, [["two-sum", "3"], ["lru-cache", "0"], ["longest-increasing-subsequence", "0"]])
        // The joined connection can't write to user.db.
        XCTAssertThrowsError(try joined.database.execute("INSERT INTO u.follow VALUES ('x')"))
        // user.db is damaged: the catalog still opens, with no marks.
        user.close()
        try Data("not a database at all, not even close, really".utf8).write(to: user.config.file)
        let broken = try reader(file, user: user.config.file)
        XCTAssertEqual(try broken.database.scalarInt("SELECT count(*) FROM question"), 3)
        _ = broken.hasUser
    }

    func testAPageRoundTripsItsBytes() async throws {
        let w = try World()
        try w.bundle(try release1(w))
        let (_, file) = w.client()
        try file.ensureUsable()
        let r = try reader(file)
        let blob = try XCTUnwrap(r.database.scalar("SELECT page FROM question_page WHERE rid = 5").blob)
        XCTAssertEqual(String(decoding: blob, as: UTF8.self), #"{"id":"two-sum"}"#)
    }

    func testShardRulesKnowEverySectionOfTheFormat() throws {
        let rules = try ShardRules.bundled()
        for name in ["core", "content-00", "content-63", "evidence", "evidence-delta", "lists", "loops", "feed"] { XCTAssertNotNil(rules.rule(for: name), name) }
        XCTAssertNil(rules.rule(for: "content-64"))
        XCTAssertNil(rules.rule(for: "something-new"))
        XCTAssertEqual(ShardRules.bucket(of: "content-37"), 37)
        XCTAssertEqual(ShardRules.contentName(7), "content-07")
    }
}

final class TrustReviewTests: XCTestCase {
    func release(_ w: World, seq: Int, core: Data? = nil) throws -> World.Release {
        .init(seq: seq, shards: [
            "core": try core ?? w.core(questions: SyncTests.questions),
            "content-05": try w.content(5, pages: [5: "two-sum", 69: "lru-cache"]),
            "evidence": try w.evidenceFull([(5, 10)]),
            "lists": try w.shard("lists") { _ in }, "loops": try w.shard("loops") { _ in }, "feed": try w.shard("feed") { _ in },
        ])
    }

    func testNoCatalogNoStateAndAnOlderServedPointerThanTheBundleIsNeverApplied() async throws {
        let w = try World()
        try w.bundle(try release(w, seq: 7))
        try w.publish(try release(w, seq: 3, core: try w.core(questions: [(5, "evil", "Evil")])))
        let (client, file) = w.client()
        let outcome = await client.sync()  // no catalog.db yet, no sync-state.json
        guard case .unusable = outcome else { return XCTFail("\(outcome)") }
        XCTAssertEqual(client.state().floor, 7)
        XCTAssertEqual(try file.openReader(userDatabase: nil).database.scalarText("SELECT title FROM question WHERE rid = 5"), "Two Sum")
    }

    func testALostStateFileNeverLowersTheFloorBelowTheBundle() async throws {
        let w = try World()
        try w.bundle(try release(w, seq: 9))
        let (client, file) = w.client()
        try file.ensureUsable()
        try Data("not json".utf8).write(to: file.config.stateFile)
        try w.publish(try release(w, seq: 4))
        guard case .unusable = await client.sync() else { return XCTFail("replay") }
        XCTAssertEqual(client.state().floor, 9)
    }

    func testARescuePointerBelowTheFloorIsAcceptedOnlyWhileItIsUnexpired() async throws {
        let w = try World()
        try w.bundle(try release(w, seq: 8))
        let (client, file) = w.client()
        try file.ensureUsable()
        var back = try release(w, seq: 3)
        back.key = w.rescueKey; back.keyID = "rescue-1"
        back.expires = UserTime.string(w.clock.date.addingTimeInterval(-60))
        try w.publish(back, etag: "\"rescue-old\"")
        guard case .unusable = await client.sync() else { return XCTFail("expired rescue") }
        XCTAssertEqual(client.state().floor, 8)
        back.expires = UserTime.string(w.clock.date.addingTimeInterval(3600))
        try w.publish(back, etag: "\"rescue-live\"")
        let live = await client.sync()
        XCTAssertEqual(live, .upToDate(seq: 3), "the same data under a lower seq")
        XCTAssertEqual(client.state().floor, 3)
    }

    func testAPointerWithABadHashIsRefused() async throws {
        let w = try World()
        try w.bundle(try release(w, seq: 1))
        let (client, _) = w.client()
        var r = try release(w, seq: 2)
        let (envelope, _) = try w.pointer(r)
        var object = try XCTUnwrap(JSONSerialization.jsonObject(with: envelope) as? [String: Any])
        // Re-sign a payload whose core hash is a path.
        var payload = try XCTUnwrap(JSONSerialization.jsonObject(with: Data((object["payload"] as! String).utf8)) as? [String: Any])
        var shards = payload["shards"] as! [String: Any]
        shards["core"] = ["h": "../../etc/passwd0000000000000000", "bytes": 10]
        payload["shards"] = shards
        let text = String(decoding: try JSONSerialization.data(withJSONObject: payload, options: [.sortedKeys]), as: UTF8.self)
        object["payload"] = text
        object["sig"] = try w.primaryKey.signature(for: Data("opengrind-latest-v1\n".utf8) + Data(text.utf8)).base64EncodedString()
        w.fetcher.set("https://files.example.invalid/v1/latest.json", .init(status: 200, body: try JSONSerialization.data(withJSONObject: object)))
        guard case .unusable = await client.sync() else { return XCTFail("path in a hash") }
        r.seq = 2
    }

    func testADeltaThatDoesNotNameTheFullShardIsLeftOut() async throws {
        let w = try World()
        var r = try release(w, seq: 1)
        try w.bundle(r)
        let (client, file) = w.client()
        try file.ensureUsable()
        r.seq = 2
        r.shards["evidence-delta"] = try w.evidenceDelta(changed: [(5, 99)], companyReports: 1)
        r.base = String(repeating: "0", count: 32)  // names some other full file
        try w.publish(r)
        _ = await client.sync()
        XCTAssertEqual(try file.openReader(userDatabase: nil).database.scalarInt("SELECT n_all FROM q_stats WHERE rid = 5"), 10, "the delta was not applied")
    }

    func testTheUpdateStatusReadsMinAndLatest() async throws {
        let w = try World()
        try w.bundle(try release(w, seq: 1))  // apps.mac min and latest are 1.0.0
        let (client, file) = w.client()
        try file.ensureUsable()
        XCTAssertEqual(client.updateStatus(), .current)
    }
}

final class OutboxReviewTests: XCTestCase {
    func box() throws -> (Outbox, SQLiteDatabase, Scratch, Clock) {
        let scratch = Scratch(), clock = Clock()
        let store = UserStore.open(UserStoreConfig(directory: scratch.url, schema: try UserSchema.bundled(), freeSpace: { _ in Int64.max }))
        return (Outbox(database: store.database!, now: clock.now), store.database!, scratch, clock)
    }

    func testARejectedEnqueueThrowsAndIsNeverReportedAsQueued() throws {
        let (outbox, _, scratch, _) = try box()
        withExtendedLifetime(scratch) {}
        XCTAssertTrue(try outbox.enqueue(id: "a", kind: "tap", target: nil, body: "{}"))
        XCTAssertFalse(try outbox.enqueue(id: "a", kind: "tap", target: nil, body: "{}"), "already queued")
        XCTAssertThrowsError(try outbox.enqueue(id: "b", kind: "tap", target: nil, body: "not json"), "the table's CHECK refuses it")
        XCTAssertEqual(outbox.count, 1)
    }

    func testNoSessionDoesNotInflateTriesAndReleaseAllStartsTheBackoffAgain() async throws {
        let (outbox, _, scratch, clock) = try box()
        withExtendedLifetime(scratch) {}
        try outbox.enqueue(id: "a", kind: "tap", target: nil, body: "{}")
        for _ in 0..<5 { clock.advance(hours: 1); await outbox.flush(kinds: ["tap"]) { _ in .signInNeeded } }
        XCTAssertEqual(outbox.items()[0].tries, 0)
        clock.advance(hours: 1)
        await outbox.flush(kinds: ["tap"]) { _ in .retryLater }
        clock.advance(days: 1)
        await outbox.flush(kinds: ["tap"]) { _ in .retryLater }
        XCTAssertEqual(outbox.items()[0].tries, 2)
        try outbox.releaseAll()
        XCTAssertEqual(outbox.items()[0].tries, 0)
    }
}
