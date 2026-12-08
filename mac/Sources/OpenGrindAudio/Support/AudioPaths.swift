import Foundation

/// Where the audio layer keeps files under `~/Library/Application Support/OpenGrind/`.
///
/// FluidAudio keeps its own CoreML models under `~/Library/Application Support/FluidAudio/Models/`;
/// only what OpenGrind downloads or produces itself lives here (see docs/mac/architecture.md § Persistence).
public struct AudioPaths: Sendable, Hashable {
    /// The `OpenGrind` application-support directory (or a test override).
    public var root: URL

    public init(root: URL) {
        self.root = root
    }

    /// `~/Library/Application Support/OpenGrind`.
    public static var standard: AudioPaths {
        let base = FileManager.default.urls(for: .applicationSupportDirectory, in: .userDomainMask)[0]
        return AudioPaths(root: base.appendingPathComponent("OpenGrind", isDirectory: true))
    }

    /// Models OpenGrind downloads itself (Smart Turn).
    public var models: URL { root.appendingPathComponent("models", isDirectory: true) }
    /// Cloned voice embeddings.
    public var voices: URL { root.appendingPathComponent("voices", isDirectory: true) }
    /// The reference clips voices are cloned from (Settings → Voice → Add a voice).
    public var clonedVoices: URL { voices.appendingPathComponent("clones", isDirectory: true) }
    /// Pre-rendered phrase audio, keyed by engine + voice + text.
    public var phraseCache: URL { voices.appendingPathComponent("cache", isDirectory: true) }

    /// Creates `url` (and parents) if needed and returns it.
    @discardableResult
    public static func ensureDirectory(_ url: URL) throws -> URL {
        try FileManager.default.createDirectory(at: url, withIntermediateDirectories: true)
        return url
    }
}
