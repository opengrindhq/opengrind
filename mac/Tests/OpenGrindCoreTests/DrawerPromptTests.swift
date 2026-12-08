import Foundation
import Testing
@testable import OpenGrindCore

/// The app's drawer prompt against the reference's: every file under jobs/verify/conformance/sheets/drawer
/// names a sheet file whose facts it renders, in each room the drawer serves, with its request and said, byte for byte.
@Suite struct DrawerPromptTests {
    static let sheets = URL(fileURLWithPath: #filePath).deletingLastPathComponent()
        .appending(path: "../../../jobs/verify/conformance/sheets").standardized
    static let folder = sheets.appending(path: "drawer")

    @Test func everyConformancePromptRendersByteForByte() throws {
        let files = try FileManager.default.contentsOfDirectory(at: Self.folder, includingPropertiesForKeys: nil)
            .filter { $0.pathExtension == "json" }.sorted { $0.lastPathComponent < $1.lastPathComponent }
        #expect(!files.isEmpty, "no drawer prompts under \(Self.folder.path)")
        var compared = 0
        for url in files {
            let file = try JSONValue.parse(Data(contentsOf: url))
            let sheet = try #require(file["sheet"]?.stringValue)
            let request = try #require(file["request"]?.stringValue)
            let said = try #require(file["said"]?.stringValue)
            let facts = SheetFacts(json: try #require(try JSONValue.parse(Data(contentsOf: Self.sheets.appending(path: sheet)))["facts"]))
            for c in try #require(file["cases"]?.arrayValue) {
                let room = try #require(c["room"]?.stringValue.flatMap(BoardRoom.init(rawValue:)))
                let want = try #require(c["text"]?.stringValue)
                let have = try DrawerPrompt.text(facts: facts, room: room, request: request, said: said)
                // Compared by scalars: String's == takes canonically equal texts as one.
                if Array(have.unicodeScalars) != Array(want.unicodeScalars) {
                    let a = want.components(separatedBy: "\n"), b = have.components(separatedBy: "\n")
                    let line = zip(a, b).enumerated().first { Array($0.element.0.unicodeScalars) != Array($0.element.1.unicodeScalars) }?.offset
                        ?? min(a.count, b.count)
                    Issue.record("""
                        \(url.lastPathComponent) (\(room.rawValue)) differs at line \(line + 1):
                        want: \(line < a.count ? a[line] : "<end>")
                        have: \(line < b.count ? b[line] : "<end>")
                        """)
                }
                compared += 1
            }
        }
        #expect(compared > 0)
    }

    /// The minimal replies come from formats/drawer.json by room and channel; the first is always shown.
    @Test func repliesComeFromTheCheckedFormat() throws {
        let neither = SheetFacts(json: .object(["has": .object(["tests": .bool(false), "estimates": .bool(false)])]))
        let replies = try DrawerPrompt.allowedInstances(room: .lesson, facts: neither)
        #expect(!replies.isEmpty)
        #expect(try DrawerPrompt.minimalInstance(form: "row", room: .lesson, channel: "neither") == replies.first)
        let text = try DrawerPrompt.text(facts: neither, room: .lesson, request: "a row", said: "none")
        #expect(text.contains(replies[0] + "\n"))
        #expect(!text.contains("{{SHAPE}}"))
    }
}
