import Foundation

/// Something the person should be told about user.db, in the order it happened.
public enum UserNotice: Sendable, Equatable {
    /// The file was written by a newer OpenGrind. It is open read-only; saving waits for the update.
    case newerThanApp(fileVersion: Int, appVersion: Int)
    /// The file was damaged. It was set aside, and progress went back to this snapshot.
    case restoredFromSnapshot(date: Date, damagedFile: String)
    /// The file was missing while snapshots existed (a failed restore, a lost file): the newest good snapshot is back.
    case restoredAfterLoss(date: Date)
    /// The file was damaged and no snapshot was good. A new empty file is in use; the damaged one is kept.
    case damagedNoSnapshot(damagedFile: String)
    /// The upgrade failed and was undone. The old file is untouched, but progress is set aside and saving waits.
    case migrationFailed(String)
    /// There was no room to take a snapshot, so the upgrade didn't run. Progress shows; saving waits.
    case notEnoughSpace(needed: Int64)
    /// The file couldn't be opened at all (permissions, a full disk). Progress is set aside.
    case cannotOpen(String)
}

/// How a launch may use user.db.
public enum UserMode: Sendable, Equatable {
    case readWrite
    /// Reads work, nothing is written.
    case readOnly
    /// Not opened: progress is set aside until the next launch.
    case unavailable
}

/// Where user.db and its snapshots live, and what the launch may rely on.
public struct UserStoreConfig: Sendable {
    public var directory: URL
    public var schema: UserSchema
    public var now: @Sendable () -> Date
    /// Free bytes on the volume holding `directory`; nil when it can't be told.
    public var freeSpace: @Sendable (URL) -> Int64?
    /// Snapshots kept: before each upgrade, and daily.
    public var keepPreMigration = 3
    public var keepDaily = 7
    /// Runs inside the upgrade's transaction, after the steps and before the checks: merged questions' former ids are re-pointed here, so
    /// the upgrade and the move stand or fall together.
    public var afterSteps: (@Sendable (SQLiteDatabase) throws -> Void)?
    /// Test hook: fail the upgrade after this many statements, as a crash would.
    public var failMigrationAfterStatements: Int?

    public init(
        directory: URL, schema: UserSchema, now: @escaping @Sendable () -> Date = { Date() },
        freeSpace: @escaping @Sendable (URL) -> Int64? = UserStoreConfig.systemFreeSpace
    ) {
        self.directory = directory
        self.schema = schema
        self.now = now
        self.freeSpace = freeSpace
    }

    public static let systemFreeSpace: @Sendable (URL) -> Int64? = { url in
        let values = try? url.resourceValues(forKeys: [.volumeAvailableCapacityForImportantUsageKey])
        return values?.volumeAvailableCapacityForImportantUsage
    }

    public var file: URL { directory.appending(path: "user.db", directoryHint: .notDirectory) }
    public var backups: URL { directory.appending(path: "backups", directoryHint: .isDirectory) }
}

/// Opens user.db as follows: a quick check each launch, a snapshot before an upgrade, the upgrade in
/// one transaction, a damaged file set aside and the newest good snapshot put back, a newer file left alone.
public final class UserStore: @unchecked Sendable {
    public let config: UserStoreConfig
    /// Nil only when `mode` is `.unavailable`.
    public private(set) var database: SQLiteDatabase?
    public private(set) var mode: UserMode
    public private(set) var notices: [UserNotice]
    /// The file was made this launch, so it is empty and old files may be imported into it.
    public private(set) var isNew: Bool
    /// The version the file had when it was opened, before any upgrade.
    public private(set) var openedAtVersion: Int?
    /// Fills a new file before it goes live (`open(_:seed:)`).
    private var seed: ((SQLiteDatabase) throws -> Void)?

    private init(config: UserStoreConfig, database: SQLiteDatabase?, mode: UserMode, notices: [UserNotice], isNew: Bool, openedAtVersion: Int?) {
        self.config = config
        self.database = database
        self.mode = mode
        self.notices = notices
        self.isNew = isNew
        self.openedAtVersion = openedAtVersion
    }

    public var canWrite: Bool { mode == .readWrite }

    // MARK: Opening

    /// `seed` runs on a file made now, in its own transaction, before it takes the name user.db: if it throws, no file is made and
    /// the next launch tries again. This is how old progress files come in without a window where the new file is empty.
    public static func open(_ config: UserStoreConfig, seed: ((SQLiteDatabase) throws -> Void)? = nil) -> UserStore {
        let store = UserStore(config: config, database: nil, mode: .unavailable, notices: [], isNew: false, openedAtVersion: nil)
        store.seed = seed
        do {
            try FileManager.default.createDirectory(at: config.backups, withIntermediateDirectories: true)
        } catch {
            store.notices.append(.cannotOpen(error.localizedDescription))
            return store
        }
        store.openFile(allowRestore: true)
        if store.mode == .readWrite { store.takeDailySnapshot() }
        return store
    }

    private func openFile(allowRestore: Bool) {
        let file = config.file
        guard FileManager.default.fileExists(atPath: file.path) else {
            // A missing file with good snapshots is a loss to repair, not a new install: the newest good snapshot comes back.
            if allowRestore, let restore = prepareRestore() {
                do {
                    try FileManager.default.moveItem(at: restore.temporary, to: file)
                    notices.append(.restoredAfterLoss(date: restore.snapshot.date))
                    openFile(allowRestore: false)
                    return
                } catch {}
            }
            createFresh()
            return
        }
        // A file from a newer app is judged from its header with a read-only open, before anything opens it for writing.
        if let probe = Self.probe(file), probe.applicationID == UserSchema.applicationID, probe.version > config.schema.version {
            openedAtVersion = probe.version
            do {
                database = try SQLiteDatabase(path: file.path, readOnly: true)
                mode = .readOnly
                notices.append(.newerThanApp(fileVersion: probe.version, appVersion: config.schema.version))
            } catch {
                notices.append(.cannotOpen(error.localizedDescription))
                mode = .unavailable
            }
            return
        }
        let db: SQLiteDatabase
        do {
            db = try SQLiteDatabase(path: file.path)
        } catch let error as SQLiteError where error.isCorruption {
            damaged(allowRestore: allowRestore)
            return
        } catch {
            notices.append(.cannotOpen(error.localizedDescription))
            mode = .unavailable
            return
        }
        // Anything SQLite can't tell us here is a reason to leave the file alone, never to treat it as empty or damaged.
        let tables: [String], version: Int, applicationID: Int
        do {
            tables = try db.tableNames()
            version = try db.scalarInt("PRAGMA user_version")
            applicationID = try db.scalarInt("PRAGMA application_id")
        } catch let error as SQLiteError where error.isCorruption {
            db.close()
            damaged(allowRestore: allowRestore)
            return
        } catch {
            db.close()
            notices.append(.cannotOpen(error.localizedDescription))
            mode = .unavailable
            return
        }
        // An empty file (nothing was ever written) is a new database. It is set aside, not deleted.
        if tables.isEmpty, version == 0, applicationID == 0 {
            db.close()
            _ = setAside()
            createFresh()
            return
        }
        if applicationID != UserSchema.applicationID {
            db.close()
            damaged(allowRestore: allowRestore)
            return
        }
        // A file from a newer app is left alone before anything else is asked of it, a failed check included.
        if version > config.schema.version {
            db.close()
            openedAtVersion = version
            do {
                database = try SQLiteDatabase(path: file.path, readOnly: true)
                mode = .readOnly
                notices.append(.newerThanApp(fileVersion: version, appVersion: config.schema.version))
            } catch {
                notices.append(.cannotOpen(error.localizedDescription))
                mode = .unavailable
            }
            return
        }
        switch db.health() {
        case .sound: break
        case .damaged:
            db.close()
            damaged(allowRestore: allowRestore)
            return
        case .unknown(let why):
            // Busy, an I/O error: nothing says the file is bad, so it is left exactly as it is.
            db.close()
            notices.append(.cannotOpen(why))
            mode = .unavailable
            return
        }
        openedAtVersion = version
        if version < config.schema.version {
            migrate(db, from: version)
            return
        }
        database = db
        mode = .readWrite
        try? db.execute("PRAGMA foreign_keys = ON")
    }

    private func createFresh() {
        let temporary = config.directory.appending(path: "user.db.new")
        try? FileManager.default.removeItem(at: temporary)
        do {
            let db = try SQLiteDatabase(path: temporary.path, create: true)
            try db.transaction { try db.executeScript(config.schema.createSQL) }
            if let seed { try db.transaction { try seed(db) } }
            guard db.quickCheck() == nil, db.userVersion == config.schema.version else {
                throw DataError.schemaUnreadable("a new user.db failed its own check")
            }
            db.close()
            try FileManager.default.moveItem(at: temporary, to: config.file)
            database = try SQLiteDatabase(path: config.file.path)
            try database?.execute("PRAGMA foreign_keys = ON")
            mode = .readWrite
            isNew = true
            openedAtVersion = config.schema.version
        } catch {
            try? FileManager.default.removeItem(at: temporary)
            notices.append(.cannotOpen(error.localizedDescription))
            mode = .unavailable
        }
    }

    // MARK: Damage

    private func damaged(allowRestore: Bool) {
        // The snapshot is copied to user.db.restoring before the damaged file moves, so a failed copy never leaves user.db absent.
        let restore = allowRestore ? prepareRestore() : nil
        let aside = setAside()
        if let restore {
            do {
                try FileManager.default.moveItem(at: restore.temporary, to: config.file)
                notices.append(.restoredFromSnapshot(date: restore.snapshot.date, damagedFile: aside))
                // The snapshot may be older than this build: the normal path upgrades it.
                openFile(allowRestore: false)
                return
            } catch {
                try? FileManager.default.removeItem(at: restore.temporary)
            }
        }
        notices.append(.damagedNoSnapshot(damagedFile: aside))
        createFresh()
    }

    /// The newest good snapshot, already copied beside user.db as `user.db.restoring`; nil when none can be.
    private func prepareRestore() -> (snapshot: Snapshot, temporary: URL)? {
        let temporary = config.directory.appending(path: "user.db.restoring")
        for snapshot in snapshots().sorted(by: { $0.date > $1.date }) where snapshotIsGood(snapshot.url) {
            try? FileManager.default.removeItem(at: temporary)
            do {
                try FileManager.default.copyItem(at: snapshot.url, to: temporary)
                return (snapshot, temporary)
            } catch {
                try? FileManager.default.removeItem(at: temporary)
            }
        }
        return nil
    }

    /// `user_version` and `application_id` from a read-only open, or nil if that can't be done.
    static func probe(_ file: URL) -> (version: Int, applicationID: Int)? {
        guard let db = try? SQLiteDatabase(path: file.path, readOnly: true) else { return nil }
        defer { db.close() }
        guard let version = try? db.scalarInt("PRAGMA user_version"), let id = try? db.scalarInt("PRAGMA application_id") else { return nil }
        return (version, id)
    }

    /// Moves the damaged file, and its journal, out of the way. Never deletes. Returns the new name.
    private func setAside() -> String {
        let stamp = UserTime.stamp(config.now())
        var name = "user.db.damaged-\(stamp)"
        var counter = 1
        while FileManager.default.fileExists(atPath: config.directory.appending(path: name).path) {
            counter += 1
            name = "user.db.damaged-\(stamp)-\(counter)"
        }
        let target = config.directory.appending(path: name)
        try? FileManager.default.moveItem(at: config.file, to: target)
        for suffix in ["-journal", "-wal", "-shm"] {
            let extra = URL(fileURLWithPath: config.file.path + suffix)
            if FileManager.default.fileExists(atPath: extra.path) {
                try? FileManager.default.moveItem(at: extra, to: URL(fileURLWithPath: target.path + suffix))
            }
        }
        return name
    }

    private func snapshotIsGood(_ url: URL) -> Bool {
        guard let db = try? SQLiteDatabase(path: url.path, readOnly: true) else { return false }
        defer { db.close() }
        return db.applicationID == UserSchema.applicationID && db.health() == .sound && db.userVersion >= 1 && db.userVersion <= config.schema.version
    }

    // MARK: Upgrade

    private func migrate(_ db: SQLiteDatabase, from version: Int) {
        guard let path = config.schema.path(from: version) else {
            db.close()
            notices.append(.migrationFailed("No upgrade is defined from version \(version) to \(config.schema.version)."))
            mode = .unavailable
            return
        }
        let size = Int64((try? config.file.resourceValues(forKeys: [.fileSizeKey]).fileSize) ?? 0)
        let needed = size * 2 + 1_048_576
        if let free = config.freeSpace(config.directory), free < needed {
            db.close()
            notices.append(.notEnoughSpace(needed: needed))
            if let readOnly = try? SQLiteDatabase(path: config.file.path, readOnly: true) {
                database = readOnly
                mode = .readOnly
            } else {
                mode = .unavailable
            }
            return
        }
        do {
            try snapshot(db, name: "pre-v\(version)-\(UserTime.stamp(config.now())).db")
        } catch {
            db.close()
            prune(prefix: "pre-", keep: config.keepPreMigration)
            // Only a full disk is "no room"; anything else is reported as what it was.
            if let sql = error as? SQLiteError, sql.isFull {
                notices.append(.notEnoughSpace(needed: needed))
            } else {
                notices.append(.migrationFailed("A snapshot couldn't be taken first, so nothing was changed: \(error.localizedDescription)"))
            }
            if let readOnly = try? SQLiteDatabase(path: config.file.path, readOnly: true) {
                database = readOnly
                mode = .readOnly
            } else {
                mode = .unavailable
            }
            return
        }
        do {
            try upgrade(db, path: path)
            database = db
            try? db.execute("PRAGMA foreign_keys = ON")
            mode = .readWrite
            prune(prefix: "pre-", keep: config.keepPreMigration)
        } catch {
            db.close()
            prune(prefix: "pre-", keep: config.keepPreMigration)
            notices.append(.migrationFailed(error.localizedDescription))
            mode = .unavailable
        }
    }

    struct MigrationError: Error, LocalizedError {
        var errorDescription: String?
    }

    /// Every step, the new version number, and the checks, in one transaction: any failure leaves the old file.
    private func upgrade(_ db: SQLiteDatabase, path: [(from: Int, statements: [String])]) throws {
        let fresh = try config.schema.makeEmpty()
        defer { fresh.close() }
        try db.transaction {
            let before = try SQLiteDatabase.inMemory()
            defer { before.close() }
            try copySchema(from: db, to: before)
            // A step adds; it does not touch rows that were there. Row counts of the old tables must come out the same.
            let rowsBefore = try Dictionary(uniqueKeysWithValues: before.tableNames().map { ($0, try db.scalarInt("SELECT count(*) FROM \"\($0)\"")) })
            var count = 0
            for step in path {
                for statement in step.statements {
                    if let limit = config.failMigrationAfterStatements, count >= limit {
                        throw MigrationError(errorDescription: "stopped after \(count) statements (test)")
                    }
                    try db.execute(statement)
                    count += 1
                }
            }
            try db.setUserVersion(config.schema.version)
            try config.afterSteps?(db)
            for (table, was) in rowsBefore.sorted(by: { $0.key < $1.key }) where try db.scalarInt("SELECT count(*) FROM \"\(table)\"") != was {
                throw MigrationError(errorDescription: "The upgrade is not additive: it changed the rows of \(table).")
            }
            let problems = try SchemaGuard.additiveProblems(old: before, new: db)
            if !problems.isEmpty { throw MigrationError(errorDescription: "The upgrade is not additive: " + problems.joined(separator: "; ")) }
            let missing = try SchemaGuard.differencesFromFresh(migrated: db, fresh: fresh)
            if !missing.isEmpty { throw MigrationError(errorDescription: "The upgrade does not reach the current schema: " + missing.joined(separator: "; ")) }
            let violations = try db.query("PRAGMA foreign_key_check")
            if !violations.isEmpty { throw MigrationError(errorDescription: "The upgrade left rows that break a key.") }
            if let problem = db.quickCheck() { throw MigrationError(errorDescription: "The upgraded file failed its check: \(problem)") }
        }
    }

    /// The tables and indexes of `source`, without rows, in `target`.
    private func copySchema(from source: SQLiteDatabase, to target: SQLiteDatabase) throws {
        var statements: [String] = []
        try source.forEachRow("SELECT sql FROM sqlite_master WHERE sql IS NOT NULL AND name NOT LIKE 'sqlite_%' ORDER BY CASE type WHEN 'table' THEN 0 ELSE 1 END, rowid") {
            statements.append($0.text(0))
        }
        for statement in statements { try target.execute(statement) }
    }

    // MARK: Snapshots

    public struct Snapshot: Sendable, Equatable {
        public var url: URL
        public var date: Date
        public var isDaily: Bool
    }

    /// Every snapshot on disk, whatever its state.
    public func snapshots() -> [Snapshot] {
        let names = (try? FileManager.default.contentsOfDirectory(atPath: config.backups.path)) ?? []
        return names.compactMap { name in
            guard name.hasSuffix(".db") else { return nil }
            let stem = String(name.dropLast(3))
            let isDaily = stem.hasPrefix("daily-")
            guard isDaily || stem.hasPrefix("pre-v") else { return nil }
            let stamp = String(stem.split(separator: "-").suffix(2).joined(separator: "-"))
            guard let date = UserTime.date(stamp: stamp) else { return nil }
            return Snapshot(url: config.backups.appending(path: name), date: date, isDaily: isDaily)
        }
    }

    /// Copies the open database with SQLite's backup call and checks the copy: it opens, passes the quick check, and holds as
    /// many rows in each table as the original.
    private func snapshot(_ db: SQLiteDatabase, name: String) throws {
        let url = config.backups.appending(path: name)
        let temporary = config.backups.appending(path: name + ".partial")
        try? FileManager.default.removeItem(at: temporary)
        try db.backup(to: temporary.path)
        do {
            let copy = try SQLiteDatabase(path: temporary.path, readOnly: true)
            defer { copy.close() }
            guard copy.quickCheck() == nil else { throw MigrationError(errorDescription: "the snapshot failed its check") }
            for table in try db.tableNames() {
                let a = try db.scalarInt("SELECT count(*) FROM \"\(table)\""), b = try copy.scalarInt("SELECT count(*) FROM \"\(table)\"")
                guard a == b else { throw MigrationError(errorDescription: "the snapshot of \(table) differs") }
            }
        } catch {
            try? FileManager.default.removeItem(at: temporary)
            throw error
        }
        try? FileManager.default.removeItem(at: url)
        try FileManager.default.moveItem(at: temporary, to: url)
    }

    private func takeDailySnapshot() {
        guard let database, mode == .readWrite else { return }
        let today = String(UserTime.stamp(config.now()).prefix(8))
        let have = snapshots().contains { $0.isDaily && String(UserTime.stamp($0.date).prefix(8)) == today }
        if !have {
            if let free = config.freeSpace(config.directory), free < 8 * 1_048_576 { return }
            try? snapshot(database, name: "daily-\(UserTime.stamp(config.now())).db")
        }
        prune(prefix: "daily-", keep: config.keepDaily)
        // Leftovers of a snapshot that was cut short.
        for name in (try? FileManager.default.contentsOfDirectory(atPath: config.backups.path)) ?? [] where name.hasSuffix(".partial") {
            try? FileManager.default.removeItem(at: config.backups.appending(path: name))
        }
    }

    /// Keeps the newest `keep` snapshots that are good, and removes the rest, bad ones included: the only good snapshot is never
    /// the one removed, and a bad or far-future one doesn't take a slot.
    private func prune(prefix: String, keep: Int) {
        let mine = snapshots().filter { $0.url.lastPathComponent.hasPrefix(prefix) }.sorted { $0.date > $1.date }
        var kept = 0
        for snapshot in mine {
            if kept < keep, snapshotIsGood(snapshot.url) { kept += 1 } else { try? FileManager.default.removeItem(at: snapshot.url) }
        }
    }

    /// Closes the file. Snapshots stay.
    public func close() {
        database?.close()
        database = nil
        mode = .unavailable
    }
}
