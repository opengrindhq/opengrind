using System.ComponentModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The quiet row under Settings: signed out, a muted "Sign in"; signed in, the monogram and first name, and on the plan a small meter.
/// Clicking opens `AccountPopover` as a flyout above the row.
public sealed class SidebarAccountRow : PlainButton
{
    private readonly AppModel app;
    private readonly Border tile = new() { Height = 34, CornerRadius = new CornerRadius(8), Padding = new Thickness(8, 0, 8, 0) };
    private Flyout? flyout;
    private TextBlock? signedOutLabel;
    private bool hovering;

    /// The popover content currently shown on screen (used by tours and tests).
    internal static AccountPopover? OpenPopover { get; private set; }

    public SidebarAccountRow(AppModel app)
    {
        this.app = app;
        Content = tile;
        Click += (_, _) =>
        {
            if (app.Account is null) app.RequestSignIn(null);
            else app.IsAccountPopoverPresented = !app.IsAccountPopoverPresented;
        };
        Hover.Track(this, (h, _) => { hovering = h; Paint(); });
        Draw();
        WhileShown.Attach(this, app, Changed);
        AttachedToVisualTree += (_, _) => ShowPopover();
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.Account) or nameof(AppModel.Plan) or nameof(AppModel.PlanBase) or nameof(AppModel.OffersPlan)) Draw();
        if (e.PropertyName is nameof(AppModel.IsAccountPopoverPresented) or nameof(AppModel.Account)) ShowPopover();
    }

    private void Draw()
    {
        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        row.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        TextBlock name;
        signedOutLabel = null;
        if (app.Account is { } account)
        {
            row.Children.Add(new AccountMonogram(account, 22) { VerticalAlignment = VerticalAlignment.Center });
            name = Ui.Text(AccountWords.FirstName(account), 13, Palette.Label, FontWeight.Medium);
            if (app.PlanGlance is { } glance)
            {
                var meter = new PlanMeter(glance.PercentLeft, glance.IsLow) { VerticalAlignment = VerticalAlignment.Center };
                Grid.SetColumn(meter, 2);
                row.Children.Add(meter);
            }
            this.Help("Your account and plan");
            AutomationProperties.SetName(this, AccountWords.Name(account));
        }
        else
        {
            var icon = Ui.Image("person.crop.circle", 16, Palette.Label3);
            icon.Width = 22;
            row.Children.Add(icon);
            name = Ui.Text("Sign in", 13, Palette.Label3, FontWeight.Medium);
            signedOutLabel = name;
            this.Help("Sign in to OpenGrind");
            AutomationProperties.SetName(this, "Sign in");
        }
        name.VerticalAlignment = VerticalAlignment.Center;
        name.TextTrimming = TextTrimming.CharacterEllipsis;
        Grid.SetColumn(name, 1);
        row.Children.Add(name);
        tile.Child = row;
        Paint();
    }

    private void Paint()
    {
        tile.Background = app.IsAccountPopoverPresented && app.Account is not null ? Palette.FillStrong : hovering ? Palette.Fill : Brushes.Transparent;
        if (app.Account is null && signedOutLabel is not null)
            signedOutLabel.Foreground = hovering ? Palette.Label2 : Palette.Label3;
    }

    private void ShowPopover()
    {
        Paint();
        var shows = app.IsAccountPopoverPresented && app.Account is not null;
        if (shows && flyout is null && VisualRoot is not null)
        {
            var popover = new AccountPopover(app);
            var card = new Border
            {
                Background = Palette.Menu,
                BorderBrush = Palette.Line2,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                BoxShadow = new BoxShadows(new BoxShadow { Blur = 18, OffsetY = 6, Color = Palette.DropShadow.Color }),
                Child = popover,
            };
            var made = new Flyout { Content = card, Placement = PlacementMode.Top };
            made.Closed += (_, _) =>
            {
                if (flyout == made) flyout = null;
                if (ReferenceEquals(OpenPopover, popover)) OpenPopover = null;
                app.IsAccountPopoverPresented = false;
            };
            flyout = made;
            OpenPopover = popover;
            made.ShowAt(this);
        }
        else if (!shows && flyout is { } open)
        {
            flyout = null;
            OpenPopover = null;
            open.Hide();
        }
    }
}

/// Who is signed in, the plan's use with its reset day, and the ways to Account and to sign out.
public sealed class AccountPopover : UserControl
{
    private readonly AppModel app;

    public AccountPopover(AppModel app)
    {
        this.app = app;
        Width = 260;
        Focusable = false;
        Draw();
        WhileShown.Attach(this, app, (_, e) =>
        {
            if (e.PropertyName is nameof(AppModel.Account) or nameof(AppModel.Plan)) Draw();
        });
    }

    private void Draw()
    {
        var column = new StackPanel();
        if (app.Account is { } account)
        {
            var who = Ui.Column(1, Ui.Text(AccountWords.Name(account), 13.5, Palette.Label, FontWeight.SemiBold), Ui.Text(AccountWords.HandleLine(account), 11.5, Palette.Label3));
            who.VerticalAlignment = VerticalAlignment.Center;
            var head = Ui.Row(12, new AccountMonogram(account, 36), who);
            head.Margin = new Thickness(14);
            column.Children.Add(head);
        }
        if (app.PlanGlance is { } glance)
        {
            column.Children.Add(Hairline.Make());
            var plan = new StackPanel { Spacing = 7, Margin = new Thickness(14) };
            plan.Children.Add(Ui.Text(glance.Title, 12.5, Palette.Label, FontWeight.Medium));
            plan.Children.Add(new PlanBar(glance.Fraction, glance.IsLow, 5));
            plan.Children.Add(Ui.Text(glance.Line, 11.5, glance.IsLow ? Palette.Warning : Palette.Label3));
            if (glance.IsLow)
            {
                plan.Children.Add(new TextLink("Buy a pack", () =>
                {
                    app.IsAccountPopoverPresented = false;
                    app.OpenPlanBuy(PlanCheckoutKind.Pack);
                }));
            }
            else if (glance.PackLeft is { } packLeft && glance.PackFraction is { } fraction)
            {
                var pack = new Grid { Margin = new Thickness(0, 4, 0, 0) };
                pack.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
                pack.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
                var left = Ui.Text(packLeft, 11.5, Palette.Label3);
                Grid.SetColumn(left, 1);
                pack.Children.Add(Ui.Text("Pack", 12.5, Palette.Label, FontWeight.Medium));
                pack.Children.Add(left);
                plan.Children.Add(pack);
                plan.Children.Add(new PlanBar(fraction, height: 5));
            }
            column.Children.Add(plan);
        }
        column.Children.Add(Hairline.Make());
        var items = new StackPanel { Spacing = 2, Margin = new Thickness(6) };
        items.Children.Add(new PopoverItem("gearshape", "Account and plan…", () =>
        {
            app.IsAccountPopoverPresented = false;
            app.ShowSettings(SettingsPane.Account);
        }));
        items.Children.Add(new PopoverItem("rectangle.portrait.and.arrow.right", "Sign out", () =>
        {
            app.IsAccountPopoverPresented = false;
            app.IsSignOutConfirmPresented = true;
        }) { IsEnabled = app.CanSwitchAccount });
        column.Children.Add(items);
        Content = column;
    }
}

/// A menu-like row in the popover: hover lights it.
public sealed class PopoverItem : PlainButton
{
    private readonly Border face;
    private readonly TextBlock words;

    public PopoverItem(string systemImage, string title, Action action)
    {
        var icon = Ui.Image(systemImage, 13, Palette.Label2);
        icon.Width = 18;
        words = Ui.Text(title, 13, Palette.Label);
        words.VerticalAlignment = VerticalAlignment.Center;
        face = new Border
        {
            MinHeight = 30,
            Padding = new Thickness(9, 0, 9, 0),
            CornerRadius = new CornerRadius(6),
            Background = Brushes.Transparent,
            Child = Ui.Row(10, icon, words),
        };
        Content = face;
        Click += (_, _) => action();
        AutomationProperties.SetName(this, title);
        Hover.Track(this, (hovering, _) => face.Background = hovering && IsEnabled ? Palette.Fill : Brushes.Transparent);
        PropertyChanged += (_, e) =>
        {
            if (e.Property == IsEnabledProperty) words.Foreground = IsEnabled ? Palette.Label : Palette.Label3;
        };
    }
}
