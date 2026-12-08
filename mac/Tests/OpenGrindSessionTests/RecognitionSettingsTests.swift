import Foundation
import OpenGrindCore
import Testing
@testable import OpenGrindAudio
@testable import OpenGrindSession

@Suite("Recognition settings")
struct RecognitionSettingsTests {
    @Test("Each recogniser's row says how to choose it; the figures are for Advanced")
    func recogniserRowsArePlain() {
        for recognizer in TurnRecognizer.allCases {
            #expect(recognizer.summary.rangeOfCharacter(from: .decimalDigits) == nil, "\(recognizer)")
            #expect(!recognizer.summary.contains("key terms") && !recognizer.summary.contains("moondream"), "\(recognizer)")
        }
        #expect(TurnRecognizer.parakeetV2.summary == "English only.")
        #expect(TurnRecognizer.parakeetUltra.summary.contains("largest download"))
    }

    @Test("Turn-taking is described in words, with no silences in seconds")
    func turnTakingIsInWords() {
        #expect(Set(TurnTakingSensitivity.allCases.map(\.plainDescription)).count == TurnTakingSensitivity.allCases.count)
        for step in TurnTakingSensitivity.allCases {
            #expect(step.plainDescription.rangeOfCharacter(from: .decimalDigits) == nil, "\(step)")
        }
    }

    @Test func theDictionaryIsEmptyByDefaultAndRoundTrips() throws {
        #expect(OpenGrindSettings().recognition.dictionary.isEmpty)
        let temp = TemporaryDirectory()
        let store = SettingsStore(paths: OpenGrindPaths(root: temp.url))
        var settings = OpenGrindSettings()
        settings.recognition.dictionary = ["Kestrelmoor", "functools"]
        try store.save(settings)
        #expect(try store.load().recognition.dictionary == ["Kestrelmoor", "functools"])
    }

    @Test func aFileFromBeforeTheDictionaryReadsAsEmpty() throws {
        let settings = try SettingsStore.decode(Data(#"{"turnTaking": "snappy", "voice": {"engine": "kokoro"}}"#.utf8))
        #expect(settings.recognition == RecognitionSettings())
        #expect(settings.turnTaking == .snappy)
    }

    @Test func theSessionHandsTheCleanedDictionaryToTheEngine() {
        var settings = OpenGrindSettings()
        settings.recognition.dictionary = ["  heapq ", "HEAPQ", "Kestrelmoor", ""]
        let temp = TemporaryDirectory()
        let session = InterviewSession(
            setup: InterviewSetup(problem: Fixtures.dossier(), mode: .voice), settings: settings,
            services: SessionServices(
                models: .provided(InterviewSessionTests.scriptedModels().0), runner: FakeCodeRunner(),
                store: SessionStore(root: temp.url)))
        #expect(session.engineConfig.speechDictionary == ["heapq", "Kestrelmoor"])
    }

    /// TDT v2 replaced v3 for the re-decode on 30 Oct. Onboarding downloads
    /// `.batchASR`, the recommendation's model, so the two must stay the same model.
    @Test func theReDecodeIsParakeetV2() {
        #expect(OpenGrindSettings().recognition.model == .parakeetV2)
        #expect(TurnRecognizer.recommended.model == .batchASR)
        #expect(ModelManager.Model.batchASR.asrVersion == .v2)
        #expect(ModelManager.Model.essential.contains(.batchASR))
        #expect(SpeechStack.requiredModels(for: .voice) == [.vad, .batchASR])
    }

    // MARK: - The choice of recogniser

    @Test func theChoiceRoundTripsUnderAStableName() throws {
        let temp = TemporaryDirectory()
        let store = SettingsStore(paths: OpenGrindPaths(root: temp.url))
        var settings = OpenGrindSettings()
        settings.recognition.model = .parakeetUltra
        try store.save(settings)
        let text = try String(contentsOf: store.fileURL, encoding: .utf8)
        #expect(text.contains(#""model" : "parakeet-ultra""#))
        #expect(try store.load().recognition.model == .parakeetUltra)
    }

    @Test func aFileWithoutTheChoiceGetsTheRecommendation() throws {
        let settings = try SettingsStore.decode(Data(#"{"recognition": {"dictionary": ["heapq"]}}"#.utf8))
        #expect(settings.recognition.model == .parakeetV2)
        #expect(settings.recognition.dictionary == ["heapq"])
    }

    /// A later build's recogniser, or one this build dropped, mustn't cost the whole file.
    @Test func anUnknownOrMistypedChoiceReadsAsTheRecommendation() throws {
        for value in [#""whisper-large-v9""#, "42", "null", #"{"name": "x"}"#] {
            let json = #"{"turnTaking": "snappy", "recognition": {"model": \#(value), "dictionary": ["heapq"]}}"#
            let settings = try SettingsStore.decode(Data(json.utf8))
            #expect(settings.recognition.model == .parakeetV2, "\(value)")
            #expect(settings.recognition.dictionary == ["heapq"])
            #expect(settings.turnTaking == .snappy, "the rest of the file still reads")
        }
    }

    @Test func eachRecogniserNeedsItsOwnModel() {
        #expect(SpeechStack.requiredModels(for: .voice, recognizer: .parakeetV3) == [.vad, .batchASRv3])
        #expect(SpeechStack.requiredModels(for: .voice, recognizer: .parakeetUltra) == [.vad, .batchASRUltra])
        #expect(SpeechStack.requiredModels(for: .voice, recognizer: .apple) == [.vad], "macOS supplies Apple's model")
        #expect(SpeechStack.requiredModels(for: .textInVoiceOut, recognizer: .parakeetV3).isEmpty)
        #expect(ModelManager.Model.batchASRv3.asrVersion == .v3)
        #expect(ModelManager.Model.batchASRUltra.asrVersion == .ultra)
        #expect(ModelManager.Model.streamingASR.asrVersion == nil)
    }

    @Test func aRecogniserThatCanRunIsUsedAsChosen() {
        let choice = RecognizerChoice.resolve(.parakeetV3) { _ in true }
        #expect(choice.recognizer == .parakeetV3)
        #expect(!choice.isFallback)
        #expect(choice.fallbackReason == nil)
        #expect(choice.missingModel == nil)
    }

    @Test func aMissingParakeetFallsBackToTheBestDownloadedOneWithANotice() {
        // v3 chosen, not downloaded; Ultra and v2 are: v2 first, as the bench ranks them.
        let both = RecognizerChoice.resolve(.parakeetV3) { $0 != .parakeetV3 }
        #expect(both.recognizer == .parakeetV2)
        #expect(both.fallbackReason == "Parakeet TDT v3 isn't downloaded, so Parakeet TDT v2 transcribes your turns. Download it in Settings → Voice.")
        // Only Ultra downloaded.
        let ultra = RecognizerChoice.resolve(.parakeetV2) { $0 == .parakeetUltra }
        #expect(ultra.recognizer == .parakeetUltra)
        #expect(ultra.isFallback)
        #expect(ultra.missingModel == nil, "something can run, so nothing blocks the interview")
    }

    /// Apple's recogniser is much less accurate: it's used when chosen, never as a stand-in.
    @Test func appleIsNeverAStandIn() {
        let onlyApple = RecognizerChoice.resolve(.parakeetV2) { $0 == .apple }
        #expect(onlyApple.recognizer == nil)
        #expect(onlyApple.missingModel == .batchASR)
        #expect(onlyApple.fallbackReason == "Parakeet TDT v2 isn't downloaded, and no other recogniser is downloaded.")

        let apple = RecognizerChoice.resolve(.apple) { $0 == .apple || $0 == .parakeetV2 }
        #expect(apple.recognizer == .apple)
        #expect(!apple.isFallback)
    }

    @Test func appleNotInstalledFallsBackToParakeet() {
        let choice = RecognizerChoice.resolve(.apple) { $0 == .parakeetV3 }
        #expect(choice.recognizer == .parakeetV3)
        #expect(choice.fallbackReason == "Apple on-device isn't installed on this Mac, so Parakeet TDT v3 transcribes your turns. Install it in Settings → Voice.")
        let nothing = RecognizerChoice.resolve(.apple) { _ in false }
        #expect(nothing.recognizer == nil)
        #expect(nothing.missingModel == .batchASR, "the download that unblocks it is v2's, as onboarding offers")
    }

    /// The blocker names the chosen recogniser's model, not v2's.
    @Test func nothingDownloadedBlocksOnTheChosenModel() {
        let choice = RecognizerChoice.resolve(.parakeetUltra) { _ in false }
        #expect(choice.missingModel == .batchASRUltra)
        let blocker = SessionBlocker.speechModelsMissing([choice.missingModel!])
        #expect(blocker.message.contains("Accurate transcription (Parakeet Ultra)"))
    }
}
