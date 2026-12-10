using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using OpenGrind.Session;

namespace OpenGrind.App;

/// What a company's page is about to make a list of, and every sentence the sheet says about it.
public sealed record CompanyListDraft(string Company, string CompanyName, string? Family, string? Band, string Level, bool AtLevel, List<WorkKindSection> Sections, bool MakeGoal)
{
    public string Company { get; set; } = Company;
    public string CompanyName { get; set; } = CompanyName;
    public string? Family { get; set; } = Family;
    public string? Band { get; set; } = Band;
    public string Level { get; set; } = Level;
    public bool AtLevel { get; set; } = AtLevel;
    public List<WorkKindSection> Sections { get; set; } = Sections;
    public bool MakeGoal { get; set; } = MakeGoal;

    public int Total => Sections.Sum(s => s.Count);

    public string SuggestedName => AtLevel && Level.Length > 0 ? $"{CompanyName} {Level}" : CompanyName;

    public string Subtitle
    {
        get
        {
            if (Level.Length == 0) return $"Every question {CompanyName} asks, likeliest first.";
            return AtLevel ? $"Every question {CompanyName} asks at {Level}, likeliest first."
                : $"No report names {Level} yet, so this is every {CompanyName} question, at every level.";
        }
    }

    public string Name(string typed)
    {
        var name = typed.Trim();
        return name.Length == 0 ? SuggestedName : name;
    }

    public string CopyNote => ListMaking.CopyNote($"{CompanyName}'s questions");

    public static string ConfirmTitle(bool makeGoal) => makeGoal ? "Make this my goal" : "Create list";
}

/// "Create a list": a company's questions at this role and level, what goes in by kind of work, and whether it is the goal.
public sealed class CompanyListSheet : UserControl, ISheetView
{
    private readonly AppModel app;
    private readonly CompanyListDraft draft;
    private string name;
    private bool makeGoal;
    private DateTimeOffset? date;

    private readonly PromptedField field = Sheet.Plain(new PromptedField("Name", "Name"));
    private readonly TextBlock nameNote = Ui.Text(" ", 12, Palette.Label2);
    private readonly MakeGoalRow goalRow = new() { Margin = new Thickness(0, 16, 0, 0) };
    private readonly StackPanel footer = new() { Spacing = 12, Margin = new Thickness(0, 20, 0, 0) };
    private readonly ReservedSheetNote? replaces;
    private readonly OpenGrindButton confirmButton;
    private readonly TextBlock confirmWords;

    public CompanyListSheet(AppModel app, CompanyListDraft draft)
    {
        this.app = app;
        this.draft = draft;
        name = app.UniqueListName(draft.SuggestedName);
        makeGoal = draft.MakeGoal;

        var column = new StackPanel();
        column.Children.Add(Sheet.Title("Create a list"));
        var sub = Ui.Text(draft.Subtitle, 13, Palette.Label2);
        sub.TextWrapping = TextWrapping.Wrap;
        sub.Margin = new Thickness(0, 3, 0, 0);
        column.Children.Add(sub);

        nameNote.HorizontalAlignment = HorizontalAlignment.Right;
        var head = new Grid { Margin = new Thickness(0, 16, 0, 6) };
        head.Children.Add(new SectionLabel("Name") { HorizontalAlignment = HorizontalAlignment.Left });
        head.Children.Add(nameNote);
        column.Children.Add(head);
        field.Box.Text = name;
        field.Box.TextChanged += (_, _) =>
        {
            name = field.Box.Text ?? "";
            Show();
        };
        column.Children.Add(field);

        var what = new SectionLabel("What goes in") { Margin = new Thickness(0, 16, 0, 6), HorizontalAlignment = HorizontalAlignment.Left };
        column.Children.Add(what);
        column.Children.Add(Panel());

        goalRow.IsOn = makeGoal;
        goalRow.Toggled += on => { makeGoal = on; Show(); };
        goalRow.DateChanged += value => date = value;
        column.Children.Add(goalRow);

        var notes = new StackPanel { Spacing = 4 };
        if (app.Progress.Goal is not null)
        {
            replaces = new ReservedSheetNote();
            notes.Children.Add(replaces);
        }
        notes.Children.Add(new SheetNote(draft.CopyNote));
        footer.Children.Add(notes);
        var cancel = Sheet.Button("Cancel", OpenGrindButton.Kind.Secondary, Cancel);
        var confirm = Sheet.Button(CompanyListDraft.ConfirmTitle(makeGoal), OpenGrindButton.Kind.Primary, Confirm);
        confirmButton = confirm.Button;
        confirmWords = confirm.Words;
        footer.Children.Add(Sheet.ButtonRow(null, cancel.Button, confirm.Button));
        column.Children.Add(footer);

        Content = Sheet.Frame(column, 560);
        Focusable = false;
        Show();
    }

    private Border Panel()
    {
        var rows = new StackPanel();
        foreach (var section in draft.Sections)
        {
            var words = Ui.Text(section.Name, 13, Palette.Label);
            words.VerticalAlignment = VerticalAlignment.Center;
            var count = Ui.Text(section.Count.ToString("N0", CultureInfo.CurrentCulture), 12, Palette.Label, mono: true);
            count.VerticalAlignment = VerticalAlignment.Center;
            count.HorizontalAlignment = HorizontalAlignment.Right;
            var row = new Grid { Height = 28, ColumnSpacing = 8 };
            row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            Grid.SetColumn(count, 1);
            row.Children.Add(words);
            row.Children.Add(count);
            rows.Children.Add(row);
        }
        var rule = Hairline.Make();
        rule.Margin = new Thickness(0, 8, 0, 8);
        rows.Children.Add(rule);
        rows.Children.Add(Ui.Text(Format.Count(draft.Total, "question"), 13, Palette.Label, FontWeight.SemiBold));
        rows.Margin = new Thickness(14, 6, 14, 12);
        return Sheet.Well(rows);
    }

    private void Show()
    {
        nameNote.Text = ListNameWords.Note(app.IsListNameTaken(name));
        goalRow.IsOn = makeGoal;
        confirmWords.Text = CompanyListDraft.ConfirmTitle(makeGoal);
        Sheet.Enable(confirmButton, app.CanCreateList(name));
        if (replaces is not null)
        {
            var goal = app.Progress.Goal;
            var replaced = makeGoal && goal is not null ? app.GoalName(goal) : null;
            var listName = name.Trim().Length == 0 ? app.UniqueListName(draft.SuggestedName) : draft.Name(name);
            replaces.Set(replaced is null ? null : GoalWords.Replacing(replaced, listName));
        }
    }

    public void Opened() => Dispatcher.UIThread.Post(() => field.Box.Focus());

    public void Cancel() => app.ListSheet = null;

    public void Confirm()
    {
        if (!app.CanCreateList(name)) return;
        var goalWas = app.Progress.Goal?.List;
        var id = app.CreateList(draft, name, makeGoal, makeGoal ? date : null);
        app.ListSheet = null;
        app.ShowMade(id, goalWas);
    }
}
