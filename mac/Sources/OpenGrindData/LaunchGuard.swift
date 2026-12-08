import Foundation

/// Counts launches that didn't reach the first screen (rule 7). It lives in a small file of its own, outside both
/// databases, because the answer decides whether either may be opened.
public struct LaunchGuard: Sendable {
    public enum Decision: String, Sendable, Equatable {
        /// Start as usual.
        case normal
        /// Two launches in a row stopped early: use the catalog that came with the app, and don't sync.
        case bundledCatalog
        /// Three or more: show the recovery screen and open no database.
        case recovery
    }

    /// What the file holds.
    public struct State: Codable, Sendable, Equatable {
        /// Launches since the last first screen.
        public var crashes: Int
        /// The last step a launch reported before it stopped, for the recovery screen's report.
        public var step: String
        /// The app version that wrote this, so a new version gets a fresh start.
        public var version: String
        /// Tries at bringing the old progress files in that did not finish.
        public var importAttempts: Int?
    }

    public static let bundledAt = 2
    public static let recoveryAt = 3

    public let file: URL
    public let version: String

    public init(file: URL, version: String) {
        self.file = file
        self.version = version
    }

    /// What the file says now, or a clean state when it's missing, unreadable, or from another app version.
    public func read() -> State {
        guard let data = try? Data(contentsOf: file), let state = try? JSONDecoder().decode(State.self, from: data) else {
            return State(crashes: 0, step: "", version: version, importAttempts: nil)
        }
        return state.version == version ? state : State(crashes: 0, step: "", version: version, importAttempts: nil)
    }

    /// Call first thing at launch, before the updater and before any database. Counts this launch, and says what to do.
    public func begin() -> (decision: Decision, previousStep: String) {
        let state = read()
        let decision: Decision = state.crashes >= Self.recoveryAt ? .recovery : state.crashes >= Self.bundledAt ? .bundledCatalog : .normal
        // The recovery screen keeps the step the failing launches stopped at, however often it is opened.
        write(State(crashes: state.crashes + 1, step: decision == .recovery ? state.step : "launch", version: version, importAttempts: state.importAttempts))
        return (decision, state.step)
    }

    /// Records how far this launch got. Cheap, so call it before each risky step. Does nothing once the count says recovery.
    public func step(_ name: String) {
        var state = read()
        if state.crashes > Self.recoveryAt { return }
        state.step = name
        write(state)
    }

    /// A launch that is bringing the old progress files in is slow by nature, so it is not counted as a crash while it runs. It has a
    /// count of its own: after three tries that never finished, the app starts with nothing and says so. Returns the number of this try.
    public func beginImport() -> Int {
        var state = read()
        state.crashes = 0
        state.importAttempts = (state.importAttempts ?? 0) + 1
        write(state)
        return state.importAttempts ?? 1
    }

    public func importFinished() {
        var state = read()
        state.importAttempts = nil
        write(state)
    }

    public static let importTries = 3

    /// The first screen is up: this launch wasn't a crash.
    public func reachedFirstScreen() {
        var state = read()
        state.crashes = 0
        state.step = "first-screen"
        write(state)
    }

    private func write(_ state: State) {
        try? FileManager.default.createDirectory(at: file.deletingLastPathComponent(), withIntermediateDirectories: true)
        if let data = try? JSONEncoder().encode(state) { try? data.write(to: file, options: .atomic) }
    }
}
