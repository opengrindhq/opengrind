import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindDossier

// What the person attaches to a prompt: the open file, @ files, ⌘K's lines and a failing test. Every model is a fake
// (CodebaseSessionTests.swift): nothing here reaches a real model or an API key.

@Suite("Codebase: what an attachment sends")
struct CodebaseContextSendTests {
    static func project(_ files: [String: String]) -> BuildProject {
        BuildProject(language: .python, files: files, entry: files.keys.sorted()[0])
    }

    @Test func aFileThatFitsGoesWholeWithNumberedLines() throws {
        let p = Self.project(["a/x.py": "one\ntwo\nthree\n"])
        let sent = try #require(CodebaseContext.attach(.file(path: "a/x.py", around: 2), in: p, readLines: 200))
        #expect(sent.kind == .file && sent.target == "a/x.py" && sent.from == 1 && sent.to == 3 && sent.of == 3 && !sent.repeated)
        #expect(sent.text == "a/x.py, lines 1-3 of 3, as it was when attached with message 1:\n1: one\n2: two\n3: three")
        #expect(sent.summary == "Attached x.py, lines 1–3" && sent.lineCount == 3)
        #expect(CodebaseContext.attach(.file(path: "gone.py", around: nil), in: p, readLines: 200) == nil, "a file no longer there sends nothing")
        #expect(CodebaseContext.attach(.file(path: "e.py", around: nil), in: Self.project(["e.py": ""]), readLines: 200)?.text == "e.py is empty.")
    }

    @Test func aLongFileSendsTheLinesAroundTheCursor() throws {
        #expect(CodebaseContext.window(count: 500, around: 250, limit: 200) == 150...349)
        #expect(CodebaseContext.window(count: 500, around: nil, limit: 200) == 1...200, "no cursor: the top")
        #expect(CodebaseContext.window(count: 500, around: 490, limit: 200) == 301...500, "kept inside the file")
        #expect(CodebaseContext.window(count: 50, around: 40, limit: 200) == 1...50)
        #expect(CodebaseContext.window(count: 0, around: 1, limit: 200) == nil)
        let text = (1...300).map { "x\($0)" }.joined(separator: "\n")
        let sent = try #require(CodebaseContext.attach(.file(path: "big.py", around: 150), in: Self.project(["big.py": text]), readLines: 200))
        #expect(sent.from == 50 && sent.to == 249 && sent.text.hasPrefix("big.py, lines 50-249 of 300 (the lines around their cursor), as it was when attached with message 1:\n50: x50"))
    }

    @Test func pickedLinesSendThoseLinesCutToTheLimit() throws {
        let text = (1...300).map { "x\($0)" }.joined(separator: "\n")
        let p = Self.project(["big.py": text])
        let sent = try #require(CodebaseContext.attach(.lines(CodebaseLines(path: "big.py", first: 12, last: 14), picked: nil), in: p, readLines: 200))
        #expect(sent.kind == .lines && sent.text == "big.py, lines 12-14 of 300 (the lines they picked), as it was when attached with message 1:\n12: x12\n13: x13\n14: x14")
        let long = try #require(CodebaseContext.attach(.lines(CodebaseLines(path: "big.py", first: 1, last: 290), picked: nil), in: p, readLines: 200))
        #expect(long.from == 1 && long.to == 200)
        // ⌘K's snapshot goes under the numbers the lines had then, whatever was typed above them since.
        let snap = try #require(CodebaseContext.attach(.lines(CodebaseLines(path: "big.py", first: 12, last: 13), picked: ["old 12", "old 13"]), in: p, readLines: 200, turn: 4))
        #expect(snap.text == "big.py, lines 12-13 of 300 (the lines they picked, as they were when picked), as it was when attached with message 4:\n12: old 12\n13: old 13")
    }

    @Test func aFailureSendsItsNameMessageAndPlace() throws {
        let note = CodebaseFailureNote(CodebaseAppRun.Line(kind: .failed, title: "createsABooking", message: "expected 201 but was 500", place: "src/test/BookingTest.java:42"))
        #expect(note == CodebaseFailureNote(test: "createsABooking", message: "expected 201 but was 500", path: "src/test/BookingTest.java", line: 42))
        #expect(note.place == "src/test/BookingTest.java:42" && note.question == "Why does createsABooking fail?")
        let sent = try #require(CodebaseContext.attach(.failure(note), in: Self.project(["a.py": ""]), readLines: 200))
        #expect(sent.kind == .failure && sent.target == "createsABooking" && sent.lineCount == 0)
        #expect(sent.text == "A failing test from their last run, as the room showed it.\nTest: createsABooking\nPlace: src/test/BookingTest.java:42\nMessage:\nexpected 201 but was 500")
        #expect(sent.summary == "Attached the failing test createsABooking")
        let long = CodebaseFailureNote(test: "t", message: (1...100).map(String.init).joined(separator: "\n"))
        let cut = try #require(CodebaseContext.attach(.failure(long), in: Self.project(["a.py": ""]), readLines: 200))
        #expect(cut.text.hasSuffix("\n40"), "a long message is cut at 40 lines")
    }

    @Test func theSameTextTheChatHoldsGoesAsANote() throws {
        let p = Self.project(["a.py": "one\n"])
        let first = try #require(CodebaseContext.attach(.file(path: "a.py", around: nil), in: p, readLines: 200))
        let again = try #require(CodebaseContext.attach(.file(path: "a.py", around: nil), in: p, readLines: 200, turn: 2, earlier: [first]))
        #expect(again.repeated && again.text == "a.py, lines 1-1, unchanged since it was attached with message 1.")
        #expect(again.summary == "Attached a.py, line 1 (already in the chat)")
        let changed = try #require(CodebaseContext.attach(.file(path: "a.py", around: nil), in: Self.project(["a.py": "two\n"]), readLines: 200, turn: 2, earlier: [first]))
        #expect(!changed.repeated && changed.text.hasSuffix("1: two"), "a changed file goes again")
        // A, then B, then A again: only the newest block counts, so A goes whole again.
        let back = try #require(CodebaseContext.attach(.file(path: "a.py", around: nil), in: p, readLines: 200, turn: 3, earlier: [first, changed]))
        #expect(!back.repeated && back.text.hasSuffix("1: one"))
    }

    @Test func blocksOlderThanTheLastTurnsAreLeftOut() {
        func file(_ turn: Int, _ line: String, repeated: Bool = false) -> CodebaseAttached {
            CodebaseAttached(kind: .file, target: "a.py", from: 1, to: 1, of: 1, text: repeated ? "a.py, lines 1-1, unchanged" : "a.py \(turn)\n1: \(line)", repeated: repeated, turn: turn)
        }
        let turns: [(prompt: String, attached: [CodebaseAttached])] = [
            ("one", [file(1, "x")]), ("two", [file(2, "y")]), ("three", [file(3, "y", repeated: true)]), ("four", []), ("five", [file(5, "z")]),
        ]
        let sent = CodebaseContext.messages(turns)
        #expect(sent[0] == "<attached>\n(a.py, lines 1-1, attached with message 1: left out here. Look it up if you need it.)\n</attached>\n\none")
        #expect(sent[1].contains("attached with message 2: left out here"))
        #expect(sent[2] == "<attached>\na.py 2\n1: y\n</attached>\n\nthree", "a kept note whose block is left out gets the block back")
        #expect(sent[3] == "four" && sent[4] == "<attached>\na.py 5\n1: z\n</attached>\n\nfive")
        #expect(CodebaseContext.messages(Array(turns.prefix(3)))[2].contains("unchanged"), "a note whose block is kept stays a note")
    }

    @Test func theMessagePutsEachAttachmentBeforeThePrompt() {
        let a = CodebaseAttached(kind: .file, target: "a.py", from: 1, to: 1, of: 1, text: "a.py, lines 1-1 of 1, as it is now:\n1: x")
        #expect(CodebaseContext.message("Why?", attached: []) == "Why?")
        #expect(CodebaseContext.message("Why?", attached: [a]) == "<attached>\na.py, lines 1-1 of 1, as it is now:\n1: x\n</attached>\n\nWhy?")
        #expect(CodebaseAttached.compact(what: .file, target: "a.py", lines: 40) == "they attached the file a.py: 40 lines")
        #expect(CodebaseAttached.compact(what: .failure, target: "t", lines: 0) == "they attached the failing test `t`")
    }
}

@Suite("Codebase: the chips in the assistant's field")
struct CodebasePromptContextTests {
    static let project = BuildProject(language: .python, files: ["a.py": "a\n", "b.py": "b\n", "c.py": "c\n", "d.py": "d\n", "e.py": "e\n"], entry: "a.py")

    @Test func theOpenFileFollowsTheActiveTabUntilTakenOff() {
        var context = CodebasePromptContext()
        #expect(context.openFile(active: "a.py", in: Self.project) == "a.py")
        #expect(context.openFile(active: "b.py", in: Self.project) == "b.py", "it follows the tab")
        #expect(context.openFile(active: "nope.py", in: Self.project) == nil && context.openFile(active: nil, in: Self.project) == nil)
        context.followsOpenFile = false
        #expect(context.openFile(active: "a.py", in: Self.project) == nil && context.offersOpenFile(active: "a.py", in: Self.project))
        context.followsOpenFile = true
        context.sent()
        #expect(context.openFile(active: "a.py", in: Self.project) == "a.py", "sending keeps it")
    }

    @Test func pickedLinesWinOverTheOpenFile() {
        var context = CodebasePromptContext()
        context.lines = CodebaseLines(path: "a.py", first: 1, last: 1)
        #expect(context.openFile(active: "a.py", in: Self.project) == nil)
        #expect(context.attachments(active: "a.py", cursor: 1, in: Self.project) == [.lines(CodebaseLines(path: "a.py", first: 1, last: 1), picked: nil)])
        context.pick(CodebaseLines(path: "b.py", first: 1, last: 1), in: Self.project)
        #expect(context.picked == ["b"] && context.attachments(active: nil, cursor: nil, in: Self.project) == [.lines(CodebaseLines(path: "b.py", first: 1, last: 1), picked: ["b"])])
        context.sent()
        #expect(context.lines == nil)
    }

    @Test func atFilesAreThreeAtMostAndGoAfterTheOpenFile() {
        var context = CodebasePromptContext()
        #expect(context.add("b.py") && !context.add("b.py") && context.add("c.py") && context.add("d.py"))
        #expect(!context.add("e.py") && !context.canAddFile, "three at most")
        context.failure = CodebaseFailureNote(test: "t", message: "m")
        #expect(context.attachments(active: "a.py", cursor: 4, in: Self.project) == [
            .file(path: "a.py", around: 4), .file(path: "b.py", around: nil), .file(path: "c.py", around: nil), .file(path: "d.py", around: nil),
            .failure(CodebaseFailureNote(test: "t", message: "m")),
        ])
        #expect(context.openFile(active: "b.py", in: Self.project) == nil, "a file an @ attached isn't the open file's chip too")
        context.remove("c.py")
        #expect(context.files == ["b.py", "d.py"])
        context.sent()
        #expect(context.files.isEmpty && context.failure == nil)
    }

    @Test func chipsFollowARenameAndGoWithADelete() {
        var context = CodebasePromptContext()
        context.add("b.py"); context.add("c.py")
        context.pick(CodebaseLines(path: "b.py", first: 1, last: 1), in: Self.project)
        context.moved("b.py", to: "pkg/b.py")
        #expect(context.files == ["pkg/b.py", "c.py"] && context.lines?.path == "pkg/b.py" && context.picked == ["b"])
        context.deleted("pkg/b.py")
        #expect(context.files == ["c.py"] && context.lines == nil && context.picked == nil)
    }

    @Test func anAskKeepsAHalfTypedPrompt() {
        let note = CodebaseFailureNote(test: "t", message: "m")
        #expect(CodebasePromptContext.askPrompt(draft: "  ", note: note) == "Why does t fail?")
        #expect(CodebasePromptContext.askPrompt(draft: "I think the clock", note: note) == "I think the clock")
    }

    @Test func anAtAtTheEndOpensThePicker() {
        #expect(CodebasePromptContext.mention(in: "@") == "")
        #expect(CodebasePromptContext.mention(in: "look at @app") == "app")
        #expect(CodebasePromptContext.mention(in: "mail a@b") == nil, "inside a word it is no mention")
        #expect(CodebasePromptContext.mention(in: "@app and") == nil, "a space ends it")
        #expect(CodebasePromptContext.mention(in: "no at") == nil)
        #expect(CodebasePromptContext.droppingMention("look at @app") == "look at ")
        #expect(CodebasePromptContext.droppingMention("plain") == "plain")
        var context = CodebasePromptContext()
        context.add("b.py")
        #expect(context.picks("", paths: ["a.py", "b.py", "c.py"]) == ["a.py", "c.py"], "an attached file isn't offered")
        #expect(context.picks("c", paths: ["a.py", "b.py", "c.py"]) == ["c.py"])
    }
}

@Suite("Codebase: attaching to a prompt")
@MainActor
struct CodebaseContextSessionTests {
    @Test func anAttachedFileGoesWithThePromptAndIsLogged() async throws {
        let model = CodebaseFakeModel("It adds nothing: tally/counter.py:5-6.", "Still the same.")
        let session = try CodebaseLookupLoopTests.session(model)
        let turn = try await session.ask("What does add do?", attaching: [.file(path: "tally/counter.py", around: nil)])
        #expect(turn.prompt == "What does add do?" && turn.attached.map(\.summary) == ["Attached counter.py, lines 1–6"])
        #expect(session.log.lines.map(\.action.kind) == ["prompt", "attach", "reply"])
        #expect(session.log.lines[1].action == .attach(prompt: 1, what: .file, target: "tally/counter.py", lines: 6))
        #expect(turn.attached.first?.logLine == 2)
        let sent = try #require(model.requests.last?.messages.last?.text)
        #expect(sent.hasPrefix("<attached>\ntally/counter.py, lines 1-6 of 6, as it was when attached with message 1:\n1: class Counter:") && sent.hasSuffix("</attached>\n\nWhat does add do?"))
        // The next prompt carries the first with what was attached, and the same file unchanged goes as a note.
        let second = try await session.ask("And now?", attaching: [.file(path: "tally/counter.py", around: nil)])
        #expect(second.attached.first?.repeated == true)
        let messages = try #require(model.requests.last).messages
        #expect(messages[0].text.contains("1: class Counter:") && messages[2].text.hasPrefix("<attached>\ntally/counter.py, lines 1-6, unchanged since it was attached with message 1."))
        // Saved with the chat; a turn saved before attachments still reads.
        let data = try JSONEncoder().encode(turn)
        #expect(try JSONDecoder().decode(CodebaseChatTurn.self, from: data) == turn)
        var old = try #require(JSONSerialization.jsonObject(with: data) as? [String: Any])
        old.removeValue(forKey: "attached")
        #expect(try JSONDecoder().decode(CodebaseChatTurn.self, from: JSONSerialization.data(withJSONObject: old)).attached.isEmpty)
    }

    @Test func aFailureIsAttachedAndTheRightsStayInAnAssessment() async throws {
        let long = (1...10).map { "    step_\($0)()" }.joined(separator: "\n")
        let model = CodebaseFakeModel("Try:\n```python\n\(long)\n```")
        let session = try CodebaseLookupLoopTests.session(model, format: .assessment)
        let note = CodebaseFailureNote(test: "ex-fix", message: "expected 1, got 0")
        let turn = try await session.ask(note.question, attaching: [.failure(note), .file(path: "tally/counter.py", around: nil)])
        #expect(turn.attached.map(\.kind) == [.failure, .file])
        #expect(session.log.lines.map(\.action.kind) == ["prompt", "attach", "attach", "reply"])
        #expect(session.log.lines[1].action == .attach(prompt: 1, what: .failure, target: "ex-fix", lines: 0))
        #expect(turn.reply.cutBlocks == [0], "the snippet rule holds with context attached")
        let lines = try JSONSerialization.jsonObject(with: Data(try session.log.jsonLines().split(separator: "\n")[1].utf8)) as? [String: Any]
        #expect(lines?["kind"] as? String == "attach" && lines?["what"] as? String == "failure" && lines?["target"] as? String == "ex-fix")
        #expect(try CodebaseWorkLog.parse(jsonLines: session.log.jsonLines()) == session.log)
    }

    @Test func twoChipsThatSendTheSameTextSendItOnce() async throws {
        let model = CodebaseFakeModel("Fine.")
        let session = try CodebaseLookupLoopTests.session(model)
        let turn = try await session.ask("Look", attaching: [.file(path: "solution.py", around: nil), .file(path: "solution.py", around: 1), .file(path: "gone.py", around: nil)])
        #expect(turn.attached.count == 1 && session.log.lines.filter { $0.action.kind == "attach" }.count == 1)
    }
}
