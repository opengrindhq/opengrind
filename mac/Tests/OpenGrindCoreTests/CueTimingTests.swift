import Foundation
import Testing
@testable import OpenGrindCore

/// A tag of cues on the reply path (3.8 of the plan): it is read with the session's rights and policy, travels the
/// same queue as any drawing, is published on the word it sits before, and the models' board line follows the page's report.
/// The tags come from the worked lines of the conformance sheets, so no question is named here.

/// An engine like `Harness`'s, with board data in its config.
struct CueHarness {
    let clock = ManualClock()
    let talker: ScriptedChatModel
    let thinker: ScriptedChatModel
    let input: FakeSpeechInput?
    let output: FakeSpeechOutput?
    let sink = RecordingEventSink()
    let engine: InterviewEngine
    let manual: Bool
    let tickInterval: TimeInterval

    init(
        facts: JSONValue?, purpose: SessionPurpose, strictness: Strictness = .standard, mode: IOMode = .textInVoiceOut,
        outputMode: FakeSpeechOutput.Mode = .manual, recorder: (any RunRecorder)? = nil,
        runner: FakeCodeRunner = FakeCodeRunner(result: Fixtures.passingRun), dossier: ProblemDossier = Fixtures.dossier,
        help: HelpSeed? = nil, drawer: ScriptedChatModel? = nil, configure: (inout EngineSettings) -> Void = { _ in }
    ) throws {
        var settings = EngineSettings()
        // Off unless a test asks (`Harness`).
        settings.lost.enabled = false
        configure(&settings)
        settings.thinkerSchedule.enabled = false
        settings.quietChecks.enabled = false
        if purpose != .interview { settings.adaptForLearning() }
        manual = outputMode == .manual
        tickInterval = settings.tickInterval
        talker = ScriptedChatModel()
        let json = Fixtures.notebookJSON(Fixtures.notebook())
        thinker = ScriptedChatModel(fallback: { _ in .text(json) })
        input = mode == .voice ? FakeSpeechInput() : nil
        output = mode == .text ? nil : FakeSpeechOutput(mode: outputMode)
        var config = InterviewConfig(
            dossier: dossier, mode: mode, strictness: strictness, purpose: purpose, board: facts.map { BoardData(facts: $0) })
        if recorder != nil { config.recordsRuns = true }
        config.help = help
        engine = try InterviewEngine(config: config, dependencies: EngineDependencies(
            talker: talker, thinker: thinker, speechInput: input, speechOutput: output, codeRunner: runner,
            clock: clock, eventSink: sink, runRecorder: recorder, drawer: drawer), settings: settings, starterCode: "")
    }

    func startThroughIntro() async throws {
        talker.enqueue(Harness.intro)
        await engine.start()
        if let output, manual {
            try await eventually("intro line") { output.lines.count == 1 && output.lines[0].feedFinished }
            output.complete(output.lines[0].id)
        }
        try await eventually("phase clarify") { await engine.phase == .clarify }
    }

    /// A typed turn and its reply, played to the end.
    func typed(_ text: String, replies: String) async throws {
        talker.enqueue(replies)
        let before = talker.requestCount
        let linesBefore = output?.lines.count ?? 0
        await engine.candidateTyped(text)
        if let output, manual {
            try await eventually("line for \"\(text)\"") { output.lines.count > linesBefore && output.lines.last?.feedFinished == true }
            if let line = output.lines.last { output.complete(line.id) }
        }
        try await eventually("replies to \"\(text)\"") {
            let run = await engine.run
            let line = await engine.utterance
            return talker.requestCount > before && run == nil && line == nil
        }
    }

    /// Advances the clock in steps, waiting for each tick it crosses (as `Harness.advance`).
    func advance(by seconds: TimeInterval, step: TimeInterval = 0.25) async throws {
        var left = seconds
        while left > 1e-9 {
            let d = min(step, left)
            left -= d
            let before = clock.now
            clock.advance(by: d)
            let after = clock.now
            if (after / tickInterval + 1e-9).rounded(.down) > (before / tickInterval + 1e-9).rounded(.down) {
                try await eventually("tick at \(after)") {
                    let ticked = await engine.lastTickClock
                    let ended = await engine.ended
                    return ticked >= after - 1e-9 || ended
                }
            }
            await Task.yield()
        }
    }

    /// One candidate utterance as the ears report it (as `Harness.say`).
    func say(_ text: String, score: Double) async throws {
        guard let input else { return }
        let start = clock.now
        input.send(.speechStarted(at: start))
        input.send(.partial(text: text.lowercased(), at: start))
        try await eventually("speech started") { await engine.turn != nil }
        try await advance(by: 1)
        let pause = clock.now
        input.send(.paused(at: pause))
        input.send(.turnScore(probability: score, at: pause))
        input.send(.transcript(text: text, start: start, end: pause))
        try await eventually("pause seen") {
            let turn = await engine.turn
            let meant = await engine.rewriteHeard(text)
            return turn == nil || turn?.decoded == meant
        }
    }

    func drawn() async -> [BoardDrawing] { await engine.currentSnapshot().boardDrawings.map(\.drawing) }
    func drawnTags() async -> [String] { await drawn().map(\.tag) }
    /// The live state the talker's request `i` carried (its last message).
    func state(_ i: Int) -> String { talker.requests.filter { $0.purpose == .talker }[i].messages.last?.text ?? "" }
    var talkerRequests: [ChatRequest] { talker.requests.filter { $0.purpose == .talker } }
    func guardNotes() -> [String] {
        sink.events.compactMap { if case .notice(let n) = $0.kind, n.message.contains("dropped a cue") { n.message } else { nil } }
    }
}

/// Worked lines of the conformance sheets that the reader keeps whole, in a room, with nothing said: a question's facts and
/// at least `count` of its lines, from the first sheet that has them.
func workedLines(room: BoardRoom, needs: (BoardHas) -> Bool = { _ in true }, count: Int = 2) throws -> (facts: JSONValue, lines: [String]) {
    let client = ClientInfo.current.verbs
    for file in try CueConformanceTests.files(in: "sheets") {
        let sheet = try CueConformanceTests.json(file)
        let facts = try CueConformanceTests.value(try #require(sheet["facts"]))
        let has = CueRights.has(facts: facts)
        guard needs(has) else { continue }
        let sets = sheet["sets"] as? [String: [String]] ?? [:]
        let cases = sheet["cases"] as? [[String: Any]] ?? []
        for c in cases {
            // A case whose text equals an earlier one's points at it with as.
            var whole = c
            while whole["text"] == nil, let at = whole["as"] as? Int, cases.indices.contains(at) { whole = cases[at] }
            guard c["room"] as? String == room.rawValue, let set = c["set"] as? String, sets[set] == client,
                  c["when"] as? String == "always", let text = whole["text"] as? String else { continue }
            let lines = text.split(separator: "\n").map(String.init).filter { line in
                guard line.hasPrefix("[BOARD ") && line.hasSuffix("]") else { return false }
                let read = CueReader.read(String(line.dropFirst().dropLast()), now: CueNow(room: room, has: has, can: client))
                // A draw goes up with its sketching card and through the drawer, never as written, so a timing test that
                // compares drawn tags with the lines takes none.
                return read.drops.isEmpty && read.tag?.cues.count == 1 && read.tag?.cues.first?.verb != "draw"
            }
            if lines.count >= count { return (facts, Array(lines.prefix(count))) }
        }
    }
    Issue.record("no conformance sheet has \(count) worked lines for a \(room)")
    throw CancellationError()
}

@Suite(.serialized) struct CueTimingTests {
    /// The first pinned case with cues: a tag opening a reply goes up as the line starts, one inside a sentence as the word
    /// before it is heard, and the talker remembers each where it sat.
    @Test func aCueIsPublishedOnTheWordItSitsBefore() async throws {
        let (facts, lines) = try workedLines(room: .lesson)
        let h = try CueHarness(facts: facts, purpose: .learn)
        try await h.startThroughIntro()
        let output = try #require(h.output)
        let reply = "\(lines[0]) Here are three values. Look at \(lines[1]) the middle one."
        h.talker.enqueue(reply)
        await h.engine.candidateTyped("Show me.")
        try await eventually { output.lines.count == 2 && output.lines[1].feedFinished }
        let line = output.lines[1]
        #expect(line.text == "Here are three values. Look at the middle one.")
        try await eventually { await h.engine.utterance?.audibleAt != nil }
        try await eventually { await h.drawnTags() == [lines[0]] }
        output.progress(line.id, heard: "Here are three values. Look")
        try await Task.sleep(for: .milliseconds(50))  // quiet: \"at\" isn't heard yet
        #expect(await h.drawnTags() == [lines[0]], "\"at\" isn't heard yet")
        output.progress(line.id, heard: "Here are three values. Look at")
        try await eventually { await h.drawnTags() == lines }
        if case .cues(let tag)? = await h.drawn().last { #expect(tag.text == lines[1]) } else { Issue.record("a tag of cues") }

        output.complete(line.id)
        try await eventually { await h.engine.utterance == nil }
        h.talker.enqueue("Mm-hm.")
        await h.engine.candidateTyped("The one.")
        try await eventually { h.talkerRequests.count >= 3 }
        #expect(h.talkerRequests[2].messages.filter { $0.role == .assistant }.last?.text == reply)
    }

    /// A barge-in before a cue's word means it is never published, and the talker's history ends where it was cut.
    @Test func aBargeInBeforeTheWordMeansTheCueIsNeverPublished() async throws {
        let (facts, lines) = try workedLines(room: .lesson)
        let h = try CueHarness(facts: facts, purpose: .learn)
        try await h.startThroughIntro()
        let output = try #require(h.output)
        h.talker.enqueue("\(lines[0]) Here are three values. Look at \(lines[1]) the middle one.")
        await h.engine.candidateTyped("Show me.")
        try await eventually { output.lines.count == 2 && output.lines[1].feedFinished }
        try await eventually { await h.drawnTags() == [lines[0]] }
        output.progress(output.lines[1].id, heard: "Here are three values. Look")
        try await eventually { await h.engine.utterance?.heardSpoken.isEmpty == false }
        h.talker.enqueue("Sure.")
        await h.engine.candidateTyped("Wait, which one?")
        try await eventually { h.talkerRequests.count >= 3 }
        try await Task.sleep(for: .milliseconds(50))  // quiet: nothing more happens
        #expect(await h.drawnTags() == [lines[0]])
        try await eventually("the cut line is history") {
            await h.engine.conversation.messages.contains { $0.role == .assistant && $0.text.contains(lines[0]) }
        }
        let said = await h.engine.conversation.messages.filter { $0.role == .assistant && $0.text.contains(lines[0]) }.map(\.text)
        #expect(said.count == 1 && !said[0].contains(lines[1]), "\(said)")
    }

    /// The second pinned case: a sentence the repetition guard holds keeps its own tags, and a repeat that isn't said takes
    /// its tags with it.
    @Test func heldAndRepeatedSentencesTakeTheirTagsWithThem() async throws {
        let (facts, lines) = try workedLines(room: .lesson, count: 3)
        let h = try CueHarness(facts: facts, purpose: .learn, mode: .text)
        try await h.startThroughIntro()
        try await h.typed("Hmm.", replies: "\(lines[0]) Take your time. What are you thinking?")
        try await h.typed("Still.", replies: "Take your time. Look at \(lines[1]) the middle one.")
        try await h.typed("Okay.", replies: "Take your time. \(lines[2]) What are you thinking?")
        try await h.typed("Hm.", replies: "Go on.")
        let said = h.talkerRequests.last?.messages.filter { $0.role == .assistant }.map(\.text) ?? []
        #expect(said.contains("Take your time. Look at \(lines[1]) the middle one."), "\(said)")
        // A draw among the worked lines goes up with its placeholder card, which comes off when no sketch comes.
        let drawn = await h.drawnTags().filter { !$0.hasPrefix("[BOARD clear sketch") }
            .map { $0.replacing(#/note "[^"]*" "[^"]*" named sketch; /#, with: "") }
        #expect(drawn == [lines[0], lines[1]], "the repeat's tag isn't drawn: \(drawn)")
    }

    /// A tag after a reply's last sentence goes up with that sentence.
    @Test func aTagAfterTheLastSentenceComesWithIt() async throws {
        let (facts, lines) = try workedLines(room: .lesson, count: 1)
        let h = try CueHarness(facts: facts, purpose: .learn, mode: .text)
        try await h.startThroughIntro()
        try await h.typed("Example?", replies: "Let's dry run it. \(lines[0])")
        #expect(await h.drawnTags() == [lines[0]])
        #expect(await h.engine.currentSnapshot().transcript.last?.text == "Let's dry run it.")
    }

    /// Tags after a long reply's last sentence go with the third sentence from its end: the words before it are about what came
    /// before.
    @Test func aTagAfterALongReplyComesThreeSentencesBeforeTheEnd() async throws {
        let (facts, lines) = try workedLines(room: .lesson, count: 1)
        let h = try CueHarness(facts: facts, purpose: .learn)
        try await h.startThroughIntro()
        let output = try #require(h.output)
        h.talker.enqueue("Right, that one works fine for now. You handled the empty case as well. Now here is another case for you. "
            + "It has just two values in it. What happens when you run it? \(lines[0])")
        await h.engine.candidateTyped("An example?")
        try await eventually { output.lines.count == 2 && output.lines[1].feedFinished }
        let line = output.lines[1]
        output.progress(line.id, heard: "Right, that one works fine for now. You handled the empty case as well.")
        try await Task.sleep(for: .milliseconds(50))  // quiet: these are about what came before
        #expect(await h.drawn().isEmpty, "these are about what came before")
        output.progress(line.id, heard: "Right, that one works fine for now. You handled the empty case as well. Now")
        try await eventually { await h.drawn().count == 1 }
    }

    /// A tag after the last sentence never goes up before a tag written earlier in the reply.
    @Test func aTagAfterTheLastSentenceStaysBehindEarlierTags() async throws {
        let (facts, lines) = try workedLines(room: .lesson, count: 2)
        let h = try CueHarness(facts: facts, purpose: .learn)
        try await h.startThroughIntro()
        let output = try #require(h.output)
        h.talker.enqueue("Right, that one works fine for now. You handled the empty case as well. \(lines[0]) It has just two values in it. \(lines[1])")
        await h.engine.candidateTyped("An example?")
        try await eventually { output.lines.count == 2 && output.lines[1].feedFinished }
        output.progress(output.lines[1].id, heard: "Right, that one works fine for now. You handled the empty case as well. It")
        try await eventually { await h.drawn().count == 2 }
        let drawn = await h.drawnTags()
        #expect(drawn == [lines[0], lines[1]], "drawn: \(drawn)")
    }

    /// A sentence cut by the length cap drops the tag that went with it, and in a lesson the teacher is told.
    @Test func aSentenceCutForLengthDropsItsTag() async throws {
        let (facts, lines) = try workedLines(room: .lesson)
        let h = try CueHarness(facts: facts, purpose: .learn)
        try await h.startThroughIntro()
        let output = try #require(h.output)
        let eight = (1...8).map { "Point \($0) is short." }.joined(separator: " ")
        h.talker.enqueue("\(lines[0]) \(eight) \(lines[1]) This one is cut.")
        await h.engine.candidateTyped("Explain it all.")
        try await eventually { output.lines.count == 2 && output.lines[1].feedFinished }
        output.complete(output.lines[1].id)
        try await eventually { await h.engine.utterance == nil }
        #expect(await h.drawnTags() == [lines[0]])
        #expect(await h.engine.drawingProblems.contains { $0.contains(lines[1]) })
    }

    /// In a lesson, a tag after a last sentence the cap cut goes with it: a cut opening's last note went up alone (13 Dec).
    @Test func aTagAfterALastSentenceCutForLengthGoesWithItInALesson() async throws {
        let (facts, lines) = try workedLines(room: .lesson)
        let h = try CueHarness(facts: facts, purpose: .learn)
        try await h.startThroughIntro()
        let output = try #require(h.output)
        let eight = (1...8).map { "Point \($0) is short." }.joined(separator: " ")
        h.talker.enqueue("\(lines[0]) \(eight) This one is cut. \(lines[1])")
        await h.engine.candidateTyped("Explain it all.")
        try await eventually { output.lines.count == 2 && output.lines[1].feedFinished }
        output.complete(output.lines[1].id)
        try await eventually { await h.engine.utterance == nil }
        #expect(await h.drawnTags() == [lines[0]])
        #expect(await h.engine.drawingProblems.contains { $0.contains(lines[1]) })
    }

    /// A speculative reply's tags are read only when it is committed; one that is cancelled draws nothing.
    @Test func aSpeculativeRunCommitsItsTagsOnlyAtCommit() async throws {
        let (facts, lines) = try workedLines(room: .interview, needs: \.tests)
        let h = try CueHarness(facts: facts, purpose: .interview, strictness: .supportive, mode: .voice, outputMode: .autoComplete)
        try await h.startThroughIntro()
        let input = try #require(h.input)
        // Streamed in full before the turn ends: nothing is read until the reply is committed.
        h.talker.enqueue("\(lines[0]) Okay, look at this.")
        try await h.say("So I think we sort it", score: 0.7)
        try await eventually("speculative request") { h.talkerRequests.count == 2 }
        try await Task.sleep(for: .milliseconds(50))  // quiet: nothing is read before the turn ends
        #expect(await h.drawn().isEmpty, "nothing is read before the turn ends")
        #expect(await h.engine.run?.drawings.isEmpty ?? true)
        var waited = 0.0
        while await h.drawn().isEmpty, waited < 4 {
            try await h.advance(by: 0.25)
            waited += 0.25
        }
        #expect(await h.drawnTags() == [lines[0]])
        try await eventually { await h.engine.utterance == nil }

        // Cancelled when the candidate resumes: its tags are never read.
        let gate = Gate()
        h.talker.enqueue(.text("\(lines[1]) This should never be heard.", gate: gate))
        h.talker.enqueue("Mm-hm.")
        try await h.say("So I think we scan it", score: 0.7)
        try await eventually("speculative request") { h.talkerRequests.count == 3 }
        input.send(.resumed(at: h.clock.now))
        try await eventually("cancelled") { h.talker.cancelledCount == 1 }
        gate.open()
        input.send(.partial(text: "so i think we scan it from both ends", at: h.clock.now))
        let pause = h.clock.now
        input.send(.paused(at: pause))
        input.send(.turnScore(probability: 0.9, at: pause))
        input.send(.transcript(text: "So I think we scan it from both ends.", start: 0, end: pause))
        try await h.advance(by: 2)
        try await eventually { h.talkerRequests.count >= 4 }
        try await Task.sleep(for: .milliseconds(50))  // quiet: nothing more happens
        #expect(await h.drawnTags() == [lines[0]])
        #expect(h.output?.lines.contains { $0.text.contains("never be heard") } == false)
    }

    /// A cue the reader dropped is told on the next turn, in a lesson and (round three, R3) in an interview too.
    @Test func dropsAreToldNextTurnInALessonAndInAnInterview() async throws {
        let (facts, lines) = try workedLines(room: .lesson, count: 1)
        let bad = "[BOARD array a 3 2 4]"
        let lesson = try CueHarness(facts: facts, purpose: .learn, mode: .text)
        try await lesson.startThroughIntro()
        try await lesson.typed("Show me.", replies: "\(bad) \(lines[0]) Here it is.")
        #expect(await lesson.drawnTags() == [lines[0]])
        #expect(await lesson.engine.drawingProblems.contains { $0.contains("bad-format") })
        try await lesson.typed("Okay.", replies: "Go on.")
        #expect(lesson.state(2).contains("bad-format"), "the next request says why")
        #expect(!lesson.guardNotes().isEmpty)

        let (iFacts, iLines) = try workedLines(room: .interview, needs: \.tests, count: 1)
        let interview = try CueHarness(facts: iFacts, purpose: .interview, strictness: .supportive, mode: .text)
        try await interview.startThroughIntro()
        try await interview.typed("Show me.", replies: "\(bad) \(iLines[0]) Here it is.")
        #expect(await interview.drawnTags() == [iLines[0]])
        #expect(await interview.engine.drawingProblems.contains { $0.contains("bad-format") })
        try await interview.typed("Okay.", replies: "Go on.")
        #expect(interview.state(2).contains("bad-format"), "the interviewer's next request says why")
        #expect(!interview.guardNotes().isEmpty)
    }

    /// R16: supportive draws, standard holds every verb but clear until asked, demanding draws nothing.
    @Test func everyStrictnessMayShowWhatTheModelJudgesAsked() async throws {
        let (facts, lines) = try workedLines(room: .interview, needs: \.tests, count: 1)
        let clear = "[BOARD clear]"
        func drawn(_ strictness: Strictness, turn: String) async throws -> [String] {
            let h = try CueHarness(facts: facts, purpose: .interview, strictness: strictness, mode: .text)
            try await h.startThroughIntro()
            try await h.typed(turn, replies: "\(lines[0]) Here. \(clear) Done.")
            return await h.drawnTags()
        }
        // No phrase list decides: a request in any words, or none, reaches the reader alike (note of 14 Nov).
        for strictness in Strictness.allCases {
            #expect(try await drawn(strictness, turn: "Could you give me an example?") == [lines[0], clear], "\(strictness)")
        }
        #expect(try await drawn(.standard, turn: "Okay.") == [lines[0], clear])
    }

    /// Round four: the interview thinker writes the board tag into a ready line, and nothing between that line and the board drops
    /// it: the line reaches the talker's state with its tag, and the talker saying it, the tag in its third sentence and mid-way
    /// through it, puts the input up. The board line reaches the thinker's state once the page has reported.
    @Test func aTagTheThinkerWroteReachesTheBoardThroughTheTalker() async throws {
        var found: (JSONValue, String)?
        for file in try CueConformanceTests.files(in: "sheets") {
            let sheet = try CueConformanceTests.json(file)
            let facts = try CueConformanceTests.value(try #require(sheet["facts"]))
            guard CueRights.has(facts: facts).tests else { continue }
            let cases = sheet["cases"] as? [[String: Any]] ?? []
            let text = cases.first { $0["room"] as? String == "interview" && $0["text"] != nil }?["text"] as? String ?? ""
            if let line = text.split(separator: "\n").map(String.init).first(where: { $0.hasPrefix("[BOARD put ") }) { found = (facts, line); break }
        }
        let (facts, tag) = try #require(found)
        let cue = String(tag.dropFirst("[BOARD ".count).dropLast())
        for reply in ["Sure. Take \(tag) this one. What should come back?", "Hmm. Fair enough. Take \(tag) this one, and tell me what comes back."] {
            let h = try CueHarness(facts: facts, purpose: .interview, mode: .text)
            try await h.startThroughIntro()
            var n = Fixtures.notebook()
            n.playbook = [Notebook.PlaybookLine(condition: "they ask for an example", say: "Sure. Take \(tag) this one. What should come back?")]
            await h.engine.handleNotebook(n)
            try await h.typed("Could you give me a small one to try?", replies: reply)
            #expect(h.state(1).contains("\"Sure. Take \(tag) this one. What should come back?\""), "the ready line keeps its tag: \(h.state(1))")
            #expect(await cues(h) == [cue], "\(reply)")
            #expect(h.guardNotes().isEmpty, "\(h.guardNotes())")
        }
    }

    private func cues(_ h: CueHarness) async -> [String] {
        await h.drawn().flatMap { drawing -> [String] in
            if case .cues(let tag) = drawing { return tag.cues.map(\.text) }
            return []
        }
    }

    /// Round four: in an interview, a tag between the last sentence heard and the first sentence the length cap cuts goes up with
    /// the reply (it showed an input, and only the closing question was cut); a tag inside a cut sentence is still dropped and told.
    @Test func aTagBeforeTheFirstSentenceCutForLengthStillGoesUpInAnInterview() async throws {
        let (facts, lines) = try workedLines(room: .interview, needs: \.tests, count: 2)
        let h = try CueHarness(facts: facts, purpose: .interview, mode: .text)
        try await h.startThroughIntro()
        try await h.typed("Another one?", replies: "Good. That one is right. Now try another. \(lines[0]) What comes back? And \(lines[1]) this?")
        #expect(await h.drawnTags() == [lines[0]])
        let problems = await h.engine.drawingProblems
        #expect(problems.contains { $0.contains(lines[1]) }, "\(problems)")
    }

    /// An interview on a question with figures and no tests (a system design one) gets show, add, note and clear, and never
    /// draw or pointer. What show may put up is held by the board, not by the rights: only a figure's example
    /// groups, and a figure with none is refused with no-right (the interview cases of conformance resolve/rooms.json).
    @Test func aDesignInterviewMayShowAndTheBoardHoldsItToExampleGroups() async throws {
        let facts: JSONValue = ["has": ["tests": false, "estimates": true, "figures": true, "stages": false],
                                "figures": [["id": "diagram", "parts": ["a"], "groups": []]]]
        let config = InterviewConfig(dossier: Fixtures.dossier, purpose: .interview, board: BoardData(facts: facts))
        let verbs = CueRights.verbs(room: .interview, has: CueRights.has(facts: facts), policy: config.drawingPolicy)
        #expect(verbs == ["show", "add", "clear", "note"], "\(verbs)")
    }

    /// With no board data a session starts and draws nothing: every tag is dropped with one plain log line, and nobody is told.
    @Test func withNoBoardDataNothingIsDrawn() async throws {
        let (_, lines) = try workedLines(room: .lesson, count: 1)
        for purpose in SessionPurpose.allCases {
            let h = try CueHarness(facts: nil, purpose: purpose, mode: .text)
            try await h.startThroughIntro()
            try await h.typed("Show me.", replies: "[BOARD array 3 1 2] \(lines[0]) Here.")
            try await h.typed("Okay.", replies: "Go on.")
            #expect(await h.drawn().isEmpty)
            let notes = h.sink.events.compactMap { if case .notice(let n) = $0.kind, n.message.contains("dropped a board tag") { n.message } else { nil } }
            #expect(notes.count == 2 && notes.allSatisfy { $0.contains("the question has no board data") }, "\(notes)")
            #expect(await h.engine.drawingProblems.isEmpty, "nothing is told to the model")
            #expect(h.talkerRequests.first?.system.map(\.text).joined().contains(try PromptLibrary.part("board-off")) == true)
        }
    }

    /// Marks age out at a reply (figure.json marks.ageing): the engine counts the teacher's replies heard for the room to tell the
    /// page, the call says so, and a report whose text changed with no new cue (the marks it took off) reaches the talker.
    @Test func repliesHeardAreCountedAndAnAgedReportIsTold() async throws {
        let (facts, _) = try workedLines(room: .lesson, count: 1)
        let h = try CueHarness(facts: facts, purpose: .learn, mode: .text)
        try await h.startThroughIntro()
        let before = await h.engine.currentSnapshot().teacherReplies
        try await h.typed("One.", replies: "Okay.")
        #expect(await h.engine.currentSnapshot().teacherReplies == before + 1)
        let request = try JSONSerialization.jsonObject(with: JSONEncoder().encode(BoardRequest(id: "r", op: .reply(3)))) as? [String: Any]
        #expect(request?["op"] as? String == "reply" && request?["reply"] as? Int == 3)
        await h.engine.boardReport(BoardReport(through: 1, text: "On the board: a highlight."))
        try await h.typed("Two.", replies: "Okay.")
        let aged = "Taken off, untouched for 3 replies: good on f."
        await h.engine.boardReport(BoardReport(through: 1, text: aged, aged: [BoardReport.Aged(figure: "f", id: "good")]))
        try await h.typed("Three.", replies: "Okay.")
        #expect(h.state(3).contains(aged), "\(h.state(3))")
    }

    /// The addresses of a reply's cues dropped after they were read (typed-number, too-long, not-shown, again, echo) are told to the
    /// page with that reply, so a mark they reach is kept (figure.json marks.ageing); a cue that was no cue, a cue the page got and
    /// the next reply's own drops are not mixed in. The call carries them as `aimed`, and leaves the field out when none.
    @Test func theAddressesOfDroppedCuesAreToldWithTheirReply() async throws {
        let (facts, lines) = try workedLines(room: .lesson, count: 1)
        let h = try CueHarness(facts: facts, purpose: .learn, mode: .text)
        try await h.startThroughIntro()
        let before = await h.engine.currentSnapshot().teacherReplies
        let aimedBad = "[BOARD pointer grid:0/0 \"9999 items\"; arrow grid:1/1 to grid:2/2 \"8888 cells\"; highlight grid:3/3 grid:4/4 as nonsense tone x]"
        try await h.typed("Show me.", replies: "\(aimedBad) \(lines[0]) Here.")
        var snapshot = await h.engine.currentSnapshot()
        #expect(snapshot.teacherReplies == before + 1)
        #expect(snapshot.aimed(after: before) == ["grid:0/0", "grid:1/1", "grid:2/2"], "\(snapshot.teacherAimed)")
        #expect(snapshot.aimed(after: before + 1).isEmpty)
        try await h.typed("Again.", replies: "[BOARD pointer grid:5/5 \"7777 more\"] Look.")
        snapshot = await h.engine.currentSnapshot()
        #expect(snapshot.aimed(after: before) == ["grid:0/0", "grid:1/1", "grid:2/2", "grid:5/5"], "a reply the page was not told of is carried")
        #expect(snapshot.aimed(after: before + 1) == ["grid:5/5"])

        func body(_ request: BoardRequest) throws -> [String: Any] {
            try #require(try JSONSerialization.jsonObject(with: JSONEncoder().encode(request)) as? [String: Any])
        }
        let told = try body(BoardRequest(id: "r", op: .reply(4, aimed: ["grid:0/0"])))
        #expect(told["op"] as? String == "reply" && told["reply"] as? Int == 4 && told["aimed"] as? [String] == ["grid:0/0"])
        #expect(try body(BoardRequest(id: "r", op: .reply(4)))["aimed"] == nil, "left out when none")
    }

    /// Which drops were read to their addresses (the reader's `aimedAfterReading`), and which addresses a cue's text names.
    @Test func dropsAimedAfterReadingAndTheAddressesOfACue() {
        let aimed: Set<Drop.Code> = [.typedNumber, .tooLong, .echo, .notShown, .again, .tooMany, .notRun]
        for code in Drop.Code.allCases {
            #expect(Drop(cue: "point a:0", code: code, hint: "").aimedAfterReading == aimed.contains(code), "\(code)")
        }
        #expect(CueReader.addresses(ofCue: "point a:0 b:1/2 all") == ["a:0", "b:1/2", "all"])
        #expect(CueReader.addresses(ofCue: "pointer a:0 \"words\" named p") == ["a:0"])
        #expect(CueReader.addresses(ofCue: "highlight a:0 a:1 as good") == ["a:0", "a:1"])
        #expect(CueReader.addresses(ofCue: "arrow a:0 to b:1 \"x\"") == ["a:0", "b:1"])
        #expect(CueReader.addresses(ofCue: "note \"words\"").isEmpty && CueReader.addresses(ofCue: "show a:g").isEmpty)
    }

    /// 3.8 and R20: the report's text when its through changed since the talker last got it, else the unchanged line; the cues
    /// accepted but not drawn after it.
    @Test func theBoardLineFollowsTheReport() async throws {
        let (facts, lines) = try workedLines(room: .lesson, count: 1)
        let h = try CueHarness(facts: facts, purpose: .learn, mode: .text)
        try await h.startThroughIntro()
        let first = "On the board: first report."
        await h.engine.boardReport(BoardReport(through: 0, text: first))
        try await h.typed("One.", replies: "Okay.")
        #expect(h.state(1).contains(first))
        try await h.typed("Two.", replies: "Okay.")
        #expect(h.state(2).contains(InterviewEngine.reportUnchanged) && !h.state(2).contains(first))
        try await h.typed("Three.", replies: "\(lines[0]) Here.")
        let cue = String(lines[0].dropFirst("[BOARD ".count).dropLast())
        try await h.typed("Four.", replies: "Okay.")
        #expect(h.state(4).contains(cue), "a published cue the page hasn't reported yet")
        let second = "On the board: second report."
        await h.engine.boardReport(BoardReport(through: 1, text: second))
        try await h.typed("Five.", replies: "Okay.")
        #expect(h.state(5).contains(second) && !h.state(5).contains(cue))
    }

    /// A tag the page never performed (its call failed, or the page was not open) is told as refused drawings in a lesson, and is
    /// not listed as still to come.
    @Test func aTagThePageNeverPerformedIsToldAndNotWaiting() async throws {
        let (facts, lines) = try workedLines(room: .lesson, count: 1)
        let h = try CueHarness(facts: facts, purpose: .learn, mode: .text)
        try await h.startThroughIntro()
        try await h.typed("Show me.", replies: "\(lines[0]) Here.")
        let cue = String(lines[0].dropFirst("[BOARD ".count).dropLast())
        #expect(await h.engine.cuesNotDrawn() == [cue])
        let seq = try #require(await h.engine.currentSnapshot().boardDrawings.last?.id)
        await h.engine.boardCuesFailed(seq: seq, cues: [cue], reason: "not-open: no session")
        #expect(await h.engine.cuesNotDrawn().isEmpty)
        try await h.typed("Okay.", replies: "Go on.")
        let waitingLine = String(InterviewEngine.reportWaiting.prefix { $0 != "{" })
        #expect(h.state(2).contains("not-open") && !h.state(2).contains(waitingLine))
    }

    /// Every tag the reader reads is in the session log with what it kept and dropped, and the cue log follows each cue from
    /// the reader to its word and the page: the sentence it opens, the learner's message before it, and the page's verdict.
    @Test func theCueLogFollowsEachCueFromReaderToPage() async throws {
        let (facts, lines) = try workedLines(room: .lesson, count: 1)
        let bad = "[BOARD array a 3 2 4]"
        let h = try CueHarness(facts: facts, purpose: .learn, mode: .text)
        try await h.startThroughIntro()
        try await h.typed("Show me the first one.", replies: "Sure. \(bad) Not that. \(lines[0]) Here it is. What next?")
        let reads = h.sink.events.compactMap { event -> (String, [String], [Drop])? in
            if case .cuesRead(let tag, let kept, let drops) = event.kind { return (tag, kept, drops) }
            return nil
        }
        let cue = String(lines[0].dropFirst("[BOARD ".count).dropLast())
        #expect(reads.map(\.0) == [bad, lines[0]])
        #expect(reads[0].1.isEmpty && reads[0].2.map(\.code) == [.badFormat])
        #expect(reads[1].1 == [cue] && reads[1].2.isEmpty)

        let drawings = await h.engine.currentSnapshot().boardDrawings
        let seq = try #require(drawings.last?.id)
        let entries = CueLog.entries(
            events: h.sink.events, drawings: drawings,
            page: [seq: .performed([BoardResult(cue: cue, ok: false, code: "bad-target", hint: "no such part")])])
        #expect(entries.map(\.order) == [1, 2])
        #expect(entries[0].reader == .refused && entries[0].code == "bad-format" && entries[0].seq == nil)
        #expect(entries[0].sentence == "Not that.")
        #expect(entries[1].reader == .accepted && entries[1].cue == cue && entries[1].seq == seq && entries[1].drawnAt != nil)
        #expect(entries[1].sentence == "Here it is.")
        #expect(entries[1].learner == "Show me the first one.")
        #expect(entries[1].page == CueLogEntry.Page(ok: false, code: "bad-target", hint: "no such part"))
        #expect(entries[1].line?.contains("Here it is.") == true)
    }

    /// The board line costs little over a session: a full report only when it changed, the short line otherwise.
    @Test func theBoardLineStaysSmallOverTenTurns() async throws {
        let (facts, _) = try workedLines(room: .lesson, count: 1)
        let h = try CueHarness(facts: facts, purpose: .learn, mode: .text)
        try await h.startThroughIntro()
        let most = 400
        let long = String(repeating: "x", count: most)
        var total = 0
        for turn in 1...10 {
            if turn == 1 || turn == 6 { await h.engine.boardReport(BoardReport(through: turn, text: long)) }
            try await h.typed("Turn \(turn).", replies: "Okay.")
            let state = h.state(turn)
            total += state.contains(long) ? most : state.contains(InterviewEngine.reportUnchanged) ? InterviewEngine.reportUnchanged.count : 0
            #expect(state.contains(long) == (turn == 1 || turn == 6), "turn \(turn)")
        }
        #expect(total == 2 * most + 8 * InterviewEngine.reportUnchanged.count)
    }
}

/// What the host does around the reader (wave-1 findings C1, C3, C5): a mark waits within a reply for the show of its figure, a
/// mark on a figure the reply cleared or never showed is dropped and told, a refusal after a refused show is told as such, a
/// cue's words may hold the numbers the question states or its sentence says, and a page refusal reaches the next turn.
@Suite(.serialized) struct CueHostTests {
    static func report(_ ids: [String], through: Int = 0) -> BoardReport {
        BoardReport(through: through, figures: ids.map { BoardReport.Figure(id: $0, form: "row", title: $0, made: "menu") })
    }

    /// A lesson on a conformance sheet's facts, with a menu figure f of parts a and b beside the question's own.
    private func lesson(menu: Bool = true) async throws -> CueHarness {
        var (facts, _) = try workedLines(room: .lesson, count: 1)
        if menu, case .object(var object) = facts {
            object["figures"] = .array((object["figures"]?.arrayValue ?? []) + [["id": "f", "parts": ["a", "b"], "groups": []]])
            facts = .object(object)
        }
        let h = try CueHarness(facts: facts, purpose: .learn, mode: .text)
        try await h.startThroughIntro()
        return h
    }

    private func cues(_ h: CueHarness) async -> [String] {
        await h.drawn().flatMap { drawing -> [String] in
            if case .cues(let tag) = drawing { return tag.cues.map(\.text) }
            return []
        }
    }

    @Test func aMarkBeforeItsFiguresShowInOneReplyFollowsTheShow() async throws {
        let h = try await lesson()
        await h.engine.boardReport(Self.report([]))
        try await h.typed("Show me.", replies: "Look at [BOARD point f:a] this part. [BOARD show f] Here it is.")
        #expect(await cues(h) == ["show f", "point f:a"])
        #expect(await h.engine.drawingProblems.isEmpty)
    }

    @Test func aMarkOnAFigureTheReplyClearedIsDroppedAndTold() async throws {
        let h = try await lesson()
        await h.engine.boardReport(Self.report(["f"]))
        try await h.typed("Next.", replies: "[BOARD clear] A new one. Look at [BOARD point f:a] this part.")
        #expect(await cues(h) == ["clear"])
        try await h.typed("Okay.", replies: "Go on.")
        #expect(h.state(2).contains("not-shown: f was cleared earlier in this reply"), "\(h.state(2))")
    }

    /// A figure that is neither an input nor on the menu: nothing can put it up, so its cue waits and is told.
    @Test func aMarkOnAFigureNeverShownIsToldWhenTheReplyEnds() async throws {
        let h = try await lesson()
        await h.engine.boardReport(Self.report(["g"]))
        try await h.typed("Where?", replies: "Look at [BOARD point zz:a] this part, and [BOARD point g:b] that one.")
        #expect(await cues(h) == ["point g:b"])
        try await h.typed("Okay.", replies: "Go on.")
        #expect(h.state(2).contains("not-shown: zz is not on the board"), "\(h.state(2))")
    }

    /// `formats/cues.json` reading.shown: a mark on a menu figure or an input that isn't up goes with the cue that puts it up just
    /// before it, as the page's sure fix would, and a later plain show of it in the reply is dropped as changing nothing.
    @Test func aMarkOnAnInputOrAMenuFigureNotUpPutsItUpFirst() async throws {
        let h = try await lesson()
        await h.engine.boardReport(Self.report(["g"]))
        try await h.typed("Where?", replies: "Look at [BOARD point f:a] this part. [BOARD show f] There.")
        #expect(await cues(h) == ["show f", "point f:a"])
        #expect(await h.engine.drawingProblems.isEmpty)
        // An input: see of it goes first.
        let (facts, _) = try workedLines(room: .lesson, needs: { $0.tests }, count: 1)
        let l = try CueHarness(facts: facts, purpose: .learn, mode: .text)
        try await l.startThroughIntro()
        await l.engine.boardReport(Self.report([]))
        let input = try #require(await l.engine.inputFigures().inputs.first)
        try await l.typed("And there?", replies: "Look at [BOARD point \(input.figure):0] the first one.")
        #expect(await cues(l) == ["see \(input.name)", "point \(input.figure):0"])
        #expect(await l.engine.drawingProblems.isEmpty)
    }

    /// The same point again in its line, with nothing drawn between, is dropped: the soft mark is still there. In the next line
    /// it goes, since the line's end faded it.
    @Test func aPointTheLaserJustMadeIsDroppedUntilSomethingElseIsDrawn() async throws {
        let h = try await lesson()
        try await h.typed("Where?", replies: "Here [BOARD point f:a] this one, [BOARD point f:a] yes.")
        try await h.typed("This one?", replies: "Yes, [BOARD point f:a] that one. And [BOARD point f:b] this.")
        try await h.typed("And now?", replies: "[BOARD pointer f:b \"now\"] Now [BOARD point f:b] here.")
        #expect(await cues(h) == ["point f:a", "point f:a", "point f:b", "pointer f:b \"now\"", "point f:b"])
        #expect(h.guardNotes().contains { $0.contains("again") && $0.contains("point f:a") })
    }

    /// R5 of round three: show of a question's input is read as see of it, and a show of a figure that is neither on the menu
    /// nor made here is dropped with a hint that names a cue that works.
    @Test func aShowOfAnInputIsASeeAndAShowOfNothingNamesTheCueThatWorks() async throws {
        var found: (JSONValue, String)?
        for file in try CueConformanceTests.files(in: "sheets") {
            let facts = try CueConformanceTests.value(try #require(try CueConformanceTests.json(file)["facts"]))
            let passed = (facts["params"]?.arrayValue ?? []).first { $0["passed"]?.boolValue == true }
            if CueRights.has(facts: facts).tests, (facts["figures"]?.arrayValue ?? []).isEmpty, let name = passed?["name"]?.stringValue {
                found = (facts, name)
                break
            }
        }
        let (facts, name) = try #require(found)
        let h = try CueHarness(facts: facts, purpose: .learn, mode: .text)
        try await h.startThroughIntro()
        await h.engine.boardReport(Self.report([]))
        try await h.typed("Show me.", replies: "[BOARD show \(CueFigures.idFromName(name))] Here it is. [BOARD show zz] And this.")
        #expect(await cues(h) == ["see \(name)"])
        try await h.typed("Okay.", replies: "Go on.")
        #expect(h.state(2).contains("not-shown: zz is no stored figure, and this question's menu is empty; to put something up, write put \(name) = values"),
                "\(h.state(2))")
    }

    /// R6 of round three, in an interview only (`formats/cues.json` reading.idle): in a lesson a show of the figure in focus,
    /// already showing what it asks, goes to the page, which lights a whole map's group again or does nothing; the teacher is
    /// never told of it.
    @Test func aShowOfWhatIsUpGoesToThePageInALesson() async throws {
        let h = try await lesson()
        var report = Self.report(["g", "f"])
        report.focus = "f"
        await h.engine.boardReport(report)
        try await h.typed("Show me.", replies: "Look at [BOARD show f] this one.")
        try await h.typed("And?", replies: "Again [BOARD show f] this one.")
        #expect(await cues(h) == ["show f", "show f"])
        #expect(!h.state(2).contains("already in view"), "\(h.state(2))")
    }

    /// A note belongs to the figure in focus and leaves the focus there (figure.json engine.note): it is on the board for every
    /// check, a show of the figure still in focus after a note changes nothing and is dropped, a show of another figure or of the
    /// note itself goes, and a show of an ownerless note in focus, dropped as idle, still counts as touching that note (the
    /// figure's own id is told to the page with the reply, as an address aimed at).
    @Test func aNoteIsOnTheBoardAndLeavesTheFocusWhereItWas() async throws {
        let h = try await lesson()
        var report = Self.report(["g", "f", "note"])
        report.focus = "f"
        await h.engine.boardReport(report)
        try await h.typed("Show me.", replies: "Look at [BOARD show f] this one, and [BOARD show note] this.")
        #expect(await cues(h) == ["show f", "show note"], "a note counts as on the board; a lesson's show goes to the page")
        try await h.typed("And?", replies: "Look at [BOARD show g] that one.")
        #expect(await cues(h) == ["show f", "show note", "show g"], "another figure still goes")

        report.focus = "note"   // nothing was in focus when the note was sent: it took the focus
        report.through = await h.engine.currentSnapshot().boardDrawings.last?.id ?? 0
        await h.engine.boardReport(report)
        let before = await h.engine.currentSnapshot().teacherReplies
        try await h.typed("Again?", replies: "Look at [BOARD show note] that note.")
        #expect(await cues(h) == ["show f", "show note", "show g", "show note"], "in a lesson an idle show goes too")
        let aimed = await h.engine.currentSnapshot().aimed(after: before)
        #expect(aimed.isEmpty, "\(aimed)")
        try await h.typed("Then?", replies: "Look at [BOARD show f] this one.")
        #expect(await cues(h) == ["show f", "show note", "show g", "show note", "show f"])
    }

    /// `<id>-example` (figure.json engine.example): the figure a put of other values pushed aside is on the board under that id,
    /// which the reader never predicts or refuses by shape. It is named in no cue until the page's report lists it; then every
    /// check treats it as any figure on the board, and a name written with _ or capitals folds to it (reading.spelling).
    @Test func aFigureKeptAsItsExampleIsLearnedFromTheReport() async throws {
        let h = try await lesson()
        await h.engine.boardReport(Self.report(["f"]))
        try await h.typed("Back?", replies: "Back to [BOARD show f-example] the first one.")
        #expect(await cues(h).isEmpty, "not predicted: nothing has said f-example is there")
        try await h.typed("Okay.", replies: "Go on.")
        #expect(h.state(2).contains("not-shown: f-example is not on the menu and was not made in this session"), "\(h.state(2))")

        await h.engine.boardReport(Self.report(["f", "f-example"], through: await h.engine.currentSnapshot().boardDrawings.last?.id ?? 0))
        try await h.typed("Show it.", replies: "Back to [BOARD show f-example] the first one, and [BOARD point F_Example:a] this part.")
        #expect(await cues(h) == ["show f-example", "point f-example:a"], "shown, and its name folded as R7 reads any")
        try await h.typed("Okay.", replies: "Go on.")
        #expect(!h.state(4).contains("f-example is not"), "\(h.state(4))")
    }

    /// R4 of round three: the memory of the last point lasts to its line's end, and a change of the work ends it. A reply between,
    /// or a code edit, lets the same point go again.
    @Test func aPointRepeatsAfterAReplyBetweenOrAChangeOfTheWork() async throws {
        let h = try await lesson()
        try await h.typed("Where?", replies: "Here [BOARD point f:a] this one.")
        try await h.typed("Hmm.", replies: "Take your time.")
        try await h.typed("Lost again.", replies: "Look [BOARD point f:a] here.")
        await h.engine.codeChanged("x = 1")
        try await h.typed("And now?", replies: "Still [BOARD point f:a] here.")
        #expect(await cues(h) == ["point f:a", "point f:a", "point f:a"])
        #expect(!h.guardNotes().contains { $0.contains("again") })
    }

    /// C1 of round four: a point the page refused drew no laser, so it is not remembered; the same point on the next reply goes
    /// to the page again rather than being dropped as "the laser was just there". So does one after a tag the page never performed.
    @Test func aPointThePageRefusedIsNotRemembered() async throws {
        let h = try await lesson()
        try await h.typed("Where?", replies: "Here [BOARD point f:a] this one.")
        let first = try #require(await h.engine.currentSnapshot().boardDrawings.last)
        guard case .cues(let tag) = first.drawing else { Issue.record("a tag of cues"); return }
        let refused = BoardResponse(v: 1, id: "c1", ok: true, engine: nil, seq: first.id,
                                    results: [BoardResult(cue: "point f:a", ok: false, code: "bad-target", hint: "there is no a")],
                                    report: nil, error: nil)
        await BoardPageAnswer.applied(refused, seq: first.id, tag: tag, feedback: h.engine)
        try await h.typed("This one?", replies: "Yes, [BOARD point f:a] that one.")
        #expect(await cues(h) == ["point f:a", "point f:a"])
        #expect(!h.guardNotes().contains { $0.contains("again") }, "\(h.guardNotes())")

        let second = try #require(await h.engine.currentSnapshot().boardDrawings.last)
        guard case .cues(let again) = second.drawing else { Issue.record("a tag of cues"); return }
        await BoardPageAnswer.applied(nil, seq: second.id, tag: again, feedback: h.engine)
        try await h.typed("Still?", replies: "Yes, [BOARD point f:a] there.")
        #expect(await cues(h) == ["point f:a", "point f:a", "point f:a"])
        #expect(!h.guardNotes().contains { $0.contains("again") }, "\(h.guardNotes())")
    }

    /// C3 of round four: a put of the values its figure already shows changes nothing and is dropped, told once; so is a clear of
    /// that figure followed in the same tag by the same put, as one drop. Other values go, and a put after a clear in an earlier
    /// reply goes.
    @Test func aPutOfWhatIsAlreadyThereIsDroppedToldOnce() async throws {
        var found: (JSONValue, [String])?
        for file in try CueConformanceTests.files(in: "sheets") {
            let facts = try CueConformanceTests.value(try #require(try CueConformanceTests.json(file)["facts"]))
            if let pair = facts["put"]?.arrayValue?.compactMap(\.stringValue), pair.count == 2 { found = (facts, pair); break }
        }
        let (facts, put) = try #require(found)
        let (name, values) = (put[0], put[1])
        let id = CueFigures.idFromName(name)
        let h = try CueHarness(facts: facts, purpose: .learn, mode: .text)
        try await h.startThroughIntro()
        await h.engine.boardReport(Self.report([]))
        try await h.typed("Show me.", replies: "[BOARD put \(name) = \(values)] Take this one.")
        try await h.typed("And?", replies: "[BOARD put \(name) = \(values)] Look at it again.")
        try await h.typed("Hmm.", replies: "Fine.")
        #expect(h.state(3).contains("again: \(id) already shows these values"), "\(h.state(3))")
        try await h.typed("Again?", replies: "[BOARD clear \(id); put \(name) = \(values)] Once more.")
        #expect(await cues(h) == ["put \(name) = \(values)"])
        #expect(h.guardNotes().contains { $0.contains("told once before") && $0.contains("put \(name)") }, "\(h.guardNotes())")
        try await h.typed("Other?", replies: "[BOARD clear \(id)] Gone. [BOARD put \(name) = \(values)] Back.")
        #expect(await cues(h) == ["put \(name) = \(values)", "clear \(id)", "put \(name) = \(values)"], "a clear then a put in two tags is two cues")
    }

    /// The page's answer that a mark was taken off to make room reaches the teacher's next turn, as a refusal does, and once.
    @Test func aMarkTakenOffToMakeRoomIsToldOnTheNextTurn() async throws {
        let h = try await lesson()
        try await h.typed("Where?", replies: "[BOARD callout f:a \"third\"] This one.")
        let answer = try JSONDecoder().decode(BoardResponse.self, from: Data(#"""
            {"v":1,"id":"c1","ok":true,"seq":1,"results":[{"cue":"callout f:a \"third\"","ok":true,
             "did":"callout callout-3 on f; took off callout-1: a figure keeps 2 callouts"}],"report":{"through":1,"figures":[],"text":"a"}}
            """#.utf8))
        let tag = CueTag(text: "[BOARD callout f:a \"third\"]", cues: [Cue(verb: "callout", text: "callout f:a \"third\"")])
        _ = await BoardPageAnswer.applied(answer, seq: 1, tag: tag, feedback: h.engine)
        try await h.typed("And?", replies: "Go on.")
        try await h.typed("Then?", replies: "Next.")
        #expect(h.state(2).contains("took off callout-1: a figure keeps 2 callouts"), "\(h.state(2))")
        #expect(!h.state(3).contains("took off callout-1"), "told once")
    }

    @Test func aClearOfNothingIsDroppedAndTold() async throws {
        let h = try await lesson()
        await h.engine.boardReport(Self.report([]))
        try await h.typed("Done.", replies: "[BOARD clear] All of them pass. [BOARD clear g] Next.")
        #expect(await cues(h).isEmpty)
        try await h.typed("Okay.", replies: "Go on.")
        #expect(h.state(2).contains("not-shown: the board is already clear"), "\(h.state(2))")
        #expect(h.state(2).contains("not-shown: g is not on the board"), "\(h.state(2))")
    }

    @Test func withNoReportFromThePageEveryCueGoes() async throws {
        let h = try await lesson()
        try await h.typed("Where?", replies: "Look at [BOARD point f:a] this part.")
        #expect(await cues(h) == ["point f:a"])
    }

    @Test func aRefusalAfterARefusedShowIsToldAsFollowingIt() async throws {
        let h = try await lesson()
        await h.engine.drawingFailed(tag: "show f", reason: "too-big: the figure is wider than the board allows")
        await h.engine.drawingFailed(tag: "point f:a", reason: "bad-target: f is not on the board")
        let told = await h.engine.drawingProblems
        #expect(told.last?.contains("its show was refused (too-big") == true, "\(told)")
        await h.engine.boardReport(Self.report(["f"]))
        await h.engine.drawingFailed(tag: "point f:a", reason: "bad-target: no part a")
        #expect(await h.engine.drawingProblems.last == "point f:a: bad-target: no part a", "a report with f on the board ends it")
    }

    @Test func wordsMayHoldNumbersTheQuestionStatesOrTheSentenceSays() async throws {
        let h = try await lesson()
        let stated = try #require(CueReader.typedNumbers(Fixtures.dossier.examples[0].explanation ?? "").first)
        try await h.typed("Hmm.", replies: """
            [BOARD note "gap of \(stated)"] That gap matters. [BOARD note "37 left"] That leaves 37 of them. [BOARD note "41 left"] Then fewer.
            """)
        #expect(await cues(h) == ["note \"gap of \(stated)\"", "note \"37 left\""])
        #expect(h.guardNotes().contains { $0.contains("typed-number") && $0.contains("41") })
    }

    /// R1 of round three: a value matches in any written form. The learner spells it and the note writes digits; the sentence
    /// gives it with a word of scale; a constant of time with its unit is given; a value worked out from given ones is not.
    @Test func aValueMatchesInAnyWrittenForm() async throws {
        let h = try await lesson()
        try await h.typed("Can we try a twenty dollar order split three ways?", replies: """
            [BOARD note "$20 order"] Take one order. [BOARD note "100M a day"] Say there are a hundred million of them a day. \
            [BOARD note "86,400 s a day"] A day is that many seconds. [BOARD note "6.67 each"] Three ways leaves a remainder.
            """)
        #expect(await cues(h) == ["note \"$20 order\"", "note \"100M a day\"", "note \"86,400 s a day\""])
        #expect(h.guardNotes().contains { $0.contains("typed-number") && $0.contains("6.67 each") })
    }

    @Test func aPageRefusalReachesTheNextTurn() async throws {
        let h = try await lesson()
        try await h.typed("Show me.", replies: "[BOARD point f:a] Here.")
        let drawing = try #require(await h.engine.currentSnapshot().boardDrawings.last)
        guard case .cues(let tag) = drawing.drawing else { Issue.record("a tag of cues"); return }
        let response = BoardResponse(v: 1, id: "c1", ok: true, engine: nil, seq: drawing.id,
                                     results: [BoardResult(cue: "point f:a", ok: false, code: "bad-target", hint: "the grid has no a")],
                                     report: nil, error: nil)
        await BoardPageAnswer.applied(response, seq: drawing.id, tag: tag, feedback: h.engine)
        try await h.typed("Okay.", replies: "Go on.")
        #expect(h.state(2).contains("point f:a: bad-target: the grid has no a"), "\(h.state(2))")
    }
}
