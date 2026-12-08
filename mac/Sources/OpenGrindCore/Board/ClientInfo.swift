import Foundation

/// What this build's board engine performs: `formats/client.json`, read from the copy in this module's resources.
/// The cue reader drops a verb not in `verbs` with newer-format, and the session sheet never names one.
public struct ClientInfo: Codable, Sendable, Hashable {
    public var client: Int
    public var figure: Int
    public var cues: Int
    public var verbs: [String]
    public var forms: [String]

    public init(client: Int, figure: Int, cues: Int, verbs: [String], forms: [String]) {
        self.client = client; self.figure = figure; self.cues = cues; self.verbs = verbs; self.forms = forms
    }

    /// The copy bundled with the app. jobs/verify/formats.py keeps it equal to formats/client.json.
    public static let current: ClientInfo = {
        guard let data = try? BoardFormats.data("client") else { fatalError("the bundled Formats/client.json is missing") }
        do {
            return try JSONDecoder().decode(ClientInfo.self, from: data)
        } catch {
            fatalError("the bundled Formats/client.json can't be read: \(error)")
        }
    }()
}

/// The format files the app reads as data: copies of formats/cues.json, figure.json, sheet.json and client.json.
public enum BoardFormats {
    public static func url(_ name: String) -> URL? {
        Bundle.module.url(forResource: name, withExtension: "json", subdirectory: "Formats")
    }

    public static func data(_ name: String) throws -> Data {
        guard let url = url(name) else { throw CocoaError(.fileNoSuchFile, userInfo: [NSFilePathErrorKey: "Formats/\(name).json"]) }
        return try Data(contentsOf: url)
    }
}
