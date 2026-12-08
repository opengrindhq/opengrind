import Foundation
import Testing
@testable import OpenGrindApp

/// A system design drawing on disk.
@Suite("Drawing file")
struct DrawingFileTests {
    @Test func aDrawingIsKeptWholeInItsFolderAndReplacedByTheNext() throws {
        let temp = TemporaryDirectory()
        let file = temp.url.appending(path: "system-design/hld-sketch.excalidraw")
        #expect(DrawingFile.save("first", to: file) == nil, "the folder is made")
        #expect(try String(contentsOf: file, encoding: .utf8) == "first")
        #expect(DrawingFile.save("second, longer", to: file) == nil)
        #expect(try String(contentsOf: file, encoding: .utf8) == "second, longer")
        let beside = try FileManager.default.contentsOfDirectory(atPath: file.deletingLastPathComponent().path)
        #expect(beside == ["hld-sketch.excalidraw"], "nothing half-written is left beside it")
    }

    @Test func aDrawingThatCannotBeKeptSaysSo() throws {
        let temp = TemporaryDirectory()
        // A file where the drawings' folder should be: nothing can be written under it.
        let blocked = temp.url.appending(path: "blocked", directoryHint: .notDirectory)
        try Data().write(to: blocked)
        let words = try #require(DrawingFile.save("scene", to: blocked.appending(path: "system-design/hld-sketch.excalidraw")))
        #expect(words.contains("couldn't be saved"))
    }
}
