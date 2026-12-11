using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Core;

namespace OpenGrind.App;

/// How a custom test's row reads: running, not run yet, its input to fix, no expected answer, or the outcome against the reference's.
public sealed class CustomRowState
{
    public bool IsRunning { get; }
    public string Icon { get; } = "circle";
    public SolidColorBrush Tint { get; } = Palette.Label3;
    public string Words { get; } = "not run yet";
    public SolidColorBrush WordsTint { get; } = Palette.Label3;
    public string? Problem { get; }

    public CustomRowState(CustomTestBench bench, CustomTest test)
    {
        var parsed = bench.Parsed(test);
        if (!parsed.IsValid)
        {
            Icon = "exclamationmark.triangle.fill";
            Tint = Palette.Warning;
            Words = "fix its input to run it";
            WordsTint = Palette.Warning;
            Problem = FirstProblem(parsed, bench.Fields);
        }
        else if (bench.Running.Contains(test.Id))
        {
            IsRunning = true;
            Words = "running…";
        }
        else if (bench.Results.TryGetValue(test.Id, out var result))
        {
            var ran = result.Result.Status;
            if (result.NoExpected is not null && ran == CaseResult.OutcomeType.Passed)
            {
                Icon = "minus";
                Words = "no expected answer";
            }
            else if (result.IsJudged && ran == CaseResult.OutcomeType.Passed)
            {
                Icon = "checkmark";
                Tint = Palette.Positive;
                Words = ResultsStrip.Outcome(result.Result);
            }
            else
            {
                var notRun = ran == CaseResult.OutcomeType.NotRun;
                Icon = notRun ? "minus" : "xmark";
                Tint = notRun ? Palette.Label3 : Palette.Negative;
                Words = ResultsStrip.Outcome(result.Result);
                WordsTint = notRun ? Palette.Label3 : Palette.Negative;
            }
        }
    }

    public static string? FirstProblem(CustomTests.Parsed parsed, List<CustomTests.Field> fields)
    {
        for (var index = 0; index < parsed.Errors.Count; index++)
        {
            if (parsed.Errors[index] is { } error) return index < fields.Count ? $"{fields[index].Name}: {error}" : error;
        }
        return null;
    }
}

/// The results panel's Tests tab: example chips, editable custom test chips, + copy button, and field editors.
public sealed class TestsTab : UserControl
{
    private readonly List<TestCaseInput> cases;
    private readonly CustomTestBench? bench;
    private readonly Action<CaseKey?> select;
    private readonly CaseKey? shown;
    private readonly Dictionary<CaseKey, CaseChip> chips = [];
    private Control? restore;

    public TestsTab(List<TestCaseInput> cases, CustomTestBench? bench, CaseKey? selected, Action<CaseKey?> select)
    {
        this.cases = cases;
        this.bench = bench;
        this.select = select;
        shown = Shown(selected);
        var column = new StackPanel { Spacing = 14, Margin = new Thickness(16, 14, 16, 16) };
        column.Children.Add(Chips());
        if (shown is not null && CaseFields(shown) is { } fields) column.Children.Add(fields);
        Content = column;
        Focusable = false;
    }

    private int ExampleCount => bench is null ? cases.Count : Math.Max(bench.Examples.Count, cases.Count);

    private CaseKey? Shown(CaseKey? selected) => selected switch
    {
        CaseKey.Example example when example.Index < ExampleCount => selected,
        CaseKey.Custom custom when bench?.OwnTests.Any(t => t.Id == custom.Id) == true => selected,
        _ => ExampleCount > 0 ? new CaseKey.Example(0) : bench?.OwnTests.FirstOrDefault() is { } first ? new CaseKey.Custom(first.Id) : null,
    };

    private Control Chips()
    {
        var flow = new ChipFlow(6);
        for (var index = 0; index < ExampleCount; index++)
        {
            CaseKey key = new CaseKey.Example(index);
            var chip = new CaseChip($"Case {index + 1}", null, Equals(shown, key), () => select(key), edited: bench?.Edited(index) is not null);
            chips[key] = chip;
            flow.Children.Add(chip);
        }
        if (bench is not null)
        {
            var own = bench.OwnTests;
            for (var offset = 0; offset < own.Count; offset++)
            {
                var test = own[offset];
                CaseKey key = new CaseKey.Custom(test.Id);
                var invalid = !bench.Parsed(test).IsValid;
                var chip = new CaseChip($"Case {ExampleCount + offset + 1}", invalid ? CaseChip.Mark.Unjudged : null, Equals(shown, key), () => select(key),
                    remove: () => Remove(test.Id));
                chip.Help(invalid ? "Run leaves this test out until each field reads" : "Your own test, checked against the reference solution. Not counted.");
                chips[key] = chip;
                flow.Children.Add(chip);
            }
            var plus = new PlainButton { Content = Ui.Image("plus", 10.5, Palette.Label2), Width = 26, Height = 26 };
            plus.Help("Copy this case into a test of your own");
            AutomationProperties.SetName(plus, "Add a test");
            plus.Click += (_, _) => Copy();
            flow.Children.Add(plus);
        }
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.Children.Add(flow);
        if (shown is CaseKey.Example shownExample && bench is not null)
        {
            var index = shownExample.Index;
            var icon = Ui.Image("arrow.uturn.backward", 11, Palette.AccentText);
            icon.VerticalAlignment = VerticalAlignment.Center;
            var words = Ui.Text("Restore example", 12, Palette.AccentText, FontWeight.Medium);
            words.VerticalAlignment = VerticalAlignment.Center;
            var button = new PlainButton { Content = Ui.Row(5, icon, words), VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 5, 0, 0) };
            button.Help($"Put Case {index + 1} back to the question's own example");
            button.Click += (_, _) => bench.RestoreExample(index);
            button.IsVisible = bench.Edited(index) is not null;
            restore = button;
            Grid.SetColumn(button, 1);
            row.Children.Add(button);
        }
        return row;
    }

    private Control? CaseFields(CaseKey key)
    {
        if (bench is not null)
        {
            switch (key)
            {
                case CaseKey.Example example:
                    var index = example.Index;
                    return EditableFields(bench.FieldsOfExample(index), null, $"Case {index + 1}", (field, text, _) =>
                    {
                        bench.SetExampleField(index, field, text);
                        if (bench.Edited(index) is null) return;
                        if (chips.TryGetValue(key, out var chip)) chip.Edited = true;
                        if (restore is not null) restore.IsVisible = true;
                    });
                case CaseKey.Custom custom:
                    if (bench.Tests.FirstOrDefault(t => t.Id == custom.Id) is not { } test) return null;
                    return EditableFields(test.Fields, bench.Parsed(test).Errors, $"Case {ExampleCount + bench.Number(custom.Id)}", (field, text, show) =>
                    {
                        bench.SetField(custom.Id, field, text);
                        if (bench.Tests.FirstOrDefault(t => t.Id == custom.Id) is not { } now) return;
                        var parsed = bench.Parsed(now);
                        show(parsed.Errors);
                        if (chips.TryGetValue(key, out var chip)) chip.SetMark(parsed.IsValid ? null : CaseChip.Mark.Unjudged);
                    });
                default:
                    return null;
            }
        }
        return key is CaseKey.Example shownExample && shownExample.Index < cases.Count ? ReadOnly(cases[shownExample.Index]) : null;
    }

    private Control EditableFields(List<string> values, List<string?>? errors, string label, Action<int, string, Action<List<string?>>> set)
    {
        var column = Ui.Column(6);
        var rows = new List<(ValueBox Box, TextBlock Message)>();
        void Show(List<string?> now)
        {
            for (var index = 0; index < rows.Count; index++)
            {
                var error = index < now.Count ? now[index] : null;
                rows[index].Message.Text = error ?? "";
                rows[index].Message.IsVisible = error is not null;
                rows[index].Box.Stroke = error is null ? Palette.Line2 : Palette.Faded(Palette.Warning, 0.7);
            }
        }
        var fields = bench?.Fields ?? [];
        for (var index = 0; index < fields.Count; index++)
        {
            var field = fields[index];
            column.Children.Add(new FieldName(field.Name) { Margin = new Thickness(0, index == 0 ? 0 : 6, 0, 0) });
            var prompted = new PromptedField(field.Name, "", well: false);
            var box = prompted.Box;
            box.FontFamily = Typefaces.Mono;
            box.FontSize = 12.5;
            box.TextWrapping = TextWrapping.Wrap;
            box.AcceptsReturn = false;
            box.Text = index < values.Count ? values[index] : "";
            AutomationProperties.SetName(box, $"{field.Name}, {label}");
            var valueBox = new ValueBox(prompted);
            box.GotFocus += (_, _) => { if (rows.Count > 0) valueBox.Stroke = Palette.AccentStroke; };
            var message = Ui.Text("", 11.5, Palette.Warning);
            message.TextWrapping = TextWrapping.Wrap;
            var position = index;
            box.LostFocus += (_, _) =>
            {
                var error = message.IsVisible;
                valueBox.Stroke = error ? Palette.Faded(Palette.Warning, 0.7) : Palette.Line2;
            };
            box.TextChanged += (_, _) => set(position, box.Text ?? "", Show);
            column.Children.Add(valueBox);
            column.Children.Add(message);
            rows.Add((valueBox, message));
        }
        Show(errors ?? []);
        return column;
    }

    private static Control ReadOnly(TestCaseInput input)
    {
        var column = Ui.Column(6);
        for (var index = 0; index < input.Fields.Count; index++)
        {
            var field = input.Fields[index];
            if (field.Name is { } name) column.Children.Add(new FieldName(name) { Margin = new Thickness(0, index == 0 ? 0 : 6, 0, 0) });
            var value = new SelectableTextBlock
            {
                Text = field.Value,
                FontSize = 12.5,
                Foreground = Palette.Label,
                FontFamily = Typefaces.Mono,
                TextWrapping = TextWrapping.Wrap,
            };
            column.Children.Add(new ValueBox(value));
        }
        if (input.Tables.Count > 0)
        {
            var flow = new ChipFlow(20);
            foreach (var table in input.Tables) flow.Children.Add(new ResultTableView(table.Name ?? "table", ResultTable.Plain(table), ResultsStrip.TableRows, named: true));
            column.Children.Add(flow);
        }
        return column;
    }

    private void Copy()
    {
        if (bench is null) return;
        var values = shown switch
        {
            CaseKey.Example example => bench.FieldsOfExample(example.Index),
            CaseKey.Custom custom => bench.Tests.FirstOrDefault(t => t.Id == custom.Id)?.Fields ?? [],
            _ => [],
        };
        var id = bench.Add(values);
        select(new CaseKey.Custom(id));
    }

    private void Remove(string id)
    {
        if (bench is null) return;
        var at = Math.Max(0, bench.OwnTests.FindIndex(t => t.Id == id));
        bench.Remove(id);
        var left = bench.OwnTests;
        select(left.Count == 0 ? (ExampleCount > 0 ? new CaseKey.Example(ExampleCount - 1) : null) : new CaseKey.Custom(left[Math.Min(at, left.Count - 1)].Id));
    }
}

public sealed partial record ResultTable
{
    public static ResultTable Plain(SQLRows rows) =>
        new(rows.Columns, [.. rows.Columns.Select(_ => false)], [.. rows.Rows.Select(r => new Row([.. r.Select(v => TableDiff.Cell(v, false))], RowMark.Same))]);
}
