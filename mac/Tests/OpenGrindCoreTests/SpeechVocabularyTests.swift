import Foundation
import Testing
@testable import OpenGrindCore

@Suite struct SpeechVocabularyTests {
    @Test func theUsersWordsComeFirstThenTheDossierThenGeneralThenCode() {
        let terms = SpeechVocabulary.terms(
            dictionary: ["Kestrelmoor", "heapq"], dossier: ["prices", "O of n"], identifiers: ["max_profit", "prices"])
        #expect(Array(terms.prefix(4)) == ["Kestrelmoor", "heapq", "prices", "O of n"])
        #expect(terms.last == "max_profit")
        #expect(terms.filter { $0.lowercased() == "o of n" }.count == 1, "deduplicated across sources, case-insensitively")
        #expect(terms.filter { $0 == "prices" }.count == 1)
        #expect(terms.contains("O of n log n"), "the general interview vocabulary is always there")
    }

    @Test func theDictionaryIsParsedFromLinesAndCommas() {
        let parsed = SpeechVocabulary.parseDictionary("Kestrelmoor\n  heapq ,  functools;\n\n heap   push\nHEAPQ\n---\n")
        #expect(parsed == ["Kestrelmoor", "heapq", "functools", "heap push"])
    }

    @Test func theDictionaryDropsOverlongEntriesAndIsCapped() {
        let long = String(repeating: "x", count: 41)
        #expect(SpeechVocabulary.cleanDictionary([long, "ok"]) == ["ok"])
        let many = (0..<150).map { "word\($0)" }
        #expect(SpeechVocabulary.cleanDictionary(many).count == SpeechVocabulary.maximumDictionaryCount)
    }

    @Test func theEngineSendsTheDictionaryStarterCodeAndThenTheCandidatesCode() async throws {
        var settings = EngineSettings()
        settings.thinkerSchedule.enabled = false
        let talker = ScriptedChatModel()
        talker.enqueue(Harness.intro)
        let input = FakeSpeechInput()
        let engine = try InterviewEngine(
            config: InterviewConfig(dossier: Fixtures.dossier, mode: .voice, speechDictionary: ["Kestrelmoor"]),
            dependencies: EngineDependencies(
                talker: talker, thinker: ScriptedChatModel(), speechInput: input, speechOutput: FakeSpeechOutput(),
                clock: ManualClock()),
            settings: settings, starterCode: "def has_pair_with_gap(nums: List[int], k: int) -> bool:\n    pass\n")
        await engine.start()
        try await eventually { !input.vocabularyCalls.isEmpty }
        let first = input.vocabularyCalls[0]
        #expect(first.first == "Kestrelmoor")
        #expect(first.contains("has_pair_with_gap"), "the starter code's names, before the editor reports any code")
        #expect(first.contains("O of n log n"))

        await engine.codeChanged("def has_pair_with_gap(nums, k):\n    seen_values = set()\n")
        try await eventually { input.vocabularyCalls.last?.contains("seen_values") == true }
        #expect(input.vocabularyCalls.last?.first == "Kestrelmoor")
        await engine.end(reason: .userEnded)
    }

    @Test func theDictionaryIsNamedInVoicePromptsOnly() throws {
        var config = InterviewConfig(dossier: Fixtures.dossier, mode: .voice, speechDictionary: ["Kestrelmoor", "functools"])
        let talker = try TalkerPrompt(config: config).systemPrompt
        let thinker = try ThinkerSession(config: config).systemPrompt
        for prompt in [talker, thinker] {
            #expect(prompt.contains("words they use that recognition may get wrong: \"Kestrelmoor\", \"functools\""))
            #expect(PromptLibrary.placeholders(in: prompt).isEmpty)
        }
        config.mode = .text
        #expect(!(try TalkerPrompt(config: config).systemPrompt.contains("Kestrelmoor")), "typed text isn't misheard")
        #expect(!(try ThinkerSession(config: config).systemPrompt.contains("Kestrelmoor")))
        config.mode = .voice
        config.speechDictionary = []
        #expect(!(try TalkerPrompt(config: config).systemPrompt.contains("words they use")))
    }

    @Test func aConfigSavedBeforeTheDictionaryReadsWithNone() throws {
        let config = InterviewConfig(dossier: Fixtures.dossier, candidateName: "Ada", speechDictionary: ["heapq"])
        var json = try #require(try JSONSerialization.jsonObject(with: JSONEncoder().encode(config)) as? [String: Any])
        #expect(json["speechDictionary"] as? [String] == ["heapq"])
        json["speechDictionary"] = nil
        let older = try JSONDecoder().decode(InterviewConfig.self, from: JSONSerialization.data(withJSONObject: json))
        #expect(older.speechDictionary.isEmpty)
        #expect(older.candidateName == "Ada" && older.mode == config.mode && older.dossier.id == config.dossier.id)
    }

    @Test func identifiersSkipKeywordsAndShortNames() {
        let code = "def max_profit(prices: List[int]) -> int:\n    lo = 0\n    for price in prices:\n        pass\n"
        #expect(InterviewEngine.identifiers(in: code, limit: 60) == ["max_profit", "prices", "price"])
    }
}
