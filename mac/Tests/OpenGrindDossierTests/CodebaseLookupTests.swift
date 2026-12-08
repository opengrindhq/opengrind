import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindDossier

// The assistant's lookups: the line it writes, what the room runs on the project, and the loop in the session. Every model is a
// fake (CodebaseSessionTests.swift): nothing here reaches a real model or an API key.

@Suite("Codebase: reading a lookup line")
struct CodebaseLookupLineTests {
    @Test func aLookupLineIsReadStrictly() {
        #expect(CodebaseLookup.parse("LOOKUP search def total") == .search(pattern: "def total", glob: nil))
        #expect(CodebaseLookup.parse("LOOKUP search add\\( in *.py") == .search(pattern: "add\\(", glob: "*.py"))
        #expect(CodebaseLookup.parse("LOOKUP search `a b` in `src/**`") == .search(pattern: "a b", glob: "src/**"))
        #expect(CodebaseLookup.parse("  \nLOOKUP read tally/counter.py 3-9\nand some more") == .read(path: "tally/counter.py", from: 3, to: 9))
        #expect(CodebaseLookup.parse("LOOKUP read `a.py`") == .read(path: "a.py", from: nil, to: nil))
        #expect(CodebaseLookup.parse("LOOKUP read a.py 12") == .read(path: "a.py", from: 12, to: nil))
        #expect(CodebaseLookup.parse("LOOKUP read a.py 12–40") == .read(path: "a.py", from: 12, to: 40))
        #expect(CodebaseLookup.parse("LOOKUP grep x") == .unknown)
        #expect(CodebaseLookup.parse("LOOKUP search ") == .unknown)
        #expect(CodebaseLookup.parse("Let me look.\n\nLOOKUP read a.py") == .read(path: "a.py", from: nil, to: nil), "a short sentence before it is dropped")
        #expect(CodebaseLookup.parse("One.\nTwo.\nThree.\nLOOKUP read a.py") == nil, "an answer that ends in a lookup is an answer")
        #expect(CodebaseLookup.parse("Fix it:\n```\nx = 1\n```\nLOOKUP read a.py") == nil)
        #expect(CodebaseLookup.parse("Let me look.\nLOOKUP read a.py\nthen more") == nil, "the lookup comes first or last")
        #expect(CodebaseLookup.parse("lookup read a.py") == nil)
        #expect(CodebaseLookup.parse("The answer is in a.py.") == nil)
    }

    @Test func aReplyMayAskForSeveralLookups() {
        #expect(CodebaseLookup.lookupLines("LOOKUP search a\nLOOKUP read b.py 1-9\n\nLOOKUP read c.py\nThe answer.")
            == ["LOOKUP search a", "LOOKUP read b.py 1-9", "LOOKUP read c.py"], "what follows them is dropped")
        #expect(CodebaseLookup.lookupLines("I'll look.\nLOOKUP search a\nLOOKUP read b.py") == ["LOOKUP search a", "LOOKUP read b.py"])
        #expect(CodebaseLookup.lookupLines("I'll look.\nLOOKUP search a\nThen.\nLOOKUP read b.py").isEmpty, "lookups in an answer's middle are an answer")
        #expect(CodebaseLookup.lookupLines("LOOKUP a\nLOOKUP b\nLOOKUP c\nLOOKUP d").count == 4, "all are read; a round runs the first three")
        #expect(CodebaseLookup.lookupLines("The answer.").isEmpty)
    }

    @Test func lookupsAreReadOnlyWhereTheProtocolPutsThem() {
        #expect(CodebaseLookup.lookupLines("Write it like this:\n```\nLOOKUP read a.py\n```").isEmpty, "a fenced line in an answer")
        #expect(CodebaseLookup.lookupLines("```\nLOOKUP read a.py\n```").isEmpty)
        #expect(CodebaseLookup.lookupLines("Let me check both.\nLOOKUP search a\nLOOKUP read b.py")
            == ["LOOKUP search a", "LOOKUP read b.py"], "a short preface, then lookups")
        #expect(CodebaseLookup.lookupLines("LOOKUP search a\n\nLOOKUP read b.py") == ["LOOKUP search a", "LOOKUP read b.py"], "a blank line between")
    }

    @Test func aStreamingReplyIsCutOnceItsLookupsAreAsked() {
        let notYet = [
            "", "LOOK", "LOOKUP search a", "LOOKUP search a\n", "LOOKUP search a\nLOO", "LOOKUP search a\nLOOKUP read b.py",
            "LOOKUP search a\n\n", "LOOKUP a\nLOOKUP b\nLOOKUP c\n", "LOOKUP a\nLOOKUP b\nLOOKUP c\nLOOK", "Let me look.\nLOOKUP search a\nmore",
            "The answer.\n",
        ]
        for partial in notYet { #expect(!CodebaseLookup.lookupsComplete(partial), "\(partial)") }
        let done = ["LOOKUP search a\nT", "LOOKUP search a\n\nThe answer", "LOOKUP search a\nLOOKUPS", "LOOKUP a\nLOOKUP b\nLOOKUP c\nLOOKUP d",
                    "LOOKUP a\nLOOKUP b\nLOOKUP c\nThe"]
        for partial in done { #expect(CodebaseLookup.lookupsComplete(partial), "\(partial)") }
    }

    @Test func aReplyThatMayStillBeALookupIsHeldBack() {
        for partial in ["", "  ", "LOO", "LOOKUP", "LOOKUP read", "\nLOOKUP search x"] { #expect(CodebaseLookup.mayBeLookup(partial), "\(partial)") }
        for partial in ["Look", "The", "LOOKUPS are", "lookup"] { #expect(!CodebaseLookup.mayBeLookup(partial), "\(partial)") }
    }
}

@Suite("Codebase: running a lookup")
struct CodebaseLookupRunTests {
    static func project(_ files: [String: String]) -> BuildProject {
        BuildProject(language: .python, files: files, entry: files.keys.sorted()[0])
    }

    @Test func aZeroWidthPatternStillFindsLinesForTheLookup() {
        // A line counts when the pattern matches it at all, a match of no length too.
        let p = Self.project(["a.py": "a\n\nb\n"])
        let search = CodebaseLookup.run(.search(pattern: "^$", glob: nil), in: p, readLines: 200)
        #expect(search.results == 1 && search.result == "1 match for `^$`:\na.py:2: ")
        #expect(CodebaseLookup.run(.search(pattern: "$", glob: nil), in: p, readLines: 200).results == 3)
    }

    @Test func aSearchGivesAtMost50MatchesWithTheirLines() {
        let lines = (1...120).map { "x = \($0)" }.joined(separator: "\n") + "\n"
        let long = "    y = '" + String(repeating: "a", count: 300) + "'\n"
        let p = Self.project(["a.py": lines, "b.py": long])
        let search = CodebaseLookup.run(.search(pattern: "x =", glob: nil), in: p, readLines: 200)
        #expect(search.results == 120 && search.problem == nil)
        #expect(search.result.hasPrefix("120 matches for `x =`; the first 50:"))
        #expect(search.result.contains("\na.py:50: x = 50") && !search.result.contains("a.py:51:"))
        #expect(search.summary == "Searched for `x =` · 120 results")
        let one = CodebaseLookup.run(.search(pattern: "y =", glob: nil), in: p, readLines: 200)
        let shown = one.result.split(separator: "\n")[1]
        #expect(shown.hasPrefix("b.py:1: y = 'aaa") && shown.hasSuffix("…") && shown.count == "b.py:1: ".count + 201, "trimmed and cut at 200")
        #expect(one.summary == "Searched for `y =` · 1 result")
        let none = CodebaseLookup.run(.search(pattern: "zzz", glob: nil), line: "LOOKUP search zzz", in: p, readLines: 200)
        #expect(none.results == 0 && none.result == "No matches for `zzz`." && none.problem == nil)
    }

    @Test func aGlobNarrowsTheFiles() {
        let p = Self.project(["src/a.py": "hit\n", "src/deep/b.py": "hit\n", "src/c.java": "hit\n", "README.txt": "hit\n"])
        func count(_ glob: String) -> Int {
            CodebaseLookup.run(.search(pattern: "hit", glob: glob), in: p, readLines: 200).results
        }
        #expect(count("*.py") == 2, "a glob with no folder matches a name anywhere")
        #expect(count("src/*.py") == 1)
        #expect(count("src/**/*.py") == 2)
        #expect(count("src/") == 3)
        #expect(count("{*.java,*.txt}") == 2)
        #expect(count("src/[!a]*") == 1)
        #expect(count("*.go") == 0)
        #expect(GlobMatcher("**/b.py").matches("src/deep/b.py") && GlobMatcher("**/b.py").matches("b.py"))
        let search = CodebaseLookup.run(.search(pattern: "hit", glob: "*.py"), in: p, readLines: 200)
        #expect(search.result.hasPrefix("2 matches for `hit` in files matching `*.py`:"))
        #expect(search.summary == "Searched for `hit` in `*.py` · 2 results")
    }

    @Test func aReadGivesNumberedLinesAndSaysWhenItCuts() {
        let text = (1...300).map { "line \($0)" }.joined(separator: "\n")
        let p = Self.project(["src/deep/b.py": text, "a/x.py": "", "b/x.py": "one\n"])
        let some = CodebaseLookup.run(.read(path: "src/deep/b.py", from: 215, to: 260), in: p, readLines: 200)
        #expect(some.result.hasPrefix("src/deep/b.py, lines 215-260 of 300:\n215: line 215\n"))
        #expect(some.results == 46 && some.summary == "Read b.py, lines 215–260")
        let all = CodebaseLookup.run(.read(path: "./src/deep/b.py", from: nil, to: nil), in: p, readLines: 200)
        #expect(all.results == 200 && all.result.hasSuffix("200: line 200\n(Cut at 200 lines. Read from line 201 for more.)"))
        let end = CodebaseLookup.run(.read(path: "deep/b.py", from: 290, to: 900), in: p, readLines: 200)
        #expect(end.results == 11 && end.to == 300, "a path's ending names the one file it ends")
        let one = CodebaseLookup.run(.read(path: "b/x.py", from: nil, to: nil), in: p, readLines: 200)
        #expect(one.summary == "Read x.py, line 1")
        let empty = CodebaseLookup.run(.read(path: "a/x.py", from: nil, to: nil), in: p, readLines: 200)
        #expect(empty.results == 0 && empty.result == "a/x.py is empty.")
    }

    @Test func aBadPatternOrPathIsAShortErrorNotACrash() {
        let p = Self.project(["a/x.py": "one\n", "b/x.py": "two\n"])
        let bad = CodebaseLookup.run(.search(pattern: "(", glob: nil), line: "LOOKUP search (", in: p, readLines: 200)
        #expect(bad.results == 0 && bad.problem == "not a valid pattern" && bad.result.hasPrefix("Error:"))
        #expect(bad.summary == "Searched for `(` · not a valid pattern")
        let missing = CodebaseLookup.run(.read(path: "nope.py", from: nil, to: nil), in: p, readLines: 200)
        #expect(missing.problem == "no such file" && missing.result.contains("Paths are as the file list gives them."))
        #expect(missing.summary == "Tried to read nope.py · no such file")
        let twice = CodebaseLookup.run(.read(path: "x.py", from: nil, to: nil), in: p, readLines: 200)
        #expect(twice.problem == "no such file" && twice.result.contains("Did you mean a/x.py, b/x.py?"))
        let past = CodebaseLookup.run(.read(path: "a/x.py", from: 5, to: 9), in: p, readLines: 200)
        #expect(past.problem == "past the end of the file" && past.result.contains("has 1 lines"))
        let unknown = CodebaseLookup.run(.unknown, line: "LOOKUP fetch x", in: p, readLines: 200)
        #expect(unknown.problem != nil && unknown.summary == "Tried a lookup it can't make" && unknown.action(prompt: 1) == nil)
    }
}

@Suite("Codebase: the assistant's lookups")
@MainActor
struct CodebaseLookupLoopTests {
    static func session(_ model: CodebaseFakeModel, format: CodebaseFormat = .inheritedProject) throws -> CodebaseSession {
        try CodebaseSession(question: CodebasePages.question(), format: format, language: .python, runner: CodebaseFakeRunner(),
                            clock: ManualClock(), assistant: CodebasePages.assistant(model))
    }

    @Test func theAssistantLooksThingsUpThenAnswers() async throws {
        let model = CodebaseFakeModel("LOOKUP search def add", "LOOKUP read tally/counter.py 1-3\nIt will say...", "add at tally/counter.py:5 does nothing.")
        let session = try Self.session(model)
        let turn = try await session.ask("Why does total stay at zero?")
        #expect(turn.reply.text == "add at tally/counter.py:5 does nothing." && turn.state == .done)
        #expect(turn.lookups.map(\.summary) == ["Searched for `def add` · 1 result", "Read counter.py, lines 1–3"])
        #expect(turn.lookups[0].result == "1 match for `def add`:\ntally/counter.py:5: def add(self, word):")
        #expect(turn.lookups[1].line == "LOOKUP read tally/counter.py 1-3", "what follows a lookup line is dropped")
        #expect(session.log.lines.map(\.action.kind) == ["prompt", "lookup", "lookup", "reply"])
        #expect(session.log.lines[1].action == .lookup(prompt: 1, tool: .search, target: "def add", results: 1))
        #expect(session.log.lines[2].action == .lookup(prompt: 1, tool: .read, target: "tally/counter.py", results: 3))
        #expect(turn.lookups.map(\.logLine) == [2, 3])
        // Each call carries the lookups so far: the line as the assistant's, the result as the next message.
        let last = try #require(model.requests.last).messages
        #expect(last.map(\.role) == [.user, .assistant, .user, .assistant, .user])
        #expect(last[1].text == "LOOKUP search def add" && last[2].text == turn.lookups[0].result && last[4].text.hasPrefix("tally/counter.py, lines 1-3 of 6:"))
        // The next prompt carries the turn with its lookups as history.
        try await session.ask("And total?")
        #expect(model.requests.last?.messages.map(\.role) == [.user, .assistant, .user, .assistant, .user, .assistant, .user])
        // Saved with the chat; a turn saved before lookups still reads.
        let data = try JSONEncoder().encode(turn)
        #expect(try JSONDecoder().decode(CodebaseChatTurn.self, from: data) == turn)
        var old = try #require(JSONSerialization.jsonObject(with: data) as? [String: Any])
        old.removeValue(forKey: "lookups")
        #expect(try JSONDecoder().decode(CodebaseChatTurn.self, from: JSONSerialization.data(withJSONObject: old)).lookups.isEmpty)
    }

    @Test func lookupsStopAtEightAndTheModelIsToldToAnswer() async throws {
        let model = CodebaseFakeModel(
            "LOOKUP search a", "LOOKUP search b", "LOOKUP search c", "LOOKUP search d", "LOOKUP search e", "LOOKUP search f",
            "LOOKUP search g", "LOOKUP search h", "LOOKUP search i", "The answer.")
        let session = try Self.session(model)
        let turn = try await session.ask("Look everywhere")
        #expect(turn.lookups.count == 8 && turn.reply.text == "The answer.")
        #expect(model.requests.count == 10)
        #expect(turn.lookups[7].result.hasSuffix(try CodebaseAssistantPrompt.lookupsSpent()), "the last result says it was the last")
        #expect(!turn.lookups[6].result.contains("No lookups are left"))
        let told = try #require(model.requests.last).messages
        #expect(told.suffix(2).map(\.text) == ["LOOKUP search i", try CodebaseAssistantPrompt.lookupsSpent()], "a ninth isn't run")
        #expect(session.log.lines.filter { $0.action.kind == "lookup" }.count == 8)

        // One that still asks after being told gets its line shown as the answer, not run.
        let stubborn = CodebaseFakeModel(
            "LOOKUP search a", "LOOKUP search b", "LOOKUP search c", "LOOKUP search d", "LOOKUP search e", "LOOKUP search f",
            "LOOKUP search g", "LOOKUP search h", "LOOKUP search i", "LOOKUP search j")
        let again = try await Self.session(stubborn).ask("Look everywhere")
        #expect(again.lookups.count == 8 && again.reply.text == "LOOKUP search j" && stubborn.requests.count == 10)
    }

    @Test func aLookupReadsTheFilesAsTheyAreNow() async throws {
        let model = CodebaseFakeModel("LOOKUP search edited", "Seen.", "LOOKUP search edited", "Gone.")
        let session = try Self.session(model)
        session.edit(file: "tally/counter.py", text: "class Counter:\n    edited now\n")
        let first = try await session.ask("What changed?")
        #expect(first.lookups[0].result.contains("tally/counter.py:2: edited now"))
        session.edit(file: "tally/counter.py", text: "class Counter:\n    pass\n")
        let second = try await session.ask("And now?")
        #expect(second.lookups[0].results == 0, "the second lookup sees the second edit")
        #expect(first.lookups[0].results == 1, "an earlier turn keeps what it found then")
    }

    @Test func aLineThatIsNoLookupItCanMakeIsNeitherCountedNorLogged() async throws {
        let model = CodebaseFakeModel("LOOKUP fetch everything", "Fine.")
        let session = try Self.session(model)
        let turn = try await session.ask("Help")
        #expect(turn.lookups.map(\.summary) == ["Tried a lookup it can't make"] && turn.reply.text == "Fine.")
        #expect(model.requests.last?.messages.last?.text.hasPrefix("Error: `LOOKUP fetch everything` is not a lookup, so it didn't count.") == true)
        #expect(session.log.lines.map(\.action.kind) == ["prompt", "reply"])
        #expect(!turn.lookups[0].counts)

        // Eight real lookups still follow it; a reply of such lines is still one of the eight rounds, so they can't go on forever.
        let rounds = ["LOOKUP search s1\nLOOKUP search s2\nLOOKUP search s3", "LOOKUP search s4\nLOOKUP search s5\nLOOKUP search s6",
                      "LOOKUP search s7\nLOOKUP search s8"]
        let after = try await Self.session(CodebaseFakeModel(script: ["LOOKUP fetch x"] + rounds + ["Done."])).ask("Look")
        #expect(after.lookups.filter(\.counts).count == 8 && after.reply.text == "Done.")
        let stuck = CodebaseFakeModel(script: Array(repeating: "LOOKUP fetch x", count: 9) + ["Done."])
        let looping = try await Self.session(stuck).ask("Look")
        #expect(looping.lookups.count == 8 && looping.reply.text == "Done." && stuck.requests.count == 10)
    }

    @Test func severalLookupsInOneReplyRunTogether() async throws {
        let model = CodebaseFakeModel("LOOKUP search def add\nLOOKUP read tally/counter.py 1-3", "add at tally/counter.py:5 does nothing.")
        let session = try Self.session(model)
        let turn = try await session.ask("Why does total stay at zero?")
        #expect(model.requests.count == 2 && turn.reply.text == "add at tally/counter.py:5 does nothing.")
        #expect(turn.lookups.map(\.summary) == ["Searched for `def add` · 1 result", "Read counter.py, lines 1–3"])
        #expect(turn.lookups.map(\.round) == [1, 1])
        #expect(session.log.lines.map(\.action.kind) == ["prompt", "lookup", "lookup", "reply"])
        // The round goes back as one pair: the lines as the assistant wrote them, the results together in the same order.
        let sent = try #require(model.requests.last).messages
        #expect(sent.map(\.role) == [.user, .assistant, .user])
        #expect(sent[1].text == "LOOKUP search def add\nLOOKUP read tally/counter.py 1-3")
        #expect(sent[2].text == turn.lookups[0].result + "\n\n" + turn.lookups[1].result)
        #expect(sent[2].cacheBreakpoint && !sent[0].cacheBreakpoint, "the conversation's end is cached for the next call")
        // A turn saved before rounds (no round on its lookups) goes back a pair per lookup, as it went then.
        var old = turn
        for i in old.lookups.indices { old.lookups[i].round = nil }
        #expect(CodebaseAssistantPrompt.messages(old.lookups).count == 4)
    }

    @Test func aRoundRunsAtMostThreeAndNoMoreThanTheLookupsLeft() async throws {
        let model = CodebaseFakeModel(
            "LOOKUP search a\nLOOKUP search b\nLOOKUP search c\nLOOKUP search d", "LOOKUP search e\nLOOKUP search f\nLOOKUP search g",
            "LOOKUP search h\nLOOKUP search i\nLOOKUP search j", "The answer.")
        let turn = try await Self.session(model).ask("Look everywhere")
        #expect(turn.lookups.map(\.line) == ["a", "b", "c", "e", "f", "g", "h", "i"].map { "LOOKUP search \($0)" })
        #expect(turn.lookups.map(\.round) == [1, 1, 1, 2, 2, 2, 3, 3])
        #expect(turn.lookups[2].result.hasSuffix("(Only the first 3 lookups of a reply are run. Ask again for the rest if you still need them.)"))
        #expect(turn.lookups[7].result.hasSuffix(try CodebaseAssistantPrompt.lookupsSpent()), "the round that spends the last says so")
        #expect(!turn.lookups[5].result.contains("No lookups are left"))
        #expect(model.requests.count == 4 && turn.reply.text == "The answer.")
    }

    @Test func aFencedLookupLineInAnAnswerIsNotRun() async throws {
        let answer = "Write it like this:\n```\nLOOKUP read tally/counter.py\n```"
        let model = CodebaseFakeModel(answer)
        let session = try Self.session(model)
        let turn = try await session.ask("How do I ask you to read a file?")
        #expect(turn.lookups.isEmpty && model.requests.count == 1 && turn.raw == answer)
        #expect(session.log.lines.map(\.action.kind) == ["prompt", "reply"])
    }

    @Test func aPrefaceThenLookupsRunsTheLookups() async throws {
        let model = CodebaseFakeModel("Let me check both.\nLOOKUP search def add\n\nLOOKUP read tally/counter.py 1-3", "Done.")
        let turn = try await Self.session(model).ask("Why?")
        #expect(turn.lookups.map(\.line) == ["LOOKUP search def add", "LOOKUP read tally/counter.py 1-3"] && turn.reply.text == "Done.")
        #expect(turn.lookups.map(\.round) == [1, 1] && model.requests.count == 2)
    }

    @Test func aReplyIsReadNoFurtherOnceItsLookupsAreAsked() async throws {
        let model = CodebaseFakeModel("LOOKUP search def add\nThe answer is that add does nothing at all, which a long reply would go on to say.", "Done.")
        let turn = try await Self.session(model).ask("Why?")
        #expect(turn.lookups.map(\.line) == ["LOOKUP search def add"] && turn.reply.text == "Done." && turn.cut == nil)
        let first = model.read[0]
        #expect(first.read < first.of / 2, "the stream was left once a line that is no lookup began")
        #expect(model.read[1].read == model.read[1].of, "an answer is read to its end")
    }

    @Test func continueKeepsTheLookupsBeforeTheCutReply() async throws {
        let model = CodebaseFakeModel("LOOKUP read solution.py", "Half", " and the rest.").ending(.endTurn, .maxTokens, .endTurn)
        let session = try Self.session(model)
        let first = try await session.ask("Explain")
        #expect(first.cut == .limit && first.lookups.count == 1 && first.reply.text == "Half")
        let turn = try await session.continueReply()
        #expect(turn.raw == "Half and the rest." && turn.lookups == first.lookups)
        let sent = try #require(model.requests.last).messages
        #expect(sent.map(\.role) == [.user, .assistant, .user, .assistant, .user])
        #expect(sent[1].text == "LOOKUP read solution.py" && sent[3].text == "Half" && sent[4].text.contains("stopped before it was finished"))
    }

    @Test func theAssessmentsSnippetRuleStillHoldsAfterALookup() async throws {
        let long = (1...10).map { "    step_\($0)()" }.joined(separator: "\n")
        let model = CodebaseFakeModel("LOOKUP read solution.py", "Try:\n```python\n\(long)\n```")
        let session = try Self.session(model, format: .assessment)
        let turn = try await session.ask("Write it all")
        #expect(turn.reply.cutBlocks == [0] && !turn.reply.text.contains("step_\((CodebaseFormat.assessment.assistant?.codeBlockLines ?? 0) + 1)()"))
        #expect(try #require(model.requests.first).system.map(\.text).joined().contains("LOOKUP read <path>"))
    }
}
