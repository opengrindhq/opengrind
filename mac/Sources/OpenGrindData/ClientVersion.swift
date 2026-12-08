import Foundation

/// The version this app tells the servers, and the one it shows. Both Workers accept only `mac/X.Y.Z`, so a build whose bundle
/// version is anything else (an untagged build's commit hash, an empty or missing value) says `0.1.0` rather than being refused.
public enum ClientVersion {
    /// What an untagged build, or one with no bundle version, says it is.
    public static let fallback = "0.1.0"

    /// `raw` as it is when it is three whole numbers with dots between; otherwise `fallback`.
    public static func clean(_ raw: String?) -> String {
        guard let raw else { return fallback }
        let parts = raw.split(separator: ".", omittingEmptySubsequences: false)
        let valid = parts.count == 3 && parts.allSatisfy { !$0.isEmpty && $0.count <= 9 && $0.allSatisfy { $0.isASCII && $0.isNumber } }
        return valid ? raw : fallback
    }

    /// This app's version, from its bundle.
    public static var current: String {
        clean(Bundle.main.object(forInfoDictionaryKey: "CFBundleShortVersionString") as? String)
    }

    /// The value of the `OpenGrind-Client` header.
    public static var header: String { "mac/\(current)" }

    /// The commit a development build was made from, which the build script writes to its own Info.plist key.
    public static var commit: String? {
        let value = Bundle.main.object(forInfoDictionaryKey: "OpenGrindCommit") as? String
        return value.flatMap { $0.isEmpty ? nil : $0 }
    }
}
