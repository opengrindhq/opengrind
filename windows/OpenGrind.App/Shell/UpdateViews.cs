// Twin of the Mac's Shell/UpdateViews.swift: the update banner, the required-update screen, and the card and fact sheet they and the recovery screen share.
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using OpenGrind.Data;
using OpenGrind.Session;

namespace OpenGrind.App;

public sealed partial class AppModel
{
    /// Reads what the signed pointer says about this version. Only from this PC's files: no network.
    /// A development build never shows the banner or the required screen: it has no version a pointer could compare.
    public void RefreshUpdateStatus() =>
        UpdateStatus = IsDevelopmentBuild() ? new SyncClient.UpdateStatus.Current() : SyncClient?.GetUpdateStatus() ?? new SyncClient.UpdateStatus.Current();

    /// Why nothing saves, in the words of the progress notices: a newer version wrote the file, it couldn't be opened, or there isn't room to change it.
    public string ReadOnlyReason
    {
        get
        {
            if (UserStore is not { } store) return "Your progress file isn't open, so nothing you do here saves.";
            if (store.Notices.FirstOrDefault() is { } first) return UserNoticeText.Text(first);
            return store.Mode == UserMode.Unavailable
                ? "Your progress file couldn't be opened, so nothing saves until the next launch."
                : "Nothing you do here saves right now.";
        }
    }

    /// Whether the required-update screen takes the window: never in the middle of a session.
    public bool ShowsRequiredUpdate => UpdateStatus is SyncClient.UpdateStatus.Required && Interview is null && Practice is null && SystemDesignPractice is null;
}

/// The quiet line at the top of the library when a newer version is out. "Later" hides it until the next launch. Rooms never show it.
public sealed partial class UpdateBanner : UserControl
{
    /// Whether the banner is up: a newer version is out and it wasn't sent away.
    public static bool Shows(AppModel app) => app.UpdateStatus is SyncClient.UpdateStatus.Available && !app.UpdateBannerDismissed;

    public UpdateBanner(AppModel app)
    {
        IsTabStop = false;
        if (app.UpdateStatus is not SyncClient.UpdateStatus.Available(var latest, var notes) || app.UpdateBannerDismissed) return;
        var actions = new List<UIElement>();
        if (!string.IsNullOrEmpty(notes))
        {
            var whatsNew = new OpenGrindButton(OpenGrindButton.Words("What's new", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
            var text = Ui.Text(notes, 12.5, Palette.Label);
            text.TextWrapping = TextWrapping.Wrap;
            text.Width = 320;
            var flyout = new Flyout { Content = new Border { Padding = new Thickness(16), Child = text } };
            whatsNew.Click += (_, _) => flyout.ShowAt(whatsNew);
            actions.Add(whatsNew);
        }
        if (app.Updater.CanUpdate)
        {
            var update = new OpenGrindButton(OpenGrindButton.Words("Update", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Small);
            update.Click += (_, _) => app.Updater.CheckNow();
            actions.Add(update);
        }
        var later = new OpenGrindButton(OpenGrindButton.Words("Later", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Small);
        later.Click += (_, _) => app.UpdateBannerDismissed = true;
        actions.Add(later);
        Content = new NoticeBar(NoticeBar.ToneKind.Quiet, $"OpenGrind {latest} is out.{(app.Updater.CanUpdate ? "" : " Updates install themselves from the first release on.")}", [.. actions]);
    }
}

/// The one blocking screen: this version is older than the oldest the questions can be read with. Progress stays on this PC and the update keeps it.
public sealed partial class RequiredUpdateView : UserControl
{
    public RequiredUpdateView(AppModel app)
    {
        var (minimum, notes) = app.UpdateStatus is SyncClient.UpdateStatus.Required(var m, var n) ? (m, n) : ("", null);
        var content = new List<UIElement>
        {
            BlockCard.BlockText("This version is too old to read the current questions. Your progress is safe on this PC, and the update keeps all of it."),
            new FactSheet([("You have", StartUp.AppVersion), ("Oldest that still works", minimum)]),
        };
        if (!string.IsNullOrEmpty(notes)) content.Add(BlockCard.BlockText(notes, small: true));
        var update = new OpenGrindButton(OpenGrindButton.Words("Update now", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium), OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium)
        {
            IsEnabled = app.Updater.CanUpdate,
        };
        update.Click += (_, _) => app.Updater.CheckNow();
        var quit = new OpenGrindButton(OpenGrindButton.Words("Quit", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium);
        quit.Click += (_, _) => Application.Current.Exit();
        Content = new BlockCard("OpenGrind", "Update required", content, [update, quit],
            app.Updater.CanUpdate ? null : BlockCard.Footnote("Updates install themselves from the first release on. Until then, download the new version."));
        IsTabStop = false;
    }
}

/// A card alone in the window, for the screens that stand in for the app: an update that is required, a launch that keeps failing.
public sealed partial class BlockCard : Grid
{
    public BlockCard(string eyebrow, string title, IEnumerable<UIElement> content, IEnumerable<UIElement> actions, UIElement? footnote = null)
    {
        Background = Palette.Base;
        var heading = Ui.Text(title, 24, Palette.Label, FontWeights.SemiBold);
        heading.CharacterSpacing = Font.Tracking(-0.5, 24);
        heading.TextWrapping = TextWrapping.Wrap;
        var column = Ui.Column(14, new BrandMark(26) { HorizontalAlignment = HorizontalAlignment.Left }, new SectionLabel(eyebrow), heading);
        column.HorizontalAlignment = HorizontalAlignment.Stretch;
        foreach (var part in content) column.Children.Add(part);
        var buttons = Ui.Row(8, [.. actions]);
        buttons.Margin = new Thickness(0, 4, 0, 0);
        column.Children.Add(buttons);
        if (footnote is not null) column.Children.Add(footnote);
        var card = new Border
        {
            Width = 520, Padding = new Thickness(32, 30, 32, 30), CornerRadius = new CornerRadius(14), Background = Palette.Panel,
            BorderBrush = Palette.Line, BorderThickness = new Thickness(1), Child = column,
        };
        // The card's soft drop, drawn by the compositor under a shape of the card's size.
        var shadowHost = new Grid { Width = 520, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
        var shadowShape = new Microsoft.UI.Xaml.Shapes.Rectangle { RadiusX = 14, RadiusY = 14, Fill = Palette.Panel, Width = 520, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
        card.SizeChanged += (_, e) => { shadowHost.Height = shadowShape.Height = e.NewSize.Height; };
        card.VerticalAlignment = VerticalAlignment.Center;
        card.HorizontalAlignment = HorizontalAlignment.Center;
        Children.Add(shadowHost);
        Children.Add(shadowShape);
        Children.Add(card);
        Motion.Shadow(shadowHost, shadowShape, () => Palette.PanelShadow.Color, 20, 8);
    }

    /// A paragraph of the card (`blockText`).
    public static TextBlock BlockText(string text, bool small = false)
    {
        var block = Ui.Text(text, small ? 12 : 13.5, small ? Palette.Label3 : Palette.Label2);
        block.TextWrapping = TextWrapping.Wrap;
        return block;
    }

    /// A line under the buttons.
    public static TextBlock Footnote(string text)
    {
        var block = Ui.Text(text, 11.5, Palette.Label3);
        block.TextWrapping = TextWrapping.Wrap;
        return block;
    }
}

/// Label and value pairs on a sunken well, values in mono.
public sealed partial class FactSheet : UserControl
{
    public FactSheet(IReadOnlyList<(string Label, string Value)> rows)
    {
        var grid = new Grid { ColumnSpacing = 14, RowSpacing = 5 };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        for (var i = 0; i < rows.Count; i++)
        {
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            var label = Ui.Text(rows[i].Label, 12.5, Palette.Label3);
            var value = Ui.Text(rows[i].Value, 12.5, Palette.Label, mono: true);
            value.IsTextSelectionEnabled = true;
            Grid.SetRow(label, i);
            Grid.SetRow(value, i);
            Grid.SetColumn(value, 1);
            grid.Children.Add(label);
            grid.Children.Add(value);
        }
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        Content = new Border
        {
            Padding = new Thickness(12, 10, 12, 10), CornerRadius = new CornerRadius(8), Background = Palette.Sunken, BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1), Child = grid,
        };
        IsTabStop = false;
    }
}
