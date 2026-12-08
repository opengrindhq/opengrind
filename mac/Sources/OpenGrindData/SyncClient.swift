import Foundation
import SQLite3

/// What a sync did, for the log and Settings. None of it is shown in front of a page: the person is told nothing when a sync fails.
public enum SyncOutcome: Sendable, Equatable {
    /// Nothing could be reached. Everything works from what is on this Mac.
    case offline
    /// A pointer was refused (unsigned, wrong key, older seq, wrong schema). The data is as it was.
    case unusable(String)
    case upToDate(seq: Int)
    case updated(seq: Int, shards: [String])
    /// A named file wasn't there (still named after a second look) or arrived wrong. Tried again at the next sync.
    case retryLater(String)
    /// The shards could not be applied; the data is as it was. `count` in a row.
    case applyFailed(count: Int, reason: String)
    /// Three applies in a row failed, so catalog.db was made again from every shard.
    case rebuilt(seq: Int)
}

/// Keeps catalog.db in step with the signed pointer: ask whether the pointer changed, check it, fetch only the shards
/// whose hash differs, and apply them in one transaction. Reads never wait on it.
public actor SyncClient {
    public static let failuresBeforeRebuild = 3

    public let catalog: CatalogFile
    private let fetcher: any Fetching
    nonisolated let appVersion: String
    private var running = false

    public init(catalog: CatalogFile, fetcher: any Fetching, appVersion: String) {
        self.catalog = catalog
        self.fetcher = fetcher
        self.appVersion = appVersion
    }

    private var config: CatalogConfig { catalog.config }

    // MARK: Versions

    /// What the signed pointer says about this build, for the banner and the required screen.
    public enum UpdateStatus: Sendable, Equatable {
        case current
        /// Older than `latest`: a quiet banner, never during a session.
        case available(latest: String, notes: String?)
        /// Older than `min`: the one blocking screen.
        case required(minimum: String, notes: String?)
    }

    public nonisolated func updateStatus() -> UpdateStatus {
        guard let app = currentPointer()?.payload.mac else { return .current }
        func parts(_ v: String) -> [Int] { v.split(separator: ".").map { Int($0) ?? 0 } }
        let mine = parts(appVersion)
        func older(_ a: [Int], than b: [Int]) -> Bool {
            for i in 0..<max(a.count, b.count) {
                let x = i < a.count ? a[i] : 0, y = i < b.count ? b[i] : 0
                if x != y { return x < y }
            }
            return false
        }
        if older(mine, than: parts(app.min)) { return .required(minimum: app.min, notes: app.notes) }
        if older(mine, than: parts(app.latest)) { return .available(latest: app.latest, notes: app.notes) }
        return .current
    }

    // MARK: State

    /// The last accepted pointer, from this Mac: its `apiBase` and the shards it names. Needs no network.
    public nonisolated func currentPointer() -> VerifiedPointer? { catalog.config.heldPointer() }

    public nonisolated func state() -> SyncState { SyncState.load(catalog.config.stateFile) }

    // MARK: Sync

    /// One sync. Safe to call at any time; a call while another runs does nothing.
    @discardableResult
    public func sync() async -> SyncOutcome {
        guard !running else { return .upToDate(seq: state().floor) }
        running = true
        defer { running = false }
        // A catalog.db that is missing or wrong is made first, so the floor it seeds is read below and not overwritten by a stale copy.
        _ = try? catalog.ensureUsable()
        var state = SyncState.load(config.stateFile)
        state.checkedAt = config.now()
        defer { state.save(config.stateFile) }

        // What we already hold: the higher of the last accepted pointer (if it still verifies) and the one that came with the app. The
        // bundled pointer is a floor in its own right, so a lost or unreadable state file, or an update with a newer bundle, never
        // reopens replay: the floor is always the higher of the two.
        let stored = state.pointer.flatMap { try? config.verifier.verify($0) }
        let bundled = config.bundled?.pointer(config.verifier)
        let held = [stored, bundled].compactMap { $0 }.max { $0.payload.seq < $1.payload.seq }
        if let bundled { state.floor = max(state.floor, bundled.payload.seq) }
        if let stored, !stored.isRescue || stored.payload.seq >= state.floor { state.floor = max(state.floor, stored.payload.seq) }

        // 1. The pointer. If-None-Match goes only with a stored pointer that verifies and is not below the floor: a 304 then means
        // "keep what is stored", and means nothing otherwise.
        var verified: VerifiedPointer?
        var primaryAnswered = false
        var refusal: String?
        let etag = (stored.map { $0.payload.seq >= state.floor } ?? false) ? state.etag : nil
        var result = await fetchPointer(fallback: false, etag: etag, floor: state.floor)
        if case .notModified = result, etag == nil { result = await fetchPointer(fallback: false, etag: nil, floor: state.floor) }
        switch result {
        case .accepted(let pointer, let tag): verified = pointer; state.etag = tag; primaryAnswered = true
        case .notModified: primaryAnswered = true
        case .refused(let why): refusal = why
        case .failed: break
        }
        // The fallback is read once when the files host gave nothing usable, and when the pointer we hold has expired.
        let expired = (verified ?? held)?.payload.expiresAt.map { $0 < config.now() } ?? false
        if !primaryAnswered || expired {
            if case .accepted(let other, _) = await fetchPointer(fallback: true, etag: nil, floor: state.floor),
               other.payload.seq > (verified ?? held)?.payload.seq ?? 0 || other.isRescue
            {
                verified = other
                refusal = nil
            }
        }
        guard let pointer = verified ?? held else {
            return refusal.map { .unusable($0) } ?? .offline
        }
        // A refused pointer changes nothing, but work still waiting under the pointer we hold goes on.
        let nothingNew: SyncOutcome = refusal.map { .unusable($0) } ?? (primaryAnswered || verified != nil ? .upToDate(seq: pointer.payload.seq) : .offline)
        if verified != nil {
            // Accepted: this seq is the new floor, kept outside catalog.db. A rescue pointer may lower it.
            state.floor = pointer.isRescue ? pointer.payload.seq : max(state.floor, pointer.payload.seq)
            state.pointer = pointer.envelope
            state.save(config.stateFile)
        }

        // 2. What changed.
        guard (try? catalog.ensureUsable()) != nil || catalog.isUsable() else { return .applyFailed(count: state.failedApplies, reason: "catalog.db could not be made") }
        let wanted = wantedShards(pointer.payload)
        let applied = appliedHashes()
        let changed = changedShards(wanted: wanted, applied: applied, payload: pointer.payload)
        guard !changed.isEmpty else {
            // Nothing to apply says nothing about whether the last apply was sound, so the failure count stays.
            return nothingNew
        }

        // 3. Fetch what's needed, checked against the hashes in the signed pointer.
        var files: [ShardFile] = []
        defer { catalog.clearScratch() }
        for name in changed {
            guard let entry = pointer.payload.shards[name] else { continue }
            switch await shardData(name: name, entry: entry, pointer: pointer, state: &state) {
            case .data(let data):
                do { files.append(try catalog.unpack(name: name, hash: entry.h, compressed: data)) } catch {
                    return .retryLater("\(name) couldn't be unpacked")
                }
            case .offline: return .offline
            case .retryLater(let why): return .retryLater(why)
            }
        }

        // 4. Apply, all in one transaction.
        do {
            try apply(files)
            state.failedApplies = 0
            state.updatedAt = config.now()
            catalog.prune(keeping: Set(pointer.payload.shards.values.map(\.h)))
            return .updated(seq: pointer.payload.seq, shards: files.map(\.name).sorted())
        } catch {
            // A busy or locked database, a full disk, an I/O error: says nothing about the shards, so it is not counted toward a rebuild.
            if let sql = error as? SQLiteError, [SQLITE_BUSY, SQLITE_LOCKED, SQLITE_IOERR, SQLITE_FULL, SQLITE_NOMEM, SQLITE_INTERRUPT].contains(sql.code & 0xFF) {
                return .retryLater("the database was busy or the disk had a problem: \(sql.message)")
            }
            state.failedApplies += 1
            guard state.failedApplies >= Self.failuresBeforeRebuild else {
                return .applyFailed(count: state.failedApplies, reason: error.localizedDescription)
            }
            return await rebuildAll(pointer: pointer, state: &state, because: error.localizedDescription)
        }
    }

    // MARK: Pointer

    private enum PointerResult { case accepted(VerifiedPointer, etag: String?), notModified, refused(String), failed }

    private func fetchPointer(fallback: Bool, etag: String?, floor: Int) async -> PointerResult {
        guard let url = config.server.pointerURL(schema: config.schema.version, fallback: fallback) else { return .failed }
        let result: FetchResult
        do { result = try await fetcher.get(url, ifNoneMatch: etag) } catch { return .failed }
        if result.status == 304 { return .notModified }
        guard result.status == 200 else { return .failed }
        do {
            let pointer = try config.verifier.verify(result.body)
            // An older seq than the highest accepted is ignored. The offline rescue key may go below it, but only while the pointer it
            // signed has not expired: a rescue pointer is a short-lived way back, not a standing one.
            if pointer.payload.seq < floor {
                let live = pointer.isRescue && (pointer.payload.expiresAt.map { $0 > config.now() } ?? false)
                if !live { return .refused("a pointer with seq \(pointer.payload.seq) is older than \(floor)") }
            }
            return .accepted(pointer, etag: result.etag)
        } catch {
            return .refused(error.localizedDescription)
        }
    }

    // MARK: What changed

    /// The shard names this build applies (it ignores the rest).
    private func wantedShards(_ payload: PointerPayload) -> [String] {
        payload.shards.keys.filter { config.rules.rule(for: $0) != nil }.sorted()
    }

    private func appliedHashes() -> [String: String] {
        guard let db = try? SQLiteDatabase(path: config.file.path, queryOnly: true) else { return [:] }
        defer { db.close() }
        var result: [String: String] = [:]
        try? db.forEachRow("SELECT name, hash FROM shard_state") { result[$0.text(0)] = $0.text(1) }
        return result
    }

    /// Shards whose hash differs from the applied one. Evidence and its delta go together: when either differs both are applied.
    func changedShards(wanted: [String], applied: [String: String], payload: PointerPayload) -> [String] {
        var changed = wanted.filter { name in
            name != "evidence" && name != "evidence-delta" && applied[name] != payload.shards[name]?.h
        }
        // A delta applies only over the full shard it names. Any other delta is left out, and the full shard stands alone.
        let full = payload.shards["evidence"]?.h
        let delta = payload.shards["evidence-delta"].flatMap { $0.base == full ? $0.h : nil }
        if full != applied["evidence"] || delta != applied["evidence-delta"] {
            if full != nil { changed.append("evidence") }
            if delta != nil { changed.append("evidence-delta") }
        }
        return changed
    }

    // MARK: Fetching shards

    private enum ShardResult { case data(Data), offline, retryLater(String) }

    private func shardData(name: String, entry: ShardEntry, pointer: VerifiedPointer, state: inout SyncState) async -> ShardResult {
        if let cached = catalog.cached(hash: entry.h) { return .data(cached) }
        if let bundled = config.bundled, let data = try? Data(contentsOf: bundled.file(hash: entry.h)), fileHash(data) == entry.h { return .data(data) }
        guard let url = URL(string: "\(pointer.payload.shardBase)/s/\(entry.h)") else { return .retryLater("\(name) has no address") }
        do {
            var result = try await fetcher.get(url, ifNoneMatch: nil)
            if result.status == 404 {
                // The pointer may have moved on: read it once more, and if it still names the file, leave it for the next sync.
                if case .accepted(let again, _) = await fetchPointer(fallback: false, etag: nil, floor: state.floor),
                   let newer = again.payload.shards[name], newer.h != entry.h, let retry = URL(string: "\(again.payload.shardBase)/s/\(newer.h)")
                {
                    result = try await fetcher.get(retry, ifNoneMatch: nil)
                    guard result.status == 200, fileHash(result.body) == newer.h else { return .retryLater("\(name) wasn't there") }
                    catalog.keep(result.body, hash: newer.h)
                    return .retryLater("\(name) changed while syncing")  // the next sync starts from the new pointer
                }
                return .retryLater("\(name) wasn't there")
            }
            guard result.status == 200 else { return .retryLater("\(name): the server answered \(result.status)") }
            guard fileHash(result.body) == entry.h else { return .retryLater("\(name) arrived damaged and was thrown away") }
            catalog.keep(result.body, hash: entry.h)
            return .data(result.body)
        } catch {
            return .offline
        }
    }

    // MARK: Applying

    private func apply(_ files: [ShardFile]) throws {
        let db = try catalog.openWriter()
        defer { db.close() }
        try ShardApplier(rules: config.rules, schemaVersion: config.schema.version, now: config.now).apply(files, to: db, scratch: config.scratch)
        trimLog(db)
    }

    /// The apply's commit left every page it wrote in catalog.db-wal, as big as the shards: a whole new catalog makes a log as big as the
    /// file. The log is emptied only when the last connection closes, and a screen's reader never closes, so the next launch read all of it
    /// back and copied it into catalog.db before Home could show (seconds). So it is copied in and emptied here. It waits for readers
    /// mid-read (the busy timeout), and one that is still reading after that leaves the log for the next apply; the apply itself has already
    /// committed, so nothing here can fail it.
    private func trimLog(_ db: SQLiteDatabase) {
        try? db.execute("PRAGMA wal_checkpoint(TRUNCATE)")
    }

    /// Three applies in a row failed: catalog.db is made again from every shard the pointer names, from the cache, the bundle or the
    /// network. user.db is not touched.
    private func rebuildAll(pointer: VerifiedPointer, state: inout SyncState, because reason: String) async -> SyncOutcome {
        var files: [ShardFile] = []
        for (name, entry) in pointer.payload.shards.sorted(by: { $0.key < $1.key }) where config.rules.rule(for: name) != nil {
            switch await shardData(name: name, entry: entry, pointer: pointer, state: &state) {
            case .data(let data):
                guard let file = try? catalog.unpack(name: name, hash: entry.h, compressed: data) else { return .applyFailed(count: state.failedApplies, reason: reason) }
                files.append(file)
            default: return .applyFailed(count: state.failedApplies, reason: reason)
            }
        }
        do {
            try catalog.rebuild(from: files)
            state.failedApplies = 0
            state.updatedAt = config.now()
            return .rebuilt(seq: pointer.payload.seq)
        } catch {
            return .applyFailed(count: state.failedApplies, reason: error.localizedDescription)
        }
    }
}
