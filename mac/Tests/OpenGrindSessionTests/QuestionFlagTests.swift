import Foundation
import OpenGrindCore
import OpenGrindDossier
import Synchronization
import Testing
@testable import OpenGrindSession

private let day: TimeInterval = 86_400
private let now = Date(timeIntervalSince1970: 1_800_000_000)

private func flag(
    _ id: String = UUID().uuidString.lowercased(), question: String = "two-sum", note: String? = "It says one-based.",
    status: String = LocalQuestionFlag.unsent, at: Date = now, updatedAt: Date? = nil
) -> LocalQuestionFlag {
    LocalQuestionFlag(clientID: id, questionID: question, kind: "statement", note: note, status: status, at: at, updatedAt: updatedAt)
}

private func data(_ text: String) -> Data { Data(text.utf8) }

/// The Worker's two error shapes: `/api/` keeps the first, `/v1/` uses the second.
private let oldError = data(#"{"error":"Sign in again."}"#)
private let newError = data(#"{"error":{"code":"bad_request","message":"That kind isn't one we know."}}"#)
private let page = data("<html><body>Please log in to the Wi-Fi</body></html>")

@Suite("Reading a reply to a flag")
struct FlagOutcomeTests {
    private func read(_ status: Int, _ body: Data, retryAfter: String? = nil) -> FlagOutcome {
        FlagOutcome.classify(status: status, body: body, retryAfter: retryAfter)
    }

    @Test func aTwoHundredFromTheWorkerIsSent() {
        #expect(read(200, data(#"{"ok":true}"#)) == .sent)
    }

    @Test("A page that answers 200 isn't the Worker: a captive portal must not cost a note")
    func aTwoHundredThatIsNotTheWorkersIsNotSent() {
        #expect(read(200, page) == .tryLater)
        #expect(read(200, data("")) == .tryLater)
        #expect(read(200, data(#"{"status":"login"}"#)) == .tryLater)
    }

    @Test func serverErrorsAreKept() {
        for status in [500, 502, 503, 522] {
            #expect(read(status, newError) == .tryLater, "\(status) with the error object")
            #expect(read(status, page) == .tryLater, "\(status) with a page")
        }
    }

    @Test("This route never answers 404 itself, so a 404 means a rollback or a wrong host")
    func aFourOFourIsKept() {
        #expect(read(404, newError) == .tryLater)
        #expect(read(404, page) == .tryLater)
    }

    @Test func aFourTwentyNineWaitsForRetryAfter() {
        #expect(read(429, newError, retryAfter: "3600") == .wait(3600))
        #expect(read(429, newError, retryAfter: " 86400 ") == .wait(86_400))
        #expect(read(429, newError) == .wait(nil), "no header")
        #expect(read(429, newError, retryAfter: "Wed, 21 Oct 2026 07:28:00 GMT") == .wait(nil), "the Worker only sends seconds")
        #expect(read(429, page, retryAfter: "60") == .wait(60), "whoever said it, it costs nothing to wait")
        #expect(read(429, newError, retryAfter: "0") == .wait(0))
    }

    @Test("Retry-After that isn't whole seconds says nothing: these used to reach a conversion that traps", arguments: [
        "inf", "-inf", "infinity", "nan", "NaN", "1e30", "1e3", "3.5", "-5", "", "  ", "soon", "99999999999999999999999",
    ])
    func retryAfterThatSaysNothing(_ header: String) {
        #expect(read(429, newError, retryAfter: header) == .wait(nil))
    }

    @Test func retryAfterHasACeiling() {
        #expect(read(429, newError, retryAfter: "99999999") == .wait(FlagOutcome.longestWait))
        #expect(read(429, newError, retryAfter: "90000") == .wait(90_000), "the Worker's own longest is left alone")
    }

    @Test func aFourOhOneSignsOutOnlyWhenTheWorkerSaidIt() {
        #expect(read(401, newError) == .signIn)
        #expect(read(401, oldError) == .signIn)
        #expect(read(401, page) == .tryLater, "a proxy's login page says nothing about our session")
    }

    @Test func aFourTwentySixAsksForAnUpdate() {
        #expect(read(426, newError) == .updateRequired)
        #expect(read(426, page) == .updateRequired)
    }

    @Test("A 400 or 403 with the error object is refused, in the server's words; without it, kept")
    func refusals() {
        #expect(read(400, newError) == .refused("That kind isn't one we know."))
        #expect(read(403, newError) == .refused("That kind isn't one we know."))
        #expect(read(403, oldError) == .refused("Sign in again."))
        #expect(read(403, page) == .tryLater, "a non-JSON 403 is someone else's")
        #expect(read(403, data("{}")) == .tryLater)
        #expect(read(403, data(#"{"error":""}"#)) == .tryLater)
        #expect(read(400, page) == .tryLater)
        #expect(read(413, newError) == .refused("That kind isn't one we know."), "the contract: any other 4xx with the object")
    }

    @Test func onlyAnAnswerAboutEverythingStopsAFlush() {
        for outcome in [FlagOutcome.wait(nil), .signIn, .updateRequired] { #expect(outcome.stopsFlush) }
        for outcome in [FlagOutcome.sent, .tryLater, .refused("No.")] { #expect(!outcome.stopsFlush) }
    }
}

@Suite("The flag outbox")
struct QuestionFlagOutboxTests {
    /// Three flags, oldest first, and a flush that answers each by id.
    private func flush(canPost: Bool = true, _ answers: [String: FlagOutcome]) async -> (tried: [String], stopped: FlagOutcome?, flags: [LocalQuestionFlag]) {
        var flags = [flag("c", at: now), flag("a", at: now - 2), flag("b", at: now - 1)]
        var tried: [String] = []
        let stopped = await QuestionFlagOutbox.flush(
            canPost: canPost, pending: { flags },
            send: { tried.append($0.clientID); return answers[$0.clientID] ?? .sent },
            record: { flags.apply($1, to: $0, now: now) })
        return (tried, stopped, flags)
    }

    @Test func oldestFirst() async {
        let run = await flush([:])
        #expect(run.tried == ["a", "b", "c"])
        #expect(run.stopped == nil)
    }

    @Test func stopsOnAFourOhOne() async {
        let run = await flush(["a": .signIn])
        #expect(run.tried == ["a"])
        #expect(run.stopped == .signIn)
        #expect(run.flags.allSatisfy { $0.isUnsent }, "everything is kept to send after sign-in")
    }

    @Test func stopsOnAFourTwentyNine() async {
        let run = await flush(["b": .wait(3600)])
        #expect(run.tried == ["a", "b"])
        #expect(run.stopped == .wait(3600))
    }

    @Test func stopsOnAFourTwentySix() async {
        let run = await flush(["a": .updateRequired])
        #expect(run.tried == ["a"] && run.stopped == .updateRequired)
    }

    @Test func movesPastAServerError() async {
        let run = await flush(["a": .tryLater])
        #expect(run.tried == ["a", "b", "c"])
        #expect(run.stopped == nil)
        #expect(run.flags.first { $0.clientID == "a" }?.isUnsent == true)
        #expect(run.flags.first { $0.clientID == "b" }?.status == LocalQuestionFlag.open)
    }

    @Test func movesPastARefusal() async {
        let run = await flush(["a": .refused("No.")])
        #expect(run.tried == ["a", "b", "c"])
        let refused = run.flags.first { $0.clientID == "a" }
        #expect(refused?.isRefused == true && refused?.reason == "No.")
    }

    @Test("While the account can't post, nothing goes and nothing changes: a young account's flag is never refused")
    func skipsEverythingWhileItCantPost() async {
        let run = await flush(canPost: false, [:])
        #expect(run.tried.isEmpty)
        #expect(run.flags.allSatisfy { $0.isUnsent })
    }

    @Test func aRefusedFlagIsntSentAgainByItself() async {
        var flags = [flag("r", status: LocalQuestionFlag.refused), flag("o", status: LocalQuestionFlag.open)]
        var tried = 0
        await QuestionFlagOutbox.flush(canPost: true, pending: { flags }, send: { _ in tried += 1; return .sent }, record: { flags.apply($1, to: $0) })
        #expect(tried == 0)
    }

    @Test("A flag discarded during a flush isn't sent, and one written during it is")
    func readsTheRecordsBeforeEachSend() async {
        var flags = [flag("a", at: now - 2), flag("b", at: now - 1)]
        var tried: [String] = []
        await QuestionFlagOutbox.flush(
            canPost: true, pending: { flags },
            send: {
                tried.append($0.clientID)
                flags.removeAll { $0.clientID == "b" }
                if flags.count == 1 { flags.append(flag("c")) }
                return .tryLater
            },
            record: { _, _ in })
        #expect(tried == ["a", "c"])
    }

    @Test("A note leaves this Mac on a 200 and on nothing else")
    func theNoteIsGoneAfterASendAndKeptAfterEveryOtherAnswer() {
        var sent = [flag("x")]
        sent.apply(.sent, to: sent[0], now: now + 5)
        #expect(sent[0].note == nil)
        #expect(sent[0].status == LocalQuestionFlag.open)
        #expect(sent[0].updatedAt == now + 5)

        for outcome in [FlagOutcome.tryLater, .wait(60), .wait(nil), .signIn, .updateRequired, .refused("No.")] {
            var flags = [flag("x")]
            flags.apply(outcome, to: flags[0])
            #expect(flags[0].note == "It says one-based.", "\(outcome)")
        }
    }

    @Test func aReplyForAFlagDiscardedMeanwhileChangesNothing() {
        var flags = [flag("x")]
        flags.apply(.sent, to: flag("gone"))
        #expect(flags == [flag("x")])
    }

    @Test("A 200 for words that have changed since: the server has the first ones, so the new ones stay, and the line says so")
    func aReplyToOlderWordsKeepsTheNewOnes() {
        var flags = [flag("x", note: "first words")]
        let wentOut = flags[0]
        flags.save(question: "two-sum", kind: .statement, note: "first words, and the detail", failedTest: nil, replacing: "x", now: now)
        flags.apply(.sent, to: wentOut, now: now + 5)
        #expect(flags[0].note == "first words, and the detail")
        #expect(flags[0].isRefused, "not unsent: sending it again would answer 200, store nothing and delete it")
        #expect(flags[0].updatedAt == now + 5)
        guard case .refused(let line, clientID: "x") = flags.state(of: "two-sum", account: nil, now: now) else {
            Issue.record("expected the page to say so")
            return
        }
        #expect(line.contains("as first sent"))
        #expect(flags.state(of: "two-sum", account: nil, now: now).buttonTitle == "Not sent")
    }

    @Test("Send on words changed too late changes nothing: going again would answer 200 and delete them")
    func wordsChangedTooLateCantGoAgain() {
        var flags = [flag("x", note: "first words")]
        let wentOut = flags[0]
        flags.save(question: "two-sum", kind: .statement, note: "first words, and the detail", failedTest: nil, replacing: "x", now: now)
        flags.apply(.sent, to: wentOut, now: now + 5)
        #expect(flags[0].changedAfterItWent)
        let before = flags
        #expect(flags.save(question: "two-sum", kind: .statement, note: "another go", failedTest: nil, replacing: "x", now: now + 9) == "x")
        #expect(flags == before)
        #expect(!flags.hasUnsent)
    }

    @Test("A kind or a test changed since counts as changed too")
    func aReplyToAnOlderKindOrTest() {
        var kind = [flag("x")]
        let kindWent = kind[0]
        kind[0].kind = "other"
        kind.apply(.sent, to: kindWent)
        #expect(kind[0].isRefused && kind[0].note == "It says one-based.")

        var test = [flag("x")]
        let testWent = test[0]
        test[0].testID = "t1"
        test.apply(.sent, to: testWent)
        #expect(test[0].isRefused && test[0].note == "It says one-based.")
    }

    @Test("Changing a flag the server has makes a new one: the old id would add nothing there")
    func aFlagTheServerHasDoesntChange() {
        var flags = [flag("x", note: nil, status: LocalQuestionFlag.open)]
        let id = flags.save(question: "two-sum", kind: .statement, note: "Later words.", failedTest: nil, replacing: "x", now: now)
        #expect(id != "x" && flags.count == 2)
        #expect(flags[0].status == LocalQuestionFlag.open && flags[0].note == nil, "still what the server knows")
        #expect(flags[1].isUnsent && flags[1].note == "Later words.")
    }

    @Test func aFlagUnsentAfterNinetyDaysIsDroppedQuietly() {
        var flags = [
            flag("old", at: now - 91 * day), flag("recent", at: now - 89 * day),
            flag("refused", status: LocalQuestionFlag.refused, at: now - 200 * day), flag("sent", note: nil, status: LocalQuestionFlag.open, at: now - 91 * day),
        ]
        flags.dropExpired(now: now)
        #expect(flags.map(\.clientID) == ["recent", "refused", "sent"], "only unsent: what was refused waits for Discard")
    }
}

@Suite("What /me says about flags")
struct QuestionFlagMergeTests {
    private func listed(_ id: String, question: String = "two-sum", status: String = "open", updated: String = "2027-01-15 08:00:00") -> CommunityClient.FlagState {
        CommunityClient.FlagState(clientID: id, questionID: question, status: status, updatedAt: updated)
    }

    @Test("Flags missing means the server didn't say, not that there are none")
    func nilSkipsTheMerge() {
        let before = [flag("sent", note: nil, status: LocalQuestionFlag.open, at: now - 40 * day)]
        var flags = before
        flags.merge(nil, now: now)
        #expect(flags == before)
    }

    @Test func listedAndKnownTheServerWins() throws {
        var flags = [flag("x", note: nil, status: LocalQuestionFlag.open, at: now - 3 * day)]
        flags.merge([listed("x", status: "fixed", updated: "2027-01-15 08:00:00")], now: now)
        #expect(flags.count == 1)
        #expect(flags[0].status == "fixed")
        let changed = try #require(ISO8601DateFormatter().date(from: "2027-01-15T08:00:00Z"))
        #expect(flags[0].updatedAt == changed, "UTC, as the contract says")
    }

    @Test("A second Mac learns of a flag this way, with no note")
    func listedAndUnknownIsAdded() {
        var flags: [LocalQuestionFlag] = []
        flags.merge([listed("from-the-other-mac", question: "lru-cache", status: "declined")], now: now)
        #expect(flags.count == 1)
        #expect(flags[0].clientID == "from-the-other-mac" && flags[0].questionID == "lru-cache")
        #expect(flags[0].status == "declined" && flags[0].note == nil)
    }

    @Test func sentNotListedAndOverADayOldIsRemoved() {
        var flags = [flag("x", note: nil, status: LocalQuestionFlag.open, at: now - 3 * day, updatedAt: now - day - 1)]
        flags.merge([], now: now)
        #expect(flags.isEmpty)
    }

    @Test("Under a day old it stays: the reply may have been built before the insert")
    func sentNotListedAndRecentStays() {
        var flags = [flag("x", note: nil, status: LocalQuestionFlag.open, at: now - 3 * day, updatedAt: now - day + 1)]
        flags.merge([], now: now)
        #expect(flags.count == 1)
    }

    @Test func unsentAndRefusedAreNeverTouched() {
        let before = [flag("u", at: now - 80 * day), flag("r", status: LocalQuestionFlag.refused, at: now - 80 * day)]
        var flags = before
        flags.merge([], now: now)
        #expect(flags == before, "not listed")
        flags.merge([listed("u", status: "fixed"), listed("r", status: "fixed")], now: now)
        #expect(flags == before, "listed too: a lost reply's flag sends again and adds nothing")
    }

    @Test("An unknown status counts as open")
    func anUnknownStatusCountsAsOpen() {
        var flags: [LocalQuestionFlag] = []
        flags.merge([listed("x", status: "waiting-for-someone")], now: now)
        #expect(flags[0].status == "waiting-for-someone", "kept as it came")
        #expect(flags.state(of: "two-sum", account: nil, now: now) == .open)
    }

    @Test func anUpdateTimeThatCantBeReadStillTakesTheStatus() {
        var flags = [flag("x", note: nil, status: LocalQuestionFlag.open, updatedAt: now)]
        flags.merge([listed("x", status: "fixed", updated: "soon")], now: now)
        #expect(flags[0].status == "fixed" && flags[0].updatedAt == now)
    }

    @Test("Account state: flags are optional, and a bad one can't cost whether the account may post")
    func accountState() throws {
        func state(_ flags: String) throws -> CommunityClient.AccountState {
            try JSONDecoder().decode(CommunityClient.AccountState.self, from: data(#"{"since":"2016-09-13","canPost":true,"reason":null\#(flags)}"#))
        }
        #expect(try state("").flags == nil)
        #expect(try state(#","flags":[]"#).flags == [])
        let one = try state(#","flags":[{"client_id":"a","question_id":"two-sum","status":"open","updated_at":"2027-01-15 08:00:00"}]"#)
        #expect(one.flags == [CommunityClient.FlagState(clientID: "a", questionID: "two-sum", status: "open", updatedAt: "2027-01-15 08:00:00")])
        let bad = try state(#","flags":[{"client_id":7}]"#)
        #expect(bad.flags == nil && bad.canPost)
    }
}

@Suite("flags.json")
struct QuestionFlagStoreTests {
    private func folder() throws -> URL {
        let url = FileManager.default.temporaryDirectory.appending(path: "opengrind-flags-\(UUID().uuidString)", directoryHint: .isDirectory)
        try FileManager.default.createDirectory(at: url, withIntermediateDirectories: true)
        return url
    }

    @Test func aMissingFileLoadsEmpty() throws {
        #expect(QuestionFlagStore(file: try folder().appending(path: "flags.json")).load().isEmpty)
    }

    @Test func whatIsSavedComesBack() throws {
        let store = QuestionFlagStore(file: try folder().appending(path: "deep/er/flags.json"))
        let flags = [flag("a"), flag("b", note: nil, status: "fixed", at: now - day, updatedAt: now)]
        try store.save(flags)
        #expect(store.load() == flags)
    }

    @Test func oneBadRecordLoadsTheRest() throws {
        let file = try folder().appending(path: "flags.json")
        let good = #"{"clientID":"good","questionID":"two-sum","kind":"statement","status":"unsent","at":"2027-01-15T08:00:00Z","updatedAt":"2027-01-15T08:00:00Z"}"#
        let bad = #"{"clientID":42,"status":{"oh":"no"}}"#
        let future = #"{"clientID":"future","questionID":"two-sum","kind":"hologram","status":"haunted","at":"2027-01-15T08:00:00Z","updatedAt":"2027-01-15T08:00:00Z","extra":1}"#
        try data("[\(bad),\(good),\"text\",\(future)]").write(to: file)
        let loaded = QuestionFlagStore(file: file).load()
        #expect(loaded.map(\.clientID) == ["good", "future"], "a kind or a status this version doesn't know is still a record")
        #expect(loaded[1].status == "haunted")
    }

    @Test func aFileThatIsntAListLoadsEmpty() throws {
        let file = try folder().appending(path: "flags.json")
        try data("not json").write(to: file)
        #expect(QuestionFlagStore(file: file).load().isEmpty)
    }

    @Test("progress.json is its own file, and flags never touch it")
    func progressIsUnchanged() throws {
        let root = try folder()
        let paths = OpenGrindPaths(root: root)
        #expect(paths.flagsFile.lastPathComponent == "flags.json")
        #expect(paths.flagsFile.deletingLastPathComponent() == paths.progressFile.deletingLastPathComponent())
        var progress = LocalProgress()
        progress.pinnedCompanies = ["amazon"]
        try LocalProgressStore(file: paths.progressFile).save(progress)
        let before = try Data(contentsOf: paths.progressFile)

        let store = QuestionFlagStore(file: paths.flagsFile)
        try store.save([flag("a")])
        try data("[{broken").write(to: paths.flagsFile)
        _ = store.load()
        try store.save([flag("b")])

        #expect(try Data(contentsOf: paths.progressFile) == before)
        #expect(LocalProgressStore(file: paths.progressFile).load() == progress)
    }
}

@Suite("What a page says about a flag")
struct QuestionFlagStateTests {
    private let settled = CommunityClient.Account(session: "s", login: "l", since: "2016-09-13", canPost: true)
    private let young = CommunityClient.Account(session: "s", login: "l", since: "2027-01-10", canPost: false, waitReason: "Too new.")
    private let banned = CommunityClient.Account(session: "s", login: "l", since: "2016-09-13", canPost: false, waitReason: "This account can't post.")
    private let then = ISO8601DateFormatter().date(from: "2027-01-15T08:00:00Z")!

    private func state(_ flags: [LocalQuestionFlag], _ account: CommunityClient.Account?) -> QuestionFlagState {
        flags.state(of: "two-sum", account: account, now: then)
    }

    @Test func noFlagNoLine() {
        #expect(state([], settled) == .none)
        #expect(state([flag(question: "lru-cache")], settled) == .none, "another question's")
        #expect(QuestionFlagState.none.buttonTitle == "Flag" && QuestionFlagState.none.line == nil)
    }

    @Test func unsentSaysWhyByAccount() throws {
        let flags = [flag(at: then)]
        #expect(state(flags, nil) == .unsent(.signedOut))
        #expect(state(flags, settled) == .unsent(.unreachable))
        let until = try #require(ISO8601DateFormatter().date(from: "2027-02-09T00:00:00Z"))
        #expect(state(flags, young) == .unsent(.accountTooNew(until: until)))
        #expect(state(flags, banned) == .unsent(.cantPost("This account can't post.")), "no date to wait for, so none is promised")
    }

    @Test("The words the table gives, without hovering")
    func theLines() throws {
        #expect(QuestionFlagState.unsent(.signedOut).line == "Saved on this Mac. Sign in to send it.")
        #expect(QuestionFlagState.unsent(.unreachable).line == "Saved on this Mac. It sends when OpenGrind can be reached.")
        let line = try #require(QuestionFlagState.unsent(.accountTooNew(until: then)).line)
        #expect(line.hasPrefix("Saved on this Mac. It can send from ") && line.contains("2027"))
        #expect(QuestionFlagState.refused("Not that one.", clientID: "x").line == "Not that one.")
        #expect(QuestionFlagState.open.line == nil)
        #expect(QuestionFlagState.fixed.line == "This question was corrected after you flagged it. If what you saw is still there, flag it again.")
        #expect(QuestionFlagState.declined.line == "You flagged this. Nothing was changed.")
        for state in [QuestionFlagState.unsent(.signedOut), .refused("No.", clientID: "x")] {
            #expect(state.buttonTitle == "Not sent" && state.isNotSent)
        }
        #expect(QuestionFlagState.open.buttonTitle == "Flagged" && !QuestionFlagState.open.isNotSent)
        for state in [QuestionFlagState.fixed, .declined, .none] { #expect(state.buttonTitle == "Flag", "Flag comes back once a flag closes") }
    }

    @Test func refusedShowsTheServersSentence() {
        let flags = [flag("x", status: LocalQuestionFlag.refused, at: then)].map { (flag: LocalQuestionFlag) -> LocalQuestionFlag in
            var flag = flag
            flag.reason = "Not that one."
            return flag
        }
        #expect(state(flags, settled) == .refused("Not that one.", clientID: "x"))
    }

    @Test func closedFlagsSpeakForFourteenDaysThenStop() {
        func closed(_ status: String, _ age: TimeInterval) -> [LocalQuestionFlag] {
            [flag(note: nil, status: status, at: then - 60 * day, updatedAt: then - age)]
        }
        #expect(state(closed("fixed", 13 * day), settled) == .fixed)
        #expect(state(closed("declined", 13 * day), settled) == .declined)
        #expect(state(closed("fixed", 15 * day), settled) == .none)
        #expect(state(closed("declined", 15 * day), settled) == .none)
    }

    @Test("A new flag after a closed one is what the page shows")
    func aNewFlagWinsOverAClosedOne() {
        let old = flag(note: nil, status: "fixed", at: then - 5 * day, updatedAt: then - day)
        #expect(state([old, flag(at: then)], settled) == .unsent(.unreachable))
        #expect(state([old, flag(note: nil, status: "open", at: then)], settled) == .open)
    }

    @Test("A hidden room looks only at flags from since it opened")
    func earlierFlagsDontCountInAHiddenRoom() {
        let opened = then - 60
        let flags = [flag(note: nil, status: "open", at: then - day)]
        #expect(flags.state(of: "two-sum", account: settled, now: then) == .open)
        #expect(flags.state(of: "two-sum", account: settled, now: then, since: opened) == .none)
        #expect(flags.waiting(on: "two-sum", since: opened) == nil)
        let inThisRoom = flags + [flag(at: then)]
        #expect(inThisRoom.state(of: "two-sum", account: settled, now: then, since: opened) == .unsent(.unreachable))
    }

    @Test func aFlagNotSentYetIsWhatTheSheetReopens() {
        let waiting = flag("w", at: then)
        #expect([flag(note: nil, status: "open", at: then - day), waiting].waiting(on: "two-sum") == waiting)
        #expect([flag(note: nil, status: "open")].waiting(on: "two-sum") == nil)
    }
}

@Suite("The sheet's rules and words")
struct QuestionFlagWordsTests {
    @Test("A note is required, unless the kind is test and a failed test is known")
    func canSend() {
        for kind in QuestionFlagKind.allCases {
            #expect(!QuestionFlagWords.canSend(kind: kind, note: "", failedTest: nil), "\(kind)")
            #expect(!QuestionFlagWords.canSend(kind: kind, note: " \n\t ", failedTest: nil), "\(kind), only spaces")
            #expect(QuestionFlagWords.canSend(kind: kind, note: "Off by one.", failedTest: nil), "\(kind)")
        }
        #expect(QuestionFlagWords.canSend(kind: .test, note: "", failedTest: "two-zeros"))
        #expect(!QuestionFlagWords.canSend(kind: .statement, note: "", failedTest: "two-zeros"))
        #expect(!QuestionFlagWords.canSend(kind: .solution, note: "", failedTest: "two-zeros"))
    }

    @Test("The limit is 1,000 UTF-16 units after trimming, the unit the server counts")
    func theLimit() {
        #expect(QuestionFlagWords.canSend(kind: .other, note: String(repeating: "a", count: 1000), failedTest: nil))
        #expect(!QuestionFlagWords.canSend(kind: .other, note: String(repeating: "a", count: 1001), failedTest: nil))
        #expect(QuestionFlagWords.canSend(kind: .other, note: "  " + String(repeating: "a", count: 1000) + "\n", failedTest: nil))
        #expect(QuestionFlagWords.canSend(kind: .other, note: String(repeating: "😀", count: 500), failedTest: nil), "two units each")
        #expect(!QuestionFlagWords.canSend(kind: .other, note: String(repeating: "😀", count: 501), failedTest: nil))
    }

    @Test func theCounterAppearsFromEightHundred() {
        #expect(QuestionFlagWords.counter(note: String(repeating: "a", count: 799)) == nil)
        let counter = QuestionFlagWords.counter(note: String(repeating: "a", count: 800))
        #expect(counter?.hasPrefix("800 / ") == true)
        #expect(QuestionFlagWords.isOverLimit(note: String(repeating: "a", count: 1001)))
        #expect(!QuestionFlagWords.isOverLimit(note: String(repeating: "a", count: 1000)))
    }

    @Test func theNoteLabel() {
        #expect(QuestionFlagWords.noteLabel(kind: .statement, failedTest: nil) == "What's wrong? One line is enough.")
        #expect(QuestionFlagWords.noteLabel(kind: .statement, failedTest: "t1") == "What's wrong? One line is enough.")
        #expect(QuestionFlagWords.noteLabel(kind: .test, failedTest: nil) == "What's wrong? One line is enough.")
        #expect(QuestionFlagWords.noteLabel(kind: .test, failedTest: "t1") == "Optional. We know which test failed.")
    }

    @Test func theSmallPrint() throws {
        let base = "This sends the question, your choice and what you write. An AI model reads your note first. Your code isn't sent. Please leave out personal details."
        let settled = CommunityClient.Account(session: "s", login: "l", since: "2016-09-13", canPost: true)
        #expect(QuestionFlagWords.smallPrint(kind: .statement, failedTest: nil, account: settled) == base)
        #expect(QuestionFlagWords.smallPrint(kind: .statement, failedTest: "t1", account: settled) == base, "no test goes with another kind")
        #expect(QuestionFlagWords.smallPrint(kind: .test, failedTest: nil, account: settled) == base)
        #expect(QuestionFlagWords.smallPrint(kind: .test, failedTest: "t1", account: settled).contains("and the test that failed"))
        #expect(QuestionFlagWords.smallPrint(kind: .statement, failedTest: nil, account: nil)
            == base + " Sending needs a sign-in with Google or GitHub. Reading and practicing never do.")
        let then = try #require(ISO8601DateFormatter().date(from: "2027-01-15T08:00:00Z"))
        let young = CommunityClient.Account(session: "s", login: "l", since: "2027-01-10", canPost: false)
        let text = QuestionFlagWords.smallPrint(kind: .statement, failedTest: nil, account: young, now: then)
        #expect(text.hasPrefix(base + " Your account is new, so this waits until "))
        #expect(text.contains("2027"))
    }

    @Test func aNewAccountCanSendThirtyDaysAfterItWasMade() throws {
        func account(_ since: String) -> CommunityClient.Account { .init(session: "s", login: "l", since: since, canPost: false) }
        let expected = try #require(ISO8601DateFormatter().date(from: "2027-02-09T00:00:00Z"))
        #expect(account("2027-01-10").flagsCanSendFrom == expected)
        #expect(account("2027-01-10T00:00:00Z").flagsCanSendFrom == expected)
        #expect(account("whenever").flagsCanSendFrom == nil)
    }

    @Test("Saving: one record, no test on another kind, empty note is none, and changing keeps the id")
    func saving() {
        var flags: [LocalQuestionFlag] = []
        let id = flags.save(question: "two-sum", kind: .statement, note: "  It says one-based. \n", failedTest: "t1", now: now)
        #expect(id == id.lowercased() && UUID(uuidString: id) != nil)
        #expect(flags[0].note == "It says one-based." && flags[0].testID == nil && flags[0].isUnsent)
        flags.apply(.refused("No."), to: flags[0])
        let same = flags.save(question: "two-sum", kind: .test, note: "   ", failedTest: "t1", replacing: id, now: now + 5)
        #expect(same == id && flags.count == 1)
        #expect(flags[0].kind == "test" && flags[0].testID == "t1" && flags[0].note == nil)
        #expect(flags[0].isUnsent && flags[0].reason == nil, "a change sends it again")
        #expect(flags[0].at == now, "when it was first written")
    }

    @Test func reasonsAreTheFourTheContractNames() {
        #expect(QuestionFlagKind.allCases.map(\.rawValue) == ["statement", "test", "solution", "other"])
        #expect(QuestionFlagKind.allCases.map(\.title) == ["The statement is wrong or unclear", "A test looks wrong", "The solution is wrong", "Something else"])
        #expect(QuestionFlagKind.offered(hasTests: true, hasSolution: true) == QuestionFlagKind.allCases)
        #expect(QuestionFlagKind.offered(hasTests: false, hasSolution: true) == [.statement, .solution, .other])
        #expect(QuestionFlagKind.offered(hasTests: false, hasSolution: false) == [.statement, .other])
    }

    @Test func theFirstFailedTestIsWhatAFlagNames() {
        func result(_ cases: [(String, Bool)]) -> RunResult {
            RunResult(status: .failed, language: .python, cases: cases.map {
                CaseResult(testID: $0.0, passed: $0.1, visible: true, args: [], expected: .null, actual: nil)
            }, wallTimeMs: 1)
        }
        #expect(result([("a", true), ("b", false), ("c", false)]).firstFailedTest == "b")
        #expect(result([("a", true)]).firstFailedTest == nil)
        #expect(result([]).firstFailedTest == nil, "a compile error has no cases")
    }
}

/// A stub server behind `URLProtocol`, reached only through its own session. Each has a unique
/// host, so tests running in parallel never see each other's traffic.
private final class StubAPI: Sendable {
    struct Reply: Sendable {
        var status: Int
        var body: String
        var headers: [String: String] = [:]
        var failure: URLError.Code?
    }

    struct Seen: Sendable {
        var method: String
        var url: URL
        var headers: [String: String]
        var body: Data
        var json: [String: Any]? { (try? JSONSerialization.jsonObject(with: body)) as? [String: Any] }
    }

    let host = "flags-\(UUID().uuidString.lowercased()).test"
    let replies: [Reply]
    private let seen = Mutex<[Seen]>([])
    private static let servers = Mutex<[String: StubAPI]>([:])

    init(_ replies: [Reply]) {
        self.replies = replies
        Self.servers.withLock { $0[host] = self }
    }

    static func server(for host: String?) -> StubAPI? { host.flatMap { host in servers.withLock { $0[host] } } }

    var requests: [Seen] { seen.withLock { $0 } }

    func handle(_ request: Seen) -> Reply {
        let index = seen.withLock { list in
            list.append(request)
            return list.count - 1
        }
        return replies[min(index, replies.count - 1)]
    }

    var client: CommunityClient {
        let configuration = URLSessionConfiguration.ephemeral
        configuration.protocolClasses = [StubProtocol.self]
        return CommunityClient(apiBase: URL(string: "https://\(host)")!, githubClientID: "", session: URLSession(configuration: configuration))
    }
}

private final class StubProtocol: URLProtocol, @unchecked Sendable {
    override class func canInit(with request: URLRequest) -> Bool { true }
    override class func canonicalRequest(for request: URLRequest) -> URLRequest { request }
    override func stopLoading() {}

    override func startLoading() {
        guard let url = request.url, let server = StubAPI.server(for: url.host()) else {
            client?.urlProtocol(self, didFailWithError: URLError(.cannotFindHost))
            return
        }
        let reply = server.handle(.init(
            method: request.httpMethod ?? "", url: url, headers: request.allHTTPHeaderFields ?? [:], body: Self.body(of: request)))
        if let failure = reply.failure {
            client?.urlProtocol(self, didFailWithError: URLError(failure))
            return
        }
        let response = HTTPURLResponse(url: url, statusCode: reply.status, httpVersion: "HTTP/2", headerFields: reply.headers)!
        client?.urlProtocol(self, didReceive: response, cacheStoragePolicy: .notAllowed)
        client?.urlProtocol(self, didLoad: Data(reply.body.utf8))
        client?.urlProtocolDidFinishLoading(self)
    }

    /// URLSession hands a protocol the body as a stream, not as `httpBody`.
    private static func body(of request: URLRequest) -> Data {
        if let body = request.httpBody { return body }
        guard let stream = request.httpBodyStream else { return Data() }
        stream.open()
        defer { stream.close() }
        var data = Data()
        var buffer = [UInt8](repeating: 0, count: 4096)
        while stream.hasBytesAvailable {
            let count = stream.read(&buffer, maxLength: buffer.count)
            if count <= 0 { break }
            data.append(buffer, count: count)
        }
        return data
    }
}

@Suite("Flags over the wire, against a stub")
struct QuestionFlagWireTests {
    private let session = "a-session"

    @Test("The path, the headers and the body")
    func whatGoesOut() async throws {
        let stub = StubAPI([.init(status: 200, body: #"{"ok":true}"#)])
        let id = UUID().uuidString.lowercased()
        var record = LocalQuestionFlag(clientID: id, questionID: "two-sum", kind: "test", testID: "two-zeros", note: "Café 😀 is off by one.")
        #expect(await QuestionFlagOutbox.send(record, with: stub.client, session: session) == .sent)
        let seen = try #require(stub.requests.first)
        #expect(seen.method == "POST")
        #expect(seen.url.path() == "/v1/question-flags")
        #expect(seen.headers["Authorization"] == "Bearer a-session")
        #expect(seen.headers["Content-Type"] == "application/json")
        #expect(seen.headers["OpenGrind-Client"]?.hasPrefix("mac/") == true)
        let json = try #require(seen.json)
        #expect(json["client_id"] as? String == id)
        #expect(json["question_id"] as? String == "two-sum")
        #expect(json["kind"] as? String == "test")
        #expect(json["test_id"] as? String == "two-zeros")
        #expect(json["note"] as? String == "Café 😀 is off by one.")
        #expect(json.count == 5)

        record.kind = "statement"
        record.note = nil
        let second = StubAPI([.init(status: 200, body: #"{"ok":true}"#)])
        _ = await QuestionFlagOutbox.send(record, with: second.client, session: session)
        let quiet = try #require(second.requests.first?.json)
        #expect(quiet["test_id"] == nil, "a test goes only with kind test")
        #expect(quiet["note"] == nil, "no note is no key")
    }

    @Test("Retry-After reaches the outcome")
    func retryAfter() async {
        let stub = StubAPI([.init(status: 429, body: #"{"error":{"code":"rate_limited","message":"Slow down."}}"#, headers: ["Retry-After": "3600"])])
        #expect(await QuestionFlagOutbox.send(flag(), with: stub.client, session: session) == .wait(3600))
    }

    @Test("Both error shapes reach a person's sentence")
    func bothErrorShapes() async {
        let new = StubAPI([.init(status: 403, body: #"{"error":{"code":"forbidden","message":"This account can't post."}}"#)])
        #expect(await QuestionFlagOutbox.send(flag(), with: new.client, session: session) == .refused("This account can't post."))
        let old = StubAPI([.init(status: 403, body: #"{"error":"This account can't post."}"#)])
        #expect(await QuestionFlagOutbox.send(flag(), with: old.client, session: session) == .refused("This account can't post."))

        // `call`, which every other route goes through, reads both too.
        await #expect(throws: CommunityClient.CommunityError.server(status: 400, message: "No such post.")) {
            try await StubAPI([.init(status: 400, body: #"{"error":"No such post."}"#)]).client.me(session)
        }
        await #expect(throws: CommunityClient.CommunityError.server(status: 400, message: "No such post.")) {
            try await StubAPI([.init(status: 400, body: #"{"error":{"code":"bad_request","message":"No such post."}}"#)]).client.me(session)
        }
        await #expect(throws: CommunityClient.CommunityError.server(status: 502, message: "OpenGrind answered 502.")) {
            try await StubAPI([.init(status: 502, body: "<html>")]).client.me(session)
        }
    }

    @Test("A network error or a timeout keeps the flag")
    func noAnswer() async {
        for failure in [URLError.Code.notConnectedToInternet, .timedOut, .networkConnectionLost] {
            let stub = StubAPI([.init(status: 0, body: "", failure: failure)])
            #expect(await QuestionFlagOutbox.send(flag(), with: stub.client, session: session) == .tryLater, "\(failure)")
        }
    }

    @Test("Every call says which client it is, reads included")
    func everyCallSaysWhichClient() async throws {
        let stub = StubAPI([.init(status: 200, body: #"{"since":"2016-09-13","canPost":true,"reason":null,"posts":[],"flags":[]}"#)])
        let state = try await stub.client.me(session)
        #expect(state.flags == [])
        #expect(stub.requests.first?.headers["OpenGrind-Client"] == CommunityClient.clientVersion)
        #expect(stub.requests.first?.url.path() == "/v1/me")
    }

    @Test("A whole flush against the stub: one stored, one refused, one lost, then a 401 stops it")
    func aWholeFlush() async {
        let stub = StubAPI([
            .init(status: 200, body: #"{"ok":true}"#),
            .init(status: 400, body: #"{"error":{"code":"bad_request","message":"Not that one."}}"#),
            .init(status: 503, body: "<html>"),
            .init(status: 401, body: #"{"error":{"code":"unauthorized","message":"Sign in again."}}"#),
        ])
        var flags = (0..<5).map { flag("f\($0)", at: now + Double($0)) }
        let client = stub.client
        let stopped = await QuestionFlagOutbox.flush(
            canPost: true, pending: { flags },
            send: { await QuestionFlagOutbox.send($0, with: client, session: session) },
            record: { flags.apply($1, to: $0) })
        #expect(stopped == .signIn)
        #expect(stub.requests.count == 4, "the 401 ends it before the fifth")
        #expect(flags.map(\.status) == ["open", "refused", "unsent", "unsent", "unsent"])
        #expect(flags.map(\.note) == [nil, "It says one-based.", "It says one-based.", "It says one-based.", "It says one-based."])
        #expect(flags[1].reason == "Not that one.")
    }
}
