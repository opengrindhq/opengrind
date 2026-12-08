import Foundation
import Testing
@testable import OpenGrindCore

/// Quiet checks: the engine runs settled code on every test and tells only the
/// thinker and the report.
func quietEvents(_ h: Harness) -> [QuietCheck] {
    h.sink.events.compactMap { e -> QuietCheck? in
        if case .quietCheck(let check) = e.kind { check } else { nil }
    }
}

enum QuietFixtures {
    static let draft = "def has_pair_with_gap(nums, k):\n    return False"
    static let other = "def has_pair_with_gap(nums, k):\n    return True"
    static let starter = "def has_pair_with_gap(nums, k):\n    pass"
    /// A failing run whose hidden failure has an input no other fixture uses.
    static let hiddenFailure = RunResult(status: .failed, language: .python, cases: [
        CaseResult(testID: "ex1", passed: true, visible: true, args: [[1, 5, 3], 2], expected: true, actual: true),
        CaseResult(testID: "zero-k", passed: false, visible: false, args: [[7, 7, 7], 0], expected: true, actual: false),
    ], wallTimeMs: 40)
}

@Suite(.serialized) struct QuietCheckEngineTests {
    @Test func settledCodeIsRunOnceQuietly() async throws {
        let h = try Harness(mode: .text, quietChecks: true)
        try await h.startThroughIntro()
        await h.engine.codeChanged(QuietFixtures.draft)
        try await h.advance(by: 2)
        await h.engine.codeChanged(Fixtures.solution)
        let revision = await h.engine.workRevision
        try await h.advance(by: 5.5)
        #expect(h.runner.runCodes.isEmpty, "6 s haven't passed since the last edit")
        try await h.advance(by: 1)
        try await eventually("a quiet check") { quietEvents(h).count == 1 }
        #expect(h.runner.runCodes == [Fixtures.solution])
        #expect(h.runner.runTestCounts == [Fixtures.dossier.tests.count], "every test, the hidden one too")
        let check = try #require(quietEvents(h).first)
        #expect(check.brief.failingIDs == ["zero-k"] && check.brief.passingIDs == ["ex1"])
        #expect(check.final == nil && check.language == .python)
        try await h.advance(by: 20)
        #expect(h.runner.runCodes.count == 1, "the same code is checked once")
        #expect(await h.engine.testRuns.isEmpty)
        #expect(await h.engine.latestRun == nil)
        #expect(await h.snapshot().latestRun == nil)
        #expect(await h.engine.workRevision == revision, "a quiet result leaves the notes current")
        #expect(!(await h.snapshot().transcript.contains { $0.text.contains("ran the tests") }))
    }

    @Test func noCheckWhileTheyType() async throws {
        let h = try Harness(mode: .text, quietChecks: true)
        try await h.startThroughIntro()
        for i in 0..<10 {
            await h.engine.codeChanged(QuietFixtures.draft + "\n    # \(i)")
            try await h.advance(by: 2)
        }
        #expect(h.runner.runCodes.isEmpty)
        try await h.advance(by: 4.5)
        try await eventually("checked once they stop") { quietEvents(h).count == 1 }
        #expect(h.runner.runCodes == [QuietFixtures.draft + "\n    # 9"])
    }

    @Test func aCheckIsDroppedWhenTheCodeChanges() async throws {
        let h = try Harness(mode: .text, quietChecks: true)
        let gate = Gate()
        h.runner.hold(nextCalls: [gate])
        try await h.startThroughIntro()
        await h.engine.codeChanged(QuietFixtures.draft)
        try await h.advance(by: 6.25)
        try await eventually("the quiet run started") { h.runner.runCodes.count == 1 }
        await h.engine.codeChanged(QuietFixtures.other)
        try await eventually("the held run was cancelled") { h.runner.cancelledCalls == [true] }
        #expect(quietEvents(h).isEmpty)
        #expect(guardNotes(h).contains { $0.contains("cancelled a quiet check: the code changed") })
        try await h.advance(by: 6.25)
        try await eventually("the new code is checked") { quietEvents(h).count == 1 }
        #expect(h.runner.runCodes == [QuietFixtures.draft, QuietFixtures.other])
        gate.open()
    }

    @Test func theirRunCancelsAQuietRunAndIsNotHeldByIt() async throws {
        let h = try Harness(mode: .text, quietChecks: true)
        let gate = Gate()
        h.runner.hold(nextCalls: [gate])
        try await h.startThroughIntro()
        await h.engine.codeChanged(QuietFixtures.draft)
        try await h.advance(by: 6.25)
        try await eventually("the quiet run started") { h.runner.runCodes.count == 1 }
        let result = await h.engine.runTests()
        #expect(result == Fixtures.passingRun, "their run returned while the quiet run's gate was still shut")
        try await eventually("the quiet run was cancelled") { h.runner.cancelledCalls.contains(true) }
        #expect(quietEvents(h).isEmpty)
        #expect(await h.engine.testRuns.count == 1)
        gate.open()
    }

    @Test func noQuietRunWhileTheirRunIsInFlight() async throws {
        let h = try Harness(mode: .text, quietChecks: true)
        let gate = Gate()
        h.runner.hold(nextCalls: [gate])
        try await h.startThroughIntro()
        await h.engine.codeChanged(QuietFixtures.draft)
        let engine = h.engine
        let own = Task { await engine.runTests() }
        try await eventually("their run started") { h.runner.runCodes.count == 1 }
        await h.engine.codeChanged(QuietFixtures.other)
        try await h.advance(by: 8)
        #expect(h.runner.runCodes.count == 1, "nothing starts beside their run")
        gate.open()
        _ = await own.value
        try await h.advance(by: 0.5)
        try await eventually("checked once their run returned") { quietEvents(h).count == 1 }
        #expect(h.runner.runCodes == [QuietFixtures.draft, QuietFixtures.other])
    }

    @Test func codeTheyAlreadyRanIsNotRunAgain() async throws {
        let h = try Harness(mode: .text, quietChecks: true)
        try await h.startThroughIntro()
        await h.engine.codeChanged(QuietFixtures.draft)
        await h.engine.runTests()
        try await h.advance(by: 8)
        #expect(h.runner.runCodes == [QuietFixtures.draft])
        await h.engine.codeChanged(QuietFixtures.other)
        try await h.advance(by: 6.25)
        try await eventually("other code is checked") { quietEvents(h).count == 1 }
        #expect(h.runner.runCodes == [QuietFixtures.draft, QuietFixtures.other])
    }

    @Test func starterOrEmptyCodeIsNotChecked() async throws {
        let h = try Harness(mode: .text, starterCode: QuietFixtures.starter, quietChecks: true)
        try await h.startThroughIntro()
        for text in [QuietFixtures.starter, "", "def has_pair_with_gap(nums, k):\n    "] {
            await h.engine.codeChanged(text)
            try await h.advance(by: 7)
        }
        #expect(h.runner.runCodes.isEmpty)
        await h.engine.codeChanged(QuietFixtures.draft)
        try await h.advance(by: 6.25)
        try await eventually("their own line is checked") { quietEvents(h).count == 1 }
    }

    @Test(arguments: ["learn", "design", "classic build", "off"])
    func someSessionsHaveNoQuietChecks(kind: String) async throws {
        let h: Harness
        switch kind {
        case "learn": h = try Harness(mode: .text, purpose: .learn, quietChecks: true)
        case "design": h = try Harness(mode: .text, dossier: Fixtures.designDossier, quietChecks: true)
        case "classic build": h = try Harness(mode: .text, dossier: Fixtures.buildDossier(format: .classic), quietChecks: true)
        default: h = try Harness(mode: .text, quietChecks: false)
        }
        try await h.startThroughIntro()
        await h.engine.codeChanged(QuietFixtures.draft)
        try await h.advance(by: 8)
        #expect(h.runner.runCodes.isEmpty)
        #expect(await h.engine.reportInput().quietChecks == nil, "nil, not empty: nothing could be checked")
        await h.engine.end()
        #expect(await h.engine.finalQuietCheck(code: QuietFixtures.other) == nil)
        #expect(h.runner.runCodes.isEmpty)
    }

    @Test func anInterviewThatCheckedNothingSaysSoWithAnEmptyList() async throws {
        let h = try Harness(mode: .text, quietChecks: true)
        try await h.startThroughIntro()
        #expect(await h.engine.reportInput().quietChecks == [])
    }

    @Test func aRunnerFailureIsNotRecorded() async throws {
        let h = try Harness(mode: .text, quietChecks: true)
        h.runner.setResult(RunResult(status: .unavailable, language: .python, cases: [], message: "no python", wallTimeMs: 0))
        try await h.startThroughIntro()
        await h.engine.codeChanged(QuietFixtures.draft)
        try await h.advance(by: 6.25)
        try await eventually("the quiet run happened") { h.runner.runCodes.count == 1 }
        try await eventually("and was dropped") { guardNotes(h).contains { $0.contains("the runner failed (no python)") } }
        #expect(quietEvents(h).isEmpty)
        #expect(await h.snapshot().notices.isEmpty, "nothing reaches the room")
    }

    @Test func aQuietCheckLeavesTheTalkerAlone() async throws {
        let h = try Harness(mode: .text, quietChecks: true)
        h.runner.setResult(QuietFixtures.hiddenFailure)
        try await h.startThroughIntro()
        await h.engine.codeChanged(QuietFixtures.draft)
        try await h.typed("Let me write it out.", replies: "Okay.")
        let before = stateText(h.talkerRequests.last!)
        try await h.advance(by: 6.25)
        try await eventually("a quiet check") { quietEvents(h).count == 1 }
        try await h.typed("Still writing.", replies: "Sure.")
        let after = stateText(h.talkerRequests.last!)
        for text in [before, after] {
            #expect(text.contains("no test run yet"))
            #expect(!text.lowercased().contains("quiet"))
            #expect(!text.contains("7,7,7") && !text.contains("zero-k") && !text.contains("hidden"))
        }
    }

    /// A passing quiet check is not their run: follow-ups stay shut until their own run passes.
    @Test func aPassingQuietCheckOpensNoPhase() async throws {
        var settings = quietSettings()
        settings.thinkerSchedule.enabled = false
        let h = try Harness(mode: .text, settings: settings, quietChecks: true)
        try await h.startThroughIntro()
        try await h.reachCoding()
        await h.engine.codeChanged(Fixtures.solution)
        await h.engine.runTests()   // 1 of 2
        try await h.typed("I'm done.", replies: "[TO_TESTING] Walk me through the first example.")
        #expect(await h.phase() == .testing)
        await h.engine.codeChanged(Fixtures.solution + "\n# k == 0 handled")
        h.runner.setResult(Fixtures.allPassRun)
        try await h.advance(by: 6.25)
        try await eventually("a passing quiet check") { quietEvents(h).last?.brief.passedEveryTest == true }
        try await h.typed("Five minus three is two, so it's true.",
                          replies: "[TO_FOLLOWUPS] What if the list didn't fit in memory?", "What about k equal to zero?")
        #expect(await h.phase() == .testing)
        #expect(stateText(h.talkerRequests.last!).contains("their last run passed 1 of 2 tests"))
    }

    @Test func aQuietCheckKeepsNotesCurrent() async throws {
        var n = Fixtures.notebook(hint: EngineStaleAdviceTests.level2)
        n.playbook = [Notebook.PlaybookLine(condition: "they're stuck", say: "What have you tried so far?")]
        let h = try Harness(mode: .text, notebook: n, thinkerEnabled: true, quietChecks: true)
        try await h.startThroughIntro()
        await h.engine.codeChanged(QuietFixtures.draft)
        try await h.typed("I only have the nested loop.", replies: "Okay.")
        try await h.advance(by: 1.25)
        try await eventually("notes written after the edit") { await h.engine.notebookIsCurrent }
        try await h.advance(by: 5)
        try await eventually("a quiet check") { quietEvents(h).count == 1 }
        #expect(await h.engine.notebookIsCurrent)
        #expect(await h.engine.notebookCoversLatestRun)
        try await h.typed("Still stuck.", replies: "Where could you keep the values you've seen?")
        let state = stateText(h.talkerRequests.last!)
        #expect(state.contains("What have you tried so far?"), "ready lines stay")
        #expect(state.contains("give hint level 2"), "a due hint is still given")
    }

    /// A failing quiet check doesn't switch off the one cut-in coding allows: a misread problem
    /// at high confidence still stands, and still meets the coding gate.
    @Test func aFailingQuietCheckLeavesAMisunderstandingCutIn() async throws {
        let h = try Harness(mode: .text, thinkerEnabled: true, quietChecks: true)
        try await h.startThroughIntro()
        try await h.reachCoding()
        try await h.advance(by: 3)
        await h.engine.codeChanged(QuietFixtures.draft)
        try await h.advance(by: 6.25)
        try await eventually("a failing quiet check") { quietEvents(h).count == 1 }
        let received = await h.engine.notebooksReceived
        h.thinker.enqueue(.text(Fixtures.notebookJSON(EngineStaleAdviceTests.cutIn(0.9))))
        try await h.advance(by: 15)
        try await eventually("the notes from that run") { await h.engine.notebooksReceived > received }
        #expect(stateText(h.thinker.requests.last!).contains("Quiet check at"))
        // They are silent, so the engine cuts in at once rather than waiting for a breath.
        try await eventually("the cut-in is made") { cutInsLogged(h) == 1 }
        #expect(await h.engine.phase == .coding)
        #expect(!guardNotes(h).contains { $0.contains("cut-in") })
    }

    @Test func buildQuietCheckRunsTheOpenStagesAndOpensNone() async throws {
        var d = Fixtures.buildDossier()
        d.signature = .design(DesignSignature(className: "Shelf", constructor: [], methods: [
            .init(name: "fill", params: [], returns: .bool), .init(name: "empty", params: [], returns: .bool),
        ]))
        d.build?.methodStages = ["fill": "fill", "empty": "empty"]
        d.tests = [
            TestCase(id: "fill-1", args: [[1], 1], expected: true, visible: true, stage: "fill"),
            TestCase(id: "fill-2", args: [[2], 1], expected: true, stage: "fill"),
            TestCase(id: "empty-1", args: [[3], 1], expected: true, stage: "empty"),
        ]
        let h = try Harness(mode: .text, dossier: d, quietChecks: true)
        h.runner.setResult(Fixtures.allPassRun)
        try await h.startThroughIntro()
        await h.engine.codeChanged("class Shelf:\n    def fill(self):\n        return True")
        try await h.advance(by: 6.25)
        try await eventually("a quiet check") { quietEvents(h).count == 1 }
        #expect(h.runner.runTestCounts == [2], "only the open stage's tests")
        #expect(quietEvents(h)[0].stage == "fill")
        #expect(await h.engine.buildStage == "fill", "a quiet pass opens no stage")
        #expect(await h.engine.buildStagePassed == nil)
        #expect(await h.engine.pendingDirectives.isEmpty)
    }

    @Test func languageSwitchCancelsAndRechecksInTheNewLanguage() async throws {
        let h = try Harness(mode: .text, quietChecks: true)
        let gate = Gate()
        h.runner.hold(nextCalls: [gate])
        try await h.startThroughIntro()
        await h.engine.codeChanged(QuietFixtures.draft)
        try await h.advance(by: 6.25)
        try await eventually("the quiet run started") { h.runner.runCodes.count == 1 }
        let java = "class Solution {\n    boolean hasPairWithGap(int[] nums, int k) {\n        return false;\n    }\n}"
        await h.engine.languageChanged(to: .java, code: java, starterCode: "")
        try await eventually("the python run was cancelled") { h.runner.cancelledCalls == [true] }
        try await h.advance(by: 6.25)
        try await eventually("the java draft is checked") { quietEvents(h).count == 1 }
        #expect(h.runner.runLanguages == [.python, .java])
        #expect(quietEvents(h)[0].language == .java)
        gate.open()
    }

    // MARK: The final check

    @Test func finalCheckRunsTheEndCode() async throws {
        let h = try Harness(mode: .text, quietChecks: true)
        try await h.startThroughIntro()
        await h.engine.codeChanged(QuietFixtures.draft)
        try await h.advance(by: 2)
        await h.engine.end()
        let endedAt = try #require(await h.engine.endedAt)
        let checks = try #require(await h.engine.finalQuietCheck(code: QuietFixtures.other))
        #expect(h.runner.runCodes == [QuietFixtures.other])
        let last = try #require(checks.last)
        #expect(last.isFinal && last.fromTheirRun == nil && last.at == endedAt)
        #expect(quietEvents(h).last == last)
    }

    @Test func finalCheckReusesAnIdenticalCheck() async throws {
        let h = try Harness(mode: .text, quietChecks: true)
        try await h.startThroughIntro()
        await h.engine.codeChanged(QuietFixtures.draft)
        try await h.advance(by: 6.25)
        try await eventually("a quiet check") { quietEvents(h).count == 1 }
        await h.engine.end()
        let checks = try #require(await h.engine.finalQuietCheck(code: QuietFixtures.draft))
        #expect(h.runner.runCodes.count == 1, "nothing runs again")
        #expect(checks.count == 2 && checks[1].isFinal && checks[1].brief == checks[0].brief)
    }

    @Test func finalCheckReusesTheirOwnRun() async throws {
        let h = try Harness(mode: .text, quietChecks: true)
        try await h.startThroughIntro()
        await h.engine.codeChanged(QuietFixtures.draft)
        await h.engine.runTests()
        await h.engine.end()
        let checks = try #require(await h.engine.finalQuietCheck(code: nil))
        #expect(h.runner.runCodes.count == 1, "their run already ran it")
        #expect(checks.count == 1 && checks[0].isFinal && checks[0].fromTheirRun == true)
        #expect(checks[0].brief.failingIDs == ["zero-k"])
    }

    /// A later run the runner failed leaves `testRuns.last` describing other code than the run
    /// that last ran the end code; the final check carries the run that did.
    @Test func finalCheckReusesTheRunThatRanTheEndCode() async throws {
        let h = try Harness(mode: .text, quietChecks: true)
        h.runner.setResult(Fixtures.allPassRun)
        try await h.startThroughIntro()
        await h.engine.codeChanged(QuietFixtures.draft)
        await h.engine.runTests()
        h.runner.setResult(RunResult(status: .unavailable, language: .python, cases: [], message: "no runner", wallTimeMs: 0))
        await h.engine.runTests()
        #expect(await h.engine.testRuns.last?.result.status == .unavailable)
        await h.engine.end()
        let checks = try #require(await h.engine.finalQuietCheck(code: nil))
        #expect(h.runner.runCodes.count == 2, "nothing runs again")
        #expect(checks.count == 1 && checks[0].fromTheirRun == true)
        #expect(checks[0].brief.status == Fixtures.allPassRun.status && checks[0].brief.passedEveryTest)
    }

    @Test func finalCheckGivesUpAfterItsLimit() async throws {
        var settings = EngineSettings()
        settings.thinkerSchedule.enabled = false
        settings.quietChecks.finalTimeout = 0.2
        let h = try Harness(mode: .text, settings: settings, quietChecks: true)
        h.runner.hold(nextCalls: [Gate()])
        try await h.startThroughIntro()
        await h.engine.codeChanged(QuietFixtures.draft)
        await h.engine.end()
        let started = ContinuousClock.now
        let checks = try #require(await h.engine.finalQuietCheck(code: nil))
        #expect(ContinuousClock.now - started < .seconds(60), "its 0.2 s limit, not the held run")
        #expect(checks.isEmpty)
        #expect(guardNotes(h).contains { $0.contains("gave up the final quiet check") })
        try await eventually("the run was cancelled") { h.runner.cancelledCalls == [true] }
    }

    /// The engine ended the interview itself on code it heard last; the screen had more.
    @Test func finalCheckAfterTheEngineEndedUsesTheScreenCode() async throws {
        let h = try Harness(mode: .text, starterCode: QuietFixtures.starter, quietChecks: true)
        try await h.startThroughIntro()
        await h.engine.codeChanged(QuietFixtures.starter)
        await h.engine.end(reason: .timeUp)
        let checks = try #require(await h.engine.finalQuietCheck(code: QuietFixtures.draft))
        #expect(h.runner.runCodes == [QuietFixtures.draft])
        #expect(checks.last?.isFinal == true)
    }
}

@Suite(.serialized) struct QuietCheckThinkerTests {
    static func reasons(_ r: ChatRequest) -> String {
        stateText(r).split(separator: "\n").first { $0.hasPrefix("Why you're running:") }.map(String.init) ?? ""
    }

    @Test func theThinkerStateCarriesTheQuietCheckMarkedUnseen() async throws {
        let h = try Harness(mode: .text, thinkerEnabled: true, quietChecks: true)
        h.runner.setResult(QuietFixtures.hiddenFailure)
        try await h.startThroughIntro()
        await h.engine.codeChanged(QuietFixtures.draft)
        try await h.advance(by: 6.25)
        try await eventually("a quiet check") { quietEvents(h).count == 1 }
        let before = h.thinker.requestCount
        try await h.advance(by: 14.5)
        try await eventually("the code's thinker run") { h.thinker.requestCount > before }
        let request = try #require(h.thinker.requests.last)
        let state = stateText(request)
        #expect(state.contains("Quiet check at 0:"))
        #expect(state.contains("on the current code"))
        #expect(state.contains("the candidate has not seen this and it is not a run they made"))
        #expect(state.contains("1 of 2 passed"))
        #expect(state.contains("Failing: zero-k (hidden)."))
        #expect(state.contains("Smallest failing input: (nums = [7, 7, 7], k = 0) expected true, got false."))
        #expect(state.contains("Tell them nothing of it"))
        // It describes the code now: never in the cached log.
        let log = request.messages.dropLast().map(\.text).joined(separator: "\n")
        #expect(!log.contains("Quiet check") && !log.contains("7,7,7"))
    }

    @Test func itSaysWhenTheCheckIsOfOlderCode() async throws {
        let h = try Harness(mode: .text, thinkerEnabled: true, quietChecks: true)
        let gate = Gate()
        try await h.startThroughIntro()
        await h.engine.codeChanged(QuietFixtures.draft)
        try await h.advance(by: 6.25)
        try await eventually("a quiet check") { quietEvents(h).count == 1 }
        h.runner.hold(nextCalls: [gate])
        await h.engine.codeChanged(QuietFixtures.other)
        let before = h.thinker.requestCount
        try await h.advance(by: 20.5)
        try await eventually("the code's thinker run") { h.thinker.requestCount > before }
        let state = stateText(h.thinker.requests.last!)
        #expect(state.contains("Quiet check at") && state.contains("on code they have changed since"))
        gate.open()
    }

    @Test func anOwnRunNewerThanTheCheckReplacesIt() async throws {
        let h = try Harness(mode: .text, thinkerEnabled: true, quietChecks: true)
        try await h.startThroughIntro()
        await h.engine.codeChanged(QuietFixtures.draft)
        try await h.advance(by: 6.25)
        try await eventually("a quiet check") { quietEvents(h).count == 1 }
        let before = h.thinker.requestCount
        await h.engine.runTests()
        try await eventually("the run's thinker run") { h.thinker.requestCount > before }
        let state = stateText(h.thinker.requests.last!)
        #expect(Self.reasons(h.thinker.requests.last!).contains("testRun"))
        #expect(!state.contains("Quiet check"))
    }

    @Test func aCheckInTheOldLanguageIsLeftOut() async throws {
        let h = try Harness(mode: .text, thinkerEnabled: true, quietChecks: true)
        let gate = Gate()
        try await h.startThroughIntro()
        await h.engine.codeChanged(QuietFixtures.draft)
        try await h.advance(by: 6.25)
        try await eventually("a quiet check") { quietEvents(h).count == 1 }
        h.runner.hold(nextCalls: [gate])
        await h.engine.languageChanged(to: .java, code: "class Solution {\n    boolean f() { return false; }\n}", starterCode: "")
        let before = h.thinker.requestCount
        try await h.advance(by: 20.5)
        try await eventually("the code's thinker run") { h.thinker.requestCount > before }
        #expect(!stateText(h.thinker.requests.last!).contains("Quiet check"))
        gate.open()
    }

    /// The thinker has seen the code; a quiet result arrives afterwards. Only a coarse change wakes it,
    /// and no sooner than 20 s after its previous run.
    @Test(arguments: [false, true])
    func aChangedOutcomeOnSeenCodeWakesTheThinker(changes: Bool) async throws {
        let h = try Harness(mode: .text, thinkerEnabled: true, quietChecks: true)
        let gate = Gate()
        try await h.startThroughIntro()
        await h.engine.codeChanged(QuietFixtures.draft)
        await h.engine.runTests()   // 1 of 2: the thinker is told "some failing"
        try await eventually("the run's thinker run") { h.thinker.requests.contains { Self.reasons($0).contains("testRun") } }
        h.runner.hold(nextCalls: [gate])
        await h.engine.codeChanged(QuietFixtures.other)
        try await h.advance(by: 21)
        try await eventually("the thinker saw the new code") {
            h.thinker.requests.contains { Self.reasons($0).contains("codeChanged") }
        }
        let seenAt = h.thinker.requestCount
        if changes { h.runner.setResult(Fixtures.allPassRun) }
        gate.open()
        try await eventually("the held quiet run returned") { quietEvents(h).count == 1 }
        try await h.advance(by: 10)
        #expect(h.thinker.requestCount == seenAt, "held to 20 s after the previous run")
        try await h.advance(by: 12)
        let woken = { h.thinker.requests.dropFirst(seenAt).contains { Self.reasons($0).contains("quietCheck") } }
        if changes {
            try await eventually("the thinker is woken") { woken() }
        } else {
            await settle()  // quiet: the thinker isn't woken when nothing changed
        }
        #expect(woken() == changes)
    }

    @Test func noWakeWhilePaused() async throws {
        let h = try Harness(mode: .text, thinkerEnabled: true, quietChecks: true)
        let gate = Gate()
        try await h.startThroughIntro()
        await h.engine.codeChanged(QuietFixtures.draft)
        await h.engine.runTests()
        h.runner.hold(nextCalls: [gate])
        await h.engine.codeChanged(QuietFixtures.other)
        try await h.advance(by: 21)
        try await eventually("the thinker saw the new code") {
            h.thinker.requests.contains { Self.reasons($0).contains("codeChanged") }
        }
        await h.engine.pause()
        h.runner.setResult(Fixtures.allPassRun)
        gate.open()
        try await eventually("the held quiet run returned") { quietEvents(h).count == 1 }
        let count = h.thinker.requestCount
        try await h.advance(by: 30)
        #expect(h.thinker.requestCount == count)
    }
}

@Suite struct ThinkerCadenceQuietTests {
    @Test func aQuietCheckIsHeldLikeATurn() {
        var c = ThinkerCadence(schedule: ThinkerSchedule())
        c.request(.testRun, at: 0, delay: 0)
        #expect(c.check(at: 0, inFlight: false, phase: .coding, codeUnsent: false) == .run([.testRun]))
        c.request(.quietCheck, at: 5, delay: 0)
        #expect(c.check(at: 5, inFlight: false, phase: .coding, codeUnsent: false) == .wait(until: 20))
        #expect(c.check(at: 20, inFlight: false, phase: .coding, codeUnsent: false) == .run([.quietCheck]))
    }
}
