import Foundation
import SQLite3

/// One Explore row, the way the screen shows it.
struct Row: Identifiable {
    let id: Int
    let status: Int          // 0 none, 1 tried, 2 solved
    let title: String
    let difficulty: Int      // 1 easy ... 4 expert
    let companies: String    // the three that ask it most
    let lastAsked: String
    let times: Int           // sightings in the last 6 months
}

enum SortKey: String { case title, difficulty, lastAsked, times }
struct Sort { var key: SortKey; var ascending: Bool }
enum Filter: Int, CaseIterable {
    case all, medium, unsolved, systemDesign
    var label: String { ["All", "Medium", "Unsolved", "System design"][rawValue] }
}

/// The catalog opened read-only with the user's progress attached.
/// If `user.db` can't be attached, rows still load, without solved marks (rule 6).
final class Catalog {
    private var db: OpaquePointer?
    private var hasUser = false

    init?(catalog: String, user: String) {
        guard sqlite3_open_v2("file:" + Catalog.enc(catalog), &db, SQLITE_OPEN_READONLY | SQLITE_OPEN_URI, nil) == SQLITE_OK else { return nil }
        hasUser = sqlite3_exec(db, "ATTACH 'file:\(Catalog.enc(user))?mode=ro' AS u", nil, nil, nil) == SQLITE_OK
    }
    deinit { sqlite3_close(db) }

    private static func enc(_ p: String) -> String {
        p.addingPercentEncoding(withAllowedCharacters: .urlPathAllowed) ?? p
    }

    func rows(filter: Filter, sort: Sort) -> [Row] {
        let order: String
        switch sort.key {
        case .title: order = "q.title COLLATE NOCASE"
        case .difficulty: order = "q.difficulty"
        case .lastAsked: order = "s.last_on IS NULL, s.last_on"
        case .times: order = "COALESCE(s.n_6mo,0)"
        }
        let where_: String
        switch filter {
        case .all: where_ = "1"
        case .medium: where_ = "q.difficulty = 2"
        case .unsolved: where_ = "COALESCE(u.status,0) = 0"
        case .systemDesign: where_ = "q.category = 'design'"
        }
        let userJoin = hasUser ? "LEFT JOIN u.status u ON u.rid = q.rid"
                               : "LEFT JOIN (SELECT 0 AS rid, 0 AS status WHERE 0) u ON u.rid = q.rid"
        let sql = """
        SELECT q.rid, COALESCE(u.status,0), q.title, q.difficulty,
          COALESCE((SELECT group_concat(name, ', ') FROM
            (SELECT c.name FROM qc JOIN company c ON c.cid = qc.cid WHERE qc.rid = q.rid ORDER BY qc.score DESC LIMIT 3)), ''),
          COALESCE(s.last_on, ''), COALESCE(s.n_6mo, 0)
        FROM question q \(userJoin) LEFT JOIN q_stats s ON s.rid = q.rid
        WHERE \(where_) ORDER BY \(order) \(sort.ascending ? "ASC" : "DESC"), q.rid
        """
        var st: OpaquePointer?
        guard sqlite3_prepare_v2(db, sql, -1, &st, nil) == SQLITE_OK else {
            FileHandle.standardError.write(Data((String(cString: sqlite3_errmsg(db)) + "\n").utf8)); return []
        }
        defer { sqlite3_finalize(st) }
        func text(_ i: Int32) -> String { sqlite3_column_text(st, i).map { String(cString: $0) } ?? "" }
        var out: [Row] = []
        out.reserveCapacity(10_000)
        while sqlite3_step(st) == SQLITE_ROW {
            out.append(Row(id: Int(sqlite3_column_int64(st, 0)), status: Int(sqlite3_column_int(st, 1)),
                           title: text(2), difficulty: Int(sqlite3_column_int(st, 3)),
                           companies: text(4), lastAsked: text(5), times: Int(sqlite3_column_int(st, 6))))
        }
        return out
    }
}

/// What the list shows for the codes above.
let difficultyNames = ["", "Easy", "Medium", "Hard", "Expert"]
let statusSymbols = ["circle", "circle.lefthalf.filled", "checkmark.circle.fill"]
