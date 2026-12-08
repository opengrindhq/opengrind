using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The monthly plan and the 6-month pack side by side, each with its price and what it gives. Shown read-only (signed out), with
/// Choose on each (Account, no plan yet), or with the buy sheet's own buttons.
public sealed partial class PlanChoiceTiles : UserControl
{
    public enum Buttons { None, Choose, Buy }

    public PlanChoiceTiles(Buttons buttons, Action<PlanCheckoutKind>? choose = null)
    {
        var grid = new Grid { ColumnSpacing = 12 };
        for (var i = 0; i < PlanOffer.All.Count; i++)
        {
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var offer = PlanOffer.All[i];
            var tile = new PlanOfferTile(offer, buttons, () => choose?.Invoke(offer.Kind));
            Grid.SetColumn(tile, i);
            grid.Children.Add(tile);
        }
        Content = grid;
        IsTabStop = false;
    }
}

/// One offer: "Monthly plan", "$20 a month", its two lines, and its button.
public sealed partial class PlanOfferTile : UserControl
{
    public PlanOfferTile(PlanOffer offer, PlanChoiceTiles.Buttons buttons, Action action)
    {
        var column = new StackPanel();
        column.Children.Add(Ui.Text(offer.Name, 13, Palette.Label, FontWeights.SemiBold));
        var price = new TextBlock { Text = offer.Price, Foreground = Palette.Label };
        Font.Display(price, 28, FontWeights.Bold);
        var per = Ui.Text(offer.Per, 12.5, Palette.Label3);
        per.Margin = new Thickness(6, 0, 0, 4);
        per.VerticalAlignment = VerticalAlignment.Bottom;
        var priceRow = Ui.Row(0, price, per);
        priceRow.Margin = new Thickness(0, 4, 0, 0);
        column.Children.Add(priceRow);
        var bullets = new StackPanel { Spacing = 5, Margin = new Thickness(0, 8, 0, 0) };
        foreach (var bullet in offer.Bullets)
        {
            var dot = new Ellipse { Width = 4, Height = 4, Fill = Palette.Label3, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(1, 7, 0, 0) };
            var words = Ui.Text(bullet, 12.5, Palette.Label2);
            words.TextWrapping = TextWrapping.Wrap;
            var line = new Grid { ColumnSpacing = 8 };
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetColumn(words, 1);
            line.Children.Add(dot);
            line.Children.Add(words);
            bullets.Children.Add(line);
        }
        column.Children.Add(bullets);
        var monthly = offer.Kind == PlanCheckoutKind.Monthly;
        OpenGrindButton? button = buttons switch
        {
            PlanChoiceTiles.Buttons.Choose => Button("Choose", monthly ? OpenGrindButton.Kind.Primary : OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium),
            PlanChoiceTiles.Buttons.Buy => Button(offer.BuyTitle, monthly ? OpenGrindButton.Kind.Primary : OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium),
            _ => null,
        };
        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.Children.Add(column);
        if (button is not null)
        {
            button.Click += (_, _) => action();
            if (buttons == PlanChoiceTiles.Buttons.Buy) button.HorizontalAlignment = HorizontalAlignment.Stretch;
            else button.HorizontalAlignment = HorizontalAlignment.Left;
            button.Margin = new Thickness(0, buttons == PlanChoiceTiles.Buttons.Buy ? 14 : 12, 0, 0);
            Grid.SetRow(button, 1);
            grid.Children.Add(button);
        }
        // The buy sheet's monthly tile is the one it leads with.
        var leads = buttons == PlanChoiceTiles.Buttons.Buy && monthly;
        Content = new Border
        {
            Padding = new Thickness(14), Background = Palette.Card, CornerRadius = new CornerRadius(10), Child = grid,
            BorderBrush = leads ? Palette.AccentColor : Palette.Line2, BorderThickness = new Thickness(leads ? 1.5 : 1),
        };
        IsTabStop = false;
    }

    private static OpenGrindButton Button(string text, OpenGrindButton.Kind kind, OpenGrindButton.Size size) =>
        new(OpenGrindButton.Words(text, kind, size), kind, size);
}
