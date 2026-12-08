import Foundation
import os
import OpenGrindData

/// The app's copy of `formats/server.json`: the files host, the fallback, the keys the app trusts. If the copy can't be read the
/// app opens offline and says so in the log: `Bundle.module` would stop the app when its bundle is missing, so the
/// bundle is looked up by hand.
public enum ServerFile {
    /// Where SwiftPM puts this module's resources.
    static var resourceBundleFolders: [URL] {
        final class Marker {}
        let owner = Bundle(for: Marker.self)
        return [Bundle.main.resourceURL, owner.resourceURL, Bundle.main.bundleURL, owner.bundleURL.deletingLastPathComponent()].compactMap { $0 }
    }

    static func bundledFile(in folders: [URL]) -> URL? {
        for folder in folders {
            let bundle = folder.appending(path: "OpenGrind_OpenGrindSession.bundle")
            if let file = Bundle(url: bundle)?.url(forResource: "server", withExtension: "json") { return file }
        }
        return nil
    }

    public static func bundledData() -> Data? {
        bundledFile(in: resourceBundleFolders).flatMap { try? Data(contentsOf: $0) }
    }

    /// An address that can't resolve: with no usable setting the app still opens, offline.
    static let unreachableBaseURL = URL(string: "https://server-setting-missing.invalid")!

    /// `https://<host>`: where the files are served from, and where an app with no pointer yet looks.
    public static let defaultBaseURL = baseURL(fromServerJSON: bundledData())

    static func baseURL(fromServerJSON data: Data?) -> URL {
        struct Server: Decodable { var host: String }
        guard let data, let server = try? JSONDecoder().decode(Server.self, from: data), !server.host.isEmpty,
              let url = URL(string: "https://" + server.host) else {
            Logger(subsystem: "OpenGrind", category: "server").error("server.json is missing or unreadable: starting offline")
            return unreachableBaseURL
        }
        return url
    }

    /// The public client id of the Google sign-in (`googleClientId` in server.json), or nil while there is none: the file may say null,
    /// leave it out, or the copy may be an older one. With none, the app offers no Google button anywhere.
    public static var googleClientID: String? { googleClientID(fromServerJSON: bundledData()) }

    static func googleClientID(fromServerJSON data: Data?) -> String? {
        struct Server: Decodable { var googleClientId: String? }
        let id = data.flatMap { try? JSONDecoder().decode(Server.self, from: $0) }?.googleClientId?.trimmingCharacters(in: .whitespaces)
        return id?.isEmpty == false ? id : nil
    }

    /// What the sync client trusts, or nil when the copy is missing (the app then runs on the bundled data and never syncs).
    public static func config() -> ServerConfig? {
        bundledData().flatMap(ServerConfig.decode)
    }
}
