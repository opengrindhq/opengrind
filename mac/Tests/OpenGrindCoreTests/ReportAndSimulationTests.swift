import Foundation
import Testing
@testable import OpenGrindCore

@Suite struct ReportGeneratorTests {
    let input = ReportInput(
        config: InterviewConfig(dossier: Fixtures.dossier, language: .python),
        transcript: [
            TranscriptEntry(speaker: .interviewer, text: "Hi, the problem is on your screen.", start: 2, end: 8),
            TranscriptEntry(speaker: .candidate, text: "Can k be zero?", start: 40, end: 42),
            TranscriptEntry(speaker: .interviewer, text: "", plannedText: "Never heard.", start: 43, interrupted: true),
            TranscriptEntry(speaker: .event, text: "[ran the tests: 1/2 passed]", start: 1500),
        ],
        codeTimeline: [CodeSnapshot(at: 900, code: "def f():\n    pass"), CodeSnapshot(at: 1400, code: "def f():\n    return True")],
        testRuns: [TestRunRecord(at: 1500, code: "def f():\n    return True", result: Fixtures.passingRun)],
        evidence: [Notebook.EvidenceNote(minute: 0.7, dimension: .communication, polarity: .positive, observation: "Asked about k = 0", quote: "Can k be zero?")],
        finalNotebook: Fixtures.notebook(), phaseTimeline: [PhaseMark(phase: .intro, at: 0), PhaseMark(phase: .clarify, at: 30)],
        hintLevelGiven: 1, endReason: .timeUp, elapsed: 2700)

    @Test func requestShape() throws {
        let r = try ReportGenerator().request(for: input)
        #expect(r.model == "claude-opus-5-5" && r.thinking == .adaptive && r.effort == .high && r.purpose == .report)
        #expect(r.jsonSchema == Report.schema)
        #expect(r.system.first?.text.contains("seen.add(x)") == true, "the report explains the optimal solution")
        let user = r.messages[0].text
        #expect(user.contains("ran 45 min, ended: timeUp"))
        #expect(user.contains("Hints given: up to level 1 of 3."))
        #expect(user.contains("[0:40] Candidate:\nT1 Can k be zero?"), "the candidate's lines carry the ids the report cites")
        #expect(!user.contains("Never heard."))
        #expect(user.contains("### C2: final code at 23:20"))
        #expect(user.contains("[0.7 min] communication, positive: Asked about k = 0 Quote: \"Can k be zero?\""))
    }

    @Test func parsesAReport() throws {
        let json = """
        {"overall":"leanHire","headline":"Solid.","dimensions":[{"dimension":"coding","signal":"hire","summary":"Clean.","evidence":[{"minute":20,"quote":"seen = set()","comment":"Good choice."}]}],
         "wentWell":["Asked about k = 0"],"toWorkOn":["Test before saying done"],
         "timeline":[{"minute":0,"phase":"intro","event":"Problem presented"}],
         "optimalSolution":{"name":"Seen set","idea":"Remember values","timeComplexity":"O(n)","spaceComplexity":"O(n)","explanation":"...","code":"def f(): pass","comparedToCandidate":"Same."}}
        """
        let report = try ReportGenerator(template: "{{LANGUAGE}}{{STRICTNESS}}{{DOSSIER}}").parse(
            ChatCompletion(text: json, stopReason: .endTurn, usage: Usage(), totalTime: 1, model: "claude-opus-5-5"))
        #expect(report.overall == .leanHire)
        #expect(report.dimensions.first?.evidence.first?.minute == 20)
        #expect(report.timeline.first?.phase == .intro)
    }

    @Test func generateRunsTheModel() async throws {
        let json = """
        {"overall":"noHire","headline":"h","dimensions":[],"wentWell":[],"toWorkOn":[],"timeline":[],
         "optimalSolution":{"name":"n","idea":"i","timeComplexity":"t","spaceComplexity":"s","explanation":"e","code":"c","comparedToCandidate":"x"}}
        """
        let model = ScriptedChatModel(fallback: { _ in .text(json) })
        let (report, completion) = try await ReportGenerator().generate(input, using: model)
        #expect(report.overall == .noHire)
        #expect(completion.model == "claude-opus-5-5")
    }

    @Test func snapshotSelectionKeepsTheFinalAndSpreadsTheRest() {
        let timeline = (0..<20).map { CodeSnapshot(at: Double($0) * 60, code: "v\($0)") }
        let picked = ReportGenerator.selectSnapshots(timeline, limit: 5)
        #expect(picked.count == 5)
        #expect(picked.first?.code == "v0" && picked.last?.code == "v19")
        let dupes = [CodeSnapshot(at: 0, code: "a"), CodeSnapshot(at: 1, code: "a"), CodeSnapshot(at: 2, code: ""), CodeSnapshot(at: 3, code: "b")]
        #expect(ReportGenerator.selectSnapshots(dupes, limit: 5).map(\.code) == ["a", "b"])
    }
}

@Suite struct SimulatedCandidateTests {
    @Test(arguments: CandidatePersona.allCases)
    func seesOnlyWhatACandidateSees(persona: CandidatePersona) throws {
        var sim = try SimulatedCandidate(dossier: Fixtures.dossier, language: .java, persona: persona)
        let r = sim.request(interviewerSaid: "Hi, the problem is on your screen.", currentCode: "", elapsed: 30, remaining: 2670)
        let everything = r.system.map(\.text).joined() + r.messages.map(\.text).joined()
        #expect(everything.contains("Pair With Gap"))
        #expect(everything.contains("has_pair_with_gap(nums: list<int>, k: int) -> bool"))
        #expect(everything.contains("twoSum"), "Java naming note")
        #expect(everything.contains(persona.brief))
        for secret in ["hash set", "seen.add", "Seen set", "partner", "one, five, three", "Strong candidates handle", "zero-k", "Then you need two equal values"] {
            #expect(!everything.contains(secret), "leaked: \(secret)")
        }
        #expect(r.purpose == .simulatedCandidate && r.jsonSchema == SimulatedCandidateReply.schema)
    }

    /// P6 of round three: the persona that learns from cases asks at two or three separate moments, each in its own words, and
    /// never names the board; its brief holds no question's content.
    @Test func theCasePersonaAsksAtSeparateMomentsInItsOwnWords() {
        let brief = CandidatePersona.asksExamples.brief
        #expect(brief.contains("two or three separate moments"))
        #expect(brief.contains("phrased differently"))
        #expect(brief.contains("never using the words board or draw"))
        // Round four: in wave four it worked cases of its own, so the interviewer was never asked for one.
        #expect(brief.contains("ask the interviewer outright"))
        #expect(brief.contains("don't make one up yourself"))
        #expect(brief.contains("wait for the interviewer's case"))
    }

    /// Live try: the persona who runs a slipped attempt of their own writes it early, runs it, says what they see
    /// and not why, and waits for the mentor; its brief holds no question's, technique's or product's words.
    @Test func theOwnCodePersonaRunsASlippedAttemptAndWaitsForHelp() {
        let brief = CandidatePersona.runsOwnCode.brief
        #expect(brief.contains("exactly one plausible slip"))
        #expect(brief.contains("Press Run as soon as it is written"))
        #expect(brief.contains("don't see why"))
        #expect(brief.contains("don't change the code at random"))
        #expect(brief.contains("step by step"))
    }

    /// The two personas that ask for a picture: they name no question, input or technique, and one asks about the learner's own
    /// working, the other for the candidate's input to be drawn but never the solution.
    @Test func thePicturePersonasAskInGeneralWords() {
        let learner = CandidatePersona.asksToSeeWorking.brief
        #expect(learner.contains("draw or show it"))
        #expect(learner.contains("never the same sentence twice"))
        #expect(learner.contains("wait for what the teacher puts up"))
        let candidate = CandidatePersona.asksForInputDrawn.brief
        #expect(candidate.contains("drawn out"))
        #expect(candidate.contains("don't ask for the solution to be drawn"))
        for brief in [learner, candidate] {
            for named in ["array", "string", "graph", "two-sum", "stack", "sort", "hash"] { #expect(!brief.lowercased().contains(named)) }
        }
        #expect(CandidatePersona.allCases.contains(.asksToSeeWorking) && CandidatePersona.allCases.contains(.asksForInputDrawn))
    }

    /// The learner new to the topic goes by new on the command line, asks what an unexplained word means and never pretends,
    /// in general words.
    @Test func theNewcomerAsksWhatAWordMeansAndNeverPretends() {
        #expect(CandidatePersona(rawValue: "new") == .newcomer)
        let brief = CandidatePersona.newcomer.brief
        #expect(brief.contains("ask what it means before anything else"))
        #expect(brief.contains("never pretend to understand"))
        for named in ["array", "string", "graph", "two-sum", "stack", "sort", "hash"] { #expect(!brief.lowercased().contains(named)) }
    }

    /// The three Socratic learners that test whether the teacher stops asking go by their names on the command line: one goes
    /// silent twice for over two minutes and misses a question, one asks for the sums and once to be taught, one gives right
    /// answers of its own; none names a question or a technique.
    @Test func theLearnersWhoTestTheAskingDoWhatTheirNamesSay() {
        #expect(CandidatePersona(rawValue: "driftsOff") == .driftsOff)
        #expect(CandidatePersona(rawValue: "doTheMath") == .doTheMath)
        #expect(CandidatePersona(rawValue: "ownWay") == .ownWay)
        let drifts = CandidatePersona.driftsOff.brief
        #expect(drifts.contains("twice in the lesson"))
        #expect(drifts.contains("at least two and a half minutes"))
        #expect(drifts.contains("miss a question"))
        let math = CandidatePersona.doTheMath.brief
        #expect(math.contains("do the math for you"))
        #expect(math.contains("just teach me"))
        #expect(CandidatePersona.ownWay.brief.contains("working alternative to the obvious one"))
        for persona in [CandidatePersona.driftsOff, .doTheMath, .ownWay] {
            #expect(!persona.isListener)
            for named in ["array", "string", "graph", "two-sum", "stack", "sort", "hash"] { #expect(!persona.brief.lowercased().contains(named)) }
        }
    }

    @Test func theBoardIsSeenAsThePageReportsItWhenItChanges() {
        var sight = BoardSight()
        #expect(sight.event(for: nil) == nil)
        #expect(sight.event(for: BoardReport(text: "The board is empty.")) == nil, "an empty board is not news before anything was on it")
        let figure = BoardReport.Figure(id: "sketch", form: "network", title: "sketch", made: "drawer")
        let up = BoardReport(through: 1, figures: [figure], text: "On the board: sketch (network): the parts.")
        let seen = sight.event(for: up)
        #expect(seen?.contains("sketch (network): the parts.") == true, "\(seen ?? "")")
        #expect(sight.event(for: up) == nil, "told once")
        var stepped = up
        stepped.run = BoardReport.Run(solution: "s", test: "t", step: 1, last: 3, text: "step 1 of 3")
        #expect(sight.event(for: stepped)?.contains("step 1 of 3") == true)
        #expect(sight.event(for: BoardReport(through: 2, text: "The board is empty."))?.contains("The board is empty.") == true, "cleared is news")
    }

    @Test func aHiddenMarkIsNeverToldToTheLearner() {
        let line = "map (network): The map. Shown: g1. Marks: p1 at a \"hot, cold\", p2 at b (hidden), p3 at c."
        #expect(BoardSight.visible(line) == "A figure (network): The map. Marks: p1 at a \"hot, cold\", p3 at c.")
        #expect(BoardSight.visible("x (row): X. Marks: p2 at b (hidden).\ny (row): Y.") == "A figure (row): X.\nA figure (row): Y.")
        #expect(BoardSight.visible("d (network, system): D. Shown: a. Next: b (1 of 3). Values: X.\ne (grid): E. Next: c.")
                == "A figure (network, system): D. Values: X.\nA figure (grid): E.", "the next group isn't drawn yet")
        #expect(BoardSight.visible("On the board, oldest first:\nIn focus: stub-list.\nstub-list (row): Leo's list. Shown: stub, rebuilt. All shown. Values: none / P31.\nold-map: erased.")
                == "On the board, oldest first:\nA figure (row): Leo's list. Values: none / P31.\nA figure: erased.", "ids are never drawn as words")
        #expect(BoardSight.visible("y (row): Y. Marks: p1 at a.") == "A figure (row): Y. Marks: p1 at a.")
    }

    @Test func conversationAlternatesAndDecodes() throws {
        var sim = try SimulatedCandidate(dossier: Fixtures.dossier, language: .python, persona: .average)
        _ = sim.request(interviewerSaid: "Hi.", currentCode: "", elapsed: 10, remaining: 2690)
        let reply = try sim.record(ChatCompletion(text: "{\"say\":\"Can k be zero?\",\"code\":null,\"runTests\":false}",
                                                  stopReason: .endTurn, usage: Usage(), totalTime: 1, model: "m"))
        #expect(reply == SimulatedCandidateReply(say: "Can k be zero?"))
        let r = sim.request(interviewerSaid: nil, events: ["ran the tests: 1/2 passed"], currentCode: "def f(): pass", elapsed: 20, remaining: 2680)
        #expect(r.messages.map(\.role) == [.user, .assistant, .user])
        #expect(r.messages[2].text.contains("(The interviewer says nothing.)"))
        #expect(r.messages[2].text.contains("Event: ran the tests"))
        #expect(r.messages[2].text.contains("def f(): pass"))
    }
}

/// The walkthrough's learner: a listener who is asked as each of the teacher's lines begins, and may speak over it.
@Suite struct WalkthroughListenerTests {
    @Test func theListenersGoByTheNamesOfTheCommandLine() {
        #expect(CandidatePersona.listeners.compactMap(\.listenerName) == ["quiet", "curious", "lost", "new"])
        #expect(CandidatePersona(listenerNamed: "new") == .newListener && CandidatePersona.newListener.label == "new listener")
        #expect(CandidatePersona(listenerNamed: "curious") == .curiousListener)
        #expect(CandidatePersona(listenerNamed: "average") == nil)
        #expect(CandidatePersona.lostListener.label == "lost listener" && CandidatePersona.average.label == "average")
        #expect(CandidatePersona.allCases.filter(\.isListener) == CandidatePersona.listeners)
    }

    /// Each brief says what makes the persona, in general words: no question's, technique's or product's, and no digits (the
    /// prompt check's rule holds the template, and these slot into it).
    @Test func theBriefsAreGeneralAndTellTheThreeApart() {
        let quiet = CandidatePersona.quietListener.brief, curious = CandidatePersona.curiousListener.brief
        let lost = CandidatePersona.lostListener.brief, new = CandidatePersona.newListener.brief
        #expect(quiet.contains("almost silent") && quiet.contains("at most one small question") && quiet.contains("never ask to skip or go back"))
        #expect(curious.contains("a real doubt every few minutes, not after every answer") && curious.contains("go back to an earlier part"))
        #expect(curious.contains("hold on while you think") && curious.contains("never by a number"))
        #expect(lost.contains("misunderstand a few things, not every step") && lost.contains("say something again"))
        #expect(new.contains("never pretend to understand") && new.contains("never cut in on the word itself"))
        for brief in [quiet, curious, lost, new] {
            #expect(brief.rangeOfCharacter(from: .decimalDigits) == nil, "a digit in: \(brief)")
            for named in ["cache", "queue", "shard", "database", "hash", "url", "feed", "chat"] { #expect(!brief.lowercased().contains(named)) }
        }
    }

    @Test func theListenerPromptRendersWithNoSolutionAndNoPlan() throws {
        let sim = try SimulatedCandidate(
            dossier: Fixtures.dossier, language: .python, persona: .curiousListener, learning: true, listening: true)
        #expect(sim.listening && PromptLibrary.placeholders(in: sim.systemPrompt).isEmpty)
        #expect(sim.systemPrompt.contains("walked through a system design question"))
        #expect(sim.systemPrompt.contains(CandidatePersona.curiousListener.brief))
        #expect(sim.systemPrompt.contains("Pair With Gap"))
        #expect(sim.systemPrompt.contains("You never see the tutor's plan or the solution"))
        #expect(!sim.systemPrompt.contains("seen.add"))
        #expect(try PromptLibrary.template(.walkthroughLearner).rangeOfCharacter(from: .decimalDigits) == nil)
    }

    /// The turn is the line as it begins, whole, with its length; a turn with no line says the teacher is quiet; the schema offers
    /// the interrupt and no code.
    @Test func eachTurnIsTheLineAsItBeginsAndTheMoveMayInterrupt() throws {
        var sim = try SimulatedCandidate(
            dossier: Fixtures.dossier, language: .python, persona: .quietListener, learning: true, listening: true)
        let first = sim.request(
            interviewerSaid: "Hello. We will start with the requests.", events: ["The shared whiteboard changed."],
            currentCode: "", elapsed: 12, remaining: 0, lineSeconds: 3.4)
        let text = first.messages.last?.text ?? ""
        #expect(first.jsonSchema == SimulatedCandidateReply.listenerSchema)
        #expect(text.contains("[0:12 into the lesson]"), "\(text)")
        #expect(text.contains("(about 3 seconds when spoken), which is playing now:\n\"Hello. We will start with the requests.\""), "\(text)")
        #expect(text.contains("Event: The shared whiteboard changed."))
        #expect(!text.contains("editor") && !text.contains("left]"))
        let silent = sim.request(interviewerSaid: nil, currentCode: "", elapsed: 40, remaining: 0)
        #expect(silent.messages.last?.text.contains("(The tutor says nothing.") == true)
    }

    @Test func theMoveReadsHowFarIntoTheLineTheLearnerSpeaks() throws {
        var sim = try SimulatedCandidate(
            dossier: Fixtures.dossier, language: .python, persona: .curiousListener, learning: true, listening: true)
        _ = sim.request(interviewerSaid: "A line.", currentCode: "", elapsed: 1, remaining: 0)
        func completion(_ json: String) -> ChatCompletion {
            ChatCompletion(text: json, stopReason: .endTurn, usage: Usage(), totalTime: 1, model: "m")
        }
        let over = try sim.record(completion("{\"say\":\"Why that?\",\"interruptAfterSeconds\":2.5}"))
        #expect(over.say == "Why that?" && over.interruptAfterSeconds == 2.5 && over.code == nil && !over.runTests)
        let after = try sim.record(completion("{\"say\":\"Okay.\",\"interruptAfterSeconds\":null}"))
        #expect(after.interruptAfterSeconds == nil)
        let quoted = try sim.record(completion("{\"say\":\"Hm.\",\"interruptAfterSeconds\":\"3\"}"))
        #expect(quoted.interruptAfterSeconds == 3, "a number in quotes is read as a number")
        let early = try sim.record(completion("{\"say\":\"Wait.\",\"interruptAfterSeconds\":-4}"))
        #expect(early.interruptAfterSeconds == 0, "never before the line begins")
        let silent = try sim.record(completion("{\"say\":\"\"}"))
        #expect(silent.say.isEmpty && silent.interruptAfterSeconds == nil)
        let encoded = try JSONEncoder().encode(over)
        #expect(try JSONDecoder().decode(SimulatedCandidateReply.self, from: encoded) == over)
    }
}
