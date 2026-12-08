using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// What one run of an Apps question's tests found: whether the project compiled (and where it didn't), each test's outcome, and how
/// the run ended. Java, Python and JavaScript runs all come back in this one shape; the Django and Node runners in
/// `shared/harness/apps` write its first three fields, each test with what it printed.
public sealed record AppReport
{
    [JsonConverter(typeof(RawEnum<OutcomeType>))]
    public enum OutcomeType
    {
        /// The tests ran to the end (passing or not).
        Finished,
        TimedOut,
        OutOfMemory,
        /// The runtime stopped before writing its results: a crash, an exit from the code, too much output.
        Crashed,
        /// Nothing ran: the runtime is missing or too old, the packages couldn't be fetched, the project broke a rule.
        Unavailable,
    }

    public sealed record CompileError(string File, int Line, string Message)
    {
        /// The project file, relative to the project ("" when no file is named).
        [JsonRequired] public string File { get; set; } = File;
        [JsonRequired] public int Line { get; set; } = Line;
        [JsonRequired] public string Message { get; set; } = Message;
    }

    public sealed record TestResult
    {
        /// `Class.method` for JUnit and Django, `suite > test` for node:test.
        [JsonRequired] public string Id { get; set; }
        [JsonRequired] public bool Passed { get; set; }
        /// Why it failed (the assertion's or the exception's message), or why it was skipped.
        public string? Message { get; set; }
        /// The innermost place in the project the failure points at.
        public string? File { get; set; }
        public int? Line { get; set; }
        [JsonRequired] public double Ms { get; set; }
        /// What the code printed or logged while this test ran (stdout and stderr), cut to a few hundred lines; null when nothing.
        public string? Output { get; set; }

        [JsonConstructor]
        public TestResult(string id, bool passed, string? message = null, string? file = null, int? line = null, double ms = 0,
                          string? output = null)
        {
            Id = id; Passed = passed; Message = message; File = file; Line = line; Ms = ms;
            Output = output;
        }
    }

    [JsonRequired] public bool Compiled { get; set; }
    [JsonRequired] public List<CompileError> CompileErrors { get; set; } = [];
    [JsonRequired] public List<TestResult> Tests { get; set; } = [];
    [JsonRequired] public OutcomeType Outcome { get; set; } = OutcomeType.Finished;
    /// What went wrong with the run itself, in plain words (with the end of the runtime's output for a crash).
    public string? Message { get; set; }
    [JsonRequired] public double CompileMs { get; set; }
    [JsonRequired] public double RunMs { get; set; }
    /// The whole run's output as a terminal shows it, every test's included, with the runtime's and the framework's own start-up
    /// noise left out and cut when long; null when the tests printed nothing. A report from before it was kept has none.
    public string? Output { get; set; }

    /// Every test ran and passed.
    public bool Passed => Outcome == OutcomeType.Finished && Compiled && Tests.Count > 0 && Tests.All(t => t.Passed);

    public static AppReport Unavailable(string message) => new() { Outcome = OutcomeType.Unavailable, Message = message };
}
