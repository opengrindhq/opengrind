import Foundation

/// A Build round's spec as the candidate reads it: classic shows only the opener, and a staged round the brief,
/// the open stage and the ones before it. Nothing beyond the stage reached is written, so nothing can leak. The Interview and
/// Learn room shows it, and `opengrind simulate` hands it to the simulated candidate.
public enum BuildSpec {
    /// The name as this language calls it: the signature's names are snake_case, and only Python keeps them.
    public static func methodName(_ name: String, language: CodeLanguage) -> String {
        guard language != .python else { return name }
        let parts = name.split(separator: "_")
        guard let first = parts.first else { return name }
        return String(first) + parts.dropFirst().map { $0.prefix(1).uppercased() + $0.dropFirst() }.joined()
    }

    public static func methods(of stage: String, in problem: ProblemDossier) -> [DesignSignature.Method] {
        guard case .design(let design) = problem.signature, let build = problem.build else { return [] }
        return design.methods.filter { build.methodStages[$0.name] == stage }
    }

    static func requirements(of stage: String, in blueprint: BuildBlueprint) -> String {
        blueprint.requirements.filter { $0.stage == stage }.map { "- \($0.text)" }.joined(separator: "\n")
    }

    static func methodList(of stage: String, in problem: ProblemDossier, language: CodeLanguage) -> String {
        methods(of: stage, in: problem).map { method in
            let params = method.params.map { methodName($0.name, language: language) }.joined(separator: ", ")
            let about = problem.build?.methodNotes[method.name].map { " \($0)" } ?? ""
            return "- `\(methodName(method.name, language: language))(\(params))`\(about)"
        }.joined(separator: "\n")
    }

    static func stageBlock(_ stage: BuildStage, in problem: ProblemDossier, language: CodeLanguage) -> [String] {
        guard let blueprint = problem.build else { return [] }
        return [stage.goal,
                section("Requirements", requirements(of: stage.id, in: blueprint)),
                section("Methods", methodList(of: stage.id, in: problem, language: language))].compactMap { $0 }
    }

    private static func section(_ title: String, _ body: String) -> String? {
        body.isEmpty ? nil : "### \(title)\n\n\(body)"
    }

    /// The stages up to and including `stage`, in order; empty for an unknown one.
    public static func reached(_ stage: String?, in blueprint: BuildBlueprint) -> [BuildStage] {
        guard let stage, let last = blueprint.stages.firstIndex(where: { $0.id == stage }) else { return [] }
        return Array(blueprint.stages[...last])
    }

    /// The spec as Markdown: the newest stage first, the earlier ones under it.
    public static func markdown(problem: ProblemDossier, format: BuildFormat, stage: String?, language: CodeLanguage) -> String {
        guard let blueprint = problem.build else { return problem.statement }
        guard format != .classic, let current = reached(stage, in: blueprint).last else {
            return "# \(blueprint.scenario.opener)\n\nThe details are the interviewer's: ask for what you need."
        }
        var parts = [blueprint.scenario.brief]
        if let twist = blueprint.twists.first(where: { $0.stage == current.id }) { parts.append("> \(twist.say)") }
        parts += ["## \(current.title)"] + stageBlock(current, in: problem, language: language)
        for earlier in reached(stage, in: blueprint).dropLast().reversed() {
            parts += ["## Earlier: \(earlier.title)"] + stageBlock(earlier, in: problem, language: language)
        }
        return parts.joined(separator: "\n\n")
    }

    /// The examples the room shows under the spec: those of the stages open, in a staged round; none in classic.
    public static func examples(problem: ProblemDossier, format: BuildFormat, stage: String?) -> [Example] {
        guard format != .classic, stage != nil else { return [] }
        return problem.forBuildStage(through: stage).examples
    }

    /// The stage after `stage`, if any.
    public static func next(after stage: String?, in blueprint: BuildBlueprint) -> BuildStage? {
        guard let stage, let index = blueprint.stages.firstIndex(where: { $0.id == stage }), index + 1 < blueprint.stages.count else { return nil }
        return blueprint.stages[index + 1]
    }

    /// "stage 2 of 3, Charge for the stay"
    public static func label(_ stage: BuildStage, in blueprint: BuildBlueprint) -> String {
        let number = (blueprint.stages.firstIndex { $0.id == stage.id } ?? 0) + 1
        return "stage \(number) of \(blueprint.stages.count), \(stage.title)"
    }

    /// One line per stage of a run: "Park and leave 8/8, Charge for the stay 2/5".
    public static func tallyLine(_ result: RunResult, in dossier: ProblemDossier) -> String? {
        guard let blueprint = dossier.build else { return nil }
        let tallies = result.stageTallies(in: dossier)
        guard !tallies.isEmpty else { return nil }
        return tallies.map { t in
            let title = blueprint.stages.first { $0.id == t.stage }?.title ?? t.stage
            return "\(title) \(t.passed)/\(t.total)"
        }.joined(separator: ", ")
    }
}
