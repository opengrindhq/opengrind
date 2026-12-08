using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace OpenGrind.Core.Tests;

/// The bundled dossiers' follow-ups carry worked examples with their answers. In the first recorded interview the interviewer made
/// up its own example for Best Time to Buy and Sell Stock's unlimited-trades follow-up, got the sums wrong, and agreed that you
/// could hold several shares at once. The builders compute the examples and check them against brute force; this reads what
/// shipped.
public partial class BundledFollowUpTests
{
    /// The catalog's question files (schema 2) as the server serves them, from the build `mac/scripts/bundle-catalog.sh` leaves in
    /// `mac/build/catalog`.
    static string Questions([CallerFilePath] string here = "") =>
        Path.Combine(Path.GetDirectoryName(here)!, "..", "..", "mac", "build", "catalog", "q");

    /// Whether `mac/scripts/bundle-catalog.sh` has been run; these tests skip, with that reason, when it hasn't.
    static bool Built => Directory.Exists(Questions());

    /// The parts of a question file these tests read.
    public sealed record Question
    {
        public sealed record InterviewPart
        {
            [JsonRequired] public List<FollowUp> FollowUps { get; set; } = [];
        }

        public sealed record TestsPart
        {
            [JsonRequired] public List<ExamplePart> Examples { get; set; } = [];
        }

        public sealed record ExamplePart
        {
            [JsonRequired] public JSONValue Args { get; set; } = null!;
            [JsonRequired] public JSONValue Expected { get; set; } = null!;
        }

        [JsonRequired] public InterviewPart Interview { get; set; } = null!;
        [JsonRequired] public TestsPart Tests { get; set; } = null!;
        [JsonIgnore] public List<FollowUp> FollowUps => Interview.FollowUps;
    }

    [JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, RespectNullableAnnotations = true, AllowTrailingCommas = true)]
    [JsonSerializable(typeof(Question))]
    internal partial class FollowUpJson : JsonSerializerContext;

    static Question Read(string id) =>
        JSONValue.Decode(FollowUpJson.Default.Question, File.ReadAllBytes(Path.Combine(Questions(), $"{id}.json")));

    [Fact]
    public void UnlimitedTradesHasTheRightNumbers()
    {
        Assert.SkipUnless(Built, "run mac/scripts/bundle-catalog.sh first");
        var d = Read("best-time-to-buy-and-sell-stock");
        var example = d.Tests.Examples.First();
        var prices = example.Args["prices"]!.ArrayValue!.Select(v => v.IntValue).OfType<long>().Select(v => (int)v).ToList();
        var rises = prices.Zip(prices.Skip(1)).Sum(p => Math.Max(0, p.Second - p.First));
        var oneTrade = example.Expected.IntValue!.Value;
        var answer = d.FollowUps[0].GoodAnswer;
        Assert.Contains("as many times as you like", d.FollowUps[0].Question);
        Assert.Contains($"On {string.Join(", ", prices)}", answer);
        Assert.Contains($"{rises} in all, against {oneTrade} for one trade", answer);
        Assert.Contains("One share is always enough", answer);
    }

    public static TheoryData<string, int[]> Variants => new()
    {
        { "best-time-to-buy-and-sell-stock", [0, 1, 2, 3] }, { "coin-change", [0, 1, 2] }, { "coin-change-ii", [0, 1, 2, 3] },
        { "kth-largest-element-in-a-stream", [0, 1] }, { "trapping-rain-water", [2, 3] },
    };

    /// Follow-ups that change the answer for a given input (a variant, a different output) carry an example; the ones about method,
    /// memory or scale needn't.
    [Theory]
    [MemberData(nameof(Variants))]
    public void VariantsCarryAWorkedExample(string id, int[] indices)
    {
        Assert.SkipUnless(Built, "run mac/scripts/bundle-catalog.sh first");
        var d = Read(id);
        foreach (var i in indices)
        {
            var answer = d.FollowUps[i].GoodAnswer;
            Assert.True(Regex.IsMatch(answer, @"(On|For|With) [^.]*\d"), $"{id} follow-up {i + 1}: {answer}");
        }
    }
}
