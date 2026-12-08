import Foundation
import OpenGrindAudio
import OpenGrindCore
import Testing
@testable import OpenGrindSession

/// Cloned voices in the settings, their selection, and their files.
@Suite("Cloned voices")
struct ClonedVoiceTests {
    static let id = UUID(uuidString: "6F1A2B3C-4D5E-4F60-8172-839405A6B7C8")!

    @Test func anOlderSettingsFileHasNoClonedVoices() throws {
        // Written before cloning existed: no "clonedVoices" key at all.
        let file = Data(#"{"version": 2, "voice": {"engine": "pocket", "voice": "paul"}}"#.utf8)
        let settings = try SettingsStore.decode(file)
        #expect(settings.clonedVoices.isEmpty)
        #expect(settings.voice.voice == "paul")
        #expect(settings.voice.cloneID == nil)
    }

    @Test func clonedVoicesRoundTripThroughTheFile() throws {
        let temp = TemporaryDirectory()
        let store = SettingsStore(paths: OpenGrindPaths(root: temp.url))
        var settings = OpenGrindSettings()
        let voice = ClonedVoice(id: Self.id, name: "Priya", created: Date(timeIntervalSince1970: 1_793_000_000.7), seconds: 9.4)
        settings.clonedVoices = [voice]
        settings.voice = .clone(Self.id)
        try store.save(settings)
        let read = try store.load()
        #expect(read == settings, "the date is kept to the second, as written")
        #expect(read.clonedVoices.first?.file == "\(Self.id.uuidString).wav")
        let text = try String(contentsOf: store.fileURL, encoding: .utf8)
        #expect(text.contains("\"created\" : \"2026-10-26T"), "a readable date, whatever the encoder's strategy")
        #expect(text.contains("\"voice\" : \"clone:\(Self.id.uuidString)\""))
    }

    @Test func aSessionsConfigKeepsTheVoiceItWasRecordedWith() throws {
        // Session files encode dates as ISO 8601 and settings files as numbers; a clone's date
        // reads back from either.
        var record = OpenGrindSettings()
        record.clonedVoices = [ClonedVoice(id: Self.id, name: "Priya", created: Date(timeIntervalSince1970: 1_793_000_000))]
        let encoder = JSONEncoder()
        encoder.dateEncodingStrategy = .iso8601
        let data = try encoder.encode(record)
        let decoder = JSONDecoder()
        decoder.dateDecodingStrategy = .iso8601
        #expect(try Backfill.decode(OpenGrindSettings.self, from: data, decoder: decoder) == record)
    }

    @Test func aDamagedEntryIsReadLeniently() throws {
        let file = Data(#"""
        {"clonedVoices": [
            {"id": "6F1A2B3C-4D5E-4F60-8172-839405A6B7C8", "created": 813000000},
            {"file": "0B6C1E52-7C5A-4D8B-9E10-2F3A4B5C6D7E.wav", "name": "  "}
        ]}
        """#.utf8)
        let voices = try SettingsStore.decode(file).clonedVoices
        #expect(voices.count == 2)
        #expect(voices[0].name == "Cloned voice")
        #expect(voices[0].file == "\(Self.id.uuidString).wav")
        #expect(voices[0].created == Date(timeIntervalSinceReferenceDate: 813_000_000), "a number is a reference-date timestamp")
        #expect(voices[1].id == UUID(uuidString: "0B6C1E52-7C5A-4D8B-9E10-2F3A4B5C6D7E"), "the id comes from the file name")
        #expect(voices[1].name == "Cloned voice")
        #expect(voices[1].created == .distantPast)
    }

    @Test func theSelectionNamesTheClone() {
        let settings = VoiceSettings.clone(Self.id)
        #expect(settings.engine == .pocket)
        #expect(settings.voice == "clone:\(Self.id.uuidString)")
        #expect(settings.cloneID == Self.id)
        #expect(settings.isClone)
        var kokoro = settings
        kokoro.engine = .kokoro
        #expect(kokoro.cloneID == nil, "only PocketTTS speaks clones")
        var builtIn = VoiceSettings()
        builtIn.voice = "paul"
        #expect(builtIn.cloneID == nil && !builtIn.isClone)
        var broken = VoiceSettings()
        broken.voice = "clone:not-a-uuid"
        #expect(broken.isClone && broken.cloneID == nil)
    }

    @Test func deletingAVoiceDeletesItsClipAndEmbedding() throws {
        let temp = TemporaryDirectory()
        let files = ClonedVoiceFiles(paths: AudioPaths(root: temp.url))
        let voice = ClonedVoice(id: Self.id, name: "Priya")
        try files.write([Float](repeating: 0.1, count: 24_000), for: voice.id)
        #expect(files.clipExists(for: voice))
        #expect(files.clip(of: voice) == temp.url.appending(path: "voices/clones/\(Self.id.uuidString).wav"))
        let embedding = PocketTTSEngine.embeddingURL(forClip: files.clip(of: voice), paths: files.paths)
        #expect(embedding.lastPathComponent.hasPrefix("clone-"))
        try Data([1, 2, 3]).write(to: embedding)
        files.delete(voice)
        #expect(!files.clipExists(for: voice))
        #expect(!FileManager.default.fileExists(atPath: embedding.path))
        files.delete(voice)  // twice is harmless
    }
}

/// The real thing, with PocketTTS and its encoder from disk (`OPENGRIND_AUDIO_MODELS=1`): a clip
/// cloned through the speech stack, used for the voice and the phrase cache, and the default
/// voice with a reason once the clip is gone. Speaks into memory only; no microphone, no sound.
@Suite(.enabled(if: ProcessInfo.processInfo.environment["OPENGRIND_AUDIO_MODELS"] == "1"), .serialized)
struct ClonedVoiceModelTests {
    @Test(.timeLimit(.minutes(10)))
    func aClonedVoiceSpeaksAndFallsBackWhenItsClipIsGone() async throws {
        let temp = TemporaryDirectory()
        let paths = OpenGrindPaths(root: temp.url)
        let stack = SpeechStack(paths: paths)
        try #require(stack.isDownloaded(.pocketTTS), "PocketTTS must be downloaded for this test")

        // Reference speech from the system voice, rendered to memory.
        let system = SystemTTSEngine()
        try await system.prepare()
        let reference = try await system.render("Hi, thanks for joining. Here's a quick puzzle: given a list of daily prices, find the best day to buy and the best day to sell.")
        let clip = try VoiceClip.prepare(reference.samples, sampleRate: reference.sampleRate)
        let id = UUID()
        let files = ClonedVoiceFiles(paths: paths.audio)
        try files.write(clip, for: id)

        let steps = StepLog()
        let made = try await stack.cloneVoice(id) { await steps.add($0) }
        #expect(made.voiceID.hasPrefix("clone-"))
        #expect(await steps.all.last == .encoding)
        #expect(FileManager.default.fileExists(atPath: PocketTTSEngine.embeddingURL(forClip: files.clip(for: id), paths: paths.audio).path))

        let choice = await stack.voice(for: .clone(id))
        #expect(!choice.isFallback)
        #expect(choice.engine.voiceID == made.voiceID)
        let audio = try await choice.engine.render("What happens if the list is empty?")
        #expect(audio.duration > 0.5)

        // Stock lines are rendered in the cloned voice, keyed by it.
        let rendered = await stack.prerender(["Take your time."], with: choice.engine)
        #expect(rendered == 1)
        #expect(await stack.phraseCache.contains("Take your time.", engine: choice.engine))

        // The clip is deleted behind the session's back: Alba speaks, and says why.
        files.delete(id: id)
        let fallback = await stack.voice(for: .clone(id))
        #expect(fallback.isFallback)
        #expect(fallback.engine.voiceID == "alba")
        #expect(fallback.fallbackReason == "The cloned voice's recording is missing; using Alba, the default voice.")
    }
}

private actor StepLog {
    private(set) var all: [VoiceCloneStep] = []
    func add(_ step: VoiceCloneStep) { all.append(step) }
}
