using System.Diagnostics;
using Avalonia.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Shown after three launches in a row stopped before the first screen. Opens no database and loads nothing.
public sealed class RecoveryView : UserControl
{
    private enum SendState { Idle, Sending, Sent, Failed }

    private readonly AppModel app;
    private readonly OpenGrindButton send;
    private readonly TextBlock sendLabel;
    private readonly TextBlock caption;
    private SendState sendState = SendState.Idle;
    private string failure = "";

    public RecoveryView(AppModel app)
    {
        this.app = app;
        var update = new OpenGrindButton(OpenGrindButton.Words("Update", OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium), OpenGrindButton.Kind.Primary, OpenGrindButton.Size.Medium)
        {
            IsEnabled = app.Updater.CanUpdate,
        };
        update.Click += (_, _) => app.Updater.CheckNow();

        sendLabel = OpenGrindButton.Words(SendTitle, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium);
        send = new OpenGrindButton(sendLabel, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium);
        send.Click += (_, _) => Send();

        var again = new OpenGrindButton(OpenGrindButton.Words("Try again", OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Medium), OpenGrindButton.Kind.Ghost, OpenGrindButton.Size.Medium);
        again.Click += (_, _) => TryAgain();

        caption = BlockCard.Footnote(SendCaption);
        var footnote = new List<Control>();
        if (!app.Updater.CanUpdate) footnote.Add(BlockCard.Footnote("Updates arrive with the first release."));
        footnote.Add(caption);

        Content = new BlockCard(
            "OpenGrind recovery",
            "OpenGrind couldn't start",
            [
                BlockCard.BlockText("It stopped three times in a row while starting, so it hasn't opened your data. Nothing was changed or deleted. Updating usually fixes it."),
                new FactSheet([("Version", StartUp.AppVersion), ("Stopped at", Step)]),
            ],
            [update, send, again],
            Ui.Column(4, [.. footnote]));
        Focusable = false;
    }

    private string Step => app.PreviousLaunchStep.Length == 0 ? "unknown" : app.PreviousLaunchStep;
    private string SendTitle => sendState switch { SendState.Sending => "Sending…", SendState.Sent => "Sent", _ => "Send report" };

    private string SendCaption => sendState switch
    {
        SendState.Sent => "Thank you. That's all that was sent.",
        SendState.Failed => $"The report didn't go through: {failure}",
        _ => $"Send report sends the version of OpenGrind and the step it stopped at ({Step}). Nothing else.",
    };

    private void Show()
    {
        sendLabel.Text = SendTitle;
        send.IsEnabled = sendState is not (SendState.Sending or SendState.Sent);
        caption.Text = SendCaption;
        caption.Foreground = sendState == SendState.Failed ? Palette.Negative : Palette.Label3;
    }

    private async void Send()
    {
        sendState = SendState.Sending;
        Show();
        var report = new RecoveryReport(app.RecoveryAPIBase, StartUp.AppVersion, app.CommunitySession);
        try
        {
            await report.Send(Step);
            sendState = SendState.Sent;
        }
        catch (Exception e)
        {
            failure = e.Message;
            sendState = SendState.Failed;
        }
        Avalonia.Threading.Dispatcher.UIThread.Post(Show);
    }

    private void TryAgain()
    {
        app.ForgetCrashes();
        SingleWindow.Release();
        var path = Environment.GetEnvironmentVariable("APPIMAGE") is { Length: > 0 } appImage ? appImage : Environment.ProcessPath;
        if (!string.IsNullOrEmpty(path))
        {
            try { Process.Start(new ProcessStartInfo(path) { UseShellExecute = false }); }
            catch (Exception e) { Log.Error($"Recovery: starting again failed: {e.Message}"); }
        }
        RequiredUpdateView.QuitApp();
    }
}
