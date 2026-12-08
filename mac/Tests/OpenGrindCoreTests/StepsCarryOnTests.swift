import Foundation
import Testing
@testable import OpenGrindCore

/// A stepped lesson's carry-on: it waits while a step's deciding question waits for their answer, and once it is answered (or
/// told, or the step has none) the rest of the step carries on as a walkthrough's stretches do, stopping for their words; the
/// next step waits again. Also what a step opening does to the lost switch and the backstop, and the question test in the
/// stepped prompts.
@Suite(.serialized) struct StepsCarryOnTests {
    static let intro = "Hi, I'm Sam. We'll take this one step by step, and I'll ask you one question a step. Ready to start?"

    /// Distinct explaining stretches for every carry-on past the queue, so the repetition guard keeps them; [WAIT] otherwise.
    final class Stretches: @unchecked Sendable {
        private let lock = NSLock()
        private var said = 0
        func reply(_ request: ChatRequest) -> ScriptedChatModel.Reply {
            guard stateText(request).contains("Carry on the lesson") else { return .text("[WAIT]") }
            lock.lock()
            defer { lock.unlock() }
            said += 1
            return .text("Here is stretch number \(said) of the step.")
        }
    }

    func harness(mode: IOMode = .voice, dossier: ProblemDossier = Fixtures.walkDossier, lost: Bool = false,
                 stretches: Stretches? = nil) throws -> Harness {
        let fallback: (@Sendable (ChatRequest) -> ScriptedChatModel.Reply)? = stretches.map { s in { @Sendable r in s.reply(r) } }
        return try Harness(mode: mode, talkerFallback: fallback, purpose: .learn, dossier: dossier, teachingStyle: .socratic,
                           lost: lost)
    }

    /// A typed turn and the reply to it, finished, with no voice to wait for.
    func typed(_ h: Harness, _ text: String, reply: String) async throws {
        h.talker.enqueue(reply)
        let before = h.talker.requests.filter { !stateText($0).contains("Carry on the lesson") }.count
        await h.engine.candidateTyped(text)
        try await eventually("the reply to \(text)") {
            h.talker.requests.filter { !stateText($0).contains("Carry on the lesson") }.count > before
                && h.replyRecords.contains { $0.raw.contains(reply) }
        }
        try await eventually("said") { await h.engine.run.map(\.isEarlyCarryOn) ?? true }
    }

    func said(_ h: Harness) async -> [String] {
        await h.snapshot().transcript.filter { $0.speaker == .interviewer }.map(\.text)
    }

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

    func carryOns(_ h: Harness) -> Int { h.replyRecords.filter { $0.trigger == "carryOn" }.count }

    // MARK: Carrying on

    @Test func theDecidingQuestionWaitsThenTheRestOfTheStepCarriesOnAndTheNextStepWaitsAgain() async throws {
        let h = try harness()
        try await begin(h, "[STEP 1] Shoppers read their carts. What must it do first?", "Yes. It shows the cart first.",
                        "Looks beat buys ten to one.", "[STEP 2] Now what it keeps. Which two things does it store?")
        try await answer(h, "Ready.", line: 2)
        let (waits, carrying) = (await h.engine.stepCarriesOn, await h.engine.carryingOn)
        #expect(!waits && !carrying, "the question waits")
        try await h.advance(by: 20)
        #expect(h.talker.requestCount == 2 && h.output!.lines.count == 2, "no carry-on while the question waits")

        try await answer(h, "Show the cart.", line: 3)
        let (carries, walking) = (await h.engine.stepCarriesOn, await h.engine.walking)
        #expect(carries && !walking, "carries on, as a stepped lesson")
        try await h.advance(by: 4)
        #expect(try await h.spokenLine(4).contains("Looks beat buys"))
        #expect(carryOns(h) >= 1)
        let carryOn = try #require(h.talkerRequests.first { stateText($0).contains("Carry on the lesson") })
        #expect(stateText(carryOn).contains("The lesson now carries on by itself"))
        let progress = try #require(await h.snapshot().lesson)
        #expect(progress.asks && !progress.waitingForGoOn, "no Go on")

        try await h.advance(by: 4)
        try await h.spokenLine(5)
        try await eventually("on step 2") { await h.snapshot().lesson?.current == 1 }
        let w = await h.engine.walk
        #expect(w?.askedIn == 1 && w?.answeredIn == nil)
        #expect(await !h.engine.stepCarriesOn)
        let asked = h.talker.requestCount
        try await h.advance(by: 20)
        #expect(h.talker.requestCount == asked && h.output!.lines.count == 5, "the next step waits for its answer")
    }

    @Test func aStepOpenedWithoutItsQuestionCarriesOnToIt() async throws {
        let h = try harness()
        try await begin(h, "[STEP 1] Here's who uses it: shoppers, a million a day.", "So what must it do for them first?")
        try await answer(h, "Ready.", line: 2)
        #expect(await h.engine.stepCarriesOn, "not asked yet: the frame carries on")
        try await h.advance(by: 4)
        #expect(try await h.spokenLine(3).contains("what must it do for them first?"), "a stretch may end on the step's own question")
        #expect(await h.engine.walk?.askedIn == 0)
        #expect(await !h.engine.stepCarriesOn)
    }

    @Test func aStretchOfTheExplanationAsksNothing() async throws {
        let h = try harness()
        try await begin(h, "[STEP 1] Shoppers read their carts. What must it do first?", "Yes. It shows the cart first.",
                        "Looks beat buys ten to one. Does that make sense?")
        try await answer(h, "Ready.", line: 2)
        try await answer(h, "Show the cart.", line: 3)
        try await h.advance(by: 4)
        let line = try await h.spokenLine(4)
        #expect(line.contains("Looks beat buys") && !line.contains("make sense"))
        #expect(guardNotes(h).contains { $0.contains("a stretch ended on a question and it wasn't said") })
    }

    @Test func theirWordsStopTheCarryOnAndItGoesOnAfterTheAnswer() async throws {
        let stretches = Stretches()
        let h = try harness(stretches: stretches)
        try await begin(h, "[STEP 1] Shoppers read their carts. What must it do first?", "Yes. It shows the cart first.")
        try await answer(h, "Ready.", line: 2)
        try await answer(h, "Show the cart.", line: 3)
        try await h.advance(by: 4)
        #expect(try await h.spokenLine(4).contains("stretch number"))
        h.talker.enqueue("Because people look far more often than they buy.")
        try await answer(h, "Why do reads come first?", line: 5)
        #expect(h.output!.lines[4].text.contains("people look far more"))
        let before = carryOns(h)
        try await h.advance(by: 4)
        try await h.spokenLine(6)
        #expect(carryOns(h) > before, "it carries on again after answering them")
        #expect(h.output!.lines[5].text.contains("stretch number"))
    }

    @Test func anOkayInTheExplanationIsListening() async throws {
        let stretches = Stretches()
        let h = try harness(stretches: stretches)
        try await begin(h, "[STEP 1] Shoppers read their carts. What must it do first?", "Yes. It shows the cart first.")
        try await answer(h, "Ready.", line: 2)
        try await answer(h, "Show the cart.", line: 3)
        try await h.say("Okay.", score: 0.95, speakingFor: 0.5)
        try await h.advance(by: 4)
        #expect(try await h.spokenLine(4).contains("stretch number"))
        #expect(!h.replyRecords.contains { $0.trigger == "candidateTurn" }, "no reply to the okay itself")
    }

    @Test func aFollowUpWaitsForItsAnswer() async throws {
        let h = try harness()
        try await begin(h, "[STEP 1] Shoppers read their carts. What must it do first?",
                        "Partly: it shows the cart. And when they add an item?", "Yes, it saves it.", "Saves are rare.")
        try await answer(h, "Ready.", line: 2)
        try await answer(h, "Show the cart.", line: 3)
        var w = await h.engine.walk
        #expect(w?.askedIn == 0 && w?.answeredIn == nil, "the follow-up waits")
        let asked = h.talker.requestCount
        try await h.advance(by: 20)
        #expect(h.talker.requestCount == asked)
        try await answer(h, "It saves it.", line: 4)
        w = await h.engine.walk
        #expect(w?.answeredIn == 0)
        try await h.advance(by: 4)
        #expect(try await h.spokenLine(5).contains("Saves are rare"))
    }

    // MARK: The lost switch

    @Test func aSilenceNudgeThatTellsTheAnswerCountsAsToldAndTheExplanationCarriesOn() async throws {
        let stretches = Stretches()
        let h = try harness(lost: true, stretches: stretches)
        try await begin(h, "[STEP 1] Shoppers read their carts. What must it do first?",
                        "It shows them their cart first, since that's what they came for.")
        try await answer(h, "Ready.", line: 2)
        let asked = h.talker.requestCount
        try await h.advance(by: 90, step: 1)
        try await eventually("the nudge") { h.talker.requestCount >= asked + 1 }
        #expect(stateText(h.talkerRequests[asked]).contains("answer it yourself"), "the first nudge gives the answer")
        try await h.spokenLine(3)
        #expect(await h.engine.walk?.answeredIn == 0, "told")
        #expect(await h.engine.stepCarriesOn)
        try await h.advance(by: 8)
        #expect(try await h.spokenLine(4).contains("stretch number"), "the explanation carries on by itself")
        try await h.advance(by: 30, step: 1)
        #expect(carryOns(h) >= 2)
        #expect(h.sink.events.filter { if case .nudge = $0.kind { true } else { false } }.count == 1,
                "no silence nudge in the explanation, and no hold")
        #expect(!guardNotes(h).contains { $0.contains("the lesson holds") })
    }

    @Test func aFollowUpsSilenceStillHolds() async throws {
        let h = try harness(lost: true)
        try await begin(h, "[STEP 1] Shoppers read their carts. What must it do first?",
                        "Partly: it shows the cart. And when they add an item?", "When they add an item, it saves it.")
        try await answer(h, "Ready.", line: 2)
        try await answer(h, "Show the cart.", line: 3)
        let asked = h.talker.requestCount
        try await h.advance(by: 90, step: 1)
        try await eventually("the nudge") { h.talker.requestCount == asked + 1 }
        #expect(stateText(h.talkerRequests[asked]).contains("answer it yourself"))
        try await h.spokenLine(4)
        #expect(await !h.engine.stepCarriesOn, "a follow-up told by the nudge still waits for them")
        try await h.advance(by: 200, step: 2)
        #expect(h.talker.requestCount == asked + 1, "a second long silence holds")
        #expect(guardNotes(h).contains { $0.contains("the lesson holds") })
    }

    @Test func aStepsQuestionAndItsFollowUpDontCountForTheBackstop() async throws {
        let h = try harness(lost: true)
        try await begin(h, "[STEP 1] Shoppers read their carts. What must it do first?", "Partly. And when they add an item?",
                        "Right. And when they pay?")
        try await answer(h, "Ready.", line: 2)
        var lost = await h.engine.lost
        #expect(lost.exemptQuestions == 1 && lost.questionsInARow == 0, "the step's question is exempt")
        try await answer(h, "Show the cart.", line: 3)
        lost = await h.engine.lost
        #expect(lost.exemptQuestions == 0 && lost.questionsInARow == 0, "so is its one follow-up")
        try await answer(h, "Save it.", line: 4)
        #expect(await h.engine.lost.questionsInARow == 1, "a third question counts")
    }

    @Test func aStepOpeningTurnsTheSwitchOffAndItsSignsStartAgain() async throws {
        let h = try harness(lost: true)
        try await begin(h, "[STEP 1] Shoppers read their carts. What must it do first?",
                        "What it shows first. So what must it do first?",
                        "[STEP 2] Now what it keeps. Which two things does it store?")
        try await answer(h, "Ready.", line: 2)
        try await answer(h, "Wait, what do you mean?", line: 3)
        await h.engine.candidateTyped("I don't know.")
        #expect(await h.engine.lost.on, "two signs in the step")
        try await h.spokenLine(4)
        #expect(!h.output!.lines[3].text.contains("Which two things"), "a question while lost isn't said")
        try await eventually("on step 2") { await h.engine.walk?.current == 1 }
        let lost = await h.engine.lost
        #expect(!lost.on && lost.signals.isEmpty && lost.scope == "step 2")
        #expect(lost.exemptQuestions == Self.exempt)
        let switches = h.sink.events.compactMap { if case .lostSwitch(let on, _) = $0.kind { on } else { nil } }
        #expect(switches == [true, false])
    }

    /// The step's question was cut while they were lost, so none is spent of the new step's two.
    static let exempt = InterviewEngine.questionsExemptAStep

    // MARK: Review fixes

    @Test func readRepliesCarryOnOnceTheLineHasBeenRead() async throws {
        let stretches = Stretches()
        let h = try harness(mode: .text, stretches: stretches)
        try await begin(h)
        try await typed(h, "Ready.", reply: "[STEP 1] Shoppers read their carts. What must it do first?")
        try await typed(h, "Show the cart.", reply: "Yes. It shows the cart first, because shoppers look far more often than they buy.")
        #expect(await h.engine.stepCarriesOn)
        let words = Double("Yes. It shows the cart first, because shoppers look far more often than they buy.".spokenWords.count)
        let reading = words / EngineSettings().silence.readingWordsPerSecond
        try await h.advance(by: 3 + reading - 1, step: 0.5)
        #expect(await !(said(h).last ?? "").contains("stretch number"), "not before the line was read")
        try await h.advance(by: 3, step: 0.5)
        try await eventually("carried on") { await (said(h).last ?? "").contains("stretch number") }
        #expect(await h.snapshot().lesson?.waitingForGoOn == false, "no Go on")
    }

    @Test func aQuestionAThinkingRequestOrAnOkayIsNoAnswer() async throws {
        let h = try harness(stretches: Stretches())
        try await begin(h, "[STEP 1] Shoppers read their carts. What must it do first?")
        try await answer(h, "Ready.", line: 2)
        h.talker.enqueue("A cart is what they mean to buy. So what must it do first?")
        try await answer(h, "What is a cart here, exactly?", line: 3)
        #expect(await h.engine.walk?.answeredIn == nil, "a question to the teacher")
        h.talker.enqueue("Sure, take your time.")
        try await answer(h, "Hold on, let me think.", line: 4)
        #expect(await h.engine.walk?.answeredIn == nil, "time to think")
        await h.engine.candidateTyped("Okay.")
        try await h.advance(by: 1)
        #expect(await h.engine.walk?.answeredIn == nil, "a listening okay")
    }

    @Test func aStepPastTwiceItsShareIsToldToCloseAndOpenTheNext() async throws {
        let h = try harness(stretches: Stretches())
        try await begin(h, "[STEP 1] Shoppers read their carts. What must it do first?", "Yes. It shows the cart first.")
        try await answer(h, "Ready.", line: 2)
        try await answer(h, "Show the cart.", line: 3)
        #expect(await !h.engine.stepOverrun)
        #expect(!h.talkerRequests.contains { stateText($0).contains("run past twice its time") })
        var waited = 0
        while await !h.engine.stepOverrun, waited < 80 {
            try await h.advance(by: 15)
            waited += 1
        }
        #expect(await h.engine.stepOverrun, "the step ran past twice its share")
        try await eventually("said") { await h.engine.utterance == nil }
        try await typed(h, "Wait, why does the cart come before the price?", reply: "Because it's what they open. [STEP 2] Now what it keeps.")
        let answered = try #require(h.talkerRequests.last { !stateText($0).contains("Carry on the lesson") })
        #expect(stateText(answered).contains("This step has run past twice its time"), "their side question gets the order to close the step")
    }

    @Test func theEarlyCarryOnKeepsTheLostSwitchsDirectives() async throws {
        let h = try harness(lost: true, stretches: Stretches())
        try await begin(h, "[STEP 1] Shoppers read their carts. What must it do first?")
        try await answer(h, "Ready.", line: 2)
        h.talker.enqueue("That's fine. It shows the cart.")
        try await answer(h, "I don't know.", line: 3)
        h.talker.enqueue("Let's go slowly. The cart comes first.")
        try await answer(h, "I'm lost.", line: 4)
        #expect(await h.engine.lost.on)
        try await h.advance(by: 4)
        #expect(try await h.spokenLine(5).contains("stretch number"))
        #expect(!guardNotes(h).contains { $0.contains("the lesson changed while the next stretch waited") })
        let carry = try #require(h.talkerRequests.last { stateText($0).contains("Carry on the lesson") })
        #expect(stateText(carry).contains("They are lost"))
    }

    @Test func yourTurnCountsLostSignsByTheStage() async throws {
        let h = try harness(dossier: Fixtures.codingWalkDossier, lost: true)
        let code = try #require(LessonOutline(dossier: Fixtures.codingWalkDossier)?.codeStep)
        try await begin(h, "[STEP \(code)] A tempting idea: compare neighbours. Why does it fail?",
                        "[STEP \(code + 1)] Now it's yours to write. The starter code is in your editor.")
        try await answer(h, "Ready.", line: 2)
        #expect(await h.engine.lostScope == "step \(code)")
        try await answer(h, "It misses pairs that aren't neighbours.", line: 3)
        try await eventually("their turn") { await h.snapshot().lesson?.yourTurn == true }
        let (scope, unit) = (await h.engine.lostScope, await h.engine.lostUnit)
        #expect(scope == Phase.coding.rawValue && unit == "stage")
    }

    @Test func eachQuestionHasItsOwnWaitAndFirstNudge() async throws {
        let h = try harness(lost: true, stretches: Stretches())
        try await begin(h, "[STEP 1] Shoppers read their carts. What must it do first?",
                        "It shows them their cart first, since that's what they came for.",
                        "[STEP 2] Now what it keeps. Which two things does it store?")
        try await answer(h, "Ready.", line: 2)
        try await h.advance(by: 80, step: 1)
        try await eventually("the nudge") { h.talker.requestCount >= 3 }
        try await h.spokenLine(3)
        #expect(await h.engine.lost.wait?.answered == true)
        try await h.advance(by: 4)
        try await h.spokenLine(4)
        try await eventually("on step 2") { await h.engine.walk?.current == 1 }
        #expect(await h.engine.lost.wait?.answered == false, "a new question, a new wait")
        let asked = h.talker.requestCount
        try await h.advance(by: 90, step: 1)
        try await eventually("its own nudge") { h.talker.requestCount > asked }
        #expect(stateText(h.talkerRequests[asked]).contains("answer it yourself"), "its first nudge tells too")
    }

    @Test func askedTwiceToBeTaughtTheStepHasNoQuestion() async throws {
        let h = try harness(lost: true, stretches: Stretches())
        try await begin(h)
        try await typed(h, "Just teach me, please.", reply: "Sure.")
        try await typed(h, "Stop asking me questions.", reply: "[STEP 1] Shoppers read their carts.")
        try await eventually("on step 1") { await h.engine.walk?.current == 0 }
        let line = try #require(await h.engine.lessonLine())
        #expect(line.contains("Its deciding question: none."), "\(line)")
    }

    @Test func aQuestionLaterInTheExplanationIsNoFollowUp() async throws {
        let h = try harness(stretches: Stretches())
        try await begin(h, "[STEP 1] Shoppers read their carts. What must it do first?", "Yes. It shows the cart first.")
        try await answer(h, "Ready.", line: 2)
        try await answer(h, "Show the cart.", line: 3)
        h.talker.enqueue("Because they look first. Want to see an example?")
        try await answer(h, "Why the cart first?", line: 4)
        let w = await h.engine.walk
        #expect(w?.answeredIn == 0 && w?.followUpWaits == false)
        #expect(await h.engine.stepCarriesOn)
    }

    @Test func pickingTheCurrentStepAgainStartsItAfresh() async throws {
        let h = try harness(lost: true)
        try await begin(h, "[STEP 1] Shoppers read their carts. What must it do first?", "Partly. And when they add an item?")
        try await answer(h, "Ready.", line: 2)
        try await answer(h, "Show the cart.", line: 3)
        #expect(await h.engine.lost.exemptQuestions == 0)
        h.talker.enqueue("[STEP 1] Back to the start: shoppers read their carts. What must it do first?")
        await h.engine.pickStep(1)
        try await h.spokenLine(4)
        try await eventually("heard") { await h.engine.utterance == nil }
        let w = await h.engine.walk
        #expect(w?.askedIn == 0 && w?.answeredIn == nil && w?.followUpWaits == false)
        #expect(await h.engine.lost.exemptQuestions == 1, "its question exempt again, as when it opened")
    }

    // MARK: The prompts

    @Test func theSteppedPromptsHaveTheQuestionTestOnce() throws {
        for (dossier, language) in [
            (PromptSnapshotTests.walkDossier(Fixtures.designDossier), CodeLanguage.python), (Fixtures.codingWalkDossier, .python),
            (Fixtures.sqlWalkDossier, .sql), (Fixtures.buildWalkDossier, .python),
        ] {
            var config = InterviewConfig(dossier: dossier, language: language, interviewerName: "Sam", purpose: .learn)
            config.teachingStyle = .socratic
            #expect(PromptName.steps(config))
            let talker = try TalkerPrompt(config: config).systemPrompt
            #expect(talker.components(separatedBy: "# Asking or telling").count == 2, "the talker's test, once")
            #expect(talker.contains("the lesson carries on by itself"))
            let thinker = try ThinkerSession(config: config).systemPrompt
            #expect(thinker.components(separatedBy: "# Questions in the playbook").count == 2, "the second mentor's test, once")
            #expect(thinker.contains("the first playbook line is always the deciding question"))
            #expect(thinker.contains("the test under \"Questions in the playbook\" below"))
            #expect(PromptLibrary.placeholders(in: talker).isEmpty && PromptLibrary.placeholders(in: thinker).isEmpty)
        }
    }
}
