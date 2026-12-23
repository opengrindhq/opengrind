using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The top row of an open list: the way back, Pin, the goal and the rest of what can be done to it. Its controls are made once and follow the
/// list, so a card one of them opened stays while your progress changes.
public sealed partial class ListHeader : UserControl
{
    public const double RowHeight = 46;
    private readonly AppModel app;
    private readonly string id;
    private readonly TextBlock pinGlyph = Glyph("pin", 14);
    private readonly OpenGrindButton pin;
    private readonly OpenGrindButton make = new(OpenGrindButton.Words("Make this my goal", size: OpenGrindButton.Size.Page), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Page);
    private readonly OpenGrindButton goal;
    private readonly OpenGrindButton more = new(Glyph("ellipsis", 14), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Page, OpenGrindButton.GlyphInset);
    private CardPopover? card;

    /// In the accent, like every glyph of a page's own tools.
    internal static TextBlock Glyph(string symbol, double size, bool isBold = false)
    {
        var glyph = Ui.Image(symbol, size, Palette.AccentText);
        if (isBold) glyph.FontWeight = FontWeights.Bold;
        return glyph;
    }

    public ListHeader(AppModel app, string id)
    {
        this.app = app;
        this.id = id;
        IsTabStop = false;
        pin = new OpenGrindButton(pinGlyph, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Page, OpenGrindButton.GlyphInset);
        pin.Click += (_, _) => app.TogglePinnedList(id);
        make.Click += (_, _) => ShowGoal(make);
        goal = new OpenGrindButton(Ui.Row(7, Glyph("flag.fill", 12), OpenGrindButton.Words("Your goal", size: OpenGrindButton.Size.Page), Glyph("chevron.down", 9, isBold: true)),
            OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Page) { Stands = OpenGrindButton.Standing.Lit };
        AutomationProperties.SetName(goal, "Your goal");
        goal.Click += (_, _) => ShowGoal(goal);
        more.Click += (_, _) => ShowMenu();
        more.Help("More");
        AutomationProperties.SetName(more, "More");
        var actions = Ui.Row(8, pin, make, goal, more);
        foreach (var button in new[] { pin, make, goal, more })
        {
            button.HorizontalAlignment = HorizontalAlignment.Left;
            TopRow.Register(button);
        }
        CaptionArea.KeepClear(actions);
        var row = new Grid { Height = RowHeight, Padding = new Thickness(Metrics.PageMargin, 14, Metrics.PageMargin, 0) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        if (app.CanGoBack) row.Children.Add(new BackButton(app) { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center });
        Grid.SetColumn(actions, 1);
        row.Children.Add(actions);
        Content = row;
        HomeTourRequest.Shared.Follow(this, box =>
        {
            if (box is HomeTourRequest.BoxType.Goal) ShowGoal(goal.Visibility == Visibility.Visible ? goal : make);
            else if (box is HomeTourRequest.BoxType.Menu) ShowMenu();
            else card?.Close();
        });
        Update();
    }

    /// Follows the list: gone, pinned, the goal.
    public void Update()
    {
        var list = app.List(id);
        var isGoal = app.Progress.Goal?.List == id;
        var isPinned = app.IsPinnedList(id);
        var name = list is null ? "" : app.ShortName(list);
        static Visibility When(bool shows) => shows ? Visibility.Visible : Visibility.Collapsed;
        pin.Visibility = When(list is not null && !isGoal);
        make.Visibility = When(list is not null && !isGoal && app.CanBeGoal(list));
        goal.Visibility = When(list is not null && isGoal);
        more.Visibility = When(list is not null);
        pin.Stands = isPinned ? OpenGrindButton.Standing.Lit : OpenGrindButton.Standing.Rest;
        pinGlyph.Text = Ui.Image(isPinned ? "pin.fill" : "pin", 14, Palette.AccentText).Text;
        pin.Help(isPinned ? "Unpin from the sidebar" : "Pin to the sidebar");
        AutomationProperties.SetName(pin, isPinned ? $"Unpin {name}" : $"Pin {name}");
        pin.IsEnabled = make.IsEnabled = !app.ProgressIsReadOnly;
    }

    private void Open(OpenGrindButton button, UIElement body, Control? first = null)
    {
        var rest = button.Stands;
        if (rest == OpenGrindButton.Standing.Rest) button.Stands = OpenGrindButton.Standing.Held;
        card = CardPopover.Open(button, body, CardPopover.Edge.Trailing, first: first, closed: () => { if (button.Stands == OpenGrindButton.Standing.Held) button.Stands = rest; });
        if (card is null) button.Stands = rest;
    }

    private void ShowGoal(OpenGrindButton button)
    {
        void Shut() => card?.Close();
        if (app.List(id) is not { } list) return;
        var body = app.Progress.Goal is { } now && now.List == id ? GoalCard.Yours(app, now, Shut) : GoalCard.Make(app, list, Shut);
        Open(button, body, body.Main);
    }

    private void ShowMenu()
    {
        if (app.List(id) is not { } list) return;
        CardMenuItem Item(string title, Action action, bool isDestructive = false, bool saves = true) => new(title, () =>
        {
            card?.Close();
            action();
        }, isDestructive, isEnabled: !saves || !app.ProgressIsReadOnly);
        void Show(ListSheet sheet) => app.ListSheet = sheet;
        List<UIElement> items = list.IsMine
            ?
            [
                Item("Rename…", () => Show(new ListSheet.Rename(id))), Item("Bring in another list…", () => Show(new ListSheet.AddTo(id))),
                Item("Duplicate…", () => Show(new ListSheet.Duplicate(id))), CardMenuRule.Make(),
                Item("Delete…", () => { if (XamlRoot is { } root) _ = DeleteListDialog.Show(app, id, list.Name, root); }, isDestructive: true),
            ]
            : [Item("Duplicate…", () => Show(new ListSheet.Duplicate(id))), Item("Combine with others…", () => Show(new ListSheet.Combine(With: id)))];
        if (app.PageLink is { } page)
        {
            items.Add(CardMenuRule.Make());
            items.Add(Item("Copy link", () =>
            {
                var package = new Windows.ApplicationModel.DataTransfer.DataPackage();
                package.SetText(page.WebAddress);
                Windows.ApplicationModel.DataTransfer.Clipboard.SetContent(package);
            }, saves: false));
        }
        Open(more, new CardMenu(items));
    }
}

/// A filter over a list's rows, as a round-ended chip. With `opensMenu` it has a chevron.
public sealed partial class FilterPill : PlainButton
{
    private readonly TextBlock words;
    private readonly TextBlock? chevron;
    private readonly Border face;
    private bool isOn, hovering;

    public FilterPill(string title, Action action, bool opensMenu = false)
    {
        words = Ui.Text(title, 12.5, Palette.Label2, FontWeights.Medium);
        words.VerticalAlignment = VerticalAlignment.Center;
        var row = Ui.Row(6, words);
        if (opensMenu)
        {
            chevron = Ui.Image("chevron.down", 9, Palette.Label2);
            chevron.FontWeight = FontWeights.Bold;
            row.Children.Add(chevron);
        }
        // The rim takes its point from the padding, as CSS's border-box does.
        face = new Border { Height = 30, Padding = new Thickness(11, 0, 11, 0), CornerRadius = new CornerRadius(15), BorderThickness = new Thickness(1), Child = row };
        Content = face;
        HorizontalAlignment = HorizontalAlignment.Left;
        Click += (_, _) => action();
        Hover.Track(this, (h, _) => { hovering = h; Paint(); });
        Show(title, false);
    }

    public void Show(string title, bool isOn)
    {
        this.isOn = isOn;
        words.Text = title;
        AutomationProperties.SetName(this, title);
        AutomationProperties.SetItemStatus(this, isOn ? "On" : "");
        Paint();
    }

    private void Paint()
    {
        words.Foreground = isOn ? Palette.AccentText : hovering ? Palette.Label : Palette.Label2;
        words.FontWeight = Typefaces.Weight(isOn ? FontWeights.SemiBold : FontWeights.Medium);
        if (chevron is not null) chevron.Foreground = words.Foreground;
        face.Background = isOn ? Palette.AccentTint : hovering ? Palette.Raised : Palette.Panel;
        face.BorderBrush = isOn ? null : Palette.Line2;
    }
}
