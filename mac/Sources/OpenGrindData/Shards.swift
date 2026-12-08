import Foundation

/// How each shard is applied (`formats/shards.json`).
public struct ShardRules: Sendable {
    public enum Mode: String, Sendable { case replace, replaceBucket, evidencePair, delta }

    public struct Rule: Sendable {
        public var mode: Mode
        public var tables: [String]
    }

    public static let buckets = 64
    public var rules: [String: Rule]

    public static func bundled() throws -> ShardRules {
        try parse(Data(DataResources.format("shards.json").utf8))
    }

    static func parse(_ data: Data) throws -> ShardRules {
        guard let json = (try? JSONSerialization.jsonObject(with: data)) as? [String: Any], let shards = json["shards"] as? [String: [String: Any]]
        else { throw DataError.schemaUnreadable("shards.json") }
        var rules: [String: Rule] = [:]
        for (name, entry) in shards {
            guard let mode = (entry["mode"] as? String).flatMap(Mode.init(rawValue:)), let tables = entry["tables"] as? [String] else { continue }
            rules[name] = Rule(mode: mode, tables: tables)
        }
        return ShardRules(rules: rules)
    }

    /// `content-37` is bucket 37 of `content-NN`.
    public static func bucket(of name: String) -> Int? {
        guard name.hasPrefix("content-"), let n = Int(name.dropFirst(8)), (0..<buckets).contains(n) else { return nil }
        return n
    }

    public static func contentName(_ bucket: Int) -> String { String(format: "content-%02d", bucket) }

    /// The rule for a shard name, or nil for a name this build doesn't know (it ignores those).
    public func rule(for name: String) -> Rule? {
        if Self.bucket(of: name) != nil { return rules["content-NN"] }
        return rules[name]
    }
}

/// catalog.db's schema: `formats/catalog.sql`.
public struct CatalogSchema: Sendable {
    public var version: Int
    public var createSQL: String

    public static func bundled() throws -> CatalogSchema {
        let sql = try DataResources.format("catalog.sql")
        guard let version = UserSchema.versionLine(in: sql) else { throw DataError.schemaUnreadable("catalog.sql has no user_version") }
        return CatalogSchema(version: version, createSQL: sql)
    }

    public static let applicationID = 1330070348
}

/// One shard, decompressed to a SQLite file and checked against the pointer.
public struct ShardFile: Sendable {
    public var name: String
    public var hash: String
    public var file: URL
    public init(name: String, hash: String, file: URL) { self.name = name; self.hash = hash; self.file = file }
}

public enum ApplyError: Error, LocalizedError, Sendable, Equatable {
    case schemaMismatch(shard: String, fileVersion: Int, appVersion: Int)
    case missingPart(String)

    public var errorDescription: String? {
        switch self {
        case .schemaMismatch(let shard, let file, let app): "Shard \(shard) is for data format \(file), and this app reads \(app)."
        case .missingPart(let what): "A shard is missing \(what)."
        }
    }
}

/// Puts shards into catalog.db, all in one transaction, so a reader sees the old data or the new and never a mix.
public struct ShardApplier: Sendable {
    public var rules: ShardRules
    public var schemaVersion: Int
    public var now: @Sendable () -> Date

    public init(rules: ShardRules, schemaVersion: Int, now: @escaping @Sendable () -> Date = { Date() }) {
        self.rules = rules; self.schemaVersion = schemaVersion; self.now = now
    }

    /// `shards` holds each shard to apply. For evidence, give the full shard and the delta together (or the full shard alone to
    /// clear the delta), whenever either changed. `scratch` is a folder for the merged content shards.
    public func apply(_ shards: [ShardFile], to db: SQLiteDatabase, scratch: URL) throws {
        for shard in shards {
            let probe = try SQLiteDatabase(path: shard.file.path, readOnly: true)
            let version = probe.userVersion
            probe.close()
            guard version == schemaVersion else { throw ApplyError.schemaMismatch(shard: shard.name, fileVersion: version, appVersion: schemaVersion) }
        }
        let content = shards.filter { ShardRules.bucket(of: $0.name) != nil }
        // Core first, and the evidence delta after the full evidence it applies to.
        func order(_ name: String) -> Int { name == "core" ? 0 : name == "evidence" ? 8 : name == "evidence-delta" ? 9 : 5 }
        let others = shards.filter { ShardRules.bucket(of: $0.name) == nil && rules.rule(for: $0.name) != nil }
            .sorted { (order($0.name), $0.name) < (order($1.name), $1.name) }
        var attached: [(alias: String, shard: ShardFile)] = []
        var mergedFile: URL?
        defer {
            for (alias, _) in attached { try? db.execute("DETACH DATABASE \(alias)") }
            if let mergedFile { try? FileManager.default.removeItem(at: mergedFile) }
        }
        for (index, shard) in others.enumerated() {
            let alias = "sh\(index)"
            try db.execute("ATTACH DATABASE ? AS \(alias)", [.text(shard.file.path)])
            attached.append((alias, shard))
        }
        if !content.isEmpty {
            // Up to 64 content shards can't all be attached (SQLite allows 10), so they are merged into one file first.
            let merged = scratch.appending(path: "content-\(UUID().uuidString).db")
            try FileManager.default.createDirectory(at: scratch, withIntermediateDirectories: true)
            try mergeContent(content, into: merged)
            mergedFile = merged
            try db.execute("ATTACH DATABASE ? AS content", [.text(merged.path)])
            attached.append(("content", ShardFile(name: "content", hash: "", file: merged)))
        }
        try db.transaction {
            for (alias, shard) in attached where alias != "content" {
                guard let rule = rules.rule(for: shard.name) else { continue }
                switch rule.mode {
                case .replace, .evidencePair: try replaceAll(rule.tables, from: alias, in: db)
                case .delta: try applyDelta(rule.tables, from: alias, in: db)
                case .replaceBucket: break
                }
            }
            if attached.contains(where: { $0.alias == "content" }), let rule = rules.rules["content-NN"] {
                try db.execute("DELETE FROM main.question_page WHERE rid % \(ShardRules.buckets) IN (SELECT n FROM content.bucket)")
                try copy(rule.tables, from: "content", in: db)
            }
            // A new core changes what search finds.
            if others.contains(where: { $0.name == "core" }) {
                if db.tableExists("question_fts") { try db.execute("INSERT INTO question_fts(question_fts) VALUES ('rebuild')") }
                if db.tableExists("company_fts") { try db.execute("INSERT INTO company_fts(company_fts) VALUES ('rebuild')") }
            }
            // The check runs before COMMIT: a file that fails it is rolled back and the last good data stays.
            if let problem = db.quickCheck() { throw ApplyError.missingPart("a sound catalog.db (\(problem))") }
            let stamp = UserTime.string(now())
            for shard in shards where rules.rule(for: shard.name) != nil {
                try db.execute("INSERT OR REPLACE INTO shard_state VALUES (?, ?, ?)", [.text(shard.name), .text(shard.hash), .text(stamp)])
            }
            // The full evidence shard alone means there is no delta any more.
            if shards.contains(where: { $0.name == "evidence" }), !shards.contains(where: { $0.name == "evidence-delta" }) {
                try db.execute("DELETE FROM shard_state WHERE name = 'evidence-delta'")
            }
        }
    }

    // MARK: Pieces

    private func mergeContent(_ shards: [ShardFile], into file: URL) throws {
        let merged = try SQLiteDatabase(path: file.path, create: true)
        defer { merged.close() }
        try merged.executeScript("CREATE TABLE question_page (rid INTEGER PRIMARY KEY, page BLOB NOT NULL); CREATE TABLE bucket (n INTEGER PRIMARY KEY);")
        for shard in shards {
            guard let bucket = ShardRules.bucket(of: shard.name) else { continue }
            try merged.execute("ATTACH DATABASE ? AS one", [.text(shard.file.path)])
            do {
                try merged.execute("INSERT INTO question_page SELECT rid, page FROM one.question_page")
                try merged.execute("INSERT OR IGNORE INTO bucket VALUES (?)", [.i(bucket)])
            } catch {
                try? merged.execute("DETACH DATABASE one")
                throw error
            }
            try merged.execute("DETACH DATABASE one")
        }
    }

    /// The columns a table has in both the app's catalog.db and the shard: a column the app doesn't know is skipped, and one the
    /// shard lacks takes its default. A table either lacks is left alone.
    private func commonColumns(_ table: String, alias: String, in db: SQLiteDatabase) throws -> [String]? {
        guard db.tableExists(table), db.tableExists(table, schema: alias) else { return nil }
        let mine = try db.columns(of: table).filter { !$0.hidden }.map(\.name)
        let theirs = Set(try db.columns(of: table, schema: alias).filter { !$0.hidden }.map(\.name))
        let both = mine.filter { theirs.contains($0) }
        return both.isEmpty ? nil : both
    }

    private func copy(_ tables: [String], from alias: String, in db: SQLiteDatabase) throws {
        for table in tables {
            guard let columns = try commonColumns(table, alias: alias, in: db) else { continue }
            let list = columns.map { "\"\($0)\"" }.joined(separator: ", ")
            try db.execute("INSERT INTO main.\"\(table)\" (\(list)) SELECT \(list) FROM \(alias).\"\(table)\"")
        }
    }

    private func replaceAll(_ tables: [String], from alias: String, in db: SQLiteDatabase) throws {
        for table in tables where try commonColumns(table, alias: alias, in: db) != nil {
            try db.execute("DELETE FROM main.\"\(table)\"")
        }
        try copy(tables, from: alias, in: db)
    }

    /// For each rid in the delta's `_changed(rid)`: that question's rows go and the delta's come. `c_stats` is replaced whole.
    private func applyDelta(_ tables: [String], from alias: String, in db: SQLiteDatabase) throws {
        guard db.tableExists("_changed", schema: alias) else { throw ApplyError.missingPart("_changed") }
        for table in tables {
            guard let columns = try commonColumns(table, alias: alias, in: db) else { continue }
            if columns.contains("rid") {
                try db.execute("DELETE FROM main.\"\(table)\" WHERE rid IN (SELECT rid FROM \(alias)._changed)")
            } else {
                try db.execute("DELETE FROM main.\"\(table)\"")
            }
            let list = columns.map { "\"\($0)\"" }.joined(separator: ", ")
            try db.execute("INSERT INTO main.\"\(table)\" (\(list)) SELECT \(list) FROM \(alias).\"\(table)\"")
        }
    }
}
