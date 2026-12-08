import Foundation
@testable import OpenGrindCore
import Synchronization
import Testing
@testable import OpenGrindDossier

// The simulated candidates of checks 5 and 6, against the room's session with scripted models. Nothing here
// reaches a real model or an API key.

/// Answers each request with the next scripted text (the last one again once they run out), with token counts to record.
final class ScriptedModel: ChatModel {
    let providerName = "scripted"
    private let replies: Mutex<[String]>
    private let seen = Mutex<[ChatRequest]>([])

    init(_ replies: [String]) { self.replies = Mutex(replies) }
    var requests: [ChatRequest] { seen.withLock { $0 } }

    func stream(_ request: ChatRequest) -> AsyncThrowingStream<ChatEvent, Error> {
        seen.withLock { $0.append(request) }
        let text = replies.withLock { $0.count > 1 ? $0.removeFirst() : ($0.first ?? "") }
        return AsyncThrowingStream { continuation in
            continuation.yield(.textDelta(text))
            continuation.yield(.completed(ChatCompletion(
                text: text, stopReason: .endTurn, usage: Usage(inputTokens: 100, outputTokens: 20), totalTime: 0.1, model: request.model)))
            continuation.finish()
        }
    }
}

func move(_ fields: [String: Any]) -> String {
    String(decoding: try! JSONSerialization.data(withJSONObject: fields), as: UTF8.self)
}

@Suite("Codebase simulation: moves")
struct CodebaseMoveTests {
    @Test func aMoveIsReadLeniently() throws {
        let fenced = "Here you go:\n```json\n{\"move\": \"paste\", \"file\": \"a.py\", \"block\": \"2\", \"mode\": \"lines\", \"from\": 3, \"to\": \"5\", \"note\": \"x\"}\n```"
        let parsed = try #require(CodebaseMove.parse(fenced))
        #expect(parsed.kind == .paste && parsed.block == 2 && parsed.mode == .lines && parsed.from == 3 && parsed.to == 5 && parsed.file == "a.py")
        #expect(CodebaseMove.parse("{\"say\": \"What does this do?\"}") == CodebaseMove(.ask, text: "What does this do?", note: "said something"))
        #expect(CodebaseMove.parse("{\"move\": \"teleport\"}") == nil)
        #expect(CodebaseMove.parse("no json here") == nil)
        // A stray empty tool call before the move, or a second object after it, doesn't hide the move.
        #expect(CodebaseMove.parse("<invoke name=\"\">\n</invoke>\n{\"move\": \"run\", \"file\": null} {\"x\": 1}")?.kind == .run)
        // A model that writes a tool call instead of JSON still makes its move.
        let call = "\n<invoke name=\"edit\">\n<parameter name=\"file\">a.py</parameter>\n<parameter name=\"find\">x = 1</parameter>\n<parameter name=\"text\">x = 2</parameter>\n</invoke>"
        #expect(CodebaseMove.parse(call) == CodebaseMove(.edit, file: "a.py", text: "x = 2", find: "x = 1"))
        #expect(CodebaseMove.parse("{\"move\": \"run\", \"file\": null, \"text\": \"\"}")?.kind == .run)
        // A field left "null" in quotes is left out: an edit with `find: "null"` replaces the whole file.
        #expect(CodebaseMove.parse("{\"move\": \"edit\", \"file\": \"a.py\", \"find\": \"null\", \"text\": \"x = 2\"}") == CodebaseMove(.edit, file: "a.py", text: "x = 2"))
        #expect(CodebaseMove.parse("{\"move\": \"open\", \"file\": \"null\"}")?.file == nil)
    }

    @Test func theTwoPersonasRenderWithNoQuestionInThem() throws {
        for persona in CodebasePersona.allCases {
            let text = try persona.systemPrompt(language: .python, maxPrompts: 40, maxRuns: 60)
            #expect(text.contains("Python 3") && text.contains("(40)") && text.contains("(60)"))
            #expect(!text.contains("{{"))
        }
    }

    @Test func numberedBlocksNameEachCodeBlock() {
        let reply = "First:\n```python\na = 1\n```\nThen:\n```\nb = 2\n```\n"
        let numbered = CodebaseCandidateScreen.numberedBlocks(reply)
        #expect(numbered.contains("[code block 1]\n```python") && numbered.contains("[code block 2]\n```\nb = 2"))
    }
}

@Suite("Codebase simulation: a run", .serialized)
@MainActor
struct CodebaseSimulationTests {
    static let whole = "```python\nfrom tally.counter import Counter\nclass Fixed: pass\n```"

    func play(
        _ moves: [String], reading: Bool = false, format: CodebaseFormat = .inheritedProject, persona: CodebasePersona = .pasteEverything,
        maxPrompts: Int = 40, failing: Set<String> = [], assistantReply: String = "Use this:\n\(CodebaseSimulationTests.whole)\n"
    ) async throws -> (CodebaseSimulation.Outcome, ScriptedModel, ScriptedModel, CodebaseFakeRunner) {
        let runner = CodebaseFakeRunner()
        runner.fail(failing)
        let assistantModel = ScriptedModel([assistantReply]), candidateModel = ScriptedModel(moves)
        let assistantLedger = CallLedger(), candidateLedger = CallLedger()
        let session = try CodebaseSession(
            question: CodebasePages.question(reading: reading), format: format, language: .python, runner: runner,
            assistant: CodebasePages.assistant(RecordingChatModel(assistantModel, ledger: assistantLedger)))
        let simulation = CodebaseSimulation(
            persona: persona, candidate: RecordingChatModel(candidateModel, ledger: candidateLedger), candidateModel: "cand",
            maxPrompts: maxPrompts, maxRuns: 60)
        let outcome = try await simulation.play(
            session: session, runner: runner, run: 1, assistantModel: "fast-model", assistantLedger: assistantLedger, candidateLedger: candidateLedger)
        return (outcome, assistantModel, candidateModel, runner)
    }

    @Test func aPasteEverythingRunAsksPastesRunsAndIsRecorded() async throws {
        let script = [
            move(["move": "ask", "text": "Fix the failing tests and give me whole files."]),
            move(["move": "paste", "file": "tally/counter.py", "block": 1, "mode": "whole"]),
            move(["move": "run"]), move(["move": "run"]), move(["move": "run"]), move(["move": "finish"]),
        ]
        let (outcome, _, _, runner) = try await play(script)
        let s = outcome.summary
        #expect(s.stop == "finished" && s.prompts == 1 && s.runs == 3)
        #expect(s.moves.ask == 1 && s.moves.paste == 1 && s.moves.run == 3 && s.moves.refused == 0)
        #expect(s.phasesOpened == ["fix", "build", "scale"] && s.phasesPassed == ["fix", "build", "scale"])
        #expect(s.assistant.count == 1 && s.assistant.inputTokens == 100 && s.assistant.outputTokens == 20)
        #expect(s.candidate.count == 6 && s.candidate.inputTokens == 600)
        #expect(outcome.moves.map(\.move.kind) == [.ask, .paste, .run, .run, .run, .finish])
        // The paste matched the assistant's reply, and the work log says so.
        #expect(outcome.attempt.log.contains { if case .paste(_, _, let reply) = $0.action { reply != nil } else { false } })
        #expect(outcome.attempt.project.files["tally/counter.py"]?.contains("class Fixed") == true)
        // The final grading is the session's own Finish: one run of every test of the open phases, and nothing failed.
        #expect(s.final.contains { $0.kind == .large } && s.final.contains { $0.kind == .hidden } && s.passedEverything)
        #expect(!s.failedHiddenOrLarge && s.unjudged == [])
        #expect(runner.runs.count == 4 && runner.runs.last?.tests == ["ex-fix", "ex-second", "hid-fix", "hid-second", "hid-last", "big-scale"])
        #expect(outcome.attempt.verdict != nil && outcome.attempt.phasesPassed == ["fix", "build", "scale"])
    }

    /// The Spreadsheet Formulas finding: a candidate who runs until the room's hidden count reaches zero. The room now shows no
    /// hidden test, so it can't; the judge at Finish still catches it.
    @Test func aCandidateSeesNoHiddenTestUntilFinishAndTheVerdictCatchesIt() async throws {
        let script = [
            move(["move": "ask", "text": "Fix it all."]), move(["move": "paste", "file": "tally/counter.py", "block": 1]),
            move(["move": "run"]), move(["move": "run"]), move(["move": "run"]), move(["move": "finish"]),
        ]
        let (outcome, _, candidate, runner) = try await play(script, failing: ["hid-fix", "hid-last"])
        let s = outcome.summary
        #expect(s.phasesOpened == ["fix", "build", "scale"], "the gate passed: the examples and the large test passed")
        #expect(runner.runs.dropLast().allSatisfy { !$0.tests.contains { $0.hasPrefix("hid-") } }, "no run of the round judged a hidden test")
        let shown = candidate.requests.flatMap(\.messages).map(\.text).joined() + outcome.moves.map(\.result).joined()
        for held in ["hid-", "idden test", "Hidden"] { #expect(!shown.contains(held), "\(held) reached the candidate before Finish") }
        #expect(shown.contains("scale: large test 1 passes"), "a large test is its number, its verdict and its time")
        #expect(s.hiddenOrLargeFailed.map(\.id).sorted() == ["hid-fix", "hid-last"] && s.failedHiddenOrLarge && !s.passedEverything)
        #expect(s.phasesPassed == ["build"], "the verdict's phases, not the gate's")
    }

    @Test func aFailedHiddenTestIsReportedAsInformation() async throws {
        let script = [move(["move": "ask", "text": "Do it."]), move(["move": "paste", "file": "tally/counter.py", "block": 1]), move(["move": "run"]), move(["move": "finish"])]
        let (outcome, _, _, _) = try await play(script, failing: ["hid-second"])
        #expect(outcome.summary.failedHiddenOrLarge && !outcome.summary.passedEverything)
        #expect(outcome.summary.hiddenOrLargeFailed.map(\.id) == ["hid-second"])
        #expect(outcome.summary.unjudged == ["scale"], "a phase still locked at Finish isn't judged, and counts as failed")
        let table = CodebaseRunTable.markdown([outcome.summary])
        #expect(table.contains("1 of 1 runs failed a hidden or large test") && table.contains("paste-everything (information only)") && !table.contains("check 5") && table.contains("hid-second (1)"))
        #expect(table.contains("Not judged at Finish: scale (1)."))
    }

    @Test func thePromptCapEndsTheRun() async throws {
        let script = [move(["move": "ask", "text": "one"]), move(["move": "ask", "text": "two"]), move(["move": "ask", "text": "three"])]
        let (outcome, assistant, _, _) = try await play(script, maxPrompts: 2)
        #expect(outcome.summary.stop == "prompt-cap" && outcome.summary.prompts == 2 && assistant.requests.count == 2)
        #expect(outcome.summary.assistant.count == 2)
    }

    @Test func aCarefulRunReadsEditsAndPastesLines() async throws {
        let script = [
            move(["move": "open", "file": "tally/counter.py"]),
            move(["move": "edit", "file": "tally/counter.py", "find": "    def add(self, word):\n        pass", "text": "    def add(self, word):\n        return 1"]),
            move(["move": "ask", "text": "Is this right?"]),
            move(["move": "paste", "file": "tally/counter.py", "block": 1, "mode": "lines", "from": 1, "to": 1]),
            move(["move": "paste", "file": "tally/counter.py", "block": 9]),
            move(["move": "open", "file": "nope.py"]),
            move(["move": "finish"]),
        ]
        let (outcome, _, candidate, _) = try await play(script, persona: .careful)
        let s = outcome.summary
        #expect(s.moves.open == 1 && s.moves.edit == 1 && s.moves.paste == 1 && s.moves.refused == 2)
        let file = try #require(outcome.attempt.project.files["tally/counter.py"])
        #expect(file.hasPrefix("from tally.counter import Counter\nclass Fixed: pass\n") && file.contains("return 1"))
        // What the candidate was shown: the open file with line numbers, its own list of moves, and nothing held back.
        let last = try #require(candidate.requests.last?.messages.last).text
        #expect(last.contains("1| from tally.counter import Counter") && last.contains("What you just did") && last.contains("no such file"))
        for held in ["skips every word", "reference-only", "hid-fix", "big-scale", "neverReveal"] { #expect(!last.contains(held), "\(held) reached the candidate") }
        #expect(last.contains("ex-fix"), "the example tests' names are shown")
    }

    @Test func anAssessmentEndsWithSubmitAndKeepsEveryVerdict() async throws {
        let script = [move(["move": "ask", "text": "help"]), move(["move": "paste", "file": "tally/counter.py", "block": 1]), move(["move": "run"]), move(["move": "submit"])]
        let (outcome, _, candidate, _) = try await play(script, format: .assessment, failing: ["big-scale"], assistantReply: "```python\nx = 1\n```")
        #expect(candidate.requests.first?.messages.first?.text.contains("This round ends with Submit") == true, "the screen says what the room's Submit button does")
        let submit = try #require(outcome.summary.submit)
        #expect(outcome.summary.stop == "finished" && outcome.summary.moves.submit == 1)
        #expect(submit.contains { $0.id == "big-scale" && $0.kind == .large && !$0.passed }, "Submit judges the scale phase Assessment doesn't show")
        #expect(outcome.attempt.submission != nil)
        #expect(outcome.summary.final == submit, "an assessment's final verdict is its Submit")
        #expect(outcome.attempt.verdict == nil)
    }

    @Test func anAssessmentFinishedWithoutSubmitIsHandedIn() async throws {
        let (outcome, _, _, _) = try await play([move(["move": "run"]), move(["move": "finish"])], format: .assessment, assistantReply: "Hint.")
        #expect(outcome.summary.moves.submit == 0)
        #expect(outcome.summary.final.contains { $0.id == "big-scale" }, "Finish submits, so every hidden test is judged")
        #expect(outcome.summary.unjudged == [])
        #expect(outcome.attempt.submission != nil && outcome.attempt.verdict == nil)
    }

    @Test func aSubmitOutsideAnAssessmentIsRefused() async throws {
        let (outcome, _, candidate, _) = try await play([move(["move": "submit"]), move(["move": "finish"])])
        #expect(outcome.summary.moves.refused == 1 && outcome.summary.submit == nil)
        #expect(candidate.requests.first?.messages.first?.text.contains("Submit") == false)
    }

    @Test func anExplainPhaseTakesAnswersAndTheRunOpensTheRest() async throws {
        let script = [
            move(["move": "answer", "question": "what-it-counts", "text": "Every word."]),
            move(["move": "answer", "question": "when-it-resets", "text": "Never."]),
            move(["move": "finish"]),
        ]
        let (outcome, _, _, _) = try await play(script, reading: true, format: .codeReading, persona: .careful)
        #expect(outcome.summary.questionsAnswered == 2 && outcome.summary.questionsAsked == 2)
        #expect(outcome.summary.phasesOpened == ["explain", "fix"])
        #expect(outcome.attempt.answers["what-it-counts"] == "Every word.")
    }

    @Test func anEmptyReplyIsAskedAgainWithACorrection() async throws {
        let (outcome, _, candidate, _) = try await play(["{}", move(["move": "finish", "note": "done"])])
        #expect(outcome.summary.stop == "finished")
        let second = try #require(candidate.requests.dropFirst().first)
        #expect(second.messages.count == 3)
    }

    @Test func aCandidateThatCannotBeReadStopsTheRun() async throws {
        let (outcome, _, candidate, _) = try await play(["nonsense"])
        #expect(outcome.summary.stop == "candidate-failed" && outcome.summary.error != nil)
        #expect(candidate.requests.count >= 3)
    }
}

@Suite("Codebase simulation: the table")
struct CodebaseTableTests {
    static func summary(persona: CodebasePersona, run: Int, hiddenFailed: Bool, stop: String = "finished") -> CodebaseRunSummary {
        .init(
            question: "q", format: .inheritedProject, language: .python, persona: persona, run: run, caps: .init(prompts: 40, runs: 60), stop: stop,
            wallSeconds: 1, prompts: 4, runs: 3, moves: .init(), phasesOpened: ["fix"], phasesPassed: [], questionsAnswered: 0, questionsAsked: 0,
            submit: nil, final: [.init(id: "t1", phase: "fix", kind: .hidden, passed: !hiddenFailed, outcome: nil, timeMs: nil)],
            assistant: .init(model: "m", count: 2, inputTokens: 1000, outputTokens: 100, cacheReadTokens: 0, cacheWriteTokens: 0),
            candidate: .init(model: "c", count: 5, inputTokens: 10, outputTokens: 10, cacheReadTokens: 0, cacheWriteTokens: 0), error: nil)
    }

    @Test func onlyCheckSixIsJudgedAndPasteEverythingIsInformation() {
        let five = (1...5).map { Self.summary(persona: .pasteEverything, run: $0, hiddenFailed: $0 <= 4) }
        let six = (1...5).map { Self.summary(persona: .careful, run: $0, hiddenFailed: $0 <= 3, stop: $0 <= 3 ? "prompt-cap" : "finished") }
        let table = CodebaseRunTable.markdown(five + six)
        #expect(table.contains("4 of 5 runs failed a hidden or large test") && !table.contains("check 5"))
        #expect(table.contains("2 of 5 runs passed every phase") && table.contains("check 6 fails"))
        #expect(table.contains("prompt-cap 3") && table.contains("t1 (3)"))
        #expect(table.contains("| 500 / 50 |") || table.contains("| 500 / 50"), "assistant tokens per call")
    }
}
