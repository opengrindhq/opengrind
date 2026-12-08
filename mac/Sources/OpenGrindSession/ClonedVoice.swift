import Foundation
import OpenGrindAudio

/// A voice cloned from a recording (Settings → Voice → Add a voice), listed in
/// `OpenGrindSettings.clonedVoices`. The clip itself is a file under `AudioPaths.clonedVoices`;
/// the embedding PocketTTS makes from it is cached beside the other voices.
///
/// Decoded leniently: a missing name, file or date takes a stand-in rather than failing the
/// whole settings file, which `Backfill` can't fill for list items.
public struct ClonedVoice: Codable, Sendable, Hashable, Identifiable {
    public var id: UUID
    public var name: String
    /// The clip's file name in `AudioPaths.clonedVoices` (`<id>.wav`).
    public var file: String
    public var created: Date
    /// The clip's length, for the list.
    public var seconds: Double?

    public init(id: UUID = UUID(), name: String, created: Date = Date(), seconds: Double? = nil) {
        self.id = id
        self.name = name
        file = Self.fileName(for: id)
        // Whole seconds, as the file keeps it, so a saved voice reads back equal.
        self.created = Date(timeIntervalSinceReferenceDate: created.timeIntervalSinceReferenceDate.rounded(.down))
        self.seconds = seconds
    }

    /// Clips are named by the voice's id, so a selection (`VoiceSettings.cloneID`) finds its
    /// clip without the list: a voice being previewed isn't in the list yet.
    public static func fileName(for id: UUID) -> String { "\(id.uuidString).wav" }

    private enum CodingKeys: String, CodingKey { case id, name, file, created, seconds }

    public init(from decoder: any Decoder) throws {
        let container = try decoder.container(keyedBy: CodingKeys.self)
        let file = try? container.decodeIfPresent(String.self, forKey: .file)
        let fromFile = file.flatMap { UUID(uuidString: ($0 as NSString).deletingPathExtension) }
        id = (try? container.decodeIfPresent(UUID.self, forKey: .id)) ?? fromFile ?? UUID()
        let name = (try? container.decodeIfPresent(String.self, forKey: .name))?.trimmingCharacters(in: .whitespacesAndNewlines)
        self.name = name.flatMap { $0.isEmpty ? nil : $0 } ?? "Cloned voice"
        self.file = file ?? Self.fileName(for: id)
        // Written as ISO 8601 text whatever the encoder's date strategy: `settings.json` and a
        // session's `config.json` use different ones. A number is read too.
        if let text = try? container.decodeIfPresent(String.self, forKey: .created), let date = try? Date(text, strategy: .iso8601) {
            created = date
        } else if let seconds = try? container.decodeIfPresent(Double.self, forKey: .created) {
            created = Date(timeIntervalSinceReferenceDate: seconds)
        } else {
            created = .distantPast
        }
        seconds = try? container.decodeIfPresent(Double.self, forKey: .seconds)
    }

    public func encode(to encoder: any Encoder) throws {
        var container = encoder.container(keyedBy: CodingKeys.self)
        try container.encode(id, forKey: .id)
        try container.encode(name, forKey: .name)
        try container.encode(file, forKey: .file)
        try container.encode(created.formatted(.iso8601), forKey: .created)
        try container.encodeIfPresent(seconds, forKey: .seconds)
    }
}

extension VoiceSettings {
    /// How a cloned voice is named in `voice`: "clone:" and its id.
    public static let clonePrefix = "clone:"

    /// PocketTTS speaking with the cloned voice `id`.
    public static func clone(_ id: UUID) -> VoiceSettings {
        var settings = VoiceSettings()
        settings.engine = .pocket
        settings.voice = clonePrefix + id.uuidString
        return settings
    }

    /// The cloned voice this selects, if it selects one (only PocketTTS clones).
    public var cloneID: UUID? {
        guard engine == .pocket, let voice, voice.hasPrefix(Self.clonePrefix) else { return nil }
        return UUID(uuidString: String(voice.dropFirst(Self.clonePrefix.count)))
    }

    /// Whether `voice` names a clone at all, even one whose id doesn't parse.
    public var isClone: Bool { voice?.hasPrefix(Self.clonePrefix) == true }
}

/// The cloned voices' files: clips under `AudioPaths.clonedVoices` and the embeddings PocketTTS
/// cached from them.
public struct ClonedVoiceFiles: Sendable {
    public let paths: AudioPaths

    public init(paths: AudioPaths) {
        self.paths = paths
    }

    public func clip(for id: UUID) -> URL {
        paths.clonedVoices.appendingPathComponent(ClonedVoice.fileName(for: id))
    }

    public func clip(of voice: ClonedVoice) -> URL {
        paths.clonedVoices.appendingPathComponent(voice.file)
    }

    public func clipExists(for voice: ClonedVoice) -> Bool {
        FileManager.default.fileExists(atPath: clip(of: voice).path)
    }

    /// Saves a prepared clip (`VoiceClip.prepare`) for `id`.
    public func write(_ samples: [Float], for id: UUID) throws {
        try VoiceClip.write(samples, to: clip(for: id))
    }

    /// Deletes the clip and the embedding cloned from it. Phrases rendered in the voice stay in
    /// the phrase cache (its files are keyed by a hash, not by voice), a few MB at most.
    public func delete(_ voice: ClonedVoice) {
        delete(clip: clip(of: voice))
    }

    public func delete(id: UUID) {
        delete(clip: clip(for: id))
    }

    private func delete(clip: URL) {
        let fm = FileManager.default
        guard fm.fileExists(atPath: clip.path) else { return }
        try? fm.removeItem(at: PocketTTSEngine.embeddingURL(forClip: clip, paths: paths))
        try? fm.removeItem(at: PocketTTSEngine.legacyEmbeddingURL(forClip: clip, paths: paths))
        try? fm.removeItem(at: clip)
    }
}

/// The steps of making a cloned voice, for a progress line.
public enum VoiceCloneStep: Sendable, Equatable {
    /// The one-time encoder download; nil while the size isn't known yet.
    case downloadingEncoder(fraction: Double?)
    /// Encoding the clip and warming the new voice: a few seconds.
    case encoding
}

public enum VoiceCloneError: Error, LocalizedError, Sendable {
    case pocketNotDownloaded
    case clipMissing

    public var errorDescription: String? {
        switch self {
        case .pocketNotDownloaded: "PocketTTS isn't downloaded. Download it in Settings → Voice first: cloned voices speak through it."
        case .clipMissing: "The recording to clone from is missing."
        }
    }
}
