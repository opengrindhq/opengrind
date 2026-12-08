using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace OpenGrind.Core;

/// A test the person adds to a coding question in Practice: one text per field, as typed. Its expected answer comes from running
/// the question's reference solution on it, and it never counts towards a verdict.
public sealed record CustomTest
{
    [JsonRequired] public string Id { get; set; } = "";
    /// What each field holds, in `CustomTests.Fields`'s order. Kept as typed, so a field still being written comes back as it was
    /// left.
    [JsonRequired] public List<string> Fields { get; set; } = [];

    public CustomTest(string id, List<string> fields)
    {
        Id = id;
        Fields = fields;
    }

    [JsonConstructor] internal CustomTest() { }

    public bool Equals(CustomTest? other) => other is not null && Id == other.Id && Fields.SequenceEqual(other.Fields);
    public override int GetHashCode() => HashCode.Combine(Id, Fields.Count);
}

/// What a custom test's expected answer is: the reference solution's answer on its input, or why there is none.
public abstract record ReferenceAnswer
{
    private ReferenceAnswer() { }

    public sealed record Answer(JSONValue Value) : ReferenceAnswer;
    /// Said after "No expected answer: ".
    public sealed record None(string Reason) : ReferenceAnswer;

    /// Whether the answer can be kept for the next run of the same input: an answer, and a failure the input itself causes. A
    /// timeout (a busy machine), a missing toolchain or a runner failure is tried again.
    public bool IsLasting => this switch
    {
        Answer => true,
        None none => CustomTests.LastingReasons.Contains(none.Reason) || none.Reason.StartsWith(CustomTests.ErrorReasonPrefix, StringComparison.Ordinal),
        _ => false,
    };
}

/// A custom test after a run: the person's result, judged against the reference's answer when there is one.
public sealed record CustomTestResult(string Id, CaseResult Result, string? NoExpected = null)
{
    public string Id { get; set; } = Id;
    /// The person's run of it. `Expected` is the reference's answer, or null when there is none.
    public CaseResult Result { get; set; } = Result;
    /// Why there is no expected answer, when there isn't one: the row says so in place of a verdict.
    public string? NoExpected { get; set; } = NoExpected;

    /// Judged: there was an expected answer to judge it against.
    public bool IsJudged => NoExpected is null;
}

/// Custom tests on a coding question: the fields its input takes, Example 1 to start from, reading what was typed in the examples'
/// own notation (`[5, -2, 8, 1]`, `"abc"`, `root[3]`), and the test the runner gets. Plain logic, tested without a runner.
public static partial class CustomTests
{
    /// Every custom test's id starts with this, so it can never be taken for one of the question's own.
    public const string IdPrefix = "custom-";

    /// One field of the input: a parameter, or a class question's operations or their arguments.
    public sealed record Field(string Name, ValueType? Type)
    {
        public string Name { get; set; } = Name;
        /// Null for a class question's two fields, which are read as a whole (`Parse`).
        public ValueType? Type { get; set; } = Type;
    }

    /// A class question's two fields, as its examples show its input: the calls in order, and each call's arguments.
    public const string OperationsField = "operations";
    public const string ArgumentsField = "arguments";

    /// Custom tests are offered on a coding question with a function or class to call: not SQL, Build, Codebase, system design or talk.
    public static bool Offered(ProblemDossier dossier) =>
        dossier.Sql is null && dossier.Build is null && dossier.BuildRound is null && dossier.CodebaseRound is null && dossier.Design is null
        && dossier.Talk is null && Fields(dossier).Count > 0;

    /// The fields the input takes: one per parameter, every parameter the examples show included; for a class question, its
    /// operations and their arguments.
    public static List<Field> Fields(ProblemDossier dossier) => dossier.Signature switch
    {
        Signature.Function function => [.. function.Value.Params.Select(p => new Field(p.Name, p.Type))],
        _ => [new Field(OperationsField, null), new Field(ArgumentsField, null)],
    };

    /// Example 1's input, a field to a text, written as the results panel shows it. Empty fields when the question shows no example
    /// (a hidden test is never shown).
    public static List<string> Prefill(ProblemDossier dossier)
    {
        var count = Fields(dossier).Count;
        var example = dossier.Tests.FirstOrDefault(t => t.Visible);
        if (example is null || example.Args.Count != count) return [.. Enumerable.Repeat("", count)];
        return [.. example.Args.Select(TextOf)];
    }

    /// A value as the examples show it: JSON, and a node given by position bare (`root[3]`).
    public static string TextOf(JSONValue value) =>
        value.StringValue is { } reference && IsNodeReference(reference) ? reference : value.CompactText;

    /// `root[3]`: a node of another argument, by its position in that argument's level order.
    public static bool IsNodeReference(string text) => NodeReference().IsMatch(text);

    [GeneratedRegex(@"\A[A-Za-z_][A-Za-z0-9_]*\[[0-9]+\]\z")]
    private static partial Regex NodeReference();

    /// What was typed, read: the arguments when every field reads, and a message per field that doesn't (null for one that does).
    public sealed record Parsed(List<JSONValue>? Args, List<string?> Errors)
    {
        public bool IsValid => Args is not null;
    }

    /// Reads each field in the examples' notation and checks it against the parameter's type; a class question's calls are checked
    /// against its methods and their arguments' counts and types. A field may start with its own name (`nums = [1, 2]`), as an
    /// example's line does.
    public static Parsed Parse(List<string> texts, ProblemDossier dossier)
    {
        var fields = Fields(dossier);
        var errors = new List<string?>(Enumerable.Repeat<string?>(null, fields.Count));
        if (texts.Count != fields.Count)
            return new Parsed(null, [.. errors.Select(_ => (string?)"This test was written for another version of the question.")]);
        var values = new List<JSONValue?>();
        for (var index = 0; index < fields.Count; index++)
        {
            var field = fields[index];
            var (value, problem) = Read(texts[index], field.Name);
            values.Add(value);
            if (value is not null)
            {
                if (field.Type is { } type && Check(value, type) is { } wrong) errors[index] = wrong;
            }
            else
            {
                errors[index] = Message(problem!.Value, field.Type);
            }
        }
        if (dossier.Signature is Signature.Design design && fields.Count == 2)
        {
            var (operations, arguments) = CheckCalls(values[0], values[1], design.Value);
            errors[0] ??= operations;
            errors[1] ??= arguments;
        }
        if (errors.Any(e => e is not null)) return new Parsed(null, errors);
        return new Parsed([.. values.OfType<JSONValue>()], errors);
    }

    /// The test the runner gets for a custom test that reads. Its expected value is a placeholder: the answer is judged afterwards
    /// against the reference's (`CustomTestRun`). Visible, so what it prints is kept.
    public static TestCase TestCase(string id, List<JSONValue> args) =>
        new(id, args, new JSONValue.Null(), OpenGrind.Core.TestCase.CategoryType.Basic, visible: true);

    public static bool IsCustom(string testID) => testID.StartsWith(IdPrefix, StringComparison.Ordinal);

    /// The next free id among `tests`.
    public static string NextID(List<CustomTest> tests)
    {
        var used = tests.Select(t => t.Id).ToHashSet();
        var number = tests.Count + 1;
        while (used.Contains($"{IdPrefix}{number}")) number += 1;
        return $"{IdPrefix}{number}";
    }

    /// Where the reference's answer on one input is kept: the question, the language the reference ran in, and the input.
    public static string CacheKey(string question, CodeLanguage language, List<JSONValue> args) =>
        $"{question}\u001F{language.Id}\u001F{new JSONValue.Array(args).CompactText}";

    /// The reference solution to run, and its language: the person's language when the question has its reference in it and it runs
    /// here, else the first that does, Python first (it starts fastest). The optimal approach's code, else any approach's.
    public static (CodeLanguage Language, string Code)? Reference(ProblemDossier dossier, CodeLanguage preferred, List<CodeLanguage> available)
    {
        var steps = dossier.SolutionLadder.Where(s => s.Optimal).Concat(dossier.SolutionLadder.Where(s => !s.Optimal)).ToList();
        var order = new List<CodeLanguage> { preferred };
        order.AddRange(new[] { CodeLanguage.Python }.Concat(CodeLanguage.Programming).Where(l => l != preferred));
        var seen = new HashSet<CodeLanguage>();
        foreach (var language in order)
        {
            if (!available.Contains(language) || language == CodeLanguage.Sql || !seen.Add(language)) continue;
            if (steps.Select(s => s.Code(language)).FirstOrDefault(c => c is not null) is { } code) return (language, code);
        }
        return null;
    }

    // Reasons there is no expected answer

    internal const string ErrorReasonPrefix = "the reference solution failed on this input";
    internal const string NoReference = "this question has no reference solution that runs here";
    internal const string ReferenceMemory = "the reference solution ran out of memory on this input";
    internal const string ReferenceOutput = "the reference solution printed too much on this input";
    internal const string ReferenceTimeout = "the reference solution took too long on this input";
    internal static readonly HashSet<string> LastingReasons = [ReferenceMemory, ReferenceOutput];

    /// The reference's answer from its run of one input.
    public static ReferenceAnswer AnswerFrom(CaseResult reference, RunResult run)
    {
        switch (reference.Status)
        {
            case CaseResult.OutcomeType.Passed:
            case CaseResult.OutcomeType.Wrong:
                return reference.Actual is { } actual ? new ReferenceAnswer.Answer(actual) : new ReferenceAnswer.None(ErrorReasonPrefix);
            case CaseResult.OutcomeType.Error:
                var detail = reference.Error?.Split('\n').LastOrDefault()?.Trim(' ', '\t') ?? "";
                return new ReferenceAnswer.None(detail.Length == 0 ? ErrorReasonPrefix : $"{ErrorReasonPrefix} ({detail})");
            case CaseResult.OutcomeType.Timeout: return new ReferenceAnswer.None(ReferenceTimeout);
            case CaseResult.OutcomeType.MemoryLimit: return new ReferenceAnswer.None(ReferenceMemory);
            case CaseResult.OutcomeType.OutputLimit: return new ReferenceAnswer.None(ReferenceOutput);
            default:
                return run.Status switch
                {
                    RunResult.StatusType.Unavailable => new ReferenceAnswer.None($"{run.Language.DisplayName} can't run here"),
                    RunResult.StatusType.CompileError => new ReferenceAnswer.None("the reference solution didn't build here"),
                    _ => new ReferenceAnswer.None("the reference solution didn't run"),
                };
        }
    }

    /// The person's result judged: `accepted` is the question's own comparison of their answer with the reference's. A test that
    /// errored, timed out or didn't run keeps that outcome; with no expected answer it keeps what it got, unjudged.
    public static CustomTestResult Judged(CaseResult person, ReferenceAnswer answer, bool accepted)
    {
        var result = person with { };
        switch (answer)
        {
            case ReferenceAnswer.Answer expected:
                result.Expected = expected.Value;
                if (person.Status is CaseResult.OutcomeType.Passed or CaseResult.OutcomeType.Wrong)
                {
                    result.Passed = accepted;
                    result.Outcome = accepted ? CaseResult.OutcomeType.Passed : CaseResult.OutcomeType.Wrong;
                }
                return new CustomTestResult(person.TestID, result);
            case ReferenceAnswer.None none:
                // Nothing to pass: it ran (or didn't), and the row says what it got.
                result.Expected = new JSONValue.Null();
                result.Passed = false;
                if (person.Status == CaseResult.OutcomeType.Wrong) result.Outcome = CaseResult.OutcomeType.Passed;
                return new CustomTestResult(person.TestID, result, none.Reason);
            default:
                throw new InvalidOperationException();
        }
    }

    // Reading a field

    internal enum ReadProblem { Empty, Unreadable }

    internal static string Message(ReadProblem problem, ValueType? type) => problem switch
    {
        ReadProblem.Empty => "Enter a value.",
        _ => type is not null
            ? $"Can't read this. Write it as the examples do, like {Sample(type)}."
            : "Can't read this. Write it as the examples do, in square brackets.",
    };

    internal static (JSONValue? Value, ReadProblem? Problem) Read(string text, string name)
    {
        var body = text.Trim();
        // "nums = [1, 2]", as an example's line reads.
        if (body.StartsWith(name, StringComparison.Ordinal))
        {
            var rest = body[name.Length..].TrimStart(' ', '\t');
            if (rest.StartsWith('=') && !rest.StartsWith("==", StringComparison.Ordinal)) body = rest[1..].Trim();
        }
        if (body.Length == 0) return (null, ReadProblem.Empty);
        if (IsNodeReference(body)) return (new JSONValue.String(body), null);
        try { return (JSONValue.Parse(body), null); }
        catch (Exception) { return (null, ReadProblem.Unreadable); }
    }

    /// A short value of `type`, as an example would write it.
    internal static string Sample(ValueType type) => type switch
    {
        ValueType.Int or ValueType.Long => "5",
        ValueType.Double => "2.5",
        ValueType.Bool => "true",
        ValueType.String => "\"abc\"",
        ValueType.Char => "\"a\"",
        ValueType.Void => "null",
        ValueType.ListNode => "[1, 2, 3]",
        ValueType.TreeNode => "[1, null, 2]",
        ValueType.Kind => "the examples' form",
        ValueType.List list => list.Value switch
        {
            ValueType.Int or ValueType.Long => "[1, 2, 3]",
            ValueType.Double => "[1.5, 2]",
            ValueType.Bool => "[true, false]",
            ValueType.String or ValueType.Char => "[\"a\", \"b\"]",
            ValueType.Kind => "[…]",
            _ => $"[{Sample(list.Value)}, {Sample(list.Value)}]",
        },
        _ => "null",
    };

    /// Why `value` isn't a `type`, or null when it is. A structure the harness builds from its own JSON (a graph, a nested list) is
    /// left to the run, which says when it can't build it.
    internal static string? Check(JSONValue value, ValueType type)
    {
        switch (type)
        {
            case ValueType.Int:
                if (value is not JSONValue.Int number) return "Expected a whole number, like 5.";
                return number.Value < int.MinValue || number.Value > int.MaxValue ? "Too big for an int." : null;
            case ValueType.Long:
                return value is JSONValue.Int ? null : "Expected a whole number, like 5.";
            case ValueType.Double:
                return value.DoubleValue is null ? "Expected a number, like 2.5." : null;
            case ValueType.Bool:
                return value.BoolValue is null ? "Expected true or false." : null;
            case ValueType.String:
                return value.StringValue is null ? "Expected text in double quotes, like \"abc\"." : null;
            case ValueType.Char:
                return value.StringValue is { } text && new System.Globalization.StringInfo(text).LengthInTextElements == 1
                    ? null : "Expected one character in double quotes, like \"a\".";
            case ValueType.Void:
            case ValueType.Kind:
                return null;
            case ValueType.ListNode:
            case ValueType.TreeNode:
            {
                if (value.StringValue is { } reference && IsNodeReference(reference)) return null;
                if (value.ArrayValue is not { } items) return $"Expected a list in square brackets, like {Sample(type)}.";
                var nested = items.FindIndex(i => i.ArrayValue is not null || i.ObjectValue is not null);
                if (nested >= 0) return $"Item {nested + 1}: expected a single value.";
                var empty = items.FindIndex(i => i is JSONValue.Null);
                if (type is ValueType.ListNode && empty >= 0) return $"Item {empty + 1}: a list has no null.";
                return null;
            }
            case ValueType.List list:
            {
                if (value.ArrayValue is not { } items) return $"Expected a list in square brackets, like {Sample(type)}.";
                for (var index = 0; index < items.Count; index++)
                {
                    if (Check(items[index], list.Value) is { } problem) return $"Item {index + 1}: {LowercasedFirst(problem)}";
                }
                return null;
            }
            default:
                return null;
        }
    }

    /// A class question's calls against its class: they start with the constructor, name its methods, and give each call one list
    /// with as many arguments as it takes, of its types. One message for each field, null where it is fine.
    internal static (string? Operations, string? Arguments) CheckCalls(JSONValue? operations, JSONValue? arguments, DesignSignature design)
    {
        List<string>? names = null;
        string? operationsProblem = null;
        if (operations is not null)
        {
            if (operations.ArrayValue is { } items && items.All(i => i.StringValue is not null)) names = [.. items.Select(i => i.StringValue!)];
            else operationsProblem = $"Expected a list of names in double quotes, like [\"{design.ClassName}\", …].";
        }
        List<List<JSONValue>>? lists = null;
        string? argumentsProblem = null;
        if (arguments is not null)
        {
            if (arguments.ArrayValue is { } items && items.All(i => i.ArrayValue is not null)) lists = [.. items.Select(i => i.ArrayValue!)];
            else argumentsProblem = "Expected a list with one list of arguments per call, like [[], [1]].";
        }
        if (names is null) return (operationsProblem, argumentsProblem);
        if (names.Count == 0 || names[0] != design.ClassName) return ($"Start with \"{design.ClassName}\", which makes the object.", argumentsProblem);
        var parameters = new List<List<Param>> { design.Constructor };
        for (var index = 1; index < names.Count; index++)
        {
            var name = names[index];
            var method = design.Methods.FirstOrDefault(m => Spelling(m.Name) == Spelling(name));
            if (method is null) return ($"Item {index + 1}: \"{name}\" isn't a method of {design.ClassName}.", argumentsProblem);
            parameters.Add(method.Params);
        }
        if (lists is null) return (null, argumentsProblem);
        if (lists.Count != names.Count)
        {
            var calls = names.Count == 1 ? "is 1 call" : $"are {names.Count} calls";
            var given = lists.Count == 1 ? "1 list" : $"{lists.Count} lists";
            return (null, $"There {calls} and {given} of arguments: give one list per call.");
        }
        for (var index = 0; index < lists.Count; index++)
        {
            var list = lists[index];
            var wanted = parameters[index];
            if (list.Count != wanted.Count)
            {
                var takes = wanted.Count == 1 ? "1 argument" : $"{wanted.Count} arguments";
                return (null, $"Item {index + 1}: {names[index]} takes {takes}, not {list.Count}.");
            }
            for (var position = 0; position < list.Count; position++)
            {
                if (Check(list[position], wanted[position].Type) is { } problem)
                    return (null, $"Item {index + 1}, argument {position + 1}: {LowercasedFirst(problem)}");
            }
        }
        return (null, null);
    }

    /// A method's name with its spelling set aside: `add_num` and `addNum` are the same call, as the runner takes them.
    private static string Spelling(string name) => name.Replace("_", "", StringComparison.Ordinal).ToLowerInvariant();

    private static string LowercasedFirst(string text) => text.Length == 0 ? text : char.ToLowerInvariant(text[0]) + text[1..];
}

/// The reference's answers on custom inputs, kept for the app's lifetime by `CustomTests.CacheKey`, so running the same test again
/// doesn't run the reference again.
public sealed class ReferenceAnswers
{
    public static readonly ReferenceAnswers Shared = new();
    private readonly Lock gate = new();
    private readonly Dictionary<string, ReferenceAnswer> answers = [];

    public ReferenceAnswer? AnswerFor(string key)
    {
        lock (gate) return answers.GetValueOrDefault(key);
    }

    /// Keeps `answer` when it lasts (`ReferenceAnswer.IsLasting`).
    public void Keep(ReferenceAnswer answer, string key)
    {
        if (!answer.IsLasting) return;
        lock (gate) answers[key] = answer;
    }
}

/// One run of the person's custom tests: their code on the inputs, beside the reference solution on the inputs it hasn't answered
/// before, both at once; then each answer judged by the question's own comparison (`ICodeRunner.Accepts`). Separate from the run of
/// the question's own tests, so nothing here can reach that run's verdict, counts or record.
public static class CustomTestRun
{
    public static async Task<List<CustomTestResult>> Run(
        string code, CodeLanguage language, ProblemDossier dossier, List<(string Id, List<JSONValue> Args)> tests,
        ICodeRunner runner, ReferenceAnswers? answers = null)
    {
        answers ??= ReferenceAnswers.Shared;
        if (tests.Count == 0) return [];
        var cases = tests.Select(t => CustomTests.TestCase(t.Id, t.Args)).ToList();
        var reference = CustomTests.Reference(dossier, language, await runner.AvailableLanguages());
        var known = new Dictionary<string, ReferenceAnswer>();
        var missing = new List<TestCase>();
        if (reference is { } chosen)
        {
            foreach (var test in cases)
            {
                if (answers.AnswerFor(CustomTests.CacheKey(dossier.Id, chosen.Language, test.Args)) is { } answer) known[test.Id] = answer;
                else missing.Add(test);
            }
        }
        var mine = runner.Run(code, language, dossier, cases);
        Task<RunResult?> theirs = reference is { } picked && missing.Count > 0
            ? RunReference(runner, picked.Code, picked.Language, dossier, missing)
            : Task.FromResult<RunResult?>(null);
        var person = await mine;
        if (reference is { } used && await theirs is { } run)
        {
            foreach (var test in missing)
            {
                if (run.Cases.FirstOrDefault(c => c.TestID == test.Id) is not { } result) continue;
                var answer = CustomTests.AnswerFrom(result, run);
                known[test.Id] = answer;
                answers.Keep(answer, CustomTests.CacheKey(dossier.Id, used.Language, test.Args));
            }
        }
        var results = new List<CustomTestResult>();
        foreach (var test in cases)
        {
            var ran = person.Cases.FirstOrDefault(c => c.TestID == test.Id) ?? new CaseResult(test);
            var answer = known.GetValueOrDefault(test.Id)
                ?? new ReferenceAnswer.None(reference is null ? CustomTests.NoReference : "the reference solution didn't run");
            var accepted = false;
            if (answer is ReferenceAnswer.Answer expected && ran.Actual is { } actual && ran.Status is CaseResult.OutcomeType.Passed or CaseResult.OutcomeType.Wrong)
                accepted = await runner.Accepts(actual, expected.Value, test.Args, dossier.Compare);
            results.Add(CustomTests.Judged(ran, answer, accepted));
        }
        return results;
    }

    private static async Task<RunResult?> RunReference(ICodeRunner runner, string code, CodeLanguage language, ProblemDossier dossier, List<TestCase> tests) =>
        await runner.Run(code, language, dossier, tests);
}
