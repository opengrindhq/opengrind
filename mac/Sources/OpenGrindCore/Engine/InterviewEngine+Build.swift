import Foundation

extension InterviewConfig {
    /// The Build stage a staged round opens on: the first, and in a lesson on an outline (a walkthrough or a stepped Socratic
    /// one) the last, so every stage is open from the start,
    /// because the teacher explains the twists. Then the spec on their screen, the starter and a run cover every stage, and no
    /// run opens one: no stage-opened directive, no event. Nil outside a staged Build round.
    public var openingBuildStage: String? {
        guard dossier.buildRound?.staged == true, let stages = dossier.build?.stages else { return nil }
        return PromptName.walks(self) || PromptName.steps(self) ? stages.last?.id : stages.first?.id
    }
}

/// A Build round's stages. As in Practice, a stage opens when a run passes every test of the stages open so far.
extension InterviewEngine {
    func openNextBuildStage(after result: RunResult) {
        guard config.dossier.buildRound?.staged == true, passesBuildGate(result) else { return }
        // A pass of the last stage is what ends the build (`checkBuildPhases`); a pass that opens a stage is not.
        buildStagePassed = buildStage
        guard let blueprint = config.dossier.build, let next = BuildSpec.next(after: buildStage, in: blueprint) else { return }
        buildStage = next.id
        let label = BuildSpec.label(next, in: blueprint)
        addEvent("[\(label) is now open on their screen]")
        let twist = blueprint.twists.first { $0.stage == next.id }?.say
        pendingDirectives.append(.stageOpened(label: label, goal: next.goal, twist: twist))
    }

    /// A Build round moves on what the work shows, not only on the interviewer's tags: in the mocks a candidate who started
    /// building during class design left the round in class design, with a directive to start building over passing code, and
    /// the interviewer began narrating its own instructions. So code of their own, or a run, means they are building, and in a
    /// staged round a run that passes the last stage means the build is done.
    func checkBuildPhases() {
        // A walkthrough's steps decide its stage until Your turn, which moves it to coding itself.
        guard let round = config.dossier.buildRound, started, !ended, !stepping else { return }
        if phase >= .clarify, phase < .coding, !testRuns.isEmpty || codeLinesWritten >= Self.buildingLines {
            setPhase(.coding, reason: "they are building")
        }
        if round.staged, phase == .coding, let passed = buildStagePassed, passed == config.dossier.build?.stages.last?.id {
            setPhase(.testing, reason: "every stage passes")
        }
    }

    /// What the candidate has read, which the interviewer may name without giving anything away: the spec of the stages
    /// open, and in twists every twist. Held-back words about a later stage or a twist ("charger") unlock with it.
    var buildTextRead: String {
        guard let round = config.dossier.buildRound, let blueprint = config.dossier.build else { return "" }
        var read = "\n" + BuildSpec.markdown(problem: config.dossier, format: round.format, stage: buildStage, language: language)
        if phase >= .followUps { read += "\n" + blueprint.twists.map(\.say).joined(separator: "\n") }
        return read
    }

    /// Lines of their own code that mean the build has begun: more than a sketch of one class.
    static let buildingLines = 12

    /// The stage open now, for the live state: what the candidate can see and what a Run covers.
    var buildStageLine: String? {
        guard let blueprint = config.dossier.build, let round = config.dossier.buildRound else { return nil }
        guard round.staged else {
            return "Format: classic. The candidate sees only the opener; requirements are yours to give when asked. A run checks every stage, but tests don't decide this round."
        }
        guard let stage = buildStage, let current = blueprint.stages.first(where: { $0.id == stage }) else { return nil }
        let more = BuildSpec.next(after: stage, in: blueprint) == nil ? "It is the last stage." : "The next one opens when a run passes everything so far."
        return "Open on their screen: \(BuildSpec.label(current, in: blueprint)), and the stages before it. A run covers those. \(more)"
    }
}
