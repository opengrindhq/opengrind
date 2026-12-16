using System.Text.RegularExpressions;
using OpenGrind.Core;
using Issue = OpenGrind.Dossier.VerificationReport.Issue;
using Severity = OpenGrind.Dossier.VerificationReport.Severity;
using Code = OpenGrind.Dossier.VerificationReport.Code;
using ValueType = OpenGrind.Core.ValueType;

namespace OpenGrind.Dossier;

/// Checks that need no code to run: identifiers, test shapes, counts, the hint ladder, the time plan, and that nothing the
/// candidate sees gives the insight away. The verifier runs them on its output; the library tests run them on every bundled dossier.
public static partial class DossierInvariants
{
    /// Reference length the time plan is written for (see `TimePlan`).
    public const double ReferenceMinutes = 45;

    public static List<Issue> Check(ProblemDossier dossier)
    {
        var issues = new List<Issue>();
        issues.AddRange(Identity(dossier));
        // A SQL question has a placeholder signature and a task of its own; its reference and expected tables were
        // computed by the verifier, so what is left to check here is the shape of its tests.
        if (dossier.Sql is not null)
        {
            issues.AddRange(SqlTests(dossier));
        }
        else
        {
            issues.AddRange(CheckSignature(dossier.Signature));
            issues.AddRange(CompareModeIssues(dossier));
            issues.AddRange(Tests(dossier));
        }
        issues.AddRange(Content(dossier));
        issues.AddRange(Hints(dossier.Hints));
        issues.AddRange(TimePlanIssues(dossier.TimePlan));
        issues.AddRange(Leaks(dossier));
        issues.AddRange(Figures(dossier));
        return issues;
    }

    // MARK: - Identity and ids

    private static List<Issue> Identity(ProblemDossier d)
    {
        var issues = new List<Issue>();
        if (!IsSlug(d.Id))
            issues.Add(new Issue(Severity.Error, Code.InvalidID, "id", $"\"{d.Id}\" is not a kebab-case slug (it names the file)"));
        if (d.Title.Trimmed.Length == 0 || d.Statement.Trimmed.Length == 0)
            issues.Add(new Issue(Severity.Error, Code.Statement, "title and statement must not be empty"));
        foreach (var (kind, ids) in new[]
        {
            ("test", d.Tests.Select(t => t.Id).ToList()), ("solution", d.SolutionLadder.Select(s => s.Id).ToList()),
            ("wrong approach", d.WrongApproaches.Select(w => w.Id).ToList()),
        })
        {
            foreach (var id in Duplicates(ids))
                issues.Add(new Issue(Severity.Error, Code.DuplicateID, id, $"more than one {kind} has the id \"{id}\""));
            foreach (var id in ids.Where(id => id.Trimmed.Length == 0))
                issues.Add(new Issue(Severity.Error, Code.InvalidID, $"a {kind} has an empty id{(id.Length == 0 ? "" : $": \"{id}\"")}"));
        }
        return issues;
    }

    internal static bool IsSlug(string text) => SlugPattern().IsMatch(text);

    // MARK: - Signature

    private static List<Issue> CheckSignature(Signature signature)
    {
        switch (signature)
        {
            case Signature.Function { Value: var f }:
            {
                var issues = Identifier(f.Name, "function name", snakeCase: true);
                issues.AddRange(Parameters(f.Params, f.Name));
                if (f.InPlaceArgument is { } index && !(index >= 0 && index < f.Params.Count))
                    issues.Add(new Issue(Severity.Error, Code.InvalidSignature, f.Name, $"inPlaceArgument {index} is not a parameter index"));
                return issues;
            }
            case Signature.Design { Value: var d }:
            {
                var issues = new List<Issue>();
                if (!ClassNamePattern().IsMatch(d.ClassName))
                    issues.Add(new Issue(Severity.Error, Code.InvalidIdentifier, d.ClassName, "class name must be PascalCase"));
                if (d.Methods.Count == 0)
                    issues.Add(new Issue(Severity.Error, Code.InvalidSignature, d.ClassName, "a design problem needs at least one method"));
                issues.AddRange(Parameters(d.Constructor, $"{d.ClassName} constructor"));
                foreach (var method in d.Methods)
                {
                    issues.AddRange(Identifier(method.Name, "method name", snakeCase: true));
                    issues.AddRange(Parameters(method.Params, method.Name));
                }
                foreach (var name in Duplicates(d.Methods.Select(m => m.Name).ToList()))
                    issues.Add(new Issue(Severity.Error, Code.InvalidSignature, name, $"method \"{name}\" is declared twice"));
                return issues;
            }
            default:
                throw new InvalidOperationException();
        }
    }

    private static List<Issue> Parameters(List<Param> parameters, string owner)
    {
        var issues = parameters.SelectMany(p => Identifier(p.Name, $"parameter of {owner}", snakeCase: false)).ToList();
        foreach (var param in parameters.Where(p => p.Type is ValueType.Void))
            issues.Add(new Issue(Severity.Error, Code.InvalidSignature, param.Name, $"parameter of {owner} can't be void"));
        foreach (var name in Duplicates(parameters.Select(p => p.Name).ToList()))
            issues.Add(new Issue(Severity.Error, Code.InvalidSignature, name, $"parameter \"{name}\" of {owner} is declared twice"));
        return issues;
    }

    private static List<Issue> Identifier(string name, string role, bool snakeCase)
    {
        if (!(snakeCase ? SnakeCasePattern() : IdentifierPattern()).IsMatch(name))
            return [new Issue(Severity.Error, Code.InvalidIdentifier, name, $"{role} must be {(snakeCase ? "snake_case" : "an identifier")}")];
        if (ReservedWords.Contains(name))
            return [new Issue(Severity.Error, Code.ReservedWord, name, $"{role} is a reserved word in one of the harness languages")];
        return [];
    }

    /// Words that can't name a function, method or parameter in Python, Java, C++ or
    /// JavaScript, because every language's harness is generated from the same signature.
    internal static readonly HashSet<string> ReservedWords =
    [
        // Python
        "False", "None", "True", "and", "as", "assert", "async", "await", "break", "class", "continue", "def",
        "del", "elif", "else", "except", "finally", "for", "from", "global", "if", "import", "in", "is",
        "lambda", "nonlocal", "not", "or", "pass", "raise", "return", "try", "while", "with", "yield",
        // Java
        "abstract", "boolean", "byte", "case", "catch", "char", "const", "default", "do", "double", "enum",
        "extends", "final", "float", "goto", "implements", "instanceof", "int", "interface", "long", "native",
        "new", "package", "private", "protected", "public", "short", "static", "strictfp", "super", "switch",
        "synchronized", "this", "throw", "throws", "transient", "void", "volatile",
        // C++
        "auto", "bool", "delete", "explicit", "friend", "inline", "mutable", "namespace", "operator",
        "register", "signed", "sizeof", "struct", "template", "typedef", "typename", "union", "unsigned",
        "using", "virtual",
        // JavaScript
        "arguments", "eval", "function", "let", "typeof", "undefined", "var",
    ];

    // MARK: - Compare mode

    private static List<Issue> CompareModeIssues(ProblemDossier d)
    {
        ValueType? answerType = null;
        if (d.Signature is Signature.Function { Value: var f })
            answerType = f.InPlaceArgument is { } index && index >= 0 && index < f.Params.Count ? f.Params[index].Type : f.Returns;
        switch (d.Compare)
        {
            case CompareMode.Float { Tolerance: var tolerance } when !(tolerance > 0 && double.IsFinite(tolerance)):
                return [new Issue(Severity.Error, Code.CompareMode, "float tolerance must be a positive number")];
            case CompareMode.Custom { PythonChecker: var checker } when !checker.Contains("def check(", StringComparison.Ordinal):
                return [new Issue(Severity.Error, Code.CompareMode, "a custom checker must define check(args, expected, actual)")];
            case CompareMode.UnorderedList:
                if (answerType is ValueType.List) return [];
                return answerType is null ? [] : [new Issue(Severity.Warning, Code.CompareMode, "unorderedList on a non-list answer")];
            case CompareMode.UnorderedNested:
                if (answerType is ValueType.List { Value: ValueType.List }) return [];
                return answerType is null ? [] : [new Issue(Severity.Warning, Code.CompareMode, "unorderedNested needs a list of lists")];
            default:
                return [];
        }
    }

    // MARK: - Tests

    /// A SQL question's tests: each is one dataset (the INSERT statements, as text) and the table it must give.
    private static List<Issue> SqlTests(ProblemDossier d)
    {
        var issues = new List<Issue>();
        foreach (var test in d.Tests)
        {
            if (!(test.Args.Count == 1 && test.Args[0].StringValue is not null))
            {
                issues.Add(new Issue(Severity.Error, Code.MalformedTest, test.Id, "a SQL test is one argument, the dataset's INSERT statements"));
                continue;
            }
            if (!(test.Expected is JSONValue.Object table && table.Value.GetValueOrDefault("columns")?.ArrayValue is not null
                  && table.Value.GetValueOrDefault("rows")?.ArrayValue is not null))
            {
                issues.Add(new Issue(Severity.Error, Code.MalformedTest, test.Id, "a SQL test's expected value is {\"columns\": […], \"rows\": […]}"));
                continue;
            }
        }
        var visible = d.Tests.Count(t => t.Visible);
        if (visible < 1)
            issues.Add(new Issue(Severity.Error, Code.VisibleTests, "needs at least 1 visible test (the example)"));
        if (d.Examples.Count == 0)
            issues.Add(new Issue(Severity.Error, Code.Examples, "the statement needs at least one example"));
        else if (d.Examples.Count != visible)
            issues.Add(new Issue(Severity.Warning, Code.Examples, $"{d.Examples.Count} examples but {visible} visible tests; each example should be a visible test"));
        if (d.Tests.Count - visible < 6)
            issues.Add(new Issue(Severity.Warning, Code.TestCount, $"only {d.Tests.Count - visible} hidden datasets; aim for 6 or more"));
        return issues;
    }

    private static List<Issue> Tests(ProblemDossier d)
    {
        var issues = new List<Issue>();
        foreach (var test in d.Tests)
        {
            if (Malformation(test, d.Signature) is { } problem)
                issues.Add(new Issue(Severity.Error, Code.MalformedTest, test.Id, problem));
            else if (d.Compare is not CompareMode.Custom && ExpectedMismatch(test, d.Signature) is { } mismatch)
                issues.Add(new Issue(Severity.Warning, Code.MalformedTest, test.Id, mismatch));
        }
        var visible = d.Tests.Count(t => t.Visible);
        if (visible < 2)
            issues.Add(new Issue(Severity.Error, Code.VisibleTests, $"needs at least 2 visible tests (the examples), has {visible}"));
        if (d.Examples.Count == 0)
            issues.Add(new Issue(Severity.Error, Code.Examples, "the statement needs at least one example"));
        else if (d.Examples.Count != visible)
            issues.Add(new Issue(Severity.Warning, Code.Examples, $"{d.Examples.Count} examples but {visible} visible tests; each example should be a visible test"));
        if (d.Tests.Count < 15)
            issues.Add(new Issue(Severity.Warning, Code.TestCount, $"only {d.Tests.Count} tests; aim for 15 or more"));
        return issues;
    }

    /// Why `test` can't be run against `signature`, or null if its arguments fit.
    public static string? Malformation(TestCase test, Signature signature)
    {
        switch (signature)
        {
            case Signature.Function { Value: var f }:
            {
                if (test.Args.Count != f.Params.Count) return $"expects {f.Params.Count} arguments, has {test.Args.Count}";
                for (var i = 0; i < Math.Min(f.Params.Count, test.Args.Count); i++)
                {
                    var (param, arg) = (f.Params[i], test.Args[i]);
                    if (!Matches(arg, param.Type)) return $"argument {param.Name} should be {param.Type}, got {Preview(arg)}";
                }
                return null;
            }
            case Signature.Design { Value: var d }:
            {
                if (test.Args.Count != 2 || test.Args[0].ArrayValue is not { } rawOps || rawOps.Select(o => o.StringValue).ToList() is not { } maybeOps
                    || maybeOps.Any(o => o is null) || test.Args[1].ArrayValue is not { } opArgs)
                    return "design tests need args = [ops, opArgs]";
                var ops = maybeOps.Select(o => o!).ToList();
                if (ops.Count == 0 || ops.Count != opArgs.Count) return "ops and opArgs must be non-empty and the same length";
                if (ops[0] != d.ClassName) return $"the first op must be the constructor {d.ClassName}, got {ops[0]}";
                for (var index = 0; index < ops.Count; index++)
                {
                    var (op, rawArgs) = (ops[index], opArgs[index]);
                    if (rawArgs.ArrayValue is not { } args) return $"opArgs[{index}] must be an array";
                    List<Param> parameters;
                    if (index == 0 || op == d.ClassName) parameters = d.Constructor;
                    else if (d.Methods.FirstOrDefault(m => m.Name == op) is { } method) parameters = method.Params;
                    else return $"op {index} calls unknown method {op}";
                    if (args.Count != parameters.Count) return $"op {index} ({op}) takes {parameters.Count} arguments, has {args.Count}";
                    for (var i = 0; i < parameters.Count; i++)
                    {
                        var (param, arg) = (parameters[i], args[i]);
                        if (!Matches(arg, param.Type) && !IsEarlierCall(arg, index))
                            return $"op {index} ({op}) argument {param.Name} should be {param.Type}, got {Preview(arg)}";
                    }
                }
                return null;
            }
            default:
                throw new InvalidOperationException();
        }
    }

    /// `{"from": k}`: the output of the earlier call k, handed to a later one (a codec's text).
    private static bool IsEarlierCall(JSONValue value, int before)
    {
        if (value is not JSONValue.Object { Value: var fields } || fields.Count != 1 || fields.GetValueOrDefault("from")?.IntValue is not { } call) return false;
        return call >= 0 && call < before;
    }

    /// A well-formed test whose expected value has the wrong shape for the answer type.
    internal static string? ExpectedMismatch(TestCase test, Signature signature)
    {
        switch (signature)
        {
            case Signature.Function { Value: var f }:
            {
                var type = f.InPlaceArgument is { } index && index >= 0 && index < f.Params.Count ? f.Params[index].Type : f.Returns;
                return Matches(test.Expected, type) ? null : $"expected value should be {type}, got {Preview(test.Expected)}";
            }
            case Signature.Design { Value: var d }:
            {
                if (test.Args.FirstOrDefault()?.ArrayValue is not { } rawOps || rawOps.Select(o => o.StringValue).Where(o => o is not null).Select(o => o!).ToList() is not { } ops
                    || test.Expected.ArrayValue is not { } expected || expected.Count != ops.Count)
                    return "expected should be an array with one entry per op";
                if (expected.Count == 0 || expected[0] is not JSONValue.Null) return "expected[0] (the constructor) should be null";
                for (var index = 1; index < ops.Count; index++)
                {
                    if (d.Methods.FirstOrDefault(m => m.Name == ops[index]) is not { } method) continue;
                    if (!Matches(expected[index], method.Returns))
                        return $"expected[{index}] ({ops[index]}) should be {method.Returns}, got {Preview(expected[index])}";
                }
                return null;
            }
            default:
                throw new InvalidOperationException();
        }
    }

    /// Whether `value` is the JSON form of `type`. An empty list or tree may be written as null.
    public static bool Matches(JSONValue value, ValueType type)
    {
        switch (type)
        {
            case ValueType.Int or ValueType.Long: return value.IntValue is not null && value.BoolValue is null;
            case ValueType.Double: return value.DoubleValue is not null;
            case ValueType.Bool: return value.BoolValue is not null;
            case ValueType.String: return value.StringValue is not null;
            case ValueType.Char: return value.StringValue is { } c && Characters.Count(c) == 1;
            case ValueType.Void: return value is JSONValue.Null;
            case ValueType.List { Value: var element }: return value.ArrayValue?.All(v => Matches(v, element)) ?? false;
            case ValueType.ListNode:
                if (value is JSONValue.Object { Value: var fields } && fields.TryGetValue("values", out var values))
                    return Matches(values, type) && IsNodeReference(fields.GetValueOrDefault("tailTo"));
                return value is JSONValue.Null || IsNodeReference(value) || (value.ArrayValue?.All(v => IsScalar(v) && v is not JSONValue.Null) ?? false);
            case ValueType.TreeNode: return value is JSONValue.Null || IsNodeReference(value) || (value.ArrayValue?.All(IsScalar) ?? false);
            // Each kind's shape is checked by the harnesses, which build it.
            case ValueType.Kind: return true;
            default: throw new InvalidOperationException();
        }
    }

    /// `"root[3]"`: the node at position 3 of the argument `root`.
    public static bool IsNodeReference(JSONValue? value) => value?.StringValue is { } text && NodeReferencePattern().IsMatch(text);

    private static bool IsScalar(JSONValue value) => value.ArrayValue is null && value.ObjectValue is null;

    // MARK: - Content

    private static List<Issue> Content(ProblemDossier d)
    {
        var issues = new List<Issue>();
        if (!(d.Clarifications.Count is >= 6 and <= 10))
            issues.Add(new Issue(Severity.Warning, Code.Clarifications, $"{d.Clarifications.Count} clarifications; aim for 6–10"));
        if (d.SolutionLadder.Count == 0)
            issues.Add(new Issue(Severity.Error, Code.SolutionLadder, "the solution ladder is empty"));
        else if (!d.SolutionLadder.Any(s => s.Optimal))
            issues.Add(new Issue(Severity.Error, Code.SolutionLadder, "no step of the solution ladder is marked optimal"));
        else if (d.Sql is null && !d.SolutionLadder.Any(s => s.Optimal && s.ReferencePython is not null))
            issues.Add(new Issue(Severity.Error, Code.NoOptimalReference, "no optimal step has a Python reference, so nothing can verify the tests"));
        if (d.SolutionLadder.Count == 1)
            issues.Add(new Issue(Severity.Warning, Code.SolutionLadder, "only one step; the ladder should start from the brute force"));
        if (d.WrongApproaches.Count == 0)
            issues.Add(new Issue(Severity.Warning, Code.WrongApproaches, "no wrong approaches; the interviewer has nothing to probe with"));
        var dimensions = d.Rubric.Select(r => r.Dimension).ToList();
        var missing = RubricDimension.Dimensions(SessionFormat.Coding).Where(m => !dimensions.Contains(m)).ToList();
        if (missing.Count > 0)
            issues.Add(new Issue(Severity.Warning, Code.Rubric, $"rubric is missing {string.Join(", ", missing.Select(m => RawEnum.Of(m)))}"));
        foreach (var dimension in Duplicates(dimensions.Select(m => RawEnum.Of(m)).ToList()))
            issues.Add(new Issue(Severity.Warning, Code.Rubric, dimension, $"rubric lists {dimension} twice"));
        if (!d.NeverReveal.Any(p => p.Trimmed.Length > 0))
            issues.Add(new Issue(Severity.Warning, Code.NeverReveal, "neverReveal is empty, so the output filter can't stop leaks"));
        if (d.Vocabulary.Count == 0)
            issues.Add(new Issue(Severity.Warning, Code.Vocabulary, "vocabulary is empty"));
        if (d.FollowUps.Count == 0)
            issues.Add(new Issue(Severity.Warning, Code.FollowUps, "no follow-up questions"));
        return issues;
    }

    private static List<Issue> Hints(List<Hint> hints)
    {
        if (hints.Count == 0) return [new Issue(Severity.Error, Code.Hints, "the hint ladder is empty")];
        var issues = new List<Issue>();
        var first = hints[0];
        if (hints.Zip(hints.Skip(1)).Any(pair => pair.First.Level >= pair.Second.Level))
            issues.Add(new Issue(Severity.Error, Code.Hints, $"hint levels must strictly increase, got [{string.Join(", ", hints.Select(h => h.Level))}]"));
        else if (first.Level != 1)
            issues.Add(new Issue(Severity.Warning, Code.Hints, "the first hint should be level 1"));
        if (!(hints.Count is >= 3 and <= 4))
            issues.Add(new Issue(Severity.Warning, Code.Hints, $"{hints.Count} hints; aim for 3–4"));
        return issues;
    }

    private static List<Issue> TimePlanIssues(TimePlan plan)
    {
        (string, double)[] phases =
        [
            ("intro", plan.Intro), ("clarify", plan.Clarify), ("approach", plan.Approach), ("coding", plan.Coding),
            ("testing", plan.Testing), ("followUps", plan.FollowUps), ("wrapUp", plan.WrapUp),
        ];
        if (phases.Any(p => !double.IsFinite(p.Item2) || p.Item2 < 0) || plan.Total <= 0)
            return [new Issue(Severity.Error, Code.TimePlan, "every phase needs a non-negative number of minutes and the total must be positive")];
        var issues = new List<Issue>();
        if (Math.Abs(plan.Total - ReferenceMinutes) > 0.5)
            issues.Add(new Issue(Severity.Warning, Code.TimePlan, $"phases add up to {SwiftDouble.Description(plan.Total)} minutes, not {(int)ReferenceMinutes}"));
        if (plan.Coding < 0.25 * plan.Total)
            issues.Add(new Issue(Severity.Warning, Code.TimePlan, "coding gets less than a quarter of the interview"));
        foreach (var (name, minutes) in phases.Take(5).Where(p => p.Item2 == 0))
            issues.Add(new Issue(Severity.Warning, Code.TimePlan, name, $"the {name} phase has no time"));
        return issues;
    }

    // MARK: - Leaks

    private static List<Issue> Leaks(ProblemDossier d)
    {
        var phrases = d.NeverReveal.Select(p => p.Trimmed).Where(p => p.Length > 0).ToList();
        if (phrases.Count == 0) return [];
        var candidateFacing = new List<(string, string)> { ("statement", d.Statement) };
        candidateFacing.AddRange(d.Examples.Select((e, i) => ($"example {i + 1}", string.Join("\n", [e.Input, e.Output, e.Explanation ?? ""]))));
        candidateFacing.AddRange(d.Constraints.Select(c => ("constraints", c)));
        var issues = new List<Issue>();
        foreach (var phrase in phrases)
        {
            if (candidateFacing.FirstOrDefault(c => Contains(c.Item2, phrase)) is { Item1: not null } found)
                issues.Add(new Issue(Severity.Error, Code.RevealsInsight, phrase, $"the {found.Item1} contains the neverReveal phrase"));
            if (d.Clarifications.Any(c => c.Volunteer && Contains(c.Answer, phrase)))
                issues.Add(new Issue(Severity.Warning, Code.RevealsInsight, phrase, "a volunteered clarification says the neverReveal phrase"));
        }
        return issues;
    }

    // MARK: - Figures

    /// At most this many figures: one usually says it, two can show a second example.
    public const int MaxFigures = 3;

    /// Words that name a technique or a data structure. A figure shows the input and what the
    /// question asks, never how to get the answer, so its
    /// caption, alt text and drawn labels must not say these, unless the problem itself does
    /// (its title or statement), when saying it again gives nothing away.
    public static readonly List<string> FigureTechniqueWords =
    [
        "heap", "min-heap", "max-heap", "priority queue", "stack", "monotonic", "pointer", "pointers",
        "prefix", "suffix", "running max", "running min", "running maximum", "running minimum", "max so far",
        "min so far", "left max", "right max", "dynamic programming", "dp", "memo", "memoize", "table",
        "greedy", "sliding window", "binary search", "bfs", "dfs", "breadth first", "depth first", "queue",
        "knapsack", "recursion", "backtracking", "sorted", "hash map", "hash set", "tree", "graph",
    ];

    private static List<Issue> Figures(ProblemDossier d)
    {
        var figures = d.StatementFigures;
        if (figures.Count == 0) return [];
        var issues = new List<Issue>();
        if (figures.Count > MaxFigures)
            issues.Add(new Issue(Severity.Warning, Code.Figure, $"{figures.Count} figures; {MaxFigures} at most, or the statement turns into a slide deck"));
        foreach (var id in Duplicates(figures.Select(f => f.Id).ToList()))
            issues.Add(new Issue(Severity.Error, Code.DuplicateID, id, $"more than one figure has the id \"{id}\""));
        for (var index = 0; index < figures.Count; index++)
            issues.AddRange(Figure(figures[index], index + 1, d));
        return issues;
    }

    /// What is wrong with one figure of `d`: an unsafe or unthemed SVG, missing words, or
    /// text that gives the approach away. The verifier drops a figure with an error here.
    public static List<Issue> Figure(StatementFigure figure, int number, ProblemDossier d)
    {
        var issues = new List<Issue>();
        var phrases = d.NeverReveal.Select(p => p.Trimmed).Where(p => p.Length > 0).ToList();
        var problemText = d.Title + "\n" + d.Statement;
        var subject = figure.Id.Trimmed.Length == 0 ? $"figure {number}" : figure.Id;
        if (!IsSlug(figure.Id))
            issues.Add(new Issue(Severity.Error, Code.InvalidID, subject, "a figure's id must be a kebab-case slug"));
        // A figure the catalog's build drew is shown as built (StatementFigure.Drawn): no figure classes to keep to.
        var result = figure.Drawn ? new FigureSanitizer.Result(figure.Svg, [], [], []) : FigureSanitizer.Sanitize(figure.Svg);
        foreach (var problem in result.Problems)
            issues.Add(new Issue(Severity.Error, Code.UnsafeFigure, subject, $"the SVG {problem}"));
        foreach (var problem in result.StyleProblems)
            issues.Add(new Issue(Severity.Warning, Code.Figure, subject, $"{problem}, so it draws in black on both appearances"));
        if (figure.Caption.Trimmed.Length == 0)
            issues.Add(new Issue(Severity.Warning, Code.Figure, subject, "the figure has no caption"));
        if (figure.Alt.Trimmed.Length == 0)
            issues.Add(new Issue(Severity.Error, Code.Figure, subject, "the figure has no alt text, so VoiceOver and the interviewer can't tell what it shows"));
        var texts = new List<(string, string)> { ("caption", figure.Caption), ("alt text", figure.Alt) };
        texts.AddRange(result.Text.Select(t => ("drawn text", t)));
        foreach (var phrase in phrases)
        {
            if (texts.FirstOrDefault(t => Contains(t.Item2, phrase)) is { Item1: not null } found)
                issues.Add(new Issue(Severity.Error, Code.RevealsInsight, subject, $"the figure's {found.Item1} says the neverReveal phrase \"{phrase}\""));
        }
        foreach (var word in FigureTechniqueWords.Where(w => !Contains(problemText, w)))
        {
            if (texts.FirstOrDefault(t => Contains(t.Item2, word)) is { Item1: not null } found)
                issues.Add(new Issue(Severity.Error, Code.RevealsInsight, subject,
                    $"the figure's {found.Item1} says \"{word}\": a figure shows the input and the question, never the technique"));
        }
        return issues;
    }

    /// Case- and whitespace-insensitive phrase match on word boundaries, so "heap" doesn't
    /// match "cheap".
    internal static bool Contains(string text, string phrase)
    {
        var haystack = Normalized(text);
        var needle = Normalized(phrase);
        if (needle.Length == 0) return false;
        var start = 0;
        while (start <= haystack.Length && haystack.IndexOf(needle, start, StringComparison.Ordinal) is var at and >= 0)
        {
            var end = at + needle.Length;
            var before = at > 0 ? LastCharacter(haystack, at) : " ";
            var after = end < haystack.Length ? FirstCharacter(haystack, end) : " ";
            if (!Characters.IsLetter(before) && !Characters.IsNumber(before) && !Characters.IsLetter(after) && !Characters.IsNumber(after)) return true;
            start = at + 1;
        }
        return false;
    }

    private static string FirstCharacter(string text, int index) => char.IsHighSurrogate(text[index]) && index + 1 < text.Length ? text.Substring(index, 2) : text[index].ToString();

    private static string LastCharacter(string text, int end) =>
        char.IsLowSurrogate(text[end - 1]) && end >= 2 ? text.Substring(end - 2, 2) : text[end - 1].ToString();

    private static string Normalized(string text) =>
        string.Join(" ", text.ToLowerInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    // MARK: - Helpers

    private static List<string> Duplicates(List<string> values)
    {
        var seen = new HashSet<string>();
        var reported = new HashSet<string>();
        var result = new List<string>();
        foreach (var value in values)
            if (!seen.Add(value) && reported.Add(value)) result.Add(value);
        return result;
    }

    internal static string Preview(JSONValue value)
    {
        var text = value.CompactText;
        return Characters.Count(text) > 40 ? Characters.Prefix(text, 37) + "..." : text;
    }

    [GeneratedRegex(@"\A[a-z0-9]+(-[a-z0-9]+)*\z")]
    private static partial Regex SlugPattern();

    [GeneratedRegex(@"\A[A-Z][A-Za-z0-9]*\z")]
    private static partial Regex ClassNamePattern();

    [GeneratedRegex(@"\A[a-z][a-z0-9_]*\z")]
    private static partial Regex SnakeCasePattern();

    [GeneratedRegex(@"\A[A-Za-z_][A-Za-z0-9_]*\z")]
    private static partial Regex IdentifierPattern();

    [GeneratedRegex(@"\A[A-Za-z_][A-Za-z0-9_]*\[[0-9]+\]\z")]
    private static partial Regex NodeReferencePattern();
}

internal static class DossierInvariantsExtensions
{
    extension(string text)
    {
        /// `trimmingCharacters(in: .whitespacesAndNewlines)`.
        public string Trimmed => text.Trim();
    }
}
