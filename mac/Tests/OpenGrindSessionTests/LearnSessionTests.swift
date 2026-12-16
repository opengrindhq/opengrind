import Foundation
import OpenGrindCore
import OpenGrindLLM
import Testing
@testable import OpenGrindSession

/// Learn mode in the session: the teacher's model in the
/// talker's place, a summary instead of a report, the LEARN kind in History, and nothing an
/// interview needs changing.
@Suite("Learn session")
struct LearnSessionTests {
    static let intro = "Hi, I'm Sam. We'll learn this one together, no clock. Tell me what it's asking."
    static let summaryJSON = """
        {"headline":"You found it.","pattern":{"name":"Seen set","explanation":"Remember what you passed."},
         "keyInsight":"Look up the partner value.","howItWorks":"One pass with a set.","mistakes":[],
         "connections":[],"nextSteps":[{"kind":"practise","text":"Again tomorrow.","inDays":1}],"solutionCode":null}
        """

    static func scripted(summary: [ScriptedChatModel.Response] = [.init(summaryJSON)]) -> ScriptedChatModel {
        ScriptedChatModel(script: .byPurpose([
            .talker: [.init(intro), .init("Mm-hm. What would the slow way be?")],
            .thinker: [.init(Fixtures.notebookJSON())],
            .report: summary,
        ]), exhaustion: .repeatLast)
    }

    static func session(
        _ scripted: ScriptedChatModel, root: URL, settings: OpenGrindSettings = OpenGrindSettings(), kind: SessionKind = .learn,
        prior: [PriorProblem] = []
    ) -> InterviewSession {
        InterviewSession(
            setup: InterviewSetup(
                problem: Fixtures.dossier(), language: .python, durationMinutes: 45, strictness: .demanding, mode: .text,
                kind: kind, priorProblems: prior),
            settings: settings,
            services: SessionServices(
                models: .provided(ChatModels(talker: scripted, thinker: scripted, report: scripted)),
                runner: FakeCodeRunner(), store: SessionStore(root: root)))
    }

    // MARK: - A DSA walkthrough's code step

    static let solution = "def has_pair_with_gap(nums, k):\n    seen = set()  # SHOWN-SOLUTION\n    return False\n"
    static let theirs = "def has_pair_with_gap(nums, k):\n    return True  # THEIRS\n"

    /// A DSA walkthrough whose best approach has code: the code step can show it.
    static func walkthrough(_ scripted: ScriptedChatModel, root: URL) -> InterviewSession {
        var dossier = Fixtures.dossier()
        dossier.solutionLadder[1].referencePython = solution
        var setup = InterviewSetup(problem: dossier, language: .python, durationMinutes: 45, mode: .text, kind: .learn)
        setup.teaching = .walkthrough
        return InterviewSession(
            setup: setup, settings: OpenGrindSettings(),
            services: SessionServices(
                models: .provided(ChatModels(talker: scripted, thinker: scripted, report: scripted)),
                runner: FakeCodeRunner(), store: SessionStore(root: root)))
    }

    @Test(.timeLimit(.minutes(10)))
    func theShownSolutionIsNotTheCodeTheLessonEndsWith() async throws {
        let temp = TemporaryDirectory()
        let session = Self.walkthrough(Self.scripted(), root: temp.url)
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        await session.showSolution(language: .python)
        try await eventually("shown") { await session.latestSnapshot?.lesson?.codeShown == .python }
        // The editor holds the solution at the end: it is the teacher's, so it isn't read as theirs.
        session.setCodeSource { Self.solution }
        let result = try await session.end(generateReport: false)
        #expect(result.finalCode?.contains("SHOWN-SOLUTION") != true)
        let saved = try SessionStore(root: temp.url).load(id: try #require(result.directory).id)
        #expect(!saved.codeSnapshots.contains { $0.code.contains("SHOWN-SOLUTION") }, "no code file of the shown solution")
    }

    @Test(.timeLimit(.minutes(10)))
    func afterYourTurnTheEditorsCodeIsTheirs() async throws {
        let temp = TemporaryDirectory()
        let session = Self.walkthrough(Self.scripted(), root: temp.url)
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        await session.showSolution(language: .python)
        await session.yourTurn()
        try await eventually("handed over") {
            let lesson = await session.latestSnapshot?.lesson
            return lesson?.yourTurn == true && lesson?.codeShown == nil
        }
        session.setCodeSource { Self.theirs }
        let result = try await session.end(generateReport: false)
        #expect(result.finalCode == Self.theirs)
    }

    /// A Build walkthrough, and a Socratic Build lesson that goes by its steps, opens with every stage open: the spec on their screen and the starter have every stage's methods.
    @Test func aBuildWalkthroughOpensWithEveryStageOnScreenAndInTheStarter() {
        var dossier = BuildFixtures.dossier()
        dossier.buildRound = BuildRoundNotes(format: .implementation)
        dossier.teaching = TeachingNotes(intuition: "", lesson: [.init(ask: "What does the shelf remember?", goal: "Names the books.")])
        dossier.build?.reference = ["python": ["solution.py": "class Shelf:\n    pass\n"]]
        var setup = InterviewSetup(problem: dossier, kind: .learn)
        setup.teaching = .walkthrough
        let walk = ProblemPresentation(setup: setup, revealIdentity: true)
        #expect(walk.starterCode.contains("def name_of") && walk.statement.contains("## Tag") && walk.statement.contains("Earlier: Fill"))
        setup.teaching = .socratic
        let steps = ProblemPresentation(setup: setup, revealIdentity: true)
        #expect(steps.starterCode.contains("def name_of") && steps.statement.contains("## Tag"), "a Socratic lesson on its steps too")
        setup.problem.teaching = nil
        let socratic = ProblemPresentation(setup: setup, revealIdentity: true)
        #expect(!socratic.starterCode.contains("def name_of") && socratic.statement.contains("## Fill") && !socratic.statement.contains("Tag"))
    }

    @Test func theStyleReachesTheEngineOnlyInALesson() {
        func config(_ kind: SessionKind, _ style: TeachingStyle) -> InterviewConfig {
            var setup = InterviewSetup(problem: Fixtures.dossier(), kind: kind)
            setup.teaching = style
            if kind == .help { setup.help = HelpSeed(code: "") }
            return setup.engineConfig
        }
        #expect(config(.learn, .walkthrough).teachingStyle == .walkthrough)
        #expect(config(.learn, .socratic).teachingStyle == .socratic)
        #expect(config(.help, .walkthrough).teachingStyle == nil && !config(.help, .walkthrough).teachesAlone, "help stays Socratic")
        #expect(config(.interview, .walkthrough).teachingStyle == nil)
        #expect(InterviewSetup(problem: Fixtures.dossier(), kind: .learn).engineConfig.teachingStyle == .socratic, "Socratic unless set")
    }

    @Test(.timeLimit(.minutes(10)))
    func aLearnSessionRunsTheTeacherAndEndsWithASummary() async throws {
        let temp = TemporaryDirectory()
        let scripted = Self.scripted()
        let prior = [PriorProblem(title: "Two Sum", topics: ["hashing"], how: ["practiced"])]
        let session = Self.session(scripted, root: temp.url, prior: prior)
        #expect(session.engineConfig.purpose == .learn && session.engineConfig.strictness == .standard)
        #expect(session.engineSettings.talkerModel == "claude-sonnet-5-5", "the teacher's model, not the interview's Haiku")
        #expect(session.engineSettings.outputFilter.maxSentences == 8)
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        let talker = try #require(scripted.requests.first { $0.purpose == .talker })
        #expect(talker.model == "claude-sonnet-5-5")
        #expect(talker.system[0].text.contains("This is a learning session") && talker.system[0].text.contains("- Two Sum (hashing): practiced"))

        let result = try await session.end()
        #expect(result.report == nil && result.summary?.patternName == "Seen set")
        #expect(result.outcome.overall == nil, "no hire signal anywhere")
        #expect(result.outcome.pattern == "Seen set")
        let written = try #require(scripted.requests.last { $0.purpose == .report })
        #expect(written.system[0].text.contains("You write the summary a learner reads"))
        #expect(written.jsonSchema == LearnSummary.schema)

        let directory = try #require(result.directory)
        #expect(FileManager.default.fileExists(atPath: directory.summaryURL.path))
        #expect(!FileManager.default.fileExists(atPath: directory.reportURL.path))
        let saved = try SessionStore(root: temp.url).load(id: directory.id)
        #expect(saved.entry.record.kind == .learn && saved.entry.isLearn && saved.entry.isComplete)
        #expect(saved.summary == result.summary && saved.report == nil)
        #expect(saved.entry.outcome?.pattern == "Seen set" && saved.entry.overall == nil)
        #expect(saved.reportInput?.config.purpose == .learn)
    }

    /// Help: the teacher's model joins the attempt from its seed, writes no summary at the end, and the session is
    /// saved like a lesson, as kind help, indexed with outcome helped.
    @Test(.timeLimit(.minutes(10)))
    func aHelpSessionJoinsTheAttemptAndEndsWithNoSummary() async throws {
        let temp = TemporaryDirectory()
        let scripted = Self.scripted()
        var setup = InterviewSetup(problem: Fixtures.dossier(), language: .python, mode: .text, kind: .help)
        setup.help = HelpSeed(code: "def has_pair_with_gap(nums, k):\n    return False", hints: [.init(level: 1, at: 30)], openSeconds: 300)
        let session = InterviewSession(
            setup: setup, settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(ChatModels(talker: scripted, thinker: scripted, report: scripted)),
                                      runner: FakeCodeRunner(), store: SessionStore(root: temp.url)))
        #expect(session.engineConfig.purpose == .help && session.engineConfig.help?.openSeconds == 300)
        #expect(session.engineSettings.talkerModel == "claude-sonnet-5-5", "the teacher's model")
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        let talker = try #require(scripted.requests.first { $0.purpose == .talker })
        #expect(talker.system[0].text.contains("# Joining their attempt"))
        let result = try await session.end()
        #expect(result.summary == nil && result.report == nil)
        #expect(!scripted.requests.contains { $0.purpose == .report }, "no summary is written")
        let directory = try #require(result.directory)
        #expect(!FileManager.default.fileExists(atPath: directory.summaryURL.path))
        let saved = try SessionStore(root: temp.url).load(id: directory.id)
        #expect(saved.entry.record.kind == .help && saved.entry.isHelp && saved.reportInput?.config.help?.hintLevel == 1)
        #expect(UserProgressStore.outcomeWord(saved.entry) == "helped")
        #expect(QuestionStatus.of(interviewKind: .help, lastRun: nil, lastPhase: nil) == .attempted)
        await #expect(throws: SessionError.self) { _ = try await session.retrySummary() }
    }

    /// `opengrind simulate --learn --teacher-model claude-haiku-5-5` and the setting do the same:
    /// whichever model the teacher's role names talks.
    @Test(.timeLimit(.minutes(10)))
    func theTeacherCanBeHaikuToo() async throws {
        let temp = TemporaryDirectory()
        let scripted = Self.scripted()
        var settings = OpenGrindSettings()
        settings.models.teacher = RoleModel(model: "claude-haiku-5-5", effort: .low)
        let session = Self.session(scripted, root: temp.url, settings: settings)
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        #expect(scripted.requests.first { $0.purpose == .talker }?.model == "claude-haiku-5-5")
        _ = try await session.end(generateReport: false)
    }

    @Test(.timeLimit(.minutes(10)))
    func anInterviewIsUnchanged() async throws {
        let temp = TemporaryDirectory()
        let (models, scripted) = InterviewSessionTests.scriptedModels()
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), language: .python, mode: .text), settings: OpenGrindSettings(),
            services: SessionServices(models: .provided(models), runner: FakeCodeRunner(), store: SessionStore(root: temp.url)))
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        #expect(scripted.requests.first { $0.purpose == .talker }?.model == "claude-haiku-5-5")
        let result = try await session.end()
        #expect(result.report != nil && result.summary == nil && result.outcome.pattern == nil)
        await #expect(throws: SessionError.self) { try await session.retrySummary() }
    }

    @Test(.timeLimit(.minutes(10)))
    func aSkippedOrFailedSummaryCanBeWrittenAgain() async throws {
        let temp = TemporaryDirectory()
        let scripted = Self.scripted(summary: [.init(#"{"headline":"nothing useful"}"#), .init(Self.summaryJSON)])
        let session = Self.session(scripted, root: temp.url)
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        let result = try await session.end()
        #expect(result.summary == nil && result.outcome.reportError != nil, "no insight and no pattern isn't a summary")
        let summary = try await session.retrySummary()
        #expect(summary.keyInsight == "Look up the partner value.")
        await #expect(throws: SessionError.self) { try await session.retryReport() }
        guard case .finished(let after) = await session.state.status else {
            Issue.record("not finished")
            return
        }
        #expect(after.outcome.pattern == "Seen set" && after.outcome.reportError == nil)
    }

    @Test(.timeLimit(.minutes(10)))
    func historyWritesAMissingSummary() async throws {
        let temp = TemporaryDirectory()
        let session = Self.session(Self.scripted(), root: temp.url)
        try await session.start()
        try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
        let result = try await session.end(generateReport: false)
        let id = try #require(result.directory).id
        let store = SessionStore(root: temp.url)
        #expect(try store.load(id: id).summary == nil)
        let writer = Self.scripted()
        let summary = try await store.writeSummary(id: id, generator: ReportGenerator(), model: writer)
        #expect(summary.patternName == "Seen set")
        let saved = try store.load(id: id)
        #expect(saved.summary == summary && saved.entry.outcome?.pattern == "Seen set")
        #expect(writer.requests.last?.jsonSchema == LearnSummary.schema)
        // What it would cost is estimated from the summary's own request.
        let input = try #require(saved.reportInput)
        let estimate = try #require(ReportCostEstimator.estimate(for: input, settings: OpenGrindSettings()))
        #expect(estimate.inputTokens > 1_000)
    }

    // MARK: Kinds, roles, history

    @Test func theKindsAreInPracticeLearnInterviewOrderAndOldFilesStillRead() throws {
        #expect(SessionKind.allCases == [.practice, .learn, .interview])
        #expect(try JSONDecoder().decode(SessionKind.self, from: Data(#""learn""#.utf8)) == .learn)
        #expect(try JSONDecoder().decode(SessionKind.self, from: Data(#""tutoring""#.utf8)) == .interview)
        #expect(SessionKind.learn.purpose == .learn && SessionKind.practice.purpose == nil)
        #expect(SessionKind.help.purpose == .help && !SessionKind.allCases.contains(.help), "help is joined, never chosen")
    }

    @Test func theTeachersRoleDefaultsToSonnetAndOlderSettingsGetIt() throws {
        #expect(OpenGrindSettings().models.teacher == RoleModel(provider: .anthropic, model: "claude-sonnet-5-5", effort: .low))
        #expect(ModelCatalog.recommendation(for: .teacher, on: .anthropic).choice.model == "claude-sonnet-5-5")
        #expect(ModelCatalog.recommendation(for: .teacher, on: .gemini).choice.model
            == ModelCatalog.recommendation(for: .thinker, on: .gemini).choice.model)
        #expect(ModelCatalog.presets.allSatisfy { $0.roles[.teacher] != nil })
        #expect(ModelRole.voice(for: .learn) == .teacher && ModelRole.voice(for: .interview) == .talker)
        #expect(ModelRole.teacher.purpose == .talker)

        var json = try JSONValue.parse(JSONEncoder().encode(OpenGrindSettings())).objectValue!
        var models = json["models"]!.objectValue!
        models["teacher"] = nil
        json["models"] = .object(models)
        let old = try SettingsStore.decode(Data(JSONEncoder().encode(JSONValue.object(json))))
        #expect(old.models.teacher.model == "claude-sonnet-5-5")
    }

    @Test func anInterviewNeverNeedsTheTeachersKey() throws {
        var settings = OpenGrindSettings()
        settings.models.switchProvider(of: .teacher, to: .gemini)
        let keys = APIKeyStore(backend: InMemorySecretBackend([.anthropic: "sk-ant-test"]), environment: [:])
        let models = try ChatModelFactory(settings: settings, keys: keys).makeModels()
        #expect(models.talker.providerName == "anthropic-talker")
    }

    @Test func priorProblemsComeFromHistoryNewestFirstWithHowEachWasMet() {
        func entry(_ problem: String, _ kind: SessionKind, minutesAgo: Double, complete: Bool = true) -> SessionHistoryEntry {
            var record = SessionRecord(
                sessionID: UUID(), startedAt: Date(timeIntervalSinceNow: -minutesAgo * 60),
                problem: SessionProblem(id: problem, title: problem.capitalized, difficulty: .easy), isRandom: false,
                language: .python, durationMinutes: 45, strictness: .standard, mode: .text, interviewerName: "Sam",
                candidateName: nil, settings: OpenGrindSettings(), voiceUsed: nil)
            record.kind = kind
            let outcome = complete ? SessionOutcome(
                endedAt: Date(), endReason: .completed, elapsed: 60, lastPhase: .coding, overall: nil, reportError: nil,
                lastRun: nil, cost: .empty, latency: .empty) : nil
            return SessionHistoryEntry(id: UUID().uuidString, directory: URL(fileURLWithPath: "/tmp"), record: record, outcome: outcome)
        }
        #expect(entry("a", .learn, minutesAgo: 1).openLabel == "Open summary", "a lesson has no report")
        #expect(entry("a", .practice, minutesAgo: 1).openLabel == "Open attempt")
        #expect(entry("a", .interview, minutesAgo: 1).openLabel == "Open report")
        #expect(entry("a", .learn, minutesAgo: 1).lastLabel == "Last lesson")
        #expect(entry("a", .interview, minutesAgo: 1).lastLabel == "Last attempt")
        let history = [
            entry("stock", .interview, minutesAgo: 1), entry("coins", .practice, minutesAgo: 2), entry("stock", .learn, minutesAgo: 3),
            entry("rain", .interview, minutesAgo: 4, complete: false), entry("now", .learn, minutesAgo: 5),
            entry("stock", .practice, minutesAgo: 6),
        ]
        let prior = SessionStore.priorProblems(from: history, excluding: "now", topics: { $0 == "stock" ? ["arrays"] : [] })
        #expect(prior == [
            PriorProblem(title: "Stock", topics: ["arrays"], how: ["learned", "practiced", "interviewed"]),
            PriorProblem(title: "Coins", topics: [], how: ["practiced"]),
        ])
    }

    /// The summary's steps: a lesson keeps the board as each stage ends; an interview doesn't.
    @Test(.timeLimit(.minutes(10)))
    func aLessonKeepsTheBoardOfEachStageAndAnInterviewDoesNot() async throws {
        for kind in [SessionKind.learn, .interview] {
            let temp = TemporaryDirectory()
            let session = Self.session(Self.scripted(), root: temp.url, kind: kind)
            try await session.start()
            try await InterviewSessionTests.waitForTranscript(session, count: 1, speaker: .interviewer)
            let folder = SessionDirectory(url: try #require(await session.state.directory))
            await session.boardChanged(BoardSnapshot(png: Data([1]), width: 1, height: 1, elementCount: 1), scene: "{}")
            await session.boardChanged(BoardSnapshot(png: Data([2]), width: 1, height: 1, elementCount: 2), scene: "{}")
            _ = try await session.end(generateReport: false)
            if kind == .learn {
                #expect(Array(folder.readStageBoards().values) == [Data([2])], "the last picture of the stage, under one phase")
            } else {
                #expect(folder.readStageBoards().isEmpty && !FileManager.default.fileExists(atPath: folder.stageBoardsDirectory.path))
            }
        }
    }

    /// A picture settles once the board has been still for 2 s: drawn in the last seconds of a phase, it belongs to that phase.
    @Test func aPictureIsFiledUnderThePhaseItsLastStrokeWasIn() {
        let starts: [(at: Double, phase: Phase)] = [(0, .intro), (40, .approach), (100, .coding)]
        #expect(InterviewSession.phase(ofPictureSettledAt: 101, starts: starts) == .approach, "settled after Code began, drawn in Idea")
        #expect(InterviewSession.phase(ofPictureSettledAt: 103, starts: starts) == .coding)
        #expect(InterviewSession.phase(ofPictureSettledAt: 50, starts: starts) == .approach)
        #expect(InterviewSession.phase(ofPictureSettledAt: 1, starts: starts) == .intro, "before the first phase: the first")
        #expect(InterviewSession.phase(ofPictureSettledAt: 5, starts: []) == nil)
    }
}
