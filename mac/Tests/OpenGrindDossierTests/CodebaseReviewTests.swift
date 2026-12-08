import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindDossier

/// What the first review of the Codebase core found, each kept fixed.
@Suite("Codebase: review fixes")
@MainActor
struct CodebaseReviewTests {
    static func noHiddenTests() throws -> CodebaseQuestion {
        var object = try JSONSerialization.jsonObject(with: CodebasePages.page()) as! [String: Any]
        var tests = object["tests"] as! [String: Any]
        tests["hidden"] = nil
        object["tests"] = tests
        return try CodebasePage.question(page: JSONSerialization.data(withJSONObject: object))
    }

    @Test func submitWaitsForTheHiddenTests() async throws {
        let session = try CodebaseSession(question: Self.noHiddenTests(), format: .assessment, language: .python, runner: CodebaseFakeRunner(),
                                          clock: ManualClock(), assistant: CodebasePages.assistant(CodebaseFakeModel()))
        await #expect(throws: CodebaseSessionError.hiddenTestsMissing) { try await session.submit() }
    }

    @Test func aConversationOfSeveralTurnsStillHoldsNothingHeldBack() async throws {
        let long = (1...9).map { "    step_\($0)()" }.joined(separator: "\n")
        let model = CodebaseFakeModel("First:\n```python\n\(long)\n```", "Second.", "Third.")
        let runner = CodebaseFakeRunner()
        let session = try CodebaseSession(question: CodebasePages.question(), format: .assessment, language: .python, runner: runner,
                                          clock: ManualClock(), assistant: CodebasePages.assistant(model))
        try await session.ask("Write add for me")
        _ = await session.run()
        session.edit(file: "tally/counter.py", text: "class Counter:\n    changed\n")
        try await session.ask("And now?")
        try await session.ask("Anything else?")
        #expect(model.requests.count == 3)
        for request in model.requests {
            let sent = (request.system.map(\.text) + request.messages.map(\.text)).joined(separator: "\n")
            for held in ["skips every word", "T1", "reference-only", "hid-fix", "big-scale", "ex-fix", "every word given"] {
                #expect(!sent.contains(held), "\(held) reached the assistant")
            }
            #expect(!sent.contains("Cut to 6 lines"), "the cut note is the person's, never the model's")
        }
        // The model reads its own reply back as it wrote it; the person saw it cut.
        let last = try #require(model.requests.last).messages.map(\.text).joined()
        #expect(last.contains("step_9()"))
        #expect(!session.chat[0].reply.text.contains("step_9()"))
        #expect(try #require(model.requests.last).system.map(\.text).joined().contains("changed"), "each request has the files as they are then")
    }

    @Test func tildeFencesAndWindowsLineBreaksAreCutToo() {
        let body = (1...9).map { "x\($0)" }
        let tilde = CodebaseReply(raw: "~~~\n" + body.joined(separator: "\n") + "\n~~~\nafter", codeBlockLines: 6)
        #expect(tilde.codeBlocks == [body.prefix(6).joined(separator: "\n")] && !tilde.text.contains("x7") && tilde.text.contains("after"))
        let crlf = CodebaseReply(raw: "```\r\n" + body.joined(separator: "\r\n") + "\r\n```", codeBlockLines: 6)
        #expect(crlf.cutBlocks == [0] && !crlf.text.contains("x7"))
        // A ``` line inside a ~~~ block doesn't close it.
        let mixed = CodebaseReply(raw: "~~~\na\n```\nb\n~~~", codeBlockLines: nil)
        #expect(mixed.codeBlocks == ["a\n```\nb"])
    }

    @Test func aWindowsFileIsReadAtItsLinesToo() throws {
        let text = (1...250).map { "line \($0)" }.joined(separator: "\r\n") + "\r\n"
        let project = BuildProject(language: .python, files: ["a.py": text], entry: "a.py")
        let read = CodebaseLookup.run(.read(path: "a.py", from: nil, to: nil), line: "LOOKUP read a.py", in: project, readLines: 200)
        #expect(read.result.contains("200: line 200\n") && !read.result.contains("201: line 201") && read.result.contains("of 250"))
        #expect(!read.result.contains("\r"))
    }

    @Test func closingBracketsAloneAreNobodysPaste() {
        let block = "    }\n}\n"
        #expect(!CodebasePasteMatch.matches("}\n}", block: block))
        #expect(!CodebasePasteMatch.matches("  }\n}", block: "if x {\n  y()\n  }\n}"))
        #expect(CodebasePasteMatch.matches("  y()\n  }", block: "if x {\n  y()\n  }\n}"))
        #expect(CodebasePasteMatch.matches("a\r\nb", block: "a\nb"))
    }
}
