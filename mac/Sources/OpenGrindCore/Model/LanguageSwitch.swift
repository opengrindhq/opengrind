import Foundation

/// The candidate switched the editor to another language mid-interview (or mid-practice).
///
/// The editor keeps a draft per language, so a switch never loses code; the engine only hears
/// which language is on screen from now on, with that language's code.
public struct LanguageSwitch: Codable, Sendable, Hashable {
    /// Seconds since the interview (or attempt) started.
    public var at: TimeInterval
    public var from: CodeLanguage
    public var to: CodeLanguage

    public init(at: TimeInterval, from: CodeLanguage, to: CodeLanguage) {
        self.at = at; self.from = from; self.to = to
    }

    /// The line the talker and thinker see, and the transcript shows.
    public var eventLine: String { "[the candidate switched the editor to \(to.displayName)]" }
}

/// One language's code as the candidate left it: the drafts of languages not in use at the end.
public struct CodeDraft: Codable, Sendable, Hashable {
    public var language: CodeLanguage
    public var code: String

    public init(language: CodeLanguage, code: String) {
        self.language = language; self.code = code
    }
}

extension [LanguageSwitch] {
    /// The language in use after these switches, starting from `initial`.
    public func finalLanguage(startingWith initial: CodeLanguage) -> CodeLanguage { last?.to ?? initial }

    /// "Python 3 → Java → Python 3": every language used, in order; empty when there was no switch.
    public func path(startingWith initial: CodeLanguage) -> [CodeLanguage] {
        isEmpty ? [] : [first?.from ?? initial] + map(\.to)
    }
}
