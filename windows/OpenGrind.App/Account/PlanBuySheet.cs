using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// "Get the OpenGrind plan": the two offers with their prices, then "Finish paying in your browser" while the payment company's page is open, then
/// "You're on the monthly plan" once the purchase is seen. Paying happens in the browser; the sheet looks again when the app comes back to the front
/// (`BecameActive` asks for the plan while this sheet is up) and on Check now. It opens over whatever was open and returns to it.
public sealed partial class PlanBuySheet : UserControl, ISheetView
{
    private abstract record Stage
    {
        private Stage() { }
        public sealed record Choose : Stage;
        public sealed record Paying(PlanCheckoutKind Kind) : Stage;
        public sealed record Done(PlanCheckoutKind Kind) : Stage;
    }

    private readonly AppModel app;
    private readonly PlanBuyRequest request;
    private readonly Action close;
    private Stage stage = new Stage.Choose();
    /// The plan as it was when paying began, to tell the purchase from what was there.
    private PlanState? before;
    private readonly StackPanel column = new() { Padding = new Thickness(22), Background = Palette.Panel };

    public PlanBuySheet(AppModel app, PlanBuyRequest request, Action close)
    {
        this.app = app;
        this.request = request;
        this.close = close;
        Content = column;
        IsTabStop = false;
        // A tour's sample opens on the stage it pictures, and pays for nothing.
        switch (SampleAccount.TakeStage(app))
        {
            case "paying":
                before = app.Plan;
                stage = new Stage.Paying(PlanCheckoutKind.Monthly);
                break;
            case "done": stage = new Stage.Done(PlanCheckoutKind.Monthly); break;
        }
        Render();
        WhileShown.Attach(this, app, Changed);
    }

    public void Opened()
    {
        if (request.Kind is { } kind && stage is Stage.Choose) Pay(kind);
    }

    public void Cancel() => Close();

    public void Confirm()
    {
        switch (stage)
        {
            case Stage.Paying: _ = Check(); break;
            case Stage.Done: StartLearning(); break;
        }
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        // A plan seen again (the app came back to the front, or Check now) may show what was bought.
        if (e.PropertyName == nameof(AppModel.Plan)) Seen();
        if (e.PropertyName is nameof(AppModel.PlanProblem) or nameof(AppModel.IsPlanBusy) && stage is Stage.Paying) Render();
    }

    private void Set(Stage next)
    {
        stage = next;
        Render();
    }

    private void Render()
    {
        column.Children.Clear();
        switch (stage)
        {
            case Stage.Choose: Choose(); break;
            case Stage.Paying paying: Paying(paying.Kind); break;
            case Stage.Done done: Bought(done.Kind); break;
        }
        column.Width = stage is Stage.Choose ? 560 : 500;
    }

    // Stages

    private void Choose()
    {
        var title = new TextBlock { Text = "Get the OpenGrind plan", Foreground = Palette.Label, VerticalAlignment = VerticalAlignment.Center };
        Font.Display(title, 18, FontWeights.Bold);
        column.Children.Add(Ui.Row(12, new BrandGlyph(), title));
        var tiles = new PlanChoiceTiles(PlanChoiceTiles.Buttons.Buy, Pay) { Margin = new Thickness(0, 16, 0, 0) };
        column.Children.Add(tiles);
        var included = Ui.Text(PlanOffer.IncludedLine, 11.5, Palette.Label3);
        included.TextWrapping = TextWrapping.Wrap;
        included.Margin = new Thickness(0, 12, 0, 0);
        column.Children.Add(included);
        var cancel = Button("Cancel", OpenGrindButton.Kind.Secondary, Close);
        cancel.HorizontalAlignment = HorizontalAlignment.Right;
        cancel.Margin = new Thickness(0, 16, 0, 0);
        column.Children.Add(cancel);
    }

    private void Paying(PlanCheckoutKind kind)
    {
        var chip = Chip(Ui.Image("creditcard", 16, Palette.AccentText), Palette.AccentTint);
        var title = new TextBlock { Text = "Finish paying in your browser", Foreground = Palette.Label };
        Font.Display(title, 17, FontWeights.Bold);
        var wait = Ui.Row(6, Ui.Spinner(14), Ui.Text("We'll pick it up here as soon as it's done.", 12, Palette.Label2));
        var head = new Grid { ColumnSpacing = 12 };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var words = Ui.Column(4, title, wait);
        Grid.SetColumn(words, 1);
        head.Children.Add(chip);
        head.Children.Add(words);
        column.Children.Add(head);
        if (app.PlanProblem is { } problem)
        {
            var line = Ui.Text(problem, 12, Palette.Warning);
            line.TextWrapping = TextWrapping.Wrap;
            line.Margin = new Thickness(52, 10, 0, 0);
            column.Children.Add(line);
        }
        var buttons = new Grid { Margin = new Thickness(0, 20, 0, 0), ColumnSpacing = 8 };
        buttons.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        buttons.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        buttons.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        buttons.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var cancel = Button("Cancel", OpenGrindButton.Kind.Ghost, Close);
        var again = new PlanPageButton(app, "Open the payment page again", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium,
            kind == PlanCheckoutKind.Monthly ? PlanChoiceSheet.Choice.GetMonthly : PlanChoiceSheet.Choice.BuyPack, () => _ = app.OpenCheckout(kind), external: true);
        var check = Button("Check now", OpenGrindButton.Kind.Primary, () => _ = Check());
        check.IsEnabled = !app.IsPlanBusy;
        Grid.SetColumn(again, 2);
        Grid.SetColumn(check, 3);
        buttons.Children.Add(cancel);
        buttons.Children.Add(again);
        buttons.Children.Add(check);
        column.Children.Add(buttons);
    }

    private void Bought(PlanCheckoutKind kind)
    {
        var words = PlanWords.BoughtWords(kind, app.Plan);
        var mark = Ui.Image("checkmark", 16, Palette.Positive);
        mark.FontWeight = FontWeights.Bold;
        var title = new TextBlock { Text = words.Title, Foreground = Palette.Label, VerticalAlignment = VerticalAlignment.Center };
        Font.Display(title, 17, FontWeights.Bold);
        column.Children.Add(Ui.Row(12, Chip(mark, Palette.PositiveFill), title));
        var bar = Ui.Column(6, new PlanBar(words.Fraction), Ui.Text(words.Bar, 11.5, Palette.Label3));
        bar.Margin = new Thickness(52, 16, 0, 0);
        column.Children.Add(bar);
        var done = Button("Done", OpenGrindButton.Kind.Secondary, Close);
        var start = Button("Start learning", OpenGrindButton.Kind.Primary, StartLearning);
        var buttons = Ui.Row(8, done, start);
        buttons.HorizontalAlignment = HorizontalAlignment.Right;
        buttons.Margin = new Thickness(0, 20, 0, 0);
        column.Children.Add(buttons);
    }

    // Doing

    /// Opens the payment page for `kind` and waits for it here.
    private void Pay(PlanCheckoutKind kind)
    {
        before = app.Plan;
        Set(new Stage.Paying(kind));
        _ = app.OpenCheckout(kind);
    }

    /// Asks for the plan again; once it shows what was bought, says so.
    private async Task Check()
    {
        if (stage is not Stage.Paying) return;
        await app.RefreshPlan();
        Seen();
    }

    private void Seen()
    {
        if (stage is not Stage.Paying paying || !PlanWords.ShowsPurchase(paying.Kind, before, app.Plan)) return;
        app.SettleChoice(onPlan: true);
        Set(new Stage.Done(paying.Kind));
    }

    /// Back to where the sheet was opened: over a start sheet that is still there, else to the questions to pick one.
    private void StartLearning()
    {
        Close();
        if (app.Setup is null && app.CanStartSomethingNew) app.Go(AppModel.Section.Explore);
    }

    private void Close()
    {
        app.PlanBuy = null;
        close();
    }

    private static Border Chip(UIElement glyph, Microsoft.UI.Xaml.Media.Brush fill) =>
        new() { Width = 40, Height = 40, CornerRadius = new CornerRadius(11), Background = fill, Child = glyph, VerticalAlignment = VerticalAlignment.Top };

    private static OpenGrindButton Button(string text, OpenGrindButton.Kind kind, Action action)
    {
        var button = new OpenGrindButton(OpenGrindButton.Words(text, kind, OpenGrindButton.Size.Medium), kind, OpenGrindButton.Size.Medium);
        button.Click += (_, _) => action();
        return button;
    }
}
