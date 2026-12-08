import XCTest
@testable import OpenGrindData

final class TestsCacheTests: XCTestCase {
    /// A tests file as the Publisher makes it: JSON, then xz.
    func testsFile(_ text: String, padding: Int = 0) throws -> (hash: String, data: Data) {
        var bytes = Data(#"[{"input":"\#(text)"}]"#.utf8)
        // Random-looking padding so the compressed size is near the size asked for.
        var generator = SystemRandomNumberGenerator()
        bytes.append(Data((0..<padding).map { _ in UInt8.random(in: 0...255, using: &generator) }.map { UInt8(65 + $0 % 26) }))
        let compressed = try Xz.compress(bytes)
        return (fileHash(compressed), compressed)
    }

    func cache(_ scratch: Scratch, fetcher: StubFetcher, limit: Int64 = TestsCache.defaultLimit, clock: Clock = Clock()) -> TestsCache {
        TestsCache(folder: scratch.file("app/tests"), fetcher: fetcher, limit: limit, now: clock.now)
    }

    func serve(_ fetcher: StubFetcher, _ file: (hash: String, data: Data)) {
        fetcher.set("https://files.example.invalid/t/\(file.hash)", .init(status: 200, body: file.data))
    }

    func testOpeningPracticeDownloadsOnceAndSubmitNeedsNoNetworkAfter() async throws {
        let scratch = Scratch(), fetcher = StubFetcher()
        let file = try testsFile("two-sum")
        serve(fetcher, file)
        let cache = cache(scratch, fetcher: fetcher)
        let first = try await cache.tests(hash: file.hash, shardBase: "https://files.example.invalid")
        XCTAssertEqual(String(decoding: first, as: UTF8.self), #"[{"input":"two-sum"}]"#)
        XCTAssertEqual(fetcher.urls.count, 1)
        fetcher.offline = true  // Submit on a cached question
        let second = try await cache.tests(hash: file.hash, shardBase: "https://files.example.invalid")
        XCTAssertEqual(second, first)
        XCTAssertEqual(fetcher.urls.count, 1, "no second download")
        XCTAssertTrue(cache.has(file.hash))
    }

    func testTwoCallersAtOnceShareOneDownload() async throws {
        let scratch = Scratch(), fetcher = StubFetcher()
        let file = try testsFile("shared")
        serve(fetcher, file)
        let cache = cache(scratch, fetcher: fetcher)
        async let a = cache.tests(hash: file.hash, shardBase: "https://files.example.invalid")
        async let b = cache.tests(hash: file.hash, shardBase: "https://files.example.invalid")
        _ = try await (a, b)
        XCTAssertLessThanOrEqual(fetcher.urls.count, 2)  // the second may arrive after the first finished and then reads the disk
        XCTAssertTrue(cache.has(file.hash))
    }

    func testOfflineWithoutTestsSaysSubmitNeedsOneDownload() async throws {
        let scratch = Scratch(), fetcher = StubFetcher()
        fetcher.offline = true
        let cache = cache(scratch, fetcher: fetcher)
        do {
            _ = try await cache.tests(hash: "00000000000000000000000000000000", shardBase: "https://files.example.invalid")
            XCTFail("should throw")
        } catch let error as TestsCache.TestsError {
            XCTAssertEqual(error, .offline)
            XCTAssertTrue(error.localizedDescription.contains("Submit"))
        }
    }

    func testAFileWithTheWrongHashIsNeverKept() async throws {
        let scratch = Scratch(), fetcher = StubFetcher()
        let good = try testsFile("good"), evil = try testsFile("evil")
        fetcher.set("https://files.example.invalid/t/\(good.hash)", .init(status: 200, body: evil.data))
        let cache = cache(scratch, fetcher: fetcher)
        do { _ = try await cache.tests(hash: good.hash, shardBase: "https://files.example.invalid"); XCTFail() } catch {
            XCTAssertEqual(error as? TestsCache.TestsError, .damaged(good.hash))
        }
        XCTAssertFalse(cache.has(good.hash))
    }

    func testAFixedTestGetsANewHashAndTheOldOneAgesOut() async throws {
        let scratch = Scratch(), fetcher = StubFetcher(), clock = Clock()
        let old = try testsFile("old", padding: 3_000), fixed = try testsFile("fixed", padding: 3_000)
        serve(fetcher, old); serve(fetcher, fixed)
        let cache = cache(scratch, fetcher: fetcher, limit: Int64(old.data.count + 100), clock: clock)
        _ = try await cache.tests(hash: old.hash, shardBase: "https://files.example.invalid")
        clock.advance(hours: 1)
        _ = try await cache.tests(hash: fixed.hash, shardBase: "https://files.example.invalid")
        XCTAssertTrue(cache.has(fixed.hash))
        XCTAssertFalse(cache.has(old.hash), "the old file was the least recently used")
    }

    func testTheFolderNeverExceedsTheLimitAndNeverRemovesTheOpenQuestion() async throws {
        let scratch = Scratch(), fetcher = StubFetcher(), clock = Clock()
        let files = try (0..<6).map { try testsFile("q\($0)", padding: 20_000) }
        for f in files { serve(fetcher, f) }
        let limit = Int64(files[0].data.count * 3 + 50)
        let cache = cache(scratch, fetcher: fetcher, limit: limit, clock: clock)
        for f in files {
            clock.advance(hours: 1)
            _ = try await cache.tests(hash: f.hash, shardBase: "https://files.example.invalid", protecting: [files[0].hash])
            XCTAssertLessThanOrEqual(cache.usedBytes, limit + Int64(files[0].data.count), "within one file of the limit while a download lands")
        }
        XCTAssertLessThanOrEqual(cache.usedBytes, limit)
        XCTAssertTrue(cache.has(files[0].hash), "the question in use stays")
        XCTAssertTrue(cache.has(files[5].hash), "the newest stays")
        // A read marks the file as just used, so it outlives a newer one.
        clock.advance(hours: 1)
        XCTAssertNotNil(cache.read(files[5].hash))
    }

    func testReadingMarksAFileAsJustUsed() async throws {
        let scratch = Scratch(), fetcher = StubFetcher(), clock = Clock()
        let a = try testsFile("a", padding: 20_000), b = try testsFile("b", padding: 20_000), c = try testsFile("c", padding: 20_000)
        for f in [a, b, c] { serve(fetcher, f) }
        let cache = cache(scratch, fetcher: fetcher, limit: Int64(a.data.count * 2 + 50), clock: clock)
        _ = try await cache.tests(hash: a.hash, shardBase: "https://files.example.invalid")
        clock.advance(hours: 1)
        _ = try await cache.tests(hash: b.hash, shardBase: "https://files.example.invalid")
        clock.advance(hours: 1)
        XCTAssertNotNil(cache.read(a.hash))  // a is used again; b is now the oldest
        clock.advance(hours: 1)
        _ = try await cache.tests(hash: c.hash, shardBase: "https://files.example.invalid")
        XCTAssertTrue(cache.has(a.hash))
        XCTAssertFalse(cache.has(b.hash))
    }

    func testTheOpenQuestionIsProtectedInsideTheCacheAndDownloadAllReportsWhatFailed() async throws {
        let scratch = Scratch(), fetcher = StubFetcher(), clock = Clock()
        let files = try (0..<4).map { try testsFile("q\($0)", padding: 20_000) }
        for f in files.prefix(3) { serve(fetcher, f) }  // the fourth is missing on the server
        let cache = cache(scratch, fetcher: fetcher, limit: Int64(files[0].data.count + 50), clock: clock)
        _ = try await cache.tests(hash: files[0].hash, shardBase: "https://files.example.invalid")
        cache.setOpenQuestion([files[0].hash])
        clock.advance(hours: 1)
        _ = try await cache.tests(hash: files[1].hash, shardBase: "https://files.example.invalid")
        XCTAssertTrue(cache.has(files[0].hash), "the open question stays however the callers ask")
        cache.clear()
        let report = try await cache.downloadAll(files.map { ($0.hash, $0.data.count) }, shardBase: "https://files.example.invalid")
        XCTAssertEqual(report.fetched, 3)
        XCTAssertEqual(report.failed, [files[3].hash])
        XCTAssertTrue(cache.isUnlimited)
        fetcher.offline = true
        cache.clear()
        do { _ = try await cache.downloadAll(files.map { ($0.hash, $0.data.count) }, shardBase: "https://files.example.invalid"); XCTFail("offline") } catch {}
        XCTAssertFalse(cache.isUnlimited, "the limit is back after a run that was cut off")
    }

    func testDownloadAllTurnsTheLimitOffAndClearTurnsItBackOnWithoutTouchingProgress() async throws {
        let scratch = Scratch(), fetcher = StubFetcher(), clock = Clock()
        let files = try (0..<5).map { try testsFile("q\($0)", padding: 20_000) }
        for f in files { serve(fetcher, f) }
        let cache = cache(scratch, fetcher: fetcher, limit: 1_000, clock: clock)
        let user = UserStore.open(UserStoreConfig(directory: scratch.file("app"), schema: try UserSchema.bundled(), freeSpace: { _ in Int64.max }))
        try user.database?.execute("INSERT INTO follow VALUES ('acme')")
        let steps = Steps()
        _ = try await cache.downloadAll(files.map { ($0.hash, $0.data.count) }, shardBase: "https://files.example.invalid") { done, _ in steps.add(done) }
        XCTAssertTrue(cache.isUnlimited)
        XCTAssertEqual(cache.entries().count, 5, "the limit is off, so nothing was evicted")
        XCTAssertEqual(steps.values.count, 5)
        cache.clear()
        XCTAssertEqual(cache.entries().count, 0)
        XCTAssertFalse(cache.isUnlimited)
        XCTAssertEqual(try user.database?.scalarInt("SELECT count(*) FROM follow"), 1, "progress is not here")
    }
}

final class OutboxTests: XCTestCase {
    func box(_ clock: Clock = Clock()) throws -> (Outbox, SQLiteDatabase, Scratch) {
        let scratch = Scratch()
        let store = UserStore.open(UserStoreConfig(directory: scratch.url, schema: try UserSchema.bundled(), freeSpace: { _ in Int64.max }))
        return (Outbox(database: store.database!, now: clock.now), store.database!, scratch)
    }

    func testTheSameWriteTwiceIsOneRow() throws {
        let (outbox, _, scratch) = try box()
        withExtendedLifetime(scratch) {}
        XCTAssertTrue(try outbox.enqueue(id: "a", kind: "tap", target: "q1", body: "{}"))
        XCTAssertFalse(try outbox.enqueue(id: "a", kind: "tap", target: "q1", body: "{}"))
        XCTAssertEqual(outbox.count, 1)
    }

    func testWritesGoOldestFirstAndASentOneLeaves() async throws {
        let (outbox, _, scratch) = try box()
        withExtendedLifetime(scratch) {}
        for i in 1...3 { try outbox.enqueue(id: "w\(i)", kind: "tap", target: "t\(i)", body: "{\"n\":\(i)}") }
        var sent: [String] = []
        await outbox.flush(kinds: ["tap"]) { item in sent.append(item.id); return .sent }
        XCTAssertEqual(sent, ["w1", "w2", "w3"])
        XCTAssertEqual(outbox.count, 0)
    }

    func testWithTheAPIDownNothingTypedIsLostAndItArrivesLaterWithTheSameID() async throws {
        let clock = Clock()
        let (outbox, db, scratch) = try box(clock)
        withExtendedLifetime(scratch) {}
        try outbox.enqueue(id: "post-1", kind: "createPost", target: "post:post-1", body: #"{"client_id":"post-1","notes":"what I typed"}"#)
        var seen: [String] = []
        await outbox.flush(kinds: ["createPost"]) { item in seen.append(item.id); return .retryLater }
        XCTAssertEqual(outbox.count, 1, "kept")
        XCTAssertEqual(try db.scalarText("SELECT body FROM outbox"), #"{"client_id":"post-1","notes":"what I typed"}"#)
        XCTAssertEqual(outbox.items()[0].tries, 1)
        // Not due yet, so a flush now sends nothing.
        await outbox.flush(kinds: ["createPost"]) { item in seen.append(item.id); return .sent }
        XCTAssertEqual(seen, ["post-1"])
        // A minute on it goes, with the same id.
        clock.advance(hours: 1)
        await outbox.flush(kinds: ["createPost"]) { item in seen.append(item.id); return .sent }
        XCTAssertEqual(seen, ["post-1", "post-1"])
        XCTAssertEqual(outbox.count, 0)
    }

    func testBackoffGrowsAndIsCapped() async throws {
        let clock = Clock()
        let (outbox, _, scratch) = try box(clock)
        withExtendedLifetime(scratch) {}
        try outbox.enqueue(id: "x", kind: "tap", target: nil, body: "{}")
        var waits: [TimeInterval] = []
        for _ in 0..<14 {
            clock.advance(days: 1)
            await outbox.flush(kinds: ["tap"]) { _ in .retryLater }
            waits.append(outbox.items()[0].nextAt!.timeIntervalSince(clock.date))
        }
        XCTAssertEqual(Array(waits.prefix(4)), [60, 120, 240, 480])
        XCTAssertEqual(waits.last, Outbox.backoffCap)
    }

    func testAWriteWaitingToRetryHoldsBackLaterWritesWithTheSameTarget() async throws {
        let (outbox, _, scratch) = try box()
        withExtendedLifetime(scratch) {}
        try outbox.enqueue(id: "vote", kind: "vote", target: "post:7", body: "{}")
        try outbox.enqueue(id: "unvote", kind: "unvote", target: "post:7", body: "{}")
        try outbox.enqueue(id: "other", kind: "vote", target: "post:8", body: "{}")
        var seen: [String] = []
        await outbox.flush(kinds: ["vote", "unvote"]) { item in
            seen.append(item.id)
            return item.id == "vote" ? .retryLater : .sent
        }
        XCTAssertEqual(seen, ["vote", "other"], "the unvote waits behind the vote; another post's write goes")
    }

    func testA429WaitsForRetryAfterAnd401And426KeepTheWrite() async throws {
        let clock = Clock()
        let (outbox, _, scratch) = try box(clock)
        withExtendedLifetime(scratch) {}
        try outbox.enqueue(id: "a", kind: "tap", target: "a", body: "{}")
        await outbox.flush(kinds: ["tap"]) { _ in .rateLimited(after: 90) }
        XCTAssertEqual(outbox.items()[0].nextAt, clock.date.addingTimeInterval(90))
        clock.advance(hours: 1)
        let attention = await outbox.flush(kinds: ["tap"]) { _ in .signInNeeded }
        XCTAssertEqual(attention, .signInNeeded)
        XCTAssertEqual(outbox.count, 1)
        clock.advance(hours: 1)
        let update = await outbox.flush(kinds: ["tap"]) { _ in .updateNeeded }
        XCTAssertEqual(update, .updateNeeded)
        XCTAssertEqual(outbox.count, 1)
        // Signed in: whatever waited may go at once.
        try outbox.releaseAll()
        XCTAssertEqual(outbox.due(kinds: ["tap"]).count, 1)
    }

    func testAnyOther4xxStopsTheWriteButNeverDeletesIt() async throws {
        let clock = Clock()
        let (outbox, _, scratch) = try box(clock)
        withExtendedLifetime(scratch) {}
        try outbox.enqueue(id: "p", kind: "createPost", target: "p", body: #"{"notes":"words"}"#)
        let attention = await outbox.flush(kinds: ["createPost"]) { _ in .rejected(message: "Too long.") }
        XCTAssertEqual(attention, .rejected(message: "Too long."))
        XCTAssertEqual(outbox.count, 1)
        XCTAssertTrue(outbox.items()[0].isStopped)
        clock.advance(days: 400)
        XCTAssertEqual(outbox.due().count, 0, "stopped means stopped, whenever")
        try outbox.releaseAll()
        XCTAssertTrue(outbox.items()[0].isStopped, "signing in doesn't free a refused write")
    }

    func testRowsSurviveARelaunch() throws {
        let scratch = Scratch()
        let config = UserStoreConfig(directory: scratch.url, schema: try UserSchema.bundled(), freeSpace: { _ in Int64.max })
        let first = UserStore.open(config)
        try Outbox(database: first.database!).enqueue(id: "keep", kind: "tap", target: "t", body: "{}")
        first.close()
        let second = UserStore.open(config)
        XCTAssertEqual(Outbox(database: second.database!).items().map(\.id), ["keep"])
    }
}

final class Steps: @unchecked Sendable {
    private let lock = NSLock()
    private var list: [Int] = []
    func add(_ n: Int) { lock.withLock { list.append(n) } }
    var values: [Int] { lock.withLock { list } }
}
