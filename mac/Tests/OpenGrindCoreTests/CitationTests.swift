import Foundation
import Testing
@testable import OpenGrindCore

/// The report cites ids and the app copies the words: every quote is exactly what was said or
/// written, and a citation that names nothing shown is dropped and counted.
@Suite struct CitationTests {
    static func input(_ transcript: [TranscriptEntry], code: [CodeSnapshot] = [], dossier: ProblemDossier = Fixtures.dossier) -> ReportInput {
        ReportInput(
            config: InterviewConfig(dossier: dossier, language: .python), transcript: transcript, codeTimeline: code, testRuns: [],
            evidence: [], finalNotebook: nil, phaseTimeline: [], hintLevelGiven: 0, endReason: .timeUp, elapsed: 2700)
    }

    static func said(_ text: String, at: TimeInterval) -> TranscriptEntry { TranscriptEntry(speaker: .candidate, text: text, start: at) }
    static func asked(_ text: String, at: TimeInterval) -> TranscriptEntry { TranscriptEntry(speaker: .interviewer, text: text, start: at) }

    static let session = input([
        asked("The problem is on your screen.", at: 2),
        said("Can k be zero? I think it can.", at: 40),
        TranscriptEntry(speaker: .interviewer, text: "", plannedText: "never heard", start: 45, interrupted: true),
        said("Then two equal values count.", at: 50),
        asked("Have you thought about a set?", at: 60),
        said("I'll keep a set of what I've seen.", at: 90),
        TranscriptEntry(speaker: .event, text: "[ran the tests: 1/2 passed]", start: 120),
        said("Now both pass.", at: 130),
    ], code: [
        CodeSnapshot(at: 600, code: "def has_pair_with_gap(nums, k):\n    pass"),
        CodeSnapshot(at: 900, code: "def has_pair_with_gap(nums, k):\n    seen = set()\n    for x in nums:\n        if x - k in seen:\n            return True\n        seen.add(x)\n    return False"),
    ])

    /// The printed session, read back: every id it shows resolves to exactly the words printed after it.
    static func printedIDs(_ text: String) -> [(id: String, words: String)] {
        var out: [(String, String)] = []
        var snapshot: String?
        var file: String?
        for line in text.split(separator: "\n", omittingEmptySubsequences: false).map(String.init) {
            if let m = line.firstMatch(of: /^(T\d+) (.*)$/) { out.append((String(m.1), String(m.2))) }
            if let m = line.firstMatch(of: /^### (C\d+):/) { snapshot = String(m.1); file = nil }
            if let p = BuildProjectText.path(inHeader: line[...]) { file = p }
            if let snapshot, let m = line.firstMatch(of: /^\s*(\d+)\| (.*)$/) {
                out.append((file.map { "\(snapshot):\($0):\(m.1)" } ?? "\(snapshot):\(m.1)", String(m.2)))
            }
        }
        return out
    }

    @Test("Every id the session prints resolves to the words printed with it, exactly")
    func printedIDsResolve() {
        let text = ReportGenerator.renderSession(Self.session, numbered: true)
        let ids = Self.printedIDs(text)
        #expect(ids.map(\.id).filter { $0.hasPrefix("T") } == ["T1", "T2", "T3", "T4", "T5"])
        let index = SessionIndex(Self.session)
        for (id, words) in ids { #expect(index.resolve(id)?.quote == words, "\(id)") }
        #expect(text.contains("[0:40] Candidate:\nT1 Can k be zero?\nT2 I think it can."))
        #expect(text.contains("[1:00] Interviewer: Have you thought about a set?"), "the interviewer's lines carry no id")
        #expect(text.contains("### C2: final code at 15:00"))
    }

    @Test("The session says how to cite, and every example it gives resolves", arguments: [false, true])
    func howToCite(project: Bool) {
        let code = project ? "=== src/garage.py ===\nclass Garage:\n    pass\n=== car.py ===\nclass Car:\n    pass\n"
            : "def f(nums):\n    return 1\n"
        let input = Self.input([Self.said("I would start with the plain loop.", at: 10)], code: [CodeSnapshot(at: 60, code: code)])
        let text = ReportGenerator.renderSession(input, numbered: true)
        let legend = text.components(separatedBy: "## How to cite").last?.components(separatedBy: "## Transcript").first ?? ""
        #expect(legend.contains("at most \(SessionIndex.maxTranscriptIDs) ids") && legend.contains("at most \(SessionIndex.maxCodeLines) lines"))
        #expect(legend.contains("C<k>:<file>:<line>") == project)
        let examples = legend.matches(of: /for example ([^\s]+)\./).map { String($0.output.1) }
        #expect(examples.count == 2, "\(legend)")
        let index = SessionIndex(input)
        for example in examples { #expect(index.resolve(example) != nil, "\(example)") }
        // Printed before the transcript, and only when the session is numbered.
        #expect(text.range(of: "## How to cite")!.lowerBound < text.range(of: "## Transcript")!.lowerBound)
        #expect(!ReportGenerator.renderSession(input, numbered: false).contains("How to cite"))
    }

    @Test("A session with nothing to cite prints no way to cite")
    func nothingToCite() {
        let text = ReportGenerator.renderSession(Self.input([Self.asked("Hello.", at: 1)]), numbered: true)
        #expect(!text.contains("How to cite"))
    }

    @Test("Printed and resolved agree on a long transcript and on code cut and left out")
    func agreeWhenCut() {
        let long = (1...400).map { "    x\($0) = \($0)" }.joined(separator: "\n")
        let project = "=== a.py ===\n" + (1...150).map { "a\($0) = 1" }.joined(separator: "\n") + "\n=== b.py ===\n"
            + (1...150).map { "b\($0) = 2" }.joined(separator: "\n")
        let speech = (1...60).map { Self.said("Sentence \($0) of mine. And another one, number \($0).", at: Double($0) * 10) }
        let input = Self.input(speech, code: [CodeSnapshot(at: 100, code: long), CodeSnapshot(at: 200, code: project)])
        let text = ReportGenerator.renderSession(input, numbered: true)
        #expect(text.contains("lines omitted") && text.contains("the rest is cut here"))
        let ids = Self.printedIDs(text)
        #expect(ids.count > 300)
        let index = SessionIndex(input)
        for (id, words) in ids { #expect(index.resolve(id)?.quote == words, "\(id)") }
        // A line left out of the listing names nothing.
        #expect(index.resolve("C1:100") == nil)
        #expect(index.resolve("C2:a.py:3")?.quote == "a3 = 1")
    }

    @Test("A range joins pieces of one run: exact within a turn, a line break between turns")
    func ranges() {
        let index = SessionIndex(Self.session)
        #expect(index.resolve("T1-T2")?.quote == "Can k be zero? I think it can.")
        #expect(index.resolve("T1-3")?.quote == "Can k be zero? I think it can.\nThen two equal values count.",
                "an unheard interviewer line doesn't break the run")
        #expect(index.resolve("C2:2-3")?.quote == "    seen = set()\n    for x in nums:")
        #expect(index.resolve(" t4 ")?.quote == "I'll keep a set of what I've seen.")
    }

    @Test("What names nothing shown resolves to nothing", arguments: [
        "T3-T4", "T4-T5", "T0", "T6", "T1-T5", "T2-T1", "", "X1", "T", "C3:1", "C2:0", "C2:1-9", "C2:8", "C1:x.py:1", "C2", "Tone",
    ])
    func unresolved(cite: String) {
        #expect(SessionIndex(Self.session).resolve(cite) == nil, "\(cite)")
    }

    @Test("The minute is the source's, never the model's")
    func minuteFromSource() {
        let index = SessionIndex(Self.session)
        #expect(index.resolve("T3")?.minute == 50.0 / 60)
        #expect(index.resolve("C2:4")?.minute == 15)
    }

    @Test("A project's file name may hold dots and slashes")
    func projectPaths() {
        let project = "=== src/v1.2/shelf.py ===\nclass Shelf:\n    pass\n=== book.py ===\nclass Book:\n    pass\n"
        let index = SessionIndex(Self.input([], code: [CodeSnapshot(at: 60, code: project)]))
        #expect(index.resolve("C1:src/v1.2/shelf.py:1-2")?.quote == "class Shelf:\n    pass")
        #expect(index.resolve("C1:book.py:1")?.quote == "class Book:")
        #expect(index.resolve("C1:1") == nil, "a project's line needs its file")
    }

    @Test("An unpunctuated minute of speech becomes pieces of at most the limit, cut between words")
    func longSpeechIsCut() {
        let words = (1...400).map { "word\($0)" }.joined(separator: " ")
        let index = SessionIndex(Self.input([Self.said(words, at: 10)]))
        let pieces = (1...index.pieces.count).compactMap { index.resolve("T\($0)")?.quote }
        #expect(pieces.count > 5 && pieces.allSatisfy { $0.count <= SessionIndex.maxPiece })
        #expect(pieces.joined(separator: " ") == words, "nothing lost between pieces")
        // A script written without spaces still cuts, at the system's word boundaries.
        let unspaced = String(repeating: "今日は良い天気です", count: 60)
        let cut = SessionIndex(Self.input([Self.said(unspaced, at: 10)]))
        let parts = (1...cut.pieces.count).compactMap { cut.resolve("T\($0)")?.quote }
        #expect(parts.count > 1 && parts.allSatisfy { $0.count <= SessionIndex.maxPiece } && parts.joined() == unspaced)
    }

    static func report(_ cites: [RubricDimension: [String?]], quote: String = "") -> Report {
        Report(
            overall: .leanHire, headline: "h",
            dimensions: RubricDimension.dimensions(for: .coding).map { d in
                Report.DimensionAssessment(dimension: d, signal: .leanHire, summary: "s",
                                           evidence: (cites[d] ?? []).map { Report.EvidenceQuote(minute: nil, quote: quote, comment: "c", cite: $0) })
            },
            strengths: [], focusAreas: [], timeline: [], optimalSolution: .empty)
    }

    @Test("Citations that name nothing are dropped and counted, and an interviewer's words can't be cited")
    func droppedAndCounted() {
        let cited = Self.report([
            .communication: ["T1", "T9"], .coding: ["C2:2"], .problemSolving: ["T4", nil, ""],
        ], quote: "a quote the model wrote itself").citing(Self.session)
        #expect(cited.dimensions.first { $0.dimension == .communication }?.evidence.map(\.quote) == ["Can k be zero?"])
        #expect(cited.dimensions.first { $0.dimension == .coding }?.evidence.first?.quote == "    seen = set()")
        #expect(cited.dimensions.first { $0.dimension == .problemSolving }?.evidence.map(\.cite) == ["T4"])
        #expect(cited.quoteCheck == Report.QuoteCheck(checked: 6, dropped: 3, dimensionsWithoutQuote: [.testing, .complexity]))
        // No id points at an interviewer's line: "Have you thought about a set?" is not one of T1…T5.
        let index = SessionIndex(Self.session)
        #expect(!(1...5).contains { index.resolve("T\($0)")?.quote.contains("Have you thought") == true })
    }

    @Test("A dimension left with no quote is named, and its score stands")
    func withoutQuote() {
        let cited = Self.report([.testing: ["T77"]]).citing(Self.session)
        let testing = cited.dimensions.first { $0.dimension == .testing }!
        #expect(testing.evidence.isEmpty && testing.score == 3 && cited.lacksQuote(testing))
        #expect(!Self.report([:]).lacksQuote(testing), "a report from before checks shows what it always did")
    }

    @Test("A saved report keeps its quotes and citations, and is never resolved again on load")
    func saveAndReload() throws {
        let cited = Self.report([.coding: ["C2:2", "T99"]]).citing(Self.session)
        let data = try JSONEncoder().encode(cited)
        let back = try JSONDecoder().decode(Report.self, from: data)
        #expect(back == cited && back.decodingRepairs.isEmpty)
        #expect(back.dimensions.first { $0.dimension == .coding }?.evidence.first.map { ($0.quote, $0.cite) } ?? ("", nil) == ("    seen = set()", "C2:2"))
    }

    @Test("An old saved report, with quotes and no citations or check, reads and shows as before")
    func oldReport() throws {
        let json = """
        {"overall":"leanHire","headline":"h","dimensions":[{"dimension":"coding","signal":"hire","score":4,"summary":"s","evidence":[
          {"minute":20,"quote":"seen = set()","comment":"c"}]}],
         "strengths":[],"focusAreas":[],"timeline":[],"optimalSolution":{"name":"n","idea":"i","timeComplexity":"t",
         "spaceComplexity":"s","explanation":"e","code":"c","comparedToCandidate":"x"}}
        """
        let report = try JSONDecoder().decode(Report.self, from: Data(json.utf8))
        let e = try #require(report.dimensions.first?.evidence.first)
        #expect(e.quote == "seen = set()" && e.minute == 20 && e.cite == nil)
        #expect(report.quoteCheck == nil && !report.lacksQuote(report.dimensions[0]) && report.decodingRepairs.isEmpty)
    }

    @Test("The generator reads a reply that cites, and fills its quotes from the session")
    func generatorCites() throws {
        let json = """
        {"overall":"leanHire","headline":"h","dimensions":[{"dimension":"coding","signal":"hire","summary":"s","evidence":[
          {"cite":"C2:2","comment":"c"},{"cite":"C2:40","comment":"c"},{"comment":"no id"}]}],
         "strengths":[],"focusAreas":[],"timeline":[],"optimalSolution":{"name":"n","idea":"i","timeComplexity":"t",
         "spaceComplexity":"s","explanation":"e","code":"c","comparedToCandidate":"x"}}
        """
        let report = try ReportGenerator(template: "{{LANGUAGE}}{{STRICTNESS}}{{DOSSIER}}").read(
            ChatCompletion(text: json, stopReason: .endTurn, usage: Usage(), totalTime: 1, model: "m"), for: Self.session)
        #expect(report.dimensions[0].evidence.map(\.quote) == ["    seen = set()"])
        #expect(report.quoteCheck?.dropped == 1, "the one with no id never got past reading")
        #expect(report.decodingRepairs.count == 1)
    }

    @Test("Without ids the session reads exactly as before: what the learning summary is sent")
    func unnumberedUnchanged() {
        let text = ReportGenerator.renderSession(Self.session)
        #expect(text.contains("[0:40] Candidate: Can k be zero? I think it can."))
        #expect(text.contains("### final code at 15:00") && !text.contains("T1 ") && !text.contains("### C1"))
    }
}
