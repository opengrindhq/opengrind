import Foundation
import OpenGrindCore
import OpenGrindSession
import Testing
@testable import OpenGrindApp

/// The step bar's words, Run's wording, which button is filled, the "step is open" card and the kickoff's rows: rules over
/// `CodebaseProgress` and `CodebaseKickoffPlan`, tested without a room's views.
@MainActor
struct CodebaseStepsTests {
    /// The room's fixture question with an explain phase of `count` questions in front of its three test phases, each with the minutes
    /// a person would be told.
    static func question(asking count: Int = 3) -> CodebaseQuestion {
        var question = Codebase.question()
        question.phases.insert(
            CodebasePhase(id: "explain", title: "Explain the code", kind: .explain, brief: "Before you change anything, say what the code does now.\nThen more.",
                          minutes: ["on-your-own": 10, "code-reading": 10]), at: 0)
        for index in question.phases.indices where question.phases[index].id != "explain" { question.phases[index].minutes = ["on-your-own": 20] }
        question.explain = (1...count).map { CodebaseExplainQuestion(id: "q\($0)", phase: "explain", question: "Question \($0)?") }
        return question
    }

    /// Passes every test it is given, hidden and large ones too, so a run can open every phase and finish them.
    final class PassingRunner: CodeRunner {
        func availableLanguages() async -> [CodeLanguage] { [.python] }
        func run(code: String, language: CodeLanguage, dossier: ProblemDossier, tests: [TestCase]) async -> RunResult {
            let cases = tests.map { CaseResult(testID: $0.id, passed: true, visible: $0.visible, args: $0.args, expected: $0.expected, actual: $0.expected) }
            return RunResult(status: .passed, language: language, cases: cases, wallTimeMs: 3)
        }
    }

    nonisolated static func examples(_ phase: CodebasePhase) -> (passed: Int, total: Int) { (1, 3) }

    @Test func runSaysWhyItIsOffFromStepNumbersNotFromATitle() {
        let progress = CodebaseProgress(question: Self.question(), format: .onYourOwn)
        #expect(progress.runLockedReason == "Submit your 3 answers to open step 2 and Run.")
        #expect(progress.runLockedNote == "opens in step 2")
        let one = CodebaseProgress(question: Self.question(asking: 1), format: .onYourOwn)
        #expect(one.runLockedReason == "Submit your answer to open step 2 and Run.")
        #expect(!(progress.runLockedReason ?? "").contains("Fix the bugs"), "a phase's title reads as if the person's own answers needed fixing")
        #expect(CodebaseProgress(question: Codebase.question(), format: .onYourOwn).runLockedNote == nil, "with tests to run it says nothing")
    }

    @Test func theStepBarSaysWhatOpensEachLockedStep() throws {
        var progress = CodebaseProgress(question: Self.question(), format: .onYourOwn)
        var steps = progress.steps(answered: 1, examples: Self.examples)
        #expect(steps.map(\.state) == [.current, .locked, .locked, .locked])
        #expect(steps[0].progress == "1/3 answered", "an explain step counts the questions with text, saved or drafted")
        #expect(steps[1].opensWhen == "Opens when you submit your 3 answers. Then Run turns on.")
        #expect(steps[2].opensWhen == "Opens after step 2.", "only the newest locked step has a rule of its own")
        #expect(steps[3].opensWhen == "Opens after step 3.")
        #expect(steps[1].number == 2 && steps[1].title == "Fix the bugs")
        #expect(steps[1].progress == nil && steps[0].opensWhen == nil)
        // All three answers in: step 2 opens, step 1 is done, and a test step shows its examples.
        for id in ["q1", "q2", "q3"] { progress.answer(id, "An answer.") }
        steps = progress.steps(answered: 3, examples: Self.examples)
        #expect(steps.map(\.state) == [.done, .current, .locked, .locked])
        #expect(steps[1].progress == "1/3 examples")
        #expect(steps[2].opensWhen == "Opens when one Run passes every example of step 2.")
        #expect(steps[2].number == 3)
        #expect(progress.steps(answered: 3, testsWord: "tests", examples: Self.examples)[1].progress == "1/3 tests", "an app task's visible tests are files")
        #expect(progress.steps(answered: 3, examples: { _ in (0, 0) })[1].progress == nil, "a phase with no example says no count")
    }

    @Test func aScaleStepIsHeldByEveryTestARunJudges() throws {
        var question = Codebase.question()
        question.phases[0].kind = .scale
        let progress = CodebaseProgress(question: question, format: .inheritedProject)
        let steps = progress.steps(answered: 0, examples: Self.examples)
        #expect(steps[1].opensWhen == "Opens when one Run passes every test a Run judges in step 1.")
    }

    @Test func oneButtonIsFilledAndItIsTheNextThingToDo() async throws {
        let session = try CodebaseSession(question: Self.question(), format: .onYourOwn, language: .python, runner: PassingRunner(), clock: ManualClock())
        #expect(session.progress.nextAction == .submitAnswers, "the explain step's filled button is Submit, under its questions: Run and Finish aren't")
        #expect(!session.progress.nextAction.fillsRun && !session.progress.nextAction.fillsFinish)
        for id in ["q1", "q2", "q3"] { try session.answer(id, "An answer.") }
        #expect(session.progress.nextAction == .run && session.progress.nextAction.fillsRun && !session.progress.nextAction.fillsFinish)
        for _ in 0..<4 where !session.progress.isComplete { _ = await session.run() }
        #expect(session.progress.isComplete)
        #expect(session.progress.nextAction == .finish && session.progress.nextAction.fillsFinish && !session.progress.nextAction.fillsRun)
        let steps = session.progress.steps(answered: 3) { CodebaseProgress.examples(of: $0, in: session.question, run: session.lastRun) }
        #expect(steps.allSatisfy { $0.state == .done })
    }

    @Test func anAssessmentHasNoExplainStepSoRunIsFilledFromTheStart() throws {
        let progress = CodebaseProgress(question: Codebase.question(), format: .assessment)
        #expect(progress.nextAction == .run)
        #expect(progress.runLockedReason == nil)
    }

    @Test func examplesCountOnlyACompleteRunsPassedExamples() async throws {
        let session = try CodebaseSession(question: Codebase.question(), format: .onYourOwn, language: .python, runner: FailingHiddenRunner(), clock: ManualClock())
        let fix = try #require(session.question.phase("fix"))
        let before = CodebaseProgress.examples(of: fix, in: session.question, run: nil)
        #expect(before.passed == 0 && before.total == 1, "before a run: none of its one example")
        _ = await session.run()
        let after = CodebaseProgress.examples(of: fix, in: session.question, run: session.lastRun)
        #expect(after.passed == 1 && after.total == 1)
    }

    @Test func aBriefIsCutToItsFirstSentence() {
        #expect(CodebaseProgress.firstSentence("Customers have reported two wrong answers. \"Orders from the road\" and more.") == "Customers have reported two wrong answers.")
        #expect(CodebaseProgress.firstSentence("Make `zone_at` fast.\nThen more.") == "Make zone_at fast.")
        #expect(CodebaseProgress.firstSentence("No full stop here") == "No full stop here")
        #expect(CodebaseProgress.firstSentence("Is it **fast**? Check.") == "Is it fast?")
        #expect(CodebaseStepNotice.title(number: 2, phase: CodebasePhase(id: "fix", title: "Fix the answers", kind: .fix, brief: "")) == "Step 2 is open: Fix the answers")
    }

    @Test func theKickoffNamesEachStepAndWhatOpensTheNext() {
        let plan = CodebaseKickoffPlan.make(question: Self.question(), format: .onYourOwn, setting: .practice, minutes: 60)
        #expect(plan.eyebrow == "Your project")
        #expect(plan.title == "Four steps. Each one opens the next.")
        #expect(plan.rows.map(\.title) == ["Explain the code", "Fix the bugs", "Build it", "Scale it"])
        #expect(plan.rows[0].sentence == "Before you change anything, say what the code does now.", "the first sentence of the brief")
        #expect(plan.rows[0].opens == "Opens step 2 when you submit all three")
        #expect(plan.rows[1].opens == "Opens step 3 when one Run passes every example")
        #expect(plan.rows[2].opens == "Opens step 4 when one Run passes every example")
        #expect(plan.rows[3].opens == nil, "the last step opens nothing")
        #expect(plan.rows.map(\.minutes) == ["10 min", "20 min", "20 min", "20 min"])
        #expect(plan.finish == "Finish runs the hidden tests.")
        #expect(plan.finishMinutes == nil)
        #expect(plan.facts.isEmpty, "On your own has no assistant and no interviewer: no tile")
        #expect(plan.start == "Start step 1")
        // Fewer questions say it as it is; a step with no known pace shows no minutes.
        let two = CodebaseKickoffPlan.make(question: Self.question(asking: 2), format: .onYourOwn, setting: .practice, minutes: 60)
        #expect(two.rows[0].opens == "Opens step 2 when you submit both")
        #expect(CodebaseKickoffPlan.make(question: Self.question(asking: 1), format: .onYourOwn, setting: .practice, minutes: 60).rows[0].opens == "Opens step 2 when you submit your answer")
        let unpaced = CodebaseKickoffPlan.make(question: Codebase.question(), format: .inheritedProject, setting: .practice, minutes: 60)
        #expect(unpaced.rows.allSatisfy { $0.minutes == nil })
        #expect(unpaced.rows[1].opens == "Opens step 3 when one Run passes every example")
        #expect(CodebaseKickoffPlan.titleFor(steps: 2) == "Two steps. Each one opens the next.")
        #expect(CodebaseKickoffPlan.titleFor(steps: 1) == "One step, then you finish.")
    }

    @Test func theKickoffsFactTilesAreTrueOfThisRoomOnly() {
        let question = Self.question()
        let wrap: [String: Double] = ["explain": 10, "fix": 20, "build": 15, "scale": 10, "wrap-up": 5]
        // An Interview, aloud, with an open mic.
        let voice = CodebaseKickoffPlan.make(question: question, format: .codeReading, setting: .interview, minutes: 60, roundMinutes: wrap)
        #expect(voice.eyebrow == "Your round · 60 minutes")
        #expect(voice.facts == [
            .init(label: "Talking", text: "Open mic. Mute with ⌘M"),
            .init(label: "Assistant", text: "Reads the files. Can't edit them."),
            .init(label: "Sam sees", text: "Your edits, runs and prompts"),
        ])
        #expect(voice.finish == "Finish runs the hidden tests, and Sam writes your report.")
        #expect(voice.finishMinutes == "5 min")
        #expect(voice.rows.map(\.minutes) == ["10 min", "20 min", "15 min", "10 min"], "the round's own plan wins over a phase's pacing")
        #expect(voice.note?.hasPrefix("The clock is running.") == true)
        // Hold to talk, when a talk key is set; typing, when nobody listens.
        let hold = CodebaseKickoffPlan.make(question: question, format: .codeReading, setting: .interview, minutes: 60, holdKey: "right ⌥")
        #expect(hold.facts[0] == .init(label: "Talking", text: "Hold right ⌥ to talk. Mute with ⌘M"))
        let typed = CodebaseKickoffPlan.make(question: question, format: .codeReading, setting: .interview, minutes: 60, interviewerName: "Alex", talk: .typed)
        #expect(typed.facts[0] == .init(label: "Talking", text: "Type to the interviewer"))
        #expect(typed.facts[2].label == "Alex sees" && typed.finish.hasSuffix("Alex writes your report."))
        // On your own has no assistant: the interviewer's tile says only what it can see.
        let alone = CodebaseKickoffPlan.make(question: question, format: .onYourOwn, setting: .interview, minutes: 60)
        #expect(alone.facts.map(\.label) == ["Talking", "Sam sees"])
        #expect(alone.facts[1].text == "Your edits and runs")
        // A practice with the assistant has only its tile.
        let practice = CodebaseKickoffPlan.make(question: question, format: .inheritedProject, setting: .practice, minutes: 60)
        #expect(practice.facts == [.init(label: "Assistant", text: "Reads the files. Can't edit them.")])
        // The online assessment's card between the parts: hints only, "Submit" runs the hidden tests.
        let between = CodebaseKickoffPlan.make(question: Codebase.question(), format: .assessment, setting: .assessment, minutes: 60)
        #expect(between.eyebrow == "Assessment · 60 minutes")
        #expect(between.facts == [.init(label: "Assistant", text: "Hints only")])
        #expect(between.finish == "Submit runs the hidden tests.")
        #expect(between.start == "Start part 2" && between.note == nil)
    }

    @Test func theKickoffAfterTheRoundStartedIsDrawnFromTheStepBar() throws {
        var progress = CodebaseProgress(question: Self.question(), format: .onYourOwn)
        func plan(_ steps: [CodebaseStep], started: Bool = true) -> CodebaseKickoffPlan {
            CodebaseKickoffPlan.make(question: Self.question(), format: .onYourOwn, setting: .practice, minutes: 60, steps: steps, started: started)
        }
        // Closed once, nothing done yet: step 1 is the current step, the others locked with what opens them.
        let first = plan(progress.steps(answered: 1, examples: Self.examples))
        #expect(first.start == "Back to step 1")
        #expect(first.rows.map(\.state) == [.current, .locked, .locked, .locked])
        #expect(first.rows[0].progress == "1/3 answered" && first.rows[0].opens == nil)
        #expect(first.rows[1].opens == "Opens when you submit your 3 answers. Then Run turns on.")
        #expect(first.rows[2].opens == "Opens after step 2.")
        #expect(first.note == "Your files are as you left them.")
        // On step 2: step 1 is done (quiet, no line), step 2 is the current one with its count.
        for id in ["q1", "q2", "q3"] { progress.answer(id, "An answer.") }
        let second = plan(progress.steps(answered: 3, examples: Self.examples))
        #expect(second.start == "Back to step 2")
        #expect(second.rows.map(\.state) == [.done, .current, .locked, .locked])
        #expect(second.rows[0].opens == nil && second.rows[0].progress == nil)
        #expect(second.rows[1].progress == "1/3 examples")
        #expect(second.rows[2].opens == "Opens when one Run passes every example of step 2.")
        #expect(second.rows.map(\.title) == ["Explain the code", "Fix the bugs", "Build it", "Scale it"], "the rows are the same steps")
        // Every step done.
        let done = (1...4).map { CodebaseStep(id: "s\($0)", number: $0, title: "Step \($0)", state: .done) }
        #expect(CodebaseKickoffPlan.startWords(done) == "Back to the round")
        #expect(CodebaseKickoffPlan.startWords([]) == "Start step 1")
        // A card not yet closed, with no work, reads as it always did; an assessment's between card ignores the steps.
        let fresh = plan(progress.steps(answered: 3, examples: Self.examples), started: false)
        #expect(fresh.start == "Start step 1" && fresh.rows.map(\.state) == [.current, .open, .open, .open])
        #expect(fresh.rows[0].opens == "Opens step 2 when you submit all three" && fresh.note == "Plan, in the top row, shows this again.")
        let between = CodebaseKickoffPlan.make(
            question: Codebase.question(), format: .assessment, setting: .assessment, minutes: 60, steps: done, started: true)
        #expect(between.start == "Start part 2")
    }

    @Test func aRoomIsStartedOnceTheCardIsClosedOrAnyWorkIsDone() async throws {
        let session = try CodebaseSession(question: Self.question(), format: .onYourOwn, language: .python, runner: PassingRunner(), clock: ManualClock())
        let room = CodebaseRoom(session: session)
        #expect(!room.hasStarted, "a fresh room shows the plan as it always did")
        room.kickoffClosed = true
        #expect(room.hasStarted)
        let worked = CodebaseRoom(session: try CodebaseSession(question: Self.question(), format: .onYourOwn, language: .python, runner: PassingRunner(), clock: ManualClock()))
        for id in ["q1", "q2", "q3"] { try worked.session.answer(id, "An answer.") }
        #expect(worked.hasStarted, "step 2 is open")
    }

    @Test func aRoomCountsTheAnswersWithTextSavedOrDrafted() throws {
        let session = try CodebaseSession(question: Self.question(), format: .onYourOwn, language: .python, runner: PassingRunner(), clock: ManualClock())
        let room = CodebaseRoom(session: session)
        #expect(room.answeredCount == 0)
        room.setDraft("q1", "Typed, not saved.")
        room.setDraft("q2", "   \n")
        #expect(room.answeredCount == 1, "a draft with nothing in it isn't an answer")
        try session.answer("q3", "Saved.")
        #expect(room.answeredCount == 2)
        room.setDraft("q3", "")
        #expect(room.answeredCount == 1, "a saved answer cleared in its field has no text")
        #expect(room.steps[0].progress == "1/3 answered")
        #expect(!room.showsKickoff && room.openedStep == nil, "a room made in a test, the tour or by Back's restart opens on its work")
    }
}
