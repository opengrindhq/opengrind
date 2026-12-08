using OpenGrind.Core;
using OpenGrind.LLM;

namespace OpenGrind.App;

/// A demo run's assistant: a stand-in that reaches nothing and is never a provider (`AppModel.DemoAssistant`). It answers every
/// prompt with one small reply, after one search so the room's lookup line can be looked at, except one the tour asks for: a long answer that stops at the output limit, and, when asked to
/// carry on, the rest of it, so the room's cut-reply line and Continue can be looked at.
public static class CodebaseDemoAssistant
{
    /// A prompt holding this asks for the long answer that gets cut short.
    public const string LongAnswerPrompt = "give me the fixes for each";

    /// The search it makes before its small reply.
    public const string Lookup = "LOOKUP search get\\( in *.py";

    public const string Reply = """
        Here is a small check you can run yourself before changing anything. It prints what a few cells show:

        ```
        sheet = Sheet()
        sheet.set("A1", "4")
        sheet.set("B1", "=A1*2")
        print(sheet.get("B1"))
        ```

        Run it, then try the same with a cell further along, and compare with what you expect.
        """;

    /// An app task's search and small reply: an app is read from the request down, not from a class.
    public const string AppLookup = "LOOKUP search Booking";

    /// What it says about where a booking starts, citing the clinic app's files in each framework, so the room's citation links can be
    /// looked at: the reply for the framework whose file the request's file list names, else one with no citations.
    public static readonly List<(string File, string Reply)> AppReplies =
    [
        ("src/main/java/com/example/clinic/service/AppointmentService.java", """
            Start where a request comes in. `AppointmentController.java:38-42` takes the POST and hands the body to the service. The service, src/main/java/com/example/clinic/service/AppointmentService.java lines 54–67, checks the slot and asks `AppointmentRepository.java` for overlaps before it saves.
            """),
        ("clinic/services/appointments.py", """
            Start where a request comes in. `clinic/urls.py:14` sends a booking to the view, `clinic/views/appointments.py:9-12`, which checks the form and hands it to the service. The service, clinic/services/appointments.py lines 19–31, checks the slot and asks `clinic/queries/appointments.py` for overlaps before it saves.
            """),
        ("src/services/appointments.js", """
            Start where a request comes in. `src/routes/appointments.js:11-14` takes the POST and hands the body to the service. The service, src/services/appointments.js lines 14–30, checks the slot and asks `src/repositories/appointments.js` for overlaps before it saves.
            """),
    ];

    public const string AppReplyEnd = """
        Run the tests first. Each failure names a test file and a line: open that test, see which request it sends and what it expects back, then follow that request down the same path.
        """;

    public static string AppReply(ChatRequest request)
    {
        var files = string.Join("\n", request.System.Select(b => b.Text));
        var start = AppReplies.FirstOrDefault(r => files.Contains(r.File, StringComparison.Ordinal)).Reply
            ?? "Start where a request comes in. The controller reads it and hands it to the service, the service checks it and asks the repository, and the repository is the one that talks to the database.";
        return start + "\n\n" + AppReplyEnd;
    }

    public const string CutFirstHalf = """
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
        """;

    public const string CutRest = """
        ")
        ```

        Third, a formula that refers to itself. Track the cells being worked out and stop when one comes round again.
        """;

    /// `pacing`: a real reply's pace for the demo and the tours; tests pass `Instant`. `app`: an app task's room, which gets the
    /// app's search and reply.
    public static CodebaseAssistantModels Make(CodebaseFormat format, ScriptedChatModel.Pacing? pacing = null, bool app = false)
    {
        var model = new ScriptedChatModel(
            new ScriptedChatModel.Script.Handler((request, _) =>
            {
                var last = request.Messages.LastOrDefault()?.Text ?? "";
                if (last.Contains("stopped before it was finished", StringComparison.Ordinal)) return Task.FromResult(new ScriptedChatModel.Response(CutRest));
                if (last.Contains(LongAnswerPrompt, StringComparison.OrdinalIgnoreCase))
                    return Task.FromResult(new ScriptedChatModel.Response(CutFirstHalf, ChatCompletion.StopReasonType.MaxTokens));
                var before = request.Messages.Count > 1 ? request.Messages[^2] : null;
                var looked = before is not null && before.Role == ChatMessage.RoleType.Assistant && before.Text.StartsWith("LOOKUP ", StringComparison.Ordinal);
                return Task.FromResult(new ScriptedChatModel.Response(looked ? (app ? AppReply(request) : Reply) : (app ? AppLookup : Lookup)));
            }),
            pacing ?? ScriptedChatModel.Pacing.Realistic, ScriptedChatModel.Exhaustion.RepeatLast, "demo");
        var fast = new CodebaseAssistantModels.Choice(model, "demo-fast");
        return new CodebaseAssistantModels(fast, format.Assistant?.StrongOnRequest == true ? new CodebaseAssistantModels.Choice(model, "demo-strong") : null);
    }
}
