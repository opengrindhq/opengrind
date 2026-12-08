using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using OpenGrind.Session;

namespace OpenGrind.App;

/// After Share: thanks, what happens next, what the post adds (from the post itself), and the way back to practice.
internal sealed partial class ShareDoneView : UserControl
{
    public ShareDoneView(AppModel app, Experience post)
    {
        var adds = ShareFlow.AddsOf(post);
        var company = app.CompanyName(post.Company);
        var tick = Ui.Image("checkmark.circle.fill", 34, Palette.Positive);
        var title = new TextBlock { Text = "Thanks, it's on its way", Foreground = Palette.Label, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 12, 0, 0) };
        Font.Display(title, 22, FontWeights.Bold);
        var line = Ui.Text("We'll tell you when it's live, usually within the hour.", 13, Palette.Label2);
        line.HorizontalAlignment = HorizontalAlignment.Center;
        line.Margin = new Thickness(0, 5, 0, 0);

        var lines = new StackPanel { Spacing = 10 };
        lines.Children.Add(new ShareLabel("What your post adds"));
        if (adds.Asked > 0)
            lines.Children.Add(Line("chart.line.uptrend.xyaxis", Palette.Positive, $"{Format.Count(adds.Asked, "question")} {(adds.Asked == 1 ? "gets" : "get")} a new “asked at {company}”"));
        if (adds.New > 0)
            lines.Children.Add(Line("plus", Palette.AccentText, $"{Format.Count(adds.New, "new question")} {(adds.New == 1 ? "goes" : "go")} to the catalog for review"));
        lines.Children.Add(Line("person.2", Palette.Label2, $"Shows on {company}'s page and in the feed"));
        var box = new Border
        {
            Width = 420, Padding = new Thickness(16, 14, 16, 14), CornerRadius = new CornerRadius(11), Background = Palette.Raised, BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1), Child = lines, Margin = new Thickness(0, 22, 0, 0), HorizontalAlignment = HorizontalAlignment.Center,
        };

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 20, 0, 0) };
        if (adds.Asked > 0) buttons.Children.Add(ShareUi.Button("Practise what you were asked", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium, () => app.Practise(post)));
        buttons.Children.Add(ShareUi.Button("See your post", adds.Asked > 0 ? OpenGrindButton.Kind.Secondary : OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium, () =>
        {
            app.Go(AppModel.Section.Feed);
            app.Open(new AppModel.Route.Experience(app.CurrentPostID(post.Id)));
        }));

        var column = new StackPanel { HorizontalAlignment = HorizontalAlignment.Stretch, Padding = new Thickness(Metrics.PageMargin, 96, Metrics.PageMargin, 40) };
        column.Children.Add(tick);
        column.Children.Add(title);
        column.Children.Add(line);
        column.Children.Add(box);
        column.Children.Add(buttons);
        Content = new ScrollViewer { Content = column, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, HorizontalScrollMode = ScrollMode.Disabled };
        IsTabStop = false;
    }

    private static FrameworkElement Line(string symbol, Brush tint, string text)
    {
        var icon = Ui.Image(symbol, 12, tint);
        icon.FontWeight = FontWeights.SemiBold;
        icon.Width = 16;
        icon.VerticalAlignment = VerticalAlignment.Top;
        icon.Margin = new Thickness(0, 2, 0, 0);
        var words = Ui.Text(text, 13, Palette.Label);
        words.TextWrapping = TextWrapping.Wrap;
        var row = new Grid { ColumnSpacing = 9 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(words, 1);
        row.Children.Add(icon);
        row.Children.Add(words);
        return row;
    }
}
