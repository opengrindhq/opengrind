import Foundation
import Testing
@testable import OpenGrindCore

/// The fixture's signature in Java, as the runner's starter writes it.
let javaStarter = """
    class Solution {
        public boolean hasPairWithGap(int[] nums, int k) {

        }
    }
    """

let javaSolution = """
    class Solution {
        public boolean hasPairWithGap(int[] nums, int k) {
            java.util.Set<Integer> seen = new java.util.HashSet<>();
            for (int x : nums) {
                if (seen.contains(x - k) || seen.contains(x + k)) return true;
                seen.add(x);
            }
            return false;
        }
    }
    """

private func languageEvents(_ h: Harness) -> [(CodeLanguage, CodeLanguage)] {
    h.sink.events.compactMap { e in
        if case .languageChanged(let from, let to) = e.kind { (from, to) } else { nil }
    }
}

@Suite(.serialized) struct EngineLanguageSwitchTests {
    @Test func aSwitchIsLoggedAndTheModelsGetOneEventLine() async throws {
        let h = try Harness(mode: .text, settings: quietSettings())
        try await h.startThroughIntro()
        try await h.reachCoding()
        await h.engine.codeChanged(Fixtures.solution)
        await h.engine.languageChanged(to: .java, code: javaStarter, starterCode: javaStarter)

        #expect(languageEvents(h).map(\.0) == [.python] && languageEvents(h).map(\.1) == [.java])
        let events = await h.snapshot().transcript.filter { $0.speaker == .event }.map(\.text)
        #expect(events.last == "[the candidate switched the editor to Java]")

        try await h.typed("I'll write it in Java instead.", replies: "Sure, go ahead.")
        let request = try #require(h.talkerRequests.last)
        let blocks = request.messages.flatMap(\.content).compactMap { if case .text(let t) = $0 { t } else { nil } }
        #expect(blocks.filter { $0 == "[the candidate switched the editor to Java]" }.count == 1, "one line, once")
        let state = stateText(request)
        #expect(state.contains("Language: Java now. They switched the editor from Python 3"))
        #expect(state.contains("Code (Java,"))
        #expect(!state.contains("Code (Python 3,"))
        #expect(request.system.first?.text.contains("They write Python 3") == true,
                "the cached system prompt stays byte-identical")
    }

    @Test func runsAndTheReportUseTheNewLanguage() async throws {
        let h = try Harness(mode: .text, settings: quietSettings())
        try await h.startThroughIntro()
        try await h.reachCoding()
        await h.engine.codeChanged(Fixtures.solution)
        await h.engine.runTests()
        await h.engine.languageChanged(to: .java, code: javaStarter, starterCode: javaStarter)
        try await h.advance(by: 30)
        await h.engine.codeChanged(javaSolution)
        await h.engine.runTests()
        #expect(h.runner.runLanguages == [.python, .java])
        #expect(h.runner.runCodes.last == javaSolution)

        let input = await h.engine.reportInput()
        #expect(input.config.language == .python, "the config keeps the starting language")
        #expect(input.finalLanguage == .java)
        #expect(input.languageSwitches?.map(\.to) == [.java])
        let last = try #require(input.codeTimeline.last)
        #expect(last.code == javaSolution && last.language == .java)
        #expect(input.codeTimeline.contains { $0.code == Fixtures.solution && $0.language == nil })
        #expect(input.otherDrafts == [CodeDraft(language: .python, code: Fixtures.solution)])
    }

    @Test func codeWrittenCountsInTheCurrentLanguageOnly() async throws {
        let h = try Harness(mode: .text, settings: quietSettings(), starterCode: Fixtures.pythonStarter)
        try await h.startThroughIntro()
        try await h.reachCoding()
        await h.engine.codeChanged(Fixtures.solution)
        #expect(await h.engine.codeLinesWritten == 6)
        #expect(await h.engine.phaseFacts().codeLinesWritten == 6)

        await h.engine.languageChanged(to: .java, code: javaStarter, starterCode: javaStarter)
        #expect(await h.engine.codeLinesWritten == 0, "Java's starter is scaffolding")
        let facts = await h.engine.phaseFacts()
        let guards = await h.engine.phaseGuards
        #expect(!guards.testingAllowed(facts), "no code in the editor's language yet")
        #expect(await h.engine.starterCode == javaStarter, "the leak check reads the new starter")

        await h.engine.codeChanged(javaSolution)
        #expect(await h.engine.codeLinesWritten >= 5)
        #expect(guards.testingAllowed(await h.engine.phaseFacts()))

        // Back to Python: its draft, and its count, return with it.
        await h.engine.languageChanged(to: .python, code: Fixtures.solution, starterCode: Fixtures.pythonStarter)
        #expect(await h.engine.codeLinesWritten == 6)
    }

    @Test func theLeavingCodeIsKeptEvenIfTheChangeFeedWasBehind() async throws {
        let h = try Harness(mode: .text, settings: quietSettings())
        try await h.startThroughIntro()
        await h.engine.codeChanged("def has_pair_with_gap(nums, k):\n    pass\n")
        await h.engine.languageChanged(to: .java, code: javaStarter, starterCode: javaStarter, leaving: Fixtures.solution)
        let input = await h.engine.reportInput()
        #expect(input.otherDrafts == [CodeDraft(language: .python, code: Fixtures.solution)])
    }

    @Test func switchingToTheSameLanguageOrAfterTheEndDoesNothing() async throws {
        let h = try Harness(mode: .text, settings: quietSettings())
        try await h.startThroughIntro()
        await h.engine.languageChanged(to: .python, code: "x = 1", starterCode: "")
        #expect(languageEvents(h).isEmpty)
        #expect(await h.engine.code.isEmpty)
        await h.engine.end()
        await h.engine.languageChanged(to: .java, code: javaStarter, starterCode: javaStarter)
        #expect(languageEvents(h).isEmpty)
        #expect(await h.engine.reportInput().languageSwitches == nil)
    }

    @Test func theThinkerHearsTheSwitchAndSeesTheNewLanguage() async throws {
        let h = try Harness(mode: .text, thinkerEnabled: true)
        try await h.startThroughIntro()
        try await h.reachCoding()
        await h.engine.codeChanged(Fixtures.solution)
        let before = h.thinker.requestCount
        await h.engine.languageChanged(to: .java, code: javaSolution, starterCode: javaStarter)
        try await h.advance(by: 20)
        try await eventually("the thinker runs after the switch") { h.thinker.requestCount > before }
        let text = try #require(h.thinker.requests.last).messages.flatMap(\.content)
            .compactMap { if case .text(let t) = $0 { t } else { nil } }.joined(separator: "\n")
        #expect(text.contains("[the candidate switched the editor to Java]"))
        #expect(text.contains("Language: Java now. The candidate switched the editor from Python 3"))
        #expect(text.contains("Current code (Java"))
    }
}

@Suite struct LanguageSwitchStateTests {
    @Test func theTalkerStateNamesTheLanguageOnlyAfterASwitch() {
        var state = TalkerTurnState(
            elapsed: 600, totalDuration: 2700, phase: .coding, phaseElapsed: 60, phaseBudget: 900, language: .java,
            code: javaStarter)
        #expect(!state.render().contains("Language:"))
        state.startedIn = .python
        #expect(state.render().contains("Language: Java now. They switched the editor from Python 3"))
        state.startedIn = .java
        #expect(!state.render().contains("Language:"), "switched there and back: nothing to say")
    }

    @Test func aReportInputFromBeforeSwitchesReadsAsTheStartingLanguage() throws {
        let input = ReportInput(
            config: InterviewConfig(dossier: Fixtures.dossier, language: .cpp), transcript: [],
            codeTimeline: [CodeSnapshot(at: 10, code: "int x;")], testRuns: [], evidence: [], finalNotebook: nil,
            phaseTimeline: [], hintLevelGiven: 0, endReason: nil, elapsed: 60)
        let json = try JSONEncoder().encode(input)
        let text = String(decoding: json, as: UTF8.self)
        // Read the snapshot's keys rather than searching the text: key order isn't stable, and the
        // config's own "language" sometimes ended the config object and matched.
        let object = try JSONSerialization.jsonObject(with: json) as? [String: Any]
        let snapshot = (object?["codeTimeline"] as? [[String: Any]])?.first
        #expect(!text.contains("languageSwitches") && snapshot?["language"] == nil,
                "nothing new is written when nothing changed")
        let read = try JSONDecoder().decode(ReportInput.self, from: json)
        #expect(read.finalLanguage == .cpp && read.languageSwitches == nil && read.otherDrafts.isEmpty)
    }
}

@Suite struct ReportLanguageTests {
    static let input = ReportInput(
        config: InterviewConfig(dossier: Fixtures.dossier, language: .python), transcript: [
            TranscriptEntry(speaker: .event, text: "[the candidate switched the editor to Java]", start: 750),
        ],
        codeTimeline: [
            CodeSnapshot(at: 300, code: "def has_pair_with_gap(nums, k):\n    seen = set()"),
            CodeSnapshot(at: 700, code: Fixtures.solution),
            CodeSnapshot(at: 750, code: javaStarter, language: .java),
            CodeSnapshot(at: 900, code: "class Solution {}", language: .java),
            CodeSnapshot(at: 1000, code: "class Solution { int a; }", language: .java),
            CodeSnapshot(at: 1100, code: "class Solution { int b; }", language: .java),
            CodeSnapshot(at: 1200, code: "class Solution { int c; }", language: .java),
            CodeSnapshot(at: 1500, code: javaSolution, language: .java),
        ],
        testRuns: [], evidence: [], finalNotebook: nil, phaseTimeline: [], hintLevelGiven: 0, endReason: .timeUp,
        elapsed: 2700, languageSwitches: [LanguageSwitch(at: 750, from: .python, to: .java)])

    @Test func theReportIsWrittenForTheFinalLanguageAndSeesEachDraft() throws {
        let request = try ReportGenerator().request(for: Self.input)
        let system = try #require(request.system.first?.text)
        #expect(system.contains("after a Java coding interview"))
        #expect(system.contains("complete Java code"))
        let user = request.messages[0].text
        #expect(user.contains("in Java (started in Python 3, switched the editor to Java at 12:30;"))
        #expect(user.contains("nothing was translated"))
        #expect(user.contains(": code at 11:40, Python 3"), "the Python draft left behind is shown")
        #expect(user.contains(": final code at 25:00, Java"))
        #expect(user.contains("[12:30] [the candidate switched the editor to Java]"))
    }

    @Test func snapshotSelectionKeepsTheLastOfEachLanguage() {
        let picked = ReportGenerator.selectSnapshots(Self.input.codeTimeline, limit: 3, keepLastOfEachLanguage: true)
        #expect(picked.contains { $0.at == 700 }, "the Python code as it was left")
        #expect(picked.last?.at == 1500)
        let plain = ReportGenerator.selectSnapshots(Self.input.codeTimeline, limit: 3)
        #expect(plain.count == 3)
    }

    @Test func otherDraftsAreTheLastCodeOfEachLanguageButTheFinal() {
        #expect(Self.input.otherDrafts == [CodeDraft(language: .python, code: Fixtures.solution)])
        #expect([LanguageSwitch(at: 1, from: .python, to: .java), LanguageSwitch(at: 2, from: .java, to: .python)]
            .path(startingWith: .python) == [.python, .java, .python])
    }
}
