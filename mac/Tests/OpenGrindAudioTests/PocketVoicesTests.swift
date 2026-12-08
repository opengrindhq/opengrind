import Testing
@testable import OpenGrindAudio

@Suite("PocketTTS voices")
struct PocketVoicesTests {
    @Test func michaelIsTheDefaultAndEveComesSecond() {
        #expect(PocketVoices.defaultVoice == "michael")
        #expect(PocketVoices.all.prefix(2).map(\.id) == ["michael", "eve"])
        #expect(PocketVoices.all.prefix(2).map(\.description) == ["Male", "Female"])
    }

    @Test func theListIsTheChosenSixteen() {
        let ids = PocketVoices.all.map(\.id)
        #expect(ids == ["michael", "eve", "jane", "alba", "bill_boerst", "caro_davy", "peter_yearsley", "stuart_bell", "anna", "azelma",
                        "charles", "eponine", "fantine", "george", "paul", "vera"])
        #expect(Set(ids).count == ids.count)
        #expect(ids.allSatisfy { $0.allSatisfy { $0.isLowercase || $0 == "_" } }, "PocketTTS's own file names")
    }

    @Test func jeanIsNotOfferedAndASavedJeanSpeaksWithMichael() {
        #expect(PocketVoices.named("jean") == nil)
        #expect(PocketTTSEngine.Voice.named("jean") == .builtIn("michael"), "its corpus is non-commercial only")
    }

    @Test func aRetiredVoiceSpeaksWithTheDefaultAndOthersKeepTheirName() {
        #expect(PocketVoices.retired.isDisjoint(with: PocketVoices.all.map(\.id)))
        for retired in PocketVoices.retired { #expect(PocketTTSEngine.Voice.named(retired) == .builtIn("michael"), "\(retired)") }
        #expect(PocketTTSEngine.Voice.named("paul") == .builtIn("paul"))
        #expect(PocketTTSEngine.Voice.named("marius") == .builtIn("marius"), "one PocketTTS has but the list doesn't offer")
    }
}
