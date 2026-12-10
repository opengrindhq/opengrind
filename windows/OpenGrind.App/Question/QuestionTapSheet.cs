using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using OpenGrind.Session;

namespace OpenGrind.App;

/// What "I was asked this too" sends. Kept by the page, so a form filled before signing in is still there after.
public sealed record TapDraft
{
    public string? Company { get; set; }
    public string Month { get; set; } = EvidenceDate.Month(DateTimeOffset.Now);
    /// A stage of the taxonomy, the word the catalog keeps.
    public string Round { get; set; } = "loop";
    public string Level { get; set; } = "";
    public string Location { get; set; } = "";
    public string Variant { get; set; } = "";

    /// Back to a fresh draft, as the Mac's `draft = TapDraft()`: the page holds this one.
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

/// "I was asked this too": a company, a month and a round, and optionally the level, the place and what was different. Signing in is
/// asked for only when it's sent.
public sealed partial class QuestionTapSheet : ContentDialog
{
    private readonly AppModel app;
    private readonly string questionID;
    /// The page's: what is chosen here is still there when the sheet opens again.
    private readonly TapDraft draft;
    private bool isSending;
    private string? problem;
    private bool isDone;
    private readonly StackPanel form;
    private readonly ContentPresenter status = new() { Margin = new Thickness(0, 14, 0, 0) };
    private readonly Grid footer = new() { ColumnSpacing = 10, Margin = new Thickness(0, 16, 0, 0) };

    /// This month and the eleven before it, newest first.
    private static List<string> Months
    {
        get
        {
            var months = EvidenceDate.RecentMonths(12);
            months.Reverse();
            return months;
        }
    }

    public QuestionTapSheet(AppModel app, string questionID, TapDraft draft)
    {
        this.app = app;
        this.questionID = questionID;
        this.draft = draft;
        var icon = new Border { Width = 40, Height = 40, CornerRadius = new CornerRadius(11), Background = Palette.AccentTint, Child = Ui.Image("plus.bubble", 17, Palette.AccentText) };
        var title = new TextBlock { Text = "I was asked this too", Foreground = Palette.Label };
        Font.Display(title, 20, FontWeights.Bold);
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
            Padding = new Thickness(14, 0, 14, 0), CornerRadius = new CornerRadius(12), Background = Palette.Card, BorderBrush = Palette.Line, BorderThickness = new Thickness(1),
            Child = form, Margin = new Thickness(0, 20, 0, 0),
        };

        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var accelerator = new KeyboardAccelerator { Key = Windows.System.VirtualKey.Escape };
        accelerator.Invoked += (_, e) => { e.Handled = true; Hide(); };
        KeyboardAccelerators.Add(accelerator);

        var column = Ui.Column(0, head, card, status, footer);
        column.Width = 520 - 52;
        Content = column;
        Background = Palette.Panel;
        RequestedTheme = Palette.IsDark ? ElementTheme.Dark : ElementTheme.Light;
        Resources["ContentDialogPadding"] = new Thickness(26);
        Resources["ContentDialogMaxWidth"] = 520.0;
        ShowFooter();
    }

    /// What was said of the last try, and the buttons as things stand.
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
            cancel.Click += (_, _) => Hide();
            Grid.SetColumn(cancel, 1);
            footer.Children.Add(cancel);
        }
        var words = OpenGrindButton.Words(isDone ? "Done" : signedOut ? "Sign in to add" : "Add", OpenGrindButton.Kind.Primary);
        UIElement label = isSending
            ? Ui.Row(6, new Microsoft.UI.Xaml.Controls.ProgressRing { IsActive = true, Width = 12, Height = 12, Foreground = Palette.OnAccent }, words)
            : words;
        var add = new OpenGrindButton(label, OpenGrindButton.Kind.Primary)
        {
            // Signed out it only asks to sign in, and the form waits here for the company.
            IsEnabled = isDone || !(isSending || (!signedOut && draft.Company is null)),
        };
        add.Click += (_, _) => PrimaryAction();
        Grid.SetColumn(add, 2);
        footer.Children.Add(add);
    }

    private static StackPanel StatusLine(string symbol, Microsoft.UI.Xaml.Media.Brush tint, string text)
    {
        var words = Ui.Text(text, 12.5, Palette.Label);
        words.TextWrapping = TextWrapping.Wrap;
        words.IsTextSelectionEnabled = true;
        return Ui.Row(7, Ui.Image(symbol, 12.5, tint), words);
    }

    private async void PrimaryAction()
    {
        if (isDone)
        {
            Hide();
            return;
        }
        if (app.Account is null)
        {
            Hide();
            // After the sheet has gone: one sheet at a time.
            await Task.Delay(350);
            app.RequestSignIn("to add that you were asked this");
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

    private static Grid Row(string label, UIElement control)
    {
        var row = new Grid { MinHeight = 46, ColumnSpacing = 14 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(76) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var words = Ui.Text(label, 12.5, Palette.Label2, FontWeights.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(words);
        if (control is FrameworkElement c) c.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn((FrameworkElement)control, 1);
        row.Children.Add(control);
        return row;
    }

    private static UIElement Picker(string title, List<DropdownItem> items, string selection, Action<string> chosen) =>
        new Dropdown(title, items, selection, choice => { if (choice is string value) chosen(value); }, filterable: false);

    private static UIElement Field(string prompt, string text, Action<string> changed)
    {
        var field = new PromptedField(prompt, prompt);
        field.Box.Text = text;
        field.Box.TextChanged += (_, _) => changed(field.Box.Text);
        return field;
    }
}
