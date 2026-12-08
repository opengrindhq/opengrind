using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// What the room keeps about model failures beyond the engine's snapshot.
public sealed class RoomFailureState(ModelSettings models)
{
    /// The models this interview uses now: the settings' at the start, then what Switch model picked (the session holds the same; this copy is
    /// for the pickers' ticks).
    public ModelSettings Models { get; set; } = models;
    public bool IsRetryingTalker { get; set; }
    public bool IsRetryingThinker { get; set; }
    public bool IsSwitching { get; set; }
    /// A switch that couldn't be made (no key for the new provider, say).
    public string? Problem { get; set; }
    /// The thinker failure whose banner was hidden; a new failure shows again.
    public ModelFailure? HiddenThinkerFailure { get; set; }
}

/// The room's side of a failed model: the paused interview's Retry, Switch model and End, the stopped analysis's banner, and the report's
/// Switch model. Every switch is the person's choice; nothing here picks a model by itself.
public sealed partial class InterviewModel
{
    /// Tells the screens the failure state changed (it is changed in place).
    private void FailuresChanged() => Changed(nameof(Failures));

    /// The role whose model speaks here: the talker, or Learn's teacher (`ModelRole.Voice(purpose)`).
    public ModelRole VoiceRole => Setup.SpeaksWithTeacher ? ModelRole.Teacher : ModelRole.Voice(Setup.Purpose);

    /// Some role of this session runs on the plan: its cost isn't shown, since the plan's use is a percentage and nothing else.
    public bool RunsOnPlan => Enum.GetValues<ModelRole>().Any(role => Failures.Models[role].Plan is not null);

    /// The interviewer's model failed and the interview is paused for it.
    public ModelFailure? TalkerFailure => IsLive ? Snapshot.TalkerFailure : null;

    /// The analysis stopped on a failure, unless its banner was hidden.
    public ModelFailure? ThinkerFailure
    {
        get
        {
            if (!IsLive || Snapshot.ThinkerFailure is not { } failure || failure.Equals(Failures.HiddenThinkerFailure)) return null;
            return failure;
        }
    }

    public void RetryTalker()
    {
        if (TalkerFailure is null || Failures.IsRetryingTalker) return;
        Failures.IsRetryingTalker = true;
        Failures.Problem = null;
        FailuresChanged();
        _ = RetryingTalker();
    }

    private async Task RetryingTalker()
    {
        await Session.RetryTalker();
        // The flag clears when the snapshot shows the failure gone, or a new one.
        await Task.Delay(300);
        Failures.IsRetryingTalker = false;
        FailuresChanged();
    }

    public void RetryThinker()
    {
        if (Snapshot.ThinkerFailure is null || Failures.IsRetryingThinker) return;
        Failures.IsRetryingThinker = true;
        FailuresChanged();
        _ = RetryingThinker();
    }

    private async Task RetryingThinker()
    {
        await Session.RetryThinker();
        Failures.IsRetryingThinker = false;
        FailuresChanged();
    }

    public void HideThinkerFailure()
    {
        Failures.HiddenThinkerFailure = Snapshot.ThinkerFailure;
        FailuresChanged();
    }

    /// Puts `choice` in `role`'s place and carries on: the paused interview resumes on the new talker; the analysis restarts on the new
    /// thinker; the report is written again.
    public void SwitchModel(ModelRole role, RoleModel choice)
    {
        if (Failures.IsSwitching) return;
        Failures.IsSwitching = true;
        Failures.Problem = null;
        FailuresChanged();
        Log.Notice($"Switching the {RawEnum.Of(role)} to {RawEnum.Of(choice.Provider)}/{choice.Model} (chosen in the room)");
        _ = Switching(role, choice);
    }

    private async Task Switching(ModelRole role, RoleModel choice)
    {
        try
        {
            try
            {
                await Session.SwitchModel(role, choice);
            }
            catch (Exception error)
            {
                Failures.Problem = $"Couldn't switch to {choice.Model}: {error.Message}";
                return;
            }
            Failures.Models.Choose(choice, role);
            switch (role)
            {
                case ModelRole.Talker or ModelRole.Teacher: await Session.RetryTalker(); break;
                case ModelRole.Thinker: await Session.RetryThinker(); break;
                case ModelRole.Report: await RetryReport(); break;
                case ModelRole.Assistant: break;  // never an interview's role
            }
        }
        finally
        {
            Failures.IsSwitching = false;
            FailuresChanged();
        }
    }

    /// A key was saved from the room. A session's clients keep the key they were made with, so Retry alone would send the old one: every role
    /// on that provider gets a new client, and what stopped goes again.
    public void ReloadKey(ModelProvider provider)
    {
        var roles = new[] { VoiceRole, ModelRole.Thinker, ModelRole.Report }.Where(r => Failures.Models[r].Provider == provider).ToList();
        if (roles.Count == 0 || Failures.IsSwitching) return;
        Failures.IsSwitching = true;
        Failures.Problem = null;
        FailuresChanged();
        _ = Reloading(roles);
    }

    private async Task Reloading(List<ModelRole> roles)
    {
        try
        {
            foreach (var role in roles)
            {
                try
                {
                    await Session.SwitchModel(role, Failures.Models[role]);
                }
                catch (Exception error)
                {
                    Failures.Problem = $"Couldn't use the new key: {error.Message}";
                    return;
                }
            }
            RetryTalker();
            RetryThinker();
        }
        finally
        {
            Failures.IsSwitching = false;
            FailuresChanged();
        }
    }

    /// The report model's failure, for the report screen's card.
    public ModelFailure? ReportFailure
    {
        get
        {
            // Written again from the saved session (a plan session's retry): what was saved is the latest word.
            if (ReportWrittenAgain) return SavedSession?.Entry.Outcome?.ReportFailure;
            // Otherwise the session's result is (a retry that failed again updates only it).
            return Result is { } result ? result.Outcome.ReportFailure : SavedSession?.Entry.Outcome?.ReportFailure;
        }
    }
}
