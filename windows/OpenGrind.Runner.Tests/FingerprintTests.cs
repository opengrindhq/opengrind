using OpenGrind.Core;
using OpenGrind.Runner;

namespace OpenGrind.Runner.Tests;

/// The hashes below were written by jobs/verify/runner.py; the app must reach the same ones, or a
/// large test the verifier passed would fail for every candidate. (Large answers stored as fingerprints.)
public class FingerprintTests
{
    private static JSONValue Print(string sha256, int bytes) =>
        new JSONValue.Object(new Dictionary<string, JSONValue> { ["sha256"] = sha256, ["bytes"] = (long)bytes });

    private static JSONValue Arr(params JSONValue[] items) => new JSONValue.Array(items.ToList());

    [Fact]
    public void ExactListMatchesPythonsHash()
    {
        var expected = Print("51bda7ab4e44726cde71fcb6e4b515357059bb6b6dd5146d1fc50f73f11678c6", 7);
        Assert.True(Comparator.Matches(expected, Arr(3, 1, 2), new CompareMode.Exact()));
        Assert.False(Comparator.Matches(expected, Arr(1, 2, 3), new CompareMode.Exact()));
    }

    [Fact]
    public void UnorderedNestedSortsBothLevels()
    {
        var expected = Print("03a4cc702aa6e4f169ff34dd055714141eae3d2d7c50f6f053150cc72ef12638", 13);
        var actual = Arr(Arr(3, 4), Arr(1, 2));
        Assert.True(Comparator.Matches(expected, actual, new CompareMode.UnorderedNested()));
    }

    [Fact]
    public void StringsEscapeLikePython()
    {
        var expected = Print("e15efcf1ac90af69bb6219354da5f393a66f48c349d8d4c59048c2f45e1a64b9", 31);
        var actual = Arr(Arr("c"), Arr("b", "a\"\\\né\u0001"));
        Assert.True(Comparator.Matches(expected, actual, new CompareMode.UnorderedList()));
    }

    [Fact]
    public void WholeDoublesHashAsIntegers()
    {
        var expected = Print("1ccca23ee68bb951c9f7bf04caac1616b1784f2d89c6764091b31c8d574f45d8", 15);
        Assert.True(Comparator.Matches(expected, Arr(1, 2.0, true, JSONValue.NullValue), new CompareMode.Exact()));
        Assert.False(Comparator.Matches(expected, Arr(1.5, 2, true, JSONValue.NullValue), new CompareMode.Exact()));
    }

    [Fact]
    public void DecimalsHashToTwelveSignificantDigits()
    {
        // A median stream's answers: 0.1 + 0.2 and 0.3 must hash alike, as they compare alike.
        var expected = Print("87c93a76b75c1f02367483b76c7503950b164dd9ff6155ba5d2285e43f81920a", 22);
        var actual = Arr(JSONValue.NullValue, 3.5, 0.1 + 0.2, 2, 1e-05);
        Assert.True(Comparator.Matches(expected, actual, new CompareMode.Exact()));
        Assert.False(Comparator.Matches(expected, Arr(JSONValue.NullValue, 3.25, 0.3, 2, 1e-05), new CompareMode.Exact()));
    }

    [Fact]
    public void AnOrdinaryObjectIsNotAFingerprint()
    {
        Assert.Null(Fingerprint.Of(new JSONValue.Object(new Dictionary<string, JSONValue> { ["sha256"] = "x" })));
        Assert.Null(Fingerprint.Of(Arr()));
    }
}
