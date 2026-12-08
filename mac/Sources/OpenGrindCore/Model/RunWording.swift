import Foundation

extension CodeLanguage {
    /// How code in the language reaches the tests, which decides what a run that stopped first is called.
    public enum Kind: String, Sendable, Hashable {
        /// Compiled before anything runs: an error there is a compile error.
        case compiled
        /// Read and run in one go: an error before the tests is one raised as it loads.
        case script
        /// One query, which the engine reads before it runs.
        case query
    }

    public var kind: Kind {
        switch self {
        case .cpp, .java: .compiled
        case .python, .javascript: .script
        case .sql: .query
        }
    }
}

/// What a run that never reached the tests is called (`RunResult.Status.compileError`), from why it
/// stopped and the language: a compiled language's code did not compile, a script stopped before
/// any test, a query was rejected, and a project or an empty editor was refused before any of
/// them saw it. One table, so every place that says it (the room's headline, the models' lines,
/// the fact sheet) says the same, and the words change in one place.
public struct RunWording: Sendable, Hashable {
    /// A verb phrase for the run: "did not compile". `notStarted` puts "it" before it.
    public let verb: String
    /// A short noun: "compile error".
    public let noun: String
    /// What the run's message is labelled with: "Compiler".
    public let messageLabel: String
    /// The room's headline: "Compile error".
    public let headline: String

    public var notStarted: String { "it \(verb)" }

    public init(language: CodeLanguage, rejected: RunResult.Rejection? = nil) {
        switch (rejected, language.kind) {
        case (.project?, _):
            (verb, noun, messageLabel, headline) = (
                "was not accepted: the project breaks one of the app's rules for projects", "project not accepted", "Project",
                "Project not accepted")
        case (.empty?, _):
            (verb, noun, messageLabel, headline) = ("had nothing to run", "nothing to run", "Note", "Nothing to run")
        case (nil, .compiled):
            (verb, noun, messageLabel, headline) = ("did not compile", "compile error", "Compiler", "Compile error")
        case (nil, .script):
            (verb, noun, messageLabel, headline) = (
                "did not start: an error before any test ran", "error before running", "Error", "Error before running")
        case (nil, .query):
            (verb, noun, messageLabel, headline) = ("was rejected before it ran", "query error", "SQLite", "Query error")
        }
    }

    public init(_ result: RunResult) { self.init(language: result.language, rejected: result.rejected) }
}
