using System.Globalization;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media;
using OpenGrind.Session;

namespace OpenGrind.App;

/// New list: its name, which is all it needs, and any lists to start it from. Bring in another list is the same sheet with no name, for a
/// list of yours that is already there. What it says of the picks is in `Platform/ListSheetRules.cs`.
public sealed partial class CombineListsSheet : UserControl, ISheetView
{
    public abstract record Mode
    {
        public sealed record Combine : Mode;
        public sealed record AddTo(string Id) : Mode;
    }

    private const double PicksHeight = 252;

    /// A list that is part of the new list, as it is shown.
    public sealed record Pick(ListSource Source, string Name, int Count);

    private readonly AppModel app;
    private readonly Mode mode;
    private string query = "";
    private readonly List<Pick> picks = [];
    private readonly ListNameDraft draft = new();
    private bool makeGoal;
    private DateTimeOffset? date;
    /// Everything on offer, worked out when the sheet opens and when the catalog changes: typing only narrows it.
    private List<ListPickGroup> available = [];
    /// A row was picked since the last thing typed, so Return is the main button again.
    private bool rowPicked;
    /// What the picks come to, worked out when they change, not on every redraw.
    private (int Questions, int Repeats, string? Note) tally = (0, 0, null);
    /// How many of the picks' questions the list being added to already has.
    private int held;
    private bool searchHasFocus;

    private readonly SheetSearch search = new("Find a list", onCard: true);
    private readonly StackPanel rows = new() { Padding = new Thickness(8, 4, 8, 8) };
    private readonly Dictionary<ListSource, CheckLine> rowsBySource = [];
    private readonly TextBlock sums = Ui.Text(" ", 13, Palette.Label2);
    private readonly PromptedField? nameField;
    private readonly CheckLine? goalLine;
    private readonly StackPanel? dateRow;
    /// Only with a goal to lose.
    private readonly ReservedSheetNote? replaces;
    private readonly OpenGrindButton confirmButton;
    /// The list the sheet opened with is brought into view once, when its row first comes.
    private bool showsStart;

    public bool IsCard => true;

    public CombineListsSheet(AppModel app, Mode mode, bool makeGoal = false, string? start = null)
    {
        this.app = app;
        this.mode = mode;
        this.makeGoal = makeGoal;
        if (start is { } id && app.List(id) is { } view) picks.Add(new Pick(new ListSource.List(id), app.ShortName(view), app.QuestionCount(view)));
        showsStart = picks.Count != 0;

        var column = new StackPanel();
        column.Children.Add(Sheet.CardTitle(IsAdding ? "Bring in another list" : "New list"));
        if (!IsAdding)
        {
            var (field, chrome) = Sheet.NameField();
            nameField = field;
            field.Box.TextChanged += (_, _) =>
            {
                draft.Type(field.Box.Text);
                ShowName();
            };
            column.Children.Add(chrome);
        }
        column.Children.Add(PicksHead());
        search.Root.Margin = new Thickness(0, 8, 0, 0);
        column.Children.Add(search.Root);
        column.Children.Add(new Border
        {
            Height = PicksHeight, Margin = new Thickness(0, 8, 0, 0), CornerRadius = new CornerRadius(11), Background = Palette.Raised, BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1), Child = new ScrollViewer { Content = rows, HorizontalScrollMode = ScrollMode.Disabled, VerticalScrollBarVisibility = ScrollBarVisibility.Auto },
        });
        sums.LineHeight = 17;
        sums.TextWrapping = TextWrapping.Wrap;
        sums.Margin = new Thickness(0, 11, 0, 0);
        column.Children.Add(sums);

        if (!IsAdding)
        {
            goalLine = SheetCheck.Make("Make this my goal", false, () => { this.makeGoal = !this.makeGoal; ShowFooter(); });
            var dateField = new OptionalDateField(onPage: true) { Width = 150 };
            dateField.Changed += value => date = value;
            dateRow = Ui.Row(10, new SectionLabel("Interview date") { VerticalAlignment = VerticalAlignment.Center }, dateField);
            dateRow.VerticalAlignment = VerticalAlignment.Center;
            var goal = new Grid { ColumnSpacing = 10, Height = 34, Margin = new Thickness(-8, 8, 0, 0) };
            goal.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            goal.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            Grid.SetColumn(dateRow, 1);
            goal.Children.Add(goalLine);
            goal.Children.Add(dateRow);
            column.Children.Add(goal);
            if (app.Progress.Goal is not null)
            {
                replaces = new ReservedSheetNote { Margin = new Thickness(0, 4, 0, 0) };
                column.Children.Add(replaces);
            }
        }

        var (buttons, main) = Sheet.CardButtons(Cancel, IsAdding ? "Add" : "Create", Confirm);
        confirmButton = main;
        column.Children.Add(buttons);
        Content = Sheet.Frame(column, Sheet.CardWidth);
        IsTabStop = false;

        search.Box.TextChanged += (_, _) =>
        {
            query = search.Box.Text;
            rowPicked = false;
            ShowRows();
        };
        search.Box.GotFocus += (_, _) => searchHasFocus = true;
        search.Box.LostFocus += (_, _) => searchHasFocus = false;
        // Opened while the catalog was still opening, or as an update lands: the lists it offers come with it.
        WhileShown.Attach(this, app, (_, e) => { if (e.PropertyName == nameof(AppModel.CatalogRevision)) ReadChoices(); });
        ShowName();
    }

    /// "Start from other lists", and at its end that nothing here has to be picked.
    private Grid PicksHead()
    {
        var into = AddTarget is { } target ? app.List(target)?.Name ?? "your list" : null;
        var words = Ui.Text(PicksHeading(into), 13.5, Palette.Label, FontWeights.SemiBold);
        words.CharacterSpacing = Font.Tracking(-0.135, 13.5);
        words.LineHeight = 19;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        words.MaxLines = 1;
        if (into is not null) words.Help(into);
        var head = new Grid { ColumnSpacing = 10, Margin = new Thickness(0, 20, 0, 0) };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.Children.Add(words);
        if (IsAdding) return head;
        var optional = Ui.Text("Optional", 12.5, Palette.Label2);
        Grid.SetColumn(optional, 1);
        head.Children.Add(optional);
        return head;
    }

    public async void Opened()
    {
        // The name comes first and is all a list needs. With none to give, the search does.
        DispatcherQueue.TryEnqueue(() => (nameField?.Box ?? search.Box).Focus(FocusState.Programmatic));
        // Reading every list is the slow part of this sheet, so the sheet comes up first and its rows follow a frame later.
        await Task.Delay(16);
        ReadChoices();
    }

    private void ReadChoices()
    {
        available = app.ListPickGroups(AddTarget);
        ShowRows();
        UpdateTally();
    }

    private void UpdateTally()
    {
        var chosen = picks.Select(p => p.Source).ToList();
        tally = app.CombineTally(chosen, AddTarget);
        held = IsAdding && chosen.Count != 0 ? app.CombineTally(chosen).Questions - tally.Questions : 0;
        if (!IsAdding) draft.Suggest(app.UniqueListName(ListMaking.SuggestedName([.. picks.Select(p => p.Name)])));
        ShowName();
    }

    private bool IsAdding => mode is Mode.AddTo;
    private string? AddTarget => mode is Mode.AddTo add ? add.Id : null;

    // MARK: Showing

    /// The suggested name is the field's prompt and never its text, so typing a name never means clearing one first.
    private void ShowName()
    {
        if (nameField is not null) nameField.Box.PlaceholderText = draft.Prompt;
        ShowSums();
        ShowFooter();
    }

    private void ShowFooter()
    {
        if (goalLine is not null && dateRow is not null)
        {
            goalLine.IsOn = BecomesGoal;
            goalLine.IsEnabled = tally.Questions != 0;
            goalLine.Opacity = tally.Questions == 0 ? 0.5 : 1;
            // There is nothing to date until it is the goal.
            dateRow.Visibility = BecomesGoal ? Visibility.Visible : Visibility.Collapsed;
        }
        replaces?.Set(ReplacedGoal is { } goal ? GoalWords.Replacing(app.GoalName(goal), draft.Name) : null);
        Sheet.Enable(confirmButton, CanConfirm);
    }

    /// "95 questions. None appear twice.", or that the name is taken. What happens to sections, and that a copy doesn't follow its source,
    /// matter to few, so they are the line's tooltip.
    private void ShowSums()
    {
        // `available` comes with the tally: until then there is no count to say.
        var words = NameIsTaken ? (Lead: ListNameWords.Taken, Remainder: "")
            : picks.Count != 0 && available.Count == 0 ? (Lead: "", Remainder: " ")
            : TallyWords(tally.Questions, tally.Repeats, picks.Count, IsAdding, held);
        sums.Inlines.Clear();
        if (words.Lead.Length != 0) sums.Inlines.Add(new Run { Text = words.Lead + " ", FontWeight = Typefaces.Weight(FontWeights.SemiBold), Foreground = Palette.Label });
        sums.Inlines.Add(new Run { Text = words.Remainder });
        var more = new[] { tally.Note, CopyNote([.. picks.Select(p => p.Name)], IsAdding) }.OfType<string>().ToList();
        ToolTipService.SetToolTip(sums, more.Count == 0 ? null : string.Join(" ", more));
        AutomationProperties.SetHelpText(sums, string.Join(" ", more));
    }

    // MARK: Picking

    private void ShowRows()
    {
        rows.Children.Clear();
        rowsBySource.Clear();
        var shown = ListsGallery.Filtered(available, query);
        var taken = picks.Select(p => p.Source).ToHashSet();
        foreach (var group in shown)
        {
            var label = Ui.Text("", 11, Palette.Label3, FontWeights.SemiBold);
            label.CharacterSpacing = Font.Tracking(0.66, 11);
            label.LineHeight = 14.5;
            label.Margin = new Thickness(8, 12, 8, 5);
            SheetMatch.Fill(label, group.Title.ToUpperInvariant(), query);
            rows.Children.Add(label);
            foreach (var row in group.Rows)
            {
                var captured = row;
                var count = Ui.Text(row.Count.ToString("N0", CultureInfo.CurrentCulture), 12, Palette.Label3, FontWeights.Medium, mono: true);
                var line = SheetCheck.Make(row.ShownName, taken.Contains(row.Source), () => Toggle(captured), query, count);
                rowsBySource[row.Source] = line;
                rows.Children.Add(line);
            }
        }
        // An open catalog with nothing yet is the frame before the rows arrive.
        if (shown.Count == 0 && (available.Count != 0 || app.Repo is null))
        {
            var none = Ui.Text(available.Count == 0 ? "The lists appear here once the questions are ready." : "No list matches.", 13, Palette.Label2);
            none.TextWrapping = TextWrapping.Wrap;
            none.Margin = new Thickness(8, 14, 8, 14);
            rows.Children.Add(none);
        }
        if (!showsStart || !rowsBySource.TryGetValue(picks[0].Source, out var first)) return;
        showsStart = false;
        DispatcherQueue.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Low,
            () => first.StartBringIntoView(new BringIntoViewOptions { AnimationDesired = false, VerticalAlignmentRatio = 0.5 }));
    }

    /// A row picks and unpicks, and what was typed stays, so several can be picked from one search.
    private void Toggle(ListPickRow row)
    {
        rowPicked = true;
        showsStart = false;
        if (picks.RemoveAll(p => p.Source == row.Source) == 0) picks.Add(new Pick(row.Source, row.ShownName, row.Count));
        if (rowsBySource.TryGetValue(row.Source, out var line)) line.IsOn = picks.Any(p => p.Source == row.Source);
        UpdateTally();
    }

    // MARK: Confirming

    /// Ticked, and with something in it: a list of no questions can't be the goal.
    private bool BecomesGoal => makeGoal && tally.Questions > 0;

    /// The goal that goes if this is made and ticked as the goal: the new list is never the one the goal has.
    private LocalProgress.GoalType? ReplacedGoal => mode is Mode.Combine && BecomesGoal ? app.Progress.Goal : null;

    private bool NameIsTaken => !IsAdding && app.IsListNameTaken(draft.Name);

    private bool CanConfirm => IsAdding ? picks.Count != 0 && tally.Questions > 0 && !app.ProgressIsReadOnly : app.CanUseListName(draft.Name);

    public void Cancel() => app.ListSheet = null;

    public void Confirm()
    {
        if (!SheetKeys.Confirm(searchHasFocus, query, rowPicked) || !CanConfirm) return;
        var chosen = picks.Select(p => p.Source).ToList();
        var goalWas = app.Progress.Goal?.List;
        switch (mode)
        {
            case Mode.AddTo add:
                app.AddLists(chosen, add.Id);
                app.ListSheet = null;
                break;
            default:
                var made = chosen.Count == 0 ? app.CreateList(draft.Name) : app.CombineLists(chosen, draft.Name, makeGoal, date);
                if (made is null) return;
                app.ListSheet = null;
                app.ShowMade(made, goalWas);
                break;
        }
    }
}
