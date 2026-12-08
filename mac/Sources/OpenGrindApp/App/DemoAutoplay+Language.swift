import Foundation
import OpenGrindCore

extension DemoAutoplay {
    /// The language picker in the room: the list open, the quiet confirmation (the editor
    /// holds the reference solution by now, so switching asks first), the room in Java with
    /// a Run of Java's starter, the list again with Python's draft marked, and the way back,
    /// which must restore the Python code exactly. Java's starter is untouched, so going back
    /// doesn't ask.
    static func languageTour(_ room: InterviewModel) async {
        // A SQL question is answered in SQL only: there is no other language to switch to.
        guard room.setup.problem.sql == nil else { return step("SQL question: one language, so no language tour") }
        let before = await room.codeSource() ?? ""
        step("language list asked to open: \(DropdownRegistry.open("Language"))")
        await pause(0.5)
        await snap("room-language-picker")
        DropdownRegistry.closeAll()
        room.requestLanguage(.java)
        guard await waitFor("the language confirmation", timeout: 10, { room.drafts.pending == .java }) else { return }
        step("asked before switching to Java")
        await snap("room-language-confirm")
        room.confirmLanguageSwitch()
        guard await waitFor("the switch to Java", timeout: 10, { room.drafts.language == .java && !room.isSwitchingLanguage })
        else { return }
        step("switched to Java")
        await pause(1)
        let runBefore = room.snapshot.latestRun
        room.runCode()
        _ = await waitFor("the Java run", timeout: 90) { room.snapshot.latestRun != runBefore && !room.isRunningCode }
        step("Java run: \(room.snapshot.latestRun.map { "\($0.language.displayName), \($0.summary)" } ?? "no result")")
        await pause(1)
        await snap("room-language-java")
        step("language list asked to open again: \(DropdownRegistry.open("Language")); picker enabled: \(room.canSwitchLanguage)")
        await pause(0.5)
        await snap("room-language-picker-draft")
        DropdownRegistry.closeAll()
        room.requestLanguage(.python)
        _ = await waitFor("the switch back to Python", timeout: 10) { room.drafts.language == .python && !room.isSwitchingLanguage }
        await pause(0.5)
        let after = await room.codeSource() ?? ""
        step("back in Python 3 without asking; the code is restored exactly: \(after == before)")
        if after != before { Log.error("Autoplay: the Python draft came back changed") }
    }
}
