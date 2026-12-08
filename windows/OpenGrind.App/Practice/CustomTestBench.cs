using OpenGrind.Core;

namespace OpenGrind.App;

/// The person's own tests on a coding question in Practice and the online assessment: the list, the one open in its editor, and each one's
/// result from the last Run. A test that doesn't read (`CustomTests.Parse`) is shown with its messages and left out of Run. Results are only
/// ever shown here: nothing reads them into a verdict, a count, History or a report.
public sealed class CustomTestBench : Observable
{
    public ProblemDossier Problem { get; }
    public List<CustomTests.Field> Fields { get; }
    private readonly List<CustomTest> tests;
    public IReadOnlyList<CustomTest> Tests => tests;
    private string? editing;
    /// The test open in its editor.
    public string? Editing { get => editing; private set => Set(ref editing, value); }
    /// The rows open, by id; null until the person opens or closes one, when the first failing one is open.
    public HashSet<string>? Opened { get; set; }
    /// The last run's results, by id. A test edited since has none.
    public Dictionary<string, CustomTestResult> Results { get; private set; } = [];
    /// The tests the run going now has.
    public HashSet<string> Running { get; private set; } = [];
    /// Raised for a change the panel draws again for (a test added, removed, opened, closed, run): never for a keystroke in a field,
    /// so the field being typed in stays.
    public int Version { get; private set; }
    /// Told after every change to the list or a test's text, so it is kept (`PracticeModel.ScheduleCustomTestSave`).
    public Action? OnChange { get; set; }
    /// The custom run going now, so a test can wait for it.
    public Task? RunTask { get; set; }
    private int generation;

    public CustomTestBench(ProblemDossier problem, List<CustomTest>? saved = null)
    {
        Problem = problem;
        Fields = CustomTests.Fields(problem);
        tests = [.. saved ?? []];
    }

    private void Redraw()
    {
        Version += 1;
        Changed(nameof(Version));
    }

    public CustomTests.Parsed Parsed(CustomTest test) => CustomTests.Parse(test.Fields, Problem);

    public int Number(string id) => OwnTests.FindIndex(t => t.Id == id) + 1;

    // The results panel's Tests tab

    /// Each example's input as text, a field to a text, as the Tests tab's boxes start: the question's own, before any edit.
    public List<List<string>> Examples =>
        [.. Problem.Tests.Where(t => t.Visible && t.Args.Count == Fields.Count).Select(t => t.Args.Select(CustomTests.TextOf).ToList())];

    /// The tests the person added, without the examples they edited.
    public List<CustomTest> OwnTests => [.. tests.Where(t => ExampleIndex(t.Id) is null)];

    /// An edited example is kept as a custom test with this id, so it runs against the reference solution like one, and Restore
    /// example takes it away.
    public static string ExampleID(int index) => $"{CustomTests.IdPrefix}example-{index + 1}";

    public static int? ExampleIndex(string id)
    {
        var prefix = $"{CustomTests.IdPrefix}example-";
        if (!id.StartsWith(prefix, StringComparison.Ordinal) || !int.TryParse(id[prefix.Length..], out var number) || number <= 0) return null;
        return number - 1;
    }

    /// The example's edited copy, when the person has changed it.
    public CustomTest? Edited(int example) => tests.FirstOrDefault(t => t.Id == ExampleID(example));

    /// What the example's boxes show: the edited copy, else the question's own input.
    public List<string> FieldsOfExample(int index)
    {
        if (Edited(index) is { } copy) return copy.Fields;
        var examples = Examples;
        return index >= 0 && index < examples.Count ? examples[index] : [.. Enumerable.Repeat("", Fields.Count)];
    }

    /// Typing in an example's box: the first change keeps an edited copy, and every change after it goes to the copy. Typing it back
    /// to the question's own input leaves the copy until Restore example. No redraw, so the box being typed in stays.
    public void SetExampleField(int index, int field, string text)
    {
        var id = ExampleID(index);
        if (tests.Any(t => t.Id == id))
        {
            SetField(id, field, text);
            return;
        }
        var values = new List<string>(FieldsOfExample(index));
        if (field < 0 || field >= values.Count || values[field] == text) return;
        values[field] = text;
        tests.Add(new CustomTest(id, values));
        OnChange?.Invoke();
    }

    /// Restore example: the edited copy goes, and the example is the question's own again.
    public void RestoreExample(int index) => Remove(ExampleID(index));

    /// The + chip: a new test of the person's own, a copy of the case they were looking at.
    public string Add(List<string> copying)
    {
        var test = new CustomTest(CustomTests.NextID(tests), copying.Count == Fields.Count ? copying : CustomTests.Prefill(Problem));
        tests.Add(test);
        OnChange?.Invoke();
        Redraw();
        return test.Id;
    }

    /// A new test with Example 1's input, open in its editor.
    public string Add()
    {
        var test = new CustomTest(CustomTests.NextID(tests), CustomTests.Prefill(Problem));
        tests.Add(test);
        Editing = test.Id;
        OnChange?.Invoke();
        Redraw();
        return test.Id;
    }

    public void Edit(string id)
    {
        if (!tests.Any(t => t.Id == id)) return;
        Editing = id;
        Redraw();
    }

    public void DoneEditing()
    {
        Editing = null;
        OnChange?.Invoke();
        Redraw();
    }

    public void SetField(string id, int index, string text)
    {
        var row = tests.FindIndex(t => t.Id == id);
        if (row < 0 || index < 0 || index >= tests[row].Fields.Count || tests[row].Fields[index] == text) return;
        var fields = new List<string>(tests[row].Fields) { [index] = text };
        tests[row] = tests[row] with { Fields = fields };
        Results.Remove(id);
        OnChange?.Invoke();
    }

    public void Remove(string id)
    {
        tests.RemoveAll(t => t.Id == id);
        Results.Remove(id);
        Running.Remove(id);
        if (Editing == id) Editing = null;
        Opened?.Remove(id);
        OnChange?.Invoke();
        Redraw();
    }

    /// The tests that read, with their arguments: what Run takes.
    public List<(string Id, List<JSONValue> Args)> Runnable =>
        [.. tests.Select(t => (t.Id, Parsed(t).Args)).Where(p => p.Args is not null).Select(p => (p.Id, p.Args!))];

    /// A run starts with `ids`: their earlier results go, and later ones of an older run are dropped.
    public int BeginRun(List<string> ids)
    {
        generation += 1;
        Results = [];
        Running = [.. ids];
        Opened = null;
        Redraw();
        return generation;
    }

    public void FinishRun(List<CustomTestResult> finished, int generation)
    {
        if (generation != this.generation) return;
        // A test changed or removed while it ran keeps no result.
        var current = Runnable.ToDictionary(p => p.Id, p => p.Args);
        Results = finished.Where(r => current.TryGetValue(r.Id, out var args) && args.SequenceEqual(r.Result.Args)).ToDictionary(r => r.Id);
        Running = [];
        Redraw();
    }

    public bool IsOpen(string id) => Editing == id || (Opened ?? FirstOpen).Contains(id);

    private HashSet<string> FirstOpen =>
        tests.FirstOrDefault(t => Results.TryGetValue(t.Id, out var r) && r.IsJudged && !r.Result.Passed) is { } first ? [first.Id] : [];

    public void Toggle(string id)
    {
        var set = new HashSet<string>(Opened ?? FirstOpen);
        if (!set.Remove(id)) set.Add(id);
        Opened = set;
        Redraw();
    }
}
