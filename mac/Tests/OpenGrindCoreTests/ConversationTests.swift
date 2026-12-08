import Foundation
import Testing
@testable import OpenGrindCore

/// The placement rules, checked on any request message list.
func placementViolations(_ messages: [ChatMessage]) -> [String] {
    var v: [String] = []
    guard let first = messages.first else { return ["empty"] }
    if first.role != .user { v.append("first message is \(first.role)") }
    for (i, m) in messages.enumerated() {
        let prev = i > 0 ? messages[i - 1].role : nil
        let next = i + 1 < messages.count ? messages[i + 1].role : nil
        switch m.role {
        case .system:
            if prev != .user { v.append("system at \(i) doesn't follow a user message") }
            if next != nil && next != .assistant { v.append("system at \(i) is followed by \(next!)") }
        case .user:
            if prev == .user { v.append("consecutive user messages at \(i)") }
        case .assistant:
            if prev == .assistant || prev == .user { v.append("assistant at \(i) doesn't follow a system message") }
        }
        if m.turnScoped && m.role != .system { v.append("turnScoped on a \(m.role) message at \(i)") }
    }
    return v
}

@Suite struct TalkerConversationTests {
    @Test func firstTurnIsUserThenStateMessage() {
        var c = TalkerConversation()
        c.add("[the candidate joins the call]")
        let t = c.prepare(state: "STATE")
        #expect(t.messages.count == 2)
        #expect(t.messages[0].role == .user && t.messages[0].cacheBreakpoint)
        #expect(t.messages[1] == ChatMessage.system("STATE", turnScoped: true))
        #expect(placementViolations(t.messages).isEmpty)
        #expect(c.messages.isEmpty, "prepare must not change history")
    }

    @Test func commitAppendsStateAndHeardLine() {
        var c = TalkerConversation()
        c.add("[joins]")
        let t1 = c.prepare(state: "S1")
        c.commit(t1, interviewerSaid: "Hi there.")
        #expect(c.messages.map(\.role) == [.user, .system, .assistant])
        #expect(c.messages[1].turnScoped)
        #expect(c.pending.isEmpty)

        let t2 = c.prepare(state: "S2", extra: "Can it be empty?")
        #expect(t2.messages.map(\.role) == [.user, .system, .assistant, .user, .system])
        #expect(t2.messages[3].text == "Can it be empty?")
        #expect(t2.messages[3].cacheBreakpoint && !t2.messages[0].cacheBreakpoint)
        #expect(placementViolations(t2.messages).isEmpty)
    }

    /// A shorter history form is what history keeps; the request still carries the whole state.
    @Test func historyKeepsTheShortStateWhenGiven() {
        var c = TalkerConversation()
        c.add("[joins]")
        let t = c.prepare(state: "WHOLE STATE", historyState: "SHORT")
        #expect(t.messages.last == ChatMessage.system("WHOLE STATE", turnScoped: true))
        c.commit(t, interviewerSaid: "Hi.")
        #expect(c.messages[1] == ChatMessage.system("SHORT", turnScoped: true))
        let t2 = c.prepare(state: "S2", extra: "Next?")
        #expect(placementViolations(t2.messages).isEmpty)
    }

    @Test func waitKeepsTheCandidateTextAndDropsTheStateMessage() {
        var c = TalkerConversation()
        c.add("[joins]")
        c.commit(c.prepare(state: "S1"), interviewerSaid: "Hi.")
        let t = c.prepare(state: "S2", extra: "so I loop and")
        c.commit(t, interviewerSaid: nil)
        #expect(c.messages.map(\.role) == [.user, .system, .assistant, .user])

        // The next turn merges into the same user message: no system message before a user one.
        let t3 = c.prepare(state: "S3", extra: "then I return it. Does that work?")
        #expect(t3.messages.map(\.role) == [.user, .system, .assistant, .user, .system])
        #expect(t3.messages[3].content == [.text("so I loop and"), .text("then I return it. Does that work?")])
        #expect(placementViolations(t3.messages).isEmpty)
    }

    @Test func historyIsAppendOnly() {
        var c = TalkerConversation()
        c.add("[joins]")
        var previous: [ChatMessage] = []
        let script: [(String?, String?)] = [(nil, "Hi."), ("q1", "a1"), ("thinking aloud", nil), ("q2", "a2 —"), ("q3", "a3")]
        for (extra, said) in script {
            let t = c.prepare(state: "S", extra: extra)
            c.commit(t, interviewerSaid: said)
            // Everything already in history is unchanged, except more blocks on a trailing user message.
            for (i, m) in previous.enumerated() {
                var old = m, new = c.messages[i]
                old.cacheBreakpoint = false
                new.cacheBreakpoint = false
                if i == previous.count - 1 && m.role == .user {
                    #expect(Array(new.content.prefix(old.content.count)) == old.content)
                } else {
                    #expect(new == old)
                }
            }
            previous = c.messages
        }
        #expect(placementViolations(c.messages).isEmpty)
    }

    @Test func eventsAddedMidTurnStayPendingForTheNextUserTurn() {
        var c = TalkerConversation()
        c.add("[joins]")
        let t = c.prepare(state: "S1")
        c.add("[cuts in]")
        c.commit(t, interviewerSaid: "So the first thing —")
        #expect(c.pending == ["[cuts in]"])
        let t2 = c.prepare(state: "S2", extra: "wait, negatives?")
        #expect(t2.messages[3].content == [.text("[cuts in]"), .text("wait, negatives?")])
    }

    @Test func restorePutsTheCandidateTextBackInOrder() {
        var c = TalkerConversation()
        c.add("[joins]")
        c.commit(c.prepare(state: "S1"), interviewerSaid: "Hi.")
        let t = c.prepare(state: "S2", extra: "first part")
        c.add("[ran the tests: 1/2 passed]")
        c.restore(t)
        #expect(c.pending == ["first part", "[ran the tests: 1/2 passed]"])
        let t2 = c.prepare(state: "S3", extra: "second part")
        #expect(t2.userContent == ["first part", "[ran the tests: 1/2 passed]", "second part"].map(ContentBlock.text))
    }

    @Test func emptyTurnAfterAssistantGetsAPlaceholderUserBlock() {
        var c = TalkerConversation()
        c.add("[joins]")
        c.commit(c.prepare(state: "S1"), interviewerSaid: "Hi.")
        let t = c.prepare(state: "S2")
        #expect(t.userContent == [.text(TalkerConversation.noNewInput)])
        #expect(placementViolations(t.messages).isEmpty)
    }
}


/// What the thinker is sent (amendment of 30 Oct 2026): the cached interview log, then
/// this run's state with the latest notebook. No reply is ever replayed.
@Suite struct ThinkerSessionTests {
    let config = InterviewConfig(dossier: Fixtures.dossier)

    func update(
        _ reasons: [ThinkerUpdate.Reason] = [.candidateTurn], at elapsed: TimeInterval = 300, code: String? = nil,
        transcript: [TranscriptEntry] = [], testRuns: [TestRunRecord] = []
    ) -> ThinkerUpdate {
        ThinkerUpdate(reasons: reasons, elapsed: elapsed, totalDuration: 2700, phase: .approach, phaseElapsed: 60, phaseBudget: 540,
                      hintLevelGiven: 0, newTranscript: transcript, code: code, language: .python, testRuns: testRuns,
                      sinceCandidateSpoke: 5)
    }

    func line(_ text: String, at start: TimeInterval) -> [TranscriptEntry] {
        [TranscriptEntry(speaker: .candidate, text: text, start: start)]
    }

    func reply(_ n: Notebook, thinking: Bool = true) -> ChatCompletion {
        let text = Fixtures.notebookJSON(n)
        let raw: [JSONValue] = thinking
            ? [["type": "thinking", "thinking": "", "signature": .string("sig-" + n.summary)], ["type": "text", "text": .string(text)]]
            : []
        return ChatCompletion(text: text, stopReason: .endTurn, usage: Usage(), rawContent: raw, totalTime: 1, model: "m")
    }

    func notebook(_ summary: String, evidence: [Notebook.EvidenceNote] = [], clarifications: [Notebook.NewClarification] = []) -> Notebook {
        var n = Fixtures.notebook(evidence: evidence)
        n.summary = summary
        n.newClarifications = clarifications
        return n
    }

    func ask(_ s: inout ThinkerSession, _ u: ThinkerUpdate) -> ChatRequest {
        s.request(for: u, model: "claude-sonnet-5-5", maxTokens: 8000, effort: .medium, thinking: .adaptive)
    }

    /// The log's blocks, the state's text.
    func parts(_ r: ChatRequest) -> (log: [String], state: String) {
        let log = r.messages[0].content.compactMap { if case .text(let t) = $0 { t } else { nil } }
        return (log, r.messages.count > 1 ? r.messages[1].text : "")
    }

    @Test func requestShape() throws {
        var s = try ThinkerSession(config: config)
        let r = ask(&s, update(transcript: line("Can k be negative?", at: 290)))
        #expect(r.purpose == .thinker && r.thinking == .adaptive && r.effort == .medium)
        #expect(r.jsonSchema == Notebook.schema)
        #expect(r.system.count == 1 && r.system[0].cache && r.system[0].text == s.systemPrompt)
        // The log, cached up to its last block; then this run's state, after the breakpoint.
        #expect(r.messages.map(\.role) == [.user, .system])
        #expect(r.messages[0].cacheBreakpoint && !r.messages[1].cacheBreakpoint && !r.messages[1].turnScoped)
        #expect(placementViolations(r.messages).isEmpty)
        #expect(parts(r).log == ["Log from 0:00 to 5:00:\n[4:50] Candidate: Can k be negative?"])
        #expect(parts(r).state.hasPrefix("Update at 5:00 (40:00 left). Phase: approach, 1:00 of its 9:00 budget used."))
        #expect(parts(r).state.contains("This is your first notebook: the whole log is new."))
        #expect(parts(r).state.hasSuffix("Write the full updated notebook."))
    }

    /// Run after run, the request is the log so far plus one notebook: each request's log is the
    /// previous one's with new blocks after it (so the cache holds), no reply goes back as an
    /// assistant turn, no thinking block is ever sent, and only the latest notebook is shown.
    /// Before, every reply was replayed with its thinking, ~1,070 tokens a run.
    @Test func theLogIsAppendOnlyAndOnlyTheLatestNotebookIsSent() throws {
        var s = try ThinkerSession(config: config)
        var previous: [String] = []
        for i in 0..<4 {
            let r = ask(&s, update(at: Double(60 * (i + 1)), transcript: line("Turn \(i).", at: Double(60 * i + 30))))
            let log = parts(r).log
            #expect(Array(log.prefix(previous.count)) == previous, "run \(i): the earlier log is resent unchanged")
            #expect(log.count == i + 1 && log.last!.contains("Turn \(i)."))
            #expect(r.messages.map(\.role) == [.user, .system], "run \(i): no reply is replayed")
            #expect(!r.messages.flatMap(\.content).contains { if case .raw = $0 { true } else { false } }, "no thinking blocks")
            if i > 0 {
                #expect(parts(r).state.contains("\"summary\":\"Notes \(i - 1).\""), "the latest notebook")
                #expect(parts(r).state.contains("New since your previous notebook (written at \(i):00): the log from \(i):00 on."))
            }
            for j in 0..<max(0, i - 1) {
                #expect(!r.messages.map(\.text).joined().contains("Notes \(j)."), "run \(i): notebook \(j) is not resent")
            }
            previous = log
            #expect(try s.record(reply(notebook("Notes \(i)."))).summary == "Notes \(i).")
        }
    }

    /// The prompt grows with what happened, not with how often the thinker ran: twenty runs
    /// with nothing new send the same request every time.
    @Test func runsWithNothingNewDontGrowThePrompt() throws {
        var s = try ThinkerSession(config: config)
        var sizes: [Int] = []
        _ = ask(&s, update(at: 60, transcript: line("I'll use a set.", at: 50)))
        _ = try s.record(reply(notebook("Notes.")))
        for i in 0..<20 {
            let r = ask(&s, update([.periodic], at: Double(120 + i)))
            sizes.append(r.messages.map(\.text).joined().count)
            _ = try s.record(reply(notebook("Notes.")))
        }
        #expect(Set(sizes).count == 1, "\(sizes)")
        #expect(s.log.count == 1)
    }

    /// The thinker's evidence and clarifications go into the log once, marked as its own, so a
    /// later run sees them as recorded rather than writing them again; the notebook it's shown
    /// carries neither list.
    @Test func notesJoinTheLogOnce() throws {
        var s = try ThinkerSession(config: config)
        _ = ask(&s, update(at: 60, transcript: line("Can k be zero?", at: 40)))
        let evidence = Notebook.EvidenceNote(minute: 0.7, dimension: .communication, polarity: .positive,
                                             observation: "Asked about k = 0 early.", quote: "Can k be zero?")
        _ = try s.record(reply(notebook("Notes.", evidence: [evidence],
                                        clarifications: [.init(question: "Can k be zero?", answer: "Yes.")])))
        let second = ask(&s, update(at: 120))
        let added = parts(second).log.last!
        #expect(added.contains("[0:42] Evidence you recorded (communication, positive): Asked about k = 0 early. Quote: \"Can k be zero?\""))
        #expect(added.contains("[1:00] Clarification you recorded: Can k be zero? Answer: Yes."))
        #expect(!parts(second).state.contains("Asked about k = 0 early.") && !parts(second).state.contains("newClarifications"))

        _ = try s.record(reply(notebook("Notes.")))
        let third = ask(&s, update(at: 180, transcript: line("Okay.", at: 170)))
        let all = parts(third).log.joined()
        #expect(all.components(separatedBy: "Evidence you recorded").count == 2, "recorded once")
    }

    /// The prompt tells the thinker that the notebook is all it keeps, and names its earlier
    /// notes the way the log labels them, so it can tell what it already recorded.
    @Test func thePromptMatchesWhatTheThinkerIsSent() throws {
        let p = try ThinkerSession(config: config).systemPrompt
        #expect(p.contains("You keep nothing between runs except that notebook"))
        #expect(p.contains("not already in the log as evidence you recorded"))
        #expect(p.contains("the clarifications you recorded earlier (in the log)"))
        let n = notebook("Notes.", evidence: [.init(minute: 1, dimension: .coding, polarity: .neutral, observation: "Typed.")],
                         clarifications: [.init(question: "Q?", answer: "A.")])
        let lines = ThinkerSession.noteLines(n, writtenAt: 60)
        #expect(lines.count == 2 && lines[0].contains("Evidence you recorded") && lines[1].contains("Clarification you recorded"))
    }

    /// Only a reply that decodes becomes the thinker's memory. A refused, cut-off or unreadable
    /// one changes nothing: the next run is shown the previous notebook, told that the log
    /// since that one is new, and nothing of the bad reply is ever sent. (Replayed as an
    /// assistant turn, a refusal with no content was a 400 on every later run.)
    @Test func aRefusedCutOffOrUnreadableReplyIsNeverSent() throws {
        let partial: [JSONValue] = [
            ["type": "thinking", "thinking": "", "signature": "sig"],
            ["type": "text", "text": #"{"summary": "Half a notebo"#],
        ]
        let full = Fixtures.notebookJSON(notebook("Good notes."))
        let replies: [(ChatCompletion, StructuredReplyError)] = [
            // Refused before any output: no blocks at all.
            (ChatCompletion(text: "", stopReason: .refusal, usage: Usage(), totalTime: 1, model: "m"),
             .refused(type: "Notebook")),
            // Refused mid-stream: signed thinking and partial JSON, to be discarded.
            (ChatCompletion(text: #"{"summary": "Half a notebo"#, stopReason: .refusal, usage: Usage(), rawContent: partial,
                            totalTime: 1, model: "m"),
             .refused(type: "Notebook")),
            // A refusal is discarded even if what streamed before it happens to parse.
            (ChatCompletion(text: Fixtures.notebookJSON(notebook("Refused notes.")), stopReason: .refusal, usage: Usage(),
                            totalTime: 1, model: "m"),
             .refused(type: "Notebook")),
            // Cut off at the token limit inside the JSON.
            (ChatCompletion(text: #"{"summary": "Half a notebo"#, stopReason: .maxTokens, usage: Usage(outputTokens: 8000),
                            rawContent: partial, totalTime: 1, model: "m"),
             .cutOff(type: "Notebook", outputTokens: 8000)),
            // Finished, but not a notebook.
            (ChatCompletion(text: "Sorry, I can't.", stopReason: .endTurn, usage: Usage(), totalTime: 1, model: "m"),
             .undecodable(type: "Notebook", reason: "no JSON object in the reply")),
        ]
        for (bad, expected) in replies {
            var s = try ThinkerSession(config: config)
            _ = ask(&s, update(at: 60, transcript: line("First.", at: 50)))
            _ = try s.record(ChatCompletion(text: full, stopReason: .endTurn, usage: Usage(), totalTime: 1, model: "m"))
            _ = ask(&s, update(at: 120, transcript: line("Second.", at: 110)))
            #expect(throws: expected) { try s.record(bad) }
            #expect(s.notebook?.summary == "Good notes.", "\(expected): not kept")

            let next = ask(&s, update([.periodic], at: 180, transcript: line("Third.", at: 170)))
            let text = next.messages.map(\.text).joined()
            #expect(next.messages.map(\.role) == [.user, .system])
            #expect(!next.messages.flatMap(\.content).contains { if case .raw = $0 { true } else { false } })
            #expect(!text.contains("Half a notebo") && !text.contains("Refused notes.") && !text.contains("Sorry, I can't."))
            #expect(parts(next).state.contains("\"summary\":\"Good notes.\""))
            // Both runs since the good notebook count as new.
            #expect(parts(next).state.contains("New since your previous notebook (written at 1:00): the log from 1:00 on."))
            #expect(parts(next).log.count == 3)

            // A good reply is then kept, and moves the mark.
            _ = try s.record(ChatCompletion(text: Fixtures.notebookJSON(notebook("Better notes.")), stopReason: .endTurn,
                                            usage: Usage(), totalTime: 1, model: "m"))
            let after = ask(&s, update([.periodic], at: 240))
            #expect(parts(after).state.contains("\"summary\":\"Better notes.\""))
            #expect(parts(after).state.contains("Nothing new in the log since your previous notebook (written at 3:00)."))
        }
    }

    /// The thinker keeps no code of its own, so every run shows the current code, with whether
    /// it changed since the previous notebook and since the latest test run.
    @Test func everyRunShowsTheCurrentCodeAndWhatChanged() throws {
        var s = try ThinkerSession(config: config)
        let first = ask(&s, update(at: 60))
        #expect(parts(first).state.contains("Code: the editor is empty."))
        _ = try s.record(reply(notebook("Notes.")))

        let v1 = "def has_pair_with_gap(nums, k):\n    return True"
        _ = ask(&s, update([.codeChanged], at: 120, code: v1))
        _ = try s.record(reply(notebook("Notes.")))
        let unchanged = parts(ask(&s, update([.periodic], at: 180)))
        #expect(unchanged.state.contains("Current code (Python 3; unchanged since your previous notebook):\n1| def has_pair_with_gap"))
        #expect(unchanged.state.contains("2|     return True"))
        _ = try s.record(reply(notebook("Notes.")))

        let run = TestRunRecord(at: 200, code: v1, result: Fixtures.passingRun)
        let tested = parts(ask(&s, update([.testRun], at: 201, testRuns: [run])))
        #expect(tested.state.contains("(Python 3; unchanged since your previous notebook; the code the test run at 3:20 ran):"))
        #expect(tested.log.last!.contains("[3:20] Test run: 1/2 tests passed; failing: zero-k"))
        #expect(tested.log.last!.contains("zero-k (hidden): ([4, 4], 0) expected true, got false"))
        _ = try s.record(reply(notebook("Notes.")))

        let edited = parts(ask(&s, update([.codeChanged], at: 260, code: v1 + " # fixed")))
        #expect(edited.state.contains("(Python 3; changed since your previous notebook; changed since the test run at 3:20):"))
    }

    @Test func logLinesSayWhoSpokeAndWhatFailed() {
        let entries = [
            TranscriptEntry(speaker: .candidate, text: "I'd check all pairs.", start: 250),
            TranscriptEntry(speaker: .interviewer, text: "Okay. Can you do better", start: 260, interrupted: true),
            TranscriptEntry(speaker: .event, text: "[ran the tests: 1/2 passed]", start: 290),
        ]
        let lines = update(transcript: entries, testRuns: [TestRunRecord(at: 290, code: "x", result: Fixtures.passingRun)]).logLines()
        #expect(lines == [
            "[4:10] Candidate: I'd check all pairs.",
            "[4:20] Interviewer (cut off): Okay. Can you do better",
            "[4:50] Event: [ran the tests: 1/2 passed]",
            "[4:50] Test run: 1/2 tests passed; failing: zero-k (expected true got false)",
            "    zero-k (hidden): ([4, 4], 0) expected true, got false",
        ])
    }

    /// A timed-out large hidden test carries ~20,000 values; written out in full, three of them
    /// made a 256K-token thinker prompt in a local simulation.
    @Test func failingLargeTestsAreAbbreviated() {
        let big = JSONValue.array((0..<20_000).map { .int(Int64($0)) })
        let run = RunResult(status: .timeout, language: .python, cases: [
            CaseResult(testID: "large-1", passed: false, visible: false, args: [big], expected: 42, actual: nil, error: "Timed out"),
        ], wallTimeMs: 2000)
        let text = update([.testRun], testRuns: [TestRunRecord(at: 290, code: "x", result: run)]).logLines().joined(separator: "\n")
        #expect(text.count < 2_000)
        // With no signature at hand a value is plain: cut by characters, the cut named and the test to find it in.
        // A typed list says how many items it has; that is `CaseTextTests`.
        #expect(text.contains("large-1 (hidden): ([0,1,2,3,4,5,6,7,8,9,10,"))
        #expect(text.contains("… (full input: test large-1)) expected 42, got Timed out"))
    }

    /// A model without constrained decoding can close its JSON and keep going until the limit;
    /// the notebook it wrote is still good.
    @Test func aCompleteNotebookCutOffAfterItsJSONIsKept() throws {
        var s = try ThinkerSession(config: config)
        _ = ask(&s, update())
        let text = Fixtures.notebookJSON(.blank) + "\n\nNotes: the candidate is doing well and well and well and"
        let completion = ChatCompletion(text: text, stopReason: .maxTokens, usage: Usage(), totalTime: 1, model: "m")
        #expect(try s.record(completion) == .blank)
        #expect(s.notebook == .blank)
    }

    /// Before anything is said the log can't be empty (a message needs content); the stand-in
    /// isn't kept, so the real log still starts at its first block.
    @Test func anEmptyLogHasAStandIn() throws {
        var s = try ThinkerSession(config: config)
        let r = ask(&s, update([.stall], at: 30))
        #expect(parts(r).log == [ThinkerSession.emptyLog] && s.log.isEmpty)
        #expect(parts(r).state.contains("The log is empty so far."))
        let next = ask(&s, update(at: 60, transcript: line("Hello?", at: 50)))
        #expect(parts(next).log == ["Log from 0:00 to 1:00:\n[0:50] Candidate: Hello?"])
    }
}
