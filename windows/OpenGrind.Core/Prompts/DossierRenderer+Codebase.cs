namespace OpenGrind.Core;

public static partial class DossierRenderer
{
    /// A Codebase Interview. The voice gets the brief, the orientation and the wrap-up, and nothing that names a
    /// phase, a method or a bug: the open phases, their probes and traps reach it in the live state as they open. The second
    /// interviewer and the report get every phase, the probes with their good answers, the watch list, the bugs with the words
    /// held back until each is found, the explain keys and the chapter.
    internal static string RenderCodebase(ProblemDossier d, CodebaseRoundNotes round, Audience audience)
    {
        var output = new List<string> { $"## {d.Title} ({RawEnum.Of(d.Difficulty)}; {round.Format.Title})" };
        output.Add($"### The brief (on their screen)\n{d.Statement.Trimmed}");
        // Help joins partway and has no close: the tour and the closing questions are an Interview's.
        if (!Teaches(audience))
        {
            output.Add($"### How to show them around (the first minutes)\n{round.Dossier.Orientation.Trimmed}");
            output.Add($"### The close\n{round.Dossier.WrapUp.Trimmed}");
        }
        if (!SeesCode(audience))
        {
            output.Add("### The phases\nThey open one at a time as their runs pass. The live state names the ones open on their screen, "
                + "with the newest one's brief, its probes and the traps to watch for. Nothing else about them is yours to say.");
            return string.Join("\n\n", output);
        }
        output.Add($"### The class the tests call\n{SignatureText(d.Signature)}");
        output.Add("### Phases, in order (only the open ones are on their screen)\n" + string.Join("\n", round.Phases.Select((p, i) =>
        {
            var s = $"{i + 1}. [{p.Id}] {p.Title}: {p.Brief}";
            foreach (var q in round.Explain.Where(q => q.Phase == p.Id))
            {
                s += $"\n   Question [{q.Id}]: {q.Question}";
                if (round.ExplainKeys.FirstOrDefault(k => k.Id == q.Id)?.Key is { } key) s += $"\n   Key: {key}";
            }
            foreach (var probe in round.Dossier.Probes.GetValueOrDefault(p.Id) ?? []) s += $"\n   Probe: {probe.Ask}\n     Good answer: {probe.Listen}";
            return s;
        })));
        if (round.Bugs.Count > 0)
        {
            output.Add("### The planted bugs (never say one aloud until it is found; the live state says which are)\n" + Lines(round.Bugs, b =>
                $"- {b.Id} ({b.Phase}): {b.What}" + (b.Reported is { } reported ? $"\n  Reported as: {reported}" : "")
                    + "\n  Held back until found: " + string.Join("; ", b.NeverReveal)));
        }
        if (round.Dossier.Watch.Count > 0)
        {
            output.Add("### The watch list (traps the simulated runs showed)\n" + Lines(round.Dossier.Watch, w =>
            {
                var s = $"- [{w.Id}] ({w.Phase}) {w.Trap}\n  Ask: {w.Probe}";
                var shows = (w.Signals ?? []).Concat((w.Wrong ?? []).Select(x => $"the tests of {x} failing alone")).ToList();
                if (shows.Count > 0) s += "\n  Shown by: " + string.Join(", ", shows);
                return s;
            }));
        }
        if (round.Dossier.NeverReveal is { Count: > 0 } extra)
        {
            output.Add("### Also held back (never say these until they do)\n" + Lines(extra, x => $"- {x}"));
        }
        if (round.Chapter.Trimmed.Length > 0)
        {
            output.Add($"### How a strong run goes (one good way, not the only one)\n{round.Chapter.Trimmed}");
        }
        return string.Join("\n\n", output);
    }
}
