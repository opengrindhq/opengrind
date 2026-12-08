import CryptoKit
import Foundation
import XCTest
@testable import OpenGrindData

/// Builds shards, pointers and a stub server in memory, so the sync client is tested with no network and no Publisher.
final class World: @unchecked Sendable {
    let scratch = Scratch()
    let clock = Clock()
    let schema: CatalogSchema
    let rules: ShardRules
    let primaryKey = Curve25519.Signing.PrivateKey()
    let rescueKey = Curve25519.Signing.PrivateKey()
    let otherKey = Curve25519.Signing.PrivateKey()
    var server: ServerConfig
    let fetcher = StubFetcher()
    var bundleFolder: URL { scratch.file("bundle") }

    init() throws {
        schema = try CatalogSchema.bundled()
        rules = try ShardRules.bundled()
        server = ServerConfig(
            host: "files.example.invalid", fallback: "https://backup.example.invalid/files",
            pointerKeys: ["pub-1": primaryKey.publicKey.rawRepresentation.base64EncodedString(), "rescue-1": rescueKey.publicKey.rawRepresentation.base64EncodedString()],
            rescueKey: "rescue-1")
    }

    func config(bundled: Bool = true) -> CatalogConfig {
        CatalogConfig(
            directory: scratch.file("app"), server: server, schema: schema, rules: rules,
            bundled: bundled ? BundledShards(folder: bundleFolder) : nil, now: clock.now)
    }

    // MARK: Shards

    /// A shard file with the tables its rule names (from catalog.sql) and the rows `fill` puts in them, compressed.
    func shard(_ name: String, userVersion: Int? = nil, extra: String = "", fill: (SQLiteDatabase) throws -> Void) throws -> Data {
        let path = scratch.file("make-\(UUID().uuidString).db")
        let full = try SQLiteDatabase.inMemory()
        try full.executeScript(schema.createSQL)
        let db = try SQLiteDatabase(path: path.path, create: true)
        let tables = rules.rule(for: name)!.tables
        for table in tables {
            if let sql = try full.scalarText("SELECT sql FROM sqlite_master WHERE type = 'table' AND name = ?", [.text(table)]) {
                try db.execute(sql)
            }
        }
        if !extra.isEmpty { try db.executeScript(extra) }
        try fill(db)
        try db.setUserVersion(userVersion ?? schema.version)
        db.close()
        return try Xz.compress(Data(contentsOf: path))
    }

    func core(questions: [(rid: Int, id: String, title: String)], companies: [(cid: Int, id: String, name: String)] = [(11, "acme", "Acme Corp"), (12, "globex", "Globex")]) throws -> Data {
        try shard("core") { db in
            try db.execute("INSERT INTO category VALUES ('dsa', 'DSA', 'code', 1, ?)", [.i(questions.count)])
            try db.execute("INSERT INTO track VALUES ('arrays', 'dsa', 'Arrays', 1, ?)", [.i(questions.count)])
            try db.execute("INSERT INTO topic VALUES ('arrays/two-pointers', 'arrays', 'Two pointers')")
            for q in questions {
                try db.execute("INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, known_as, difficulty, answer, status, modes) VALUES (?, ?, 'dsa', 'arrays', 'arrays/two-pointers', ?, ?, '', 2, 'code', 'verified', 7)", [.i(q.rid), .t(q.id), .t(q.title), .t("Summary of \(q.title)")])
            }
            for c in companies { try db.execute("INSERT INTO company (cid, id, name) VALUES (?, ?, ?)", [.i(c.cid), .t(c.id), .t(c.name)]) }
        }
    }

    func content(_ bucket: Int, pages: [Int: String]) throws -> Data {
        try shard(ShardRules.contentName(bucket)) { db in
            for (rid, text) in pages.sorted(by: { $0.key < $1.key }) {
                precondition(rid % 64 == bucket)
                try db.execute("INSERT INTO question_page VALUES (?, ?)", [.i(rid), .blob(Data(#"{"id":"\#(text)"}"#.utf8))])
            }
        }
    }

    func evidenceFull(_ rows: [(rid: Int, n: Int)]) throws -> Data {
        try shard("evidence") { db in
            for r in rows { try db.execute("INSERT INTO q_stats (rid, n_all, n_6mo, companies) VALUES (?, ?, ?, 1)", [.i(r.rid), .i(r.n), .i(r.n)]) }
            try db.execute("INSERT INTO c_stats (cid, tier, reports) VALUES (11, 1, ?)", [.i(rows.reduce(0) { $0 + $1.n })])
        }
    }

    func evidenceDelta(changed: [(rid: Int, n: Int)], companyReports: Int) throws -> Data {
        try shard("evidence-delta", extra: "CREATE TABLE _changed (rid INTEGER PRIMARY KEY);") { db in
            for r in changed {
                try db.execute("INSERT INTO _changed VALUES (?)", [.i(r.rid)])
                try db.execute("INSERT INTO q_stats (rid, n_all, n_6mo, companies) VALUES (?, ?, ?, 1)", [.i(r.rid), .i(r.n), .i(r.n)])
            }
            try db.execute("INSERT INTO c_stats (cid, tier, reports) VALUES (11, 1, ?)", [.i(companyReports)])
        }
    }

    // MARK: Pointers

    struct Release {
        var seq: Int
        var shards: [String: Data]
        var key: Curve25519.Signing.PrivateKey? = nil
        var keyID = "pub-1"
        var schema: Int? = nil
        var expires: String? = nil
        var base: String? = nil
        /// `apps.mac.update`: the updater's feed.
        var update: String? = nil
    }

    /// The signed envelope for a release, and the shard files by hash.
    func pointer(_ release: Release) throws -> (envelope: Data, files: [String: Data]) {
        var shardEntries: [String: Any] = [:]
        var files: [String: Data] = [:]
        for (name, data) in release.shards {
            let hash = fileHash(data)
            files[hash] = data
            var entry: [String: Any] = ["h": hash, "bytes": max(data.count, 1)]
            if name == "evidence-delta", let base = release.base ?? release.shards["evidence"].map(fileHash) { entry["base"] = base }
            shardEntries[name] = entry
        }
        var mac = ["min": "1.0.0", "latest": "1.0.0"]
        if let update = release.update { mac["update"] = update }
        let payload: [String: Any] = [
            "schema": release.schema ?? schema.version, "seq": release.seq, "data": UserTime.string(clock.date),
            "expires": release.expires ?? UserTime.string(clock.date.addingTimeInterval(14 * 86_400)),
            "apps": ["mac": mac],
            "apiBase": "https://api.example.invalid", "shardBase": "https://files.example.invalid", "shards": shardEntries,
        ]
        let payloadData = try JSONSerialization.data(withJSONObject: payload, options: [.sortedKeys])
        let payloadString = String(decoding: payloadData, as: UTF8.self)
        let key = release.key ?? primaryKey
        let signature = try key.signature(for: Data("opengrind-latest-v1\n".utf8) + payloadData)
        let envelope = try JSONSerialization.data(withJSONObject: ["payload": payloadString, "key": release.keyID, "sig": signature.base64EncodedString()], options: [.sortedKeys])
        return (envelope, files)
    }

    /// Serves a release from the stub: the pointer at the primary address, each shard at /s/<hash>.
    @discardableResult
    func publish(_ release: Release, etag: String? = nil) throws -> Data {
        let (envelope, files) = try pointer(release)
        fetcher.set("https://files.example.invalid/v\(schema.version)/latest.json", .init(status: 200, body: envelope, etag: etag ?? "\"seq-\(release.seq)\""))
        for (hash, data) in files { fetcher.set("https://files.example.invalid/s/\(hash)", .init(status: 200, body: data)) }
        return envelope
    }

    /// Puts a release in the app's bundle folder.
    func bundle(_ release: Release) throws {
        let (envelope, files) = try pointer(release)
        try FileManager.default.createDirectory(at: bundleFolder, withIntermediateDirectories: true)
        try envelope.write(to: bundleFolder.appending(path: "latest.json"))
        for (hash, data) in files { try data.write(to: bundleFolder.appending(path: hash)) }
    }

    func client(bundled: Bool = true) -> (SyncClient, CatalogFile) {
        let file = CatalogFile(config: config(bundled: bundled))
        return (SyncClient(catalog: file, fetcher: fetcher, appVersion: "1.0.0"), file)
    }
}

final class StubFetcher: Fetching, @unchecked Sendable {
    private let lock = NSLock()
    private var answers: [String: FetchResult] = [:]
    private(set) var requests: [(url: String, etag: String?)] = []
    var offline = false

    func set(_ url: String, _ result: FetchResult) { lock.withLock { answers[url] = result } }
    func remove(_ url: String) { lock.withLock { answers[url] = nil } }
    var urls: [String] { lock.withLock { requests.map(\.url) } }
    func clear() { lock.withLock { requests = [] } }

    func get(_ url: URL, ifNoneMatch: String?) async throws -> FetchResult {
        let (answer, down): (FetchResult?, Bool) = lock.withLock {
            requests.append((url.absoluteString, ifNoneMatch))
            return (answers[url.absoluteString], offline)
        }
        if down { throw URLError(.notConnectedToInternet) }
        guard let answer else { return FetchResult(status: 404, body: Data()) }
        if let etag = answer.etag, etag == ifNoneMatch, url.lastPathComponent == "latest.json" { return FetchResult(status: 304, body: Data(), etag: etag) }
        return answer
    }
}
