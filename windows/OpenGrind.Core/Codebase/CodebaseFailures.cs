using System.Text.Json;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// Why a test failed, in words a person and a review can both use. A wrong answer is not a slow one: on 27 Nov the room showed two
/// large tests that failed on wrong answers as a time and a cross, the person took it for speed, and the review counted that
/// against them.
[JsonConverter(typeof(RawEnum<CodebaseTestFailure>))]
public enum CodebaseTestFailure
{
    Wrong, Slow, Crashed, Memory, Output, NotRun,
    /// An app task's run whose project didn't compile: every test of it counts here.
    Compile,
}

public static class CodebaseTestFailureExtensions
{
    extension(CodebaseTestFailure)
    {
        /// The failure a test's outcome is, null for one that passed (Swift's `init?(_ outcome:)`).
        public static CodebaseTestFailure? Of(CaseResult.OutcomeType outcome) => outcome switch
        {
            CaseResult.OutcomeType.Passed => null,
            CaseResult.OutcomeType.Wrong => CodebaseTestFailure.Wrong,
            CaseResult.OutcomeType.Timeout => CodebaseTestFailure.Slow,
            CaseResult.OutcomeType.Error => CodebaseTestFailure.Crashed,
            CaseResult.OutcomeType.MemoryLimit => CodebaseTestFailure.Memory,
            CaseResult.OutcomeType.OutputLimit => CodebaseTestFailure.Output,
            CaseResult.OutcomeType.NotRun => CodebaseTestFailure.NotRun,
            _ => null,
        };
    }

    extension(CodebaseTestFailure failure)
    {
        /// What one test says: "wrong answer", "too slow".
        public string Label => failure switch
        {
            CodebaseTestFailure.Wrong => "wrong answer",
            CodebaseTestFailure.Slow => "too slow",
            CodebaseTestFailure.Crashed => "crashed",
            CodebaseTestFailure.Memory => "out of memory",
            CodebaseTestFailure.Output => "printed too much",
            CodebaseTestFailure.NotRun => "didn't run",
            CodebaseTestFailure.Compile => "didn't compile",
            _ => throw new ArgumentOutOfRangeException(nameof(failure)),
        };

        internal string Phrase(int count) => failure == CodebaseTestFailure.Wrong
            ? (count == 1 ? "1 wrong answer" : $"{count} wrong answers")
            : $"{count} {failure.Label}";
    }
}

/// How many tests of a run failed, by cause. Kept on the run's work log line and in a phase's verdict; never names a test.
[JsonConverter(typeof(Coding))]
public sealed record CodebaseFailures
{
    public Dictionary<CodebaseTestFailure, int> Counts { get; private set; } = [];

    public CodebaseFailures() { }

    public CodebaseFailures(Dictionary<CodebaseTestFailure, int> counts)
    {
        Counts = counts.Where(pair => pair.Value > 0).ToDictionary();
    }

    /// The failures among `cases`. With `compileError` (an app task's run whose project didn't compile) every test that didn't
    /// run counts as not compiled.
    public CodebaseFailures(List<CaseResult> cases, bool compileError = false)
    {
        foreach (var result in cases.Where(c => !c.Passed))
        {
            if (CodebaseTestFailure.Of(result.Status) is not { } why) continue;
            if (compileError && why == CodebaseTestFailure.NotRun) why = CodebaseTestFailure.Compile;
            Counts[why] = Counts.GetValueOrDefault(why) + 1;
        }
    }

    public bool IsEmpty => Counts.Count == 0;
    public int Total => Counts.Values.Sum();

    /// "1 wrong answer, 2 too slow", in a fixed order.
    public string Text => string.Join(", ", Enum.GetValues<CodebaseTestFailure>()
        .Where(Counts.ContainsKey).Select(why => why.Phrase(Counts[why])));

    /// Value equality over the counts, as Swift's `Hashable` gives.
    public bool Equals(CodebaseFailures? other) =>
        other is not null && Counts.Count == other.Counts.Count && Counts.All(pair => other.Counts.TryGetValue(pair.Key, out var n) && n == pair.Value);

    public override int GetHashCode() => Counts.Aggregate(0, (hash, pair) => hash ^ HashCode.Combine(pair.Key, pair.Value));

    public sealed class Coding : JsonConverter<CodebaseFailures>
    {
        public override CodebaseFailures Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions o)
        {
            using var document = JsonDocument.ParseValue(ref reader);
            var c = document.RootElement;
            if (c.ValueKind != JsonValueKind.Object) throw new JsonException("failures: expected an object");
            var counts = new Dictionary<CodebaseTestFailure, int>();
            foreach (var why in Enum.GetValues<CodebaseTestFailure>())
                if (SwiftEnum.OptionalValue<int>(c, RawEnum.Of(why), o) is { } n && n > 0) counts[why] = n;
            return new CodebaseFailures(counts);
        }

        public override void Write(Utf8JsonWriter w, CodebaseFailures value, JsonSerializerOptions o)
        {
            w.WriteStartObject();
            foreach (var why in Enum.GetValues<CodebaseTestFailure>())
                if (value.Counts.TryGetValue(why, out var n)) w.WriteNumber(RawEnum.Of(why), n);
            w.WriteEndObject();
        }
    }
}
