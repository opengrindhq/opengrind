import AppKit
import Foundation
import OpenGrindCore
import OpenGrindData
import OpenGrindDossier
import OpenGrindLLM
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// Flagging a question in the app: who sees Flag, what the sheet is told, when
/// sign-in is asked for, and what a room does around the sheet. The app here is the demo: it
/// stores and never sends. The Session tests have the outbox against a stub server.
@MainActor
@Suite("Flagging a question in the app", .serialized)
struct QuestionFlagAppTests {
    nonisolated static var built: Bool { FileManager.default.fileExists(atPath: BuiltCatalog.directory.appending(path: "system-design.json").path) }

    private func subject(_ id: String = "pair-gap") -> QuestionFlagSubject {
        QuestionFlagSubject(id: id, title: "Pair With Gap", reasons: QuestionFlagKind.allCases)
    }

    // MARK: - Who sees it, and which reasons

    @Test("DSA and SQL offer all four reasons")
    func reasonsOnCodedQuestions() throws {
        for domain in ["dsa", "sql"] {
            let entry = CatalogEntry(id: "q", title: "Q", difficulty: .easy, topics: [], domain: domain)
            #expect(try #require(QuestionFlagSubject(entry: entry)).reasons == [.statement, .test, .solution, .other], "\(domain)")
        }
    }

    @Test("System design has no tests, and a solution only when its listing says so")
    func reasonsOnSystemDesign() {
        let without = SystemDesignListing(id: "hld-x", title: "X", track: "hld", category: "c", difficulty: .hard, hasSolution: false)
        #expect(QuestionFlagSubject(listing: without).reasons == [.statement, .other])
        let with = SystemDesignListing(id: "hld-y", title: "Y", track: "hld", category: "c", difficulty: .hard, hasSolution: true)
        #expect(QuestionFlagSubject(listing: with).reasons == [.statement, .solution, .other])
    }

    @Test("A Reported question has nothing to correct, so no Flag")
    func hiddenOnReported() {
        let reported = CatalogEntry(id: "r", title: "R", difficulty: .easy, topics: [], status: "reported")
        #expect(QuestionFlagSubject(entry: reported) == nil)
    }

    @Test("The app goes by the listing for system design, and by the entry for the rest", .enabled(if: QuestionFlagAppTests.built, "run mac/scripts/bundle-catalog.sh first"), .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func subjectsFromTheCatalog() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.repo != nil && app.systemDesign.total > 0 }
        let listing = try #require(app.systemDesign.index?.questions.first { $0.hasSolution })
        #expect(app.flagSubject(listing.id)?.reasons == [.statement, .solution, .other])
        let bare = try #require(app.systemDesign.index?.questions.first { !$0.hasSolution })
        #expect(app.flagSubject(bare.id)?.reasons == [.statement, .other])
        let question = try #require(app.allEntries().first { $0.isPlayable })
        #expect(app.flagSubject(question.id)?.reasons == [.statement, .test, .solution, .other])
        let sql = try #require(app.allEntries().first { $0.isSQL })
        #expect(app.flagSubject(sql.id)?.reasons == [.statement, .test, .solution, .other])
        if let reported = app.allEntries().first(where: { !$0.isPlayable }) { #expect(app.flagSubject(reported.id) == nil) }
        #expect(app.flagSubject("no-such-question") == nil)
    }

    // MARK: - Hiding rules

    @Test("With the identity hidden, the sheet is told \"Today's problem\", never the title")
    func noTitleWhenHidden() {
        let hidden = subject().inRoom(isIdentityHidden: true, lastFailedTest: nil, openedAt: Date())
        #expect(hidden.title == "Today's problem")
        #expect(!String(describing: hidden).contains("Pair With Gap"))
        #expect(subject().inRoom(isIdentityHidden: false, lastFailedTest: nil, openedAt: Date()).title == "Pair With Gap")
    }

    @Test("A practice room on a random pick hides the title from the sheet")
    func practiceRoomHidesTheTitle() {
        let model = PracticeModel(
            problem: PracticeFixtures.dossier(), language: .python, isRandom: true, settings: OpenGrindSettings(), runner: RecordingRunner(),
            store: nil, appIsDark: false)
        defer { model.close() }
        model.flagOffer = subject()
        #expect(model.flagSubject?.title == "Today's problem")
        #expect(model.flagSubject?.isIdentityHidden == true)
        #expect(model.flagSubject?.flagsSince != nil)
    }

    @Test("A room ignores earlier flags when the identity is hidden, and not otherwise")
    func aRoomIgnoresEarlierFlagsWhenHidden() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        app.questionFlags = [LocalQuestionFlag(questionID: "pair-gap", kind: "statement", status: LocalQuestionFlag.open, at: Date().addingTimeInterval(-3600))]
        #expect(app.flagState(of: subject()) == .open)
        let named = subject().inRoom(isIdentityHidden: false, lastFailedTest: nil, openedAt: Date())
        #expect(app.flagState(of: named) == .open, "a named question's room shows it")
        let hidden = subject().inRoom(isIdentityHidden: true, lastFailedTest: nil, openedAt: Date().addingTimeInterval(-60))
        #expect(app.flagState(of: hidden) == .none, "a filled icon on a random pick would hint which one it is")
        #expect(app.flagWaiting(on: hidden) == nil)

        // One made in this room does show.
        app.flag(hidden, kind: .statement, note: "It says one-based.", inRoom: true)
        #expect(app.flagState(of: hidden) == .unsent(.signedOut))
    }

    @Test("A room's subject follows the last run's first failed test")
    func aRoomKnowsTheLastFailedTest() async throws {
        let runner = RecordingRunner(passes: false)
        let model = PracticeFixtures.model(runner: runner)
        defer { model.close() }
        model.flagOffer = subject()
        #expect(model.flagSubject?.lastFailedTest == nil)
        model.run()
        try await eventually { model.lastResult != nil }
        let first = try #require(model.lastResult?.result.cases.first?.testID)
        #expect(model.flagSubject?.lastFailedTest == first)
    }

    @Test("A room offers Flag only on a question that can be flagged", .enabled(if: QuestionFlagAppTests.built, "run mac/scripts/bundle-catalog.sh first"), .enabled(if: BundledPaths.available, "run mac/scripts/bundle-shards.sh first"))
    func flagOfferFollowsTheQuestion() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        try await eventually { app.repo != nil }
        let own = PracticeFixtures.model()
        app.showPractice(own)
        #expect(own.flagSubject == nil, "the fixture's question isn't in the catalog: it's as good as your own")
        app.leavePractice()

        let id = try #require(app.allEntries().first { $0.isPlayable }?.id)
        let dossier = try await app.loadDossier(id: id)
        let model = PracticeModel(problem: dossier, language: .python, isRandom: false, settings: OpenGrindSettings(), runner: RecordingRunner(), store: nil, appIsDark: false)
        app.showPractice(model)
        #expect(model.flagSubject?.id == id)
        app.leavePractice()
    }

    // MARK: - Sending and sign-in

    @Test("Send is disabled with no note, unless the kind is test and a failed test is known")
    func sendRule() {
        #expect(!QuestionFlagWords.canSend(kind: .statement, note: "", failedTest: nil))
        #expect(!QuestionFlagWords.canSend(kind: .test, note: "", failedTest: nil))
        #expect(QuestionFlagWords.canSend(kind: .test, note: "", failedTest: "t1"))
        #expect(!QuestionFlagWords.canSend(kind: .other, note: "", failedTest: "t1"))
        #expect(QuestionFlagWords.canSend(kind: .other, note: "x", failedTest: nil))
    }

    @Test("Signed out, Send saves at once and sign-in opens after the sheet has gone, once per run")
    func signedOutSendAsksOnce() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        #expect(app.account == nil)
        app.flag(subject(), kind: .statement, note: " It says one-based. ")

        #expect(!app.isSignInPresented, "not while the flag sheet is still closing")
        let stored = UserFlagStore(user: app.userStore!).load()
        #expect(stored.count == 1, "stored before anything else happens")
        #expect(stored.first?.note == "It says one-based." && stored.first?.isUnsent == true)
        #expect(app.flagState(of: subject()) == .unsent(.signedOut))

        try await eventually { app.isSignInPresented }
        #expect(app.signInReason == "to send your flag")

        app.isSignInPresented = false
        app.flag(subject("another"), kind: .other, note: "Something else.")
        try await Task.sleep(for: .milliseconds(600))  // quiet: at most once per app run
        #expect(!app.isSignInPresented, "at most once per app run")
    }

    @Test("In a room, Send saves and never asks: it would take someone out of a live session")
    func aRoomNeverAsks() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        app.flag(subject(), kind: .statement, note: "It says one-based.", inRoom: true)
        try await Task.sleep(for: .milliseconds(600))  // quiet: the page's line asks later
        #expect(!app.isSignInPresented)
        #expect(app.questionFlags.count == 1)
        #expect(app.flagState(of: subject()) == .unsent(.signedOut), "the page's line asks later")
    }

    @Test("With no network, sign-in isn't offered: it can only fail")
    func noNetworkNoAsk() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        app.hasNetwork = false
        app.flag(subject(), kind: .statement, note: "It says one-based.")
        try await Task.sleep(for: .milliseconds(600))  // quiet: nothing more happens
        #expect(!app.isSignInPresented)
        #expect(app.questionFlags.count == 1)
    }

    @Test("The demo stores and never sends")
    func theDemoNeverSends() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        app.account = CommunityClient.Account(session: "s", login: "l", since: "2016-09-13", canPost: true)
        app.flag(subject(), kind: .statement, note: "It says one-based.", inRoom: true)
        await app.flushFlags()
        #expect(!app.isSendingFlags)
        #expect(app.questionFlags.first?.isUnsent == true)
        #expect(app.questionFlags.first?.note == "It says one-based.")
    }

    @Test("Reopening changes the same flag, and Discard takes it and its note away")
    func reopeningAndDiscarding() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        app.flag(subject(), kind: .statement, note: "First words.", inRoom: true)
        let waiting = try #require(app.flagWaiting(on: subject()))
        #expect(waiting.note == "First words." && waiting.kind == "statement")

        app.flag(subject(), kind: .solution, note: "Second words.", replacing: waiting.clientID, inRoom: true)
        #expect(app.questionFlags.count == 1)
        #expect(app.questionFlags[0].clientID == waiting.clientID)
        #expect(app.questionFlags[0].note == "Second words." && app.questionFlags[0].kind == "solution")

        app.discardFlag(waiting.clientID)
        #expect(app.questionFlags.isEmpty)
        #expect(UserFlagStore(user: app.userStore!).load().isEmpty, "gone from disk too")
        #expect(app.flagState(of: subject()) == .none)
    }

    @Test("A failed test goes only with kind test")
    func aFailedTestGoesOnlyWithTest() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        var inRoom = subject()
        inRoom.lastFailedTest = "two-zeros"
        app.flag(inRoom, kind: .test, note: "", inRoom: true)
        #expect(app.questionFlags[0].testID == "two-zeros" && app.questionFlags[0].note == nil)
        app.flag(inRoom, kind: .statement, note: "Words.", inRoom: true)
        #expect(app.questionFlags[1].testID == nil)
    }

    @Test("Flags stay out of the progress tables")
    func progressIsUntouched() async throws {
        let temp = TemporaryDirectory()
        let app = RoomFixtures.app(root: temp.url)
        app.progress.pinnedCompanies = ["amazon"]
        let progress = UserProgressStore(user: app.userStore!)
        let before = progress.load()
        app.flag(subject(), kind: .statement, note: "It says one-based.", inRoom: true)
        #expect(progress.load() == before)
        let db = try #require(app.userStore?.database)
        // The note lives in the outbox row alone.
        #expect(try db.scalarInt("SELECT count(*) FROM my_flag WHERE COALESCE(reason, '') LIKE '%one-based%'") == 0)
        #expect(try db.scalarInt("SELECT count(*) FROM outbox WHERE body LIKE '%one-based%'") == 1)
        app.discardFlag(app.questionFlags[0].clientID)
        #expect(progress.load() == before)
        #expect(try db.scalarInt("SELECT count(*) FROM outbox") == 0)
    }

    @Test("A new launch reads the flags back")
    func aLaunchReadsThemBack() async throws {
        let temp = TemporaryDirectory()
        let first = RoomFixtures.app(root: temp.url)
        first.flag(subject(), kind: .statement, note: "It says one-based.", inRoom: true)
        let second = RoomFixtures.app(root: temp.url)
        #expect(second.questionFlags == first.questionFlags.map { flag in
            // Dates are stored to the second.
            UserFlagStore(user: first.userStore!).load().first { $0.clientID == flag.clientID } ?? flag
        })
        #expect(second.flagState(of: subject()) == .unsent(.signedOut))
    }

    // MARK: - A live room

    @Test("The sheet stops the clock and silences the interviewer, and closing it starts them again")
    func theSheetPausesTheRoom() async throws {
        let (room, _) = try await RoomFixtures.startedRoom()
        defer { room.close() }
        try await eventually { room.snapshot.phase > .notStarted }
        #expect(!room.isRoomCovered && !room.snapshot.isPaused)

        room.roomCoverChanged(.flag, open: true)
        #expect(room.isRoomCovered)
        try await eventually { room.snapshot.isPaused }
        let frozen = room.snapshot.elapsed
        try await Task.sleep(for: .milliseconds(400))  // quiet: the clock doesn't move
        #expect(room.snapshot.elapsed == frozen, "the clock doesn't move")

        room.roomCoverChanged(.flag, open: false)
        #expect(!room.isRoomCovered)
        try await eventually { !room.snapshot.isPaused }
        try await eventually { room.snapshot.elapsed > frozen }
    }

    @Test("Keys going away leaves the room covered by the Flag sheet, and the other way round")
    func coversAnswerForThemselves() async throws {
        let (room, _) = try await RoomFixtures.startedRoom()
        defer { room.close() }
        try await eventually { room.snapshot.phase > .notStarted }

        room.roomCoverChanged(.flag, open: true)
        try await eventually { room.snapshot.isPaused }
        room.roomCoverChanged(.keys, open: false)    // the analysis recovered and its banner left, with Keys never opened
        #expect(room.isRoomCovered)
        try await Task.sleep(for: .milliseconds(200))  // quiet: the clock stays stopped behind the Flag sheet
        #expect(room.snapshot.isPaused, "the clock stays stopped behind the Flag sheet")

        room.roomCoverChanged(.keys, open: true)
        room.roomCoverChanged(.flag, open: false)
        #expect(room.isRoomCovered, "Keys is still up")
        room.roomCoverChanged(.keys, open: false)
        #expect(!room.isRoomCovered)
        try await eventually { !room.snapshot.isPaused }
    }

    @Test("An open and a close straight after end up running, in order")
    func openAndCloseInOrder() async throws {
        let runner = SlowRunner(delay: .zero)
        let (room, session) = try await RoomFixtures.startedRoom(runner: runner)
        defer { room.close() }
        try await eventually { room.snapshot.phase > .notStarted }
        for _ in 0..<5 {
            room.roomCoverChanged(.flag, open: true)
            room.roomCoverChanged(.flag, open: false)
        }
        // A run goes through the same queue after the ten: once it reaches the runner, the session has applied every pause and
        // resume before it, in order, and must be running.
        room.codeSource = { "def has_pair_with_gap(nums, k):\n    return True\n" }
        room.runCode()
        try await eventually("the run after the ten reached the runner") { runner.calls == 1 }
        #expect(await session.latestSnapshot?.isPaused == false)
    }

    /// A talker that opens at once, takes all afternoon over the next reply, and answers the one after.
    private func slowSecondReply(_ answer: String) -> ScriptedChatModel {
        ScriptedChatModel(script: .handler { _, index in
            switch index {
            case 0: ScriptedChatModel.Response("Hi, I'm Sam. The problem is on your screen now.")
            case 1: ScriptedChatModel.Response("Never shown.", pacing: .init(firstTokenDelay: .seconds(600), perTokenDelay: .zero))
            default: ScriptedChatModel.Response(answer)
            }
        })
    }

    @Test("Flagging while the interviewer thinks: closing the sheet brings the answer, not a minute's silence")
    func theSheetDuringAThinkingInterviewer() async throws {
        let answer = "No, there's always at least one value."
        let talker = slowSecondReply(answer)
        let (room, _) = try await RoomFixtures.startedRoom(talker: talker)
        defer { room.close() }
        try await eventually { room.snapshot.problemRevealed }
        room.draft = "Can the list be empty?"
        room.send()
        try await eventually { talker.requests.count == 2 && room.snapshot.interviewer == .thinking }

        room.roomCoverChanged(.flag, open: true)
        try await eventually { room.snapshot.isPaused }
        #expect(room.snapshot.interviewer == .idle)
        #expect(talker.requests.count == 2)

        room.roomCoverChanged(.flag, open: false)
        try await eventually { room.snapshot.transcript.last?.text == answer }
        #expect(room.snapshot.transcript.map(\.text).contains("Can the list be empty?"))
        #expect(!room.snapshot.transcript.contains { $0.text.contains("silent") })
    }

    @Test("Flagging mid-sentence in a voice room: the sentence still counts, and closing the sheet gets it answered")
    func theSheetOverASentence() async throws {
        let answer = "No, there's always at least one value."
        let ears = FakeEars()
        let talker = ScriptedChatModel(script: .handler { _, index in
            ScriptedChatModel.Response(index == 0 ? "Hi, I'm Sam. The problem is on your screen now." : answer)
        })
        let (room, _) = try await RoomFixtures.startedRoom(ears: ears, talker: talker)
        defer { room.close() }
        try await eventually { room.snapshot.problemRevealed }

        let start = Date.timeIntervalSinceReferenceDate
        ears.send(.speechStarted(at: start))
        ears.send(.partial(text: "can the list", at: start))
        try await eventually { room.snapshot.candidateSpeaking }

        room.roomCoverChanged(.flag, open: true)
        try await eventually { room.snapshot.isPaused }
        ears.send(.paused(at: start + 1))
        ears.send(.transcript(text: "Can the list be empty?", start: start, end: start + 1))
        try await Task.sleep(for: .milliseconds(100))  // quiet: nothing goes out until the sheet closes
        #expect(talker.requests.count == 1, "nothing goes out until the sheet closes")

        room.roomCoverChanged(.flag, open: false)
        try await eventually { room.snapshot.transcript.last?.text == answer }
        #expect(room.snapshot.transcript.map(\.text).contains("Can the list be empty?"))
    }

    @Test("The talk key means nothing while the sheet is up, and works again after")
    func theTalkKeyIsIgnored() throws {
        func event(down: Bool) throws -> NSEvent {
            try #require(NSEvent.keyEvent(
                with: .flagsChanged, location: .zero, modifierFlags: down ? .option : [], timestamp: 0, windowNumber: 0, context: nil,
                characters: "", charactersIgnoringModifiers: "", isARepeat: false, keyCode: TalkKey.rightOption.keyCode))
        }
        var sheetUp = false
        var changes: [Bool] = []
        let monitor = TalkKeyMonitor(key: .rightOption, isIgnored: { sheetUp }) { changes.append($0) }
        defer { monitor.stop() }

        monitor.handle(try event(down: true))
        monitor.handle(try event(down: false))
        #expect(changes == [true, false])

        changes = []
        sheetUp = true
        monitor.handle(try event(down: true))
        monitor.handle(try event(down: false))
        #expect(changes.isEmpty, "typing a note with the key down starts no turn")

        // Held when the sheet opened: the next word from the key ends the turn.
        sheetUp = false
        monitor.handle(try event(down: true))
        #expect(changes == [true])
        sheetUp = true
        monitor.handle(try event(down: false))
        #expect(changes == [true, false])

        sheetUp = false
        changes = []
        monitor.handle(try event(down: true))
        #expect(changes == [true], "works again once the sheet has closed")
        monitor.handle(try event(down: false))
    }
}
