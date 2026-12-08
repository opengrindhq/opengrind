import Foundation
import Testing
@testable import OpenGrindCore

/// Help in an On your own Codebase room: the teacher joins at the room's work as it stands, holds each
/// bug's words and the later phases back as the Interview does, and climbs each bug's hint ladder one step at a time.
@Suite("Codebase help")
struct CodebaseHelpTests {
    static var dossier: ProblemDossier {
        var d = CodebaseInterviewTests.dossier
        d.codebaseRound?.format = .onYourOwn
        return d
    }

    static let failingRun = TestRunRecord(at: 240, code: "=== sheet.py ===\nstart\n", result: Fixtures.passingRun)

    static func seed(runs: [TestRunRecord] = [failingRun], open: [String] = ["fix"]) -> HelpSeed {
        let log = [
            CodebaseWorkLogLine(id: 1, at: 30_000, action: .open(file: "sheet.py")),
            CodebaseWorkLogLine(id: 2, at: 240_000, action: .run(phase: "fix", passed: 1, of: 2)),
        ]
        return HelpSeed(code: "=== sheet.py ===\nstart\n", runs: runs, openSeconds: 420, starter: "=== sheet.py ===\nstart\n",
                        codebase: .init(log: log, open: open))
    }

    /// A teacher whose every line is new, so the repetition guard drops none. The first line it says once help starts is the
    /// second of these, and so on: the ladder's tests word what the notes asked for after them.
    static let teacherLines = ["Your run fails the far example. What are you stuck on?", "What did that example expect back?",
                               "Follow it through the code that reads names.", "What does it do with each letter?",
                               "Is that the same letter you expected there?", "What would you change in that code?"]

    static func harness(_ seed: HelpSeed = seed(), dossier: ProblemDossier = dossier, lines: [String] = teacherLines) throws -> Harness {
        try Harness(mode: .text, durationMinutes: 60, starterCode: "=== sheet.py ===\nstart\n",
                    talkerFallback: { request in .text(lines[min(lines.count - 1, request.messages.count / 2)]) },
                    purpose: .help, dossier: dossier, help: seed)
    }

    @Test func theTeachersPromptHoldsNoBugNoLaterPhaseNoKeyAndTheSecondMentorsHasTheLadder() throws {
        var config = InterviewConfig(dossier: Self.dossier, durationMinutes: 60, mode: .text, strictness: .standard, purpose: .help)
        config.help = Self.seed()
        let talker = try TalkerPrompt(config: config).systemPrompt
        for held in ["column number", "ordering trick", "The letters lose a carry", "Work out only what changed", "Big sheets",
                     "REFERENCE_LINE", "CHAPTER_TEXT", "The far one", "Show them the files", "Ask what they would change next"] {
            #expect(!talker.contains(held), "the teacher's prompt holds \(held)")
        }
        #expect(talker.contains("Open for 7:00 before help was asked for.") && talker.contains("They had opened sheet.py."))
        #expect(talker.contains("never give the fix"))
        #expect(PromptLibrary.placeholders(in: talker).isEmpty)
        let thinker = try ThinkerSession(config: config).systemPrompt
        #expect(thinker.contains("column number") && thinker.contains("Big sheets") && thinker.contains("CHAPTER_TEXT"))
        #expect(thinker.contains("# The hint ladder"))
        // Only help in a Codebase room asks the notebook for the ladder.
        let schema = Notebook.schema(for: .codebase, ladder: true)
        #expect(schema["properties"]?["ladder"] != nil)
        #expect(Notebook.schema(for: .codebase)["properties"]?["ladder"] == nil)
    }

    @Test func itJoinsAtTheWorkWithTheRoomsOpenPhasesAndTheBugsItsRunsFound() async throws {
        let h = try Self.harness(Self.seed(runs: [TestRunRecord(at: 240, code: "x", result: Fixtures.allPassRun)], open: ["fix", "build"]))
        await h.engine.start()
        try await eventually("the first request") { !h.talkerRequests.isEmpty }
        #expect(await h.phase() == .coding)
        #expect(await h.engine.codebaseOpen == ["fix", "build"])
        #expect(await h.engine.codebaseFound == ["D1"])
        let state = h.talkerRequests[0].messages.last { $0.role == .system }?.text ?? ""
        #expect(state.contains("Work out only what changed") && !state.contains("Big sheets"))
        #expect(state.contains("The solution: not in this room"))
    }

    /// What the second mentor's notes said when each step was asked for: the teacher's next line is the one that gives it.
    static let asks = [1: "Have them follow it through the code that reads names.",
                       2: "Ask what the code does with each letter, whether it is the letter they expected, and what they would change in it.",
                       3: "Say what goes wrong there and ask what they would change."]
    static let said = "I read that code twice and still don't see it."

    /// Waits until the teacher has finished `count` lines.
    func teacherLine(_ h: Harness, _ count: Int) async throws {
        try await eventually("line \(count)") {
            await h.snapshot().transcript.filter { $0.speaker == .interviewer && $0.end != nil }.count >= count
        }
    }

    @Test func aBugsWordsUnlockOnlyAtTheTopOfItsLadderOneStepAtATime() async throws {
        let h = try Self.harness()
        await h.engine.start()
        try await eventually("the first line") { await h.snapshot().transcript.contains { $0.speaker == .interviewer && $0.end != nil } }
        let line = "So what does the column number come to there?"
        #expect(await h.engine.outputFilter.leaks(line, context: await h.engine.filterContext(directives: [])))
        // A jump is taken as one step.
        await h.engine.takeLadder([.init(bug: "D1", step: 3)], asked: Self.asks[1])
        #expect((await h.engine.codebaseLadder)["D1"].map(\.step) == 1)
        // No turn of theirs and no line of the teacher's since: the next step waits.
        await h.engine.takeLadder([.init(bug: "D1", step: 2)], asked: Self.asks[2])
        #expect((await h.engine.codebaseLadder)["D1"].map(\.step) == 1)
        for (n, step) in [(2, 2), (3, 3)] {
            await h.engine.candidateTyped(Self.said)
            try await teacherLine(h, n)
            await h.engine.takeLadder([.init(bug: "D1", step: step)], asked: Self.asks[step])
            #expect((await h.engine.codebaseLadder)["D1"].map(\.step) == step)
            let leaks = await h.engine.outputFilter.leaks(line, context: await h.engine.filterContext(directives: []))
            #expect(leaks == (step < 3), "step \(step)")
        }
        // A bug of a locked phase, or none planted, is ignored; the dossier's own words stay held.
        await h.engine.takeLadder([.init(bug: "Z9", step: 1)])
        #expect((await h.engine.codebaseLadder)["Z9"] == nil)
        #expect(await h.engine.outputFilter.leaks("Did you try the ordering trick?", context: await h.engine.filterContext(directives: [])))
    }

    @Test func twoShortRepliesDontClimbTheLadderButARunOrAnEditBetweenStepsDoes() async throws {
        let h = try Self.harness()
        await h.engine.start()
        try await eventually("the first line") { await h.snapshot().transcript.contains { $0.speaker == .interviewer && $0.end != nil } }
        func step() async -> Int? { (await h.engine.codebaseLadder)["D1"].map(\.step) }
        await h.engine.takeLadder([.init(bug: "D1", step: 1)], asked: Self.asks[1])
        #expect(await step() == 1)
        // "ok" and "yes" are not a try, whatever the teacher says in between.
        await h.engine.candidateTyped("ok")
        try await teacherLine(h, 2)
        await h.engine.takeLadder([.init(bug: "D1", step: 2)], asked: Self.asks[1])
        #expect(await step() == 1)
        await h.engine.candidateTyped("yes, go on")
        try await teacherLine(h, 3)
        await h.engine.takeLadder([.init(bug: "D1", step: 3)], asked: Self.asks[1])
        #expect(await step() == 1, "two short replies don't climb")
        // A run since the step is a try.
        await h.engine.codebaseRan(Fixtures.passingRun, dossier: Self.dossier, passedPhases: [])
        await h.engine.takeLadder([.init(bug: "D1", step: 2)], asked: Self.asks[2])
        #expect(await step() == 2)
        // An edit is one too, once the teacher has said a line since the step.
        await h.engine.candidateTyped("hm")
        try await teacherLine(h, 4)
        await h.engine.takeLadder([.init(bug: "D1", step: 3)], asked: Self.asks[3])
        #expect(await step() == 2, "no try since the run")
        await h.engine.codebaseWork(CodebaseWorkLogLine(id: 3, at: 300_000, action: .edit(file: "sheet.py", added: 2, removed: 1)))
        await h.engine.takeLadder([.init(bug: "D1", step: 3)], asked: Self.asks[3])
        #expect(await step() == 3)
    }

    @Test func aStepCountsOnlyWhenTheTeachersLineIsTheOneThatGaveIt() async throws {
        let h = try Self.harness(lines: ["Go on.", "Take your time with it.", "Sure, whenever you are ready.", "No rush at all here.",
                                          "Keep going, I am here.", "Whenever you like."])
        await h.engine.start()
        try await eventually("the first line") { await h.snapshot().transcript.contains { $0.speaker == .interviewer && $0.end != nil } }
        await h.engine.takeLadder([.init(bug: "D1", step: 1)], asked: Self.asks[1])
        // They tried hard, and the teacher said something else: the step stays.
        await h.engine.candidateTyped(Self.said)
        try await teacherLine(h, 2)
        await h.engine.codebaseWork(CodebaseWorkLogLine(id: 3, at: 300_000, action: .edit(file: "sheet.py", added: 2, removed: 1)))
        await h.engine.takeLadder([.init(bug: "D1", step: 2)], asked: Self.asks[2])
        #expect((await h.engine.codebaseLadder)["D1"].map(\.step) == 1)
    }

    @Test func oneBugClimbsAtATimeAndEachStepNeedsATryOfTheirsAndTheStepGivenByTheTeacher() async throws {
        var d = Self.dossier
        d.codebaseRound?.bugs.append(.init(id: "D2", reported: nil, what: "The range stops short.", tests: ["other"],
                                           neverReveal: ["far corner"], phase: "fix"))
        d.neverReveal.append("far corner")
        var seed = Self.seed()
        seed.runs = []
        let h = try Self.harness(seed, dossier: d)
        await h.engine.start()
        try await eventually("the first line") { await h.snapshot().transcript.contains { $0.speaker == .interviewer && $0.end != nil } }
        func step(_ bug: String) async -> Int? { (await h.engine.codebaseLadder)[bug].map(\.step) }
        // Both listed: only the first starts.
        await h.engine.takeLadder([.init(bug: "D1", step: 1), .init(bug: "D2", step: 1)], asked: Self.asks[1])
        do { let a = await step("D1"), b = await step("D2"); #expect(a == 1 && b == nil) }
        // The teacher's earlier lines don't count, and lines of its own alone aren't enough.
        await h.engine.takeLadder([.init(bug: "D1", step: 2)], asked: Self.asks[2])
        #expect(await step("D1") == 1)
        await h.engine.candidateTyped(Self.said)
        try await teacherLine(h, 2)
        await h.engine.takeLadder([.init(bug: "D1", step: 2), .init(bug: "D2", step: 1)], asked: Self.asks[2])
        do { let a = await step("D1"), b = await step("D2"); #expect(a == 2 && b == nil) }
        await h.engine.candidateTyped("I followed it through by hand and the letters look fine.")
        try await teacherLine(h, 3)
        await h.engine.takeLadder([.init(bug: "D1", step: 3)], asked: Self.asks[3])
        #expect(await step("D1") == 3)
        // D1 at the top: D2 may start, and its words are still held.
        await h.engine.takeLadder([.init(bug: "D2", step: 1)], asked: Self.asks[1])
        #expect(await step("D2") == 1)
        #expect(await h.engine.outputFilter.leaks("Check the far corner.", context: await h.engine.filterContext(directives: [])))
    }

    @Test func theSeedNoteNeverShowsAHiddenOrLargeTestsValues() throws {
        let run = RunResult(status: .failed, language: .python, cases: [
            CaseResult(testID: "fix-example", passed: false, visible: true, args: [1], expected: "one", actual: "uno"),
            CaseResult(testID: "fix-secret-edge", passed: false, visible: false, args: ["SECRET-INPUT"], expected: "SECRET-EXPECTED", actual: "SECRET-GOT"),
        ], wallTimeMs: 40)
        let shown = InterviewEngine.codebaseAnonymous(run, in: Self.dossierWithStages)
        var config = InterviewConfig(dossier: Self.dossier, durationMinutes: 60, mode: .text, strictness: .standard, purpose: .help)
        config.help = Self.seed(runs: [TestRunRecord(at: 60, code: "x", result: shown)])
        let note = try TalkerPrompt.codebaseAttemptNote(config)
        #expect(note.contains("fix-example") && note.contains("uno"))
        for secret in ["SECRET", "fix-secret-edge"] { #expect(!note.contains(secret), "\(secret)") }
    }

    static var dossierWithStages: ProblemDossier {
        var d = dossier
        d.tests = [TestCase(id: "fix-example", args: [1], expected: "one", visible: true, stage: "fix"),
                   TestCase(id: "fix-secret-edge", args: ["SECRET-INPUT"], expected: "SECRET-EXPECTED", visible: false, stage: "fix")]
        return d
    }

    @Test func aFailingRunInHelpIsAnsweredAndNoCloseIsPushed() async throws {
        let h = try Self.harness()
        await h.engine.start()
        try await eventually("the first line") { await h.snapshot().transcript.contains { $0.speaker == .interviewer && $0.end != nil } }
        await h.engine.codebaseRan(Fixtures.passingRun, dossier: Self.dossier, passedPhases: [])
        #expect(await h.engine.runReaction?.passed == false)
        #expect(!(await h.engine.pendingDirectives.contains(.codebaseAllPassed)))
        let text = Directive.ranTests(passed: false, yours: false, run: 1).text(for: .codebase)
        #expect(text.contains("Don't name the bug or the fix"))
    }
}
