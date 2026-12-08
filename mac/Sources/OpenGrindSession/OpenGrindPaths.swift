import Foundation
import OpenGrindAudio
import OpenGrindDossier

/// Where OpenGrind keeps its files (docs/mac/architecture.md § Persistence).
///
/// Everything hangs off one root so tests, previews and the CLI can point the whole app at a
/// temporary directory with a single value.
public struct OpenGrindPaths: Sendable, Hashable {
    /// `~/Library/Application Support/OpenGrind`, or a test override.
    public var root: URL
    /// A built catalog read ahead of everything else, for trying a change before it is published
    /// (`--catalog-dir=`). Nil in normal use.
    public var localCatalog: URL?

    public init(root: URL, localCatalog: URL? = nil) {
        self.root = root
        self.localCatalog = localCatalog
    }

    /// `~/Library/Application Support/OpenGrind`.
    public static var standard: OpenGrindPaths {
        OpenGrindPaths(root: URL.applicationSupportDirectory.appending(path: "OpenGrind", directoryHint: .isDirectory))
    }

    /// `settings.json`.
    public var settingsFile: URL { root.appending(path: "settings.json", directoryHint: .notDirectory) }
    /// One directory per interview (`SessionStore`).
    public var sessions: URL { root.appending(path: "sessions", directoryHint: .isDirectory) }
    /// A Build question's unfinished projects, per question, format and language (`BuildDraftStore`).
    public var buildDrafts: URL { root.appending(path: "build-drafts", directoryHint: .isDirectory) }
    /// Models, voices and the phrase cache, as the audio module lays them out.
    public var audio: AudioPaths { AudioPaths(root: root) }

    /// The folder the old downloaded catalog lived in. Nothing writes it any more; it is the user's to delete.
    public var legacyCatalog: URL { root.appending(path: "catalog", directoryHint: .isDirectory) }
    /// Progress, your lists, drafts, unsent posts and the outbox, kept safe by the store (`OpenGrindData.UserStore`).
    public var userDatabase: URL { root.appending(path: "user.db", directoryHint: .notDirectory) }
    /// The plan as last seen: a status, a percentage and a date, kept so the start check needs no network (`PlanCache`).
    public var planFile: URL { root.appending(path: "plan.json", directoryHint: .notDirectory) }
    /// Launches that didn't reach the first screen (`LaunchGuard`).
    public var launchStateFile: URL { root.appending(path: "launch-state.json", directoryHint: .notDirectory) }
    /// Progress before user.db: read once, at the first launch with user.db, and left in place.
    public var progressFile: URL { root.appending(path: "progress.json", directoryHint: .notDirectory) }
    /// Questions you flagged, on their own, so a bad record here can't touch your progress (`QuestionFlagStore`).
    public var flagsFile: URL { root.appending(path: "flags.json", directoryHint: .notDirectory) }

    /// A built catalog read ahead of everything for trying a change (`--catalog-dir=`). The app's catalog is `catalog.db`, read
    /// through `CatalogRepository`.
    public func problemLibrary() -> ProblemLibrary {
        ProblemLibrary(catalogDirectories: [localCatalog].compactMap { $0 })
    }
}
