namespace OpenGrind.Core;

/// The near misses each structured-output enum is read from (`LenientEnum`), in one place so the whole mapping can be reviewed at
/// once.
///
/// Keys are normalised (`LenientKey`: lowercase letters and digits). Case, spacing and punctuation variants of a raw value
/// ("Strong Hire", "lean_no_hire", "follow-ups") need no entry: they match the case itself. Synonyms are only words that name a
/// case unambiguously; anything else is left unread rather than guessed (a "mixed" hire signal is not a lean hire). Each table
/// was written against what a model reading the schema's descriptions and the dossier's rubric plausibly writes; the two seen in
/// practice were `"strong"` and `"edgeCases"`.
internal static class LenientEnums
{
    /// The synonyms of `E`; none for an enum without a table.
    public static IReadOnlyDictionary<string, E> Synonyms<E>() where E : struct, Enum => Table<E>.Value;

    private static class Table<E> where E : struct, Enum
    {
        public static readonly IReadOnlyDictionary<string, E> Value = Make();

        private static IReadOnlyDictionary<string, E> Make()
        {
            object table = typeof(E) switch
            {
                var t when t == typeof(Report.HireSignal) => HireSignalSynonyms,
                var t when t == typeof(RubricDimension) => RubricDimensionSynonyms,
                var t when t == typeof(Phase) => PhaseSynonyms,
                var t when t == typeof(Notebook.UnderstandingType.LevelType) => LevelSynonyms,
                var t when t == typeof(Notebook.ApproachAssessment.CorrectnessType) => CorrectnessSynonyms,
                var t when t == typeof(Notebook.CodeReviewType.StatusType) => StatusSynonyms,
                var t when t == typeof(Notebook.Bug.SeverityType) => SeveritySynonyms,
                var t when t == typeof(Notebook.EvidenceNote.PolarityType) => PolaritySynonyms,
                var t when t == typeof(CutInReason) => CutInReasonSynonyms,
                var t when t == typeof(LearnSummary.NextStep.KindType) => NextStepKindSynonyms,
                _ => new Dictionary<string, E>(),
            };
            return (IReadOnlyDictionary<string, E>)table;
        }
    }

    /// The dossier rubrics have "strong" and "weak" columns, so models write those as signals. "strong" is read as `strongHire`;
    /// "weak" as `noHire`, not `strongNoHire`, which is kept for an explicit "strong no".
    private static readonly Dictionary<string, Report.HireSignal> HireSignalSynonyms = new()
    {
        ["strong"] = Report.HireSignal.StrongHire, ["strongyes"] = Report.HireSignal.StrongHire, ["excellent"] = Report.HireSignal.StrongHire,
        ["outstanding"] = Report.HireSignal.StrongHire, ["exceptional"] = Report.HireSignal.StrongHire,
        ["yes"] = Report.HireSignal.Hire, ["good"] = Report.HireSignal.Hire, ["solid"] = Report.HireSignal.Hire, ["positive"] = Report.HireSignal.Hire,
        ["leanyes"] = Report.HireSignal.LeanHire, ["weakyes"] = Report.HireSignal.LeanHire, ["weakhire"] = Report.HireSignal.LeanHire,
        ["leaninghire"] = Report.HireSignal.LeanHire,
        ["leanno"] = Report.HireSignal.LeanNoHire, ["weakno"] = Report.HireSignal.LeanNoHire, ["weaknohire"] = Report.HireSignal.LeanNoHire,
        ["leaningnohire"] = Report.HireSignal.LeanNoHire,
        ["no"] = Report.HireSignal.NoHire, ["weak"] = Report.HireSignal.NoHire, ["poor"] = Report.HireSignal.NoHire, ["negative"] = Report.HireSignal.NoHire,
        ["strongno"] = Report.HireSignal.StrongNoHire, ["veryweak"] = Report.HireSignal.StrongNoHire, ["verypoor"] = Report.HireSignal.StrongNoHire,
    };

    /// Edge cases and debugging are what the testing dimension judges (the dossier rubrics' "testing" rows are about edge cases and
    /// tracing), so a model that names them means it. Not here on purpose: "analysis" (the app names the complexity row
    /// "Complexity analysis", and problem solving is analysis too) and "optimization" (finding the optimal approach, or its
    /// complexity).
    private static readonly Dictionary<string, OpenGrind.Core.RubricDimension> RubricDimensionSynonyms = new()
    {
        ["problem"] = OpenGrind.Core.RubricDimension.ProblemSolving, ["problemsolvingskills"] = OpenGrind.Core.RubricDimension.ProblemSolving,
        ["approach"] = OpenGrind.Core.RubricDimension.ProblemSolving, ["algorithm"] = OpenGrind.Core.RubricDimension.ProblemSolving,
        ["algorithms"] = OpenGrind.Core.RubricDimension.ProblemSolving, ["algorithmdesign"] = OpenGrind.Core.RubricDimension.ProblemSolving,
        ["problemunderstanding"] = OpenGrind.Core.RubricDimension.ProblemSolving,
        ["code"] = OpenGrind.Core.RubricDimension.Coding, ["implementation"] = OpenGrind.Core.RubricDimension.Coding, ["codingskills"] = OpenGrind.Core.RubricDimension.Coding,
        ["clarity"] = OpenGrind.Core.RubricDimension.Communication, ["collaboration"] = OpenGrind.Core.RubricDimension.Communication,
        ["explanation"] = OpenGrind.Core.RubricDimension.Communication,
        ["edgecases"] = OpenGrind.Core.RubricDimension.Testing, ["edgecase"] = OpenGrind.Core.RubricDimension.Testing, ["debugging"] = OpenGrind.Core.RubricDimension.Testing,
        ["verification"] = OpenGrind.Core.RubricDimension.Testing, ["tests"] = OpenGrind.Core.RubricDimension.Testing, ["test"] = OpenGrind.Core.RubricDimension.Testing,
        ["requirementsandscope"] = OpenGrind.Core.RubricDimension.Requirements, ["scope"] = OpenGrind.Core.RubricDimension.Requirements,
        ["clarification"] = OpenGrind.Core.RubricDimension.Requirements,
        ["capacity"] = OpenGrind.Core.RubricDimension.Estimation, ["capacityestimation"] = OpenGrind.Core.RubricDimension.Estimation,
        ["estimates"] = OpenGrind.Core.RubricDimension.Estimation, ["api"] = OpenGrind.Core.RubricDimension.Estimation,
        ["highleveldesign"] = OpenGrind.Core.RubricDimension.Architecture, ["highlevel"] = OpenGrind.Core.RubricDimension.Architecture,
        ["systemdesign"] = OpenGrind.Core.RubricDimension.Architecture, ["design"] = OpenGrind.Core.RubricDimension.Architecture,
        ["bottlenecks"] = OpenGrind.Core.RubricDimension.DeepDive, ["failure"] = OpenGrind.Core.RubricDimension.DeepDive,
        ["wrapup"] = OpenGrind.Core.RubricDimension.Tradeoffs, ["tradeoff"] = OpenGrind.Core.RubricDimension.Tradeoffs,
        ["complexityanalysis"] = OpenGrind.Core.RubricDimension.Complexity, ["timecomplexity"] = OpenGrind.Core.RubricDimension.Complexity,
        ["spacecomplexity"] = OpenGrind.Core.RubricDimension.Complexity, ["bigo"] = OpenGrind.Core.RubricDimension.Complexity,
        ["efficiency"] = OpenGrind.Core.RubricDimension.Complexity,
        // An ML round.
        ["problemframing"] = OpenGrind.Core.RubricDimension.Framing, ["framingandmetrics"] = OpenGrind.Core.RubricDimension.Framing,
        ["metrics"] = OpenGrind.Core.RubricDimension.Framing,
        ["data"] = OpenGrind.Core.RubricDimension.DataAndFeatures, ["features"] = OpenGrind.Core.RubricDimension.DataAndFeatures,
        ["dataandlabels"] = OpenGrind.Core.RubricDimension.DataAndFeatures, ["labels"] = OpenGrind.Core.RubricDimension.DataAndFeatures,
        ["model"] = OpenGrind.Core.RubricDimension.ModelChoice, ["modeldesign"] = OpenGrind.Core.RubricDimension.ModelChoice,
        ["modelselection"] = OpenGrind.Core.RubricDimension.ModelChoice,
        ["experiment"] = OpenGrind.Core.RubricDimension.Evaluation, ["experiments"] = OpenGrind.Core.RubricDimension.Evaluation,
        ["offlineevaluation"] = OpenGrind.Core.RubricDimension.Evaluation,
        ["serving"] = OpenGrind.Core.RubricDimension.ServingAndMonitoring, ["monitoring"] = OpenGrind.Core.RubricDimension.ServingAndMonitoring,
        ["deployment"] = OpenGrind.Core.RubricDimension.ServingAndMonitoring,
    };

    private static readonly Dictionary<string, OpenGrind.Core.Phase> PhaseSynonyms = new()
    {
        ["introduction"] = OpenGrind.Core.Phase.Intro, ["greeting"] = OpenGrind.Core.Phase.Intro,
        ["clarifying"] = OpenGrind.Core.Phase.Clarify, ["clarification"] = OpenGrind.Core.Phase.Clarify, ["clarifications"] = OpenGrind.Core.Phase.Clarify,
        ["questions"] = OpenGrind.Core.Phase.Clarify, ["clarifyingquestions"] = OpenGrind.Core.Phase.Clarify,
        ["approaches"] = OpenGrind.Core.Phase.Approach, ["design"] = OpenGrind.Core.Phase.Approach, ["discussion"] = OpenGrind.Core.Phase.Approach,
        ["planning"] = OpenGrind.Core.Phase.Approach,
        ["code"] = OpenGrind.Core.Phase.Coding, ["implementation"] = OpenGrind.Core.Phase.Coding, ["implement"] = OpenGrind.Core.Phase.Coding,
        ["test"] = OpenGrind.Core.Phase.Testing, ["tests"] = OpenGrind.Core.Phase.Testing, ["verification"] = OpenGrind.Core.Phase.Testing,
        ["debugging"] = OpenGrind.Core.Phase.Testing,
        ["followup"] = OpenGrind.Core.Phase.FollowUps, ["followupquestions"] = OpenGrind.Core.Phase.FollowUps,
        ["wrap"] = OpenGrind.Core.Phase.WrapUp, ["wrapping"] = OpenGrind.Core.Phase.WrapUp, ["closing"] = OpenGrind.Core.Phase.WrapUp, ["close"] = OpenGrind.Core.Phase.WrapUp,
    };

    private static readonly Dictionary<string, Notebook.UnderstandingType.LevelType> LevelSynonyms = new()
    {
        ["full"] = Notebook.UnderstandingType.LevelType.Understood, ["complete"] = Notebook.UnderstandingType.LevelType.Understood,
        ["clear"] = Notebook.UnderstandingType.LevelType.Understood, ["good"] = Notebook.UnderstandingType.LevelType.Understood,
        ["partially"] = Notebook.UnderstandingType.LevelType.Partial, ["partiallyunderstood"] = Notebook.UnderstandingType.LevelType.Partial,
        ["some"] = Notebook.UnderstandingType.LevelType.Partial,
        ["misread"] = Notebook.UnderstandingType.LevelType.Misunderstood, ["misunderstanding"] = Notebook.UnderstandingType.LevelType.Misunderstood,
        ["wrong"] = Notebook.UnderstandingType.LevelType.Misunderstood,
        ["unclear"] = Notebook.UnderstandingType.LevelType.Unknown, ["notyet"] = Notebook.UnderstandingType.LevelType.Unknown,
        ["none"] = Notebook.UnderstandingType.LevelType.Unknown,
    };

    private static readonly Dictionary<string, Notebook.ApproachAssessment.CorrectnessType> CorrectnessSynonyms = new()
    {
        ["right"] = Notebook.ApproachAssessment.CorrectnessType.Correct, ["valid"] = Notebook.ApproachAssessment.CorrectnessType.Correct,
        ["optimal"] = Notebook.ApproachAssessment.CorrectnessType.Correct,
        ["wrong"] = Notebook.ApproachAssessment.CorrectnessType.Incorrect, ["invalid"] = Notebook.ApproachAssessment.CorrectnessType.Incorrect,
        ["buggy"] = Notebook.ApproachAssessment.CorrectnessType.Incorrect,
        ["unknown"] = Notebook.ApproachAssessment.CorrectnessType.Unclear, ["uncertain"] = Notebook.ApproachAssessment.CorrectnessType.Unclear,
        ["partial"] = Notebook.ApproachAssessment.CorrectnessType.Unclear,
        ["partiallycorrect"] = Notebook.ApproachAssessment.CorrectnessType.Unclear,
        ["mostlycorrect"] = Notebook.ApproachAssessment.CorrectnessType.Unclear,
        ["na"] = Notebook.ApproachAssessment.CorrectnessType.None, ["notapplicable"] = Notebook.ApproachAssessment.CorrectnessType.None,
        ["noapproach"] = Notebook.ApproachAssessment.CorrectnessType.None,
    };

    private static readonly Dictionary<string, Notebook.CodeReviewType.StatusType> StatusSynonyms = new()
    {
        ["none"] = Notebook.CodeReviewType.StatusType.NotStarted, ["empty"] = Notebook.CodeReviewType.StatusType.NotStarted,
        ["notyet"] = Notebook.CodeReviewType.StatusType.NotStarted, ["nocode"] = Notebook.CodeReviewType.StatusType.NotStarted,
        ["started"] = Notebook.CodeReviewType.StatusType.InProgress, ["partial"] = Notebook.CodeReviewType.StatusType.InProgress,
        ["incomplete"] = Notebook.CodeReviewType.StatusType.InProgress, ["writing"] = Notebook.CodeReviewType.StatusType.InProgress,
        ["ongoing"] = Notebook.CodeReviewType.StatusType.InProgress, ["coding"] = Notebook.CodeReviewType.StatusType.InProgress,
        ["complete"] = Notebook.CodeReviewType.StatusType.BelievedComplete, ["completed"] = Notebook.CodeReviewType.StatusType.BelievedComplete,
        ["done"] = Notebook.CodeReviewType.StatusType.BelievedComplete, ["finished"] = Notebook.CodeReviewType.StatusType.BelievedComplete,
    };

    private static readonly Dictionary<string, Notebook.Bug.SeverityType> SeveritySynonyms = new()
    {
        ["low"] = Notebook.Bug.SeverityType.Minor, ["small"] = Notebook.Bug.SeverityType.Minor, ["trivial"] = Notebook.Bug.SeverityType.Minor,
        ["cosmetic"] = Notebook.Bug.SeverityType.Minor,
        ["medium"] = Notebook.Bug.SeverityType.Major, ["moderate"] = Notebook.Bug.SeverityType.Major, ["high"] = Notebook.Bug.SeverityType.Major,
        ["significant"] = Notebook.Bug.SeverityType.Major,
        ["severe"] = Notebook.Bug.SeverityType.Critical, ["blocker"] = Notebook.Bug.SeverityType.Critical,
        ["fatal"] = Notebook.Bug.SeverityType.Critical,
    };

    private static readonly Dictionary<string, Notebook.EvidenceNote.PolarityType> PolaritySynonyms = new()
    {
        ["good"] = Notebook.EvidenceNote.PolarityType.Positive, ["strength"] = Notebook.EvidenceNote.PolarityType.Positive,
        ["strong"] = Notebook.EvidenceNote.PolarityType.Positive, ["plus"] = Notebook.EvidenceNote.PolarityType.Positive,
        ["pro"] = Notebook.EvidenceNote.PolarityType.Positive,
        ["bad"] = Notebook.EvidenceNote.PolarityType.Negative, ["weakness"] = Notebook.EvidenceNote.PolarityType.Negative,
        ["weak"] = Notebook.EvidenceNote.PolarityType.Negative, ["concern"] = Notebook.EvidenceNote.PolarityType.Negative,
        ["minus"] = Notebook.EvidenceNote.PolarityType.Negative, ["con"] = Notebook.EvidenceNote.PolarityType.Negative,
        ["mixed"] = Notebook.EvidenceNote.PolarityType.Neutral, ["info"] = Notebook.EvidenceNote.PolarityType.Neutral,
        ["observation"] = Notebook.EvidenceNote.PolarityType.Neutral, ["note"] = Notebook.EvidenceNote.PolarityType.Neutral,
    };

    /// Only words that clearly name a reason: a cut-in interrupts the candidate. "bug" maps to none on purpose, because there is
    /// no bug cut-in.
    private static readonly Dictionary<string, CutInReason> CutInReasonSynonyms = new()
    {
        ["misunderstood"] = CutInReason.Misunderstanding, ["misread"] = CutInReason.Misunderstanding,
        ["misreading"] = CutInReason.Misunderstanding, ["misreadproblem"] = CutInReason.Misunderstanding,
        ["wrongproblem"] = CutInReason.Misunderstanding,
        ["incorrectapproach"] = CutInReason.WrongApproach, ["badapproach"] = CutInReason.WrongApproach,
        ["time"] = CutInReason.TimeLimit, ["outoftime"] = CutInReason.TimeLimit, ["timeup"] = CutInReason.TimeLimit,
        ["rambles"] = CutInReason.Rambling, ["ramble"] = CutInReason.Rambling, ["verbose"] = CutInReason.Rambling,
        ["no"] = CutInReason.None, ["nocutin"] = CutInReason.None, ["bug"] = CutInReason.None, ["null"] = CutInReason.None,
    };

    private static readonly Dictionary<string, LearnSummary.NextStep.KindType> NextStepKindSynonyms = new()
    {
        ["practice"] = LearnSummary.NextStep.KindType.Practise, ["practiceagain"] = LearnSummary.NextStep.KindType.Practise,
        ["practiseagain"] = LearnSummary.NextStep.KindType.Practise, ["retry"] = LearnSummary.NextStep.KindType.Practise,
        ["solveagain"] = LearnSummary.NextStep.KindType.Practise, ["redo"] = LearnSummary.NextStep.KindType.Practise,
        ["mockinterview"] = LearnSummary.NextStep.KindType.Interview, ["interviewretry"] = LearnSummary.NextStep.KindType.Interview,
        ["mock"] = LearnSummary.NextStep.KindType.Interview,
        ["variation"] = LearnSummary.NextStep.KindType.Variant, ["followup"] = LearnSummary.NextStep.KindType.Variant,
        ["relatedproblem"] = LearnSummary.NextStep.KindType.Related, ["similar"] = LearnSummary.NextStep.KindType.Related,
        ["similarproblem"] = LearnSummary.NextStep.KindType.Related,
    };
}
