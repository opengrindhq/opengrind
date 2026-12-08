using OpenGrind.Core;
using OpenGrind.Runner;
using ValueType = OpenGrind.Core.ValueType;

namespace OpenGrind.Runner.Tests;

/// The folders in mac/Tests/HarnessKinds, through the app's runner in every language: graphs, random
/// pointers, node references, provided APIs and globals, codecs. jobs/verify/kinds.py runs
/// the same folders through the verifier, so the app and CI agree on every kind. They are read from that one copy.
public class KindCoverageTests
{
    public static TheoryData<CodeLanguage> Languages => new(CodeLanguage.Programming);

    private static string Root => Path.Combine(Fixtures.RepoRoot, "mac", "Tests", "HarnessKinds");

    private static List<string> FixtureNames =>
        Directory.Exists(Root)
            ? Directory.GetDirectories(Root).Where(d => File.Exists(Path.Combine(d, "fixture.json"))).Select(d => Path.GetFileName(d))
                .Order(StringComparer.Ordinal).ToList()
            : [];

    /// The catalog's spelling (`tree<int>`, `linked<int>`) in the runner's grammar, as CatalogQuestion maps it.
    internal static ValueType Type(string t)
    {
        if (t.StartsWith("tree<", StringComparison.Ordinal)) return new ValueType.TreeNode();
        if (t.StartsWith("linked<", StringComparison.Ordinal)) return new ValueType.ListNode();
        if (t.StartsWith("list<", StringComparison.Ordinal) && t.EndsWith('>')) return new ValueType.List(Type(t[5..^1]));
        return ValueType.Parse(t);
    }

    /// A fixture's `signature` object (its `kind`, `name`, `params`, `returns`, `constructor`, `methods`) as the runner's `Signature`.
    internal static Signature SignatureOf(JSONValue s)
    {
        List<Param> Params(JSONValue? list) => (list?.ArrayValue ?? []).Select(p => new Param(
            p["name"]!.StringValue!, Type(p["type"]!.StringValue!), passed: p["passed"]?.BoolValue, maxCalls: (int?)p["maxCalls"]?.IntValue)).ToList();

        if (s["kind"]!.StringValue == "class")
        {
            var methods = (s["methods"]?.ArrayValue ?? []).Select(m =>
                new DesignSignature.Method(m["name"]!.StringValue!, Params(m["params"]), Type(m["returns"]!.StringValue!))).ToList();
            return new Signature.Design(new DesignSignature(s["name"]!.StringValue!, Params(s["constructor"]), methods));
        }
        var list = s["params"]?.ArrayValue ?? [];
        var mutated = list.FindIndex(p => p["mutated"]?.BoolValue == true);
        return new Signature.Function(new FunctionSignature(
            s["name"]!.StringValue!, Params(s["params"]), Type(s["returns"]?.StringValue ?? "void"),
            inPlaceArgument: mutated < 0 ? null : mutated, returnsNode: s["returnsNode"]?.BoolValue, returnsCopy: s["returnsCopy"]?.BoolValue));
    }

    internal static string? Code(string folder, CodeLanguage language)
    {
        var files = Directory.GetFiles(folder).Select(f => Path.GetFileName(f)).ToList();
        var name = language switch
        {
            CodeLanguage.Sql => "",
            CodeLanguage.Python => files.FirstOrDefault(f => f == "solution.py"),
            CodeLanguage.JavaScript => files.FirstOrDefault(f => f == "solution.js"),
            CodeLanguage.Cpp => files.FirstOrDefault(f => f == "solution.cpp"),
            CodeLanguage.Java => files.Where(f => f.EndsWith(".java", StringComparison.Ordinal)).Order(StringComparer.Ordinal).FirstOrDefault(),
            _ => null,
        };
        if (name is null) return null;
        try { return File.ReadAllText(Path.Combine(folder, name), System.Text.Encoding.UTF8); }
        catch (Exception) { return null; }
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public async Task EveryFixturePasses(CodeLanguage language)
    {
        await Fixtures.RequireInstalled(language);
        var names = FixtureNames;
        Assert.True(names.Count >= 31, $"{names.Count} fixtures in {Root}");
        var problems = new List<string>();
        foreach (var name in names)
        {
            var folder = Path.Combine(Root, name);
            var fixture = JSONValue.Parse(File.ReadAllBytes(Path.Combine(folder, "fixture.json")));
            if (Code(folder, language) is not { } code)
            {
                problems.Add($"{name} has no {language.DisplayName} solution");
                continue;
            }
            var signatureJson = fixture["signature"]!;
            var signature = SignatureOf(signatureJson);
            var isClass = signatureJson["kind"]!.StringValue == "class";
            var paramNames = (signatureJson["params"]?.ArrayValue ?? []).Select(p => p["name"]!.StringValue!).ToList();
            var tests = fixture["tests"]!.ArrayValue!.Select(test =>
            {
                var given = test["args"]!;
                List<JSONValue> args = isClass
                    ? [given["calls"] ?? new List<JSONValue>(), given["inputs"] ?? new List<JSONValue>()]
                    : paramNames.Select(p => given[p] ?? JSONValue.NullValue).ToList();
                return new TestCase(test["id"]!.StringValue!, args, test["expected"]!);
            }).ToList();
            var result = await Fixtures.SharedRunner.Run(
                code, language, Fixtures.MakeDossier(name, signature), tests);
            if (fixture["mustFail"]?.StringValue is { } mustFail)
            {
                foreach (var c in result.Cases)
                {
                    if (c.Passed) problems.Add($"{name} {c.TestID} should fail");
                    if (mustFail.Length > 0 && !(c.Error ?? "").Contains(mustFail, StringComparison.Ordinal))
                        problems.Add($"{name} {c.TestID}: {c.Error ?? "no error"}");
                }
                if (result.Cases.Count != tests.Count) problems.Add($"{name}\n{result.DebugText}");
            }
            else if (result.Status != RunResult.StatusType.Passed)
            {
                problems.Add($"{name}\n{result.DebugText}");
            }
        }
        Assert.True(problems.Count == 0, string.Join("\n", problems));
    }
}
