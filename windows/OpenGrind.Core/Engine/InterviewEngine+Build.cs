namespace OpenGrind.Core;

public static class InterviewConfigBuildExtensions
{
    extension(InterviewConfig config)
    {
        /// The Build stage a staged round opens on: the first, and in a lesson on an outline (a walkthrough or a stepped Socratic
        /// one) the last, so every stage is open from the start, because the teacher explains the twists. Then the spec on their screen, the starter and a run cover every stage,
        /// and no run opens one: no stage-opened directive, no event. Null outside a staged Build round.
        public string? OpeningBuildStage
        {
            get
            {
                if (config.Dossier.BuildRound?.Staged != true || config.Dossier.Build?.Stages is not { Count: > 0 } stages) return null;
                return PromptName.Walks(config) || PromptName.Steps(config) ? stages[^1].Id : stages[0].Id;
            }
        }
    }
}

/// A Build round's stages. As in Practice, a stage opens when a run passes every test of the stages open so far.
public sealed partial class InterviewEngine
{
    internal void OpenNextBuildStage(RunResult after)
    {
        var result = after;
        if (Config.Dossier.BuildRound?.Staged != true || !PassesBuildGate(result)) return;
        // A pass of the last stage is what ends the build (`checkBuildPhases`); a pass that opens a stage is not.
        BuildStagePassed = BuildStage;
        if (Config.Dossier.Build is not { } blueprint || BuildSpec.Next(after: BuildStage, blueprint) is not { } next) return;
        BuildStage = next.Id;
        var label = BuildSpec.Label(next, blueprint);
        AddEvent($"[{label} is now open on their screen]");
        var twist = blueprint.Twists.FirstOrDefault(t => t.Stage == next.Id)?.Say;
        PendingDirectives.Add(new Directive.StageOpened(label, next.Goal, twist));
    }

    /// A Build round moves on what the work shows, not only on the interviewer's tags: in the mocks a candidate who started
    /// building during class design left the round in class design, with a directive to start building over passing code, and
    /// the interviewer began narrating its own instructions. So code of their own, or a run, means they are building, and in a
    /// staged round a run that passes the last stage means the build is done.
    internal void CheckBuildPhases()
    {
        // A walkthrough's steps decide its stage until Your turn, which moves it to coding itself.
        if (Config.Dossier.BuildRound is not { } round || !Started || Ended || Stepping) return;
        if (Phase >= Phase.Clarify && Phase < Phase.Coding && (TestRuns.Count > 0 || CodeLinesWritten >= BuildingLines))
        {
            SetPhase(Phase.Coding, reason: "they are building");
        }
        if (round.Staged && Phase == Phase.Coding && BuildStagePassed is { } passed && passed == Config.Dossier.Build?.Stages.LastOrDefault()?.Id)
        {
            SetPhase(Phase.Testing, reason: "every stage passes");
        }
    }

    /// What the candidate has read, which the interviewer may name without giving anything away: the spec of the stages
    /// open, and in twists every twist. Held-back words about a later stage or a twist ("charger") unlock with it.
    internal string BuildTextRead
    {
        get
        {
            if (Config.Dossier.BuildRound is not { } round || Config.Dossier.Build is not { } blueprint) return "";
            var read = "\n" + BuildSpec.Markdown(Config.Dossier, round.Format, BuildStage, Language);
            if (Phase >= Phase.FollowUps) read += "\n" + string.Join("\n", blueprint.Twists.Select(t => t.Say));
            return read;
        }
    }

    /// Lines of their own code that mean the build has begun: more than a sketch of one class.
    internal const int BuildingLines = 12;

    /// The stage open now, for the live state: what the candidate can see and what a Run covers.
    internal string? BuildStageLine
    {
        get
        {
            if (Config.Dossier.Build is not { } blueprint || Config.Dossier.BuildRound is not { } round) return null;
            if (!round.Staged)
            {
                return "Format: classic. The candidate sees only the opener; requirements are yours to give when asked. A run checks every stage, but tests don't decide this round.";
            }
            if (BuildStage is not { } stage || blueprint.Stages.FirstOrDefault(s => s.Id == stage) is not { } current) return null;
            var more = BuildSpec.Next(after: stage, blueprint) is null ? "It is the last stage." : "The next one opens when a run passes everything so far.";
            return $"Open on their screen: {BuildSpec.Label(current, blueprint)}, and the stages before it. A run covers those. {more}";
        }
    }
}
