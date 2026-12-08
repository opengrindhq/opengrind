using System.Globalization;
using OpenGrind.Core;
using ValueType = OpenGrind.Core.ValueType;

namespace OpenGrind.Dossier.Tests;

/// Every type the catalog's signatures use, rendered from a real test as a failing case: within
/// budget, never as plain JSON, for functions and call sequences alike.
public class CatalogCaseTextTests
{
    private static int CompactSize(List<JSONValue> args) => new StringInfo(new JSONValue.Array(args).CompactText).LengthInTextElements;

    private static int Count(string text) => new StringInfo(text).LengthInTextElements;

    /// A real test of every signature type renders by its type, in budget
    [Fact]
    public void EveryCatalogType()
    {
        BuiltCatalog.Need();
        var library = BuiltCatalog.Library();
        // Each question's signature, found without the hidden tests; only the first question of each signature is read whole.
        var keys = BuiltCatalog.EachDossier(false, d => (d.Id, Key: Key(d)));
        var seen = new HashSet<string>();
        var firsts = keys.Where(k => seen.Add(k.Key)).ToList();
        var done = BuiltCatalog.EachDossier(true, RendersItsLargestTest, firsts.Select(f => f.Id).ToList());
        var rendered = done.Count(ok => ok);
        // A first with no tests gives way to the next question of its signature, as when the listing was read in order.
        foreach (var (first, _) in firsts.Zip(done).Where(p => !p.Second))
        {
            var after = keys.SkipWhile(k => k.Id != first.Id).Skip(1).Where(k => k.Key == first.Key);
            if (after.Any(next => RendersItsLargestTest(library.Load(next.Id)))) rendered += 1;
        }
        Assert.True(rendered > 10);
    }

    /// Renders `dossier`'s largest test as a failing case and checks it reads by its types, in budget; false when it has no test.
    internal static bool RendersItsLargestTest(ProblemDossier dossier)
    {
        if (dossier.Tests.Count == 0) return false;
        var test = dossier.Tests.MaxBy(t => CompactSize(t.Args))!;
        List<ValueType> types = dossier.Signature switch
        {
            Signature.Function { Value: var f } => [.. f.Params.Select(p => p.Type), f.Returns],
            Signature.Design { Value: var d } => [.. d.Constructor.Select(p => p.Type), .. d.Methods.SelectMany(m => m.Params.Select(p => p.Type).Append(m.Returns))],
            _ => throw new InvalidOperationException(),
        };
        foreach (var type in types)
            if (ValueShape.Of(type) is ValueShape.Plain) Assert.Fail($"{dossier.Id}: {type} reads as plain");
        var failing = new CaseResult(test.Id, false, test.Visible, test.Args, test.Expected, JSONValue.NullValue, outcome: CaseResult.OutcomeType.Wrong);
        var r = new CaseText(dossier).Render(failing);
        Assert.True(Count(r.Input) <= CaseText.InputBudget + 80, $"{dossier.Id}: {Count(r.Input)} characters");
        Assert.True(Count(r.Expected) <= CaseText.ValueBudget + 60, dossier.Id);
        return true;
    }

    /// The types a question's signature uses, as one line; every SQL question is one kind.
    internal static string Key(ProblemDossier dossier)
    {
        List<string> key = dossier.Signature switch
        {
            Signature.Function { Value: var f } => [.. f.Params.Select(p => p.Type.ToString()), f.Returns.ToString()],
            Signature.Design { Value: var d } => ["design", .. d.Methods.Select(m => m.Returns.ToString()), .. d.Constructor.Select(p => p.Type.ToString())],
            _ => throw new InvalidOperationException(),
        };
        if (dossier.Sql is not null) key = ["sql"];
        return string.Join(",", key);
    }
}
