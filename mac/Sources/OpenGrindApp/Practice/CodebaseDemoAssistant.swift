import Foundation
import OpenGrindCore
import OpenGrindLLM

/// A demo run's assistant: a stand-in that reaches nothing and is never a provider (`AppModel.demoAssistant`). It answers every
/// prompt with one small reply, after one search so the room's lookup line can be looked at, except one the tour asks for: a long answer that stops at the output limit, and, when asked to
/// carry on, the rest of it, so the room's cut-reply line and Continue can be looked at.
enum CodebaseDemoAssistant {
    /// A prompt holding this asks for the long answer that gets cut short.
    static let longAnswerPrompt = "give me the fixes for each"

    /// The search it makes before its small reply.
    static let lookup = "LOOKUP search get\\( in *.py"

    static let reply = """
        Here is a small check you can run yourself before changing anything. It prints what a few cells show:

        ```
        sheet = Sheet()
        sheet.set("A1", "4")
        sheet.set("B1", "=A1*2")
        print(sheet.get("B1"))
        ```

        Run it, then try the same with a cell further along, and compare with what you expect.
        """

    /// An app task's search and small reply: an app is read from the request down, not from a class.
    static let appLookup = "LOOKUP search Booking"

    /// What it says about where a booking starts, citing the clinic app's files in each framework, so the room's citation links can be
    /// looked at: the reply for the framework whose file the request's file list names, else one with no citations.
    static let appReplies: [(file: String, reply: String)] = [
        ("src/main/java/com/example/clinic/service/AppointmentService.java", """
            Start where a request comes in. `AppointmentController.java:38-42` takes the POST and hands the body to the service. The \
            service, src/main/java/com/example/clinic/service/AppointmentService.java lines 54–67, checks the slot and asks \
            `AppointmentRepository.java` for overlaps before it saves.
            """),
        ("clinic/services/appointments.py", """
            Start where a request comes in. `clinic/urls.py:14` sends a booking to the view, `clinic/views/appointments.py:9-12`, which \
            checks the form and hands it to the service. The service, clinic/services/appointments.py lines 19–31, checks the slot and \
            asks `clinic/queries/appointments.py` for overlaps before it saves.
            """),
        ("src/services/appointments.js", """
            Start where a request comes in. `src/routes/appointments.js:11-14` takes the POST and hands the body to the service. The \
            service, src/services/appointments.js lines 14–30, checks the slot and asks `src/repositories/appointments.js` for \
            overlaps before it saves.
            """),
    ]

    static let appReplyEnd = """
        Run the tests first. Each failure names a test file and a line: open that test, see which request it sends and what it \
        expects back, then follow that request down the same path.
        """

    static func appReply(for request: ChatRequest) -> String {
        let files = request.system.map(\.text).joined(separator: "\n")
        let start = appReplies.first { files.contains($0.file) }?.reply
            ?? "Start where a request comes in. The controller reads it and hands it to the service, the service checks it and asks the repository, and the repository is the one that talks to the database."
        return start + "\n\n" + appReplyEnd
    }

    static let cutFirstHalf = """
        Three fixes, one for each failing area.

        First, reading a value back after it changes. The cell keeps its old text, so set() has to store the new one before it returns:

        ```
        def set(self, name, text):
            self.cells[name] = text
            self.cache.pop(name, None)
        ```

        Second, a formula that points at a cell with nothing in it. It should read as zero, so get() needs a default:

        ```
        def get(self, name):
            return self.cells.get(name, "0
        """

    static let cutRest = """
        ")
        ```

        Third, a formula that refers to itself. Track the cells being worked out and stop when one comes round again.
        """

    /// - Parameters:
    ///   - pacing: a real reply's pace for the demo and the tours; tests pass `.instant`.
    ///   - app: an app task's room, which gets the app's search and reply.
    static func make(for format: CodebaseFormat, pacing: ScriptedChatModel.Pacing = .realistic, app: Bool = false) -> CodebaseAssistantModels {
        let model = ScriptedChatModel(script: .handler { request, _ in
            let last = request.messages.last?.text ?? ""
            if last.contains("stopped before it was finished") { return .init(cutRest) }
            if last.lowercased().contains(longAnswerPrompt) { return .init(cutFirstHalf, stopReason: .maxTokens) }
            let looked = request.messages.dropLast().last.map { $0.role == .assistant && $0.text.hasPrefix("LOOKUP ") } ?? false
            return .init(looked ? (app ? appReply(for: request) : reply) : (app ? appLookup : lookup))
        }, pacing: pacing, exhaustion: .repeatLast, providerName: "demo")
        let fast = CodebaseAssistantModels.Choice(client: model, model: "demo-fast")
        return CodebaseAssistantModels(fast: fast, strong: format.assistant?.strongOnRequest == true ? .init(client: model, model: "demo-strong") : nil)
    }
}
