import Foundation

/// user.db's schema: what a new file is made from, and the steps that bring an older file up to it.
/// The schema only grows (rule 2), so every step is additive, and `SchemaGuard` refuses one that isn't.
public struct UserSchema: Sendable {
    public static let applicationID = 1330074963

    /// The schema number this build writes.
    public var version: Int
    /// `formats/user.sql` at this version: every table, with the PRAGMAs that name the file.
    public var createSQL: String
    /// `steps[n]` brings a file at version n to n + 1. Version 1 is the first release; there is no step below it.
    public var steps: [Int: [String]]

    public init(version: Int, createSQL: String, steps: [Int: [String]] = [:]) {
        self.version = version
        self.createSQL = createSQL
        self.steps = steps
    }

    /// The schema this build carries. Add a step to `releasedSteps` whenever `formats/user.sql` grows.
    public static func bundled() throws -> UserSchema {
        let sql = try DataResources.format("user.sql")
        guard let version = versionLine(in: sql) else { throw DataError.schemaUnreadable("user.sql has no user_version") }
        return UserSchema(version: version, createSQL: sql, steps: releasedSteps)
    }

    /// Steps from each version to the next.
    static let releasedSteps: [Int: [String]] = [
        1: ["ALTER TABLE attempt ADD COLUMN format TEXT"],
        2: ["CREATE TABLE custom_test (question_id TEXT PRIMARY KEY, tests TEXT NOT NULL CHECK (json_valid(tests)), at TEXT NOT NULL CHECK (at GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]T[0-9][0-9]:[0-9][0-9]:[0-9][0-9]Z')) STRICT, WITHOUT ROWID"],
        3: ["CREATE TABLE story_draft (kind TEXT NOT NULL, target TEXT NOT NULL, title TEXT NOT NULL DEFAULT '', situation TEXT NOT NULL DEFAULT '', action TEXT NOT NULL DEFAULT '', result TEXT NOT NULL DEFAULT '', at TEXT NOT NULL CHECK (at GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]T[0-9][0-9]:[0-9][0-9]:[0-9][0-9]Z'), PRIMARY KEY (kind, target)) STRICT, WITHOUT ROWID"],
    ]

    static func versionLine(in sql: String) -> Int? {
        for line in sql.split(separator: "\n") {
            let trimmed = line.trimmingCharacters(in: .whitespaces)
            if trimmed.hasPrefix("PRAGMA user_version") {
                let digits = trimmed.drop { !$0.isNumber }.prefix { $0.isNumber }
                return Int(digits)
            }
        }
        return nil
    }

    /// A step list that reaches `version` from `from`, or nil if one is missing.
    func path(from: Int) -> [(from: Int, statements: [String])]? {
        var result: [(Int, [String])] = []
        var current = from
        while current < version {
            guard let statements = steps[current] else { return nil }
            result.append((current, statements))
            current += 1
        }
        return result
    }

    /// An empty database made from the full schema.
    func makeEmpty() throws -> SQLiteDatabase {
        let db = try SQLiteDatabase.inMemory()
        try db.executeScript(createSQL)
        return db
    }
}

/// Decides whether a schema change only adds: new tables, new indexes, and new columns that are empty by default.
/// Works on two databases, so it checks what a migration actually did, not what it meant to do.
public enum SchemaGuard {
    /// Why `new` is not an additive change from `old`; empty when it is.
    public static func additiveProblems(old: SQLiteDatabase, new: SQLiteDatabase) throws -> [String] {
        var problems: [String] = []
        let oldTables = try tables(old), newTables = try tables(new)
        for (name, oldSQL) in oldTables.sorted(by: { $0.key < $1.key }) {
            guard let newSQL = newTables[name] else { problems.append("table \(name) was removed or renamed"); continue }
            problems += tableProblems(name: name, old: oldSQL, new: newSQL)
        }
        // A step may add tables, columns and indexes. A trigger or a view is code that runs on a person's rows.
        let oldCode = try codeObjects(old), newCode = try codeObjects(new)
        for name in newCode.subtracting(oldCode).sorted() { problems.append("\(name) is a trigger or view; an upgrade may only add tables, columns and indexes") }
        let oldIndexes = try indexes(old), newIndexes = try indexes(new)
        for (name, sql) in oldIndexes.sorted(by: { $0.key < $1.key }) {
            guard let now = newIndexes[name] else { problems.append("index \(name) was removed or renamed"); continue }
            if normalise(now) != normalise(sql) { problems.append("index \(name) was changed") }
        }
        for (name, sql) in newIndexes where oldIndexes[name] == nil && sql.uppercased().contains("UNIQUE") {
            let table = sql.range(of: " ON ").map { sql[$0.upperBound...].prefix { $0.isLetter || $0.isNumber || $0 == "_" } }.map(String.init)
            if let table, oldTables[table] != nil { problems.append("new unique index \(name) on existing table \(table) can fail on existing rows") }
        }
        return problems
    }

    /// What `fresh` has that `migrated` lacks: a table, or a column with another type, null rule, default or key.
    /// A file brought up by steps must end up with the schema a new file gets.
    public static func differencesFromFresh(migrated: SQLiteDatabase, fresh: SQLiteDatabase) throws -> [String] {
        var problems: [String] = []
        if migrated.applicationID != fresh.applicationID { problems.append("application_id is \(migrated.applicationID), not \(fresh.applicationID)") }
        let freshTables = try tables(fresh), migratedTables = try tables(migrated)
        for table in try fresh.tableNames() {
            guard migrated.tableExists(table) else { problems.append("table \(table) is missing"); continue }
            let want = Set(try fresh.columns(of: table)), have = Set(try migrated.columns(of: table))
            for column in want.subtracting(have) { problems.append("\(table).\(column.name) is missing or differs") }
            // The rules on a table (CHECKs, keys, options) as the fresh schema writes them, in any order.
            if let freshSQL = freshTables[table], let migratedSQL = migratedTables[table] {
                let (wantParts, wantTail) = split(freshSQL), (haveParts, haveTail) = split(migratedSQL)
                for part in Set(wantParts).subtracting(haveParts) { problems.append("table \(table): \(part) is missing or differs") }
                if wantTail != haveTail { problems.append("table \(table): its options differ") }
            }
        }
        let freshIndexes = try indexes(fresh), migratedIndexes = try indexes(migrated)
        for (name, sql) in freshIndexes where migratedIndexes[name].map(normalise) != normalise(sql) { problems.append("index \(name) is missing or differs") }
        return problems
    }

    // MARK: Parsing CREATE TABLE

    static func tables(_ db: SQLiteDatabase) throws -> [String: String] {
        var result: [String: String] = [:]
        try db.forEachRow("SELECT name, sql FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%'") {
            result[$0.text(0)] = $0.text(1)
        }
        return result
    }

    static func codeObjects(_ db: SQLiteDatabase) throws -> Set<String> {
        Set(try db.query("SELECT type || ' ' || name FROM sqlite_master WHERE type IN ('trigger', 'view')").compactMap { $0[0].text })
    }

    static func indexes(_ db: SQLiteDatabase) throws -> [String: String] {
        var result: [String: String] = [:]
        try db.forEachRow("SELECT name, sql FROM sqlite_master WHERE type = 'index' AND sql IS NOT NULL") { result[$0.text(0)] = $0.text(1) }
        return result
    }

    static let constraintWords = ["PRIMARY KEY", "UNIQUE", "CHECK", "FOREIGN KEY", "CONSTRAINT"]

    static func tableProblems(name: String, old: String, new: String) -> [String] {
        let (oldParts, oldTail) = split(old), (newParts, newTail) = split(new)
        var problems: [String] = []
        if oldTail != newTail { problems.append("table \(name): its options changed (\(oldTail) -> \(newTail))") }
        if newParts.count < oldParts.count || Array(newParts.prefix(oldParts.count)) != oldParts {
            problems.append("table \(name): an existing column or rule was changed, moved or removed")
        }
        for part in newParts.dropFirst(oldParts.count) {
            let upper = part.uppercased()
            if constraintWords.contains(where: { upper.hasPrefix($0) }) {
                problems.append("table \(name): a new rule on existing rows (\(part))")
            } else if upper.contains(" PRIMARY KEY") || upper.contains(" UNIQUE") {
                problems.append("table \(name): a new column can't be a key or unique (\(part))")
            } else if upper.contains(" NOT NULL"), !upper.contains(" DEFAULT ") {
                problems.append("table \(name): a new column must be able to be empty or have a default (\(part))")
            }
        }
        return problems
    }

    /// The column and rule definitions of a CREATE TABLE, whitespace squeezed and comments gone, and the text after
    /// the closing parenthesis (STRICT, WITHOUT ROWID).
    static func split(_ sql: String) -> (parts: [String], tail: String) {
        let text = stripComments(sql)
        guard let open = text.firstIndex(of: "(") else { return ([], normalise(text)) }
        var depth = 0
        var parts: [String] = []
        var current = ""
        var quote: Character?
        var end = text.endIndex
        var index = open
        while index < text.endIndex {
            let ch = text[index]
            if let q = quote {
                current.append(ch)
                if ch == q { quote = nil }
            } else if ch == "'" || ch == "\"" || ch == "`" {
                quote = ch
                current.append(ch)
            } else if ch == "(" {
                depth += 1
                if depth > 1 { current.append(ch) }
            } else if ch == ")" {
                depth -= 1
                if depth == 0 { end = text.index(after: index); break }
                current.append(ch)
            } else if ch == "," && depth == 1 {
                parts.append(normalise(current))
                current = ""
            } else {
                current.append(ch)
            }
            index = text.index(after: index)
        }
        if !normalise(current).isEmpty { parts.append(normalise(current)) }
        return (parts, normalise(String(text[end...])))
    }

    static func stripComments(_ sql: String) -> String {
        var out = ""
        var quote: Character?
        var chars = sql.makeIterator()
        var previous: Character?
        while let ch = chars.next() {
            if let q = quote {
                out.append(ch)
                if ch == q { quote = nil }
            } else if ch == "'" || ch == "\"" || ch == "`" {
                quote = ch
                out.append(ch)
            } else if ch == "-" && previous == "-" {
                out.removeLast()
                while let next = chars.next(), next != "\n" {}
                out.append("\n")
                previous = nil
                continue
            } else {
                out.append(ch)
            }
            previous = ch
        }
        return out
    }

    static func normalise(_ text: String) -> String {
        text.split(whereSeparator: \.isWhitespace).joined(separator: " ")
    }
}
