using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// Which kind of system design round a session is. A round of every kind runs on the same engine and the same seven
/// phases; what changes is what each phase is called, what the round is judged on, and the words that tell the voices what each
/// phase is for. The words live in prompt files named `design-<part>-<round>.md`.
[JsonConverter(typeof(RawEnum<DesignRound>))]
public enum DesignRound { Hld, Ml }

public static class DesignRoundExtensions
{
    extension(DesignRound)
    {
        /// The round for a catalog track id ("hld", "ml"); HLD's for a track with none of its own (Swift's `init(trackID:)`).
        public static DesignRound Of(string? trackID) => RawEnum.Parse<DesignRound>(trackID) ?? DesignRound.Hld;
    }

    extension(DesignRound round)
    {
        /// The phase's name in a round of this kind, or null where it is HLD's.
        internal string? PhaseName(Phase phase) => round switch
        {
            DesignRound.Ml => phase switch
            {
                Phase.Clarify => "Problem framing",
                Phase.Approach => "Data and features",
                Phase.Coding => "Model and system",
                Phase.Testing => "Deep dive",
                Phase.FollowUps => "Evaluation and monitoring",
                _ => null,
            },
            _ => null,
        };

        /// What a round of this kind is judged on, in the order every screen shows them.
        public List<RubricDimension> Dimensions => round switch
        {
            DesignRound.Ml =>
            [
                RubricDimension.Framing, RubricDimension.DataAndFeatures, RubricDimension.ModelChoice, RubricDimension.Evaluation,
                RubricDimension.ServingAndMonitoring, RubricDimension.Communication,
            ],
            _ =>
            [
                RubricDimension.Requirements, RubricDimension.Estimation, RubricDimension.Architecture, RubricDimension.DeepDive,
                RubricDimension.Tradeoffs, RubricDimension.Communication,
            ],
        };

        /// The minutes of a 45-minute round. An ML round spends longer on framing and data, where it is decided.
        public TimePlan TimePlan => round switch
        {
            DesignRound.Ml => new TimePlan(intro: 1, clarify: 6, approach: 9, coding: 10, testing: 11, followUps: 6, wrapUp: 2),
            _ => new TimePlan(intro: 1, clarify: 4, approach: 5, coding: 10, testing: 15, followUps: 8, wrapUp: 2),
        };

        /// A part of the design prompts written for this round: `design-<part>-<round>.md`.
        public string PromptPart(string part)
        {
            var text = PromptLibrary.Template(named: $"design-{part}-{RawEnum.Of(round)}");
            return text.TrimEnd('\n');  // the template keeps its own line breaks around the slot
        }

        /// The values the design prompts take for this round, by placeholder.
        public Dictionary<string, string> PromptValues(bool learning) => new()
        {
            ["ROUND"] = round.PromptPart(learning ? "learn-round" : "round"),
            ["PHASE_ORDER"] = round.PromptPart("order"),
            ["PHASE_NAMES"] = round.PromptPart("phases"),
            ["PHASE_ADVICE"] = round.PromptPart(learning ? "learn-advice" : "advice"),
            ["EARLY_FINISH"] = round.PromptPart("finish"),
            ["STRENGTH_EXAMPLE"] = round.PromptPart("strength"),
            ["TIMELINE"] = round.PromptPart("timeline"),
            ["TEACHING_PATH"] = round.PromptPart("teaching"),
            ["LEARN_PATH"] = round.PromptPart("path"),
            ["DIMENSIONS"] = string.Join(", ", round.Dimensions.Select(d => RawEnum.Of(d))),
        };
    }
}
