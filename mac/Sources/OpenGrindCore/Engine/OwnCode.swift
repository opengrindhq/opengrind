import Foundation

/// Which lines of the editor are the candidate's own: what remains of their code once the starter
/// it opened with is taken away, both read the same way. Nothing here knows a language: no comment
/// marks, keywords, braces or the signature's names, so it reads every language, and any language
/// added later, alike.
///
/// Both texts are split into lines, each trimmed, blank lines dropped, and the headers a Build
/// project's text puts between its files (`BuildProjectText`) dropped, as the app's own marker
/// rather than anything written. Then each starter line takes away at most one equal line of the
/// code: a multiset difference, not a line-by-line diff, so starter lines moved, pasted again or
/// reordered stay the starter's, and a starter line they changed is theirs. The starter is always
/// given: an editor that opened empty passes an empty one, and then every line counts.
public enum OwnCode {
    public static func lines(in code: String, starter: String) -> [String] {
        var left: [String: Int] = [:]
        for line in rendered(starter) { left[line, default: 0] += 1 }
        return rendered(code).filter { line in
            guard let n = left[line], n > 0 else { return true }
            left[line] = n - 1
            return false
        }
    }

    public static func count(in code: String, starter: String) -> Int { lines(in: code, starter: starter).count }

    /// A text as both sides are compared: trimmed lines, with no blank line and no project header.
    static func rendered(_ text: String) -> [String] {
        text.split(separator: "\n", omittingEmptySubsequences: true)
            .filter { BuildProjectText.path(inHeader: $0) == nil }
            .map { $0.trimmingCharacters(in: .whitespacesAndNewlines) }
            .filter { !$0.isEmpty }
    }
}
