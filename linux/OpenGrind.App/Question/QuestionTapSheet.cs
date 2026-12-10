using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using OpenGrind.Session;

namespace OpenGrind.App;

public sealed record TapDraft
{
    public string? Company { get; set; }
    public string Month { get; set; } = EvidenceDate.Month(DateTimeOffset.Now);
    public string Round { get; set; } = "loop";
    public string Level { get; set; } = "";
    public string Location { get; set; } = "";
    public string Variant { get; set; } = "";

    public void Reset()
    {
        var fresh = new TapDraft();
        Company = fresh.Company;
        Month = fresh.Month;
        Round = fresh.Round;
        Level = fresh.Level;
        Location = fresh.Location;
        Variant = fresh.Variant;
    }
}

/// "I was asked this too": a company, a month and a round, and optionally the level, location and variant.
public sealed class QuestionTapSheet : UserControl, ISheetView
{
    private readonly AppModel app;
    private readonly string questionID;
    private readonly TapDraft draft;
    private readonly Action close;
    private bool isSending;
    private string? problem;
    private bool isDone;
    private readonly StackPanel form;
    private readonly ContentControl status = new() { Margin = new Thickness(0, 14, 0, 0) };
    private readonly Grid footer = new() { ColumnSpacing = 10, Margin = new Thickness(0, 16, 0, 0) };

    public static async Task Show(AppModel app, string questionID, TapDraft draft, Panel host)
    {
        var dialog = new SheetDialog(host);
        dialog.Present(new QuestionTapSheet(app, questionID, draft, dialog.Hide));
        await dialog.ShowAsync();
    }

    private static List<string> Months
    {
        get
        {
            var months = EvidenceDate.RecentMonths(12);
            months.Reverse();
            return months;
        }
    }

    public QuestionTapSheet(AppModel app, string questionID, TapDraft draft, Action close)
    {
        this.app = app;
        this.questionID = questionID;
        this.draft = draft;
        this.close = close;

        var icon = new Border { Width = 40, Height = 40, CornerRadius = new CornerRadius(11), Background = Palette.AccentTint, Child = Ui.Image("plus.bubble", 17, Palette.AccentText) };
        var title = new TextBlock { Text = "I was asked this too", Foreground = Palette.Label };
        Font.Display(title, 20, FontWeight.Bold);
        var line = Ui.Text($"{app.Entry(questionID)?.Title ?? "This question"}: one time a company asked it, added to its counts.", 12.5, Palette.Label2);
        line.TextWrapping = TextWrapping.Wrap;
        line.MaxLines = 2;
        var head = Ui.Row(12, icon, Ui.Column(3, title, line));

        var companies = (app.Repo?.Companies() ?? []).Select(c => new DropdownItem(c.Id, c.Name)).ToList();
        form = Ui.Column(0,
            Row("Company", new Dropdown("Company", companies, draft.Company, choice => { draft.Company = choice as string; ShowFooter(); }, placeholder: "Choose a company",
                listWidth: 240, filterable: true, searchesNames: true)),
            Hairline.Make(),
            Row("Month", Picker("Month", [.. Months.Select(m => new DropdownItem(m, MonthName.Title(m)))], draft.Month, m => draft.Month = m)),
            Hairline.Make(),
            Row("Round", Picker("Round", [.. RoundWords.Stages.Select(s => new DropdownItem(s.Id, s.Name))], draft.Round, r => draft.Round = r)),
            Hairline.Make(),
            Row("Level", Field("Optional, e.g. SDE II", draft.Level, t => draft.Level = t)),
            Hairline.Make(),
            Row("Location", Field("Optional, e.g. Bengaluru", draft.Location, t => draft.Location = t)),
            Hairline.Make(),
            Row("Variant", Field("Optional: what was different", draft.Variant, t => draft.Variant = t)));
        var card = new Border
        {
            Padding = new Thickness(14, 0, 14, 0),
            CornerRadius = new CornerRadius(12),
            Background = Palette.Card,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = form,
            Margin = new Thickness(0, 20, 0, 0),
        };

        footer.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        footer.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        footer.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));

        var column = Ui.Column(0, head, card, status, footer);
        Content = new Border { Width = 520, Padding = new Thickness(26), Child = column };
        Focusable = false;
        ShowFooter();
    }

    public void Opened() { }
    public void Cancel() => close();
    public void Confirm() { }

    private void ShowFooter()
    {
        form.IsHitTestVisible = !isSending && !isDone;
        form.Opacity = isSending || isDone ? 0.55 : 1;
        status.Content = isDone
            ? StatusLine("checkmark.circle.fill", Palette.Positive, "Added. Thank you.")
            : problem is { } said ? StatusLine("exclamationmark.triangle.fill", Palette.Negative, said) : null;

        footer.Children.Clear();
        var signedOut = app.Account is null;
        if (signedOut || (draft.Company is null && !isDone))
        {
            var why = Ui.Text(signedOut ? "Adding needs a sign-in with Google or GitHub. Reading and practicing never do." : "Choose a company first.", 11.5, Palette.Label3);
            why.TextWrapping = TextWrapping.Wrap;
            why.VerticalAlignment = VerticalAlignment.Center;
            footer.Children.Add(why);
        }
        if (!isDone)
        {
            var cancel = new OpenGrindButton(OpenGrindButton.Words("Cancel"));
            cancel.Click += (_, _) => close();
            Grid.SetColumn(cancel, 1);
            footer.Children.Add(cancel);
        }
        var words = OpenGrindButton.Words(isDone ? "Done" : signedOut ? "Sign in to add" : "Add", OpenGrindButton.Kind.Primary);
        Control label = isSending ? Ui.Row(6, new ProgressRing(0.65) { Width = 12, Height = 12 }, words) : words;
        var add = new OpenGrindButton(label, OpenGrindButton.Kind.Primary)
        {
            IsEnabled = isDone || !(isSending || (!signedOut && draft.Company is null)),
        };
        add.Click += (_, _) => PrimaryAction();
        Grid.SetColumn(add, 2);
        footer.Children.Add(add);
    }

    private static StackPanel StatusLine(string symbol, IBrush tint, string text)
    {
        var words = Ui.Text(text, 12.5, Palette.Label);
        words.TextWrapping = TextWrapping.Wrap;
        return Ui.Row(7, Ui.Image(symbol, 12.5, tint), words);
    }

    private async void PrimaryAction()
    {
        if (isDone) { close(); return; }
        if (app.Account is null)
        {
            close();
            DispatcherTimer.RunOnce(() => app.RequestSignIn("to add that you were asked this"), TimeSpan.FromMilliseconds(100));
            return;
        }
        if (draft.Company is not { } company) return;
        isSending = true;
        problem = null;
        ShowFooter();
        static string? Optional(string text) => text.Trim() is { Length: > 0 } trimmed ? trimmed : null;
        try
        {
            await app.Tap(questionID, company, draft.Month, draft.Round, Optional(draft.Level), Optional(draft.Location), Optional(draft.Variant));
            isDone = true;
            draft.Reset();
        }
        catch (Exception error)
        {
            problem = error.Message;
        }
        finally
        {
            isSending = false;
            ShowFooter();
        }
    }

    private static Grid Row(string label, Control control)
    {
        var row = new Grid { MinHeight = 46, ColumnSpacing = 14 };
        row.ColumnDefinitions.Add(new ColumnDefinition(76, GridUnitType.Pixel));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        var words = Ui.Text(label, 12.5, Palette.Label2, FontWeight.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(words);
        control.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(control, 1);
        row.Children.Add(control);
        return row;
    }

    private static Control Picker(string title, List<DropdownItem> items, string selection, Action<string> chosen) =>
        new Dropdown(title, items, selection, choice => { if (choice is string value) chosen(value); }, filterable: false);

    private static Control Field(string prompt, string text, Action<string> changed)
    {
        var field = new PromptedField(prompt, prompt);
        field.Box.Text = text;
        field.Box.TextChanged += (_, _) => changed(field.Box.Text ?? "");
        return field;
    }
}
