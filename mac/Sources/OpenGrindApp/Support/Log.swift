import Foundation
import os

/// The app's logging. `log stream --predicate 'subsystem == "com.dev.opengrind"'` shows
/// it; with `echoToStandardError` on (the `--demo` launch) every line is also printed to stderr,
/// so a run from a terminal can be followed without Console.
enum Log {
    static let app = Logger(subsystem: "com.dev.opengrind", category: "app")
    static let editor = Logger(subsystem: "com.dev.opengrind", category: "editor")
    static let interview = Logger(subsystem: "com.dev.opengrind", category: "interview")

    /// Set once at launch, before any logging, so reads need no synchronisation.
    nonisolated(unsafe) static var echoToStandardError = false

    static func notice(_ message: String, _ logger: Logger = app) {
        logger.notice("\(message, privacy: .public)")
        echo("notice", message)
    }

    static func error(_ message: String, _ logger: Logger = app) {
        logger.error("\(message, privacy: .public)")
        echo("error", message)
        heard.withLock { $0?.append(message) }
    }

    /// Errors logged since `listen()`, for the click tour: nil while nobody listens.
    private static let heard = OSAllocatedUnfairLock<[String]?>(initialState: nil)

    static func listen() { heard.withLock { $0 = [] } }

    /// The errors logged since the last call, and listens on.
    static func heardErrors() -> [String] {
        heard.withLock { errors in
            defer { if errors != nil { errors = [] } }
            return errors ?? []
        }
    }

    private static func echo(_ level: String, _ message: String) {
        guard echoToStandardError else { return }
        FileHandle.standardError.write(Data("[opengrind \(level)] \(message)\n".utf8))
    }
}
