using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Layout;
using Avalonia.Media;
using OpenGrind.Data;
using OpenGrind.Session;

namespace OpenGrind.App;

public sealed partial class AppModel
{
    public void RefreshUpdateStatus() =>
        UpdateStatus = IsDevelopmentBuild() ? new SyncClient.UpdateStatus.Current() : SyncClient?.GetUpdateStatus() ?? new SyncClient.UpdateStatus.Current();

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

    public bool ShowsRequiredUpdate => UpdateStatus is SyncClient.UpdateStatus.Required && CanStartSomethingNew;
}

/// The quiet line at the top of the library when a newer version is out. "Later" hides it until the next launch.
public sealed class UpdateBanner : UserControl
{
    public static bool Shows(AppModel app) => app.UpdateStatus is SyncClient.UpdateStatus.Available && !app.UpdateBannerDismissed;

    public UpdateBanner(AppModel app)
    {
        Focusable = false;
        if (app.UpdateStatus is not SyncClient.UpdateStatus.Available(var latest, var notes) || app.UpdateBannerDismissed) return;
        var actions = new List<Control>();
        if (!string.IsNullOrEmpty(notes))
        {
            var whatsNew = new OpenGrindButton(OpenGrindButton.Words("What's new", OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small), OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small);
            var text = Ui.Text(notes, 12.5, Palette.Label);
            text.TextWrapping = TextWrapping.Wrap;
            text.Width = 320;
            var flyout = new Flyout
            {
                Content = new Border
                {
                    Padding = new Thickness(16),
                    Background = Palette.Menu,
                    BorderBrush = Palette.Line2,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(10),
                    Child = text,
                },
            };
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

/// The one blocking screen: this version is older than the oldest the questions can be read with.
public sealed class RequiredUpdateView : UserControl
{
    public RequiredUpdateView(AppModel app)
    {
        var (minimum, notes) = app.UpdateStatus is SyncClient.UpdateStatus.Required(var m, var n) ? (m, n) : ("", null);
        var content = new List<Control>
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
        quit.Click += (_, _) => QuitApp();
        Content = new BlockCard("OpenGrind", "Update required", content, [update, quit],
            app.Updater.CanUpdate ? null : BlockCard.Footnote("Updates install themselves from the first release on. Until then, download the new version."));
        Focusable = false;
    }

    internal static void QuitApp()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.Shutdown();
    }
}

/// A card alone in the window, for the screens that stand in for the app: required update and recovery.
public sealed class BlockCard : Grid
{
    public BlockCard(string eyebrow, string title, IEnumerable<Control> content, IEnumerable<Control> actions, Control? footnote = null)
    {
        Background = Palette.Base;
        var heading = Ui.Text(title, 24, Palette.Label, FontWeight.SemiBold);
        heading.LetterSpacing = -0.5;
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
            Width = 520,
            Padding = new Thickness(32, 30, 32, 30),
            CornerRadius = new CornerRadius(14),
            Background = Palette.Panel,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            BoxShadow = new BoxShadows(new BoxShadow { Blur = 20, OffsetY = 8, Color = Palette.PanelShadow.Color }),
            Child = column,
        };
        Children.Add(card);
    }

    public static TextBlock BlockText(string text, bool small = false)
    {
        var block = Ui.Text(text, small ? 12 : 13.5, small ? Palette.Label3 : Palette.Label2);
        block.TextWrapping = TextWrapping.Wrap;
        return block;
    }

    public static TextBlock Footnote(string text)
    {
        var block = Ui.Text(text, 11.5, Palette.Label3);
        block.TextWrapping = TextWrapping.Wrap;
        return block;
    }
}

/// Label and value pairs on a sunken well, values in mono.
public sealed class FactSheet : UserControl
{
    public FactSheet(IReadOnlyList<(string Label, string Value)> rows)
    {
        var grid = new Grid { ColumnSpacing = 14, RowSpacing = 5 };
        grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        grid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
        for (var i = 0; i < rows.Count; i++)
        {
            grid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            var label = Ui.Text(rows[i].Label, 12.5, Palette.Label3);
            var value = new SelectableTextBlock
            {
                Text = rows[i].Value,
                FontSize = 12.5,
                Foreground = Palette.Label,
                FontFamily = Typefaces.Mono,
                VerticalAlignment = VerticalAlignment.Center,
            };
            Grid.SetRow(label, i);
            Grid.SetRow(value, i);
            Grid.SetColumn(value, 1);
            grid.Children.Add(label);
            grid.Children.Add(value);
        }
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        Content = new Border
        {
            Padding = new Thickness(12, 10, 12, 10),
            CornerRadius = new CornerRadius(8),
            Background = Palette.Sunken,
            BorderBrush = Palette.Line,
            BorderThickness = new Thickness(1),
            Child = grid,
        };
        Focusable = false;
    }
}
