import Foundation

/// Error messages people can read.
///
/// The errors that cross into the session (`ChatModelError`, `StructuredReplyError`, the
/// scripted model's, the session's own) are `LocalizedError`s with actionable text, so this is
/// only what `localizedDescription` gets wrong: a `DecodingError` (a damaged dossier or session
/// file) says "The data couldn't be read because it isn't in the correct format." without
/// saying where, and a cancellation says nothing at all.
enum ErrorText {
    static func describe(_ error: any Error) -> String {
        if error is CancellationError { return "Cancelled." }
        if let decoding = error as? DecodingError { return describe(decoding) }
        return error.localizedDescription
    }

    /// "path: what went wrong", e.g. `editor.fontSize: Expected to decode Int but found a string`.
    static func describe(_ error: DecodingError) -> String {
        switch error {
        case .typeMismatch(_, let context), .valueNotFound(_, let context), .keyNotFound(_, let context),
             .dataCorrupted(let context):
            let path = context.codingPath.map { $0.intValue.map { "[\($0)]" } ?? $0.stringValue }
                .joined(separator: ".").replacingOccurrences(of: ".[", with: "[")
            return path.isEmpty ? context.debugDescription : "\(path): \(context.debugDescription)"
        @unknown default:
            return error.localizedDescription
        }
    }
}

extension Date {
    /// This moment without its fractional second. Session files store ISO 8601 dates, which
    /// keep whole seconds only; rounding first makes what is in memory equal what is saved.
    static var nowInWholeSeconds: Date {
        Date(timeIntervalSince1970: Date().timeIntervalSince1970.rounded(.down))
    }
}
