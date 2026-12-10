using System.ComponentModel;
using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The sheets of the list and goal flows: make a list, name one, add more lists to one of yours, and set the goal.
public abstract record ListSheet
{
    public sealed record Combine(bool MakeGoal = false, string? With = null) : ListSheet;
    public sealed record NewList(string Adding) : ListSheet;
    public sealed record Duplicate(string Id) : ListSheet;
    public sealed record Rename(string Id) : ListSheet;
    public sealed record AddTo(string Id) : ListSheet;
    public sealed record SetGoal(string? List = null, string Search = "") : ListSheet;
    public sealed record Company(CompanyListDraft Draft) : ListSheet;
}

public static class ListSheetHost
{
    private static bool running;

    public static async Task Show(AppModel app, Panel host)
    {
        if (running || app.ListSheet is not { } start) return;
        running = true;
        var page = start;
        var dialog = new SheetDialog(host);
        void Go(ListSheet next)
        {
            page = next;
            dialog.Present(ViewOf(app, next, dialog, Go));
        }
        void Changed(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != nameof(AppModel.ListSheet)) return;
            if (app.ListSheet is null) dialog.Hide();
            else if (app.ListSheet != page) Go(app.ListSheet);
        }
        Go(start);
        app.PropertyChanged += Changed;
        try { await dialog.ShowAsync(); }
        finally
        {
            app.PropertyChanged -= Changed;
            app.ListSheet = null;
            running = false;
        }
    }

    private static Control ViewOf(AppModel app, ListSheet page, SheetDialog dialog, Action<ListSheet> go) => page switch
    {
        ListSheet.SetGoal goal => new SetGoalSheet(app, goal.List, goal.Search, dialog, () => go(new ListSheet.Combine(MakeGoal: true))),
        ListSheet.Combine combine => new CombineListsSheet(app, new CombineListsSheet.Mode.Combine(), combine.MakeGoal, combine.With),
        ListSheet.NewList newList => new ListNameSheet(app, new ListNameSheet.Purpose.NewList(newList.Adding)),
        ListSheet.Duplicate duplicate => new ListNameSheet(app, new ListNameSheet.Purpose.Duplicate(duplicate.Id)),
        ListSheet.Rename rename => new ListNameSheet(app, new ListNameSheet.Purpose.Rename(rename.Id)),
        ListSheet.AddTo addTo => new CombineListsSheet(app, new CombineListsSheet.Mode.AddTo(addTo.Id)),
        ListSheet.Company company => new CompanyListSheet(app, company.Draft),
        _ => throw new ArgumentOutOfRangeException(nameof(page)),
    };
}

public sealed record ListNameDraft
{
    public string Name { get; set; } = "";
    private string autoName = "";
    private bool nameIsOwn;

    public void NameChanged() => nameIsOwn = Name.Length > 0 && Name != autoName;

    public void Suggest(string text)
    {
        autoName = text;
        if (!nameIsOwn) Name = text;
    }
}

public sealed class CombineListsSheet : UserControl, ISheetView
{
    public abstract record Mode
    {
        public sealed record Combine : Mode;
        public sealed record AddTo(string Id) : Mode;
    }

    public sealed record Pick(ListSource Source, string Name, int Count);

    private readonly AppModel app;
    private readonly Mode mode;
    private string query = "";
    private readonly List<Pick> picks = [];
    private readonly ListNameDraft draft = new();
    private bool makeGoal;
    private DateTimeOffset? date;
    private List<ListPickGroup> available = [];
    private bool rowPicked;
    private (int Questions, int Repeats, string? Note) tally = (0, 0, null);
    private bool searchHasFocus;

    private readonly SheetSearch search = new("Find a list");
    private readonly SheetLines browserLines = new();
    private readonly Dictionary<ListSource, SheetRow> rowsBySource = [];
    private readonly Grid pickedBody = new();
    private readonly StackPanel pickedRows = new();
    private readonly TextBlock pickedEmpty;
    private readonly StackPanel pickedTally = new() { Spacing = 4 };
    private readonly Border pickedTallyBox;
    private readonly StackPanel pickedBelow;
    private PromptedField? nameField;
    private TextBlock? nameNote;
    private MakeGoalRow? goalRow;
    private SheetNote? footnote;
    private OpenGrindButton confirmButton = null!;

    public CombineListsSheet(AppModel app, Mode mode, bool makeGoal = false, string? start = null)
    {
        this.app = app;
        this.mode = mode;
        this.makeGoal = makeGoal;
        if (start is { } id && app.List(id) is { } view) picks.Add(new Pick(new ListSource.List(id), app.ShortName(view), app.QuestionCount(view)));

        pickedEmpty = Ui.Text(IsAdding ? "Pick at least one list." : "Nothing picked. The list starts empty.", 12.5, Palette.Label3);
        pickedEmpty.TextAlignment = TextAlignment.Center;
        pickedEmpty.TextWrapping = TextWrapping.Wrap;
        pickedEmpty.HorizontalAlignment = HorizontalAlignment.Center;
        pickedEmpty.VerticalAlignment = VerticalAlignment.Center;
        pickedEmpty.Margin = new Thickness(14);
        pickedTallyBox = new Border { Padding = new Thickness(12, 9, 12, 9), Child = pickedTally };
        pickedBelow = new StackPanel();
        pickedBelow.Children.Add(Hairline.Make());
        pickedBelow.Children.Add(pickedTallyBox);

        var column = new StackPanel();
        column.Children.Add(Sheet.Title(IsAdding ? "Add more lists" : "New list"));
        var sub = Ui.Text(Subtitle, 13, Palette.Label2);
        sub.Margin = new Thickness(0, 3, 0, 0);
        sub.TextWrapping = TextWrapping.Wrap;
        column.Children.Add(sub);

        var panes = new Grid { ColumnSpacing = 14, Height = SheetSearch.Height + 8 + SheetLine.ListHeight, Margin = new Thickness(0, 14, 0, 0) };
        panes.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        panes.ColumnDefinitions.Add(new ColumnDefinition(272, GridUnitType.Pixel));
        var left = Ui.Column(8, search.Root, Sheet.Well(browserLines));
        panes.Children.Add(left);
        var picked = PickedColumn();
        Grid.SetColumn(picked, 1);
        panes.Children.Add(picked);
        column.Children.Add(panes);

        if (!IsAdding)
        {
            nameNote = Ui.Text(" ", 12, Palette.Label2);
            nameNote.HorizontalAlignment = HorizontalAlignment.Right;
            var head = new Grid { Margin = new Thickness(0, 16, 0, 6) };
            head.Children.Add(new SectionLabel("Name") { HorizontalAlignment = HorizontalAlignment.Left });
            head.Children.Add(nameNote);
            column.Children.Add(head);
            nameField = Sheet.Plain(new PromptedField("Name", "Name your list"));
            nameField.Box.TextChanged += (_, _) =>
            {
                draft.Name = nameField.Box.Text ?? "";
                draft.NameChanged();
                ShowName();
            };
            column.Children.Add(nameField);
            goalRow = new MakeGoalRow { Margin = new Thickness(0, 14, 0, 0) };
            goalRow.Toggled += on => { this.makeGoal = on; ShowAll(); };
            goalRow.DateChanged += value => date = value;
            column.Children.Add(goalRow);
        }

        var footer = new StackPanel { Spacing = 12, Margin = new Thickness(0, 18, 0, 0) };
        if (!IsAdding)
        {
            footnote = new SheetNote(" ", false);
            footer.Children.Add(footnote);
        }
        var cancel = Sheet.Button("Cancel", OpenGrindButton.Kind.Secondary, Cancel);
        var confirm = Sheet.Button(IsAdding ? "Add" : "Create", OpenGrindButton.Kind.Primary, Confirm);
        confirmButton = confirm.Button;
        footer.Children.Add(Sheet.ButtonRow(null, cancel.Button, confirm.Button));
        column.Children.Add(footer);

        Content = Sheet.Frame(column, 720);
        Focusable = false;

        search.Box.TextChanged += (_, _) =>
        {
            query = search.Box.Text ?? "";
            rowPicked = false;
            ShowBrowser();
            ShowFooter();
        };
        search.Box.GotFocus += (_, _) => searchHasFocus = true;
        search.Box.LostFocus += (_, _) => searchHasFocus = false;
        AttachedToVisualTree += (_, _) => app.PropertyChanged += OnApp;
        DetachedFromVisualTree += (_, _) => app.PropertyChanged -= OnApp;
        ShowAll();
    }

    private void OnApp(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppModel.CatalogRevision)) ReadChoices();
    }

    public void Opened() => Dispatcher.UIThread.Post(() =>
    {
        search.Box.Focus();
        ReadChoices();
    }, DispatcherPriority.Background);

    private void ReadChoices()
    {
        available = app.ListPickGroups(AddTarget);
        ShowBrowser();
        UpdateTally();
    }

    private void UpdateTally()
    {
        tally = app.CombineTally([.. picks.Select(p => p.Source)], AddTarget);
        if (!IsAdding) draft.Suggest(app.UniqueListName(ListMaking.SuggestedName([.. picks.Select(p => p.Name)])));
        ShowPicked();
        ShowName();
        ShowFooter();
    }

    private bool IsAdding => mode is Mode.AddTo;
    private string? AddTarget => mode is Mode.AddTo add ? add.Id : null;

    private string Subtitle => mode switch
    {
        Mode.AddTo add => AddSubtitle(app.List(add.Id)?.Name ?? "your list", app.List(add.Id) is { } view && app.QuestionCount(view) > 0),
        _ => "Pick lists to bring in, or create it empty and add questions later.",
    };

    public static string AddSubtitle(string into, bool hasQuestions) =>
        $"Questions from these are copied into {into}." + (hasQuestions ? " Ones already there stay as they are." : "");

    private void ShowAll()
    {
        ShowBrowser();
        ShowPicked();
        ShowName();
        ShowFooter();
    }

    private void ShowName()
    {
        if (nameField is null) return;
        if (nameField.Box.Text != draft.Name) nameField.Box.Text = draft.Name;
        if (nameNote is not null) nameNote.Text = ListNameWords.Note(NameIsTaken);
        ShowFooter();
    }

    private void ShowFooter()
    {
        if (goalRow is not null)
        {
            goalRow.IsOn = BecomesGoal;
            goalRow.IsEnabled = tally.Questions != 0;
            goalRow.Opacity = tally.Questions == 0 ? 0.5 : 1;
        }
        footnote?.Set(Footnote ?? " ", ReplacedGoal is not null);
        Sheet.Enable(confirmButton, CanConfirm);
    }

    private void ShowBrowser()
    {
        var rows = browserLines.Rows;
        rows.Children.Clear();
        rowsBySource.Clear();
        var shown = ListsGallery.Filtered(available, query);
        var taken = picks.Select(p => p.Source).ToHashSet();
        foreach (var group in shown)
        {
            rows.Children.Add(new SheetHeading(group.Title, query));
            foreach (var row in group.Rows)
            {
                var captured = row;
                var line = new SheetRow(row.ShownName, null, row.Count, taken.Contains(row.Source), query, () => Toggle(captured));
                rowsBySource[row.Source] = line;
                rows.Children.Add(line);
            }
        }
        if (shown.Count == 0 && (available.Count != 0 || app.Repo is null)) rows.Children.Add(new SheetNoRows(available.Count == 0, query));
    }

    private void Toggle(ListPickRow row)
    {
        rowPicked = true;
        if (picks.RemoveAll(p => p.Source == row.Source) == 0) picks.Add(new Pick(row.Source, row.ShownName, row.Count));
        if (rowsBySource.TryGetValue(row.Source, out var line)) line.Selected = picks.Any(p => p.Source == row.Source);
        UpdateTally();
    }

    private Border PickedColumn()
    {
        var scroller = new ScrollViewer { Content = pickedRows, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        pickedBody.Children.Add(scroller);
        pickedBody.Children.Add(pickedEmpty);
        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
        grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        grid.Children.Add(pickedBody);
        Grid.SetRow(pickedBelow, 1);
        grid.Children.Add(pickedBelow);
        return Sheet.Well(grid);
    }

    private void ShowPicked()
    {
        pickedRows.Children.Clear();
        for (var index = 0; index < picks.Count; index++)
        {
            var pick = picks[index];
            var name = Ui.Text(pick.Name, 13, Palette.Label, FontWeight.SemiBold);
            name.MaxLines = 1;
            name.TextTrimming = TextTrimming.CharacterEllipsis;
            name.VerticalAlignment = VerticalAlignment.Center;
            name.Help(pick.Name);
            var count = Ui.Text(pick.Count.ToString("N0", CultureInfo.CurrentCulture), 12, Palette.Label2, mono: true);
            count.VerticalAlignment = VerticalAlignment.Center;
            var cross = Ui.Image("xmark", 9.5, Palette.Label3);
            cross.FontWeight = FontWeight.Bold;
            var remove = new PlainButton { Width = 22, Height = 22, Focusable = false, VerticalAlignment = VerticalAlignment.Center, Content = new Border { Background = Brushes.Transparent, Child = cross } };
            AutomationProperties.SetName(remove, $"Remove {pick.Name}");
            var captured = pick;
            remove.Click += (_, _) =>
            {
                picks.RemoveAll(p => p.Source == captured.Source);
                if (rowsBySource.TryGetValue(captured.Source, out var line)) line.Selected = false;
                UpdateTally();
            };
            var row = new Grid { Height = 36, ColumnSpacing = 8, Margin = new Thickness(12, 0, 6, 0) };
            row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            Grid.SetColumn(count, 1);
            Grid.SetColumn(remove, 2);
            row.Children.Add(name);
            row.Children.Add(count);
            row.Children.Add(remove);
            pickedRows.Children.Add(row);
            if (index < picks.Count - 1) pickedRows.Children.Add(Hairline.Make());
        }
        pickedEmpty.IsVisible = picks.Count == 0;

        pickedTally.Children.Clear();
        var words = picks.Count != 0 && available.Count != 0 ? TallyWords(tally.Questions, tally.Repeats, picks.Count, IsAdding) : null;
        var show = picks.Count != 0 && available.Count != 0 && (words is not null || tally.Note is not null);
        if (show)
        {
            if (words is { } w) pickedTally.Children.Add(TallyLine(w));
            if (tally.Note is { } note)
            {
                var text = Ui.Text(note, 12, Palette.Label3);
                text.TextWrapping = TextWrapping.Wrap;
                pickedTally.Children.Add(text);
            }
        }
        pickedBelow.IsVisible = show;
    }

    private static TextBlock TallyLine((string Lead, string? Remainder) words)
    {
        var text = Ui.Text("", 12.5, Palette.Label2);
        text.TextWrapping = TextWrapping.Wrap;
        text.Inlines?.Add(new Run(words.Lead + " ") { FontWeight = Typefaces.Weight(FontWeight.SemiBold), Foreground = Palette.Label });
        text.Inlines?.Add(new Run(words.Remainder ?? ""));
        return text;
    }

    public static (string Lead, string? Remainder)? TallyWords(int questions, int repeats, int picks, bool adding)
    {
        if (adding && questions == 0) return ("Nothing new to add.", "Your list already has these.");
        if (picks <= 1 && repeats == 0) return null;
        var lead = Format.Count(questions, "question") + (adding ? " to add." : ".");
        if (adding) return (lead, null);
        return (lead, repeats > 0 ? $"{Format.Count(repeats, "repeat")}, each kept once." : "None appear twice.");
    }

    public static string? CopyNote(List<string> picks, bool adding)
    {
        if (adding || picks.Count == 0) return null;
        return ListMaking.CopyNote(picks.Count == 1 ? picks[0] : "these lists");
    }

    private bool BecomesGoal => makeGoal && tally.Questions > 0;
    private LocalProgress.GoalType? ReplacedGoal => mode is Mode.Combine && BecomesGoal ? app.Progress.Goal : null;
    private string? Footnote => ReplacedGoal is { } goal ? GoalWords.Replacing(app.GoalName(goal), draft.Name) : CopyNote([.. picks.Select(p => p.Name)], IsAdding);
    private bool NameIsTaken => app.IsListNameTaken(draft.Name);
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

public sealed class SetGoalSheet : UserControl, ISheetView
{
    private readonly AppModel app;
    private readonly Action combine;
    private readonly SheetDialog host;
    private readonly string? preselected;
    private string query;
    private readonly GoalDraft draft;
    private List<ListPickGroup> available = [];
    private bool rowPicked;
    private bool isLoaded;
    private bool searchHasFocus;
    private bool wasTyping;

    private readonly TextBlock title;
    private readonly TextBlock question;
    private readonly SheetSearch search = new("Find a list or a company");
    private readonly SheetLines lines = new();
    private readonly Dictionary<string, SheetRow> rowsByList = [];
    private readonly PromptedField nameField = Sheet.Plain(new PromptedField("Name", "Pick a list first"));
    private readonly OptionalDateField dateField = new();
    private readonly Grid fields = new() { ColumnSpacing = 14, Margin = new Thickness(0, 16, 0, 0) };
    private readonly StackPanel footer = new() { Spacing = 12 };
    private readonly ReservedSheetNote note = new();
    private readonly OpenGrindButton clearButton;
    private readonly OpenGrindButton confirmButton;
    private readonly TextBlock confirmWords;

    internal SetGoalSheet(AppModel app, string? preselected, string search, SheetDialog host, Action combine)
    {
        this.app = app;
        this.host = host;
        this.combine = combine;
        this.preselected = preselected;
        query = search;
        draft = new GoalDraft(app, preselected);

        title = Sheet.Title("");
        question = Ui.Text("", 13, Palette.Label, FontWeight.SemiBold);
        question.Margin = new Thickness(0, 16, 0, 0);
        question.TextWrapping = TextWrapping.Wrap;
        this.search.Root.Margin = new Thickness(0, 9, 0, 0);
        this.search.Box.Text = search;

        var chooser = Chooser();
        chooser.Margin = new Thickness(0, 8, 0, 0);

        fields.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        fields.ColumnDefinitions.Add(new ColumnDefinition(190, GridUnitType.Pixel));
        var nameColumn = Ui.Column(6, new SectionLabel("Name"), nameField);
        var dateColumn = Ui.Column(6, new SectionLabel("Interview date"), dateField);
        Grid.SetColumn(dateColumn, 1);
        fields.Children.Add(nameColumn);
        fields.Children.Add(dateColumn);

        var clear = Sheet.Button("Clear goal", OpenGrindButton.Kind.Ghost, AskToClear);
        clearButton = clear.Button;
        clearButton.Margin = new Thickness(-OpenGrindButton.Inset(OpenGrindButton.Size.Regular), 0, 0, 0);
        var cancel = Sheet.Button("Cancel", OpenGrindButton.Kind.Secondary, Cancel);
        var confirm = Sheet.Button("Make this my goal", OpenGrindButton.Kind.Primary, Confirm);
        confirmButton = confirm.Button;
        confirmWords = confirm.Words;
        footer.Children.Add(note);
        footer.Children.Add(Sheet.ButtonRow(clearButton, cancel.Button, confirmButton));

        var column = new StackPanel();
        column.Children.Add(title);
        column.Children.Add(question);
        column.Children.Add(this.search.Root);
        column.Children.Add(chooser);
        column.Children.Add(fields);
        column.Children.Add(footer);
        Content = Sheet.Frame(column, 560);
        Focusable = false;

        nameField.Box.TextChanged += (_, _) =>
        {
            draft.Name = nameField.Box.Text ?? "";
            draft.NameChanged();
            ShowFooter();
        };
        dateField.Changed += value => { draft.Date = value; ShowFooter(); };
        this.search.Box.TextChanged += (_, _) =>
        {
            query = this.search.Box.Text ?? "";
            rowPicked = false;
            var typing = Typing;
            ShowChoices();
            if (wasTyping && !typing) ScrollToChosen();
            wasTyping = typing;
        };
        this.search.Box.GotFocus += (_, _) => searchHasFocus = true;
        this.search.Box.LostFocus += (_, _) => searchHasFocus = false;
        AttachedToVisualTree += (_, _) => app.PropertyChanged += OnApp;
        DetachedFromVisualTree += (_, _) => app.PropertyChanged -= OnApp;
        wasTyping = Typing;
        ShowChoices();
        ShowFields();
        ShowFooter();
    }

    private bool Typing => query.Trim().Length != 0;

    private void OnApp(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppModel.CatalogRevision)) LoadChoices();
        else if (e.PropertyName == nameof(AppModel.Progress)) { ShowFields(); ShowFooter(); }
    }

    public void Opened() => Dispatcher.UIThread.Post(() =>
    {
        search.Box.Focus();
        LoadChoices();
    }, DispatcherPriority.Background);

    private void LoadChoices()
    {
        var groups = ListsGallery.PickGroups(app.AllLists, [], app.Repo?.Categories() ?? [], app.Category, app.QuestionCount, keeping: app.Progress.Goal?.List);
        if (preselected is { } start && app.List(start) is { } view && app.CanBeGoal(view) && !groups.Any(g => g.Rows.Any(r => r.ListID == start)))
        {
            var row = new ListPickRow(new ListSource.List(start), view.Name, view.Name, app.QuestionCount(view));
            groups.Insert(0, new ListPickGroup(ListGroup.Category("opened"), app.ListLabel(view), [row]));
        }
        available = groups;
        isLoaded = true;
        ShowChoices();
        ScrollToChosen();
    }

    private List<CompanyBrowse.Entry> Companies => isLoaded ? CompanyBrowse.Search(app.CompaniesWithQuestions, query) : [];

    private Border Chooser()
    {
        var column = new StackPanel();
        column.Children.Add(lines);
        var rule = Hairline.Make();
        rule.Margin = new Thickness(13, 0, 13, 0);
        column.Children.Add(rule);
        var plus = Ui.Image("plus", 12, Palette.AccentText);
        plus.HorizontalAlignment = HorizontalAlignment.Left;
        var words = Ui.Text("Combine several lists…", 13, Palette.AccentText);
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { Height = SheetLine.Height, ColumnSpacing = 10, Margin = new Thickness(9, 0, 9, 0), Background = Brushes.Transparent };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        Grid.SetColumn(words, 1);
        row.Children.Add(plus);
        row.Children.Add(words);
        var button = new PlainButton { Content = row, Margin = new Thickness(4), Focusable = false };
        button.Click += (_, _) => combine();
        AutomationProperties.SetName(button, "Combine several lists");
        column.Children.Add(button);
        return Sheet.Well(column);
    }

    private void ShowChoices()
    {
        var rows = lines.Rows;
        rows.Children.Clear();
        rowsByList.Clear();
        var groups = ListsGallery.Filtered(available, query);
        var companies = Companies;
        foreach (var group in groups)
        {
            rows.Children.Add(new SheetHeading(group.Title, query));
            foreach (var row in group.Rows)
            {
                var captured = row;
                var line = new SheetRow(row.ShownName, app.Progress.Goal?.List == row.ListID ? "Your goal" : null, row.Count, draft.Chosen == row.ListID, query, () => Choose(captured));
                if (row.ListID is { } id) rowsByList[id] = line;
                rows.Children.Add(line);
            }
        }
        if (companies.Count != 0)
        {
            rows.Children.Add(new SheetHeading("Companies", ""));
            foreach (var company in companies)
            {
                var captured = company;
                rows.Children.Add(new CompanyChoiceRow(company.Name, query, () => OpenCompany(captured)));
            }
        }
        if (isLoaded && groups.Count == 0 && companies.Count == 0) rows.Children.Add(new SheetNoRows(available.Count == 0, query));
    }

    private void ScrollToChosen()
    {
        if (draft.Chosen is not { } chosen) return;
        Dispatcher.UIThread.Post(() =>
        {
            if (rowsByList.TryGetValue(chosen, out var row)) row.BringIntoView();
        }, DispatcherPriority.Background);
    }

    private void OpenCompany(CompanyBrowse.Entry company)
    {
        app.ListSheet = null;
        app.OpenCompany(company.Id);
    }

    private void Choose(ListPickRow row)
    {
        if (row.ListID is not { } id) return;
        rowPicked = true;
        var current = app.Progress.Goal is { } goal ? (Goal: goal, Name: app.GoalName(goal)) : ((LocalProgress.GoalType Goal, string Name)?)null;
        draft.Choose(id, row.ShownName, current);
        foreach (var (listID, line) in rowsByList) line.Selected = listID == draft.Chosen;
        ShowFields();
        ShowFooter();
    }

    private void ShowFields()
    {
        title.Text = GoalWords.SheetTitle(app.Progress.Goal is not null);
        question.Text = GoalWords.SheetQuestion(app.IsChangingGoal(preselected), app.GivesGoalItsFirstList(preselected));
        nameField.Box.Watermark = draft.Chosen is null ? "Pick a list first" : "Name";
        if (nameField.Box.Text != draft.Name) nameField.Box.Text = draft.Name;
        dateField.Date = draft.Date;
        fields.Opacity = draft.Chosen is null ? 0.5 : 1;
        fields.IsHitTestVisible = draft.Chosen is not null;
        nameField.Box.IsEnabled = draft.Chosen is not null;
        dateField.IsEnabled = draft.Chosen is not null;
    }

    private void ShowFooter()
    {
        var canAppear = app.GoalNoteCanAppear(preselected);
        note.IsVisible = canAppear;
        if (canAppear) note.Set(app.GoalNote(preselected, draft.Chosen, draft.Name));
        footer.Margin = new Thickness(0, canAppear ? 14 : 20, 0, 0);
        clearButton.IsVisible = app.GoalCanBeCleared;
        Sheet.Enable(clearButton, !app.ProgressIsReadOnly);
        confirmWords.Text = GoalWords.SheetConfirm(draft.Chosen is not null && draft.Chosen == app.Progress.Goal?.List);
        Sheet.Enable(confirmButton, !(draft.Chosen is null || draft.Name.Trim().Length == 0 || app.ProgressIsReadOnly));
    }

    public void Cancel() => app.ListSheet = null;

    private void AskToClear()
    {
        var goal = app.Progress.Goal;
        host.Present(new ConfirmPanel(
            ClearGoalWords.Title(goal is null ? null : app.GoalName(goal)), ClearGoalWords.Message(goal?.Date is not null), "Clear goal",
            () =>
            {
                app.ClearGoal();
                app.ListSheet = null;
            },
            () => host.Present(this)));
    }

    public void Confirm()
    {
        if (!SheetKeys.Confirm(searchHasFocus, query, rowPicked) || !confirmButton.IsEnabled) return;
        if (draft.Chosen is not { } chosen) return;
        var old = app.Progress.Goal?.List;
        app.SetGoalOn(chosen, draft.Name, draft.Date, app.GivesGoalItsFirstList(preselected));
        app.ListSheet = null;
        app.ShowGoalPage(old);
    }
}

public sealed record GoalDraft
{
    public string? Chosen { get; private set; }
    public string Name { get; set; } = "";
    private DateTimeOffset? date;
    public DateTimeOffset? Date { get => date; set { date = value; dateTouched = true; } }
    private bool dateTouched;
    private string autoName = "";
    private bool nameIsOwn;

    public GoalDraft((string Id, string Name)? start, (LocalProgress.GoalType Goal, string Name)? editing)
    {
        Chosen = start?.Id;
        autoName = start?.Name ?? "";
        Name = editing?.Name ?? start?.Name ?? "";
        date = editing?.Goal.Date;
        if (editing is { } e) nameIsOwn = e.Goal.Title.Length > 0 && e.Name != start?.Name;
    }

    public GoalDraft(AppModel app, string? openedOn) : this(StartOf(app, openedOn), EditingOf(app, openedOn)) { }

    private static (string Id, string Name)? StartOf(AppModel app, string? openedOn) =>
        openedOn is { } id && app.List(id) is { } view && app.CanBeGoal(view) ? (view.Id, app.ShortName(view)) : null;

    private static (LocalProgress.GoalType Goal, string Name)? EditingOf(AppModel app, string? openedOn) =>
        app.Progress.Goal is { } goal && goal.List == openedOn ? (goal, app.GoalName(goal)) : null;

    public void NameChanged() => nameIsOwn = Name.Length > 0 && Name != autoName;

    public void Choose(string id, string listName, (LocalProgress.GoalType Goal, string Name)? current)
    {
        Chosen = id;
        if (current is { } own && own.Goal.List == id)
        {
            if (!nameIsOwn)
            {
                autoName = listName;
                Name = own.Name;
                nameIsOwn = own.Goal.Title.Length > 0 && own.Name != listName;
            }
            if (Date is null && !dateTouched) Date = own.Goal.Date;
        }
        else if (!nameIsOwn)
        {
            autoName = listName;
            Name = listName;
        }
    }
}

public static class GoalWords
{
    public static string Replacing(string name, string? @new = null)
    {
        var same = @new is not null && ListMaking.SameName(@new, name);
        return same ? "This replaces your current goal. Your progress stays." : $"This replaces {name} as your goal. Your progress stays.";
    }

    public static string Moving(string name, string list, string? leaving) =>
        $"{name} moves to {list}" + (leaving is null ? "" : $" and is no longer tied to {leaving}") + ". Your progress stays.";

    public static string SheetTitle(bool hasGoal) => hasGoal ? "Change goal" : "Set a goal";

    public static string SheetQuestion(bool changing, bool needsList)
    {
        if (needsList) return "Choose a list for this goal.";
        return changing ? "Choose another list, or change the name or date." : "What are you preparing for?";
    }

    public static string SheetConfirm(bool editing) => editing ? "Save" : "Make this my goal";
}

public static class ClearGoalWords
{
    public static string Title(string? goal) => goal is null ? "Clear your goal?" : $"Clear {goal} as your goal?";

    public static string Message(bool hasDate) =>
        "You can't undo this. " + (hasDate ? "Its interview date goes too. " : "") + "Your lists and progress stay.";
}

public sealed class SheetNote : UserControl
{
    private readonly TextBlock words;
    private readonly TextBlock flag = Ui.Image("flag.fill", 10.5, Palette.AccentText);

    public SheetNote(string text, bool replacesGoal = false)
    {
        words = Ui.Text("", 12, Palette.Label3);
        words.TextWrapping = TextWrapping.Wrap;
        flag.VerticalAlignment = VerticalAlignment.Top;
        flag.Margin = new Thickness(0, 2, 0, 0);
        var row = new Grid { ColumnSpacing = 6 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        Grid.SetColumn(words, 1);
        row.Children.Add(flag);
        row.Children.Add(words);
        Content = row;
        Focusable = false;
        HorizontalAlignment = HorizontalAlignment.Stretch;
        Set(text, replacesGoal);
    }

    public void Set(string text, bool replacesGoal)
    {
        words.Text = text;
        Font.Ui(words, 12, replacesGoal ? FontWeight.Medium : FontWeight.Normal);
        words.Foreground = replacesGoal ? Palette.Label : Palette.Label3;
        flag.IsVisible = replacesGoal;
    }
}

public sealed class ReservedSheetNote : UserControl
{
    private readonly SheetNote note = new(" ", true);

    public ReservedSheetNote(string? text = null)
    {
        var held = Ui.Text(" ", 12, Palette.Label, FontWeight.Medium);
        held.Opacity = 0;
        var grid = new Grid();
        grid.Children.Add(held);
        grid.Children.Add(note);
        Content = grid;
        Focusable = false;
        HorizontalAlignment = HorizontalAlignment.Stretch;
        Set(text);
    }

    public void Set(string? text)
    {
        note.IsVisible = text is not null;
        if (text is not null) note.Set(text, true);
    }
}

public static class ListNameWords
{
    public const string Taken = "Another list has this name.";
    public static string Note(bool isTaken) => isTaken ? Taken : " ";
}

public static class DeleteListWords
{
    public static string Message(bool isGoal)
    {
        const string stays = "The questions stay in Explore and your progress on them stays.";
        return isGoal ? "This list is your goal. Deleting it clears your goal. " + stays : stays;
    }
}

public static class SheetKeys
{
    public static bool Confirm(bool searchHasFocus, string query, bool rowPicked) =>
        !(searchHasFocus && !rowPicked && query.Trim().Length != 0);
}

public static class SheetLine
{
    public const double Height = 32;
    public const int Shown = 7;
    public const double MoreBelowHeight = 20;
    public static double ListHeight => Height * Shown + MoreBelowHeight;
    public static bool HasMoreBelow(double content, double visibleBottom) => content - visibleBottom > 1;
}

internal static class Sheet
{
    public static readonly IBrush Clear = Brushes.Transparent;

    public static Border Frame(Control content, double width) => new()
    {
        Width = width,
        Padding = new Thickness(24, 22, 24, 20),
        CornerRadius = new CornerRadius(12),
        Child = content,
    };

    public static PromptedField Plain(PromptedField field) => field;

    public static void Enable(OpenGrindButton button, bool on)
    {
        button.IsEnabled = on;
        button.Opacity = on ? 1 : 0.45;
    }

    public static TextBlock Title(string text)
    {
        var block = Ui.Text(text, 18, Palette.Label, FontWeight.Bold);
        block.LetterSpacing = Font.Tracking(-0.3, 18);
        return block;
    }

    public static Border Well(Control content) => new()
    {
        Background = Palette.Sunken,
        BorderBrush = Palette.Line,
        BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(10),
        Child = content,
    };

    public static (OpenGrindButton Button, TextBlock Words) Button(string title, OpenGrindButton.Kind kind, Action action)
    {
        var words = OpenGrindButton.Words(title, kind);
        var button = new OpenGrindButton(words, kind);
        button.Click += (_, _) => action();
        return (button, words);
    }

    public static Grid ButtonRow(Control? leading, Control cancel, Control main)
    {
        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        if (leading is not null) row.Children.Add(leading);
        Grid.SetColumn(cancel, 2);
        Grid.SetColumn(main, 3);
        row.Children.Add(cancel);
        row.Children.Add(main);
        return row;
    }
}

internal sealed class SheetLines : UserControl
{
    public StackPanel Rows { get; } = new() { Margin = new Thickness(4, 0, 4, 0) };
    private readonly ScrollViewer scroller;
    private readonly Grid more;

    public SheetLines()
    {
        scroller = new ScrollViewer { Content = Rows, Height = SheetLine.Height * SheetLine.Shown, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var chevron = Ui.Image("chevron.down", 9, Palette.Label3);
        chevron.FontWeight = FontWeight.Bold;
        var words = Ui.Text("More below", 11.5, Palette.Label3);
        more = new Grid { Height = SheetLine.MoreBelowHeight, Opacity = 0 };
        var row = Ui.Row(5, chevron, words);
        row.HorizontalAlignment = HorizontalAlignment.Center;
        row.VerticalAlignment = VerticalAlignment.Center;
        more.Children.Add(row);
        Content = Ui.Column(0, scroller, more);
        Focusable = false;
        scroller.ScrollChanged += (_, _) => Update();
        scroller.SizeChanged += (_, _) => Update();
        Rows.SizeChanged += (_, _) => Update();
    }

    private void Update() => more.Opacity = SheetLine.HasMoreBelow(scroller.Extent.Height, scroller.Offset.Y + scroller.Viewport.Height) ? 1 : 0;
}

internal sealed class SheetNoRows : UserControl
{
    public SheetNoRows(bool waiting, string query)
    {
        var words = Ui.Text(waiting ? "The lists appear here once the questions are ready." : $"Nothing matches \u201c{query}\u201d.", 12.5, Palette.Label3);
        words.TextWrapping = TextWrapping.Wrap;
        words.Margin = new Thickness(12);
        Content = words;
        Focusable = false;
    }
}

internal sealed class SheetHeading : UserControl
{
    public SheetHeading(string title, string highlight)
    {
        var label = Ui.Text("", 10, Palette.Label3, FontWeight.SemiBold);
        label.LetterSpacing = Font.Tracking(0.8, 10);
        label.VerticalAlignment = VerticalAlignment.Bottom;
        SheetMatch.Fill(label, title.ToUpperInvariant(), highlight);
        Content = new Border { Height = SheetLine.Height, Padding = new Thickness(9, 0, 9, 4), Child = label };
        Focusable = false;
    }
}

internal sealed class SheetSearch
{
    public const double Height = 32;
    public PromptedField Field { get; }
    public TextBox Box => Field.Box;
    public Control Root { get; }

    public SheetSearch(string prompt)
    {
        Field = Sheet.Plain(new PromptedField(prompt, prompt, well: false));
        var glass = Ui.Image("magnifyingglass", 12.5, Palette.Label3);
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        Grid.SetColumn(Field, 1);
        row.Children.Add(glass);
        row.Children.Add(Field);
        Root = new FieldChrome(row, Height);
    }
}

internal sealed class SheetRow : PlainButton
{
    private readonly Border face;
    private readonly TextBlock check;
    private readonly TextBlock name;
    private readonly TextBlock count;
    private bool selected, hovering;

    public SheetRow(string title, string? tag, int count, bool selected, string highlight, Action action)
    {
        this.selected = selected;
        check = Ui.Image("checkmark", 10.5, Palette.AccentText);
        check.FontWeight = FontWeight.Bold;
        check.HorizontalAlignment = HorizontalAlignment.Left;
        name = Ui.Text("", 13, Palette.Label);
        name.MaxLines = 1;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        name.VerticalAlignment = VerticalAlignment.Center;
        SheetMatch.Fill(name, title, highlight);
        name.Help(title);
        this.count = Ui.Text(count.ToString("N0", CultureInfo.CurrentCulture), 11.5, Palette.Label3, mono: true);
        this.count.Width = 40;
        this.count.TextAlignment = TextAlignment.Right;
        this.count.VerticalAlignment = VerticalAlignment.Center;
        var row = new Grid { ColumnSpacing = 10, Height = SheetLine.Height, Margin = new Thickness(9, 0, 9, 0) };
        row.ColumnDefinitions.Add(new ColumnDefinition(14, GridUnitType.Pixel));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(name, 1);
        Grid.SetColumn(this.count, 3);
        row.Children.Add(check);
        row.Children.Add(name);
        if (tag is not null)
        {
            var chip = new Tag(tag) { VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(chip, 2);
            row.Children.Add(chip);
        }
        row.Children.Add(this.count);
        face = new Border { CornerRadius = new CornerRadius(6), Child = row, Background = Sheet.Clear };
        Content = face;
        Focusable = false;
        Click += (_, _) => action();
        AutomationProperties.SetName(this, title);
        Hover.Track(this, (h, _) => { hovering = h; Paint(); });
        Paint();
    }

    public bool Selected
    {
        get => selected;
        set { selected = value; Paint(); }
    }

    private void Paint()
    {
        check.Opacity = selected ? 1 : 0;
        name.FontWeight = Typefaces.Weight(selected ? FontWeight.SemiBold : FontWeight.Normal);
        count.Foreground = selected ? Palette.Label2 : Palette.Label3;
        face.Background = selected ? Palette.AccentTint : hovering ? Palette.Fill : Sheet.Clear;
    }
}

internal sealed class CompanyChoiceRow : PlainButton
{
    public CompanyChoiceRow(string name, string highlight, Action action)
    {
        var tile = new SheetCompanyTile(name, 18);
        var words = Ui.Text("", 13, Palette.Label);
        words.MaxLines = 1;
        words.TextTrimming = TextTrimming.CharacterEllipsis;
        words.VerticalAlignment = VerticalAlignment.Center;
        SheetMatch.Fill(words, name, highlight);
        words.Help(name);
        var open = Ui.Text("Open its questions", 12, Palette.Label3);
        open.VerticalAlignment = VerticalAlignment.Center;
        var chevron = Ui.Image("chevron.right", 10, Palette.Label3);
        chevron.FontWeight = FontWeight.Bold;
        var row = new Grid { ColumnSpacing = 10, Height = SheetLine.Height, Margin = new Thickness(9, 0, 9, 0) };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(words, 1);
        Grid.SetColumn(open, 2);
        Grid.SetColumn(chevron, 3);
        row.Children.Add(tile);
        row.Children.Add(words);
        row.Children.Add(open);
        row.Children.Add(chevron);
        var face = new Border { CornerRadius = new CornerRadius(6), Child = row, Background = Sheet.Clear };
        Content = face;
        Focusable = false;
        Click += (_, _) => action();
        AutomationProperties.SetName(this, $"{name}, open its questions");
        Hover.Track(this, (h, _) => face.Background = h ? Palette.Fill : Sheet.Clear);
    }
}

internal sealed class SheetCompanyTile : UserControl
{
    public SheetCompanyTile(string name, double size)
    {
        var letter = name.Length == 0 ? "?" : new StringInfo(name).SubstringByTextElements(0, 1).ToUpperInvariant();
        var words = Ui.Text(letter, size * 0.46, Palette.Label2, FontWeight.Bold);
        words.HorizontalAlignment = HorizontalAlignment.Center;
        words.VerticalAlignment = VerticalAlignment.Center;
        Content = new Border
        {
            Width = size,
            Height = size,
            CornerRadius = new CornerRadius(size * 0.27),
            Background = Palette.Raised2,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = words,
        };
        Focusable = false;
    }
}

public static class SheetMatch
{
    public static void Fill(TextBlock block, string title, string query)
    {
        block.Inlines?.Clear();
        var at = 0;
        foreach (var (start, length) in Marks(title, query))
        {
            if (start > at) block.Inlines?.Add(new Run(title[at..start]));
            block.Inlines?.Add(new Run(title.Substring(start, length)) { Foreground = Palette.AccentText });
            at = start + length;
        }
        if (at < title.Length) block.Inlines?.Add(new Run(title[at..]));
    }

    public static List<(int Start, int Length)> Marks(string text, string query)
    {
        var ranges = new List<(int Start, int Length)>();
        var compare = CultureInfo.CurrentCulture.CompareInfo;
        foreach (var word in CatalogRepository.SearchWords(query))
        {
            var from = 0;
            while (from < text.Length)
            {
                var found = compare.IndexOf(text.AsSpan(from), word, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace, out var length);
                if (found < 0 || length == 0) break;
                found += from;
                if (found == 0 || !char.IsLetterOrDigit(text[found - 1]))
                {
                    if (!ranges.Any(r => r.Start < found + length && found < r.Start + r.Length)) ranges.Add((found, length));
                    break;
                }
                from = found + length;
            }
        }
        return [.. ranges.OrderBy(r => r.Start)];
    }
}

public sealed class MakeGoalRow : UserControl
{
    private readonly Border box = new() { Width = 16, Height = 16, CornerRadius = new CornerRadius(4) };
    private readonly TextBlock tick = Ui.Image("checkmark", 9, Palette.OnAccent);
    private readonly Control dateLabel = new SectionLabel("Interview date");
    private readonly OptionalDateField dateField = new() { Width = 150 };
    private bool isOn;

    public event Action<bool>? Toggled;
    public event Action<DateTimeOffset?>? DateChanged;

    public MakeGoalRow()
    {
        tick.FontWeight = FontWeight.Bold;
        box.Child = tick;
        var words = Ui.Text("Make this my goal", 13, Palette.Label);
        words.VerticalAlignment = VerticalAlignment.Center;
        var toggle = new PlainButton { Content = new Border { Background = Sheet.Clear, Child = Ui.Row(10, box, words) }, HorizontalAlignment = HorizontalAlignment.Left, Focusable = false };
        toggle.Click += (_, _) =>
        {
            IsOn = !IsOn;
            Toggled?.Invoke(IsOn);
        };
        AutomationProperties.SetName(toggle, "Make this my goal");
        var row = new Grid { Height = 30, ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        dateLabel.VerticalAlignment = VerticalAlignment.Center;
        dateField.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(dateLabel, 2);
        Grid.SetColumn(dateField, 3);
        row.Children.Add(toggle);
        row.Children.Add(dateLabel);
        row.Children.Add(dateField);
        Content = row;
        Focusable = false;
        dateField.Changed += value => DateChanged?.Invoke(value);
        Show();
    }

    public bool IsOn
    {
        get => isOn;
        set { if (isOn == value) return; isOn = value; Show(); }
    }

    public DateTimeOffset? Date
    {
        get => dateField.Date;
        set => dateField.Date = value;
    }

    private void Show()
    {
        box.Background = isOn ? Palette.AccentColor : Palette.Sunken;
        box.BorderBrush = isOn ? null : Palette.Line2;
        box.BorderThickness = new Thickness(isOn ? 0 : 1);
        tick.Opacity = isOn ? 1 : 0;
        dateLabel.IsVisible = isOn;
        dateField.IsVisible = isOn;
    }
}

public sealed class OptionalDateField : UserControl
{
    private DateTimeOffset? date;
    private DateTimeOffset earliest;
    private bool setting;
    private readonly CalendarDatePicker picker;
    private readonly Grid held = new();
    private readonly Control optional;
    private readonly Control chosen;

    public event Action<DateTimeOffset?>? Changed;

    public OptionalDateField()
    {
        earliest = Earliest(null, DateTimeOffset.Now);
        picker = new CalendarDatePicker
        {
            FontSize = 13,
            FontFamily = Typefaces.Ui(13),
            Height = Metrics.FieldHeight,
            MinWidth = 0,
            Padding = new Thickness(9, 0, 9, 0),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Background = Palette.Sunken,
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1),
            Foreground = Palette.Label,
            CornerRadius = new CornerRadius(7),
        };
        AutomationProperties.SetName(picker, "Interview date");
        picker.SelectedDateChanged += (_, _) =>
        {
            if (setting) return;
            DateTimeOffset? next = picker.SelectedDate is { } d ? new DateTimeOffset(d, TimeZoneInfo.Local.GetUtcOffset(d)) : null;
            Set(next, raise: true);
        };

        var round = new Ellipse { Width = 14, Height = 14, Fill = Palette.Label3 };
        var cross = Ui.Image("xmark", 6.5, Palette.Raised);
        cross.FontWeight = FontWeight.Bold;
        var clear = new PlainButton
        {
            Content = new Grid { Width = 22, Height = 22, Background = Sheet.Clear, Children = { round, cross } },
            Focusable = false,
            VerticalAlignment = VerticalAlignment.Center,
        };
        AutomationProperties.SetName(clear, "No interview date");
        clear.Click += (_, _) => Set(null, raise: true);
        var withDate = new Grid { MinHeight = Metrics.FieldHeight, ColumnSpacing = 6 };
        withDate.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        withDate.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Grid.SetColumn(clear, 1);
        withDate.Children.Add(picker);
        withDate.Children.Add(clear);
        chosen = withDate;

        var words = Ui.Text("Optional", 13, Palette.Label3);
        words.VerticalAlignment = VerticalAlignment.Center;
        var button = new PlainButton { Content = new FieldChrome(words), MinWidth = 110, Focusable = false };
        AutomationProperties.SetName(button, "Interview date, optional");
        button.Click += (_, _) => Set(DateTimeOffset.Now.AddDays(21), raise: true);
        optional = button;

        held.Children.Add(optional);
        held.Children.Add(chosen);
        Content = held;
        Focusable = false;
        Show();
    }

    public DateTimeOffset? Date
    {
        get => date;
        set => Set(value, raise: false);
    }

    private void Set(DateTimeOffset? value, bool raise)
    {
        if (date == value) return;
        date = value;
        earliest = Floor(earliest, value);
        Show();
        if (raise) Changed?.Invoke(value);
    }

    private void Show()
    {
        optional.IsVisible = date is null;
        chosen.IsVisible = date is not null;
        if (date is not { } current) return;
        setting = true;
        picker.DisplayDateStart = Floor(earliest, current).LocalDateTime;
        picker.SelectedDate = current.LocalDateTime;
        setting = false;
    }

    public static DateTimeOffset Earliest(DateTimeOffset? current, DateTimeOffset today)
    {
        var start = StartOfDay(today);
        return current is { } c ? (StartOfDay(c) < start ? StartOfDay(c) : start) : start;
    }

    public static DateTimeOffset Floor(DateTimeOffset earliest, DateTimeOffset? holding) =>
        holding is { } date ? (StartOfDay(date) < earliest ? StartOfDay(date) : earliest) : earliest;

    private static DateTimeOffset StartOfDay(DateTimeOffset moment)
    {
        var day = moment.ToLocalTime().Date;
        return new DateTimeOffset(day, TimeZoneInfo.Local.GetUtcOffset(day));
    }
}

internal sealed class ConfirmPanel : UserControl, ISheetView
{
    private readonly Action confirmed;
    private readonly Action cancelled;
    private readonly OpenGrindButton cancelButton;

    public ConfirmPanel(string title, string message, string confirmTitle, Action confirmed, Action cancelled)
    {
        this.confirmed = confirmed;
        this.cancelled = cancelled;
        var head = Ui.Text(title, 15, Palette.Label, FontWeight.SemiBold);
        head.TextWrapping = TextWrapping.Wrap;
        var body = Ui.Text(message, 13, Palette.Label2);
        body.TextWrapping = TextWrapping.Wrap;
        body.Margin = new Thickness(0, 6, 0, 0);
        var cancel = Sheet.Button("Cancel", OpenGrindButton.Kind.Secondary, Cancel);
        cancelButton = cancel.Button;
        var confirm = Sheet.Button(confirmTitle, OpenGrindButton.Kind.Danger, confirmed);
        var buttons = Sheet.ButtonRow(null, cancel.Button, confirm.Button);
        buttons.Margin = new Thickness(0, 18, 0, 0);
        Content = Sheet.Frame(Ui.Column(0, head, body, buttons), 400);
        Focusable = false;
    }

    public void Cancel() => cancelled();
    public void Confirm() => Cancel();
    public void Opened() => Dispatcher.UIThread.Post(() => cancelButton.Focus());
}

public static class ClearGoalDialog
{
    private static bool running;

    public static async Task Show(AppModel app, Panel host)
    {
        if (running) return;
        running = true;
        var dialog = new SheetDialog(host);
        var goal = app.Progress.Goal;
        dialog.Present(new ConfirmPanel(
            ClearGoalWords.Title(goal is null ? null : app.GoalName(goal)), ClearGoalWords.Message(goal?.Date is not null), "Clear goal",
            () =>
            {
                dialog.Hide();
                app.ClearGoal();
            },
            dialog.Hide));
        try { await dialog.ShowAsync(); }
        finally
        {
            app.AsksToClearGoal = false;
            running = false;
        }
    }
}

public static class DeleteListDialog
{
    public static async Task Show(AppModel app, string listID, string name, Panel host)
    {
        var dialog = new SheetDialog(host);
        dialog.Present(new ConfirmPanel(
            $"Delete {name}?", DeleteListWords.Message(app.Progress.Goal?.List == listID), "Delete",
            () =>
            {
                dialog.Hide();
                app.DeleteMyList(listID);
            },
            dialog.Hide));
        await dialog.ShowAsync();
    }
}

public static class ListSheetsExtensions
{
    extension(CompanyBrowse)
    {
        public static List<CompanyBrowse.Entry> Search(List<CompanyBrowse.Entry> entries, string matching)
        {
            var words = CatalogRepository.SearchWords(matching);
            if (words.Count == 0) return [];
            var byWeight = entries.Where(e => e.Questions > 0).OrderByDescending(e => e.Weight).ThenBy(e => e.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
            return CatalogRepository.ClosestNamesFirst(byWeight, words, e => e.Name);
        }
    }
}
