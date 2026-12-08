using OpenGrind.Core;
using ValueType = OpenGrind.Core.ValueType;

namespace OpenGrind.Dossier.Tests;

// Dossier invariants.
public class DossierInvariantsTests
{
    private static List<VerificationReport.Code> Codes(ProblemDossier dossier, VerificationReport.Severity severity = VerificationReport.Severity.Error) =>
        DossierInvariants.Check(dossier).Where(i => i.Severity == severity).Select(i => i.Code).ToList();

    private static JSONValue J(string json) => JSONValue.Parse(json);

    /// the fixtures are clean
    [Fact]
    public void FixturesAreClean()
    {
        Assert.True(DossierInvariants.Check(Fixtures.ClosestPair).Count == 0,
            string.Join("\n", DossierInvariants.Check(Fixtures.ClosestPair).Select(i => i.Description)));
        // The tally fixture is deliberately thin: only warnings, never errors.
        Assert.Empty(Codes(Fixtures.Tally));
        Assert.Equal(
            new HashSet<VerificationReport.Code> { VerificationReport.Code.TestCount, VerificationReport.Code.WrongApproaches },
            Codes(Fixtures.Tally, VerificationReport.Severity.Warning).ToHashSet());
    }

    /// identifiers must suit every harness language
    [Fact]
    public void Identifiers()
    {
        var dossier = Fixtures.ClosestPair.Copy();
        dossier.Signature = new Signature.Function(new FunctionSignature(
            "closestPairSum",
            [new Param("from", new ValueType.List(new ValueType.Int())), new Param("char", new ValueType.Int()), new Param("x", new ValueType.Void())],
            new ValueType.Int(), inPlaceArgument: 5));
        var errors = DossierInvariants.Check(dossier).Where(i => i.Severity == VerificationReport.Severity.Error).ToList();
        Assert.Contains(errors, i => i.Code == VerificationReport.Code.InvalidIdentifier && i.Subject == "closestPairSum");
        Assert.Contains(errors, i => i.Code == VerificationReport.Code.ReservedWord && i.Subject == "from");
        Assert.Contains(errors, i => i.Code == VerificationReport.Code.ReservedWord && i.Subject == "char");
        Assert.Contains(errors, i => i.Code == VerificationReport.Code.InvalidSignature && i.Subject == "x");
        Assert.Contains(errors, i => i.Code == VerificationReport.Code.InvalidSignature && i.Message.Contains("inPlaceArgument", StringComparison.Ordinal));
    }

    /// ids must be unique and the dossier id a slug
    [Fact]
    public void Ids()
    {
        var dossier = Fixtures.ClosestPair.Copy();
        dossier.Id = "Closest Pair";
        dossier.Tests[1].Id = dossier.Tests[0].Id;
        dossier.WrongApproaches[1].Id = dossier.WrongApproaches[0].Id;
        var errors = DossierInvariants.Check(dossier).Where(i => i.Severity == VerificationReport.Severity.Error).ToList();
        Assert.Contains(errors, i => i.Code == VerificationReport.Code.InvalidID);
        Assert.Equal(["adjacent_after_sort", "example-1"],
            errors.Where(i => i.Code == VerificationReport.Code.DuplicateID).Select(i => i.Subject!).Order(StringComparer.Ordinal).ToList());
    }

    /// hint levels must strictly increase
    [Fact]
    public void HintLevels()
    {
        var dossier = Fixtures.ClosestPair.Copy();
        dossier.Hints[2].Level = 2;
        Assert.Contains(VerificationReport.Code.Hints, Codes(dossier));
        dossier.Hints = [];
        Assert.Contains(VerificationReport.Code.Hints, Codes(dossier));
        dossier.Hints = [new Hint(2, "a", "b"), new Hint(3, "c", "d"), new Hint(5, "e", "f")];
        Assert.DoesNotContain(VerificationReport.Code.Hints, Codes(dossier));
        Assert.Contains(VerificationReport.Code.Hints, Codes(dossier, VerificationReport.Severity.Warning));
    }

    /// needs two visible tests and an optimal reference
    [Fact]
    public void VisibleTestsAndTruth()
    {
        var dossier = Fixtures.ClosestPair.Copy();
        dossier.Tests[1].Visible = false;
        dossier.SolutionLadder[1].ReferencePython = null;
        var errors = Codes(dossier);
        Assert.Contains(VerificationReport.Code.VisibleTests, errors);
        Assert.Contains(VerificationReport.Code.NoOptimalReference, errors);
        dossier.SolutionLadder[1].Optimal = false;
        Assert.Contains(VerificationReport.Code.SolutionLadder, Codes(dossier));
    }

    /// candidate-facing text must not contain a neverReveal phrase
    [Fact]
    public void Leaks()
    {
        var dossier = Fixtures.ClosestPair.Copy();
        dossier.Statement += " Hint: use Two  Pointers.";
        dossier.Clarifications[0].Answer = "You could sort the array first.";
        var issues = DossierInvariants.Check(dossier).Where(i => i.Code == VerificationReport.Code.RevealsInsight).ToList();
        Assert.Contains(issues, i => i.Severity == VerificationReport.Severity.Error && i.Subject == "two pointers");
        Assert.Contains(issues, i => i.Severity == VerificationReport.Severity.Warning && i.Subject == "sort the array first");
    }

    /// phrases match on word boundaries
    [Fact]
    public void WordBoundaries()
    {
        Assert.True(DossierInvariants.Contains("Use a heap.", "heap"));
        Assert.True(DossierInvariants.Contains("A MIN\nHEAP works", "min heap"));
        Assert.False(DossierInvariants.Contains("That is cheap.", "heap"));
        Assert.False(DossierInvariants.Contains("heaps of fun", "heap"));
    }

    /// time plan sanity
    [Fact]
    public void TimePlanSanity()
    {
        var dossier = Fixtures.ClosestPair.Copy();
        dossier.TimePlan.Coding = -1;
        Assert.Contains(VerificationReport.Code.TimePlan, Codes(dossier));
        dossier.TimePlan = TimePlan.Standard45.Scaled(60);
        Assert.DoesNotContain(VerificationReport.Code.TimePlan, Codes(dossier));
        Assert.Contains(VerificationReport.Code.TimePlan, Codes(dossier, VerificationReport.Severity.Warning));
        dossier.TimePlan = new TimePlan(intro: 10, clarify: 10, approach: 10, coding: 5, testing: 5, followUps: 3, wrapUp: 2);
        Assert.Contains(VerificationReport.Code.TimePlan, Codes(dossier, VerificationReport.Severity.Warning));
    }

    /// function test shapes
    [Fact]
    public void FunctionShapes()
    {
        var signature = Fixtures.ClosestPair.Signature;
        var good = new TestCase("t", [J("[1, 2]"), 3], 0);
        Assert.Null(DossierInvariants.Malformation(good, signature));
        Assert.True(DossierInvariants.Malformation(new TestCase("t", [J("[1, 2]")], 0), signature)?.Contains("expects 2", StringComparison.Ordinal));
        Assert.True(DossierInvariants.Malformation(new TestCase("t", ["[1, 2]", 3], 0), signature)?.Contains("nums", StringComparison.Ordinal));
        Assert.NotNull(DossierInvariants.Malformation(new TestCase("t", [J("[1, 2.5]"), 3], 0), signature));
    }

    /// design test shapes
    [Fact]
    public void DesignShapes()
    {
        var signature = Fixtures.Tally.Signature;
        string? Problem(string args) =>
            DossierInvariants.Malformation(new TestCase("t", J(args).ArrayValue!, JSONValue.NullValue), signature);
        Assert.Null(Problem("""[["Tally", "add", "count"], [[], [1], [1]]]"""));
        Assert.True(Problem("""[["Counter", "add"], [[], [1]]]""")?.Contains("constructor", StringComparison.Ordinal));
        Assert.True(Problem("""[["Tally", "remove"], [[], [1]]]""")?.Contains("unknown method", StringComparison.Ordinal));
        Assert.True(Problem("""[["Tally", "add"], [[], [1, 2]]]""")?.Contains("takes 1", StringComparison.Ordinal));
        Assert.True(Problem("""[["Tally", "add"], [[]]]""")?.Contains("same length", StringComparison.Ordinal));
        Assert.NotNull(Problem("""[["Tally", "add"]]"""));
        // A call named after the class makes a new instance, as its constructor would.
        Assert.Null(Problem("""[["Tally", "add", "Tally", "count"], [[], [1], [], [1]]]"""));
        Assert.True(Problem("""[["Tally", "add", "Tally"], [[], [1], [1]]]""")?.Contains("takes 0", StringComparison.Ordinal));
        // An output passed on to a later call, which can only be an earlier one.
        Assert.Null(Problem("""[["Tally", "add", "add"], [[], [1], [{"from": 1}]]]"""));
        Assert.True(Problem("""[["Tally", "add", "add"], [[], [1], [{"from": 2}]]]""")?.Contains("should be", StringComparison.Ordinal));
        Assert.NotNull(Problem("""[["Tally", "add", "add"], [[], [1], [{"from": -1}]]]"""));
        Assert.NotNull(Problem("""[["Tally", "add", "add"], [[], [1], [{"from": 1, "also": 1}]]]"""));

        var dossier = Fixtures.Tally.Copy();
        dossier.Tests[0].Expected = J("[null, 1, null, 2]");
        Assert.Contains(DossierInvariants.Check(dossier), i =>
            i.Code == VerificationReport.Code.MalformedTest && i.Severity == VerificationReport.Severity.Warning && i.Subject == "example-1");
    }

    /// JSON forms of value types
    [Fact]
    public void ValueTypes()
    {
        Assert.True(DossierInvariants.Matches(3, new ValueType.Int()));
        Assert.True(DossierInvariants.Matches(new JSONValue.Double(3.0), new ValueType.Int()));
        Assert.False(DossierInvariants.Matches(new JSONValue.Double(3.5), new ValueType.Long()));
        Assert.False(DossierInvariants.Matches(true, new ValueType.Int()));
        Assert.True(DossierInvariants.Matches(3, new ValueType.Double()));
        Assert.True(DossierInvariants.Matches("a", new ValueType.Char()));
        Assert.False(DossierInvariants.Matches("ab", new ValueType.Char()));
        Assert.True(DossierInvariants.Matches(JSONValue.NullValue, new ValueType.Void()));
        Assert.True(DossierInvariants.Matches(J("[[1], []]"), new ValueType.List(new ValueType.List(new ValueType.Int()))));
        Assert.True(DossierInvariants.Matches(J("[1, null, 2, null, 3]"), new ValueType.TreeNode()));
        Assert.True(DossierInvariants.Matches(JSONValue.NullValue, new ValueType.TreeNode()));
        Assert.False(DossierInvariants.Matches(J("[1, null]"), new ValueType.ListNode()));
        Assert.False(DossierInvariants.Matches(J("[[1]]"), new ValueType.TreeNode()));
    }

    /// compare modes are checked against the answer type
    [Fact]
    public void CompareModes()
    {
        var dossier = Fixtures.ClosestPair.Copy();
        dossier.Compare = new CompareMode.Float(0);
        Assert.Contains(VerificationReport.Code.CompareMode, Codes(dossier));
        dossier.Compare = new CompareMode.Custom("return True");
        Assert.Contains(VerificationReport.Code.CompareMode, Codes(dossier));
        dossier.Compare = new CompareMode.UnorderedList();
        Assert.Contains(VerificationReport.Code.CompareMode, Codes(dossier, VerificationReport.Severity.Warning));
    }
}
