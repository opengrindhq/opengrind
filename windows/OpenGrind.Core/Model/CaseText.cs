namespace OpenGrind.Core;

/// A failing test as the second interviewer and the report's fact sheet read it: each value rendered and sized by its type from
/// the question's signature (`ValueShape`), within a budget, rather than JSON cut at a number of bytes. A call sequence on a class
/// shows the first call whose result differs. Built from the question's own signature, so it holds nothing of any one question;
/// a type it doesn't know is shown as plain JSON.
public sealed class CaseText
{
    /// One failing case, rendered. `Size`: how big the input is, by type; the smallest failing input is the easiest to talk about.
    public sealed record Rendered(string Input, string Expected, string Got, int Size);

    public const int InputBudget = 400;
    public const int ValueBudget = 160;

    internal abstract record Form
    {
        private Form() { }
        public sealed record Function(List<(string Name, ValueShape Shape)> Params, ValueShape Answer) : Form;
        public sealed record Calls(DesignSignature Value) : Form;
        public sealed record Plain : Form;
    }

    private readonly Form form;

    /// No signature at hand: every value plain.
    public static readonly CaseText Plain = new(new Form.Plain());

    internal CaseText(Form form) { this.form = form; }

    public CaseText(ProblemDossier dossier)
    {
        switch (dossier.Signature)
        {
            case Signature.Design design:
                form = new Form.Calls(design.Value);
                break;
            case Signature.Function function:
                var f = function.Value;
                var @params = f.Params.Select(p => (p.Name, ValueShape.Of(p.Type))).ToList();
                ValueShape answer;
                if (dossier.Sql is not null) answer = new ValueShape.Answer();
                else if (f.InPlaceArgument is { } index && index >= 0 && index < f.Params.Count) answer = ValueShape.Of(f.Params[index].Type);
                else if (f.ReturnsNode == true) answer = new ValueShape.Text();
                else answer = ValueShape.Of(f.Returns);
                // A SQL test's one argument is its dataset: the inserts, as text.
                form = new Form.Function(dossier.Sql is not null ? [("dataset", new ValueShape.Text())] : @params, answer);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(dossier));
        }
    }

    public Rendered Render(CaseResult c)
    {
        switch (form)
        {
            case Form.Calls calls:
                return CallsText(c, calls.Value);
            case Form.Function(var @params, var answer):
            {
                var share = Math.Max(40, InputBudget / Math.Max(1, c.Args.Count));
                var cut = false;
                var parts = c.Args.Select((value, i) =>
                {
                    var p = i < @params.Count ? @params[i] : ("", (ValueShape)new ValueShape.Plain("unknown"));
                    // A long name never takes the value's whole share.
                    var shown = p.Item2.Render(value, Math.Max(share / 2, share - Characters.Count(p.Item1) - 3));
                    if (shown != p.Item2.Render(value, int.MaxValue)) cut = true;
                    return p.Item1.Length == 0 ? shown : $"{p.Item1} = {shown}";
                }).ToList();
                var input = string.Join(", ", parts);
                if (Characters.Count(input) > InputBudget)
                {
                    input = ValueShape.Fit(input, InputBudget);
                    cut = true;
                }
                var size = c.Args.Select((value, i) => (i < @params.Count ? @params[i].Shape : new ValueShape.Plain("unknown")).Measure(value)).Sum();
                return new Rendered(
                    Input: WithTestID(input, c, cut), Expected: answer.Render(c.Expected, ValueBudget),
                    Got: c.Actual is { } actual ? answer.Render(actual, ValueBudget) : Error(c), Size: size);
            }
            default:
            {
                var share = Math.Max(40, InputBudget / Math.Max(1, c.Args.Count));
                var plain = new ValueShape.Plain("unknown");
                var input = c.Args.Select(a => plain.Render(a, share)).ToList();
                var joined = string.Join(", ", input);
                return new Rendered(
                    Input: WithTestID(ValueShape.Fit(joined, InputBudget), c,
                        cut: c.Args.Any(a => Characters.Count(a.CompactText) > share) || Characters.Count(joined) > InputBudget),
                    Expected: plain.Render(c.Expected, ValueBudget),
                    Got: c.Actual is { } actual ? plain.Render(actual, ValueBudget) : Error(c),
                    Size: c.Args.Sum(ValueShape.Leaves));
            }
        }
    }

    /// What the code gave instead of a value.
    internal static string Error(CaseResult c) => c.Error is { } e ? Characters.Prefix(e, 300) : "nothing";

    /// An input cut to fit names its test, where the whole of it is.
    internal static string WithTestID(string text, CaseResult c, bool cut) => cut ? text + $" (full input: test {c.TestID})" : text;

    // MARK: - Calls on a class

    /// "6 calls; call 4: take() expected 2, got 3", the calls before it in brief. The size is how many calls it takes to reach the
    /// difference. (Swift's `calls`.)
    internal static Rendered CallsText(CaseResult c, DesignSignature design)
    {
        if (c.Args.Count < 2 || c.Args[0].ArrayValue is not { } ops || c.Args[1].ArrayValue is not { } opArgs
            || c.Expected.ArrayValue is not { } expected)
        {
            return Plain.Render(c);
        }
        DesignSignature.Method? Method(int i) => ops[i].StringValue is { } name ? design.Methods.FirstOrDefault(m => m.Name == name) : null;
        string Call(int i, int budget)
        {
            var name = ops[i].StringValue ?? ops[i].CompactText;
            var @params = i == 0 ? design.Constructor : (Method(i)?.Params ?? []);
            var values = i < opArgs.Count ? (opArgs[i].ArrayValue ?? []) : [];
            var share = Math.Max(16, budget / Math.Max(1, values.Count));
            var shown = values.Select((v, k) => (k < @params.Count ? ValueShape.Of(@params[k].Type) : new ValueShape.Plain("unknown")).Render(v, share));
            return $"{name}({string.Join(", ", shown)})";
        }
        ValueShape Shape(int i) => Method(i) is { } m ? ValueShape.Of(m.Returns) : new ValueShape.Plain("unknown");

        var total = ops.Count;
        var actual = c.Actual?.ArrayValue;
        int step;
        var stoppedEarly = false;
        if (actual is not null)
        {
            var differs = Enumerable.Range(0, Math.Min(total, expected.Count)).Where(k => k >= actual.Count || !actual[k].Equals(expected[k])).ToList();
            if (differs.Count > 0)
            {
                step = differs[0];
                stoppedEarly = step >= actual.Count;
            }
            else
            {
                step = total - 1;  // no call differs: a compare that isn't exact, or a custom check
            }
        }
        else
        {
            // No result at all: nothing to compare.
            var head = $"{total} calls; stopped before any result: {Error(c)}. First call: {Call(0, 120)}";
            return new Rendered(WithTestID(ValueShape.Cut(head, InputBudget), c, cut: total > 1), "", Error(c), total);
        }
        var before = Enumerable.Range(0, step).Select(k => Call(k, 40)).ToList();
        var brief = string.Join(", ", before);
        var room = InputBudget / 2;
        var briefCut = Characters.Count(brief) > room || Enumerable.Range(0, step).Any(k => Call(k, 40) != Call(k, int.MaxValue));
        if (Characters.Count(brief) > room)
        {
            var tail = string.Join(", ", before.TakeLast(3));
            brief = $"{before.FirstOrDefault() ?? ""}, … {Math.Max(0, before.Count - 4)} more …, {tail}";
        }
        var at = Call(step, 160);
        var input = $"{total} calls; call {step + 1}: {at}";
        if (before.Count > 0) input += ", after " + brief;
        var want = step < expected.Count ? Shape(step).Render(expected[step], ValueBudget) : "nothing";
        var got = stoppedEarly
            ? $"no result: {Error(c)}"
            : (actual is not null && step < actual.Count ? Shape(step).Render(actual[step], ValueBudget) : Error(c));
        var atCut = at != Call(step, int.MaxValue);
        return new Rendered(
            WithTestID(ValueShape.Cut(input, InputBudget + 40), c, cut: briefCut || atCut || Characters.Count(input) > InputBudget + 40),
            want, got, step + 1);
    }
}
