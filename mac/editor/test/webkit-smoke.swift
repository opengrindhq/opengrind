// End-to-end check of the built editor in real WebKit, loaded the way the app loads it:
// a WKWebView, loadFileURL(allowingReadAccessTo:), and a script message handler named
// "opengrind". Drives every window.opengrind function and asserts the messages that come back.
//
//   test/webkit-smoke.sh [snapshot-dir]
//
// Input is simulated two ways. Text goes through document.execCommand("insertText"), which
// WebKit turns into real beforeinput/input events, the path typing takes. Shortcuts are
// synthetic KeyboardEvents: they exercise CodeMirror's keymaps but not AppKit's key-equivalent
// routing in front of the web view, which only the app can test.

import AppKit
import WebKit

let arguments = CommandLine.arguments
guard arguments.count >= 2 else {
    FileHandle.standardError.write("usage: webkit-smoke <editor-resource-dir> [snapshot-dir]\n".data(using: .utf8)!)
    exit(2)
}
let editorDir = URL(fileURLWithPath: arguments[1], isDirectory: true)
let snapshotDir = arguments.count >= 3 ? URL(fileURLWithPath: arguments[2], isDirectory: true) : nil

final class MessageLog: NSObject, WKScriptMessageHandler {
    var messages: [[String: Any]] = []

    func userContentController(_ controller: WKUserContentController, didReceive message: WKScriptMessage) {
        messages.append(message.body as? [String: Any] ?? ["type": "<non-object>", "body": message.body])
    }

    func ofType(_ type: String) -> [[String: Any]] {
        messages.filter { $0["type"] as? String == type }
    }
}

struct Failure: Error, CustomStringConvertible {
    let description: String
}

var failures: [String] = []
var passed = 0

func check(_ condition: Bool, _ what: String) {
    if condition {
        passed += 1
        print("  ok  \(what)")
    } else {
        failures.append(what)
        print("  FAIL \(what)")
    }
}

/// Runs the main run loop until `done` returns true or the timeout passes.
@discardableResult
func spin(timeout: TimeInterval = 5, until done: () -> Bool) -> Bool {
    let deadline = Date().addingTimeInterval(timeout)
    while !done() && Date() < deadline {
        RunLoop.main.run(mode: .default, before: Date().addingTimeInterval(0.01))
    }
    return done()
}

func pause(_ seconds: TimeInterval) {
    let deadline = Date().addingTimeInterval(seconds)
    spin(timeout: seconds + 1) { Date() >= deadline }
}

let log = MessageLog()
let configuration = WKWebViewConfiguration()
configuration.userContentController.add(log, name: "opengrind")
let webView = WKWebView(frame: NSRect(x: 0, y: 0, width: 760, height: 420), configuration: configuration)

// WebKit stops rendering frames (requestAnimationFrame) for a page it considers hidden, and
// CodeMirror measures line heights in animation frames: unmeasured, the line numbers drift
// out of line with the code. A page is hidden when its view is in no window, in a window
// that is not ordered in, or in an occluded window, and a window placed off every screen
// counts as occluded. So: a borderless window far off-screen (the user never sees it),
// ordered in, with WebKit's occlusion detection switched off through its private setter.
// Test-only; the app's editor lives in a visible window and needs none of this.
let window = NSWindow(contentRect: webView.frame, styleMask: [.borderless], backing: .buffered, defer: false)
window.contentView = webView
window.setFrameOrigin(NSPoint(x: -20_000, y: -20_000))
if webView.responds(to: NSSelectorFromString("_setWindowOcclusionDetectionEnabled:")) {
    webView.setValue(false, forKey: "windowOcclusionDetectionEnabled")
}
window.orderFrontRegardless()

/// Calls `body` as an async JavaScript function with `args` bound as parameters, the way the
/// app should call the editor (no string escaping). Throws the JavaScript exception, if any.
@discardableResult
func js(_ body: String, _ args: [String: Any] = [:]) throws -> Any? {
    var outcome: Result<Any, Error>?
    webView.callAsyncJavaScript(body, arguments: args, in: nil, in: .page) { outcome = $0 }
    guard spin(until: { outcome != nil }) else { throw Failure(description: "timed out: \(body)") }
    switch outcome! {
    case .success(let value): return value is NSNull ? nil : value
    case .failure(let error): throw error
    }
}

func jsString(_ body: String, _ args: [String: Any] = [:]) -> String? { (try? js(body, args)) as? String }
func jsInt(_ body: String, _ args: [String: Any] = [:]) -> Int? { ((try? js(body, args)) as? NSNumber)?.intValue }
func jsBool(_ body: String, _ args: [String: Any] = [:]) -> Bool? { ((try? js(body, args)) as? NSNumber)?.boolValue }

func throwsJS(_ body: String, _ args: [String: Any] = [:]) -> String? {
    do {
        try js(body, args)
        return nil
    } catch {
        return (error as NSError).userInfo["WKJavaScriptExceptionMessage"] as? String ?? "\(error)"
    }
}

func typeText(_ text: String) throws {
    try js("document.querySelector('.cm-content').focus(); return document.execCommand('insertText', false, text);", ["text": text])
}

func press(_ key: String, meta: Bool = false, shift: Bool = false) throws -> Bool {
    let handled = try js("""
        const event = new KeyboardEvent('keydown', {key, code, metaKey: meta, shiftKey: shift, bubbles: true, cancelable: true});
        document.querySelector('.cm-content').dispatchEvent(event);
        return event.defaultPrevented;
        """, ["key": key, "code": key.count == 1 ? "Key\(key.uppercased())" : key, "meta": meta, "shift": shift])
    return (handled as? NSNumber)?.boolValue ?? false
}

func snapshot(_ name: String) {
    guard let dir = snapshotDir else { return }
    var image: NSImage?
    var done = false
    webView.takeSnapshot(with: nil) { result, _ in image = result; done = true }
    spin { done }
    guard let image, let tiff = image.tiffRepresentation, let bitmap = NSBitmapImageRep(data: tiff),
          let png = bitmap.representation(using: .png, properties: [:]) else {
        print("  (snapshot \(name) unavailable)")
        return
    }
    try? FileManager.default.createDirectory(at: dir, withIntermediateDirectories: true)
    let url = dir.appendingPathComponent("\(name).png")
    try? png.write(to: url)
    print("  snapshot \(url.path)")
}

func lastChange() -> [String: Any]? { log.ofType("change").last }

// MARK: - Load

print("load")
let index = editorDir.appendingPathComponent("index.html")
let loadStarted = Date()
webView.loadFileURL(index, allowingReadAccessTo: editorDir)
check(spin(timeout: 10) { !log.ofType("ready").isEmpty }, "posts ready after loading from file://")
print(String(format: "  (ready after %.0f ms)", Date().timeIntervalSince(loadStarted) * 1000))
check(jsString("return Object.keys(window.opengrind).sort().join(',')")
    == "addFile,clearHighlights,closeDiff,findUsages,focus,getActiveFile,getCode,getDiff,getFiles,getPreviews,getVersion,goToDefinition,highlightLines,openFind,openProject,pointAt,removeFile,renameFile,replaceCode,revealLine,revealRange,selectLines,selectMatch,setAccent,setAutocomplete,setCode,setDiffMode,setFileText,setFontSize,setIndentSize,setLanguage,setPreview,setReadOnly,setSymbols,setTheme,setVimMode,showDiff,showFile",
    "window.opengrind exposes the documented API")
check(jsBool("return Object.isFrozen(window.opengrind)") == true, "window.opengrind is frozen")
check(jsBool("return await new Promise(r => { requestAnimationFrame(() => r(true)); setTimeout(() => r(false), 1000); })") == true,
      "the page renders frames (CodeMirror measures line heights in requestAnimationFrame)")

// MARK: - setCode / getCode / versions

print("setCode")
let starter = "class Solution:\n    def two_sum(self, nums, target):\n        pass\n"
let messagesBeforeSetCode = log.messages.count
check(jsInt("return window.opengrind.setCode(code)", ["code": starter]) == 1, "setCode returns the new version")
check(jsString("return window.opengrind.getCode()") == starter, "getCode returns what setCode set")
check(jsString("return window.opengrind.setCode('x\\ny'), window.opengrind.getCode()") == "x\ny", "newlines survive")
check(jsInt("return window.opengrind.setCode(code)", ["code": starter]) == 3, "every setCode bumps the version")
pause(0.6)
check(!log.messages.dropFirst(messagesBeforeSetCode).contains { ["change", "activity"].contains($0["type"] as? String) },
      "setCode sends no change or activity")
check(throwsJS("window.opengrind.setCode(42)")?.contains("code must be a string") == true, "setCode rejects a non-string")

// MARK: - Typing

func code() -> String { jsString("return window.opengrind.getCode()") ?? "<none>" }
func line(_ n: Int) -> String { code().components(separatedBy: "\n")[n - 1] }

print("typing")
try js("window.opengrind.focus()")
// Cursor to the end of "        pass" (line 3) with the editor's own key bindings.
check(try press("ArrowDown", meta: true), "Cmd+Down is handled")
_ = try press("ArrowUp")
_ = try press("End")
check(spin { log.ofType("cursor").last.map { ($0["line"] as? NSNumber)?.intValue == 3 && ($0["column"] as? NSNumber)?.intValue == 13 } ?? false },
      "cursor messages report 1-based line and column (3:13)")
let beforeTyping = log.messages.count
try typeText(" # todo")
check(spin { !log.ofType("activity").isEmpty }, "typing sends activity")
check(spin { lastChange() != nil }, "typing sends a debounced change")
check(line(3) == "        pass # todo", "typed text lands at the cursor")
check((lastChange()?["code"] as? String) == code(), "the change carries the current code")
check((lastChange()?["version"] as? NSNumber)?.intValue == jsInt("return window.opengrind.getVersion()"), "the change carries the current version")
check(log.messages.dropFirst(beforeTyping).first { ["activity", "change"].contains($0["type"] as? String) }?["type"] as? String == "activity",
      "activity arrives before the change")
let activityCount = log.ofType("activity").count

print("keys")
let changeCount = log.ofType("change").count
check(try press("Enter"), "Enter is handled")
check(spin { log.ofType("change").count > changeCount }, "Enter edits the document")
check(line(4) == "        ", "Enter keeps the block's indentation (\(line(4).debugDescription))")
for ch in ["r", "e", "t", "u", "r", "n", " ", "["] { try typeText(ch) }
check(line(4) == "        return []", "[ closes itself (\(line(4).debugDescription))")
try typeText("1")
try typeText("]")
check(line(4) == "        return [1]", "typing ] steps over the auto-inserted one (\(line(4).debugDescription))")
check(log.ofType("activity").count == activityCount, "no second activity within 5 s of typing")
check(try press("Tab"), "Tab is handled (indents instead of leaving the editor)")
check(line(4) == "            return [1]", "Tab indents the line by four spaces")
check(try press("Tab", shift: true), "Shift+Tab is handled")
check(line(4) == "        return [1]", "Shift+Tab outdents it")
let beforeUndo = code()
check(try press("z", meta: true), "Cmd+Z is handled")
check(code() != beforeUndo, "Cmd+Z undoes")
check(try press("z", meta: true, shift: true), "Cmd+Shift+Z is handled")
check(code() == beforeUndo, "Cmd+Shift+Z redoes")
check(try press("f", meta: true), "Cmd+F is handled")
check(jsBool("return !!document.querySelector('.cm-search')") == true, "Cmd+F opens the search panel")
check(try press("Escape"), "Escape closes the search panel")
check(jsBool("return !!document.querySelector('.cm-search')") == false, "the search panel is closed")

print("run")
try js("window.opengrind.focus()")
try typeText("2")
check(try press("Enter", meta: true), "Cmd+Enter is handled")
let run = log.ofType("run").last
check(run != nil, "Cmd+Enter sends run")
check((run?["code"] as? String) == jsString("return window.opengrind.getCode()"), "run carries the code on screen")
let runIndex = log.messages.lastIndex { $0["type"] as? String == "run" } ?? 0
let flushedIndex = log.messages.lastIndex { $0["type"] as? String == "change" } ?? Int.max
check(flushedIndex < runIndex && (log.messages[flushedIndex]["code"] as? String) == (run?["code"] as? String),
      "the pending change is flushed before run")

// MARK: - Settings

print("language")
for language in ["python", "cpp", "java", "javascript"] {
    try js("window.opengrind.setLanguage(l)", ["l": language])
    check(jsString("return document.querySelector('.cm-content').dataset.language") == language, "setLanguage(\(language))")
}
check(throwsJS("window.opengrind.setLanguage('rust')")?.contains("unknown language \"rust\"") == true, "setLanguage rejects an unknown language")
try js("window.opengrind.setLanguage('python')")
try js("window.opengrind.setCode(code)", ["code": "def f(x):\n    return x  # done\n"])
pause(0.1)
let keywordColor = jsString("""
    const span = [...document.querySelectorAll('.cm-line span')].find(s => s.textContent === 'def');
    return span ? getComputedStyle(span).color : 'none';
    """)
let commentColor = jsString("""
    const span = [...document.querySelectorAll('.cm-line span')].find(s => s.textContent.startsWith('#'));
    return span ? getComputedStyle(span).color : 'none';
    """)
check(keywordColor != nil && keywordColor != "none" && keywordColor != commentColor, "keywords and comments are coloured differently (\(keywordColor ?? "-"), \(commentColor ?? "-"))")

print("theme")
try js("window.opengrind.setTheme('dark')")
check(jsString("return getComputedStyle(document.querySelector('.cm-editor')).backgroundColor") == "rgb(19, 20, 25)", "dark background")
check(jsString("return getComputedStyle(document.body).backgroundColor") == "rgb(19, 20, 25)", "the page behind the editor is dark too")
check(jsString("return document.documentElement.dataset.theme") == "dark", "data-theme follows")
try js("window.opengrind.setLanguage('cpp')")
try js("window.opengrind.setCode(code)", ["code": """
    #include <vector>
    using namespace std;

    class Solution {
    public:
        // Returns indices of the two numbers adding up to target.
        vector<int> twoSum(vector<int>& nums, int target) {
            unordered_map<int, int> seen;
            for (int i = 0; i < (int)nums.size(); i++) {
                if (seen.count(target - nums[i])) return {seen[target - nums[i]], i};
                seen[nums[i]] = i;
            }
            return {};
        }
    };
    """])
try js("window.opengrind.highlightLines([10], 'error'); window.opengrind.highlightLines([7], 'info')")
pause(0.2)
snapshot("editor-dark")
try js("window.opengrind.setTheme('light')")
check(jsString("return getComputedStyle(document.querySelector('.cm-editor')).backgroundColor") == "rgb(255, 255, 255)", "light background")
pause(0.2)
snapshot("editor-light")
check(throwsJS("window.opengrind.setTheme('sepia')")?.contains("unknown theme") == true, "setTheme rejects an unknown theme")
try js("window.opengrind.setTheme('system')")
check(["light", "dark"].contains(jsString("return document.documentElement.dataset.theme") ?? ""), "system resolves to light or dark")

print("accent")
let currentLine = "return getComputedStyle(document.querySelector('.cm-activeLine')).backgroundColor"
let startingLine = jsString(currentLine)
try js("window.opengrind.setTheme('light')")
let accent: [String: Any] = ["light": ["stroke": "#0A7A40", "text": "#08733A", "tint": "rgba(10, 122, 64, 0.09)"],
                              "dark": ["stroke": "#3CC47A", "text": "#5ED69A", "tint": "rgba(30, 170, 100, 0.15)"]]
try js("window.opengrind.setAccent(value)", ["value": accent])
check(jsString(currentLine) == "rgba(10, 122, 64, 0.06)", "setAccent changes the current line in light (\(jsString(currentLine) ?? "-"))")
try js("window.opengrind.setTheme('dark')")
check(jsString(currentLine) == "rgba(30, 170, 100, 0.08)", "and in dark, with no word about the appearance (\(jsString(currentLine) ?? "-"))")
check(throwsJS("window.opengrind.setAccent({light: {}, dark: {}})")?.contains("accent") == true, "setAccent rejects an accent with no colours")
check(jsString(currentLine) == "rgba(30, 170, 100, 0.08)", "a rejected accent leaves the last one")
try js("window.opengrind.setTheme('light')")
check(startingLine != jsString(currentLine), "the starting line was the default accent's, not this one")

print("font size")
check(jsInt("return window.opengrind.setFontSize(18)") == 18, "setFontSize returns the applied size")
check(jsString("return getComputedStyle(document.querySelector('.cm-scroller')).fontSize") == "18px", "the code font is 18px")
check(jsString("return getComputedStyle(document.querySelector('.cm-gutters')).fontSize") == "18px", "line numbers scale with it")
check(jsInt("return window.opengrind.setFontSize(100)") == 36, "setFontSize clamps")
check(throwsJS("window.opengrind.setFontSize('big')") != nil, "setFontSize rejects a non-number")
try js("window.opengrind.setFontSize(14)")

print("highlights")
try js("window.opengrind.clearHighlights()")
try js("window.opengrind.highlightLines([1, 2, 99], 'error')")
check(jsInt("return document.querySelectorAll('.cm-line.cm-opengrind-error').length") == 2, "two error lines rendered")
check(jsInt("return document.querySelectorAll('.cm-lineNumbers .cm-gutterElement.cm-opengrind-error').length") == 2, "their line numbers are marked")
try js("window.opengrind.highlightLines([3], 'info')")
try js("window.opengrind.clearHighlights('error')")
check(jsInt("return document.querySelectorAll('.cm-opengrind-error').length") == 0, "clearHighlights(kind) clears that kind")
check(jsInt("return document.querySelectorAll('.cm-line.cm-opengrind-info').length") == 1, "and keeps the other")
try js("window.opengrind.clearHighlights()")
check(jsInt("return document.querySelectorAll('.cm-opengrind-info').length") == 0, "clearHighlights() clears all")
check(throwsJS("window.opengrind.highlightLines([1], 'warning')") != nil, "highlightLines rejects an unknown kind")
check(throwsJS("window.opengrind.highlightLines(1, 'error')") != nil, "highlightLines rejects a non-array")
// The single document has no files: a null path is it.
try js("window.opengrind.revealLine(null, 2)")
check(jsInt("return document.querySelectorAll('.cm-line.cm-opengrind-error').length") == 1, "revealLine(null) marks a line of the single document")
try js("window.opengrind.clearHighlights()")

print("project")
let longFile = (1...200).map { "line_\($0) = \($0)" }.joined(separator: "\n")
let projectFiles: [[String: String]] = [["path": "solution.py", "code": longFile], ["path": "models/spot.py", "code": "class Spot:\n    pass\n"]]
let projectVersion = jsInt("return window.opengrind.openProject(files, 'solution.py')", ["files": projectFiles])
check((projectVersion ?? 0) > 0, "openProject returns the new version")
check(jsString("return window.opengrind.getActiveFile()") == "solution.py", "the named file is shown")
func messagesSince(_ count: Int, _ type: String) -> [[String: Any]] { log.messages.dropFirst(count).filter { $0["type"] as? String == type } }
func undoEdit() throws { _ = try press("z", meta: true) }

// Cursor and scroll stay with their file.
try js("window.opengrind.revealLine('solution.py', 150)")
pause(0.3)
let scrollBefore = jsInt("return document.querySelector('.cm-scroller').scrollTop") ?? 0
check(scrollBefore > 1000, "revealLine scrolls to the line (\(scrollBefore))")
check(jsInt("return document.querySelectorAll('.cm-line.cm-opengrind-error').length") == 1, "and marks it as an error")
var mark = log.messages.count
try typeText("# first ")
try js("window.opengrind.showFile('models/spot.py')")
check(spin { !messagesSince(mark, "change").isEmpty }, "leaving a file flushes its pending change")
check(messagesSince(mark, "change").first?["path"] as? String == "solution.py", "the change names the file it came from")
check(code() == "class Spot:\n    pass\n", "showFile shows the other file")
check(jsString("return Object.keys(window.opengrind.getFiles()).sort().join(',')") == "models/spot.py,solution.py", "getFiles has every file")
check(jsString("return window.opengrind.getFiles()['solution.py']")?.contains("# first ") == true, "and the text of the one off screen")

// Undo stays with its file, and the file's language is its own.
mark = log.messages.count
try typeText("x")
pause(0.4)
check(messagesSince(mark, "change").last?["path"] as? String == "models/spot.py", "a change carries the file on screen")
check(jsBool("return !!document.querySelector('.cm-content .tok-keyword, .cm-content span')") == true, "the file is highlighted")
try undoEdit()
check(code() == "class Spot:\n    pass\n", "undo reverts this file's edit")
try undoEdit()
check(code() == "class Spot:\n    pass\n", "and doesn't reach another file's edits")
try js("window.opengrind.showFile('solution.py')")
pause(0.3)
let scrollAfter = jsInt("return document.querySelector('.cm-scroller').scrollTop") ?? 0
check(abs(scrollAfter - scrollBefore) < 40, "coming back restores the scroll (\(scrollBefore) then \(scrollAfter))")
check(code().contains("# first "), "the edit is still there")
try js("document.querySelector('.cm-content').focus()")
try undoEdit()
check(!code().contains("# first "), "and its own undo still works after coming back")
mark = log.messages.count
try js("document.querySelector('.cm-content').focus()")
check(try press("Enter", meta: true), "the run key works in a project")
check(messagesSince(mark, "run").first?["path"] as? String == "solution.py", "run names the file")

// An error in a short file off screen, opened from the results.
try js("window.opengrind.addFile('short.py', 'x = 1\\n')")
try js("window.opengrind.setFileText('short.py', 'def broken(:\\n')")
try js("window.opengrind.revealLine('short.py', 1)")
pause(0.4)
check(jsString("return document.querySelector('.cm-content').textContent")?.contains("def broken(:") == true, "revealLine draws a short file (\(jsString("return document.querySelector('.cm-content').textContent") ?? "nil"))")
check(jsInt("return document.querySelectorAll('.cm-lineNumbers .cm-gutterElement').length") ?? 0 >= 2, "with its line numbers")
check(jsInt("return document.querySelector('.cm-scroller').scrollTop") == 0, "and doesn't scroll past it (\(jsInt("return document.querySelector('.cm-scroller').scrollTop") ?? -1))")
snapshot("project-short-file-revealed")
try js("window.opengrind.showFile('solution.py'); window.opengrind.removeFile('short.py')")

// The teacher points at lines: their file comes forward, in view and tinted, and the cursor stays where it was.
try js("window.opengrind.showFile('models/spot.py')")
try js("window.opengrind.pointAt('solution.py', 150, 152)")
pause(0.3)
check(jsString("return window.opengrind.getActiveFile()") == "solution.py", "pointAt brings its file forward")
check(jsInt("return document.querySelectorAll('.cm-line.cm-opengrind-info').length") == 3, "and tints its lines")
check(jsInt("return document.querySelector('.cm-scroller').scrollTop") ?? 0 > 1000, "in view")
try js("window.opengrind.pointAt('models/spot.py', 1, 1)")
try js("window.opengrind.showFile('solution.py')")
check(jsInt("return document.querySelectorAll('.cm-line.cm-opengrind-info').length") == 0, "the next lines take the mark from the last")
try js("window.opengrind.pointAt('models/spot.py', null, null)")
check(jsInt("return document.querySelectorAll('.cm-line.cm-opengrind-info').length") == 0, "no lines takes it away")
try js("window.opengrind.showFile('solution.py')")

// A Markdown file read as formatted text, and back to its source when a line in it is asked for.
try js("window.opengrind.addFile('README.md', '# Clinic\\n\\nSome **prose**.\\n')")
try js("window.opengrind.setPreview('README.md', '<h2>Clinic</h2><p>Some <strong>prose</strong>.</p><p><a href=\"https://example.invalid\">link</a></p>')")
check(jsBool("return document.querySelector('.og-preview').classList.contains('og-shown')") == false, "read mode waits until its file is on screen")
try js("window.opengrind.showFile('README.md')")
check(jsBool("return document.querySelector('.og-preview').classList.contains('og-shown') && getComputedStyle(document.querySelector('.cm-editor')).display === 'none'") == true,
      "a file in read mode shows its text formatted, with the editor hidden")
check(jsString("return document.querySelector('.og-preview h2').textContent") == "Clinic", "the app's HTML is what shows")
try js("document.querySelector('.og-preview a').click()")
check(jsString("return location.href")?.hasSuffix("index.html") == true, "a link is text: the page stays")
snapshot("project-markdown-read")
try js("window.opengrind.showFile('solution.py')")
check(jsBool("return getComputedStyle(document.querySelector('.cm-editor')).display !== 'none'") == true, "another file shows its source")
try js("window.opengrind.revealRange('README.md', 3, 3)")
check(jsBool("return !document.querySelector('.og-preview').classList.contains('og-shown') && getComputedStyle(document.querySelector('.cm-editor')).display !== 'none'") == true,
      "a citation into it shows the source")
check(jsString("return window.opengrind.getPreviews().join(',')") == "", "and the file stays in source")

// Each side keeps its scroll through switches, the source's too while the editor was hidden.
let longRead = (1...200).map { "<p>Paragraph \($0)</p>" }.joined() + "<p><a href=\"https://example.invalid\">link</a></p>"
try js("window.opengrind.showFile('solution.py')")
pause(0.2)
try js("document.querySelector('.cm-scroller').scrollTop = 1500")
pause(0.3)
let sourceScroll = jsInt("return document.querySelector('.cm-scroller').scrollTop") ?? 0
try js("window.opengrind.setPreview('README.md', html); window.opengrind.showFile('README.md')", ["html": longRead])
try js("document.querySelector('.og-preview').scrollTop = 600")
try js("window.opengrind.showFile('solution.py')")
pause(0.3)
let sourceBack = jsInt("return document.querySelector('.cm-scroller').scrollTop") ?? 0
check(sourceScroll > 1000 && abs(sourceBack - sourceScroll) < 40, "the source's scroll survives a file read as text (\(sourceScroll) then \(sourceBack))")
try js("window.opengrind.showFile('README.md')")
check(jsInt("return document.querySelector('.og-preview').scrollTop") == 600, "and the reading text's own scroll comes back")
check(jsBool("""
    const event = new MouseEvent('auxclick', {button: 1, bubbles: true, cancelable: true});
    document.querySelector('.og-preview a').dispatchEvent(event);
    return event.defaultPrevented;
    """) == true, "a middle-click on a link follows nothing")

// ⌘↩ and ⌘F reach the room from the reading text.
func pressInPreview(_ key: String) -> Bool {
    (try? js("""
        const event = new KeyboardEvent('keydown', {key, metaKey: true, bubbles: true, cancelable: true});
        document.querySelector('.og-preview').dispatchEvent(event);
        return event.defaultPrevented;
        """, ["key": key]) as? NSNumber)?.boolValue ?? false
}
mark = log.messages.count
check(pressInPreview("Enter"), "⌘↩ in the reading text is taken")
check(messagesSince(mark, "run").first?["path"] as? String == "README.md", "and runs, naming the file")
mark = log.messages.count
check(pressInPreview("f"), "⌘F in the reading text is taken")
check(messagesSince(mark, "source").first?["path"] as? String == "README.md", "it tells the app the file shows its source")
check(jsBool("return getComputedStyle(document.querySelector('.cm-editor')).display !== 'none' && !!document.querySelector('.cm-search')") == true,
      "and opens Find in the source")
try js("window.opengrind.showFile('solution.py'); window.opengrind.removeFile('README.md')")

// Files come and go.
try js("window.opengrind.addFile('b.py', 'b = 1\\n')")
check(jsString("return window.opengrind.getFiles()['b.py']") == "b = 1\n", "addFile adds a file")
check(throwsJS("window.opengrind.addFile('b.py', '')")?.contains("already exists") == true, "a duplicate is refused")
try js("window.opengrind.renameFile('b.py', 'c.py')")
check(jsBool("return window.opengrind.getFiles()['b.py'] === undefined && window.opengrind.getFiles()['c.py'] === 'b = 1\\n'") == true, "renameFile moves the document")
try js("window.opengrind.showFile('c.py')")
check(throwsJS("window.opengrind.removeFile('c.py')") != nil, "the file on screen can't be removed")
try js("window.opengrind.showFile('solution.py'); window.opengrind.removeFile('c.py')")
check(jsBool("return window.opengrind.getFiles()['c.py'] === undefined") == true, "removeFile drops it")
try js("window.opengrind.setFileText('models/spot.py', 'class Spot:\\n    size = 1\\n')")
check(jsString("return window.opengrind.getFiles()['models/spot.py']")?.contains("size = 1") == true, "setFileText changes a file off screen")
mark = log.messages.count
try js("window.opengrind.setFontSize(19)")
try js("window.opengrind.showFile('models/spot.py')")
pause(0.2)
check(jsString("return getComputedStyle(document.querySelector('.cm-scroller')).fontSize") == "19px", "a setting made while a file was off screen reaches it")
try js("window.opengrind.setFontSize(14)")
check(jsInt("return window.opengrind.setCode('back')") ?? 0 > (projectVersion ?? 0), "setCode leaves the project")
check(jsString("return window.opengrind.getActiveFile()") == nil, "and a single document has no file name")
check(throwsJS("window.opengrind.getFiles()")?.contains("no project") == true, "the project calls then refuse")
mark = log.messages.count
try typeText("y")
pause(0.4)
check(messagesSince(mark, "change").last?["path"] == nil, "a single document's messages carry no path")

print("changes")
let startFiles: [[String: String]] = [["path": "app.py", "code": "a = 1\nb = 2\nc = 3\n"], ["path": "gone.py", "code": "x = 1\n"]]
let nowFiles: [[String: String]] = [["path": "app.py", "code": "a = 1\nB = 20\nc = 3\nd = 4\n"], ["path": "new.py", "code": "n = 1\n"]]
try js("window.opengrind.openProject(files, 'app.py', starts)", ["files": nowFiles, "starts": startFiles])
pause(0.3)
check(jsInt("return document.querySelectorAll('.og-change-gutter .og-change-modified').length") == 1, "a changed line is marked in the gutter")
check(jsInt("return document.querySelectorAll('.og-change-gutter .og-change-added').length") == 1, "and an added one")
snapshot("project-change-marks")
try js("window.opengrind.showFile('new.py')")
pause(0.2)
check(jsInt("return document.querySelectorAll('.og-change-gutter .og-change-added').length") == 2, "a new file's lines are all added")
mark = log.messages.count
try js("window.opengrind.showDiff('app.py', starts[0].code)", ["starts": startFiles])
pause(0.3)
check(jsBool("return document.querySelector('.og-diff').classList.contains('og-shown')") == true, "showDiff shows the diff over the editor")
check(jsString("return window.opengrind.getDiff().path") == "app.py", "of the file asked for")
check(jsInt("return document.querySelectorAll('.og-diff .cm-deletedChunk').length") ?? 0 >= 1, "unified: the old lines show above the new")
snapshot("project-diff-unified")
try js("document.querySelectorAll('.og-diff-switch button')[1].click()")
pause(0.3)
check(jsInt("return document.querySelectorAll('.og-diff .cm-mergeView .cm-editor').length") == 2, "side by side: the start and the file now")
snapshot("project-diff-split")
try js("document.querySelector('.og-diff-revert').click()")
check(messagesSince(mark, "revert").first?["path"] as? String == "app.py", "Revert asks the app, naming the file")
try js("window.opengrind.showDiff('gone.py', 'x = 1\\n', null)")
check(jsString("return document.querySelector('.og-diff-kind').textContent") == "Deleted", "a deleted file's diff says so")
mark = log.messages.count
try js("window.opengrind.showFile('app.py')")
check(jsBool("return document.querySelector('.og-diff').classList.contains('og-shown')") == false, "showing another file closes the diff")
check(messagesSince(mark, "diffClosed").first?["path"] as? String == "gone.py", "and tells the app")
try js("window.opengrind.setDiffMode('unified')")
check(jsInt("return window.opengrind.setCode('back')") ?? 0 > 0, "setCode leaves the project and its marks")

print("read-only")
try js("window.opengrind.setReadOnly(true)")
let lockedCode = jsString("return window.opengrind.getCode()")
try? typeText("zzz")
pause(0.1)
check(jsString("return window.opengrind.getCode()") == lockedCode, "read-only rejects typing")
check(jsString("return document.querySelector('.cm-content').getAttribute('aria-readonly')") == "true", "aria-readonly is set")
try js("window.opengrind.setReadOnly(false)")
check(throwsJS("window.opengrind.setReadOnly('yes')") != nil, "setReadOnly rejects a non-boolean")

print("vim")
try js("window.opengrind.setLanguage('python')")
try js("window.opengrind.setCode('abc')")
try js("window.opengrind.setVimMode(true)")
try js("window.opengrind.focus()")
check(jsBool("return !!document.querySelector('.cm-vim-panel')") == true, "Vim mode shows its status line")
_ = try press("x")
check(spin { jsString("return window.opengrind.getCode()") == "bc" }, "x in normal mode deletes a character")
let runsBefore = log.ofType("run").count
check(try press("Enter", meta: true), "Cmd+Enter is handled in Vim mode")
check(log.ofType("run").count == runsBefore + 1, "Cmd+Enter still runs in Vim mode")
try js("window.opengrind.setTheme('dark'); window.opengrind.setCode(code)", ["code": "def two_sum(nums, target):\n    seen = {}\n    for i, n in enumerate(nums):\n        if target - n in seen:\n            return [seen[target - n], i]\n        seen[n] = i\n"])
try js("window.opengrind.focus()")
check(try press("f", meta: true), "Cmd+F is handled in Vim mode")
check(jsBool("return !!document.querySelector('.cm-search')") == true, "Cmd+F opens the search panel in Vim mode")
try js("const field = document.querySelector('.cm-search input[name=search]'); field.value = 'seen'; field.dispatchEvent(new Event('change'))")
pause(0.3)
check(jsInt("return document.querySelectorAll('.cm-searchMatch').length") == 4, "search highlights every match")
snapshot("editor-panels-dark")
try js("window.opengrind.setTheme('light')")
pause(0.2)
snapshot("editor-panels-light")
_ = try press("Escape")
try js("window.opengrind.setVimMode(false)")
check(jsBool("return !!document.querySelector('.cm-vim-panel')") == false, "Vim mode can be turned off")
_ = try? typeText("x")
check(jsString("return window.opengrind.getCode()")?.contains("x") == true, "without Vim, x types an x")

print("autocomplete")
func listOpen() -> Bool { jsBool("return !!document.querySelector('.cm-tooltip-autocomplete')") == true }
func typeLetters(_ text: String) throws { for letter in text { try typeText(String(letter)) } }
try js("window.opengrind.setLanguage('python')")
try js("window.opengrind.setCode('retry_count = 0\\n')")
try js("window.opengrind.focus()")
_ = try press("ArrowDown", meta: true)
try typeLetters("retr")
pause(0.4)
check(!listOpen(), "Autocomplete is off by default: typing opens no list")
try js("window.opengrind.setAutocomplete(true)")
try typeLetters("y")
check(spin { listOpen() }, "with Autocomplete on, typing opens a list")
check(jsString("return document.querySelector('.cm-tooltip-autocomplete')?.textContent")?.contains("retry_count") == true, "of the document's words")
snapshot("editor-autocomplete")
check(jsBool("return !!document.querySelector('.cm-tooltip-autocomplete li svg, .cm-tooltip-autocomplete .cm-completionIcon')") == false, "with no icons")
pause(0.3) // CodeMirror ignores Tab and Enter for 75 ms after the list opens
let runsBeforeList = log.ofType("run").count
check(try press("Enter", meta: true), "Cmd+Enter is handled with the list open")
check(log.ofType("run").count == runsBeforeList + 1, "and still runs")
check(try press("Tab"), "Tab is handled with the list open")
check(spin { jsString("return window.opengrind.getCode()") == "retry_count = 0\nretry_count" }, "Tab accepts the suggestion")
check(!listOpen(), "and closes the list")
try typeLetters("\n")
try typeLetters("whi")
check(spin { listOpen() }, "a language keyword opens it too")
check(jsString("return document.querySelector('.cm-tooltip-autocomplete')?.textContent")?.contains("while") == true, "and lists the keyword")
_ = try press("Escape")
check(spin { !listOpen() }, "Esc closes the list")
check(jsString("return window.opengrind.getCode()")?.hasSuffix("whi") == true, "and leaves the text alone")
try js("window.opengrind.setCode('')")
try js("window.opengrind.focus()")
try typeLetters("retu")
check(spin { listOpen() }, "a half-typed keyword opens the list")
pause(0.3)
check(try press("Enter"), "Enter is handled")
check(spin { jsString("return window.opengrind.getCode()") == "return" }, "and accepts the suggestion")
try js("window.opengrind.setCode('')")
try js("window.opengrind.focus()")
try typeLetters("return")
check(spin { listOpen() }, "a keyword typed in full still has the list open")
pause(0.3)
_ = try press("Enter")
check(spin { jsString("return window.opengrind.getCode()") == "return\n" }, "Enter after it makes a newline, not the word again")
check(spin { !listOpen() }, "and the list is gone")
try js("window.opengrind.setCode('x')")
try js("window.opengrind.focus()")
_ = try press("ArrowDown", meta: true)
check(try press("Tab") == true, "with no list, Tab still indents")
check(jsString("return window.opengrind.getCode()") == "    x", "(the line is indented)")
try js("window.opengrind.setCode('retry_count = 0\\n')")
try js("window.opengrind.focus()")
_ = try press("ArrowDown", meta: true)
try typeLetters("retr")
check(spin { listOpen() }, "list open before turning it off")
try js("window.opengrind.setAutocomplete(false)")
check(spin { !listOpen() }, "turning Autocomplete off closes the list")
try typeLetters("y")
pause(0.4)
check(!listOpen(), "and typing opens none")
check(throwsJS("window.opengrind.setAutocomplete('yes')") != nil, "setAutocomplete rejects a non-boolean")

print("browser fallback")
check(jsBool("""
    const seen = [];
    const listener = (e) => seen.push(e.detail.type);
    addEventListener('opengrind:message', listener);
    document.querySelector('.cm-content').dispatchEvent(new KeyboardEvent('keydown', {key: 'Enter', metaKey: true, bubbles: true, cancelable: true}));
    removeEventListener('opengrind:message', listener);
    return seen.includes('run');
    """) == true, "messages are also dispatched as opengrind:message events")

print("system appearance")
func pageTheme() -> String? { jsString("return document.documentElement.dataset.theme") }
try js("window.opengrind.setTheme('system')")
webView.appearance = NSAppearance(named: .darkAqua)
check(spin { pageTheme() == "dark" }, "the system theme follows the web view's appearance to dark")
check(jsString("return getComputedStyle(document.querySelector('.cm-editor')).backgroundColor") == "rgb(19, 20, 25)", "and the editor is dark")
webView.appearance = NSAppearance(named: .aqua)
check(spin { pageTheme() == "light" }, "and back to light")
try js("window.opengrind.setTheme('light')")
webView.appearance = NSAppearance(named: .darkAqua)
pause(0.3)
check(pageTheme() == "light", "an explicit theme ignores the appearance")
webView.appearance = nil

check(log.ofType("error").isEmpty, "no page errors reported (\(log.ofType("error")))")

// MARK: - Starting state

print("opengrindConfig")
let controller = webView.configuration.userContentController
func reload(withConfig config: String) -> Bool {
    controller.removeAllUserScripts()
    controller.addUserScript(WKUserScript(source: "window.opengrindConfig = \(config);", injectionTime: .atDocumentStart, forMainFrameOnly: true))
    let readyCount = log.ofType("ready").count
    webView.reload()
    return spin(timeout: 10) { log.ofType("ready").count > readyCount }
}
check(reload(withConfig: "{code: 'class A {}', language: 'java', theme: 'dark', fontSize: 16, vimMode: true, readOnly: true}"),
      "reloading posts ready again")
check(jsString("return window.opengrind.getCode()") == "class A {}", "starts with the configured code")
check(jsInt("return window.opengrind.getVersion()") == 0, "at version 0")
check(jsString("return document.querySelector('.cm-content').dataset.language") == "java", "in the configured language")
check(pageTheme() == "dark", "with the configured theme")
check(jsString("return getComputedStyle(document.querySelector('.cm-scroller')).fontSize") == "16px", "at the configured font size")
check(jsBool("return !!document.querySelector('.cm-vim-panel')") == true, "with Vim mode on")
check(jsString("return document.querySelector('.cm-content').getAttribute('aria-readonly')") == "true", "read-only")

let errorsBefore = log.ofType("error").count
check(reload(withConfig: "{code: 42, theme: 'sepia', fontSize: 'big', language: 'python'}"), "a bad config still loads")
let configErrors = log.ofType("error").dropFirst(errorsBefore).compactMap { $0["message"] as? String }
check(configErrors.count == 3 && configErrors.allSatisfy { $0.hasPrefix("opengrindConfig.") },
      "each bad value is reported as an error message (\(configErrors))")
check(jsInt("return window.opengrind.setCode('ok')") == 1, "and the editor works")
check(jsString("return document.querySelector('.cm-content').dataset.language") == "python", "good values still apply")
check(reload(withConfig: "{code: 'retry_count = 1\\nret', language: 'python', autocomplete: true}"), "a config with Autocomplete on loads")
try js("window.opengrind.focus()")
_ = try press("ArrowDown", meta: true)
try typeText("r")
check(spin { listOpen() }, "and has the list from the first keystroke")
controller.removeAllUserScripts()

// MARK: - Scroll bars

// scrollbars.js injected as the app injects it (ScrollBars.addWebThumbs): options first, both
// in the app's content world at document start.
print("scroll bars")
let scrollbarsScript = try String(contentsOf: editorDir.appendingPathComponent("scrollbars.js"), encoding: .utf8)
func reload(withScrollbars always: Bool) -> Bool {
    controller.removeAllUserScripts()
    controller.addUserScript(WKUserScript(source: "window.opengrindConfig = {theme: 'light'};", injectionTime: .atDocumentStart, forMainFrameOnly: true))
    controller.addUserScript(WKUserScript(source: "window.opengrindScrollbars = {always: \(always)};",
                                          injectionTime: .atDocumentStart, forMainFrameOnly: true, in: .defaultClient))
    controller.addUserScript(WKUserScript(source: scrollbarsScript, injectionTime: .atDocumentStart, forMainFrameOnly: true, in: .defaultClient))
    let readyCount = log.ofType("ready").count
    webView.reload()
    return spin(timeout: 10) { log.ofType("ready").count > readyCount }
}
/// Pixels darker than the white editor in the scroller's bar, the rightmost 10 px.
func thumbPixels() -> Int {
    var image: NSImage?
    var done = false
    webView.takeSnapshot(with: nil) { result, _ in image = result; done = true }
    spin { done }
    guard let tiff = image?.tiffRepresentation, let bitmap = NSBitmapImageRep(data: tiff) else { return -1 }
    let scale = bitmap.pixelsWide / Int(webView.bounds.width)
    var count = 0
    for x in (bitmap.pixelsWide - 10 * scale)..<bitmap.pixelsWide {
        for y in 0..<bitmap.pixelsHigh where (bitmap.colorAt(x: x, y: y)?.usingColorSpace(.sRGB)?.brightnessComponent ?? 1) < 0.97 {
            count += 1
        }
    }
    return count
}
func scrollerClasses() -> String { jsString("return document.querySelector('.cm-scroller').className") ?? "" }
let longCode = (1...80).map { "x\($0) = \($0)" }.joined(separator: "\n")
check(reload(withScrollbars: false), "loads with the scroll bar script")
try js("window.opengrind.setCode(code)", ["code": longCode])
pause(0.3)
check(jsInt("const s = document.querySelector('.cm-scroller'); return s.offsetWidth - s.clientWidth") == 10,
      "the editor's scroll bar is 10 px wide")
check(thumbPixels() == 0, "no thumb at rest")
try js("document.querySelector('.cm-scroller').scrollTop = 400")
check(spin { scrollerClasses().contains("opengrind-scrolling") }, "scrolling marks the scroller")
pause(0.2)
let shownPixels = thumbPixels()
check(shownPixels > 100, "and draws its thumb (\(shownPixels) px)")
pause(1.4)
check(!scrollerClasses().contains("opengrind-scrolling"), "a second after scrolling stops the mark goes")
check(thumbPixels() == 0, "and the thumb has faded")
func movePointer(x: Double, y: Double) throws {
    try js("document.elementFromPoint(x, y).dispatchEvent(new MouseEvent('mousemove', {clientX: x, clientY: y, bubbles: true}))",
           ["x": x, "y": y])
}
try movePointer(x: webView.bounds.width - 4, y: 200)
check(spin { scrollerClasses().contains("opengrind-scroll-edge") }, "the pointer at the edge shows the thumb")
pause(0.2)
check(thumbPixels() > 100, "drawn while the pointer is there")
try movePointer(x: 300, y: 200)
check(spin { !scrollerClasses().contains("opengrind-scroll-edge") }, "moving away lets it go")
check(reload(withScrollbars: true), "loads with always-visible scroll bars")
try js("window.opengrind.setCode(code)", ["code": longCode])
pause(0.4)
check(thumbPixels() > 100, "always: the thumb shows at rest")
controller.removeAllUserScripts()

// MARK: - Where the caret goes, and Reset to starter code

print("caret")
func lastCursor() -> (Int, Int)? {
    log.ofType("cursor").last.flatMap { m in (m["line"] as? NSNumber).flatMap { l in (m["column"] as? NSNumber).map { (l.intValue, $0.intValue) } } }
}
let javaStarter = "class Solution {\n    public int f(int a) {\n        \n    }\n}\n"
try js("window.opengrind.setLanguage('java'); window.opengrind.setCode(code, {caret: 'start'})", ["code": javaStarter])
check(spin { lastCursor().map { $0 == (3, 9) } ?? false }, "a starter opens with the caret in the body, at its indentation (3:9)")
try js("window.opengrind.setCode(code, {caret: 'end'})", ["code": "int x;\nint y;"])
check(spin { lastCursor().map { $0 == (2, 7) } ?? false }, "code of their own opens with the caret at its end")
try js("window.opengrind.setCode(code, {caret: {line: 1, column: 4}})", ["code": "int x;\nint y;"])
check(spin { lastCursor().map { $0 == (1, 4) } ?? false }, "a kept place puts the caret back")
// A project opens its file with the caret placed, and placing it is no edit: the text and the change marks are as they were.
let caretProject: [[String: String]] = [["path": "app.py", "code": "class A:\n    def f(self):\n        pass\n"], ["path": "other.py", "code": "x = 1\n"]]
try js("window.opengrind.openProject(files, 'app.py', files, {caret: 'start'})", ["files": caretProject])
check(spin { lastCursor().map { $0 == (3, 13) } ?? false }, "a project's starter opens with its first pass selected")
check(jsString("return window.opengrind.getFiles()['app.py']") == caretProject[0]["code"], "and the file's text is as it was")
check(jsInt("return document.querySelectorAll('.og-change-gutter .og-change-modified, .og-change-gutter .og-change-added').length") == 0, "so the change marks stay empty")
try js("window.opengrind.openProject(files, 'app.py', files, {caret: 'end'})", ["files": caretProject])
check(spin { lastCursor().map { $0 == (4, 1) } ?? false }, "a project's own code opens with the caret at its end")
try js("window.opengrind.openProject(files, 'app.py', files)", ["files": caretProject])
check(spin { lastCursor().map { $0 == (1, 1) } ?? false }, "a project opened without a caret keeps the top")
try js("window.opengrind.setCode(code)", ["code": "int x;\nint y;"])
try js("window.opengrind.replaceCode(code, {caret: 'start'})", ["code": javaStarter])
check(code() == javaStarter, "replaceCode puts the starter in")
check(spin { lastCursor().map { $0 == (3, 9) } ?? false }, "and the caret where its code goes")
check(spin { lastChange()?["code"] as? String == javaStarter }, "replaceCode is the person's edit: a change follows")
try js("window.opengrind.focus()")
_ = try press("z", meta: true)
check(code() == "int x;\nint y;", "Cmd+Z after replaceCode brings the old code back")
try js("window.opengrind.setIndentSize(2)")
check(jsInt("return document.querySelector('.cm-content') && window.opengrind.getVersion()") != nil, "setIndentSize takes 2")
check(throwsJS("window.opengrind.setIndentSize(3)")?.contains("indent size must be 2 or 4") == true, "setIndentSize refuses 3")

print("\n\(passed) passed, \(failures.count) failed")
exit(failures.isEmpty ? 0 : 1)
