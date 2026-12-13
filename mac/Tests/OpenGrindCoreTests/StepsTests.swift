import Foundation
import Testing
@testable import OpenGrindCore

/// A stepped Socratic lesson: a Socratic lesson on a question with a lesson outline goes by the walkthrough's steps. Each step
/// is framed, then its one deciding question is asked and the teacher waits; once it is answered, the rest of the step carries
/// on by itself (`StepsCarryOnTests`); the second mentor writes each step's question; the code step is the learner's own.
@Suite(.serialized) struct StepsTests {
    static let intro = "Hi, I'm Sam. We'll take this one step by step, and I'll ask you one question a step. Ready to start?"

    func harness(dossier: ProblemDossier = Fixtures.walkDossier, purpose: SessionPurpose = .learn, style: TeachingStyle? = .socratic,
                 thinker: Bool = false) throws -> Harness {
        try Harness(thinkerEnabled: thinker, purpose: purpose, dossier: dossier, teachingStyle: style)
    }

    /// Starts the lesson with its opening and these replies queued behind it, and waits until the opening was heard.
    func begin(_ h: Harness, _ replies: String...) async throws {
        h.talker.enqueue(Self.intro)
        for reply in replies { h.talker.enqueue(reply) }
        await h.engine.start()
        try await eventually("opening heard") { await h.engine.phase == .clarify }
    }

    /// The learner types a turn, and the reply to it is heard as interviewer line `line`.
    func answer(_ h: Harness, _ text: String, line: Int) async throws {
        await h.engine.candidateTyped(text)
        try await h.spokenLine(line)
        try await eventually("line \(line) heard") { await h.engine.utterance == nil && h.output!.lines.count >= line }
    }

    // MARK: Which lessons step

    @Test func aSocraticLessonOnAnOutlineGoesByItsSteps() async throws {
        func config(_ d: ProblemDossier, style: TeachingStyle? = .socratic, purpose: SessionPurpose = .learn) -> InterviewConfig {
            var c = InterviewConfig(dossier: d, purpose: purpose)
            c.teachingStyle = style
            return c
        }
        #expect(PromptName.steps(config(Fixtures.walkDossier)))
        #expect(PromptName.steps(config(Fixtures.walkDossier, style: nil)), "no style is Socratic")
        #expect(PromptName.steps(config(Fixtures.dossier)) && PromptName.steps(config(Fixtures.sqlWalkDossier))
                && PromptName.steps(config(Fixtures.buildWalkDossier)))
        #expect(!PromptName.steps(config(Fixtures.walkDossier, style: .walkthrough)), "a walkthrough walks")
        #expect(!PromptName.steps(config(Fixtures.walkDossier, purpose: .help)), "help keeps today's Socratic")
        #expect(!PromptName.steps(config(Fixtures.walkDossier, purpose: .interview)))
        #expect(!PromptName.steps(config(Fixtures.designDossier)) && !PromptName.steps(config(Fixtures.socraticDossier)),
                "no outline: today's Socratic")
        #expect(PromptName.speaker(config(Fixtures.walkDossier)) == .designLearnSteps)
        #expect(PromptName.speaker(config(Fixtures.dossier)) == .learnSteps)
        #expect(PromptName.speaker(config(Fixtures.sqlWalkDossier)) == .learnSteps)
        #expect(PromptName.speaker(config(Fixtures.buildWalkDossier)) == .buildLearnSteps)
        #expect(PromptName.watcher(config(Fixtures.walkDossier)) == .designLearnThinker, "the second mentor's own prompt, with a slot")

        let h = try harness()
        let (stepping, walking) = (await h.engine.stepping, await h.engine.walking)
        #expect(stepping && !walking)
        let s = await h.engine.settings
        #expect(s.outputFilter.maxSentences == 4 && s.outputFilter.maxWords == 60 && s.outputFilter.keepsClosingQuestion)
        #expect(s.outputFilter.longFormMaxSentences == 5 && s.outputFilter.longFormMaxWords == 85, "the recap's and a step opening's caps")
        #expect(s.outputFilter.shortAnswerMaxSentences == 3 && s.outputFilter.shortAnswerMaxWords == 55, "an answer to a short question")
        #expect(await (try harness(thinker: true)).engine.settings.thinkerSchedule.enabled, "the second mentor stays on")
        #expect(await !(try harness(dossier: Fixtures.designDossier)).engine.stepping)
        #expect(await !(try harness(purpose: .help, style: nil)).engine.stepping)
    }

    // MARK: The lesson

    @Test func theOpeningSaysHowTheStepsGoAndNothingCarriesOn() async throws {
        let h = try harness()
        try await begin(h)
        let opening = stateText(h.talkerRequests[0])
        #expect(opening.contains("asking them one question a step") && opening.contains("start it with [STEP 1]") && opening.contains("Don't ask whether they're ready."))
        #expect(opening.contains("Lesson: 5 steps, none started yet. Next: step 1, \"The question: who uses the system"))
        #expect(opening.contains("opened with [STEP 1] at the start of this reply, the opening."))
        let progress = try #require(await h.snapshot().lesson)
        #expect(progress.asks && !progress.waitingForGoOn && progress.titles.count == 5)
        await h.engine.goOn()
        try await h.advance(by: 20)
        #expect(h.talker.requestCount == 1, "no carry-on and no Go on: it waits for the learner")
    }

    @Test func theOpeningOpensStepOneAndWaitsOnItsQuestion() async throws {
        let h = try harness()
        h.talker.enqueue("[STEP 1] Hi, I'm Sam. We'll take this one step by step. Shoppers read their carts. What must it do first?")
        await h.engine.start()
        try await eventually("opening heard, on step 1") { let w = await h.engine.walk; let u = await h.engine.utterance; return w?.current == 0 && u == nil }
        #expect(await h.snapshot().problemRevealed)
        let w = await h.engine.walk
        #expect(w?.askedIn == 0 && w?.answeredIn == nil, "the opening asked step 1's question")
        try await h.advance(by: 20)
        #expect(h.talker.requestCount == 1, "step 1's question waits for the learner")
    }

    @Test func aStepIsFramedThenItsQuestionIsAskedAndAnswered() async throws {
        let h = try harness()
        try await begin(h, "[STEP 1] Here's who uses it: shoppers, a million a day. What must it do for them first?",
                        "Yes. They read far more than they write. So the reads come first.")
        try await answer(h, "Yes, ready.", line: 2)
        try await eventually("on step 1") { await h.snapshot().lesson?.current == 0 }
        var w = await h.engine.walk
        #expect(w?.askedIn == 0 && w?.answeredIn == nil)
        #expect(try #require(await h.engine.lessonLine()).contains("Its deciding question: asked. Their next words are their answer"))
        try await answer(h, "Show them their cart.", line: 3)
        w = await h.engine.walk
        #expect(w?.answeredIn == 0)
        let asked = stateText(h.talkerRequests[2])
        #expect(asked.contains("Its deciding question: asked and answered. Explain the rest of the step"))
        #expect(asked.contains("Next: step 2, \"What must it do?\", opened with [STEP 2] once this step's goal is met."))
        #expect(!asked.contains("check-in") && !asked.contains("Any questions so far"))
        #expect(await h.phase() == .approach, "the stage follows the step")
        try await h.advance(by: 20)
        #expect(h.talker.requestCount >= 4 && stateText(h.talkerRequests[3]).contains("Carry on the lesson"),
                "once answered, the rest of the step carries on by itself")
    }

    @Test func aStepThatOpensFreshAsksItsQuestionAgain() async throws {
        let h = try harness()
        try await begin(h, "[STEP 1] Shoppers read their carts. What must it do first?", "Yes, show the cart.",
                        "[STEP 2] Now what it must store. Which two things does it keep?")
        try await answer(h, "Ready.", line: 2)
        try await answer(h, "Show the cart.", line: 3)
        var w = await h.engine.walk
        #expect(w?.answeredIn == 0)
        try await h.advance(by: 5)
        try await h.spokenLine(4)
        try await eventually("on step 2") { await h.snapshot().lesson?.current == 1 }
        w = await h.engine.walk
        #expect(w?.askedIn == 1 && w?.answeredIn == nil, "a new step's question is not answered yet")
    }

    @Test func aPickedStepGoesThere() async throws {
        let h = try harness()
        try await begin(h)
        h.talker.enqueue("[STEP 3] Let's go to reads. Where does a read go first?")
        await h.engine.pickStep(3)
        try await eventually("asked") { h.talker.requests.contains { stateText($0).contains("They picked step 3") } }
        try await eventually("there") { await h.snapshot().lesson?.current == 2 }
        try await eventually("its question asked") { await h.engine.walk?.askedIn == 2 }
    }

    @Test func aMoveTagIsRefusedWhileOnTheSteps() async throws {
        let h = try harness()
        try await begin(h, "[TO_DESIGN] Let's draw it.", "[STEP 1] Shoppers read their carts.")
        await h.engine.candidateTyped("Ready.")
        try await eventually("asked again") { h.talker.requestCount >= 3 }
        #expect(stateText(h.talkerRequests[2]).contains("a walkthrough moves by its steps")
                || stateText(h.talkerRequests[2]).contains("Don't use that tag now"))
    }

    // MARK: The second mentor

    @Test func theSecondMentorIsToldTheStepAndRunsWhenOneOpens() async throws {
        let h = try harness(thinker: true)
        try await begin(h, "[STEP 1] Here's who uses it: shoppers, a million a day.")
        try await answer(h, "Ready.", line: 2)
        try await h.advance(by: 30)
        let runs = h.thinker.requests.map { $0.messages.map(\.text).joined(separator: "\n") }
        let opened = try #require(runs.last { $0.contains("stepOpened") }, "a run for the step that opened")
        #expect(opened.contains("Lesson: 5 steps, on step 1, \"The question: who uses the system"))
        #expect(opened.contains("Its deciding question: not asked yet.") && opened.contains("Next: step 2, \"What must it do?\""))
        let prompt = try ThinkerSession(config: h.engine.config).systemPrompt
        #expect(prompt.contains("the first playbook line is always the deciding question"))
        #expect(!(try ThinkerSession(config: InterviewConfig(dossier: Fixtures.designDossier, purpose: .learn)).systemPrompt
            .contains("deciding question")), "today's Socratic mentor has no such line")
    }

    // MARK: The code step

    @Test func theCodeStepIsTheirsAtOnceWithNoSolutionShown() async throws {
        let h = try harness(dossier: Fixtures.codingWalkDossier)
        let outline = try #require(LessonOutline(dossier: Fixtures.codingWalkDossier))
        let codeStep = try #require(outline.codeStep)
        try await begin(h, "[STEP \(codeStep)] A tempting idea: compare neighbours. Why does it fail?",
                        "[STEP \(codeStep + 1)] Now it's yours to write. The starter code is in your editor.")
        try await answer(h, "Ready.", line: 2)
        let before = try #require(await h.engine.lessonLine())
        #expect(!before.contains("def has_pair_with_gap") && !before.contains("The solution"), "no listing before the code step")
        #expect(before.contains("Next: step \(codeStep + 1), the code, which they write themselves"))
        #expect(await h.snapshot().lesson?.codeStep == nil, "the room has no solution to put up")
        #expect(await h.engine.solutionCode(in: .python) == nil)
        try await answer(h, "It misses pairs that aren't neighbours.", line: 3)
        try await eventually("their turn") { await h.snapshot().lesson?.yourTurn == true }
        let (phase, stepping) = (await h.phase(), await h.engine.stepping)
        #expect(phase == .coding && !stepping)
        await h.engine.showSolution(language: .python)
        #expect(await h.snapshot().lesson?.codeShown == nil)
        await h.engine.codeChanged("def has_pair_with_gap(nums, k):\n    return False\n")
        let code = await h.engine.code
        #expect(code.contains("return False"), "their code counts")
        let line = try #require(await h.engine.lessonLine())
        #expect(line.hasPrefix("Lesson: the code step, their turn. They write it themselves"))
        #expect(line.contains("the lesson's last steps come as the later stages: Cost and edge cases, A variant."))
    }

    @Test func aBuildLessonsCodeStepIsTheBuildStage() async throws {
        let h = try harness(dossier: Fixtures.buildWalkDossier)
        let stage = await h.engine.buildStage
        #expect(stage == "lend", "every stage open, as a walkthrough's")
        let outline = try #require(LessonOutline(dossier: Fixtures.buildWalkDossier))
        let code = try #require(outline.codeStep)
        try await begin(h, "[STEP \(code + 1)] Now it's yours to build. The starter is in your editor.")
        try await answer(h, "Ready.", line: 2)
        try await eventually("their turn") { await h.snapshot().lesson?.yourTurn == true }
        #expect(await h.phase() == .coding)
        #expect(try #require(await h.engine.lessonLine()).contains("They build it themselves"))
    }

    // MARK: Prompts

    @Test func theTeachersPromptGoesStepByStepWithOneQuestionEach() throws {
        for (dossier, language, opening) in [
            (PromptSnapshotTests.walkDossier(Fixtures.designDossier), CodeLanguage.python, "one system design question"),
            (Fixtures.codingWalkDossier, .python, "one coding problem"), (Fixtures.sqlWalkDossier, .sql, "one coding problem"),
            (Fixtures.buildWalkDossier, .python, "one low-level design problem"),
        ] {
            var config = InterviewConfig(dossier: dossier, language: language, interviewerName: "Sam", candidateName: "Ada", purpose: .learn)
            config.teachingStyle = .socratic
            let p = try TalkerPrompt(config: config).systemPrompt
            #expect(p.contains(opening))
            #expect(p.contains("This is a lesson that goes step by step") && p.contains("# Each step"))
            #expect(p.contains("- The deciding question.") && p.contains("A right answer that isn't the one in your notes is right."))
            #expect(p.contains("[STEP n]") && p.contains("Open step n with [STEP n]"), "the outline, numbered for its tags")
            #expect(!p.contains("Go on") || !p.contains("press Go on"), "no Go on")
            #expect(!p.contains("[YOUR_TURN]") && !p.contains("[CODE "), "no solution walked")
            #expect(!p.contains("carries on with your next stretch by itself"))
            #expect(PromptLibrary.placeholders(in: p).isEmpty)
            if !dossier.isDesign { #expect(p.contains("# The code step") && p.contains("Nothing of the")) }
        }
    }

    @Test func theSummaryOfASteppedLessonSaysWhatEachStepSettled() throws {
        func request(_ dossier: ProblemDossier, style: TeachingStyle?) throws -> ChatRequest {
            var config = InterviewConfig(dossier: dossier, language: .python, purpose: .learn)
            config.teachingStyle = style
            return try LearnSummaryGenerator().request(for: ReportInput(
                config: config, transcript: [], codeTimeline: [], testRuns: [], evidence: [], finalNotebook: nil, phaseTimeline: [],
                hintLevelGiven: 0, endReason: .completed, elapsed: 900))
        }
        for dossier in [PromptSnapshotTests.walkDossier(Fixtures.designDossier), Fixtures.codingWalkDossier, Fixtures.buildWalkDossier] {
            let steps = try request(dossier, style: .socratic)
            #expect(steps.jsonSchema == LearnSummary.walkSchema, "covered and questions, as a walkthrough's")
            #expect(steps.system[0].text.contains("after a step-by-step lesson") && steps.system[0].text.contains("one deciding question"))
            #expect(PromptLibrary.placeholders(in: steps.system[0].text).isEmpty)
        }
        #expect(try request(Fixtures.socraticDossier, style: .socratic).jsonSchema == LearnSummary.schema, "no outline: today's")
    }
}
