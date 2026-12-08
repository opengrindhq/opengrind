using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The quiet row under Settings: signed out, a muted "Sign in"; signed in, the monogram and first name, and on the plan a small meter of the use left.
/// A click opens `AccountPopover`, as a flyout above the row.
public sealed partial class SidebarAccountRow : PlainButton
{
    private readonly AppModel app;
    private readonly Border tile = new() { Height = 34, CornerRadius = new CornerRadius(8), Padding = new Thickness(8, 0, 8, 0) };
    private Flyout? flyout;
    private bool hovering;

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
        // A tour's sample may ask for the popover before the row is on screen.
        Loaded += (_, _) => ShowPopover();
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.Account) or nameof(AppModel.Plan) or nameof(AppModel.PlanBase) or nameof(AppModel.OffersPlan)) Draw();
        if (e.PropertyName is nameof(AppModel.IsAccountPopoverPresented) or nameof(AppModel.Account)) ShowPopover();
    }

    private void Draw()
    {
        var row = new Grid { ColumnSpacing = 10 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        TextBlock name;
        if (app.Account is { } account)
        {
            row.Children.Add(new AccountMonogram(account, 22) { VerticalAlignment = VerticalAlignment.Center });
            name = Ui.Text(AccountWords.FirstName(account), 13, Palette.Label, FontWeights.Medium);
            if (app.PlanGlance is { } glance)
            {
                var meter = new PlanMeter(glance.PercentLeft, glance.IsLow) { VerticalAlignment = VerticalAlignment.Center };
                Grid.SetColumn(meter, 2);
                row.Children.Add(meter);
            }
            ToolTipService.SetToolTip(this, "Your account and plan");
            AutomationProperties.SetName(this, AccountWords.Name(account));
        }
        else
        {
            var icon = Ui.Image("person.crop.circle", 16, Palette.Label3);
            icon.Width = 22;
            row.Children.Add(icon);
            name = Ui.Text("Sign in", 13, Palette.Label3, FontWeights.Medium);
            ToolTipService.SetToolTip(this, "Sign in to OpenGrind");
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
        tile.Background = app.IsAccountPopoverPresented && app.Account is not null ? Palette.FillStrong : hovering ? Palette.Fill : null;
        if (app.Account is null && tile.Child is Grid { Children: [_, .., TextBlock words] }) words.Foreground = hovering ? Palette.Label2 : Palette.Label3;
    }

    /// The popover follows `IsAccountPopoverPresented`, and only while someone is signed in.
    private void ShowPopover()
    {
        Paint();
        var shows = app.IsAccountPopoverPresented && app.Account is not null;
        if (shows && flyout is null)
        {
            var style = new Style(typeof(FlyoutPresenter));
            style.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(0)));
            style.Setters.Add(new Setter(Control.BackgroundProperty, Palette.Menu));
            style.Setters.Add(new Setter(Control.BorderBrushProperty, Palette.Line2));
            style.Setters.Add(new Setter(Control.BorderThicknessProperty, new Thickness(1)));
            style.Setters.Add(new Setter(Control.CornerRadiusProperty, new CornerRadius(10)));
            var made = new Flyout { Content = new AccountPopover(app), Placement = FlyoutPlacementMode.Top, FlyoutPresenterStyle = style };
            made.Closed += (_, _) =>
            {
                if (flyout == made) flyout = null;
                app.IsAccountPopoverPresented = false;
            };
            flyout = made;
            made.ShowAt(this);
        }
        else if (!shows && flyout is { } open)
        {
            flyout = null;
            open.Hide();
        }
    }
}

/// Who is signed in, the plan's use with its reset day, and the ways to Account and to sign out.
public sealed partial class AccountPopover : UserControl
{
    private readonly AppModel app;

    public AccountPopover(AppModel app)
    {
        this.app = app;
        Width = 260;
        IsTabStop = false;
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
            var who = Ui.Column(1, Ui.Text(AccountWords.Name(account), 13.5, Palette.Label, FontWeights.SemiBold), Ui.Text(AccountWords.HandleLine(account), 11.5, Palette.Label3));
            who.VerticalAlignment = VerticalAlignment.Center;
            var head = Ui.Row(12, new AccountMonogram(account, 36), who);
            head.Margin = new Thickness(14);
            column.Children.Add(head);
        }
        if (app.PlanGlance is { } glance)
        {
            column.Children.Add(Hairline.Make());
            var plan = new StackPanel { Spacing = 7, Margin = new Thickness(14) };
            plan.Children.Add(Ui.Text(glance.Title, 12.5, Palette.Label, FontWeights.Medium));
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
                pack.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                pack.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                var left = Ui.Text(packLeft, 11.5, Palette.Label3);
                Grid.SetColumn(left, 1);
                pack.Children.Add(Ui.Text("Pack", 12.5, Palette.Label, FontWeights.Medium));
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
public sealed partial class PopoverItem : PlainButton
{
    private readonly Border face;
    private readonly TextBlock words;

    public PopoverItem(string systemImage, string title, Action action)
    {
        var icon = Ui.Image(systemImage, 13, Palette.Label2);
        icon.Width = 18;
        words = Ui.Text(title, 13, Palette.Label);
        words.VerticalAlignment = VerticalAlignment.Center;
        face = new Border { MinHeight = 30, Padding = new Thickness(9, 0, 9, 0), CornerRadius = new CornerRadius(6), Child = Ui.Row(10, icon, words) };
        Content = face;
        Click += (_, _) => action();
        AutomationProperties.SetName(this, title);
        Hover.Track(this, (hovering, _) => face.Background = hovering && IsEnabled ? Palette.Fill : null);
        IsEnabledChanged += (_, _) => words.Foreground = IsEnabled ? Palette.Label : Palette.Label3;
    }
}
