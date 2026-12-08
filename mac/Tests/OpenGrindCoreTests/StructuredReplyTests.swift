import Foundation
import Testing
@testable import OpenGrindCore

/// Lenient decoding of the thinker's notebook, the report and the simulated candidate's move,
/// and the error text when nothing usable is there. The malformed samples reproduce what the
/// local simulated runs produced (their raw replies weren't kept): evidence
/// dimension "edgeCases" lost a whole notebook, and hire signal "strong" lost a whole report.
@Suite struct StructuredReplyTests {
    // MARK: - Finding the object

    @Test func findsTheObjectInsideProseAndFences() {
        let text = "Sure! Here it is:\n```json\n{\"a\": {\"b\": \"x}y\"}, \"c\": [1, 2]}\n```\nDone."
        #expect(StructuredReply.firstJSONObject(in: text) == "{\"a\": {\"b\": \"x}y\"}, \"c\": [1, 2]}")
    }

    @Test func handlesEscapedQuotesAndSkipsBrokenCandidates() {
        let text = #"{not json} then {"q": "say \"}\" ok"}"#
        #expect(StructuredReply.firstJSONObject(in: text) == #"{"q": "say \"}\" ok"}"#)
    }

    @Test func returnsNilWithoutAnObject() {
        #expect(StructuredReply.firstJSONObject(in: "no braces here") == nil)
        #expect(StructuredReply.firstJSONObject(in: "{\"unterminated\": 1") == nil)
    }

    @Test func rawNewlinesAndTabsInsideStringsAreEscaped() throws {
        // What Qwen3-4B wrote as the simulated candidate: code with literal newlines and tabs.
        let text = "{\"say\": \"Here.\", \"code\": \"def f():\n\treturn 1\", \"runTests\": true}"
        let object = try #require(StructuredReply.firstJSONObject(in: text))
        #expect(object == #"{"say": "Here.", "code": "def f():\n\treturn 1", "runTests": true}"#)
        let move = try StructuredReply.decode(SimulatedCandidateReply.self, from: text)
        #expect(move.code == "def f():\n\treturn 1" && move.runTests)
    }

    // MARK: - Notebook

    /// A notebook as a small local model writes it: right shape, a few wrong values.
    static let localNotebook = """
    {"summary": "Traced the edge case correctly.",
     "understanding": {"level": "Understood", "evidence": "restated the problem"},
     "approach": {"current": "prefix-max", "description": "left and right maxima", "correctness": "correct",
                  "timeComplexity": "O(n)", "spaceComplexity": "O(n)", "concerns": []},
     "codeReview": {"status": "complete", "bugs": [], "missingEdgeCases": []},
     "flags": {"misunderstanding": 0, "wrongApproach": "0.1", "stuck": 0, "rambling": 0, "offTrack": 0},
     "cutIn": {"should": false, "reason": "none", "confidence": 0, "line": null},
     "hint": {"levelGiven": 0, "due": false, "nextLevel": null, "wording": null},
     "playbook": [{"if": "they ask about space", "say": "Could you do it in constant space?"}],
     "phaseAdvice": {"moveTo": "follow-ups", "reason": "tests pass"},
     "newClarifications": [],
     "evidence": [
        {"minute": 6.8, "dimension": "edgeCases", "polarity": "positive", "observation": "Traced [0, 3, 0, 1].", "quote": null},
        {"minute": 7.1, "dimension": "communication", "polarity": "positive", "observation": "Explained clearly.", "quote": null}
     ]}
    """

    @Test func aNearMissEnumNoLongerLosesTheNotebook() throws {
        let n = try ThinkerSession.decodeNotebook(Self.localNotebook)
        #expect(n.evidence.map(\.dimension) == [.testing, .communication], "edgeCases is the testing dimension")
        #expect(n.understanding.level == .understood)
        #expect(n.codeReview.status == .believedComplete)
        #expect(n.flags.wrongApproach == 0.1)
        #expect(n.phaseAdvice.moveTo == .followUps)
        #expect(n.playbook.count == 1)
        let repaired = Set(n.decodingRepairs.map(\.path))
        #expect(repaired == ["understanding.level", "codeReview.status", "flags.wrongApproach", "phaseAdvice.moveTo",
                             "evidence[0].dimension"])
        #expect(n.decodingRepairs.allSatisfy { $0.kind == .mapped })
        #expect(n.decodingRepairs.contains { $0.detail == "\"edgeCases\" read as testing" })
    }

    @Test func unreadableListItemsAreDroppedAndCounted() throws {
        let json = """
        {"summary": "s", "evidence": [
            {"minute": 1, "dimension": "vibes", "polarity": "positive", "observation": "?"},
            {"dimension": "coding", "polarity": "negative", "observation": "no minute"},
            "not an object",
            {"minute": "4.5", "dimension": "coding", "polarity": "meh", "observation": "kept"}],
         "playbook": [{"if": "x"}, {"condition": "they stall", "say": "What would you try?"}],
         "codeReview": {"status": "inProgress", "bugs": [{"severity": "high", "line": "12", "description": "off by one"},
                                                       {"severity": "minor"}], "missingEdgeCases": ["empty", 3]}}
        """
        let n = try ThinkerSession.decodeNotebook(json)
        #expect(n.evidence.count == 1)
        #expect(n.evidence.first?.minute == 4.5 && n.evidence.first?.polarity == .neutral)
        #expect(n.playbook == [Notebook.PlaybookLine(condition: "they stall", say: "What would you try?")])
        #expect(n.codeReview.bugs == [Notebook.Bug(severity: .major, line: 12, description: "off by one", exposedBy: nil)])
        #expect(n.codeReview.missingEdgeCases == ["empty"])
        let dropped = n.decodingRepairs.filter { $0.kind == .dropped }.map(\.path)
        #expect(dropped == ["codeReview.bugs[1]", "codeReview.missingEdgeCases[1]", "playbook[0]",
                            "evidence[0]", "evidence[1]", "evidence[2]"])
        #expect(n.decodingRepairs.contains { $0.path == "evidence[0]" && $0.detail.contains("\"vibes\" isn't one of") })
    }

    @Test func missingSectionsMeanTheEngineDoesNothing() throws {
        let n = try ThinkerSession.decodeNotebook(#"{"summary": "Only a summary."}"#)
        #expect(n.summary == "Only a summary.")
        #expect(n.flags == Notebook.Flags())
        #expect(n.cutIn == .none)
        #expect(n.hint.levelGiven == 0 && !n.hint.due)
        #expect(n.phaseAdvice.moveTo == nil)
        #expect(n.playbook.isEmpty && n.evidence.isEmpty && n.newClarifications.isEmpty)
        #expect(n.decodingRepairs.count == 10, "one per missing section: \(n.decodingRepairs)")
        #expect(n.decodingRepairs.allSatisfy { $0.kind == .defaulted })
    }

    @Test func confidencesAndFlagsAreReadSafely() throws {
        let json = """
        {"summary": "s", "flags": {"misunderstanding": 85, "wrongApproach": 250, "stuck": -1, "rambling": "0.3"},
         "cutIn": {"should": "yes", "reason": "bug", "confidence": "90", "line": 7},
         "hint": {"levelGiven": -2, "due": 1, "nextLevel": 2.0, "wording": "Which values have you seen?"}}
        """
        let n = try ThinkerSession.decodeNotebook(json)
        #expect(n.flags.misunderstanding == 0.85, "a percentage, not certainty")
        #expect(n.flags.wrongApproach == 0 && n.flags.stuck == 0, "out of range counts as nothing")
        #expect(n.flags.rambling == 0.3 && n.flags.offTrack == 0)
        #expect(n.cutIn.should && n.cutIn.reason == .none, "there is no bug cut-in")
        #expect(n.cutIn.confidence == 0.9 && n.cutIn.line == nil)
        #expect(n.hint.levelGiven == 0 && n.hint.due && n.hint.nextLevel == 2)
    }

    @Test func aNotebookWithoutASummaryIsStillAnError() {
        #expect(throws: StructuredReplyError.self) { try ThinkerSession.decodeNotebook("{\"summary\": 3}") }
        #expect(throws: StructuredReplyError.self) { try ThinkerSession.decodeNotebook("{\"flags\": {}}") }
        #expect(throws: StructuredReplyError.self) { try ThinkerSession.decodeNotebook("[1, 2]") }
    }

    @Test func repairsAreSavedOnlyWhenThereAreSome() throws {
        let repaired = try ThinkerSession.decodeNotebook(Self.localNotebook)
        let encoder = JSONEncoder()
        encoder.outputFormatting = .sortedKeys
        let saved = String(decoding: try encoder.encode(repaired), as: UTF8.self)
        #expect(saved.contains("\"decodingRepairs\""))
        let reloaded = try JSONDecoder().decode(Notebook.self, from: Data(saved.utf8))
        #expect(reloaded == repaired, "reading our own file back adds no repairs and keeps the saved ones")

        let clean = Fixtures.notebook()
        #expect(!Fixtures.notebookJSON(clean).contains("decodingRepairs"))
        #expect(try ThinkerSession.decodeNotebook(Fixtures.notebookJSON(clean)).decodingRepairs.isEmpty)
    }

    // MARK: - Report

    static func report(
        dimensions: String, overall: String = "leanHire",
        timeline: String = #"{"minute": 0, "phase": "intro", "event": "Problem presented"}"#
    ) -> String {
        """
        {"overall": "\(overall)", "headline": "Solid.", "dimensions": [\(dimensions)],
         "wentWell": ["Traced an example"], "toWorkOn": ["Ask about space"], "timeline": [\(timeline)],
         "optimalSolution": {"name": "Two pointers", "idea": "i", "timeComplexity": "O(n)", "spaceComplexity": "O(1)",
                             "explanation": "e", "code": "c", "comparedToCandidate": "x"}}
        """
    }

    static func parse(_ json: String) throws -> Report {
        try ReportGenerator(template: "{{LANGUAGE}}{{STRICTNESS}}{{DOSSIER}}").parse(
            ChatCompletion(text: json, stopReason: .endTurn, usage: Usage(), totalTime: 1, model: "m"))
    }

    @Test func strongIsAStrongHireAndTheReportSurvives() throws {
        // dimensions[1].signal was "strong" in the trapping-rain-water run, which lost the report.
        let json = Self.report(dimensions: """
            {"dimension": "problemSolving", "signal": "hire", "summary": "Found it.", "evidence": []},
            {"dimension": "coding", "signal": "strong", "summary": "Clean.", "evidence": [{"minute": 6, "quote": "left_max", "comment": "Good."}]}
            """, overall: "Strong Hire")
        let report = try Self.parse(json)
        #expect(report.overall == .strongHire)
        #expect(report.dimensions.map(\.signal) == [.hire, .strongHire])
        #expect(report.decodingRepairs.map(\.description) == [
            "dimensions[1].signal: \"strong\" read as strongHire", "overall: \"Strong Hire\" read as strongHire",
        ])
    }

    @Test func badEntriesAreDroppedAndOverallIsDerivedWhenUnreadable() throws {
        let json = Self.report(dimensions: """
            {"dimension": "coding", "signal": "hire", "summary": "a", "evidence": [{"minute": null, "quote": "x", "comment": "y"}, {"comment": "no quote"}]},
            {"dimension": "edge cases", "signal": "noHire", "summary": "b", "evidence": []},
            {"dimension": "testing", "signal": "leanHire", "summary": "the row the model wrote for testing", "evidence": []},
            {"dimension": "communication", "signal": "mixed", "summary": "c", "evidence": []},
            {"dimension": "complexity", "signal": "leanNoHire", "summary": "d"}
            """, overall: "borderline", timeline: """
            {"minute": 3, "phase": "debrief", "event": "?"}, {"minute": 5, "phase": "Coding", "event": "Started coding"}
            """)
        let report = try Self.parse(json)
        #expect(report.dimensions.map(\.dimension) == [.coding, .testing, .complexity])
        #expect(report.dimensions[1].summary == "the row the model wrote for testing")
        #expect(report.dimensions[0].evidence.count == 1)
        #expect(report.overall == .leanHire, "median of hire, leanHire, leanNoHire")
        #expect(report.timeline == [Report.TimelineEntry(minute: 5, phase: .coding, event: "Started coding")])
        let dropped = report.decodingRepairs.filter { $0.kind == .dropped }.map(\.path)
        #expect(Set(dropped) == ["dimensions[0].evidence[1]", "dimensions[1]", "dimensions[3]", "timeline[0]"])
        #expect(report.decodingRepairs.contains { $0.path == "overall" && $0.kind == .defaulted })
    }

    /// A near miss mapped onto a dimension the model also wrote by name is the duplicate, wherever
    /// it comes: the exact entry is the model's own row for that dimension.
    @Test func anExactDimensionWinsOverANearMissMappedOntoIt() throws {
        let nearMiss = #"{"dimension": "debugging", "signal": "noHire", "summary": "near miss", "evidence": []}"#
        let exact = #"{"dimension": "testing", "signal": "hire", "summary": "exact", "evidence": []}"#
        for dimensions in ["\(nearMiss), \(exact)", "\(exact), \(nearMiss)"] {
            let report = try Self.parse(Self.report(dimensions: dimensions))
            #expect(report.dimensions.map(\.summary) == ["exact"], "\(dimensions)")
            #expect(report.decodingRepairs.contains { $0.kind == .dropped && $0.detail.hasPrefix("a second entry for testing") })
        }
        // Two near misses, or two exact entries: the first is kept.
        let other = #"{"dimension": "edge cases", "signal": "hire", "summary": "second", "evidence": []}"#
        #expect(try Self.parse(Self.report(dimensions: "\(nearMiss), \(other)")).dimensions.map(\.summary) == ["near miss"])
    }

    /// The reply a model gives when it never saw the schema and guesses the field names: it
    /// decoded as a "hire" with nothing else, and the app then offered no way to write it again.
    @Test func aVerdictWithNothingBehindItIsNotAReport() throws {
        let guessed = """
            {"overall": "Hire", "summary": "Strong candidate.", "assessments": [{"area": "coding", "rating": 4}],
             "strengths": ["Fast"], "improvements": ["Testing"]}
            """
        do {
            _ = try Self.parse(guessed)
            Issue.record("decoded a verdict with nothing behind it")
        } catch {
            #expect(error.localizedDescription == "The report model's answer didn't match the schema: no readable dimension "
                + "and no headline (the answer's fields: assessments, improvements, overall, strengths, summary)")
        }
        #expect(throws: StructuredReplyError.self) { try Self.parse(#"{"overall": "hire", "headline": "  ", "dimensions": []}"#) }
        // Either a headline or one readable dimension is enough to keep it.
        #expect(try Self.parse(#"{"overall": "hire", "headline": "Clear hire."}"#).headline == "Clear hire.")
    }

    // MARK: - Stop reasons

    static func completion(_ text: String, _ stop: ChatCompletion.StopReason, outputTokens: Int = 0) -> ChatCompletion {
        ChatCompletion(text: text, stopReason: stop, usage: Usage(outputTokens: outputTokens), totalTime: 1, model: "m")
    }

    static let generator = ReportGenerator(template: "{{LANGUAGE}}{{STRICTNESS}}{{DOSSIER}}")

    @Test func aReportCutOffAtTheTokenLimitSaysSo() throws {
        // Everything but the end of optimalSolution arrived. Read as it stands, the first complete
        // object in it is dimensions[0], and the error blamed a missing "overall".
        let full = Self.report(dimensions: """
            {"dimension": "problemSolving", "signal": "hire", "summary": "Found it.", "evidence": []},
            {"dimension": "coding", "signal": "hire", "summary": "Clean.", "evidence": []}
            """)
        let cut = String(full[..<full.range(of: "\"explanation\"")!.lowerBound])
        do {
            _ = try Self.generator.parse(Self.completion(cut, .maxTokens, outputTokens: 16_000))
            Issue.record("decoded a cut-off report")
        } catch {
            #expect(error as? StructuredReplyError == .cutOff(type: "Report", outputTokens: 16_000))
            #expect(error.localizedDescription == "The report model's answer was cut off after 16000 output tokens, before it "
                + "was complete. A lower effort for that model in Settings leaves more room for the answer.")
        }
        // The same text with any other stop reason is what it is: a schema problem.
        #expect(throws: StructuredReplyError.undecodable(type: "Report", reason: "overall: missing, and no readable dimension to derive it from")) {
            try Self.generator.parse(Self.completion(cut, .endTurn))
        }
        // A provider that reports no usage still gets a sentence that reads.
        #expect(StructuredReplyError.cutOff(type: "Notebook", outputTokens: 0).localizedDescription
            .hasPrefix("The thinker model's answer was cut off at its output limit, before it was complete."))
    }

    @Test func aRefusedReportIsDiscardedUnread() throws {
        let full = Self.report(dimensions: #"{"dimension": "coding", "signal": "hire", "summary": "s", "evidence": []}"#)
        for text in ["", full] {
            #expect(throws: StructuredReplyError.refused(type: "Report")) { try Self.generator.parse(Self.completion(text, .refusal)) }
        }
        #expect(StructuredReplyError.refused(type: "Report").localizedDescription
            == "The report model declined to answer (a refusal), so nothing it wrote was used. Trying again may work.")
    }

    @Test func aCompleteReportFollowedByRamblingUpToTheLimitIsKept() throws {
        let full = Self.report(dimensions: #"{"dimension": "coding", "signal": "hire", "summary": "s", "evidence": []}"#)
        let report = try Self.generator.parse(Self.completion(full + "\nThat's the report. Also, also, also", .maxTokens))
        #expect(report.overall == .leanHire)
    }

    @Test func theReportHasRoomToThinkAtEveryEffort() throws {
        // Opus 5.5 can't turn thinking off, and thinking counts toward max_tokens; the API guide
        // asks for at least 64K at effort xhigh or max, which Settings offers for the report.
        #expect(Self.generator.maxTokens >= 64_000)
        #expect(try ReportGenerator(effort: .max).maxTokens >= 64_000)
    }

    @Test func medianSignalIsTheCautiousOne() {
        #expect(Report.overall(from: []) == nil)
        #expect(Report.overall(from: [.strongHire]) == .strongHire)
        #expect(Report.overall(from: [.hire, .noHire]) == .noHire)
        #expect(Report.overall(from: [.strongHire, .hire, .leanHire, .noHire]) == .leanHire)
    }

    @Test func missingTextIsLeftEmptyNotFatal() throws {
        let report = try Self.parse(#"{"overall": "hire", "dimensions": [{"dimension": "coding", "signal": "hire", "summary": "s", "evidence": []}]}"#)
        #expect(report.overall == .hire && report.headline.isEmpty)
        #expect(report.optimalSolution == Report.OptimalSolution.empty)
        #expect(Set(report.decodingRepairs.map(\.path)) == ["headline", "wentWell", "toWorkOn", "timeline", "optimalSolution"])
    }

    @Test func aReplyWithNothingToJudgeByIsAReadableError() throws {
        do {
            _ = try Self.parse(#"{"headline": "I liked them."}"#)
            Issue.record("decoded a report with no signal at all")
        } catch {
            #expect(error.localizedDescription
                == "The report model's answer didn't match the schema: overall: missing, and no readable dimension to derive it from")
        }
        do {
            _ = try Self.parse("I can't write this report.")
            Issue.record("decoded prose")
        } catch {
            #expect(error.localizedDescription == "The report model's answer had no JSON object in it.")
        }
    }

    @Test func aSavedReportRoundTrips() throws {
        let report = try Self.parse(Self.report(dimensions: #"{"dimension": "coding", "signal": "strong", "summary": "s", "evidence": []}"#))
        let data = try JSONEncoder().encode(report)
        #expect(try JSONDecoder().decode(Report.self, from: data) == report)
    }

    // MARK: - Simulated candidate

    @Test func aCandidateMoveWithoutRunTestsIsNotLost() throws {
        let move = try StructuredReply.decode(SimulatedCandidateReply.self, from: #"{"say": "Can k be zero?"}"#)
        #expect(move.say == "Can k be zero?" && move.code == nil && !move.runTests)
        #expect(move.decodingRepairs.map(\.path) == ["runTests"])
        let codeOnly = try StructuredReply.decode(SimulatedCandidateReply.self, from: #"{"code": "x = 1", "runTests": "true"}"#)
        #expect(codeOnly.say.isEmpty && codeOnly.code == "x = 1" && codeOnly.runTests)
        #expect(throws: StructuredReplyError.self) { try StructuredReply.decode(SimulatedCandidateReply.self, from: #"{"runTests": true}"#) }
    }

    // MARK: - Enum tables

    @Test func nearMissesOfEveryCaseMatch() {
        #expect(Report.HireSignal.lenientMatch("strong_no_hire")?.value == .strongNoHire)
        #expect(Report.HireSignal.lenientMatch("LEAN-NO-HIRE")?.value == .leanNoHire)
        #expect(Report.HireSignal.lenientMatch("hire")?.exact == true)
        #expect(Report.HireSignal.lenientMatch("mixed") == nil, "not guessed")
        #expect(Phase.lenientMatch("Wrap up")?.value == .wrapUp)
        #expect(RubricDimension.lenientMatch("Problem Solving")?.value == .problemSolving)
        #expect(CutInReason.lenientMatch("time limit")?.value == .timeLimit)
    }

    @Test func ambiguousDimensionWordsAreNotGuessed() {
        // The app calls the complexity row "Complexity analysis", and problem solving is analysis
        // too; "optimization" is either the optimal approach or its complexity.
        for word in ["analysis", "Analysis", "optimization", "optimisation"] {
            #expect(RubricDimension.lenientMatch(word) == nil, "\(word)")
        }
        #expect(RubricDimension.lenientMatch("Complexity Analysis")?.value == .complexity)
    }

    @Test func synonymTablesAreNormalisedAndUnambiguous() {
        func check<E: LenientEnum>(_ type: E.Type) {
            let caseKeys = Set(E.allCases.map { lenientKey($0.rawValue) })
            for (key, _) in E.synonyms {
                #expect(lenientKey(key) == key, "\(E.self) synonym \(key) isn't normalised")
                #expect(!caseKeys.contains(key), "\(E.self) synonym \(key) shadows a case")
            }
        }
        check(Report.HireSignal.self)
        check(RubricDimension.self)
        check(Phase.self)
        check(Notebook.Understanding.Level.self)
        check(Notebook.ApproachAssessment.Correctness.self)
        check(Notebook.CodeReview.Status.self)
        check(Notebook.Bug.Severity.self)
        check(Notebook.EvidenceNote.Polarity.self)
        check(CutInReason.self)
    }
}

@Suite struct ModelErrorTextTests {
    @Test func chatModelErrorsSayWhatHappenedAndWhatToDo() {
        #expect(ChatModelError.http(status: 401, type: "authentication_error", message: "invalid x-api-key").localizedDescription
            == "The API key was rejected (HTTP 401 authentication_error: invalid x-api-key). Check the key in Settings.")
        #expect(ChatModelError.http(status: 529, type: "overloaded_error", message: "Overloaded").localizedDescription
            == "Claude is overloaded right now (HTTP 529 overloaded_error: Overloaded). Try again in a minute.")
        #expect(ChatModelError.http(status: 404, type: nil, message: "model 'qwen9' not found").localizedDescription
            == "The model or endpoint wasn't found (HTTP 404: model 'qwen9' not found). Check the model name and server URL in Settings.")
        #expect(ChatModelError.http(status: 404, type: nil, message: "generation thread died").localizedDescription
            == "The local model server has stopped generating (HTTP 404: generation thread died). Restart it.")
        #expect(ChatModelError.transport("The Internet connection appears to be offline.").localizedDescription
            == "Couldn't reach the model: The Internet connection appears to be offline.")
        for error in [ChatModelError.noCompletion, .missingAPIKey, .unsupportedFeature("x"), .decoding("y")] {
            #expect(!error.localizedDescription.contains("couldn't be completed"), "\(error)")
        }
    }

    @Test func structuredReplyErrorsNameTheRole() {
        #expect(StructuredReplyError.undecodable(type: "Notebook", reason: "summary: missing").localizedDescription
            == "The thinker model's answer didn't match the schema: summary: missing")
        #expect(StructuredReplyError.undecodable(type: "SimulatedCandidateReply", reason: "say: missing, and so is code")
            .localizedDescription == "The simulated candidate model's answer didn't match the schema: say: missing, and so is code")
        #expect(StructuredReplyError.refused(type: "Notebook").localizedDescription.hasPrefix("The thinker model declined to answer"))
        #expect(StructuredReplyError.cutOff(type: "Notebook", outputTokens: 8000).description
            == "The model's Notebook was cut off at the token limit (8000 output tokens)")
    }
}

@Suite struct CompleteTests {
    /// A model whose stream never ends by itself.
    final class HangingModel: ChatModel, @unchecked Sendable {
        var providerName: String { "hanging" }
        private(set) var continuations: [AsyncThrowingStream<ChatEvent, Error>.Continuation] = []
        func stream(_ request: ChatRequest) -> AsyncThrowingStream<ChatEvent, Error> {
            let (stream, continuation) = AsyncThrowingStream.makeStream(of: ChatEvent.self, throwing: Error.self)
            continuations.append(continuation)
            return stream
        }
    }

    @Test func aCancelledCallThrowsCancellationNotNoCompletion() async throws {
        let model = HangingModel()
        let request = ChatRequest(model: "m", system: [], messages: [.user("Hi")], maxTokens: 10, purpose: .thinker)
        let call = Task { try await model.complete(request) }
        try await Task.sleep(for: .milliseconds(30))  // quiet: lets the call start; a cancel before it starts throws the same
        call.cancel()
        await #expect(throws: CancellationError.self) { try await call.value }
    }
}
