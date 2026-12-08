import Foundation
import OpenGrindData

/// Brings `progress.json`, `flags.json` and the session folders into a new user.db, once. The old files stay where they are for a
/// release, and nothing writes to them again.
public enum LegacyImport {
    public struct Report: Sendable, Equatable {
        public var marks = 0, lists = 0, posts = 0, taps = 0, flags = 0, attempts = 0, statuses = 0
        public var found = false
        /// Parts that could not be imported, each with why. The old files are still there.
        public var skipped: [String] = []
    }

    /// What the importer found, read before the file is made, so a failure to read leaves the new file empty and not half full.
    public struct Source: Sendable {
        public var progress: LocalProgress
        public var flags: [LocalQuestionFlag]
        public var history: [SessionHistoryEntry]
        public var hadProgressFile: Bool
        /// Old files that could not be read. They were set aside under another name, not deleted, and the person is told.
        public var unreadable: [String] = []

        public init(progress: LocalProgress, flags: [LocalQuestionFlag], history: [SessionHistoryEntry], hadProgressFile: Bool, unreadable: [String] = []) {
            self.progress = progress; self.flags = flags; self.history = history; self.hadProgressFile = hadProgressFile; self.unreadable = unreadable
        }

        /// flags.json that can't be read is kept under another name and the person told, like progress.json: unsent notes are in it.
        static func readFlags(_ paths: OpenGrindPaths, unreadable: inout [String]) -> (flags: [LocalQuestionFlag], ok: Bool) {
            guard let data = try? Data(contentsOf: paths.flagsFile) else { return ([], true) }
            let decoder = JSONDecoder()
            decoder.dateDecodingStrategy = .iso8601
            if let flags = try? decoder.decode([LocalQuestionFlag].self, from: data) { return (flags, true) }
            // Records that read are kept, even when others in the file don't.
            let partial = QuestionFlagStore(file: paths.flagsFile).load()
            let aside = paths.flagsFile.deletingLastPathComponent().appending(path: "flags.json.unreadable")
            try? FileManager.default.removeItem(at: aside)
            unreadable.append((try? FileManager.default.copyItem(at: paths.flagsFile, to: aside)) != nil ? aside.lastPathComponent : "flags.json")
            return (partial, false)
        }

        public static func read(paths: OpenGrindPaths) -> Source {
            var progress = LocalProgress()
            var unreadable: [String] = []
            do {
                progress = try LocalProgressStore(file: paths.progressFile).loadStrict() ?? LocalProgress()
            } catch {
                // A file that is there but can't be read is kept, under a name that says so: reading it as empty would look like
                // a finished import, and the next launch would never look at it again.
                let aside = paths.progressFile.deletingLastPathComponent().appending(path: "progress.json.unreadable")
                try? FileManager.default.removeItem(at: aside)
                if (try? FileManager.default.copyItem(at: paths.progressFile, to: aside)) != nil { unreadable.append(aside.lastPathComponent) } else { unreadable.append("progress.json") }
            }
            let flags = readFlags(paths, unreadable: &unreadable)
            return Source(
                progress: progress, flags: flags.flags,
                history: SessionStore(paths: paths).history(), hadProgressFile: FileManager.default.fileExists(atPath: paths.progressFile.path),
                unreadable: unreadable)
        }
    }

    /// Writes the source into `db`: tables first, then the index of sessions, then a status for every question that has one.
    @discardableResult
    public static func write(_ source: Source, into db: SQLiteDatabase) throws -> Report {
        var report = Report(found: source.hadProgressFile || !source.flags.isEmpty || !source.history.isEmpty)
        var progress = source.progress
        progress.adoptActiveList()
        // A post from before user.db has no client id yet: it gets one now and keeps it.
        for index in progress.myPosts.indices where progress.myPosts[index].clientID == nil {
            progress.myPosts[index].clientID = UUID().uuidString.lowercased()
        }
        let nothing = LocalProgress()
        // Each part goes in on its own, so one that can't (a value the tables refuse) costs that part and not the rest.
        func part(_ name: String, _ body: () throws -> Void) {
            do { try db.transaction(body) } catch { report.skipped.append("\(name): \(error.localizedDescription)") }
        }
        // Rows are tried one by one first, so a single value the tables refuse costs that row and not its whole part.
        func rows<T>(_ name: String, _ items: [T], _ write: (T) throws -> Void) {
            var lost = 0
            for item in items {
                do { try db.transaction { try write(item) } } catch { lost += 1 }
            }
            if lost > 0 { report.skipped.append("\(name): \(lost) of \(items.count) rows") }
        }
        rows("marks", progress.marks.sorted { $0.key < $1.key }) { id, mark in
            try db.execute("INSERT OR REPLACE INTO mark VALUES (?, ?, ?)", [.t(id), .t(mark.status.rawValue), .t(UserTime.string(mark.at))])
        }
        // Each list on its own, in the order they were made.
        var made = UserTime.date("2026-01-01T00:00:00Z") ?? Date()
        rows("lists", progress.myLists) { list in
            var only = nothing
            only.myLists = [list]
            try UserProgressStore.saveLists([list], in: db, keepingOthers: true, createdAt: &made)
        }
        part("pins and follows") {
            var only = nothing; only.pinnedLists = progress.pinnedLists; only.pinnedCompanies = progress.pinnedCompanies
            only.savedExperiences = progress.savedExperiences; only.helpfulExperiences = progress.helpfulExperiences; only.reportedExperiences = progress.reportedExperiences
            try UserProgressStore.write(only, replacing: nothing, in: db)
        }
        rows("posts", progress.myPosts) { post in
            var only = nothing
            only.myPosts = [post]
            try UserProgressStore.savePosts(only.myPosts, in: db)
        }
        rows("taps", progress.taps) { tap in
            try db.execute("INSERT OR REPLACE INTO my_tap (question_id, company_id, month, stage, at) VALUES (?, ?, ?, ?, ?)", [
                .t(tap.question), .t(tap.company), .t(tap.month), .t(tap.round), .t(UserTime.string(tap.at))])
        }
        part("draft and goal") { var only = nothing; only.draft = progress.draft; only.goal = progress.goal; only.lastList = progress.lastList; try UserProgressStore.write(only, replacing: nothing, in: db) }
        part("flags") { try UserFlagStore.write(source.flags, in: db) }
        part("attempts") { try UserProgressStore.index(source.history, in: db) }
        report.marks = progress.marks.count; report.lists = progress.myLists.count; report.posts = progress.myPosts.count
        report.taps = progress.taps.count; report.flags = source.flags.count; report.attempts = source.history.count
        // question_status: what History and the marks say, question by question.
        part("statuses") { try UserProgressStore.refresh(history: source.history, marks: progress.marks, only: nil, in: db) }
        report.statuses = (try? db.scalarInt("SELECT count(*) FROM question_status")) ?? 0
        return report
    }

    static func lastSolved(entries: [SessionHistoryEntry], mark: LocalProgress.Mark?, status: QuestionStatus) -> Date? {
        guard status.isSolved else { return nil }
        let solved = entries.filter { QuestionStatus.from(history: [$0], mark: nil).isSolved }.map { $0.outcome?.endedAt ?? $0.practice?.endedAt ?? $0.date }
        let fromMark = mark.flatMap { $0.status.isSolved ? $0.at : nil }
        return (solved + [fromMark].compactMap { $0 }).max()
    }
}
