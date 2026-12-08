import XCTest
@testable import OpenGrindData

final class UserStoreTests: XCTestCase {
    let clock = Clock()

    func config(_ scratch: Scratch, schema: UserSchema? = nil, space: Int64? = nil) throws -> UserStoreConfig {
        var config = UserStoreConfig(
            directory: scratch.url, schema: try schema ?? UserSchema.bundled(), now: clock.now, freeSpace: { _ in space ?? Int64.max })
        config.keepPreMigration = 3
        return config
    }

    /// The schema one version on from this build's, as the next release might add to it.
    func nextSchema() throws -> UserSchema {
        let now = try UserSchema.bundled()
        let number = now.version + 1
        var sql = now.createSQL.replacingOccurrences(of: "PRAGMA user_version = \(now.version);", with: "PRAGMA user_version = \(number);")
        sql += "\nCREATE TABLE note (question_id TEXT PRIMARY KEY, body TEXT NOT NULL) STRICT, WITHOUT ROWID;\n"
        sql = sql.replacingOccurrences(of: "CREATE TABLE follow (company_id TEXT PRIMARY KEY) STRICT, WITHOUT ROWID;", with: "CREATE TABLE follow (company_id TEXT PRIMARY KEY, since TEXT) STRICT, WITHOUT ROWID;")
        var steps = now.steps
        steps[now.version] = [
            "CREATE TABLE note (question_id TEXT PRIMARY KEY, body TEXT NOT NULL) STRICT, WITHOUT ROWID",
            "ALTER TABLE follow ADD COLUMN since TEXT",
        ]
        return UserSchema(version: number, createSQL: sql, steps: steps)
    }

    // MARK: Fresh files

    func testNewDatabaseHasTheSchemaAndIsMarkedNew() throws {
        let scratch = Scratch()
        let store = UserStore.open(try config(scratch))
        XCTAssertEqual(store.mode, .readWrite)
        XCTAssertTrue(store.isNew)
        XCTAssertEqual(store.notices, [])
        let db = try XCTUnwrap(store.database)
        XCTAssertEqual(db.userVersion, try UserSchema.bundled().version)
        XCTAssertEqual(db.applicationID, UserSchema.applicationID)
        XCTAssertEqual(try db.tableNames().count, 21)
        // Strict: a wrong type is refused, a CHECK is enforced.
        XCTAssertThrowsError(try db.execute("INSERT INTO mark VALUES ('q', 'bogus', '2026-11-01T09:00:00Z')"))
        XCTAssertThrowsError(try db.execute("INSERT INTO mark VALUES ('q', 'solved', 'yesterday')"))
    }

    func testReopeningKeepsRowsAndIsNotNew() throws {
        let scratch = Scratch()
        let first = UserStore.open(try config(scratch))
        try first.database?.execute("INSERT INTO follow VALUES ('acme')")
        first.close()
        let second = UserStore.open(try config(scratch))
        XCTAssertFalse(second.isNew)
        XCTAssertEqual(try second.database?.scalarInt("SELECT count(*) FROM follow"), 1)
    }

    func testAnEmptyFileCountsAsNew() throws {
        let scratch = Scratch()
        FileManager.default.createFile(atPath: scratch.file("user.db").path, contents: Data())
        let store = UserStore.open(try config(scratch))
        XCTAssertTrue(store.isNew)
        XCTAssertEqual(store.mode, .readWrite)
    }

    // MARK: Newer file

    func testANewerFileOpensReadOnlyAndNothingIsWritten() throws {
        let scratch = Scratch()
        let next = try nextSchema()
        let newer = UserStore.open(try config(scratch, schema: next))
        try newer.database?.execute("INSERT INTO follow (company_id) VALUES ('acme')")
        newer.close()
        let before = try Data(contentsOf: scratch.file("user.db"))
        let backupsBefore = try FileManager.default.contentsOfDirectory(atPath: scratch.file("backups").path).sorted()

        let old = UserStore.open(try config(scratch))  // an app that only knows the version before
        XCTAssertEqual(old.mode, .readOnly)
        XCTAssertFalse(old.canWrite)
        XCTAssertEqual(old.notices, [.newerThanApp(fileVersion: try UserSchema.bundled().version + 1, appVersion: try UserSchema.bundled().version)])
        XCTAssertEqual(try old.database?.scalarInt("SELECT count(*) FROM follow"), 1, "progress still shows")
        XCTAssertThrowsError(try old.database?.execute("INSERT INTO follow (company_id) VALUES ('other')"))
        XCTAssertEqual(try old.repoint(former: ["a": "b"]), 0, "no write path runs")
        old.close()
        XCTAssertEqual(try Data(contentsOf: scratch.file("user.db")), before, "the file is byte for byte as it was")
        XCTAssertEqual(try FileManager.default.contentsOfDirectory(atPath: scratch.file("backups").path).sorted(), backupsBefore, "no snapshot is taken either")
    }

    func testANewerFileIsLeftAloneEvenIfItAlsoLooksDamaged() throws {
        let scratch = Scratch()
        let newer = UserStore.open(try config(scratch, schema: try nextSchema()))
        for i in 0..<400 { try newer.database?.execute("INSERT INTO follow (company_id) VALUES (?)", [.t("company-\(i)")]) }
        newer.close()
        var bytes = try Data(contentsOf: scratch.file("user.db"))
        for i in 4096..<(4096 + 2000) { bytes[i] = 0xFF }
        try bytes.write(to: scratch.file("user.db"))
        let old = UserStore.open(try config(scratch))
        XCTAssertEqual(old.mode, .readOnly, "it's the newer app's file to repair, not this one's")
        XCTAssertEqual(old.notices, [.newerThanApp(fileVersion: try UserSchema.bundled().version + 1, appVersion: try UserSchema.bundled().version)])
        XCTAssertFalse(try FileManager.default.contentsOfDirectory(atPath: scratch.url.path).contains { $0.hasPrefix("user.db.damaged") })
        XCTAssertEqual(try Data(contentsOf: scratch.file("user.db")), bytes)
    }

    func testTwoThreadsNeverShareATransaction() throws {
        let scratch = Scratch()
        let store = UserStore.open(try config(scratch))
        let db = try XCTUnwrap(store.database)
        struct Boom: Error {}
        let group = DispatchGroup()
        for round in 0..<20 {
            group.enter()
            DispatchQueue.global().async {
                defer { group.leave() }
                // One thread rolls back; the other must still keep everything it wrote.
                _ = try? db.transaction {
                    try db.execute("INSERT OR IGNORE INTO follow VALUES (?)", [.t("rolled-back-\(round)")])
                    throw Boom()
                }
            }
            group.enter()
            DispatchQueue.global().async {
                defer { group.leave() }
                try? db.transaction {
                    try db.execute("INSERT OR IGNORE INTO follow VALUES (?)", [.t("kept-\(round)")])
                }
            }
        }
        group.wait()
        XCTAssertEqual(try db.scalarInt("SELECT count(*) FROM follow WHERE company_id LIKE 'kept-%'"), 20)
        XCTAssertEqual(try db.scalarInt("SELECT count(*) FROM follow WHERE company_id LIKE 'rolled-back-%'"), 0)
    }

    // MARK: Damage

    func testADamagedFileIsSetAsideAndTheNewestGoodSnapshotComesBack() throws {
        let scratch = Scratch()
        let first = UserStore.open(try config(scratch))
        try first.database?.execute("INSERT INTO follow VALUES ('day-one')")
        first.close()  // a daily snapshot was taken at open, before the insert
        clock.advance(days: 1)
        let second = UserStore.open(try config(scratch))
        try second.database?.execute("INSERT INTO follow VALUES ('day-two')")
        second.close()
        clock.advance(days: 1)
        // The file is damaged between launches.
        try Data("this is not a database at all, but it is longer than a header".utf8).write(to: scratch.file("user.db"))

        let third = UserStore.open(try config(scratch))
        XCTAssertEqual(third.mode, .readWrite)
        guard case .restoredFromSnapshot(let date, let aside)? = third.notices.first else { return XCTFail("\(third.notices)") }
        XCTAssertEqual(UserTime.string(date), "2026-11-09T10:00:00Z", "the newest good snapshot is the one taken on day two's open")
        XCTAssertTrue(aside.hasPrefix("user.db.damaged-"))
        XCTAssertTrue(FileManager.default.fileExists(atPath: scratch.file(aside).path), "never deleted")
        // The snapshot of day two was taken before 'day-two' was inserted, so it holds day-one only.
        XCTAssertEqual(try third.database?.query("SELECT company_id FROM follow").compactMap { $0[0].text }, ["day-one"])
    }

    func testADamagedSnapshotIsSkipped() throws {
        let scratch = Scratch()
        let first = UserStore.open(try config(scratch))
        try first.database?.execute("INSERT INTO follow VALUES ('keep')")
        first.close()
        clock.advance(days: 1)
        let second = UserStore.open(try config(scratch))
        second.close()
        // Break the newest snapshot.
        let newest = second.snapshots().max { $0.date < $1.date }!
        try Data("garbage garbage garbage garbage garbage garbage".utf8).write(to: newest.url)
        try Data("garbage".utf8).write(to: scratch.file("user.db"))
        clock.advance(days: 1)
        let store = UserStore.open(try config(scratch))
        guard case .restoredFromSnapshot(let date, _)? = store.notices.first else { return XCTFail("\(store.notices)") }
        XCTAssertEqual(UserTime.string(date), "2026-11-08T10:00:00Z", "the older, good one")
    }

    func testDamageWithNoSnapshotStartsFreshAndKeepsTheDamagedFile() throws {
        let scratch = Scratch()
        try Data("garbage garbage garbage garbage garbage garbage".utf8).write(to: scratch.file("user.db"))
        let store = UserStore.open(try config(scratch))
        guard case .damagedNoSnapshot(let aside)? = store.notices.first else { return XCTFail("\(store.notices)") }
        XCTAssertTrue(FileManager.default.fileExists(atPath: scratch.file(aside).path))
        XCTAssertEqual(store.mode, .readWrite)
        XCTAssertTrue(store.isNew, "empty, so the old files may be imported again")
    }

    func testADatabaseThatFailsItsQuickCheckCountsAsDamaged() throws {
        let scratch = Scratch()
        let first = UserStore.open(try config(scratch))
        for i in 0..<400 { try first.database?.execute("INSERT INTO follow VALUES (?)", [.t("company-\(i)")]) }
        first.close()
        var bytes = try Data(contentsOf: scratch.file("user.db"))
        XCTAssertGreaterThan(bytes.count, 8192)
        for i in 4096..<(4096 + 2000) { bytes[i] = 0xFF }  // overwrite a page after the header
        try bytes.write(to: scratch.file("user.db"))
        clock.advance(days: 1)
        let store = UserStore.open(try config(scratch))
        XCTAssertTrue(store.notices.contains { if case .restoredFromSnapshot = $0 { true } else { false } } || store.notices.contains { if case .damagedNoSnapshot = $0 { true } else { false } }, "\(store.notices)")
        XCTAssertEqual(store.mode, .readWrite)
        XCTAssertNil(store.database?.quickCheck())
    }

    // MARK: Snapshots

    func testDailySnapshotsKeepSevenAndTakeOnePerDay() throws {
        let scratch = Scratch()
        for _ in 0..<10 {
            UserStore.open(try config(scratch)).close()
            clock.advance(days: 1)
        }
        let again = UserStore.open(try config(scratch))
        let daily = again.snapshots().filter(\.isDaily)
        XCTAssertEqual(daily.count, 7)
        // Opening twice in one day adds nothing.
        again.close()
        let more = UserStore.open(try config(scratch))
        XCTAssertEqual(more.snapshots().filter(\.isDaily).count, 7)
    }

    func testNoSnapshotWhenTheDiskIsNearlyFull() throws {
        let scratch = Scratch()
        let store = UserStore.open(try config(scratch, space: 1_000_000))
        XCTAssertEqual(store.snapshots().count, 0)
        XCTAssertEqual(store.mode, .readWrite, "the app still opens")
    }

    // MARK: Upgrades

    func testUpgradeRunsInOneTransactionAfterASnapshotAndKeepsRows() throws {
        let scratch = Scratch()
        try Fixtures.makeUserDB(at: scratch.file("user.db"), from: Fixtures.userVersions()[0].url)
        let next = try nextSchema()
        let store = UserStore.open(try config(scratch, schema: next))
        XCTAssertEqual(store.mode, .readWrite)
        XCTAssertEqual(store.notices, [])
        XCTAssertEqual(store.database?.userVersion, next.version)
        XCTAssertTrue(store.database!.tableExists("note"))
        let pre = store.snapshots().filter { !$0.isDaily }
        XCTAssertEqual(pre.count, 1, "a snapshot of the old file was taken")
        let snap = try SQLiteDatabase(path: pre[0].url.path, readOnly: true)
        XCTAssertEqual(snap.userVersion, 1)
        XCTAssertEqual(try snap.scalarInt("SELECT count(*) FROM mark"), 3)
    }

    func testAFailedUpgradeLeavesTheOldFileAndSetsProgressAside() throws {
        let scratch = Scratch()
        try Fixtures.makeUserDB(at: scratch.file("user.db"), from: Fixtures.userVersions()[0].url)
        let before = try Data(contentsOf: scratch.file("user.db"))
        var failing = try config(scratch, schema: try nextSchema())
        failing.failMigrationAfterStatements = 1  // the first statement ran, the second didn't: a crash between them
        let store = UserStore.open(failing)
        XCTAssertEqual(store.mode, .unavailable)
        XCTAssertNil(store.database)
        guard case .migrationFailed? = store.notices.first else { return XCTFail("\(store.notices)") }
        store.close()
        XCTAssertEqual(try Data(contentsOf: scratch.file("user.db")), before, "rolled back to the byte")
        // The next launch tries again, and works.
        let retry = UserStore.open(try config(scratch, schema: try nextSchema()))
        XCTAssertEqual(retry.mode, .readWrite)
        XCTAssertEqual(retry.database?.userVersion, try nextSchema().version)
    }

    func testAPowerCutMidUpgradeLeavesTheOldDatabase() throws {
        let scratch = Scratch()
        let live = scratch.file("user.db")
        try Fixtures.makeUserDB(at: live, from: Fixtures.userVersions()[0].url)
        // Start the upgrade by hand and copy the files while the transaction is open: what a power cut would leave.
        let db = try SQLiteDatabase(path: live.path)
        try db.execute("BEGIN IMMEDIATE")
        try db.execute("CREATE TABLE note (question_id TEXT PRIMARY KEY, body TEXT NOT NULL) STRICT, WITHOUT ROWID")
        try db.execute("ALTER TABLE follow ADD COLUMN since TEXT")
        try db.setUserVersion(2)
        for i in 0..<300 { try db.execute("INSERT INTO note VALUES (?, 'x')", [.t("q\(i)")]) }
        let crashed = Scratch()
        for suffix in ["", "-journal"] {
            let source = URL(fileURLWithPath: live.path + suffix)
            if FileManager.default.fileExists(atPath: source.path) {
                try FileManager.default.copyItem(at: source, to: crashed.file("user.db" + suffix))
            }
        }
        try db.execute("ROLLBACK")
        db.close()
        let recovered = try SQLiteDatabase(path: crashed.file("user.db").path)
        XCTAssertEqual(recovered.userVersion, 1)
        XCTAssertFalse(recovered.tableExists("note"))
        XCTAssertEqual(try recovered.scalarInt("SELECT count(*) FROM mark"), 3)
        XCTAssertNil(recovered.quickCheck())
    }

    func testNoRoomForTheSnapshotMeansNoUpgradeAndReadOnlyProgress() throws {
        let scratch = Scratch()
        try Fixtures.makeUserDB(at: scratch.file("user.db"), from: Fixtures.userVersions()[0].url)
        let before = try Data(contentsOf: scratch.file("user.db"))
        let store = UserStore.open(try config(scratch, schema: try nextSchema(), space: 1_000))
        XCTAssertEqual(store.mode, .readOnly)
        guard case .notEnoughSpace? = store.notices.first else { return XCTFail("\(store.notices)") }
        XCTAssertEqual(try store.database?.scalarInt("SELECT count(*) FROM mark"), 3)
        XCTAssertThrowsError(try store.database?.execute("DELETE FROM mark"))
        store.close()
        XCTAssertEqual(try Data(contentsOf: scratch.file("user.db")), before)
    }

    func testAnUpgradeThatIsNotAdditiveIsRefused() throws {
        let scratch = Scratch()
        try Fixtures.makeUserDB(at: scratch.file("user.db"), from: Fixtures.userVersions()[0].url)
        var bad = try nextSchema()
        bad.steps[bad.version - 1] = ["ALTER TABLE follow RENAME COLUMN company_id TO company"]
        let before = try Data(contentsOf: scratch.file("user.db"))
        let store = UserStore.open(try config(scratch, schema: bad))
        XCTAssertEqual(store.mode, .unavailable)
        guard case .migrationFailed(let why)? = store.notices.first else { return XCTFail("\(store.notices)") }
        XCTAssertTrue(why.contains("not additive") || why.contains("changed"), why)
        store.close()
        XCTAssertEqual(try Data(contentsOf: scratch.file("user.db")), before)
    }

    func testAnUpgradeThatMissesTheCurrentSchemaIsRefused() throws {
        let scratch = Scratch()
        try Fixtures.makeUserDB(at: scratch.file("user.db"), from: Fixtures.userVersions()[0].url)
        let next = try nextSchema()
        var forgetful = next
        forgetful.steps[next.version - 1] = ["CREATE TABLE note (question_id TEXT PRIMARY KEY, body TEXT NOT NULL) STRICT, WITHOUT ROWID"]
        let store = UserStore.open(try config(scratch, schema: forgetful))
        XCTAssertEqual(store.mode, .unavailable, "the step list and user.sql must agree")
    }

    func testMissingStepIsAFailureNotACrash() throws {
        let scratch = Scratch()
        try Fixtures.makeUserDB(at: scratch.file("user.db"), from: Fixtures.userVersions()[0].url)
        let next = try nextSchema()
        let store = UserStore.open(try config(scratch, schema: UserSchema(version: next.version, createSQL: next.createSQL, steps: [:])))
        XCTAssertEqual(store.mode, .unavailable)
        guard case .migrationFailed? = store.notices.first else { return XCTFail("\(store.notices)") }
    }

    // MARK: The upgrade-path set

    /// A sample database from every released version must upgrade to this build's schema with every row reading back the same.
    /// A release that only works on a fresh install fails here. The set starts at version 1.
    func testEveryReleasedVersionUpgradesWithProgressUnchanged() throws {
        let versions = Fixtures.userVersions()
        XCTAssertFalse(versions.isEmpty, "the set starts at version 1")
        XCTAssertEqual(versions.first?.version, 1)
        for sample in versions {
            let scratch = Scratch()
            try Fixtures.makeUserDB(at: scratch.file("user.db"), from: sample.url)
            let original = try SQLiteDatabase(path: scratch.file("user.db").path)
            XCTAssertEqual(original.userVersion, sample.version, "\(sample.url.lastPathComponent) names its own version")
            let expected = try Fixtures.dump(original)
            original.close()

            let schema = try UserSchema.bundled()
            let store = UserStore.open(try config(scratch, schema: schema))
            XCTAssertEqual(store.mode, .readWrite, "v\(sample.version): \(store.notices)")
            XCTAssertEqual(store.notices, [], "v\(sample.version)")
            let db = try XCTUnwrap(store.database)
            XCTAssertEqual(db.userVersion, schema.version)
            // Same rows, read by the old file's own columns.
            let reference = try SQLiteDatabase(path: scratch.file("reference.db").path, create: true)
            try reference.executeScript(String(contentsOf: sample.url, encoding: .utf8))
            let now = try Fixtures.dump(db, columnsOf: reference)
            XCTAssertEqual(now, expected, "v\(sample.version): progress reads back the same")
            // And the result has the current schema.
            let fresh = try schema.makeEmpty()
            XCTAssertEqual(try SchemaGuard.differencesFromFresh(migrated: db, fresh: fresh), [])
        }
    }

    func testAFileAtVersionThreeUpgradesWithStoryDraftsAddedAndItsRowsKept() throws {
        let scratch = Scratch()
        let schema = try UserSchema.bundled()
        // What the version before this one wrote: the schema without the story_draft table.
        var sql = schema.createSQL.replacingOccurrences(of: "PRAGMA user_version = \(schema.version);", with: "PRAGMA user_version = 3;")
        sql = String(sql[..<(try XCTUnwrap(sql.range(of: "CREATE TABLE story_draft")).lowerBound)])
        let old = try SQLiteDatabase(path: scratch.file("user.db").path, create: true)
        try old.executeScript(sql)
        try old.execute("INSERT INTO follow VALUES ('kept')")
        old.close()
        let store = UserStore.open(try config(scratch))
        XCTAssertEqual(store.mode, .readWrite, "\(store.notices)")
        XCTAssertEqual(store.notices, [])
        let db = try XCTUnwrap(store.database)
        XCTAssertEqual(db.userVersion, schema.version)
        XCTAssertEqual(try db.scalarInt("SELECT count(*) FROM follow"), 1)
        XCTAssertEqual(try db.scalarInt("SELECT count(*) FROM story_draft"), 0)
        try db.execute("INSERT INTO story_draft (kind, target, situation, at) VALUES ('new', 'q', 'a', '2026-11-01T09:00:00Z')")
        XCTAssertThrowsError(try db.execute("INSERT INTO story_draft (kind, target, at) VALUES ('new', 'q', '2026-11-01T09:00:00Z')"), "one draft to a kind and target")
        XCTAssertEqual(try SchemaGuard.differencesFromFresh(migrated: db, fresh: try schema.makeEmpty()), [])
    }

    func testTheReleasedSchemaIsAdditiveOverEverySample() throws {
        let schema = try UserSchema.bundled()
        let fresh = try schema.makeEmpty()
        for sample in Fixtures.userVersions() {
            let old = try SQLiteDatabase.inMemory()
            try old.executeScript(String(contentsOf: sample.url, encoding: .utf8))
            XCTAssertEqual(try SchemaGuard.additiveProblems(old: old, new: fresh), [], "user.sql must only add to v\(sample.version)")
        }
    }

    func testStepsExistForEveryVersionBelowTheCurrentOne() throws {
        let schema = try UserSchema.bundled()
        for sample in Fixtures.userVersions() where sample.version < schema.version {
            XCTAssertNotNil(schema.path(from: sample.version), "no upgrade from v\(sample.version)")
        }
    }
}

final class UserStoreReviewTests: XCTestCase {
    let clock = Clock()
    func config(_ scratch: Scratch, schema: UserSchema? = nil) throws -> UserStoreConfig {
        UserStoreConfig(directory: scratch.url, schema: try schema ?? UserSchema.bundled(), now: clock.now, freeSpace: { _ in Int64.max })
    }

    func testAMissingUserDBWithGoodSnapshotsRestoresTheNewestNotAnEmptyFile() throws {
        let scratch = Scratch()
        let first = UserStore.open(try config(scratch))
        try first.database?.execute("INSERT INTO follow VALUES ('keep-me')")
        first.close()
        clock.advance(days: 1)
        let second = UserStore.open(try config(scratch))  // takes the day-two snapshot, which holds 'keep-me'
        second.close()
        try FileManager.default.removeItem(at: scratch.file("user.db"))  // lost: a failed restore, a deleted file
        clock.advance(days: 1)
        let third = UserStore.open(try config(scratch))
        XCTAssertFalse(third.isNew, "not a new install")
        guard case .restoredAfterLoss? = third.notices.first else { return XCTFail("\(third.notices)") }
        XCTAssertEqual(try third.database?.query("SELECT company_id FROM follow").compactMap { $0[0].text }, ["keep-me"])
    }

    func testADamagedFileIsNotMovedAsideBeforeTheSnapshotIsInPlace() throws {
        let scratch = Scratch()
        UserStore.open(try config(scratch)).close()
        clock.advance(days: 1)
        UserStore.open(try config(scratch)).close()
        try Data("garbage garbage garbage garbage garbage garbage".utf8).write(to: scratch.file("user.db"))
        clock.advance(days: 1)
        let store = UserStore.open(try config(scratch))
        XCTAssertEqual(store.mode, .readWrite)
        XCTAssertTrue(FileManager.default.fileExists(atPath: scratch.file("user.db").path))
        XCTAssertFalse(FileManager.default.fileExists(atPath: scratch.file("user.db.restoring").path))
    }

    func testRepointingRunsInsideTheUpgradeAndCoversFlagsPostsAndTheOutbox() throws {
        let scratch = Scratch()
        try Fixtures.makeUserDB(at: scratch.file("user.db"), from: Fixtures.userVersions()[0].url)
        let db = try SQLiteDatabase(path: scratch.file("user.db").path)
        try db.executeScript("""
            INSERT INTO mark VALUES ('merged-away', 'solved', '2026-11-01T09:00:00Z');
            INSERT INTO my_flag VALUES ('f1', 'merged-away', 'other', NULL, 'open', NULL, '2026-11-01T09:00:00Z', NULL);
            UPDATE my_post SET body = '{"client_id":"aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa","rounds":[{"questions":[{"question_id":"merged-away"}]}]}';
            INSERT INTO outbox (id, kind, target, body) VALUES ('t1', 'tap', 'tap:merged-away', '{"question_id":"merged-away","company_id":"acme","month":"2026-10"}');
            UPDATE draft SET body = '{"note":"merged-away","rounds":[{"questions":[{"id":"merged-away"}]}]}';
            """)
        db.close()
        var next = try UserStoreTests().nextSchema()
        next.steps[next.version - 1] = ["CREATE TABLE note (question_id TEXT PRIMARY KEY, body TEXT NOT NULL) STRICT, WITHOUT ROWID", "ALTER TABLE follow ADD COLUMN since TEXT"]
        var cfg = try config(scratch, schema: next)
        cfg.afterSteps = { try UserStore.repoint(former: ["merged-away": "kept"], in: $0) }
        let store = UserStore.open(cfg)
        XCTAssertEqual(store.mode, .readWrite, "\(store.notices)")
        let d = try XCTUnwrap(store.database)
        XCTAssertEqual(try d.query("SELECT question_id FROM mark WHERE question_id IN ('kept','merged-away')").compactMap { $0[0].text }, ["kept"])
        XCTAssertEqual(try d.scalarText("SELECT question_id FROM my_flag WHERE client_id = 'f1'"), "kept")
        XCTAssertTrue(try d.scalarText("SELECT body FROM my_post")!.contains("\"kept\""))
        XCTAssertTrue(try d.scalarText("SELECT body FROM outbox WHERE id = 't1'")!.contains("\"kept\""))
        XCTAssertEqual(try d.scalarText("SELECT target FROM outbox WHERE id = 't1'"), "tap:kept")
        let draft = try d.scalarText("SELECT body FROM draft")!
        XCTAssertTrue(draft.contains("\"id\":\"kept\"") && draft.contains("\"note\":\"merged-away\""), "only the id field moves: \(draft)")
    }

    func testAStepThatEditsRowsOrAddsATriggerIsRefused() throws {
        for step in ["DELETE FROM mark", "CREATE TRIGGER t AFTER INSERT ON mark BEGIN DELETE FROM follow; END"] {
            let scratch = Scratch()
            try Fixtures.makeUserDB(at: scratch.file("user.db"), from: Fixtures.userVersions()[0].url)
            var next = try UserStoreTests().nextSchema()
            next.steps[next.version - 1] = ["CREATE TABLE note (question_id TEXT PRIMARY KEY, body TEXT NOT NULL) STRICT, WITHOUT ROWID", "ALTER TABLE follow ADD COLUMN since TEXT", step]
            let store = UserStore.open(try config(scratch, schema: next))
            XCTAssertEqual(store.mode, .unavailable, step)
        }
    }

    func testAnUpgradeThatDropsAnIndexTheFreshSchemaHasIsRefused() throws {
        let scratch = Scratch()
        try Fixtures.makeUserDB(at: scratch.file("user.db"), from: Fixtures.userVersions()[0].url)
        var next = try UserStoreTests().nextSchema()
        // The fresh schema has an index the migrated file lacks (drop it in the step; additive check also catches it).
        next.steps[next.version - 1] = ["CREATE TABLE note (question_id TEXT PRIMARY KEY, body TEXT NOT NULL) STRICT, WITHOUT ROWID", "ALTER TABLE follow ADD COLUMN since TEXT", "DROP INDEX attempt_by_question"]
        XCTAssertEqual(UserStore.open(try config(scratch, schema: next)).mode, .unavailable)
    }
}
