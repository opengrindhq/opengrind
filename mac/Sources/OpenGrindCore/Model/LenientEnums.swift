/// The near misses each structured-output enum is read from (`LenientEnum`), in one place so
/// the whole mapping can be reviewed at once.
///
/// Keys are normalised (`lenientKey`: lowercase letters and digits). Case, spacing and
/// punctuation variants of a raw value ("Strong Hire", "lean_no_hire", "follow-ups") need no
/// entry: they match the case itself. Synonyms are only words that name a case unambiguously;
/// anything else is left unread rather than guessed (a "mixed" hire signal is not a lean hire).
/// Each table was written against what a model reading the schema's descriptions and the
/// dossier's rubric plausibly writes; the two seen in practice were `"strong"` and `"edgeCases"`.

extension Report.HireSignal: LenientEnum {
    /// The dossier rubrics have "strong" and "weak" columns, so models write those as signals.
    /// "strong" is read as `strongHire`; "weak" as `noHire`, not `strongNoHire`, which is kept
    /// for an explicit "strong no".
    static let synonyms: [String: Self] = [
        "strong": .strongHire, "strongyes": .strongHire, "excellent": .strongHire, "outstanding": .strongHire,
        "exceptional": .strongHire,
        "yes": .hire, "good": .hire, "solid": .hire, "positive": .hire,
        "leanyes": .leanHire, "weakyes": .leanHire, "weakhire": .leanHire, "leaninghire": .leanHire,
        "leanno": .leanNoHire, "weakno": .leanNoHire, "weaknohire": .leanNoHire,
        "leaningnohire": .leanNoHire,
        "no": .noHire, "weak": .noHire, "poor": .noHire, "negative": .noHire,
        "strongno": .strongNoHire, "veryweak": .strongNoHire, "verypoor": .strongNoHire,
    ]
}

extension RubricDimension: LenientEnum {
    /// Edge cases and debugging are what the testing dimension judges (the dossier rubrics'
    /// "testing" rows are about edge cases and tracing), so a model that names them means it.
    /// Not here on purpose: "analysis" (the app names the complexity row "Complexity analysis",
    /// and problem solving is analysis too) and "optimization" (finding the optimal approach,
    /// or its complexity).
    static let synonyms: [String: Self] = [
        "problem": .problemSolving, "problemsolvingskills": .problemSolving, "approach": .problemSolving,
        "algorithm": .problemSolving, "algorithms": .problemSolving,
        "algorithmdesign": .problemSolving, "problemunderstanding": .problemSolving,
        "code": .coding, "implementation": .coding, "codingskills": .coding,
        "clarity": .communication, "collaboration": .communication, "explanation": .communication,
        "edgecases": .testing, "edgecase": .testing, "debugging": .testing, "verification": .testing,
        "tests": .testing, "test": .testing,
        "requirementsandscope": .requirements, "scope": .requirements, "clarification": .requirements,
        "capacity": .estimation, "capacityestimation": .estimation, "estimates": .estimation, "api": .estimation,
        "highleveldesign": .architecture, "highlevel": .architecture, "systemdesign": .architecture, "design": .architecture,
        "bottlenecks": .deepDive, "failure": .deepDive,
        "wrapup": .tradeoffs, "tradeoff": .tradeoffs,
        "complexityanalysis": .complexity, "timecomplexity": .complexity, "spacecomplexity": .complexity,
        "bigo": .complexity, "efficiency": .complexity,
        // An ML round.
        "problemframing": .framing, "framingandmetrics": .framing, "metrics": .framing,
        "data": .dataAndFeatures, "features": .dataAndFeatures, "dataandlabels": .dataAndFeatures, "labels": .dataAndFeatures,
        "model": .modelChoice, "modeldesign": .modelChoice, "modelselection": .modelChoice,
        "experiment": .evaluation, "experiments": .evaluation, "offlineevaluation": .evaluation,
        "serving": .servingAndMonitoring, "monitoring": .servingAndMonitoring, "deployment": .servingAndMonitoring,
    ]
}

extension Phase: LenientEnum {
    static let synonyms: [String: Self] = [
        "introduction": .intro, "greeting": .intro,
        "clarifying": .clarify, "clarification": .clarify, "clarifications": .clarify, "questions": .clarify,
        "clarifyingquestions": .clarify,
        "approaches": .approach, "design": .approach, "discussion": .approach, "planning": .approach,
        "code": .coding, "implementation": .coding, "implement": .coding,
        "test": .testing, "tests": .testing, "verification": .testing, "debugging": .testing,
        "followup": .followUps, "followupquestions": .followUps,
        "wrap": .wrapUp, "wrapping": .wrapUp, "closing": .wrapUp, "close": .wrapUp,
    ]
}

extension Notebook.Understanding.Level: LenientEnum {
    static let synonyms: [String: Self] = [
        "full": .understood, "complete": .understood, "clear": .understood, "good": .understood,
        "partially": .partial, "partiallyunderstood": .partial, "some": .partial,
        "misread": .misunderstood, "misunderstanding": .misunderstood, "wrong": .misunderstood,
        "unclear": .unknown, "notyet": .unknown, "none": .unknown,
    ]
}

extension Notebook.ApproachAssessment.Correctness: LenientEnum {
    static let synonyms: [String: Self] = [
        "right": .correct, "valid": .correct, "optimal": .correct,
        "wrong": .incorrect, "invalid": .incorrect, "buggy": .incorrect,
        "unknown": .unclear, "uncertain": .unclear, "partial": .unclear, "partiallycorrect": .unclear,
        "mostlycorrect": .unclear,
        "na": .none, "notapplicable": .none, "noapproach": .none,
    ]
}

extension Notebook.CodeReview.Status: LenientEnum {
    static let synonyms: [String: Self] = [
        "none": .notStarted, "empty": .notStarted, "notyet": .notStarted, "nocode": .notStarted,
        "started": .inProgress, "partial": .inProgress, "incomplete": .inProgress, "writing": .inProgress,
        "ongoing": .inProgress, "coding": .inProgress,
        "complete": .believedComplete, "completed": .believedComplete, "done": .believedComplete,
        "finished": .believedComplete,
    ]
}

extension Notebook.Bug.Severity: LenientEnum {
    static let synonyms: [String: Self] = [
        "low": .minor, "small": .minor, "trivial": .minor, "cosmetic": .minor,
        "medium": .major, "moderate": .major, "high": .major, "significant": .major,
        "severe": .critical, "blocker": .critical, "fatal": .critical,
    ]
}

extension Notebook.EvidenceNote.Polarity: LenientEnum {
    static let synonyms: [String: Self] = [
        "good": .positive, "strength": .positive, "strong": .positive, "plus": .positive, "pro": .positive,
        "bad": .negative, "weakness": .negative, "weak": .negative, "concern": .negative, "minus": .negative,
        "con": .negative,
        "mixed": .neutral, "info": .neutral, "observation": .neutral, "note": .neutral,
    ]
}

extension CutInReason: LenientEnum {
    /// Only words that clearly name a reason: a cut-in interrupts the candidate. "bug" maps to
    /// none on purpose, because there is no bug cut-in.
    static let synonyms: [String: Self] = [
        "misunderstood": .misunderstanding, "misread": .misunderstanding, "misreading": .misunderstanding,
        "misreadproblem": .misunderstanding, "wrongproblem": .misunderstanding,
        "incorrectapproach": .wrongApproach, "badapproach": .wrongApproach,
        "time": .timeLimit, "outoftime": .timeLimit, "timeup": .timeLimit,
        "rambles": .rambling, "ramble": .rambling, "verbose": .rambling,
        "no": .none, "nocutin": .none, "bug": .none, "null": .none,
    ]
}
