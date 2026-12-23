using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The small sheet that only asks for a name: a new list with one question in it, a duplicate, or a new name for a list of yours.
public sealed partial class ListNameSheet : UserControl, ISheetView
{
    public abstract record Purpose
    {
        public sealed record NewList(string Adding) : Purpose;
        public sealed record Duplicate(string Id) : Purpose;
        public sealed record Rename(string Id) : Purpose;
    }

    private readonly AppModel app;
    private readonly Purpose purpose;
    private string name;
    private readonly PromptedField field;
    private readonly TextBlock taken = Ui.Text(ListNameWords.Taken, 13, Palette.Label, FontWeights.SemiBold);
    private readonly OpenGrindButton confirmButton;

    public bool IsCard => true;

    public ListNameSheet(AppModel app, Purpose purpose)
    {
        this.app = app;
        this.purpose = purpose;
        name = StartingName(app, purpose);

        var column = new StackPanel();
        column.Children.Add(Sheet.CardTitle(Title));
        if (Line is { } line)
        {
            var words = Ui.Text(line, 13, Palette.Label2);
            words.LineHeight = 17;
            words.Margin = new Thickness(0, 3, 0, 0);
            words.TextWrapping = TextWrapping.Wrap;
            column.Children.Add(words);
        }
        (field, var chrome) = Sheet.NameField();
        field.Box.Text = name;
        field.Box.TextChanged += (_, _) =>
        {
            name = field.Box.Text;
            Show();
        };
        column.Children.Add(chrome);
        taken.LineHeight = 17;
        taken.Margin = new Thickness(0, 9, 0, 0);
        column.Children.Add(taken);

        var (buttons, main) = Sheet.CardButtons(Cancel, ConfirmTitle, Confirm);
        confirmButton = main;
        // The held line above is most of the gap already.
        buttons.Margin = new Thickness(0, 8, 0, 0);
        column.Children.Add(buttons);

        Content = Sheet.Frame(column, 420);
        IsTabStop = false;
        Show();
    }

    private static string StartingName(AppModel app, Purpose purpose) => purpose switch
    {
        Purpose.NewList => "",
        Purpose.Duplicate duplicate => app.List(duplicate.Id) is { } view ? app.UniqueListName(ListMaking.SuggestedName([app.ShortName(view)])) : "",
        Purpose.Rename rename => app.List(rename.Id)?.Name ?? "",
        _ => "",
    };

    private string Title => purpose switch
    {
        Purpose.NewList => "New list",
        Purpose.Duplicate => "Duplicate a list",
        _ => "Rename list",
    };

    private string? Line => purpose switch
    {
        Purpose.NewList newList => $"{app.Entry(newList.Adding)?.Title ?? "This question"} goes in it first.",
        Purpose.Duplicate duplicate => ListMaking.CopyNote(app.List(duplicate.Id) is { } view ? app.ShortName(view) : "the original"),
        _ => null,
    };

    private string ConfirmTitle => purpose switch
    {
        Purpose.NewList => "Create",
        Purpose.Duplicate => "Duplicate",
        _ => "Rename",
    };

    private string Trimmed => name.Trim();

    private bool IsTaken => purpose is Purpose.Rename rename ? app.IsListNameTaken(Trimmed, rename.Id) : app.IsListNameTaken(Trimmed);

    private bool CanConfirm => purpose is Purpose.Rename rename ? app.CanUseListName(Trimmed, rename.Id) : app.CanUseListName(Trimmed);

    /// The line under the field keeps its place when it has nothing to say, so the buttons don't move.
    private void Show()
    {
        taken.Opacity = IsTaken ? 1 : 0;
        // Unseen, it isn't read out either.
        AutomationProperties.SetAccessibilityView(taken, IsTaken ? AccessibilityView.Content : AccessibilityView.Raw);
        Sheet.Enable(confirmButton, CanConfirm);
    }

    public void Opened() => DispatcherQueue.TryEnqueue(() =>
    {
        field.Box.Focus(FocusState.Programmatic);
        field.Box.SelectAll();
    });

    public void Cancel() => app.ListSheet = null;

    public void Confirm()
    {
        if (!CanConfirm) return;
        switch (purpose)
        {
            case Purpose.NewList newList:
                app.AddToMyList(app.CreateList(Trimmed), newList.Adding);
                app.ListSheet = null;
                break;
            case Purpose.Duplicate duplicate:
                if (app.DuplicateList(duplicate.Id, Trimmed) is not { } id) return;
                app.ListSheet = null;
                app.Open(new AppModel.Route.List(id));
                break;
            case Purpose.Rename rename:
                app.RenameMyList(rename.Id, Trimmed);
                app.ListSheet = null;
                break;
        }
    }
}
