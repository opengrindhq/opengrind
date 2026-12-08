namespace OpenGrind.Core;

/// How code in the language reaches the tests, which decides what a run that stopped first is called (Swift's `CodeLanguage.Kind`).
public enum CodeLanguageKind
{
    /// Compiled before anything runs: an error there is a compile error.
    Compiled,
    /// Read and run in one go: an error before the tests is one raised as it loads.
    Script,
    /// One query, which the engine reads before it runs.
    Query,
}

public static class RunWordingExtensions
{
    extension(CodeLanguage language)
    {
        public CodeLanguageKind Kind => language switch
        {
            CodeLanguage.Cpp or CodeLanguage.Java => CodeLanguageKind.Compiled,
            CodeLanguage.Python or CodeLanguage.JavaScript => CodeLanguageKind.Script,
            CodeLanguage.Sql => CodeLanguageKind.Query,
            _ => throw new ArgumentOutOfRangeException(nameof(language)),
        };
    }
}

/// What a run that never reached the tests is called (`RunResult.StatusType.CompileError`), from why it stopped and the language.
/// One table, so every place that says it (the room's headline, the models' lines, the fact sheet) says the same.
public sealed record RunWording
{
    /// A verb phrase for the run: "did not compile". `NotStarted` puts "it" before it.
    public string Verb { get; init; }
    /// A short noun: "compile error".
    public string Noun { get; init; }
    /// What the run's message is labelled with: "Compiler".
    public string MessageLabel { get; init; }
    /// The room's headline: "Compile error".
    public string Headline { get; init; }

    public string NotStarted => $"it {Verb}";

    public RunWording(CodeLanguage language, RunResult.Rejection? rejected = null)
    {
        (Verb, Noun, MessageLabel, Headline) = (rejected, language.Kind) switch
        {
            (RunResult.Rejection.Project, _) => (
                "was not accepted: the project breaks one of the app's rules for projects", "project not accepted", "Project",
                "Project not accepted"),
            (RunResult.Rejection.Empty, _) => ("had nothing to run", "nothing to run", "Note", "Nothing to run"),
            (null, CodeLanguageKind.Compiled) => ("did not compile", "compile error", "Compiler", "Compile error"),
            (null, CodeLanguageKind.Script) => (
                "did not start: an error before any test ran", "error before running", "Error", "Error before running"),
            (null, CodeLanguageKind.Query) => ("was rejected before it ran", "query error", "SQLite", "Query error"),
            _ => throw new ArgumentOutOfRangeException(nameof(rejected)),
        };
    }

    public RunWording(RunResult result) : this(result.Language, result.Rejected) { }
}
