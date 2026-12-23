// Ported in full, as ContentDialogs. Left out: the double-click guard on a row (`RowClick`, as on the Lists page), and the tab that
// `openCompany(_:tab:)` opens (the Windows app has no company tabs yet, so a company opens on its page). Where the Mac's sheet draws a
// native control, the nearest WinUI one stands in: a CalendarDatePicker for the date field.
using System.ComponentModel;
using System.Globalization;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using OpenGrind.Session;
using Windows.System;

namespace OpenGrind.App;

/// The sheets of the list and goal flows: make a list, name one, add more lists to one of yours, and set the goal.
/// `AppModel.ListSheet` opens one from any page.
public abstract record ListSheet
{
    /// The New list sheet: lists to bring in, or none for an empty one. `MakeGoal` starts with "Make this my goal" ticked, `With` with one list picked.
    public sealed record Combine(bool MakeGoal = false, string? With = null) : ListSheet;
    /// A new list with one question in it: only its name is asked.
    public sealed record NewList(string Adding) : ListSheet;
    /// A copy of one list: only its name is asked.
    public sealed record Duplicate(string Id) : ListSheet;
    /// A new name for a list of yours.
    public sealed record Rename(string Id) : ListSheet;
    /// More lists copied into a list of yours.
    public sealed record AddTo(string Id) : ListSheet;
    /// The goal; `List` is the list to start with chosen, and `Search` what the search box starts with.
    public sealed record SetGoal(string? List = null, string Search = "") : ListSheet;
    /// A company's questions at a role and level, as a list of yours and perhaps the goal.
    public sealed record Company(CompanyListDraft Draft) : ListSheet;
}

/// What every sheet's view answers to: Esc, Return, and the moment it is on screen.
internal interface ISheetView
{
    /// Esc, or the way out of the sheet.
    void Cancel();
    /// Return: the main button, when it is on and the sheet's search is not what Return belongs to.
    void Confirm();
    /// The sheet is on screen: where the cursor goes first.
    void Opened();
    /// Whether it is drawn as the cards over a page are, in their colour and rounder than a form.
    bool IsCard => false;
}

/// The dialog a sheet is shown in: no title and no buttons of its own (a sheet draws them), the panel's colour, a hairline and a 12 point
/// radius, or a card's colour and 16 (`ISheetView.IsCard`). The sheet it holds can be swapped for another in place, and another sheet can
/// open over it (`Over`): WinUI shows one dialog at a time, so a sheet asked for from inside this one (sign-in from the welcome or the start
/// sheet) is drawn in it, over the sheet underneath, which stays as it was.
internal sealed class SheetDialog
{
    public ContentDialog Dialog { get; }
    private ISheetView? view;
    private bool isOpen;
    /// What the dialog holds: the sheet, and the one over it while there is one.
    private readonly Grid frame = new();
    private UIElement? sheet;
    private UIElement? over;
    private Action? overClosed;

    /// The sheet the dialog holds, without what is over it.
    public UIElement? Sheet => sheet;
    /// The sheet open over this one, if any.
    public UIElement? OverSheet => over;
    public bool IsOpen => isOpen;

    public SheetDialog(XamlRoot root)
    {
        Dialog = new ContentDialog
        {
            XamlRoot = root,
            Title = "",
            Padding = new Thickness(0),
            Background = Palette.Panel,
            BorderBrush = Palette.Line2,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12),
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            VerticalContentAlignment = VerticalAlignment.Stretch,
            RequestedTheme = Palette.IsDark ? ElementTheme.Dark : ElementTheme.Light,
        };
        // WinUI's dialog is heavy: its own padding, a footer for its buttons and a width of 548 at most.
        var resources = Dialog.Resources;
        resources["ContentDialogMinWidth"] = 0.0;
        resources["ContentDialogMaxWidth"] = 1000.0;
        resources["ContentDialogMinHeight"] = 0.0;
        resources["ContentDialogMaxHeight"] = 1000.0;
        resources["ContentDialogPadding"] = new Thickness(0);
        resources["ContentDialogContentMargin"] = new Thickness(0);
        resources["ContentDialogTitleMargin"] = new Thickness(0);
        resources["ContentDialogBackground"] = Palette.Panel;
        resources["ContentDialogBorderBrush"] = Palette.Line2;
        resources["ContentDialogBorderWidth"] = new Thickness(1);
        resources["OverlayCornerRadius"] = new CornerRadius(12);
        Dialog.PreviewKeyDown += OnKey;
        Dialog.Opened += (_, _) =>
        {
            isOpen = true;
            Strip();
            view?.Opened();
        };
        Dialog.Closed += (_, _) =>
        {
            isOpen = false;
            // A sheet over this one goes with it, and what asked for it is answered.
            CloseOver();
        };
        Dialog.Content = frame;
    }

    /// Puts a sheet in the dialog, in place of the one there.
    public void Present(UIElement content)
    {
        if (sheet is not null) frame.Children.Remove(sheet);
        sheet = content;
        frame.Children.Insert(0, content);
        view = content as ISheetView;
        Dress();
        if (isOpen && over is null) view?.Opened();
    }

    private (Brush Fill, CornerRadius Shape) Look => view is { IsCard: true } ? (Palette.Menu, new CornerRadius(16)) : (Palette.Panel, new CornerRadius(12));

    /// The dialog in the look of the sheet it holds, which one swapped in while it is open can change.
    private void Dress()
    {
        var (fill, shape) = Look;
        Dialog.Background = fill;
        Dialog.CornerRadius = shape;
        Dialog.Resources["ContentDialogBackground"] = fill;
        Dialog.Resources["OverlayCornerRadius"] = shape;
        if (isOpen) Strip();
    }

    /// Opens `content` over the sheet, the sheet dimmed under it and left as it is; `closed` runs once it goes, whichever way.
    public void Over(UIElement content, Action closed)
    {
        CloseOver();
        var card = new Border
        {
            Child = content, Background = Palette.Panel, BorderBrush = Palette.Line2, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12),
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16),
        };
        var layer = new Grid { Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Palette.Rgba(0, 0, 0, RootView.SheetDim)) };
        layer.Children.Add(card);
        over = layer;
        overClosed = closed;
        frame.Children.Add(layer);
        if (isOpen) (content as ISheetView)?.Opened();
    }

    /// Takes the sheet over this one away, and answers what asked for it.
    public void CloseOver()
    {
        if (over is null) return;
        frame.Children.Remove(over);
        over = null;
        var closed = overClosed;
        overClosed = null;
        closed?.Invoke();
    }

    private ISheetView? Front => over is Grid { Children: [Border { Child: ISheetView top }] } ? top : view;

    public void Hide() => Dialog.Hide();

    public async Task ShowAsync()
    {
        try { await Dialog.ShowAsync(); }
        catch (Exception e) { Log.Error($"A sheet couldn't be shown: {e.Message}"); }
    }

    private void OnKey(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == VirtualKey.Escape)
        {
            e.Handled = true;
            Front?.Cancel();
        }
        else if (e.Key == VirtualKey.Enter)
        {
            e.Handled = true;
            Front?.Confirm();
        }
    }

    /// The parts of WinUI's dialog a sheet does without: its title, and the footer that holds its buttons.
    private void Strip()
    {
        foreach (var name in new[] { "CommandSpace", "TitleArea", "Title" })
        {
            if (Find(Dialog, name) is { } part) part.Visibility = Visibility.Collapsed;
        }
        var (fill, shape) = Look;
        if (Find(Dialog, "BackgroundElement") is Border back)
        {
            back.Background = fill;
            back.BorderBrush = Palette.Line2;
            back.BorderThickness = new Thickness(1);
            back.CornerRadius = shape;
        }
        if (Find(Dialog, "DialogSpace") is Grid space)
        {
            space.Background = fill;
            space.CornerRadius = shape;
        }
        if (Find(Dialog, "ContentScrollViewer") is ScrollViewer scroller) scroller.Padding = new Thickness(0);
    }

    internal static FrameworkElement? Find(DependencyObject parent, string name)
    {
        var count = VisualTreeHelper.GetChildrenCount(parent);
        for (var i = 0; i < count; i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is FrameworkElement element && element.Name == name) return element;
            if (Find(child, name) is { } found) return found;
        }
        return null;
    }
}

public static class ListSheetHost
{
    /// Shows the sheet that `app.ListSheet` names. "Combine several lists" inside Set a goal turns the sheet into the combining one in place.
    public static async Task Show(AppModel app, XamlRoot root)
    {
        if (app.ListSheet is not { } start) return;
        var page = start;
        var dialog = new SheetDialog(root);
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
        }
    }

    private static UIElement ViewOf(AppModel app, ListSheet page, SheetDialog dialog, Action<ListSheet> go) => page switch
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

// MARK: - New list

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
            var dateField = new OptionalDateField { Width = 150 };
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

// MARK: - Set a goal

/// "Set a goal", or "Change goal" when there is one: pick what you are preparing for, name it, give it a date if you have one. One goal at a time.
public sealed partial class SetGoalSheet : UserControl, ISheetView
{
    private readonly AppModel app;
    private readonly Action combine;
    private readonly SheetDialog host;
    /// The list the sheet opened with, which stays on offer wherever it would sort.
    private readonly string? preselected;
    private string query;
    private readonly GoalDraft draft;
    /// Every list on offer, worked out once when the sheet opens: typing only narrows it.
    private List<ListPickGroup> available = [];
    /// A row was chosen since the last thing typed, so Return is the main button again.
    private bool rowPicked;
    /// The rows have been read, a frame after the sheet came up.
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
        question = Ui.Text("", 13, Palette.Label, FontWeights.SemiBold);
        question.Margin = new Thickness(0, 16, 0, 0);
        question.TextWrapping = TextWrapping.Wrap;
        this.search.Root.Margin = new Thickness(0, 9, 0, 0);
        this.search.Box.Text = search;

        var chooser = Chooser();
        chooser.Margin = new Thickness(0, 8, 0, 0);

        // With nothing chosen there is nothing to name or date yet.
        fields.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        fields.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(190) });
        var nameColumn = Ui.Column(6, new SectionLabel("Name"), nameField);
        var dateColumn = Ui.Column(6, new SectionLabel("Interview date"), dateField);
        Grid.SetColumn(dateColumn, 1);
        fields.Children.Add(nameColumn);
        fields.Children.Add(dateColumn);

        var clear = Sheet.Button("Clear goal", OpenGrindButton.Kind.Ghost, AskToClear);
        clearButton = clear.Button;
        // The style's own padding: the words start on the sheet's left edge.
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
        IsTabStop = false;

        nameField.Box.TextChanged += (_, _) =>
        {
            draft.Name = nameField.Box.Text;
            draft.NameChanged();
            ShowFooter();
        };
        dateField.Changed += value => { draft.Date = value; ShowFooter(); };
        this.search.Box.TextChanged += (_, _) =>
        {
            query = this.search.Box.Text;
            rowPicked = false;
            var typing = Typing;
            ShowChoices();
            if (wasTyping && !typing) ScrollToChosen();
            wasTyping = typing;
        };
        this.search.Box.GotFocus += (_, _) => searchHasFocus = true;
        this.search.Box.LostFocus += (_, _) => searchHasFocus = false;
        Loaded += (_, _) => app.PropertyChanged += OnApp;
        Unloaded += (_, _) => app.PropertyChanged -= OnApp;
        wasTyping = Typing;
        ShowChoices();
        ShowFields();
        ShowFooter();
    }

    private bool Typing => query.Trim().Length != 0;

    private void OnApp(object? sender, PropertyChangedEventArgs e)
    {
        // Opened while the catalog was still opening, or as an update lands: the lists it offers come with it.
        if (e.PropertyName == nameof(AppModel.CatalogRevision)) LoadChoices();
        else if (e.PropertyName is nameof(AppModel.Progress) or nameof(AppModel.Progress)) { ShowFields(); ShowFooter(); }
    }

    public async void Opened()
    {
        DispatcherQueue.TryEnqueue(() => search.Box.Focus(FocusState.Programmatic));
        // Reading every list, and the companies a search matches, is this sheet's slow part, so the sheet comes up first and its rows
        // follow a frame later.
        await Task.Delay(16);
        LoadChoices();
    }

    // MARK: Choosing

    /// The lists offered, grouped as the Lists page groups them, with nothing cut off. A list with nothing in it has nothing to work
    /// through; the goal's own stays, so its name and date can still be changed.
    private void LoadChoices()
    {
        var groups = ListsGallery.PickGroups(app.AllLists, [], app.Repo?.Categories() ?? [], app.Category, app.QuestionCount, keeping: app.Progress.Goal?.List);
        // The gallery leaves out a company's list. Opened on one, it is still what is being chosen.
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

    /// While something is typed: every company with questions that matches, once the lists have come. Choosing one leaves the sheet for that company.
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
        var row = new Grid { Height = SheetLine.Height, ColumnSpacing = 10, Padding = new Thickness(9, 0, 9, 0), Background = Sheet.Clear };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(words, 1);
        row.Children.Add(plus);
        row.Children.Add(words);
        var button = new PlainButton { Content = row, Margin = new Thickness(4), AllowFocusOnInteraction = false };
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
        // Nothing at all in the frame before the rows come, so no note flashes up and goes.
        if (isLoaded && groups.Count == 0 && companies.Count == 0) rows.Children.Add(new SheetNoRows(available.Count == 0, query));
    }

    /// The chosen list is in view, so the person sees what they are about to make the goal: when the sheet fills, and when a search ends.
    private void ScrollToChosen()
    {
        if (draft.Chosen is not { } chosen) return;
        DispatcherQueue.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Low, () =>
        {
            if (rowsByList.TryGetValue(chosen, out var row)) row.StartBringIntoView(new BringIntoViewOptions { AnimationDesired = false, VerticalAlignmentRatio = 0.5 });
        });
    }

    /// Leaves the sheet for the company's questions. Nothing here is chosen or changed.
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

    // MARK: Showing

    private void ShowFields()
    {
        title.Text = GoalWords.SheetTitle(app.Progress.Goal is not null);
        question.Text = GoalWords.SheetQuestion(app.IsChangingGoal(preselected), app.GivesGoalItsFirstList(preselected));
        nameField.Box.PlaceholderText = draft.Chosen is null ? "Pick a list first" : "Name";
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
        note.Visibility = canAppear ? Visibility.Visible : Visibility.Collapsed;
        if (canAppear) note.Set(app.GoalNote(preselected, draft.Chosen, draft.Name));
        footer.Margin = new Thickness(0, canAppear ? 14 : 20, 0, 0);
        clearButton.Visibility = app.GoalCanBeCleared ? Visibility.Visible : Visibility.Collapsed;
        Sheet.Enable(clearButton, !app.ProgressIsReadOnly);
        confirmWords.Text = GoalWords.SheetConfirm(draft.Chosen is not null && draft.Chosen == app.Progress.Goal?.List);
        Sheet.Enable(confirmButton, !(draft.Chosen is null || draft.Name.Trim().Length == 0 || app.ProgressIsReadOnly));
    }

    // MARK: Confirming

    public void Cancel() => app.ListSheet = null;

    /// Clear goal is being confirmed, from here since nothing at the window's root can show over this sheet.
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
        // Setting a goal anywhere ends on its page.
        app.ShowGoalPage(old);
    }
}

/// What Set a goal holds so far. A value, so what choosing a list does to the name and date is tested without a window.
public sealed record GoalDraft
{
    public string? Chosen { get; private set; }
    public string Name { get; set; } = "";
    private DateTimeOffset? date;
    public DateTimeOffset? Date
    {
        get => date;
        set
        {
            date = value;
            dateTouched = true;
        }
    }
    /// The date has been set or removed since the sheet opened, so a removed date isn't one that was never there.
    private bool dateTouched;
    /// The name the sheet last filled in by itself. A name that still reads this is not the person's own.
    private string autoName = "";
    /// Whether the name is the person's own, so choosing another list leaves it alone.
    private bool nameIsOwn;

    /// `editing` is the goal when the sheet opened on it: changing a goal starts from it.
    public GoalDraft((string Id, string Name)? start, (LocalProgress.GoalType Goal, string Name)? editing)
    {
        Chosen = start?.Id;
        autoName = start?.Name ?? "";
        Name = editing?.Name ?? start?.Name ?? "";
        date = editing?.Goal.Date;
        if (editing is { } e) nameIsOwn = e.Goal.Title.Length > 0 && e.Name != start?.Name;
    }

    /// The sheet opened on `preselected`. Opened on the goal's own list, even one that is gone, it starts from the goal, so choosing a
    /// list keeps the goal's name and date.
    public GoalDraft(AppModel app, string? openedOn) : this(StartOf(app, openedOn), EditingOf(app, openedOn)) { }

    /// A list the catalog no longer has can't be chosen again, and an empty one can't be a goal.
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
            // The goal's own list: confirming edits the goal, so what it has comes back rather than being overwritten.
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

// MARK: - Pieces

/// The words every sheet uses when something would take the goal's place.
public static class GoalWords
{
    /// `new` is the name it would be replaced with. Saying one name twice would read as nothing changing.
    public static string Replacing(string name, string? @new = null)
    {
        var same = @new is not null && ListMaking.SameName(@new, name);
        return same ? "This replaces your current goal. Your progress stays." : $"This replaces {name} as your goal. Your progress stays.";
    }

    /// The goal keeps its name and goes to another list. `company` is the one it stops being tied to, if any.
    public static string Moving(string name, string list, string? leaving) =>
        $"{name} moves to {list}" + (leaving is null ? "" : $" and is no longer tied to {leaving}") + ". Your progress stays.";

    public static string SheetTitle(bool hasGoal) => hasGoal ? "Change goal" : "Set a goal";

    /// `needsList`: the goal has no list to keep, so name and date wait for one and "another list" would offer what can't be done.
    public static string SheetQuestion(bool changing, bool needsList)
    {
        if (needsList) return "Choose a list for this goal.";
        return changing ? "Choose another list, or change the name or date." : "What are you preparing for?";
    }

    public static string SheetConfirm(bool editing) => editing ? "Save" : "Make this my goal";
}

/// What Clear goal says before it goes, wherever it is asked.
public static class ClearGoalWords
{
    public static string Title(string? goal) => goal is null ? "Clear your goal?" : $"Clear {goal} as your goal?";

    public static string Message(bool hasDate) =>
        "You can't undo this. " + (hasDate ? "Its interview date goes too. " : "") + "Your lists and progress stay.";
}

/// The line above a sheet's buttons. One that says the goal goes is written to be read, not as fine print.
public sealed partial class SheetNote : UserControl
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
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(words, 1);
        row.Children.Add(flag);
        row.Children.Add(words);
        Content = row;
        IsTabStop = false;
        HorizontalAlignment = HorizontalAlignment.Stretch;
        Set(text, replacesGoal);
    }

    public void Set(string text, bool replacesGoal)
    {
        words.Text = text;
        Font.Ui(words, 12, replacesGoal ? FontWeights.Medium : FontWeights.Normal);
        words.Foreground = replacesGoal ? Palette.Label : Palette.Label3;
        flag.Visibility = replacesGoal ? Visibility.Visible : Visibility.Collapsed;
    }
}

/// A note that says the goal goes, in a place held open for one line, so the buttons under it stay put as it comes and goes. A longer
/// note still shows whole.
public sealed partial class ReservedSheetNote : UserControl
{
    private readonly SheetNote note = new(" ", true);

    public ReservedSheetNote(string? text = null)
    {
        var held = Ui.Text(" ", 12, Palette.Label, FontWeights.Medium);
        held.Opacity = 0;
        var grid = new Grid();
        grid.Children.Add(held);
        grid.Children.Add(note);
        Content = grid;
        IsTabStop = false;
        HorizontalAlignment = HorizontalAlignment.Stretch;
        Set(text);
    }

    public void Set(string? text)
    {
        note.Visibility = text is null ? Visibility.Collapsed : Visibility.Visible;
        if (text is not null) note.Set(text, true);
    }
}

public static class DeleteListWords
{
    public static string Message(bool isGoal)
    {
        const string stays = "The questions stay in Explore and your progress on them stays.";
        return isGoal ? "This list is your goal. Deleting it clears your goal. " + stays : stays;
    }
}

/// One line of a sheet's list of lists: a heading and a row are the same height.
public static class SheetLine
{
    public const double Height = 32;
    /// Odd, so the row a sheet centres sits on the grid of lines too.
    public const int Shown = 7;
    public const double MoreBelowHeight = 20;
    /// The rows in view and the line under them that says there are more.
    public static double ListHeight => Height * Shown + MoreBelowHeight;

    /// Whether the list goes on past what is in view. A point's slack, so the end of the list counts as the end.
    public static bool HasMoreBelow(double content, double visibleBottom) => content - visibleBottom > 1;
}

/// The look of every sheet: its frame, its title, its wells and its buttons.
internal static class Sheet
{
    public static readonly Brush Clear = new SolidColorBrush(Microsoft.UI.Colors.Transparent);

    /// The sheet's padding and its width, which the padding is part of. The dialog behind it draws the colour and the rim.
    public static Border Frame(UIElement content, double width) => new()
    {
        Width = width, Padding = new Thickness(24, 22, 24, 20), CornerRadius = new CornerRadius(12), Child = content,
    };

    /// A field of a sheet without WinUI's own clear button, which the Mac's plain field doesn't have.
    public static PromptedField Plain(PromptedField field)
    {
        field.Box.Loaded += (_, _) =>
        {
            if (SheetDialog.Find(field.Box, "DeleteButton") is { } clear)
            {
                clear.Opacity = 0;
                clear.IsHitTestVisible = false;
                clear.Width = 0;
            }
        };
        return field;
    }

    /// A button on or off. The button fades itself when the system says it is off, which it doesn't until the sheet is on screen.
    public static void Enable(OpenGrindButton button, bool on)
    {
        button.IsEnabled = on;
        button.Opacity = on ? 1 : 0.45;
    }

    public static TextBlock Title(string text)
    {
        var block = Ui.Text(text, 18, Palette.Label, FontWeights.Bold);
        block.CharacterSpacing = Font.Tracking(-0.3, 18);
        return block;
    }

    /// How wide a card sheet is (`ISheetView.IsCard`).
    public const double CardWidth = 520;

    public static TextBlock CardTitle(string text)
    {
        var block = Ui.Text(text, 19, Palette.Label, new Windows.UI.Text.FontWeight(650));
        block.CharacterSpacing = Font.Tracking(-0.475, 19);
        block.LineHeight = 25;
        AutomationProperties.SetHeadingLevel(block, Microsoft.UI.Xaml.Automation.Peers.AutomationHeadingLevel.Level1);
        return block;
    }

    /// A card sheet's name, taller than its other fields: it is what the sheet is for.
    public static (PromptedField Field, FieldChrome Chrome) NameField()
    {
        var field = new PromptedField("Name", "Name your list", well: false);
        field.Box.FontFamily = Typefaces.Ui(14.5);
        field.Box.FontSize = 14.5;
        field.Box.FontWeight = Typefaces.Weight(FontWeights.Medium);
        return (field, new FieldChrome(field, height: 40, onPage: true) { Margin = new Thickness(0, 14, 0, 0) });
    }

    /// The end of a card sheet: a quiet Cancel and the main button.
    public static (StackPanel Row, OpenGrindButton Main) CardButtons(Action cancel, string title, Action confirm)
    {
        OpenGrindButton Make(string words, OpenGrindButton.Kind kind, Action action)
        {
            var button = new OpenGrindButton(OpenGrindButton.Words(words, kind, OpenGrindButton.Size.Large), kind, OpenGrindButton.Size.Large);
            button.Click += (_, _) => action();
            AutomationProperties.SetName(button, words);
            return button;
        }
        var main = Make(title, OpenGrindButton.Kind.Primary, confirm);
        var row = Ui.Row(8, Make("Cancel", OpenGrindButton.Kind.Ghost, cancel), main);
        row.HorizontalAlignment = HorizontalAlignment.Right;
        row.Margin = new Thickness(0, 18, 0, 0);
        return (row, main);
    }

    /// A sunken box with a hairline: the sheets' lists.
    public static Border Well(UIElement content) => new()
    {
        Background = Palette.Sunken, BorderBrush = Palette.Line, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(10), Child = content,
    };

    public static (OpenGrindButton Button, TextBlock Words) Button(string title, OpenGrindButton.Kind kind, Action action)
    {
        var words = OpenGrindButton.Words(title, kind);
        var button = new OpenGrindButton(words, kind);
        button.Click += (_, _) => action();
        return (button, words);
    }

    /// Cancel and the main button on the right; `leading` (Clear goal) on the left.
    public static Grid ButtonRow(FrameworkElement? leading, FrameworkElement cancel, FrameworkElement main)
    {
        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        if (leading is not null) row.Children.Add(leading);
        Grid.SetColumn(cancel, 2);
        Grid.SetColumn(main, 3);
        row.Children.Add(cancel);
        row.Children.Add(main);
        return row;
    }
}

/// A sheet's scrolling list of lists. Every line is one height and the frame holds a whole number of them, so nothing is cut above the
/// frame's edge, and since a whole row ends the list, a line under it says when there is more.
internal sealed partial class SheetLines : UserControl
{
    public StackPanel Rows { get; } = new() { Padding = new Thickness(4, 0, 4, 0) };
    private readonly ScrollViewer scroller;
    private readonly Grid more;

    public SheetLines()
    {
        scroller = new ScrollViewer { Content = Rows, Height = SheetLine.Height * SheetLine.Shown, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        var chevron = Ui.Image("chevron.down", 9, Palette.Label3);
        chevron.FontWeight = FontWeights.Bold;
        var words = Ui.Text("More below", 11.5, Palette.Label3);
        more = new Grid { Height = SheetLine.MoreBelowHeight, Opacity = 0 };
        var row = Ui.Row(5, chevron, words);
        row.HorizontalAlignment = HorizontalAlignment.Center;
        row.VerticalAlignment = VerticalAlignment.Center;
        more.Children.Add(row);
        Content = Ui.Column(0, scroller, more);
        IsTabStop = false;
        scroller.ViewChanged += (_, _) => Update();
        scroller.SizeChanged += (_, _) => Update();
        Rows.SizeChanged += (_, _) => Update();
    }

    private void Update() => more.Opacity = SheetLine.HasMoreBelow(scroller.ExtentHeight, scroller.VerticalOffset + scroller.ViewportHeight) ? 1 : 0;
}

/// In place of a sheet's rows: no list at all until the catalog has opened, or nothing like what was typed.
internal sealed partial class SheetNoRows : UserControl
{
    public SheetNoRows(bool waiting, string query)
    {
        var words = Ui.Text(waiting ? "The lists appear here once the questions are ready." : $"Nothing matches “{query}”.", 12.5, Palette.Label3);
        words.TextWrapping = TextWrapping.Wrap;
        words.Margin = new Thickness(12);
        Content = words;
        IsTabStop = false;
    }
}

/// A heading in a sheet's list of lists.
internal sealed partial class SheetHeading : UserControl
{
    public SheetHeading(string title, string highlight)
    {
        var label = Ui.Text("", 10, Palette.Label3, FontWeights.SemiBold);
        label.CharacterSpacing = Font.Tracking(0.8, 10);
        label.VerticalAlignment = VerticalAlignment.Bottom;
        SheetMatch.Fill(label, title.ToUpperInvariant(), highlight);
        Content = new Grid { Height = SheetLine.Height, Padding = new Thickness(9, 0, 9, 4), Children = { label } };
        IsTabStop = false;
    }
}

/// The search box of a sheet.
internal sealed class SheetSearch
{
    public const double Height = 32;

    public PromptedField Field { get; }
    public TextBox Box => Field.Box;
    public FrameworkElement Root { get; }

    /// `onCard`: in a card sheet, whose fields are a page's and not a form's.
    public SheetSearch(string prompt, bool onCard = false)
    {
        Field = Sheet.Plain(new PromptedField(prompt, prompt, well: false));
        var glass = Ui.Image("magnifyingglass", 12.5, Palette.Label3);
        var row = new Grid { ColumnSpacing = 8 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(Field, 1);
        row.Children.Add(glass);
        row.Children.Add(Field);
        Root = onCard ? new FieldChrome(row, height: 34, onPage: true) : new FieldChrome(row, Height);
    }
}

/// A `CheckLine` as the list sheets and Add to list have it: its words in the label's colour ticked or not, since each is a name to be read
/// and not a choice already made, with what was searched for marked. A click leaves the keyboard where it was, so typing goes on.
internal static class SheetCheck
{
    public static CheckLine Make(string title, bool isOn, Action toggle, string query = "", UIElement? trailing = null)
    {
        var line = new CheckLine(title, isOn, toggle, trailing) { AllowFocusOnInteraction = false };
        if ((line.Content as Border)?.Child is not Grid row || row.Children.OfType<TextBlock>().FirstOrDefault() is not { } words) return line;
        if (query.Length != 0) SheetMatch.Fill(words, title, query);
        words.Help(title);
        words.Foreground = Palette.Label;
        // The line sets its own colour each time it is ticked.
        var setting = false;
        words.RegisterPropertyChangedCallback(TextBlock.ForegroundProperty, (_, _) =>
        {
            if (setting) return;
            setting = true;
            words.Foreground = Palette.Label;
            setting = false;
        });
        return line;
    }
}

/// A row in a sheet's list: a name, a quiet tag, how many questions; tinted when chosen.
internal sealed partial class SheetRow : PlainButton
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
        check.FontWeight = FontWeights.Bold;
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
        var row = new Grid { ColumnSpacing = 10, Height = SheetLine.Height, Padding = new Thickness(9, 0, 9, 0) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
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
        AllowFocusOnInteraction = false;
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
        name.FontWeight = Typefaces.Weight(selected ? FontWeights.SemiBold : FontWeights.Normal);
        count.Foreground = selected ? Palette.Label2 : Palette.Label3;
        face.Background = selected ? Palette.AccentTint : hovering ? Palette.Fill : Sheet.Clear;
    }
}

/// A company in Set a goal's results: its tile, its name, and that choosing it opens its questions. It is a way out of the sheet,
/// so it has no tick.
internal sealed partial class CompanyChoiceRow : PlainButton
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
        chevron.FontWeight = FontWeights.Bold;
        var row = new Grid { ColumnSpacing = 10, Height = SheetLine.Height, Padding = new Thickness(9, 0, 9, 0) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(words, 1);
        Grid.SetColumn(open, 2);
        Grid.SetColumn(chevron, 3);
        row.Children.Add(tile);
        row.Children.Add(words);
        row.Children.Add(open);
        row.Children.Add(chevron);
        var face = new Border { CornerRadius = new CornerRadius(6), Child = row, Background = Sheet.Clear };
        Content = face;
        AllowFocusOnInteraction = false;
        Click += (_, _) => action();
        AutomationProperties.SetName(this, $"{name}, open its questions");
        Hover.Track(this, (h, _) => face.Background = h ? Palette.Fill : Sheet.Clear);
    }
}

/// A company's first letter in a small tile.
internal sealed partial class SheetCompanyTile : UserControl
{
    public SheetCompanyTile(string name, double size)
    {
        var letter = name.Length == 0 ? "?" : new StringInfo(name).SubstringByTextElements(0, 1).ToUpperInvariant();
        var words = Ui.Text(letter, size * 0.46, Palette.Label2, FontWeights.Bold);
        words.HorizontalAlignment = HorizontalAlignment.Center;
        words.VerticalAlignment = VerticalAlignment.Center;
        Content = new Border
        {
            Width = size, Height = size, CornerRadius = new CornerRadius(size * 0.27), Background = Palette.Raised2, BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1), Child = words,
        };
        IsTabStop = false;
        AutomationProperties.SetAccessibilityView(this, Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
    }
}

public static class SheetMatch
{
    /// The title with what matched `query` in the accent colour: the same places the search box marks.
    public static void Fill(TextBlock block, string title, string query)
    {
        block.Inlines.Clear();
        var at = 0;
        foreach (var (start, length) in Marks(title, query))
        {
            if (start > at) block.Inlines.Add(new Run { Text = title[at..start] });
            block.Inlines.Add(new Run { Text = title.Substring(start, length), Foreground = Palette.AccentText });
            at = start + length;
        }
        if (at < title.Length) block.Inlines.Add(new Run { Text = title[at..] });
    }

    /// Where the typed words start a word in `text`, each word's first such place. A word found only inside a longer one is not marked:
    /// a row can be found by its summary while its title holds the letters in the middle of something else.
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

/// "Make this my goal" and, once ticked, the interview date on the right. There is nothing to date until then. Its height is the date
/// field's, so ticking moves nothing.
public sealed partial class MakeGoalRow : UserControl
{
    private readonly Border box = new() { Width = 16, Height = 16, CornerRadius = new CornerRadius(4) };
    private readonly TextBlock tick = Ui.Image("checkmark", 9, Palette.OnAccent);
    private readonly FrameworkElement dateLabel = new SectionLabel("Interview date");
    private readonly OptionalDateField dateField = new() { Width = 150 };
    private bool isOn;

    public event Action<bool>? Toggled;
    public event Action<DateTimeOffset?>? DateChanged;

    public MakeGoalRow()
    {
        tick.FontWeight = FontWeights.Bold;
        box.Child = tick;
        var words = Ui.Text("Make this my goal", 13, Palette.Label);
        words.VerticalAlignment = VerticalAlignment.Center;
        var toggle = new PlainButton { Content = new Border { Background = Sheet.Clear, Child = Ui.Row(10, box, words) }, HorizontalAlignment = HorizontalAlignment.Left, AllowFocusOnInteraction = false };
        toggle.Click += (_, _) =>
        {
            IsOn = !IsOn;
            Toggled?.Invoke(IsOn);
        };
        AutomationProperties.SetName(toggle, "Make this my goal");
        var row = new Grid { Height = 30, ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        dateLabel.VerticalAlignment = VerticalAlignment.Center;
        dateField.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(dateLabel, 2);
        Grid.SetColumn(dateField, 3);
        row.Children.Add(toggle);
        row.Children.Add(dateLabel);
        row.Children.Add(dateField);
        Content = row;
        IsTabStop = false;
        dateField.Changed += value => DateChanged?.Invoke(value);
        Show();
    }

    public bool IsOn
    {
        get => isOn;
        set
        {
            if (isOn == value) return;
            isOn = value;
            Show();
        }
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
        var shown = isOn ? Visibility.Visible : Visibility.Collapsed;
        dateLabel.Visibility = shown;
        dateField.Visibility = shown;
    }
}

/// A date that may be left out: "Optional" until one is asked for.
public sealed partial class OptionalDateField : UserControl
{
    private DateTimeOffset? date;
    /// The first day on offer. Set when the field opens and lowered only for an earlier date from outside (Set a goal bringing back the
    /// goal's passed date), so a date that has passed stays and can still be changed, and stepping can't walk further back.
    private DateTimeOffset earliest;
    private bool setting;
    private readonly CalendarDatePicker picker;
    private readonly Grid held = new();
    private readonly UIElement optional;
    private readonly UIElement chosen;

    public event Action<DateTimeOffset?>? Changed;

    /// `onPage`: taller and the panel's colour, on a card over a page. In a sheet it is a sunken well.
    public OptionalDateField(bool onPage = false)
    {
        var height = onPage ? 34 : Metrics.FieldHeight;
        earliest = Earliest(null, DateTimeOffset.Now);
        picker = new CalendarDatePicker { FontSize = 13, FontFamily = Typefaces.Ui(13), Height = height, MinWidth = 0, Padding = new Thickness(onPage ? 11 : 9, 0, onPage ? 11 : 9, 0), HorizontalAlignment = HorizontalAlignment.Stretch };
        AutomationProperties.SetName(picker, "Interview date");
        foreach (var state in new[] { "", "PointerOver", "Pressed", "Disabled" })
        {
            picker.Resources[$"CalendarDatePickerBackground{state}"] = onPage ? Palette.Panel : Palette.Sunken;
            picker.Resources[$"CalendarDatePickerBorderBrush{state}"] = Palette.Line2;
            picker.Resources[$"CalendarDatePickerForeground{state}"] = Palette.Label;
        }
        picker.Resources["CalendarDatePickerBorderThemeThickness"] = new Thickness(1);
        picker.CornerRadius = new CornerRadius(onPage ? 9 : 7);
        picker.DateChanged += (_, args) =>
        {
            if (setting) return;
            Set(args.NewDate, raise: true);
        };

        // Clear: a round mark with an x, as the Mac's.
        var round = new Microsoft.UI.Xaml.Shapes.Ellipse { Width = 14, Height = 14, Fill = Palette.Label3 };
        var cross = Ui.Image("xmark", 6.5, Palette.Raised);
        cross.FontWeight = FontWeights.Bold;
        var clear = new PlainButton { Content = new Grid { Width = 22, Height = 22, Background = Sheet.Clear, Children = { round, cross } }, AllowFocusOnInteraction = false, VerticalAlignment = VerticalAlignment.Center };
        AutomationProperties.SetName(clear, "No interview date");
        clear.Click += (_, _) => Set(null, raise: true);
        var withDate = new Grid { MinHeight = height, ColumnSpacing = 6 };
        withDate.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        withDate.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(clear, 1);
        withDate.Children.Add(picker);
        withDate.Children.Add(clear);
        chosen = withDate;

        var words = Ui.Text("Optional", 13, Palette.Label3);
        words.VerticalAlignment = VerticalAlignment.Center;
        var button = new PlainButton { Content = new FieldChrome(words, height, onPage), MinWidth = 110, AllowFocusOnInteraction = false };
        AutomationProperties.SetName(button, "Interview date, optional");
        button.Click += (_, _) => Set(DateTimeOffset.Now.AddDays(21), raise: true);
        optional = button;

        held.Children.Add(optional);
        held.Children.Add(chosen);
        Content = held;
        IsTabStop = false;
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
        optional.Visibility = date is null ? Visibility.Visible : Visibility.Collapsed;
        chosen.Visibility = date is null ? Visibility.Collapsed : Visibility.Visible;
        if (date is not { } current) return;
        setting = true;
        picker.MinDate = Floor(earliest, current);
        picker.Date = current;
        setting = false;
    }

    /// Today, or the date already set if that is earlier.
    public static DateTimeOffset Earliest(DateTimeOffset? current, DateTimeOffset today)
    {
        var start = StartOfDay(today);
        return current is { } c ? (StartOfDay(c) < start ? StartOfDay(c) : start) : start;
    }

    /// The floor that still holds `date`: a picker can't show or keep a date before its own range.
    public static DateTimeOffset Floor(DateTimeOffset earliest, DateTimeOffset? holding) =>
        holding is { } date ? (StartOfDay(date) < earliest ? StartOfDay(date) : earliest) : earliest;

    private static DateTimeOffset StartOfDay(DateTimeOffset moment)
    {
        var day = moment.ToLocalTime().Date;
        return new DateTimeOffset(day, TimeZoneInfo.Local.GetUtcOffset(day));
    }
}

/// The one question before something can't be undone: a title, what it costs, the way out and the destructive button. It is the Mac's
/// confirmation dialog.
internal sealed partial class ConfirmPanel : UserControl, ISheetView
{
    private readonly Action confirmed;
    private readonly Action cancelled;
    private readonly OpenGrindButton cancelButton;

    public ConfirmPanel(string title, string message, string confirmTitle, Action confirmed, Action cancelled)
    {
        this.confirmed = confirmed;
        this.cancelled = cancelled;
        var head = Ui.Text(title, 15, Palette.Label, FontWeights.SemiBold);
        head.TextWrapping = TextWrapping.Wrap;
        var body = Ui.Text(message, 13, Palette.Label2);
        body.TextWrapping = TextWrapping.Wrap;
        body.Margin = new Thickness(0, 6, 0, 0);
        var cancel = Sheet.Button("Cancel", OpenGrindButton.Kind.Secondary, Cancel);
        cancelButton = cancel.Button;
        var confirm = Sheet.Button(confirmTitle, OpenGrindButton.Kind.Danger, Confirm);
        var buttons = Sheet.ButtonRow(null, cancel.Button, confirm.Button);
        buttons.Margin = new Thickness(0, 18, 0, 0);
        Content = Sheet.Frame(Ui.Column(0, head, body, buttons), 400);
        IsTabStop = false;
    }

    public void Cancel() => cancelled();

    /// Return takes the safe button: it doesn't do what can't be undone.
    public void Confirm() => Cancel();

    public void Opened() => DispatcherQueue.TryEnqueue(() => cancelButton.Focus(FocusState.Programmatic));
}

public static class ClearGoalDialog
{
    /// Asks whether to clear the goal.
    public static async Task Show(AppModel app, XamlRoot root)
    {
        var dialog = new SheetDialog(root);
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
        finally { app.AsksToClearGoal = false; }
    }
}

public static class DeleteListDialog
{
    /// Asks whether to delete a list of yours. It says so when the list is your goal.
    public static async Task Show(AppModel app, string listID, string name, XamlRoot root)
    {
        var dialog = new SheetDialog(root);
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

/// The companies a search in Set a goal finds.
public static class ListSheetsExtensions
{
    extension(CompanyBrowse)
    {
        /// The companies with questions that a search in Set a goal finds, by the rule every name search follows: the closest names first, each
        /// by weight then name, and a match inside a word is no match. Nothing is offered for an empty search.
        public static List<CompanyBrowse.Entry> Search(List<CompanyBrowse.Entry> entries, string matching)
        {
            var words = CatalogRepository.SearchWords(matching);
            if (words.Count == 0) return [];
            var byWeight = entries.Where(e => e.Questions > 0).OrderByDescending(e => e.Weight).ThenBy(e => e.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
            return CatalogRepository.ClosestNamesFirst(byWeight, words, e => e.Name);
        }
    }
}
