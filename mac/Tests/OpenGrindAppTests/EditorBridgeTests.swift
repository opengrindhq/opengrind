import Foundation
import OpenGrindCore
import OpenGrindSession
import Testing
@testable import OpenGrindApp

@Suite("Editor bridge")
struct EditorBridgeTests {
    @Test func parsesEveryMessageThePagePosts() {
        // WebKit delivers numbers as NSNumber in an NSDictionary.
        #expect(EditorMessage(body: ["type": "ready"]) == .ready)
        #expect(EditorMessage(body: ["type": "change", "code": "x = 1", "version": NSNumber(value: 3)]) == .change(code: "x = 1", version: 3))
        #expect(EditorMessage(body: ["type": "activity"]) == .activity)
        #expect(EditorMessage(body: ["type": "cursor", "line": NSNumber(value: 2), "column": NSNumber(value: 7)]) == .cursor(line: 2, column: 7))
        #expect(EditorMessage(body: ["type": "run", "code": "print(1)", "version": NSNumber(value: 9)]) == .run(code: "print(1)", version: 9))
        #expect(EditorMessage(body: ["type": "error", "message": "boom", "source": "editor.js", "line": NSNumber(value: 4)])
            == .error(message: "boom", source: "editor.js", line: 4))
        #expect(EditorMessage(body: ["type": "source", "path": "README.md"]) == .sourceShown(path: "README.md"))
    }

    @Test func theDiffNamesItsFileWhenItAsksToRevertOrCloses() {
        #expect(EditorMessage(body: ["type": "revert", "path": "pkg/a.py"]) == .revertRequested(path: "pkg/a.py"))
        #expect(EditorMessage(body: ["type": "diffClosed", "path": "pkg/a.py"]) == .diffClosed(path: "pkg/a.py"))
        #expect(EditorMessage(body: ["type": "revert"]) == nil)
        let project = EditorConfiguration.Project(files: ["b.py": "2", "a.py": "1"], active: "a.py", starts: ["a.py": "0"])
        #expect(project.pageValue["starts"] as? [[String: String]] == [["path": "a.py", "code": "0"]])
        #expect(EditorConfiguration.Project(files: ["a.py": "1"], active: "a.py").pageValue["starts"] == nil, "no starts, no marks")
    }

    @Test func rejectsWhatIsntAWellFormedMessage() {
        #expect(EditorMessage(body: "ready") == nil)
        #expect(EditorMessage(body: ["kind": "ready"]) == nil)
        #expect(EditorMessage(body: ["type": "change", "code": "x"]) == nil, "a change without a version can't be ordered")
        #expect(EditorMessage(body: ["type": "run", "version": NSNumber(value: 1)]) == nil, "a run must carry its code")
        #expect(EditorMessage(body: ["type": "source"]) == nil, "a source message names its file")
        #expect(EditorMessage(body: ["type": "selection"]) == nil, "unknown types are ignored, not guessed")
    }

    @Test func aCursorCarriesItsSelectionsLinesOnlyWhenBothAreThere() {
        #expect(EditorMessage(body: ["type": "cursor", "line": NSNumber(value: 43), "column": NSNumber(value: 5), "path": "zones/zone.py",
                                     "firstLine": NSNumber(value: 40), "lastLine": NSNumber(value: 43)])
            == .cursor(line: 43, column: 5, path: "zones/zone.py", lines: EditorLines(first: 40, last: 43)))
        #expect(EditorMessage(body: ["type": "cursor", "line": NSNumber(value: 4), "column": NSNumber(value: 1), "firstLine": NSNumber(value: 2)])
            == .cursor(line: 4, column: 1))
    }

    @Test func goToDefinitionFindUsagesAndHistoryCarryTheirPlaces() {
        let from: [String: Any] = ["path": "Service.java", "line": NSNumber(value: 58), "column": NSNumber(value: 26), "name": "findDoctorOverlaps"]
        #expect(EditorMessage(body: ["type": "definition", "path": "Repo.java", "line": NSNumber(value: 24), "column": NSNumber(value: 22),
                                     "length": NSNumber(value: 18), "from": from])
            == .definition(to: CodePlace(path: "Repo.java", line: 24, column: 22), length: 18, from: CodePlace(path: "Service.java", line: 58, column: 26, name: "findDoctorOverlaps")))
        #expect(EditorMessage(body: ["type": "definition", "path": "Repo.java", "line": NSNumber(value: 24), "column": NSNumber(value: 22),
                                     "length": NSNumber(value: 18)]) == nil, "a jump says where it left from")
        let hit: [String: Any] = ["path": "a.py", "line": NSNumber(value: 3), "column": NSNumber(value: 4), "length": NSNumber(value: 1), "text": "x = f()"]
        #expect(EditorMessage(body: ["type": "usages", "name": "f", "hits": [hit, ["path": "b.py"]]])
            == .usages(name: "f", found: [ProjectSearch.Usage(path: "a.py", line: 3, column: 4, length: 1, text: "x = f()")]))
        #expect(EditorMessage(body: ["type": "usages", "name": "f"]) == nil)
        #expect(EditorMessage(body: ["type": "back"]) == .history(back: true))
        #expect(EditorMessage(body: ["type": "forward"]) == .history(back: false))
    }

    @Test func staleMessagesFromAReplacedDocumentAreDropped() {
        var gate = EditorVersionGate()
        #expect(gate.accepts(version: 0) && gate.accepts(version: 5), "the starting document is version 0")
        gate.documentReplaced(version: 12)
        #expect(!gate.accepts(version: 11), "a change in flight when setCode ran describes the old text")
        #expect(gate.accepts(version: 12))
        #expect(gate.accepts(version: 13))
        gate.documentReplaced(version: 4)
        #expect(gate.floor == 12, "versions never go down within a page load")
    }

    @Test func theStartingStateIsInjectedAsJSONTheCodeSurvivesIntact() throws {
        let tricky = "def f(s):\n    return `${s}` + \"\\\\\" + '</script>'\n"
        var settings = EditorSettings()
        settings.theme = .dark
        settings.fontSize = 99
        settings.vimMode = true
        settings.autocomplete = true
        let source = EditorConfiguration(code: tricky, language: .java, settings: settings).userScriptSource
        #expect(source.hasPrefix("window.opengrindConfig = {"))
        #expect(source.hasSuffix("};"))
        let json = String(source.dropFirst("window.opengrindConfig = ".count).dropLast())
        let object = try #require(try JSONSerialization.jsonObject(with: Data(json.utf8)) as? [String: Any])
        #expect(object["code"] as? String == tricky)
        #expect(object["language"] as? String == "java")
        #expect(object["theme"] as? String == "dark")
        #expect((object["fontSize"] as? NSNumber)?.intValue == 36, "clamped to the editor's range")
        #expect((object["vimMode"] as? NSNumber)?.boolValue == true)
        #expect((object["autocomplete"] as? NSNumber)?.boolValue == true)
        #expect((object["readOnly"] as? NSNumber)?.boolValue == false)
        #expect((object["indentSize"] as? NSNumber)?.intValue == 4, "four spaces unless Settings say two")
        #expect(object["caret"] == nil, "no caret asked for: the top")
    }

    @Test func theCaretAndTheIndentGoInTheStartingState() throws {
        var settings = EditorSettings()
        settings.indentSize = 2
        func object(_ caret: EditorCaret?) throws -> [String: Any] {
            let source = EditorConfiguration(code: "x", language: .java, settings: settings, caret: caret).userScriptSource
            let json = String(source.dropFirst("window.opengrindConfig = ".count).dropLast())
            return try #require(try JSONSerialization.jsonObject(with: Data(json.utf8)) as? [String: Any])
        }
        #expect((try object(nil)["indentSize"] as? NSNumber)?.intValue == 2)
        #expect(try object(.start)["caret"] as? String == "start")
        #expect(try object(.end)["caret"] as? String == "end")
        #expect(try object(.at(line: 3, column: 9))["caret"] as? [String: Int] == ["line": 3, "column": 9])
    }

    @Test func autocompleteStartsOffInTheStartingState() throws {
        let source = EditorConfiguration(code: "", language: .python, settings: EditorSettings()).userScriptSource
        let json = String(source.dropFirst("window.opengrindConfig = ".count).dropLast())
        let object = try #require(try JSONSerialization.jsonObject(with: Data(json.utf8)) as? [String: Any])
        #expect((object["autocomplete"] as? NSNumber)?.boolValue == false, "the page gets it off unless the setting is on")
    }

    @MainActor @Test func theEditorPageIsInTheResourceBundle() throws {
        let page = try #require(EditorController.pageURL)
        let directory = page.deletingLastPathComponent()
        #expect(FileManager.default.fileExists(atPath: directory.appending(path: "editor.js").path), "editor.js sits next to index.html")
    }
}
