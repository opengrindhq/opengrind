using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Step 3: one optional tip, the post exactly as the feed will show it, anonymous unless a name is chosen, and a closed fold for the exact day and
/// the location.
internal sealed class ShareReviewStep : UserControl, IShareStepView
{
    private readonly AppModel app;
    private readonly Func<ShareDraft> draft;
    private readonly Action<Action<ShareDraft>, bool> edit;
    private readonly PromptedField tip;
    private readonly ContentControl previewHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentControl nameHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly ContentControl detailsHost = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private bool showsDetails;

    public ShareReviewStep(AppModel app, Func<ShareDraft> draft, Action<Action<ShareDraft>, bool> edit)
    {
        this.app = app;
        this.draft = draft;
        this.edit = edit;
        Focusable = false;
        showsDetails = Draft.Precision == "day" || Draft.Location.Trim().Length > 0;
        const string prompt = "What they cared about, what you'd do differently…";
        tip = ShareUi.Field(prompt, Draft.Notes, text => { edit(d => d.Notes = text, false); RenderPreview(); });
        tip.Box.AcceptsReturn = true;
        tip.Box.TextWrapping = TextWrapping.Wrap;
        tip.Box.Margin = new Thickness(0, 6, 0, 6);
        tip.Box.MinHeight = 17 * 2;
        tip.Box.MaxHeight = 17 * 5;
        tip.Box.VerticalAlignment = VerticalAlignment.Top;
        tip.Margin = new Thickness(0, 9, 0, 0);
        var look = new ShareLabel("This is how it will look") { Margin = new Thickness(0, 24, 0, 0) };
        previewHost.Margin = new Thickness(0, 9, 0, 0);
        nameHost.Margin = new Thickness(0, 14, 0, 0);
        var line = Hairline.Make();
        line.Margin = new Thickness(0, 18, 0, 0);
        detailsHost.Margin = new Thickness(0, 4, 0, 0);
        var column = new StackPanel();
        column.Children.Add(new ShareLabel("One tip for the next person", optional: true));
        column.Children.Add(tip);
        column.Children.Add(look);
        column.Children.Add(previewHost);
        column.Children.Add(nameHost);
        column.Children.Add(line);
        column.Children.Add(detailsHost);
        Content = column;
        Redraw();
    }

    private ShareDraft Draft => draft();

    public void Redraw()
    {
        RenderPreview();
        RenderName();
        RenderDetails();
    }

    private void RenderPreview() => previewHost.Content = new FeedCard(app, ShareFlow.ExperienceFrom(Draft, 0), preview: true);

    private string AccountName => app.Account?.GithubName ?? "";

    private void RenderName()
    {
        var grid = new Grid { ColumnSpacing = 10 };
        grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        grid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Control link;
        if (Draft.Anonymous)
        {
            var words = new TextBlock { Foreground = Palette.Label, VerticalAlignment = VerticalAlignment.Center };
            Font.Ui(words, 13);
            words.Inlines?.Add(new Run("Show as "));
            words.Inlines?.Add(new Run("Anonymous") { FontWeight = FontWeight.SemiBold });
            grid.Children.Add(words);
            link = Link("Use my name instead", () => edit(d =>
            {
                d.Anonymous = false;
                if (d.ShownName.Trim().Length == 0) d.ShownName = AccountName;
            }, true));
        }
        else
        {
            var words = Ui.Text("Show as", 13, Palette.Label);
            words.VerticalAlignment = VerticalAlignment.Center;
            var prompt = AccountName.Length == 0 ? "A name" : AccountName;
            var field = ShareUi.Field(prompt, Draft.ShownName, text => { edit(d => d.ShownName = text, false); RenderPreview(); });
            field.Width = 220;
            var row = Ui.Row(10, words, field);
            grid.Children.Add(row);
            link = Link("Stay anonymous", () => edit(d => d.Anonymous = true, true));
        }
        link.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(link, 2);
        grid.Children.Add(link);
        nameHost.Content = grid;
    }

    private static Control Link(string title, Action action)
    {
        var words = Ui.Text(title, 12.5, Palette.AccentText, FontWeight.Medium);
        var button = new PlainButton { Content = words, HorizontalAlignment = HorizontalAlignment.Right };
        button.Click += (_, _) => action();
        AutomationProperties.SetName(button, title);
        return button;
    }

    private void RenderDetails()
    {
        var chevron = Ui.Image("chevron.right", 9.5, Palette.Label3);
        chevron.FontWeight = FontWeight.Bold;
        chevron.RenderTransformOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative);
        chevron.RenderTransform = new RotateTransform(showsDetails ? 90 : 0);
        var title = Ui.Text("More details", 13, Palette.Label, FontWeight.Medium);
        var line = Ui.Text("the exact day and the location, if you want them on the post", 12, Palette.Label3);
        line.MaxLines = 1;
        line.TextTrimming = TextTrimming.CharacterEllipsis;
        foreach (var t in new[] { title, line }) t.VerticalAlignment = VerticalAlignment.Center;
        var head = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 7, Height = 36, Background = Brushes.Transparent };
        head.Children.Add(chevron);
        head.Children.Add(title);
        head.Children.Add(line);
        var toggle = new PlainButton { Content = head, HorizontalAlignment = HorizontalAlignment.Stretch, HorizontalContentAlignment = HorizontalAlignment.Left };
        toggle.Click += (_, _) => { showsDetails = !showsDetails; RenderDetails(); };
        AutomationProperties.SetName(toggle, "More details");
        var column = new StackPanel { Spacing = 12 };
        column.Children.Add(toggle);
        if (showsDetails)
        {
            var d = Draft;
            var day = d.Precision == "day";
            var dayRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
            dayRow.Children.Add(new ShareChip(day ? "Exact day" : "Add the exact day", day, () => edit(x =>
            {
                x.Precision = x.Precision == "day" ? "month" : "day";
                if (x.Precision == "day" && x.Date > DateTimeOffset.UtcNow) x.Date = DateTimeOffset.UtcNow;
            }, true), day ? "checkmark" : "calendar"));
            if (day)
            {
                dayRow.Children.Add(new Dropdown("Share day", DayItems(), d.Date.UtcDateTime.Day, picked => SetDay((int)picked!), listWidth: 90, filterable: false)
                {
                    VerticalAlignment = VerticalAlignment.Center,
                });
                var month = Ui.Text(MonthName, 13, Palette.Label2);
                month.VerticalAlignment = VerticalAlignment.Center;
                dayRow.Children.Add(month);
            }
            var location = ShareUi.Field("City, or Remote", d.Location, text => { edit(x => x.Location = text, false); RenderPreview(); });
            location.Width = 260;
            location.HorizontalAlignment = HorizontalAlignment.Left;
            var fold = new StackPanel { Spacing = 14, Margin = new Thickness(17, 0, 0, 4) };
            fold.Children.Add(Ui.Column(8, new ShareLabel("Exact day", optional: true), dayRow));
            fold.Children.Add(Ui.Column(8, new ShareLabel("Location", optional: true), location));
            column.Children.Add(fold);
        }
        detailsHost.Content = column;
    }

    private string MonthName
    {
        get
        {
            var date = Draft.Date.UtcDateTime;
            return $"{CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(date.Month)} {date.Year}";
        }
    }

    private List<DropdownItem> DayItems()
    {
        var date = Draft.Date.UtcDateTime;
        var count = DateTime.DaysInMonth(date.Year, date.Month);
        var now = DateTimeOffset.UtcNow;
        return [.. Enumerable.Range(1, count).Select(day =>
            new DropdownItem(day, day.ToString(CultureInfo.InvariantCulture), IsEnabled: new DateTimeOffset(date.Year, date.Month, day, 0, 0, 0, TimeSpan.Zero) <= now))];
    }

    private void SetDay(int day)
    {
        var date = Draft.Date.UtcDateTime;
        var picked = new DateTimeOffset(date.Year, date.Month, day, 0, 0, 0, TimeSpan.Zero);
        var now = DateTimeOffset.UtcNow;
        edit(d => d.Date = picked < now ? picked : now, true);
    }
}
