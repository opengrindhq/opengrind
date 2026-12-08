import Foundation

/// Help in a Codebase room: Learn's teacher joins an On your own practice at the work as it stands, in the
/// room's own right panel, as the Interview's interviewer does. The room runs the tests and opens the phases; the engine hears of it
/// line by line, as in an Interview.
///
/// Held back as in an Interview: each bug's words and the dossier's own, and every phase not open. A bug's words unlock once a run
/// passes its tests, once the person says them, or once the teacher's hint ladder for that bug reaches its last step. The ladder
/// climbs one step at a time, each only after the person has tried since the step before and the teacher has given that step
/// (`takeLadder`). Nothing unlocks a locked
/// phase, and nothing gives the fix: the solution is on the question's page, never in the room.
extension InterviewEngine {
    /// The ladder's steps: 1 the evidence (the failing example, what came back), 2 the part of the project to follow it through,
    /// 3 what goes wrong there, in words. The fix itself is theirs at every step.
    static let codebaseLadderTop = 3

    /// This session is help in a Codebase room.
    var codebaseHelps: Bool { config.isHelp && config.dossier.isCodebaseRound }

    /// The room's work before the join: the work log as it was, the phases open, and the bugs its runs found. The log's times are
    /// the room's, from its own start; the engine's clock starts at the join, `openSeconds` later.
    func joinCodebase(_ work: HelpSeed.CodebaseWork, runs: [TestRunRecord], openSeconds: TimeInterval) {
        guard let round = config.dossier.codebaseRound else { return }
        codebaseOffset = openSeconds
        codebaseWork = work.log
        // The thinker reads the work before the join in its prompt (`codebase-help-attempt.md`), not again as new lines.
        codebaseWorkToldThinker = work.log.count
        let open = Set(work.open)
        let ordered = round.phases.map(\.id).filter(open.contains)
        if !ordered.isEmpty { codebaseOpen = ordered }
        for run in runs {
            for bug in round.foundBugs(in: run.result, already: Set(codebaseFound)) { codebaseFound.append(bug.id) }
        }
        noteCodebaseTraps(nil)
        updateVocabulary()
    }

    /// Where a bug stands on its ladder.
    struct LadderStanding {
        var step: Int
        /// How many transcript entries there were when the step was taken.
        var lines: Int
        /// The words of the notes that asked for the step (the summary and the ready lines): the teacher's line that gave it uses them.
        var asked: Set<String>
        /// They ran or changed the code since the step.
        var tried = false
    }

    /// Their word count that makes a turn more than "ok", "yes" or "go on".
    static let ladderSubstantialWords = 6
    /// The words a teacher's line must share with the notes to count as giving the step they asked for.
    static let ladderSharedWords = 2

    /// The second mentor's ladder from its newest notebook. One bug climbs at a time: another starts only once the one climbing has
    /// reached the top or been found. A step moves up by one at most, and only once the learner has tried since the step before
    /// (a run, an edit, or a turn of real substance) and the teacher's finished line since then is the one that gave that step, by
    /// the notes that asked for it. A step past the next is taken as the next; a bug not planted, found already or in a locked
    /// phase is ignored. `asked` is the notes' text; the newest notebook's by default.
    func takeLadder(_ steps: [Notebook.LadderStep], asked: String? = nil) {
        guard codebaseHelps, let round = config.dossier.codebaseRound else { return }
        for wanted in steps {
            guard let bug = round.bugs.first(where: { $0.id == wanted.bug }), codebaseOpen.contains(bug.phase),
                  !codebaseFound.contains(bug.id) else { continue }
            let now = codebaseLadder[bug.id]
            let step = now?.step ?? 0
            guard wanted.step > step, step < Self.codebaseLadderTop else { continue }
            if let climbing = codebaseClimbing, climbing != bug.id {
                logGuard("held \(bug.id) off its ladder: \(climbing) is still climbing")
                continue
            }
            if let now, !triedSince(now) {
                logGuard("held \(bug.id) at step \(step) of its ladder: they have not tried since that step (no run, edit or real turn)")
                continue
            }
            if let now, !gaveStep(now) {
                logGuard("held \(bug.id) at step \(step) of its ladder: no line of the teacher's since that step gave it")
                continue
            }
            if wanted.step > step + 1 { logGuard("took \(bug.id) to step \(step + 1) of its ladder, not \(wanted.step): one step at a time") }
            codebaseLadder[bug.id] = LadderStanding(step: step + 1, lines: transcript.count, asked: Self.ladderWords(asked ?? notesText))
            if step + 1 == Self.codebaseLadderTop { updateVocabulary() }
        }
    }

    /// The bug on its way up the ladder: started, not at the top, not found.
    var codebaseClimbing: String? {
        codebaseLadder.first { $0.value.step < Self.codebaseLadderTop && !codebaseFound.contains($0.key) }?.key
    }

    /// They ran or changed the code, or said something of substance, since the step was taken.
    private func triedSince(_ standing: LadderStanding) -> Bool {
        standing.tried || transcript.dropFirst(standing.lines).contains {
            $0.speaker == .candidate && $0.text.split(whereSeparator: \.isWhitespace).count >= Self.ladderSubstantialWords
        }
    }

    /// A line the teacher finished, begun after the step was taken, that shares words with the notes that asked for it: "Go on."
    /// and the like don't give a step.
    private func gaveStep(_ standing: LadderStanding) -> Bool {
        transcript.dropFirst(standing.lines).contains {
            $0.speaker == .interviewer && $0.end != nil
                && Self.ladderWords($0.text).intersection(standing.asked).count >= Self.ladderSharedWords
        }
    }

    /// The notes' summary and ready lines, as the next step's asking.
    private var notesText: String {
        guard let notebook else { return "" }
        return ([notebook.summary] + notebook.playbook.map(\.say)).joined(separator: " ")
    }

    /// The words of four letters or more that carry something, cut to five letters so "expect" meets "expected".
    static func ladderWords(_ text: String) -> Set<String> {
        let plain: Set<String> = ["what", "that", "this", "with", "they", "them", "then", "have", "from", "your", "does", "there", "about",
                                  "would", "could", "when", "into", "which", "where", "were", "been", "just", "like", "some", "here"]
        return Set(text.lowercased().split { !$0.isLetter && !$0.isNumber }.map(String.init)
            .filter { $0.count >= 4 && !plain.contains($0) }.map { String($0.prefix(5)) })
    }

    /// Told by the room: they ran or changed the code, which counts as a try for every bug on its way up.
    func codebaseTried() {
        for key in codebaseLadder.keys { codebaseLadder[key]?.tried = true }
    }

    /// The bugs whose words the teacher's ladder has reached.
    var codebaseLadderTopped: [String] {
        codebaseLadder.filter { $0.value.step >= Self.codebaseLadderTop }.map(\.key).sorted()
    }

    /// The second mentor's lines about the bugs in help: each bug of the open phases not yet found, with its step.
    func codebaseHelpBugLines() -> [String] {
        guard let round = config.dossier.codebaseRound else { return [] }
        let left = round.bugs.filter { !codebaseFound.contains($0.id) && codebaseOpen.contains($0.phase) }
        guard !left.isEmpty else { return ["Bugs not found yet: none in the open phases."] }
        let steps = left.map { bug -> String in
            let step = codebaseLadder[bug.id]?.step ?? 0
            return "\(bug.id) (" + (step == 0 ? "ladder not started" : "ladder at step \(step) of \(Self.codebaseLadderTop)") + ")"
        }
        return ["Bugs not found yet: " + steps.joined(separator: ", ")
            + ". A bug's words stay held back until they find it, say them, or its ladder reaches step \(Self.codebaseLadderTop)."]
    }
}
