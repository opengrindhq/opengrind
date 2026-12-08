import XCTest
@testable import OpenGrindData

final class LaunchGuardTests: XCTestCase {
    func guardFor(_ scratch: Scratch, version: String = "1.0.0") -> LaunchGuard {
        LaunchGuard(file: scratch.file("launch-state.json"), version: version)
    }

    func testACrashLoopReachesTheBundledCatalogAtTwoAndTheRecoveryScreenAtThree() {
        let scratch = Scratch()
        var decisions: [LaunchGuard.Decision] = []
        for _ in 0..<5 { decisions.append(guardFor(scratch).begin().decision) }  // none reaches the first screen
        XCTAssertEqual(decisions, [.normal, .normal, .bundledCatalog, .recovery, .recovery])
    }

    func testReachingTheFirstScreenResetsTheCount() {
        let scratch = Scratch()
        _ = guardFor(scratch).begin()
        _ = guardFor(scratch).begin()
        let third = guardFor(scratch)
        XCTAssertEqual(third.begin().decision, .bundledCatalog)
        third.reachedFirstScreen()
        XCTAssertEqual(guardFor(scratch).begin().decision, .normal)
    }

    func testTheStepItStoppedAtIsRemembered() {
        let scratch = Scratch()
        let first = guardFor(scratch)
        _ = first.begin()
        first.step("opening-catalog")
        XCTAssertEqual(guardFor(scratch).begin().previousStep, "opening-catalog")
    }

    func testRecoveryKeepsTheFailingStepHoweverOftenItIsOpened() {
        let scratch = Scratch()
        for _ in 0..<3 { let g = guardFor(scratch); _ = g.begin(); g.step("opening-catalog") }  // three launches stopped there
        for _ in 0..<5 {
            let g = guardFor(scratch)
            let launch = g.begin()
            XCTAssertEqual(launch.decision, .recovery)
            XCTAssertEqual(launch.previousStep, "opening-catalog")
            g.step("updater")  // the recovery launch's own steps must not overwrite what the failing launches reported
        }
    }

    func testANewVersionGetsAFreshStart() {
        let scratch = Scratch()
        for _ in 0..<4 { _ = guardFor(scratch).begin() }
        XCTAssertEqual(guardFor(scratch).begin().decision, .recovery)
        XCTAssertEqual(guardFor(scratch, version: "1.0.1").begin().decision, .normal, "the fix gets a try")
    }

    func testAnUnreadableFileCountsAsNoCrashes() throws {
        let scratch = Scratch()
        try Data("{not json".utf8).write(to: scratch.file("launch-state.json"))
        XCTAssertEqual(guardFor(scratch).begin().decision, .normal)
    }
}

final class FormerIDTests: XCTestCase {
    func store() throws -> UserStore {
        let scratch = Scratch()
        retained.append(scratch)
        return UserStore.open(UserStoreConfig(directory: scratch.url, schema: try UserSchema.bundled(), freeSpace: { _ in Int64.max }))
    }
    var retained: [Scratch] = []

    func testProgressUnderAFormerIDReadsBackOnTheKeptQuestion() throws {
        let store = try store()
        let db = try XCTUnwrap(store.database)
        try db.executeScript("""
            INSERT INTO mark VALUES ('old', 'solved', '2026-11-01T09:00:00Z');
            INSERT INTO question_status VALUES ('old', 3, '2026-11-01T09:00:00Z');
            INSERT INTO attempt VALUES ('s1', 'old', 'practice', '2026-11-01T08:00:00Z', NULL, NULL, NULL, NULL);
            INSERT INTO my_list VALUES ('l1', 'L', NULL, '2026-11-01T08:00:00Z');
            INSERT INTO my_list_item VALUES ('l1', 0, 'old', NULL, NULL);
            INSERT INTO draft VALUES (1, '{"rounds":[{"questions":[{"id":"old"}]}]}');
            INSERT INTO my_tap VALUES ('old', 'acme', '2026-10', NULL, NULL, NULL, '2026-11-01T09:00:00Z');
            """)
        XCTAssertGreaterThan(try store.repoint(former: ["old": "kept"]), 0)
        XCTAssertEqual(try db.query("SELECT question_id, status FROM mark").map { [$0[0].text!, $0[1].text!] }, [["kept", "solved"]])
        XCTAssertEqual(try db.query("SELECT question_id FROM question_status").compactMap { $0[0].text }, ["kept"])
        XCTAssertEqual(try db.query("SELECT question_id FROM attempt").compactMap { $0[0].text }, ["kept"])
        XCTAssertEqual(try db.query("SELECT question_id FROM my_list_item").compactMap { $0[0].text }, ["kept"])
        XCTAssertEqual(try db.query("SELECT question_id FROM my_tap").compactMap { $0[0].text }, ["kept"])
        XCTAssertTrue(try db.scalarText("SELECT body FROM draft")!.contains("\"kept\""))
        // A second run changes nothing.
        let before = try Fixtures.dump(db)
        XCTAssertEqual(try store.repoint(former: ["old": "kept"]), 0)
        XCTAssertEqual(try Fixtures.dump(db), before)
    }

    func testWhenBothIdsHaveProgressEveryAttemptStaysAndTheBetterStatusWins() throws {
        let store = try store()
        let db = try XCTUnwrap(store.database)
        try db.executeScript("""
            INSERT INTO mark VALUES ('old', 'solved', '2026-11-01T09:00:00Z'), ('kept', 'attempted', '2026-11-05T09:00:00Z');
            INSERT INTO question_status VALUES ('old', 3, '2026-11-01T09:00:00Z'), ('kept', 1, NULL);
            INSERT INTO attempt VALUES ('s1', 'old', 'practice', '2026-11-01T08:00:00Z', NULL, NULL, NULL, NULL), ('s2', 'kept', 'learn', '2026-11-05T08:00:00Z', NULL, NULL, NULL, NULL);
            INSERT INTO my_list VALUES ('l1', 'L', NULL, '2026-11-01T08:00:00Z');
            INSERT INTO my_list_item VALUES ('l1', 0, 'old', NULL, NULL), ('l1', 1, 'x', NULL, NULL), ('l1', 2, 'kept', NULL, NULL);
            """)
        _ = try store.repoint(former: ["old": "kept"])
        XCTAssertEqual(try db.query("SELECT question_id, status FROM mark").map { [$0[0].text!, $0[1].text!] }, [["kept", "solved"]], "the better status")
        XCTAssertEqual(try db.query("SELECT status, last_solved FROM question_status").map { [$0[0].int!, $0[1].text ?? "-"] as [Any] }.count, 1)
        XCTAssertEqual(try db.scalarInt("SELECT status FROM question_status WHERE question_id = 'kept'"), 3)
        XCTAssertEqual(try db.scalarText("SELECT last_solved FROM question_status WHERE question_id = 'kept'"), "2026-11-01T09:00:00Z")
        XCTAssertEqual(try db.scalarInt("SELECT count(*) FROM attempt WHERE question_id = 'kept'"), 2, "every attempt is kept")
        XCTAssertEqual(try db.query("SELECT question_id FROM my_list_item ORDER BY pos").compactMap { $0[0].text }, ["kept", "x"], "one item for the question")
    }

    func testAChainOfMergesLandsOnTheLastKeptQuestion() throws {
        let store = try store()
        let db = try XCTUnwrap(store.database)
        try db.execute("INSERT INTO mark VALUES ('a', 'solved', '2026-11-01T09:00:00Z')")
        _ = try store.repoint(former: ["a": "b", "b": "c"])
        XCTAssertEqual(try db.query("SELECT question_id FROM mark").compactMap { $0[0].text }, ["c"])
    }

    func testAFormerIDThatArrivesLaterMapsTheSameWay() throws {
        let store = try store()
        let db = try XCTUnwrap(store.database)
        _ = try store.repoint(former: ["old": "kept"])
        try db.execute("INSERT INTO mark VALUES ('old', 'attempted', '2026-11-06T09:00:00Z')")  // an old outbox or shard brings it back
        _ = try store.repoint(former: ["old": "kept"])
        XCTAssertEqual(try db.query("SELECT question_id FROM mark").compactMap { $0[0].text }, ["kept"])
    }
}

final class ImportGuardTests: XCTestCase {
    func testASlowImportIsNotCountedAsCrashesAndGivesUpAfterThreeUnfinishedTries() {
        let scratch = Scratch()
        let guardian = LaunchGuard(file: scratch.file("launch-state.json"), version: "1.0.0")
        for attempt in 1...4 {
            XCTAssertEqual(guardian.begin().decision, .normal, "never recovery while importing")
            XCTAssertEqual(guardian.beginImport(), attempt)  // force-quit before it finished
        }
        XCTAssertGreaterThan(4, LaunchGuard.importTries)
        guardian.importFinished()
        XCTAssertEqual(guardian.beginImport(), 1)
    }
}
