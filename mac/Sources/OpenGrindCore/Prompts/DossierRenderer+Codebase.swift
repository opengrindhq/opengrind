import Foundation

extension DossierRenderer {
    /// A Codebase Interview. The voice gets the brief, the orientation and the wrap-up, and nothing that names a
    /// phase, a method or a bug: the open phases, their probes and traps reach it in the live state as they open. The second
    /// interviewer and the report get every phase, the probes with their good answers, the watch list, the bugs with the words
    /// held back until each is found, the explain keys and the chapter.
    static func renderCodebase(_ d: ProblemDossier, round: CodebaseRoundNotes, for audience: Audience) -> String {
        var out: [String] = ["## \(d.title) (\(d.difficulty.rawValue); \(round.format.title))"]
        out.append("### The brief (on their screen)\n\(d.statement.trimmed)")
        // Help joins partway and has no close: the tour and the closing questions are an Interview's.
        if !audience.teaches {
            out.append("### How to show them around (the first minutes)\n\(round.dossier.orientation.trimmed)")
            out.append("### The close\n\(round.dossier.wrapUp.trimmed)")
        }
        guard audience.seesCode else {
            out.append("### The phases\nThey open one at a time as their runs pass. The live state names the ones open on their screen, "
                + "with the newest one's brief, its probes and the traps to watch for. Nothing else about them is yours to say.")
            return out.joined(separator: "\n\n")
        }
        out.append("### The class the tests call\n\(signatureText(d.signature))")
        out.append("### Phases, in order (only the open ones are on their screen)\n" + round.phases.enumerated().map { i, p in
            var s = "\(i + 1). [\(p.id)] \(p.title): \(p.brief)"
            for q in round.explain where q.phase == p.id {
                s += "\n   Question [\(q.id)]: \(q.question)"
                if let key = round.explainKeys.first(where: { $0.id == q.id })?.key { s += "\n   Key: \(key)" }
            }
            for probe in round.dossier.probes[p.id] ?? [] { s += "\n   Probe: \(probe.ask)\n     Good answer: \(probe.listen)" }
            return s
        }.joined(separator: "\n"))
        if !round.bugs.isEmpty {
            out.append("### The planted bugs (never say one aloud until it is found; the live state says which are)\n" + round.bugs.map { b in
                "- \(b.id) (\(b.phase)): \(b.what)" + (b.reported.map { "\n  Reported as: \($0)" } ?? "")
                    + "\n  Held back until found: " + b.neverReveal.joined(separator: "; ")
            }.joined(separator: "\n"))
        }
        if !round.dossier.watch.isEmpty {
            out.append("### The watch list (traps the simulated runs showed)\n" + round.dossier.watch.map { w in
                var s = "- [\(w.id)] (\(w.phase)) \(w.trap)\n  Ask: \(w.probe)"
                let shows = (w.signals ?? []) + (w.wrong ?? []).map { "the tests of \($0) failing alone" }
                if !shows.isEmpty { s += "\n  Shown by: " + shows.joined(separator: ", ") }
                return s
            }.joined(separator: "\n"))
        }
        if let extra = round.dossier.neverReveal, !extra.isEmpty {
            out.append("### Also held back (never say these until they do)\n" + extra.map { "- \($0)" }.joined(separator: "\n"))
        }
        if !round.chapter.trimmed.isEmpty {
            out.append("### How a strong run goes (one good way, not the only one)\n\(round.chapter.trimmed)")
        }
        return out.joined(separator: "\n\n")
    }
}
