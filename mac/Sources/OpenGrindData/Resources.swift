import Foundation

/// The format files the app carries (copies of `formats/`, kept equal by `jobs/verify/formats.py`).
enum DataResources {
    /// Where SwiftPM puts this module's resources, looked up by hand: `Bundle.module` stops the app when the
    /// bundle is missing, and a missing file here must be an error the launch can report.
    static var bundleFolders: [URL] {
        final class Marker {}
        let owner = Bundle(for: Marker.self)
        return [Bundle.main.resourceURL, owner.resourceURL, Bundle.main.bundleURL, owner.bundleURL.deletingLastPathComponent()].compactMap { $0 }
    }

    static func bundle() -> Bundle? {
        for folder in bundleFolders {
            if let bundle = Bundle(url: folder.appending(path: "OpenGrind_OpenGrindData.bundle")) { return bundle }
        }
        return nil
    }

    /// `Resources/formats/<name>`.
    static func format(_ name: String) throws -> String {
        guard let root = bundle()?.resourceURL else { throw DataError.resourcesMissing }
        let url = root.appending(path: "Resources/formats/\(name)")
        let alt = root.appending(path: "formats/\(name)")
        for candidate in [url, alt] {
            if let text = try? String(contentsOf: candidate, encoding: .utf8) { return text }
        }
        throw DataError.resourceMissing(name)
    }

    /// The folder with the bundled shard set (`Resources/Shards`), when the app was built with one.
    static func shardsFolder() -> URL? {
        guard let root = bundle()?.resourceURL else { return nil }
        for candidate in [root.appending(path: "Resources/Shards"), root.appending(path: "Shards")] {
            var isFolder: ObjCBool = false
            if FileManager.default.fileExists(atPath: candidate.path, isDirectory: &isFolder), isFolder.boolValue { return candidate }
        }
        return nil
    }
}

public enum DataError: Error, LocalizedError, Sendable, Equatable {
    case resourcesMissing
    case resourceMissing(String)
    case schemaUnreadable(String)

    public var errorDescription: String? {
        switch self {
        case .resourcesMissing: "The app's data files are missing from this copy of OpenGrind."
        case .resourceMissing(let name): "\(name) is missing from this copy of OpenGrind."
        case .schemaUnreadable(let why): "A schema file couldn't be read: \(why)"
        }
    }
}
