import Foundation

/// The shard set that comes inside the app: the pointer as the Publisher signed it, and each shard as a file named by its hash.
/// First launch, a damaged catalog.db and a schema change all rebuild from it with no network.
public struct BundledShards: Sendable {
    public var folder: URL
    public init(folder: URL) { self.folder = folder }

    public static func inApp() -> BundledShards? { DataResources.shardsFolder().map(BundledShards.init) }

    public var pointerFile: URL { folder.appending(path: "latest.json") }
    public func file(hash: String) -> URL { folder.appending(path: hash) }

    public func pointer(_ verifier: PointerVerifier) -> VerifiedPointer? {
        guard let data = try? Data(contentsOf: pointerFile) else { return nil }
        return try? verifier.verify(data)
    }
}

public struct CatalogConfig: Sendable {
    public var directory: URL
    public var server: ServerConfig
    public var schema: CatalogSchema
    public var rules: ShardRules
    public var bundled: BundledShards?
    public var now: @Sendable () -> Date

    public init(
        directory: URL, server: ServerConfig, schema: CatalogSchema, rules: ShardRules, bundled: BundledShards?,
        now: @escaping @Sendable () -> Date = { Date() }
    ) {
        self.directory = directory; self.server = server; self.schema = schema; self.rules = rules; self.bundled = bundled; self.now = now
    }

    public static func standard(directory: URL, server: ServerConfig) throws -> CatalogConfig {
        CatalogConfig(directory: directory, server: server, schema: try .bundled(), rules: try .bundled(), bundled: .inApp())
    }

    public var file: URL { directory.appending(path: "catalog.db") }
    /// Downloaded shards, compressed, by hash. The full evidence shard is kept here for the delta to apply over.
    public var shardsFolder: URL { directory.appending(path: "shards", directoryHint: .isDirectory) }
    public var stateFile: URL { directory.appending(path: "sync-state.json") }
    public var scratch: URL { directory.appending(path: "tmp", directoryHint: .isDirectory) }
    public var verifier: PointerVerifier { PointerVerifier(config: server, schema: schema.version) }

    /// The pointer this Mac holds, read from files only: the last accepted one if it still verifies, else the bundled one. No
    /// database is opened, so the updater can ask before anything risky runs (rule 8).
    public func heldPointer() -> VerifiedPointer? {
        let state = SyncState.load(stateFile)
        if let data = state.pointer, let pointer = try? verifier.verify(data) { return pointer }
        return bundled?.pointer(verifier)
    }
}

/// catalog.db on disk: opened for reading, made again from shards whenever it can't be trusted. It is disposable; user.db is not
/// here and is never touched.
public final class CatalogFile: @unchecked Sendable {
    public let config: CatalogConfig
    private let lock = NSLock()
    /// Held by `fillPages`, so two fills never write the same pages at once.
    private let fillLock = NSLock()
    private var generationCounter = 0
    private var onReplaced: (@Sendable () -> Void)?

    public init(config: CatalogConfig) { self.config = config }

    /// Changes whenever the file was replaced by a rebuild, so a reader knows to open it again.
    public var generation: Int { lock.withLock { generationCounter } }

    /// Called after catalog.db has been replaced.
    public func setOnReplaced(_ handler: @escaping @Sendable () -> Void) { lock.withLock { onReplaced = handler } }

    // MARK: Checking

    /// Whether catalog.db is there and is this build's: the right file, the right schema number, and the tables and columns a screen
    /// needs. A quick look; the whole-file check runs in the background (`deepCheck`).
    public func isUsable() -> Bool {
        guard FileManager.default.fileExists(atPath: config.file.path), let db = try? SQLiteDatabase(path: config.file.path, queryOnly: true) else { return false }
        defer { db.close() }
        guard db.applicationID == CatalogSchema.applicationID, db.userVersion == config.schema.version else { return false }
        guard (try? db.scalarInt("SELECT count(*) FROM shard_state")) != nil, db.tableExists("question"), db.tableExists("question_page") else { return false }
        return hasEveryColumn(db)
    }

    /// A new column doesn't raise the schema number, and a shard fills only the columns a file has. So a file made before the column
    /// existed would never get it, and a read that names it would fail. Such a file is made again; the columns it has extra don't matter.
    private func hasEveryColumn(_ db: SQLiteDatabase) -> Bool {
        guard let wanted = try? SQLiteDatabase.inMemory() else { return false }
        defer { wanted.close() }
        guard (try? wanted.executeScript(config.schema.createSQL)) != nil, let tables = try? wanted.tableNames() else { return false }
        return tables.allSatisfy { table in
            guard let want = try? wanted.columns(of: table), let have = try? db.columns(of: table) else { return false }
            return Set(want.map(\.name)).isSubset(of: have.map(\.name))
        }
    }

    /// `PRAGMA quick_check` over the whole file: seconds on a big one, so not at launch.
    public func deepCheck() -> Bool {
        guard let db = try? SQLiteDatabase(path: config.file.path, queryOnly: true) else { return false }
        defer { db.close() }
        return db.quickCheck() == nil
    }

    // MARK: Opening

    /// Opens catalog.db for reading, with user.db attached read-only as `u` when it can be: a join that fails leaves rows with no
    /// marks, never no rows (rule 6).
    public func openReader(userDatabase: URL?) throws -> CatalogReader {
        // The generation is read before the file is opened: a replacement in between makes this reader look old, never new.
        let generation = self.generation
        let db = try SQLiteDatabase(path: config.file.path, uri: true, queryOnly: true)
        try? db.execute("PRAGMA mmap_size = 268435456")
        var attached = false
        if let userDatabase, FileManager.default.fileExists(atPath: userDatabase.path) {
            attached = (try? db.attachReadOnly(path: userDatabase.path, as: "u")) != nil
        }
        return CatalogReader(database: db, hasUser: attached, generation: generation)
    }

    /// A connection that can change catalog.db, for applying shards.
    func openWriter() throws -> SQLiteDatabase {
        try SQLiteDatabase(path: config.file.path)
    }

    // MARK: Making

    /// A new catalog.db from the shards, put in place of the old one in one move. Readers must open it again (`generation`).
    public func rebuild(from shards: [ShardFile]) throws {
        let fresh = config.directory.appending(path: "catalog.db.new")
        try? FileManager.default.removeItem(at: fresh)
        try FileManager.default.createDirectory(at: config.directory, withIntermediateDirectories: true)
        do {
            let db = try SQLiteDatabase(path: fresh.path, create: true)
            defer { db.close() }
            // WAL, so a reader is never held up by a sync's commit. The file is disposable and replaced whole, with its -wal and -shm
            // removed first (`install`).
            try db.execute("PRAGMA journal_mode = WAL")
            try db.transaction { try db.executeScript(config.schema.createSQL) }
            let applier = ShardApplier(rules: config.rules, schemaVersion: config.schema.version, now: config.now)
            try applier.apply(shards, to: db, scratch: config.scratch)
            try db.execute("PRAGMA optimize")
        } catch {
            try? FileManager.default.removeItem(at: fresh)
            throw error
        }
        try install(fresh)
    }

    /// An empty catalog.db with the schema: every screen has something to read while the first sync runs.
    public func makeEmpty() throws {
        let fresh = config.directory.appending(path: "catalog.db.new")
        try? FileManager.default.removeItem(at: fresh)
        try FileManager.default.createDirectory(at: config.directory, withIntermediateDirectories: true)
        let db = try SQLiteDatabase(path: fresh.path, create: true)
        try db.execute("PRAGMA journal_mode = WAL")
        try db.transaction { try db.executeScript(config.schema.createSQL) }
        try db.execute("PRAGMA wal_checkpoint(TRUNCATE)")
        db.close()
        try install(fresh)
    }

    private func install(_ fresh: URL) throws {
        for suffix in ["-journal", "-wal", "-shm"] { try? FileManager.default.removeItem(atPath: config.file.path + suffix) }
        if FileManager.default.fileExists(atPath: config.file.path) {
            do {
                _ = try FileManager.default.replaceItemAt(config.file, withItemAt: fresh)
            } catch {
                // A file that can't be replaced in place (read-only, say) is removed and the new one moved in.
                try FileManager.default.removeItem(at: config.file)
                try FileManager.default.moveItem(at: fresh, to: config.file)
            }
        } else {
            try FileManager.default.moveItem(at: fresh, to: config.file)
        }
        let handler = lock.withLock { () -> (@Sendable () -> Void)? in
            generationCounter += 1
            return onReplaced
        }
        handler?()
    }

    // MARK: Shard files

    /// Decompresses a compressed shard into the scratch folder as a SQLite file.
    func unpack(name: String, hash: String, compressed: Data) throws -> ShardFile {
        try FileManager.default.createDirectory(at: config.scratch, withIntermediateDirectories: true)
        let file = config.scratch.appending(path: "\(name)-\(hash).db")
        try Xz.decompress(compressed).write(to: file, options: .atomic)
        return ShardFile(name: name, hash: hash, file: file)
    }

    func cached(hash: String) -> Data? {
        guard let data = try? Data(contentsOf: config.shardsFolder.appending(path: hash)), fileHash(data) == hash else { return nil }
        return data
    }

    func keep(_ data: Data, hash: String) {
        try? FileManager.default.createDirectory(at: config.shardsFolder, withIntermediateDirectories: true)
        try? data.write(to: config.shardsFolder.appending(path: hash), options: .atomic)
    }

    /// Removes cached shards no pointer in `keep` names.
    func prune(keeping hashes: Set<String>) {
        for name in (try? FileManager.default.contentsOfDirectory(atPath: config.shardsFolder.path)) ?? [] where !hashes.contains(name) {
            try? FileManager.default.removeItem(at: config.shardsFolder.appending(path: name))
        }
    }

    func clearScratch() {
        try? FileManager.default.removeItem(at: config.scratch)
    }

    /// Everything a pointer names, from the bundle: its compressed bytes, checked against the hash in the pointer. `only` keeps the
    /// shards it names.
    func bundledShards(of pointer: VerifiedPointer, only: ((String) -> Bool)? = nil) -> [ShardFile]? {
        guard let bundle = config.bundled else { return nil }
        var files: [ShardFile] = []
        for (name, entry) in pointer.payload.shards.sorted(by: { $0.key < $1.key }) where config.rules.rule(for: name) != nil && only?(name) != false {
            guard let data = try? Data(contentsOf: bundle.file(hash: entry.h)), fileHash(data) == entry.h,
                  let shard = try? unpack(name: name, hash: entry.h, compressed: data) else { return nil }
            files.append(shard)
        }
        return files
    }

    /// The whole-file check, for after launch: a file that fails it is made again from the bundle (or empty, for the next sync to
    /// fill), and readers are told. Returns whether it had to.
    @discardableResult
    public func repairIfDamaged() -> Bool {
        guard FileManager.default.fileExists(atPath: config.file.path), !deepCheck() else { return false }
        try? FileManager.default.removeItem(at: config.file)
        for suffix in ["-journal", "-wal", "-shm"] { try? FileManager.default.removeItem(atPath: config.file.path + suffix) }
        _ = try? ensureUsable()
        let handler = lock.withLock { () -> (@Sendable () -> Void)? in
            generationCounter += 1
            return onReplaced
        }
        handler?()
        return true
    }

    /// Makes catalog.db usable now, from the bundle when there is one (the first launch, a damaged file, a schema change).
    /// Without a bundle an empty file is made, and the first sync fills it. Returns the seq of the bundled pointer.
    ///
    /// `pagesLater` leaves the question pages out: they are nine tenths of the build, so the app's first screen shows in about a second
    /// and `fillPages` adds them after it, in the background.
    @discardableResult
    public func ensureUsable(pagesLater: Bool = false) throws -> Int? {
        if isUsable() { return nil }
        try? FileManager.default.removeItem(at: config.file)
        if let bundle = config.bundled, let pointer = bundle.pointer(config.verifier),
           let shards = bundledShards(of: pointer, only: pagesLater ? { ShardRules.bucket(of: $0) == nil } : nil)
        {
            defer { clearScratch() }
            try rebuild(from: shards)
            var state = SyncState.load(config.stateFile)
            state.floor = max(state.floor, pointer.payload.seq)
            if state.pointer == nil || (try? config.verifier.verify(state.pointer ?? Data()))?.payload.seq ?? 0 < pointer.payload.seq {
                state.pointer = pointer.envelope
                state.etag = nil
            }
            state.save(config.stateFile)
            return pointer.payload.seq
        }
        try makeEmpty()
        return nil
    }

    /// Adds the question pages the bundle has and catalog.db lacks, in one transaction: what `ensureUsable(pagesLater:)` left out, or
    /// what a fill cut short by a quit left. Pages a sync has applied are never put back to the bundle's. Returns whether it added any.
    @discardableResult
    public func fillPages() throws -> Bool {
        fillLock.lock()
        defer { fillLock.unlock() }
        guard let bundle = config.bundled, let pointer = bundle.pointer(config.verifier), isUsable() else { return false }
        let applied = appliedShards()
        let missing = Set(pointer.payload.shards.keys.filter { ShardRules.bucket(of: $0) != nil && !applied.contains($0) })
        guard !missing.isEmpty else { return false }
        defer { clearScratch() }
        guard let shards = bundledShards(of: pointer, only: { missing.contains($0) }) else { throw ApplyError.missingPart("the question pages that came with the app") }
        let db = try openWriter()
        defer { db.close() }
        try ShardApplier(rules: config.rules, schemaVersion: config.schema.version, now: config.now).apply(shards, to: db, scratch: config.scratch)
        // The pages went through catalog.db-wal, a log as big as they are: copied in and emptied now, as a sync's apply does.
        try? db.execute("PRAGMA wal_checkpoint(TRUNCATE)")
        return true
    }

    /// The shards catalog.db holds, by name.
    private func appliedShards() -> Set<String> {
        guard let db = try? SQLiteDatabase(path: config.file.path, queryOnly: true) else { return [] }
        defer { db.close() }
        var names: Set<String> = []
        try? db.forEachRow("SELECT name FROM shard_state") { names.insert($0.text(0)) }
        return names
    }
}

/// A read-only connection to catalog.db, with user.db attached as `u` when that worked.
public final class CatalogReader: @unchecked Sendable {
    public let database: SQLiteDatabase
    /// user.db is attached: joins with `u.` tables work. False means rows come without marks.
    public let hasUser: Bool
    public let generation: Int

    init(database: SQLiteDatabase, hasUser: Bool, generation: Int) {
        self.database = database; self.hasUser = hasUser; self.generation = generation
    }

    public func close() { database.close() }
}
