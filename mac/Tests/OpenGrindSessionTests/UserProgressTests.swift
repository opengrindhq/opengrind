import Foundation
import OpenGrindCore
import OpenGrindData
import OpenGrindDossier
import Testing
@testable import OpenGrindSession

@Suite("Progress in user.db")
struct UserProgressTests {
    static let when = Date(timeIntervalSince1970: 1_800_000_000)

    static func store(_ directory: URL, seed: ((SQLiteDatabase) throws -> Void)? = nil) throws -> UserStore {
        UserStore.open(UserStoreConfig(directory: directory, schema: try UserSchema.bundled(), freeSpace: { _ in Int64.max }), seed: seed)
    }

    static func sampleProgress() -> LocalProgress {
        var progress = LocalProgress()
        progress.marks["two-sum"] = .init(status: .solved, at: when)
        progress.marks["lru-cache"] = .init(status: .attempted, at: when.addingTimeInterval(60))
        progress.myLists = [
            CatalogLists.List(
                id: "mine-a", name: "Warm-ups", kind: .mine, description: "Easy first",
                groups: [
                    .init(name: "Arrays", items: [.init(id: "two-sum")], groups: [.init(name: "Hash maps", items: [.init(id: "group-anagrams")])]),
                    .init(name: "Trees", items: [.init(id: "invert-tree")]),
                ]),
            CatalogLists.List(id: "mine-b", name: "Flat", kind: .mine, description: "", items: [.init(id: "lru-cache"), .init(id: "two-sum")]),
        ]
        progress.pinnedLists = ["blind-75", "mine-a"]
        progress.pinnedCompanies = ["acme", "globex"]
        progress.savedExperiences = [3, 9]
        progress.helpfulExperiences = [9]
        progress.reportedExperiences = [4]
        progress.taps = [.init(question: "two-sum", company: "acme", month: "2026-10", round: "coding", at: when)]
        var draft = ShareDraft()
        draft.company = "acme"
        draft.notes = "went well"
        draft.date = when
        progress.draft = draft
        progress.goal = .init(title: "Onsite", date: Calendar.current.startOfDay(for: Date(timeIntervalSince1970: 1_799_971_200)), company: "acme", family: "software", band: "mid", list: "mine-a")
        let experience = Experience(
            id: 42, company: "acme-corp", role: "Engineer", level: "L4", location: "Remote", date: EvidenceDate.parse("2026-10-14")!,
            precision: "day", outcome: "offer", notes: "fine", name: "Pat", helpful: 0, postedAt: when,
            rounds: [.init(position: 1, kind: "coding", minutes: 45, notes: nil, questions: [.init(id: "two-sum", variant: "sorted")]),
                     .init(position: 2, kind: "behavioral", minutes: 30)])
        progress.myPosts = [.init(experience: experience, status: "held", reason: nil, clientID: "aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa")]
        return progress
    }

    @Test func everythingInLocalProgressComesBackFromUserDB() throws {
        let temp = TemporaryDirectory()
        let user = try Self.store(temp.url)
        let progress = UserProgressStore(user: user)
        let saved = Self.sampleProgress()
        try progress.save(saved, replacing: LocalProgress())
        user.close()
        let again = UserProgressStore(user: try Self.store(temp.url)).load()
        #expect(again.marks == saved.marks)
        #expect(again.myLists == saved.myLists)
        #expect(again.pinnedLists == saved.pinnedLists)
        #expect(Set(again.pinnedCompanies) == Set(saved.pinnedCompanies))
        #expect(again.savedExperiences == saved.savedExperiences)
        #expect(again.helpfulExperiences == saved.helpfulExperiences)
        #expect(again.reportedExperiences == saved.reportedExperiences)
        #expect(again.taps == saved.taps)
        #expect(again.draft == saved.draft)
        #expect(again.goal == saved.goal)
        #expect(again.lastList == saved.lastList)
        let post = try #require(again.myPosts.first)
        #expect(post.experience.id == 42)
        #expect(post.experience.company == "acme-corp")
        #expect(post.experience.postedAt == saved.myPosts[0].experience.postedAt, "when it was posted survives")
        #expect(post.experience.role == "Engineer" && post.experience.level == "L4" && post.experience.name == "Pat" && post.experience.notes == "fine")
        #expect(post.experience.precision == "day")
        #expect(post.experience.rounds.map(\.kind) == ["coding", "behavioral"])
        #expect(post.experience.rounds[0].questions.first?.id == "two-sum")
        #expect(post.status == "held")
        #expect(post.clientID == "aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa")
    }

    @Test func aListFromBeforeTheCategoriesGotTheirNamesKeepsItsSectionsUnderTheNamesOfToday() throws {
        let temp = TemporaryDirectory()
        let store = UserProgressStore(user: try Self.store(temp.url))
        var saved = LocalProgress()
        saved.myLists = [CatalogLists.List(id: "my-mix", name: "Mix", kind: .mine, description: "", groups: [
            .init(name: "DSA", groups: [.init(name: "Arrays", items: [.init(id: "a")])]), .init(name: "Build", items: [.init(id: "l")]),
            .init(name: "Mine", items: [.init(id: "m")]),
        ])]
        try store.save(saved, replacing: LocalProgress())
        let list = try #require(store.load().myLists.first)
        #expect(list.groups?.map(\.name) == ["Coding", "Low-level design", "Mine"])
        #expect(list.allItems.map(\.id) == ["a", "l", "m"] && list.groups?[0].groups?[0].name == "Arrays", "nothing in it moved")
    }

    @Test func aSaveWritesOnlyWhatChangedAndDeletesWhatWasRemoved() throws {
        let temp = TemporaryDirectory()
        let user = try Self.store(temp.url)
        let store = UserProgressStore(user: user)
        var progress = Self.sampleProgress()
        try store.save(progress, replacing: LocalProgress())
        let old = progress
        progress.marks["two-sum"] = nil
        progress.pinnedCompanies = []
        try store.save(progress, replacing: old)
        #expect(store.load().marks.keys.sorted() == ["lru-cache"])
        #expect(store.load().pinnedCompanies.isEmpty)
        #expect(store.load().myLists == old.myLists, "an untouched table is left alone")
    }

    @Test func savingWaitsWhenTheFileIsNewerThanTheApp() throws {
        let temp = TemporaryDirectory()
        let user = try Self.store(temp.url)
        try user.database?.setUserVersion(99)
        user.close()
        let newer = try Self.store(temp.url)
        #expect(newer.mode == .readOnly)
        let store = UserProgressStore(user: newer)
        #expect(!store.canSave)
        #expect(try store.save(Self.sampleProgress(), replacing: LocalProgress()) == false)
        #expect(store.load().marks.isEmpty)
    }

    // MARK: - Flags

    @Test func aFlagKeepsItsNoteInTheOutboxUntilItIsSent() throws {
        let temp = TemporaryDirectory()
        let user = try Self.store(temp.url)
        let store = UserFlagStore(user: user)
        var flag = LocalQuestionFlag(clientID: "bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb", questionID: "lru-cache", kind: "statement", note: "the second example is off", at: Self.when)
        try store.save([flag])
        #expect(try user.database?.scalarInt("SELECT count(*) FROM outbox WHERE kind = 'flagQuestion'") == 1)
        #expect(store.load().first?.note == "the second example is off")
        #expect(store.load().first?.isUnsent == true)
        // Sent: the server has it, the words go.
        flag.status = LocalQuestionFlag.open
        flag.note = nil
        try store.save([flag])
        #expect(try user.database?.scalarInt("SELECT count(*) FROM outbox") == 0)
        #expect(store.load().first?.note == nil)
        #expect(store.load().first?.status == "open")
        // Discarded.
        try store.save([])
        #expect(store.load().isEmpty)
    }

    @Test func savingAFlagKeepsTheOutboxRowsRetryState() throws {
        let temp = TemporaryDirectory()
        let user = try Self.store(temp.url)
        let store = UserFlagStore(user: user)
        let flag = LocalQuestionFlag(clientID: "bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb", questionID: "lru-cache", kind: "other", note: "x", at: Self.when)
        try store.save([flag])
        try user.database?.execute("UPDATE outbox SET tries = 3, next_at = '2026-11-08T10:00:00Z'")
        var edited = flag
        edited.note = "x, and more"
        try store.save([edited])
        #expect(try user.database?.scalarInt("SELECT tries FROM outbox") == 3)
        #expect(store.load().first?.note == "x, and more")
    }

    @Test func aPostWithNoClientIDKeepsTheSameOneEveryTimeItIsSaved() throws {
        let temp = TemporaryDirectory()
        let user = try Self.store(temp.url)
        let store = UserProgressStore(user: user)
        var progress = Self.sampleProgress()
        progress.myPosts[0].clientID = nil
        try store.save(progress, replacing: LocalProgress())
        let first = try #require(try user.database?.scalarText("SELECT client_id FROM my_post"))
        progress.myPosts[0].status = "live"
        try store.save(progress, replacing: Self.sampleProgress())
        #expect(try user.database?.scalarText("SELECT client_id FROM my_post") == first)
    }

    @Test func aFlagWrittenWhileSavingIsPausedSaysSoInsteadOfPretendingToSave() throws {
        let temp = TemporaryDirectory()
        let user = try Self.store(temp.url)
        try user.database?.setUserVersion(99)
        user.close()
        let newer = try Self.store(temp.url)
        #expect(throws: UserProgressError.savingPaused) {
            try UserFlagStore(user: newer).save([LocalQuestionFlag(questionID: "q", kind: "other", note: "words", at: Self.when)])
        }
    }

    @Test func anUnreadableProgressFileIsKeptAndTheRestStillImports() throws {
        let temp = TemporaryDirectory()
        let paths = OpenGrindPaths(root: temp.url)
        try Data("{ this is not progress".utf8).write(to: paths.progressFile)
        try QuestionFlagStore(file: paths.flagsFile).save([LocalQuestionFlag(questionID: "lru-cache", kind: "other", note: "n", at: Self.when)])
        let source = LegacyImport.Source.read(paths: paths)
        #expect(source.unreadable == ["progress.json.unreadable"])
        #expect(FileManager.default.fileExists(atPath: temp.url.appending(path: "progress.json.unreadable").path))
        #expect(FileManager.default.fileExists(atPath: paths.progressFile.path), "the original stays too")
        let user = try Self.store(temp.url) { try LegacyImport.write(source, into: $0) }
        #expect(user.mode == .readWrite)
        #expect(UserFlagStore(user: user).load().count == 1)
    }

    @Test func oneBadPartCostsThatPartAndNotTheRestOfTheImport() throws {
        let temp = TemporaryDirectory()
        var progress = Self.sampleProgress()
        progress.taps.append(.init(question: "two-sum", company: "acme", month: "not-a-month", round: nil, at: Self.when))  // a month the table refuses
        let source = LegacyImport.Source(progress: progress, flags: [], history: [], hadProgressFile: true)
        var report: LegacyImport.Report?
        let user = try Self.store(temp.url) { report = try LegacyImport.write(source, into: $0) }
        #expect(report?.skipped.contains { $0.hasPrefix("taps: 1 of 2") } == true, "\(report?.skipped ?? [])")
        #expect(UserProgressStore(user: user).load().taps.count == 1, "the good tap came in")
        #expect(UserProgressStore(user: user).load().marks.count == 2, "the marks still came in")
        #expect(UserProgressStore(user: user).load().pinnedCompanies.count == 2)
    }

    @Test(arguments: ["America/Los_Angeles", "Asia/Kolkata", "Pacific/Auckland", "UTC"])
    func aGoalDayIsTheLocalCalendarDayAtAnyTimeOfDay(zone: String) throws {
        var calendar = Calendar(identifier: .gregorian)
        calendar.timeZone = try #require(TimeZone(identifier: zone))
        // 10:00 on 29 Nov, local: the UTC day can be the 28th or the 29th, and the local day must come back.
        let picked = try #require(calendar.date(from: DateComponents(year: 2026, month: 11, day: 29, hour: 10, minute: 30)))
        let text = UserProgressStore.dayString(picked, calendar: calendar)
        #expect(text == "2026-11-29")
        let back = try #require(UserProgressStore.day(text, calendar: calendar))
        #expect(calendar.dateComponents([.year, .month, .day], from: back) == DateComponents(year: 2026, month: 11, day: 29))
    }

    @Test func anUnreadableFlagsFileIsKeptAndReported() throws {
        let temp = TemporaryDirectory()
        let paths = OpenGrindPaths(root: temp.url)
        try Data("[{broken".utf8).write(to: paths.flagsFile)
        let source = LegacyImport.Source.read(paths: paths)
        #expect(source.unreadable.contains("flags.json.unreadable"))
        #expect(FileManager.default.fileExists(atPath: temp.url.appending(path: "flags.json.unreadable").path))
    }

    @Test func aPostKeepsTheNameTheCompanyWasTypedAs() throws {
        let temp = TemporaryDirectory()
        let user = try Self.store(temp.url)
        let store = UserProgressStore(user: user)
        var progress = Self.sampleProgress()
        progress.myPosts[0].experience.company = "Acme Corp"
        try store.save(progress, replacing: LocalProgress())
        #expect(store.load().myPosts.first?.experience.company == "Acme Corp")
    }

    // MARK: - Statuses

    /// A session of `question`, from the samples `LocalProgressTests` makes.
    static func entry(_ question: String, _ entry: SessionHistoryEntry) -> SessionHistoryEntry {
        var entry = entry
        entry.record.problem.id = question
        return entry
    }

    static func rows(_ user: UserStore) throws -> [String] {
        try #require(user.database).query("SELECT question_id, status, last_solved FROM question_status ORDER BY question_id")
            .map { "\($0[0].text ?? "") \($0[1].int ?? -1) \($0[2].text ?? "-")" }
    }

    @Test func historyFromBeforeTheUpdateGivesEveryQuestionItsStatus() throws {
        let temp = TemporaryDirectory()
        let user = try Self.store(temp.url)
        let store = UserProgressStore(user: user)
        let at = Self.when
        let history = [
            Self.entry("solved", LocalProgressTests.practice(at: at, passed: 3)),
            Self.entry("hinted", LocalProgressTests.practice(at: at, passed: 3, hints: 1)),
            Self.entry("tried", LocalProgressTests.practice(at: at, passed: 1)),
            Self.entry("tried-then-solved", LocalProgressTests.session(.interview, at: at.addingTimeInterval(5000), passed: 3)),
            Self.entry("tried-then-solved", LocalProgressTests.practice(at: at, passed: 0)),
            Self.entry("lesson", LocalProgressTests.session(.learn, at: at, lastPhase: .wrapUp)),
            Self.entry("unfinished", LocalProgressTests.session(.interview, at: at, passed: 3, complete: false)),
            Self.entry("marked-after", LocalProgressTests.practice(at: at, passed: 3)),
        ]
        let marks: [String: LocalProgress.Mark] = [
            "marked": .init(status: .solved, at: at),
            "marked-after": .init(status: .attempted, at: at.addingTimeInterval(9000)),
            "not-started": .init(status: .none, at: at),
        ]
        #expect(try Self.rows(user).isEmpty)
        store.refreshStatuses(history: history, marks: marks)
        let ended = UserTime.string(at.addingTimeInterval(600))
        #expect(try Self.rows(user) == [
            "hinted 2 \(ended)", "lesson 2 \(UserTime.string(at.addingTimeInterval(1800)))", "marked 3 \(UserTime.string(at))", "marked-after 1 -",
            "not-started 0 -", "solved 3 \(ended)", "tried 1 -", "tried-then-solved 3 \(UserTime.string(at.addingTimeInterval(6800)))",
        ])
    }

    @Test func aMarkSetChangedAndClearedMovesOnlyItsOwnRow() throws {
        let temp = TemporaryDirectory()
        let user = try Self.store(temp.url)
        let store = UserProgressStore(user: user)
        let history = [Self.entry("two-sum", LocalProgressTests.practice(at: Self.when, passed: 1))]
        store.setStatus(.solved, lastSolved: nil, for: "another")
        for status in [QuestionStatus.solved, .solvedWithHelp, .attempted, .none] {
            let marks = ["two-sum": LocalProgress.Mark(status: status, at: Self.when.addingTimeInterval(60)), "coin-change": .init(status: status, at: Self.when)]
            store.refreshStatuses(history: history, marks: marks, only: ["two-sum", "coin-change"])
            #expect(store.statuses() == ["two-sum": status, "coin-change": status, "another": .solved])
        }
        // Cleared: what History says is left, and no row where it says nothing.
        store.refreshStatuses(history: history, marks: [:], only: ["two-sum", "coin-change"])
        #expect(store.statuses() == ["two-sum": .attempted, "another": .solved])
    }

    @Test func aDeletedSessionTakesItsStatusWithIt() throws {
        let temp = TemporaryDirectory()
        let store = UserProgressStore(user: try Self.store(temp.url))
        let tried = Self.entry("two-sum", LocalProgressTests.practice(at: Self.when, passed: 1))
        let solved = Self.entry("two-sum", LocalProgressTests.practice(at: Self.when.addingTimeInterval(900), passed: 3))
        store.refreshStatuses(history: [solved, tried], marks: [:])
        #expect(store.statuses() == ["two-sum": .solved])
        store.refreshStatuses(history: [tried], marks: [:])
        #expect(store.statuses() == ["two-sum": .attempted])
        store.refreshStatuses(history: [], marks: [:])
        #expect(store.statuses().isEmpty)
    }

    @Test func aMergedQuestionsSessionsCountForTheOneThatStayed() throws {
        let temp = TemporaryDirectory()
        let store = UserProgressStore(user: try Self.store(temp.url))
        let history = [
            Self.entry("oldest", LocalProgressTests.practice(at: Self.when, passed: 3)),
            Self.entry("kept", LocalProgressTests.practice(at: Self.when.addingTimeInterval(900), passed: 1)),
        ]
        store.setStatus(.solved, lastSolved: Self.when, for: "oldest")
        store.refreshStatuses(history: history, marks: [:], former: ["oldest": "older", "older": "kept"])
        #expect(store.statuses() == ["kept": .solved])
    }

    @Test func rowsThatHaveNotChangedAreNotWritten() throws {
        let temp = TemporaryDirectory()
        let user = try Self.store(temp.url)
        let store = UserProgressStore(user: user)
        let db = try #require(user.database)
        var history = [Self.entry("two-sum", LocalProgressTests.practice(at: Self.when, passed: 3)), Self.entry("lru-cache", LocalProgressTests.practice(at: Self.when, passed: 1))]
        let marks = ["coin-change": LocalProgress.Mark(status: .solved, at: Self.when)]
        store.refreshStatuses(history: history, marks: marks)
        let written = try db.scalarInt("SELECT total_changes()") ?? 0
        store.refreshStatuses(history: history, marks: marks)
        #expect(try db.scalarInt("SELECT total_changes()") == written)
        history.append(Self.entry("lru-cache", LocalProgressTests.practice(at: Self.when.addingTimeInterval(900), passed: 3)))
        store.refreshStatuses(history: history, marks: marks)
        #expect(try db.scalarInt("SELECT total_changes()") == written + 1)
    }

    // MARK: - First launch

    func writeLegacyFiles(_ paths: OpenGrindPaths) throws {
        try LocalProgressStore(file: paths.progressFile).save(Self.sampleProgress())
        try QuestionFlagStore(file: paths.flagsFile).save([
            LocalQuestionFlag(clientID: "cccccccc-cccc-4ccc-8ccc-cccccccccccc", questionID: "lru-cache", kind: "other", note: "n", at: Self.when),
        ])
        let sessions = SessionStore(paths: paths)
        let directory = try sessions.create(SessionStoreTests.record(startedAt: Self.when))
        try directory.writeOutcome(SessionStoreTests.outcome())
    }

    @Test func theFirstLaunchBringsTheOldFilesIn() throws {
        let temp = TemporaryDirectory()
        let paths = OpenGrindPaths(root: temp.url)
        try writeLegacyFiles(paths)
        let source = LegacyImport.Source.read(paths: paths)
        var report: LegacyImport.Report?
        let user = try Self.store(temp.url) { db in report = try LegacyImport.write(source, into: db) }
        #expect(user.isNew)
        #expect(report?.marks == 2)
        #expect(report?.flags == 1)
        #expect(report?.attempts == 1)
        let loaded = UserProgressStore(user: user).load()
        #expect(loaded.marks.keys.sorted() == ["lru-cache", "two-sum"])
        #expect(loaded.myLists.count == 2)
        #expect(loaded.myPosts.count == 1)
        #expect(UserFlagStore(user: user).load().first?.note == "n")
        // The session is an attempt, pointing at its folder; its question has a status.
        let attempt = try #require(user.database?.query("SELECT question_id, kind, path FROM attempt").first)
        #expect(attempt[1].text == "interview")
        #expect(attempt[2].text?.hasPrefix("sessions/") == true)
        #expect(UserProgressStore(user: user).statuses()["two-sum"] == .solved)
        // The old files are still there.
        #expect(FileManager.default.fileExists(atPath: paths.progressFile.path))
        // A second launch imports nothing again.
        user.close()
        var ran = false
        let second = try Self.store(temp.url) { _ in ran = true }
        #expect(!second.isNew && !ran)
    }

    @Test func aFailedImportMakesNoFileAndTheNextLaunchTriesAgain() throws {
        let temp = TemporaryDirectory()
        struct Boom: Error {}
        let failed = try Self.store(temp.url) { _ in throw Boom() }
        #expect(failed.mode == .unavailable)
        #expect(!FileManager.default.fileExists(atPath: temp.url.appending(path: "user.db").path))
        let retry = try Self.store(temp.url) { try $0.execute("INSERT INTO follow VALUES ('acme')") }
        #expect(retry.mode == .readWrite)
        #expect(try retry.database?.scalarInt("SELECT count(*) FROM follow") == 1)
    }

    @Test func aDamagedStartingFileMissingEverythingStillOpens() throws {
        let temp = TemporaryDirectory()
        let paths = OpenGrindPaths(root: temp.url)
        let source = LegacyImport.Source.read(paths: paths)  // nothing exists
        #expect(source.hadProgressFile == false)
        let user = try Self.store(temp.url) { try LegacyImport.write(source, into: $0) }
        #expect(user.mode == .readWrite)
        #expect(UserProgressStore(user: user).load() == LocalProgress())
        #expect(UserProgressStore(user: user).load().pinnedLists.isEmpty, "a new user has no pins they didn't choose")
    }
}
