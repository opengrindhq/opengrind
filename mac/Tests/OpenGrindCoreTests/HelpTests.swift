import Foundation
import Synchronization
import Testing
@testable import OpenGrindCore

/// Help: the teacher joins a practice attempt from a `HelpSeed`. The stage it joins at, its one hint ladder, what
/// it holds back until the solution is shown, the help room's rights, and its prompts.
@Suite struct HelpTests {
    static let failingRun = TestRunRecord(at: 300, code: Fixtures.solution, result: Fixtures.passingRun)

    static func seed(code: String = Fixtures.solution, runs: [TestRunRecord] = [], hints: [HelpSeed.HintShown] = [],
                     solutionShownAt: TimeInterval? = nil) -> HelpSeed {
        HelpSeed(code: code, runs: runs, hints: hints, solutionShownAt: solutionShownAt, openSeconds: 420,
                 earlier: [.init(transcript: [TranscriptEntry(speaker: .candidate, text: "I keep every pair in a list.", start: 1)])],
                 past: [.init(how: "learned", outcome: "learned")])
    }

    static func harness(_ seed: HelpSeed, board: BoardData? = nil) throws -> Harness {
        try Harness(mode: .text, starterCode: Fixtures.pythonStarter, talkerFallback: { _ in .text("[WAIT]") }, purpose: .help,
                    help: seed, board: board)
    }

    // MARK: The stage at the join

    @Test func theStageComesFromTheWork() {
        #expect(Self.seed(code: "").joinStage(starter: Fixtures.pythonStarter) == .approach)
        #expect(Self.seed(code: Fixtures.pythonStarter).joinStage(starter: Fixtures.pythonStarter) == .approach, "the starter is not theirs")
        #expect(Self.seed().joinStage(starter: Fixtures.pythonStarter) == .coding)
        #expect(Self.seed(runs: [Self.failingRun]).joinStage(starter: Fixtures.pythonStarter) == .testing)
        let passed = TestRunRecord(at: 300, code: Fixtures.solution, result: Fixtures.allPassRun)
        #expect(Self.seed(runs: [passed]).joinStage(starter: Fixtures.pythonStarter) == .coding)
        #expect(Self.seed(runs: [Self.failingRun]).lastRunOfCodeNow == Self.failingRun)
        #expect(Self.seed(code: Fixtures.solution + "\n# more", runs: [Self.failingRun]).lastRunOfCodeNow == nil)
    }

    @Test func theEngineJoinsAtThatStageWithTheirCodeAndOpensOnTheirWork() async throws {
        let h = try Self.harness(Self.seed(runs: [Self.failingRun]))
        await h.engine.start()
        try await eventually("the first request") { !h.talkerRequests.isEmpty }
        #expect(await h.phase() == .testing)
        let snapshot = await h.snapshot()
        #expect(snapshot.problemRevealed && snapshot.latestRun == Fixtures.passingRun)
        #expect(await h.engine.code == Fixtures.solution)
        let request = h.talkerRequests[0]
        let state = request.messages.last { $0.role == .system }?.text ?? ""
        #expect(state.contains("Stage: testing") && state.contains("Last test run") && state.contains("zero-k"))
        #expect(state.contains(Directive.helpJoin.text(for: .coding)))
        #expect(state.contains("Solution: not opened"))
        let system = request.system[0].text
        #expect(system.contains("# Joining their attempt") && system.contains("Open for 7:00 before help was asked for."))
        #expect(system.contains("The code now is what their last run ran.") && system.contains("- at 5:00, Python"))
        #expect(system.contains("- Learner: I keep every pair in a list.") && system.contains("- learned, learned"))
        #expect(!system.contains("Their written summary comes after the session") && !system.contains("say their summary is on its way"))
        #expect(PromptLibrary.placeholders(in: system).isEmpty)
        let thinker = try ThinkerSession(config: h.engine.config).systemPrompt
        #expect(thinker.contains("This session joined their own practice partway") && thinker.contains("Open for 7:00"))
        #expect(!thinker.contains("what the summary at the end should remember"))
    }

    @Test func aLessonsPromptsHaveNoneOfHelps() throws {
        let lesson = InterviewConfig(dossier: Fixtures.socraticDossier, mode: .text, purpose: .learn)
        let teacher = try TalkerPrompt(config: lesson).systemPrompt
        #expect(!teacher.contains("Joining their attempt") && teacher.contains("Their written summary comes after the session."))
        #expect(teacher.contains("- Intro: greet them") && teacher.contains("explain it fully and kindly"))
        let mentor = try ThinkerSession(config: lesson).systemPrompt
        #expect(!mentor.contains("Joining their attempt") && mentor.contains("what the summary at the end should remember"))
    }

    /// The last run failed on the code still in the editor: it is recorded for `run yours` before the first line, which then
    /// carries the line about it.
    @Test func aFailingRunOfTheCodeNowIsRecordedBeforeTheFirstLine() async throws {
        let recorder = FakeRunRecorder { r in .recorded(trace: LiveTry.trace(r.solution, r.test, result: false), actual: false) }
        let page = FakeBoardPage { op in op["run"] != nil ? LiveTry.held : LiveTry.ok }
        let code = "def has_pair_with_gap(nums, k):\n    return False"
        let seed = HelpSeed(code: code, runs: [TestRunRecord(at: 60, code: code, result: LiveTry.failing)], openSeconds: 120)
        let h = try CueHarness(facts: try LiveTry.lessonFacts(), purpose: .help, mode: .text, recorder: recorder,
                               runner: FakeCodeRunner(result: LiveTry.failing), dossier: LiveTry.dossier, help: seed)
        var client = ClientInfo.current
        for verb in ["run", "step", "try"] where !client.verbs.contains(verb) { client.verbs.append(verb) }
        await h.engine.useBoardClient(client)
        await h.engine.setBoardPage(page.call)
        h.talker.enqueue("Your code returns false on the first example.")
        await h.engine.start()
        try await eventually("the first request") { !h.talker.requests.isEmpty }
        #expect(page.said == ["forget", "trace yours ex1"])
        let state = h.talker.requests[0].messages.last { $0.role == .system }?.text ?? ""
        #expect(state.contains("Their code's run, for run yours on ex1"), "\(state)")
        #expect(state.contains("Stage: testing"))
    }

    // MARK: One hint ladder

    @Test func theLadderStartsFromTheHintsShownAndTellsTheRoomOnlyOfTheTeachers() async throws {
        let h = try Self.harness(Self.seed(hints: [.init(level: 1, at: 120)]))
        let told = Mutex<[Int]>([])
        await h.engine.setHintObserver { level in told.withLock { $0.append(level) } }
        await h.engine.start()
        #expect(await h.snapshot().hintLevelGiven == 1)
        // The second mentor's notes say the teacher gave level 2: the room is told, once.
        await h.engine.handleNotebook(Fixtures.notebook(hint: .init(levelGiven: 2, due: false, nextLevel: 3, wording: nil)))
        #expect(await h.snapshot().hintLevelGiven == 2)
        await h.engine.handleNotebook(Fixtures.notebook(hint: .init(levelGiven: 2, due: false, nextLevel: 3, wording: nil)))
        #expect(told.withLock { $0 } == [2])
        // A hint the learner opens moves the ladder and is told to the models, not back to the room.
        await h.engine.hintShown(level: 3)
        #expect(await h.snapshot().hintLevelGiven == 3)
        #expect(told.withLock { $0 } == [2])
        #expect(await h.snapshot().transcript.contains { $0.speaker == .event && $0.text == "[they opened hint 3 themselves]" })
        // A lesson has no room to tell.
        let lesson = try Harness(mode: .text, talkerFallback: { _ in .text("[WAIT]") }, purpose: .learn)
        await lesson.engine.setHintObserver { level in told.withLock { $0.append(level) } }
        await lesson.engine.handleNotebook(Fixtures.notebook(hint: .init(levelGiven: 1, due: false, nextLevel: 2, wording: nil)))
        #expect(told.withLock { $0 } == [2])
    }

    // MARK: What help holds back

    static let board = BoardData(facts: .object([
        "has": .object(["tests": .bool(true), "figures": .bool(true)]),
        "runs": .array([
            .object(["solution": .string("seen-set"), "test": .string("ex1")]),
            .object(["solution": .string("all-pairs"), "test": .string("ex1"), "wrong": .bool(true)]),
        ]),
        "figures": .array([
            .object(["id": .string("pairs"), "groups": .array([.string("input"), .string("seen"), .string("answer")]),
                     "roles": .array([.array([.string("input"), .string("example"), .null]), .array([.string("seen"), .string("setup"), .null]),
                                      .array([.string("answer"), .string("answer"), .null])])]),
        ]),
    ]))

    @Test func untilTheSolutionIsShownTheReferenceAndAnswersStayOffTheBoard() async throws {
        let h = try Self.harness(Self.seed(), board: Self.board)
        await h.engine.start()
        #expect(await h.engine.boardRoom == .help)
        let engine = h.engine
        #expect(await engine.helpWithholds("run seen-set") != nil)
        #expect(await engine.helpWithholds("run seen-set on ex1") != nil)
        #expect(await engine.helpWithholds("run yours") == nil)
        #expect(await engine.helpWithholds("run all-pairs") == nil, "a wrong idea may go up")
        #expect(await engine.helpWithholds("try ex1") != nil, "nothing of theirs is on the board")
        #expect(await engine.helpWithholds("show pairs") == nil, "the first group is an example")
        #expect(await engine.helpWithholds("show pairs:all") != nil)
        #expect(await engine.helpWithholds("show pairs:seen") != nil)
        #expect(await engine.helpWithholds("add pairs:answer") != nil)
        #expect(await engine.helpWithholds("point pairs:1") == nil)
        let context = OutputFilter.Context(phase: .coding, hintLevelReached: 0)
        #expect(await engine.outputFilter.leaks("Keep them in a hash set.", context: context))

        await engine.solutionShown()
        #expect(await engine.boardRoom == .lesson)
        #expect(await engine.helpWithholds("run seen-set") == nil)
        #expect(await engine.helpWithholds("show pairs:all") == nil)
        #expect(await engine.helpWithholds("try ex1") == nil)
        #expect(!(await engine.outputFilter.leaks("Keep them in a hash set.", context: context)))
        #expect(await h.snapshot().transcript.contains { $0.speaker == .event && $0.text == "[they opened the solution]" })
        #expect(await engine.turnState(directives: []).render().contains("Solution: they have opened it."))
    }

    @Test func aSolutionShownBeforeTheJoinHoldsNothingBack() async throws {
        let h = try Self.harness(Self.seed(solutionShownAt: 200), board: Self.board)
        await h.engine.start()
        #expect(await h.engine.boardRoom == .lesson)
        #expect(await h.engine.helpWithholds("run seen-set") == nil)
        #expect(!(await h.engine.outputFilter.leaks("Keep them in a hash set.", context: OutputFilter.Context(phase: .coding))))
    }

    // MARK: The help room

    /// A help room has a lesson's rights but try, which tries a run of the reference with no run of theirs up, and draw, the drawer
    /// being a lesson's (`formats/cues.json` rights.verbs, 20 Nov); once the solution is shown the room is a lesson and has both.
    @Test func theHelpRoomHasALessonsRightsAndOpensThePageAsALesson() throws {
        #expect(CueRights.room(purpose: .help) == .help && CueRights.room(purpose: .learn) == .lesson)
        let every = BoardHas(tests: true, estimates: true, figures: true, stages: true)
        for has in [BoardHas(), BoardHas(tests: true), BoardHas(estimates: true), every] {
            #expect(CueReader.rights(room: .help, has: has) == CueReader.rights(room: .lesson, has: has).filter { $0 != "try" && $0 != "draw" })
        }
        #expect(BoardRoom.help.limitsKey == "lesson" && BoardRoom.help.pageRoom == .lesson && BoardRoom.interview.pageRoom == .interview)
        guard case .open(let room, _, _, _, let runs) = BoardRequest.openOp(room: .help, board: BoardData(facts: .object([:]), runs: [.object([:])]))
        else { Issue.record("not an open"); return }
        #expect(room == .lesson && runs.count == 1)
        // The sheet names its room, and help's words say what it holds back.
        let sheet = SessionSheet(facts: SheetFacts(json: Self.board.facts), room: .help, verbs: ClientInfo.current.verbs).text
        #expect(sheet.contains("Room: help.") && sheet.contains("only its example groups go up"))
        var config = InterviewConfig(dossier: Fixtures.dossier, mode: .text, purpose: .help, board: Self.board)
        config.help = Self.seed()
        #expect(config.isLearning && config.isHelp && config.drawingPolicy == .teaching)
        #expect(try TalkerPrompt.boardNote(config).contains("Room: help."))
    }

    @Test func aHelpConfigRoundTripsAndAnOlderOneHasNone() throws {
        var config = InterviewConfig(dossier: Fixtures.dossier, purpose: .help)
        config.help = Self.seed(runs: [Self.failingRun], hints: [.init(level: 1, at: 60)])
        let back = try JSONDecoder().decode(InterviewConfig.self, from: JSONEncoder().encode(config))
        #expect(back == config && back.purpose == .help)
        let plain = try JSONValue.parse(JSONEncoder().encode(InterviewConfig(dossier: Fixtures.dossier)))
        #expect(plain["help"] == nil)
        let bare = try JSONDecoder().decode(HelpSeed.self, from: Data(#"{"code": "x = 1"}"#.utf8))
        #expect(bare == HelpSeed(code: "x = 1"))
    }

    // MARK: The seeded run, the ladder's top, wrap-up, and the rest of the review's findings

    /// The attempt's last run isn't re-recorded in the session's runs (the thinker and the report would count it twice), but the
    /// engine reads it as the last run: for `try ... yours`, for the phase guards' failing-code check and for the talker's state.
    @Test func theSeededRunIsTheLastRunWithoutBeingRecordedTwice() async throws {
        let h = try Self.harness(Self.seed(runs: [Self.failingRun]))
        await h.engine.start()
        #expect(await h.engine.testRuns.isEmpty)
        let yours = await h.engine.lastCodeRun
        #expect(yours?.code == Fixtures.solution && yours?.language == Fixtures.passingRun.language)
        let facts = await h.engine.phaseFacts()
        #expect(facts.lastRunIsOfCurrentCode && facts.currentCodeFails, "moving on is guarded while their code fails")
        // Once they run again in the session, that run is the last one.
        await h.engine.recordRunForTest(Fixtures.allPassRun)
        #expect(await h.engine.lastRunRecord?.result == Fixtures.allPassRun)
        // Code changed since the seed's run: not the current code's run.
        let edited = try Self.harness(Self.seed(code: Fixtures.solution + "\n# more", runs: [Self.failingRun]))
        await edited.engine.start()
        #expect(await edited.engine.phaseFacts().lastRunIsOfCurrentCode == false)
        #expect(await edited.engine.lastCodeRun?.code == Fixtures.solution)
    }

    @Test func everyFormatsLessonTakesHelpsSlots() throws {
        for dossier in [Fixtures.dossier, Fixtures.designDossier, Fixtures.mlDossier, Fixtures.buildDossier()] {
            var config = InterviewConfig(dossier: dossier, mode: .text, purpose: .help)
            config.help = Self.seed()
            #expect(try TalkerPrompt(config: config).systemPrompt.contains("# Joining their attempt"))
            #expect(try ThinkerSession(config: config).systemPrompt.contains("This session joined their own practice partway"))
        }
    }

    @Test func theTechniqueStaysHeldThroughHelpsWrapUpUntilTheSolutionIsShown() async throws {
        let h = try Self.harness(Self.seed())
        await h.engine.start()
        await h.engine.moveForTest(to: .wrapUp)
        let sentence = "Keep them in a hash set."
        var context = await h.engine.filterContext(directives: [])
        #expect(await h.engine.outputFilter.leaks(sentence, context: context))
        await h.engine.solutionShown()
        context = await h.engine.filterContext(directives: [])
        #expect(!(await h.engine.outputFilter.leaks(sentence, context: context)))
        // A session that isn't help lifts the hold at wrap-up, as before.
        #expect(!(OutputFilter(dossier: Fixtures.dossier).leaks(sentence, context: OutputFilter.Context(phase: .wrapUp))))
    }

    @Test func aFigureWithNoGroupsDoesNotTrapAShowOrAdd() async throws {
        let empty = BoardData(facts: .object([
            "has": .object(["figures": .bool(true)]),
            "figures": .array([.object(["id": .string("bare"), "groups": .array([])])]),
        ]))
        let h = try Self.harness(Self.seed(), board: empty)
        await h.engine.start()
        #expect(await h.engine.helpWithholds("show bare:x") == nil)
        #expect(await h.engine.helpWithholds("add bare:x") == nil)
        #expect(InterviewEngine.groupsThrough("b", in: []) == [])
        #expect(InterviewEngine.groupsThrough("b", in: ["a", "b", "c"]) == ["a", "b"])
        #expect(InterviewEngine.groupsThrough("zz", in: ["a", "b", "c"]) == ["a", "b", "c"])
    }

    /// The solution shown after the join widens the rights, frees the technique's words, wakes the thinker once and is told once.
    @Test func theSolutionShownAfterTheJoinWidensTheRightsAndFreesTheWords() async throws {
        let h = try Self.harness(Self.seed(), board: Self.board)
        await h.engine.start()
        let context = OutputFilter.Context(phase: .coding)
        #expect(await h.engine.boardRoom == .help)
        #expect(await h.engine.helpHoldsBack)
        #expect(await h.engine.outputFilter.leaks("Keep them in a hash set.", context: context))
        await h.engine.solutionShown()
        #expect(await h.engine.boardRoom == .lesson)
        #expect(await h.engine.helpHoldsBack == false)
        #expect(!(await h.engine.outputFilter.leaks("Keep them in a hash set.", context: context)))
        // Said again, nothing changes and nothing is told twice.
        await h.engine.solutionShown()
        let events = await h.snapshot().transcript.filter { $0.text == "[they opened the solution]" }
        #expect(events.count == 1)
    }

    @Test func theLadderStopsAtItsTopWhoeverRaisesIt() async throws {
        let told = Mutex<[Int]>([])
        let h = try Self.harness(Self.seed())
        await h.engine.setHintObserver { level in told.withLock { $0.append(level) } }
        await h.engine.start()
        await h.engine.hintShown(level: 9)
        #expect(await h.snapshot().hintLevelGiven == 3, "the fixture's ladder has three rungs")
        #expect(await h.snapshot().transcript.contains { $0.text == "[they opened hint 3 themselves]" })
        let other = try Self.harness(Self.seed())
        await other.engine.setHintObserver { level in told.withLock { $0.append(level) } }
        await other.engine.start()
        await other.engine.handleNotebook(Fixtures.notebook(hint: .init(levelGiven: 7, due: false, nextLevel: nil, wording: nil)))
        #expect(await other.snapshot().hintLevelGiven == 3)
        #expect(told.withLock { $0 } == [3])
    }

    /// The observer fires on the thinker's path: a hint the second mentor's notes say the teacher gave.
    @Test func theObserverHearsAHintTheThinkerSaysWasGiven() async throws {
        let h = try Self.harness(Self.seed(hints: [.init(level: 1, at: 100)]))
        let told = Mutex<[Int]>([])
        await h.engine.setHintObserver { level in told.withLock { $0.append(level) } }
        await h.engine.start()
        await h.engine.handleNotebook(Fixtures.notebook(hint: .init(levelGiven: 2, due: false, nextLevel: 3, wording: nil)))
        #expect(told.withLock { $0 } == [2])
        #expect(await h.snapshot().hintLevelGiven == 2)
    }

    @Test func aHelpOpenerThatHitTheTokenLimitFallsBackToHelpsOwnLine() async throws {
        let h = try Harness(mode: .text, settings: quietSettings(), starterCode: Fixtures.pythonStarter, purpose: .help, help: Self.seed())
        h.talker.enqueue(.text("[NOTE: look at their code and say what you see", stopReason: .maxTokens))
        await h.engine.start()
        try await eventually("the opener") { await interviewerLines(h).first != nil }
        let lines = await interviewerLines(h)
        #expect(lines.first == EngineSettings().lines.helpFallback)
        #expect(lines.first != EngineSettings().lines.introFallback)
        #expect(EngineSettings().lines.all.contains(EngineSettings().lines.helpFallback))
    }
}
