using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Shapes;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Over the room when the interviewer's model fails: the paused interview's card. The room stays visible under it, its transcript and code as
/// they were; nothing is lost while it waits.
public sealed partial class RoomFailureLayer : Grid
{
    private readonly InterviewModel model;
    private readonly AppModel app;
    private object? drawnFor;
    /// The failure the plan sheet was last shown for: once for each failure.
    private ModelFailure? sheetShownFor;

    public RoomFailureLayer(InterviewModel model, AppModel app)
    {
        this.model = model;
        this.app = app;
        Draw();
        model.PropertyChanged += Changed;
        app.PropertyChanged += AppChanged;
        Unloaded += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            app.PropertyChanged -= AppChanged;
        };
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(InterviewModel.Snapshot) or nameof(InterviewModel.State) or nameof(InterviewModel.Failures)) Draw();
    }

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.Settings) or nameof(AppModel.Plan))
        {
            drawnFor = null;
            Draw();
        }
    }

    private void Draw()
    {
        var failure = model.TalkerFailure;
        var key = failure is null ? null : (object)(failure, model.Failures.IsRetryingTalker, model.Failures.IsSwitching, model.Failures.Problem, model.RunsOnPlan);
        if (Equals(key, drawnFor) && (key is not null || Children.Count == 0)) return;
        var fresh = drawnFor is null;
        drawnFor = key;
        Children.Clear();
        if (failure is null) return;
        var paused = new PausedForFailure(model, app, failure);
        Children.Add(paused);
        if (fresh) RoomFade.In(paused, 350);
        // A call that answered 402 says what is left in a sheet with the choices, once for each failure.
        if (!failure.Equals(sheetShownFor))
        {
            sheetShownFor = failure;
            if (PlanSheetKind(failure) is { } kind) app.ShowPlanSheet(kind, inSession: true);
        }
    }

    /// The sheet for a plan failure met in a room, null for a failure it doesn't speak to (the Mac's `AppModel.planSheetKind(for:)`).
    private static PlanChoiceSheet.KindType? PlanSheetKind(ModelFailure failure)
    {
        if (!ModelFailureText.IsPlan(failure)) return null;
        return PlanFailure.Read(failure.Detail) switch
        {
            PlanFailure.UsedUp => PlanChoiceSheet.KindType.UsedUp,
            PlanFailure.NoPlan => PlanChoiceSheet.KindType.NoPlan,
            _ => null,
        };
    }
}

/// Over the editor when the background analysis stops: a banner above the control dock. On the editor, not the room: centred on the room it
/// covered the statement's figure.
public sealed partial class AnalysisFailureLayer : Grid
{
    private readonly InterviewModel model;
    private readonly AppModel app;
    private object? drawnFor;

    public AnalysisFailureLayer(InterviewModel model, AppModel app)
    {
        this.model = model;
        this.app = app;
        // Nothing here but the banner takes a click: the editor under it keeps its own.
        IsHitTestVisible = true;
        Draw();
        model.PropertyChanged += Changed;
        app.PropertyChanged += AppChanged;
        Unloaded += (_, _) =>
        {
            model.PropertyChanged -= Changed;
            app.PropertyChanged -= AppChanged;
        };
    }

    private void Changed(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(InterviewModel.Snapshot) or nameof(InterviewModel.State) or nameof(InterviewModel.Failures)) Draw();
    }

    private void AppChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(AppModel.Settings) or nameof(AppModel.Plan))
        {
            drawnFor = null;
            Draw();
        }
    }

    private void Draw()
    {
        var failure = model.TalkerFailure is null ? model.ThinkerFailure : null;
        var key = failure is null ? null : (object)(failure, model.Failures.IsRetryingThinker, model.RunsOnPlan);
        if (Equals(key, drawnFor) && (key is not null || Children.Count == 0)) return;
        var fresh = drawnFor is null;
        drawnFor = key;
        Children.Clear();
        if (failure is null) return;
        var onPlan = model.RunsOnPlan;
        var banner = new ModelFailureBanner(
            failure, app.Settings, model.Failures.IsRetryingThinker, model.RetryThinker,
            // A plan session stays on the plan: no switcher, which would offer models with no key and rewrite your own roles.
            onPlan ? null : new ModelSwitchDropdown(app, ModelRole.Thinker, model.Failures.Models[ModelRole.Thinker], choice => model.SwitchModel(ModelRole.Thinker, choice)),
            onPlan ? null : new OpenKeyPaneButton(app, failure, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Small,
                open => model.RoomCoverChanged(RoomCover.Keys, open), model.ReloadKey),
            onPlan ? PlanFailureFix.Of(app, failure, OpenGrindButton.Size.Small, inSession: true)?.ToList() : null,
            app.Plan, model.HideThinkerFailure)
        {
            MaxWidth = 700,
            // Above the control dock, where the editor is usually empty, rather than over the first lines of the code.
            Margin = new Thickness(16, 0, 16, 132),
            VerticalAlignment = VerticalAlignment.Bottom,
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
        Children.Add(banner);
        if (fresh) RoomFade.In(banner, 350, rise: 12);
    }
}

/// The room dimmed, the clock stopped, and one card: what failed, why, what to do.
public sealed partial class PausedForFailure : Grid
{
    public PausedForFailure(InterviewModel model, AppModel app, ModelFailure failure)
    {
        // The room's controls are blocked; the window can still be moved and maximized from its row, which is Windows' caption region.
        Children.Add(new Rectangle { Fill = Palette.Faded(Palette.Base, 0.62) });

        var head = new Grid { Padding = new Thickness(20, 16, 20, 2), ColumnSpacing = 8 };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var dot = StatusDot.Make(Palette.Warning, ringed: true);
        dot.VerticalAlignment = VerticalAlignment.Center;
        var said = Ui.Text(model.IsHelp ? "Help paused" : "Interview paused", 12, Palette.Label2, FontWeights.SemiBold);
        var middot = Ui.Text("·", 12, Palette.Label3);
        var clock = Ui.Text($"clock stopped at {Format.Clock(model.Snapshot.Elapsed)}", 11.5, Palette.Label3, FontWeights.Medium, mono: true);
        foreach (var t in new[] { said, middot, clock }) t.VerticalAlignment = VerticalAlignment.Center;
        head.Children.Add(Ui.Row(8, dot, said, middot, clock));
        var kept = Ui.Text("Transcript and code are kept", 11.5, Palette.Label3);
        kept.VerticalAlignment = VerticalAlignment.Center;
        kept.HorizontalAlignment = HorizontalAlignment.Right;
        Grid.SetColumn(kept, 1);
        head.Children.Add(kept);

        var onPlan = model.RunsOnPlan;
        var extra = new List<UIElement>();
        if (onPlan)
        {
            extra.AddRange(PlanFailureFix.Of(app, failure, OpenGrindButton.Size.Medium, inSession: true) ?? []);
        }
        else
        {
            var keys = new OpenKeyPaneButton(app, failure, OpenGrindButton.Kind.Secondary, OpenGrindButton.Size.Medium, null, model.ReloadKey);
            if (keys.Shows) extra.Add(keys);
            if (UsePlanInsteadButton.Make(app, failure, OpenGrindButton.Size.Medium, inSession: true) is { } plan) extra.Add(plan);
        }
        if (model.IsHelp)
        {
            // Help's way out keeps the attempt as it is: the code, the drafts, the time.
            extra.Add(Button(model.HelpBackLabel, OpenGrindButton.Kind.Secondary, () => model.HelpActions?.TurnOff(), model.HelpBackTip));
        }
        else
        {
            extra.Add(Button(model.IsLearn ? "End session" : "End interview", OpenGrindButton.Kind.Ghost, model.End,
                InterviewModel.EndHelp(model.ReportPolicy, model.IsLearn)));
            // The person's choice, never the app's: the same problem, code and time, as practice with no interviewer and no more
            // model calls. Not while the plan only asks for a moment: nothing is wrong that practice would get around.
            if (!new ModelFailureText(failure, app.Settings.Provider, app.Plan).IsCalm)
                extra.Add(Button("Continue as practice", OpenGrindButton.Kind.Ghost, () => _ = app.ContinueWithoutInterviewer(model),
                    "Keep working on this problem without the interviewer: no AI, no report"));
        }
        var card = new ModelFailureCard(
            failure, app.Settings, null, model.Failures.IsRetryingTalker || model.Failures.IsSwitching, model.RetryTalker,
            // Learn's voice is the teacher's role: a switch there sets the teacher, not the interview's talker. A plan session stays on the plan:
            // its one fix replaces the switcher and Keys.
            onPlan ? null : new ModelSwitchDropdown(app, model.VoiceRole, model.Failures.Models[model.VoiceRole], choice => model.SwitchModel(model.VoiceRole, choice)),
            model.Failures.Problem, app.Plan, extra);

        var panel = PanelLook.Panel(Ui.Column(0, head, card), 18);
        panel.Width = 740;
        var shadowHost = new Grid();
        var shape = new Rectangle { RadiusX = 18, RadiusY = 18, Fill = Palette.Panel };
        var shadow = new Grid { IsHitTestVisible = false };
        shadow.Children.Add(shadowHost);
        shadow.Children.Add(shape);
        Motion.Shadow(shadowHost, shape, () => Palette.DropShadow.Color, 60, 12);
        var floating = new Grid { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Width = 740 };
        floating.Children.Add(shadow);
        floating.Children.Add(panel);
        Children.Add(floating);
    }

    private static OpenGrindButton Button(string title, OpenGrindButton.Kind kind, Action action, string help)
    {
        var button = new OpenGrindButton(OpenGrindButton.Words(title, kind, OpenGrindButton.Size.Medium), kind, OpenGrindButton.Size.Medium);
        button.Click += (_, _) => action();
        button.Help(help);
        return button;
    }
}

/// How a room's layer comes in: SwiftUI's `.transition(.opacity)` (and a short rise for one that moves up from the edge).
internal static class RoomFade
{
    public static void In(FrameworkElement element, double milliseconds, double rise = 0)
    {
        if (!Motion.Enabled) return;
        element.Opacity = 0;
        if (rise > 0) element.Translation = new System.Numerics.Vector3(0, (float)rise, 0);
        Motion.Ease(element, TimeSpan.FromMilliseconds(milliseconds));
        void Show()
        {
            element.Opacity = 1;
            element.Translation = System.Numerics.Vector3.Zero;
        }
        // Already on screen (a page drawn again in place): it shows on the next turn, so the change is animated.
        if (element.IsLoaded)
        {
            if (element.DispatcherQueue?.TryEnqueue(Show) != true) Show();
            return;
        }
        void Shown(object sender, RoutedEventArgs e)
        {
            element.Loaded -= Shown;
            Show();
        }
        element.Loaded += Shown;
    }
}
