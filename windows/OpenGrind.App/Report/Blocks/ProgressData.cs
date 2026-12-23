// Ported in full. Swift's tuples are small records here (`ProgressRadarPoint`, `ProgressLine`).
using System.Globalization;
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// One of Your progress's tabs: a kind of interview whose reports score the same skills.
public enum ProgressTrack { Coding, Sql, SystemDesign, MlDesign, Build, Codebase }

public static class ProgressTrackWords
{
    extension(ProgressTrack track)
    {
        public string Title => track switch
        {
            ProgressTrack.Coding => "Coding",
            ProgressTrack.Sql => "SQL",
            ProgressTrack.SystemDesign => "System design",
            ProgressTrack.MlDesign => "ML design",
            ProgressTrack.Build => HomeFile.Shared.NameOfCategory("build"),
            _ => HomeFile.Shared.NameOfCategory("debug-review"),
        };

        /// The skills its reports score, in the rubric's order: ids as the radar keys them, and names.
        public List<ProgressSkill> Skills => track switch
        {
            ProgressTrack.Coding or ProgressTrack.Sql => Rubric(RubricDimension.Dimensions(SessionFormat.Coding)),
            ProgressTrack.SystemDesign => Rubric(RubricDimension.Dimensions(SessionFormat.SystemDesign, DesignRound.Hld)),
            ProgressTrack.MlDesign => Rubric(RubricDimension.Dimensions(SessionFormat.SystemDesign, DesignRound.Ml)),
            ProgressTrack.Build => Rubric(RubricDimension.Dimensions(SessionFormat.Build)),
            // A Codebase Interview's report scores what an interview with the assistant shows.
            _ => Enum.GetValues<CodebaseDimension>().Select(d => new ProgressSkill(RawEnum.Of(d), d.Title)).ToList(),
        };
    }

    private static List<ProgressSkill> Rubric(List<RubricDimension> dimensions) =>
        dimensions.Select(d => new ProgressSkill(RawEnum.Of(d), Format.RubricDimension(d))).ToList();

    /// The tab an interview report in History is on; null for anything else (a lesson, a practice, an interview with no verdict, a Codebase
    /// Interview, whose report is its own file and is read apart).
    public static ProgressTrack? Of(SessionHistoryEntry entry)
    {
        if (entry.Overall is null || entry.IsLearn || entry.IsPractice) return null;
        return entry.Problem.SessionFormat switch
        {
            SessionFormat.Coding => entry.Record.Language == CodeLanguage.Sql ? ProgressTrack.Sql : ProgressTrack.Coding,
            SessionFormat.SystemDesign => entry.Problem.DesignRound == DesignRound.Ml ? ProgressTrack.MlDesign : ProgressTrack.SystemDesign,
            SessionFormat.Build => ProgressTrack.Build,
            _ => null,
        };
    }
}

public sealed record ProgressSkill(string Id, string Name);

/// One report as Your progress reads it: when, its scores by skill id, and its verdict.
public sealed record ProgressReport(string Id, DateTimeOffset Date, Dictionary<string, int> Scores, Report.HireSignal? Overall);

/// A skill and its score in the latest report.
public sealed record ProgressRadarPoint(ProgressSkill Skill, int Score);

/// A skill's scores over the last reports, oldest first.
public sealed record ProgressLine(ProgressSkill Skill, List<int> Values);

/// One tab of Your progress: a track's reports, oldest first, and what the page says about them. Every figure is read from the reports; a
/// skill that a report didn't score is left out of that report's point.
public sealed record ProgressData(ProgressTrack Track, List<ProgressReport> Reports)
{
    /// Every report is on 5, a Codebase Interview's included (one on 4 is left out of the tab).
    public const int MaxScore = 5;
    /// The radar compares the latest report with the latest one at least this many days older.
    public const int CompareDays = 28;
    /// The verdict chips: the last this many.
    public const int VerdictCount = 10;

    public List<ProgressSkill> Skills => Track.Skills;
    public ProgressReport? Latest => Reports.LastOrDefault();

    /// The radar's dashed outline: the latest report at least four weeks before the latest; else the oldest; null with one report.
    public ProgressReport? Compared
    {
        get
        {
            if (Latest is not { } latest || Reports.Count < 2) return null;
            var cutoff = latest.Date.AddDays(-CompareDays);
            return Reports.LastOrDefault(r => r.Date <= cutoff) ?? Reports[0];
        }
    }

    /// The radar's skills: the latest report's scores, in the rubric's order.
    public List<ProgressRadarPoint> Radar =>
        Latest is not { } latest ? [] : Skills.Where(s => latest.Scores.ContainsKey(s.Id)).Select(s => new ProgressRadarPoint(s, latest.Scores[s.Id])).ToList();

    /// Each skill's scores over the last `SkillTrendPoint.Window` reports, oldest first; a skill with fewer than two is left out.
    public List<ProgressLine> Lines
    {
        get
        {
            var window = Reports.TakeLast(SkillTrendPoint.Window).ToList();
            return Skills.Select(s => new ProgressLine(s, window.Where(r => r.Scores.ContainsKey(s.Id)).Select(r => r.Scores[s.Id]).ToList()))
                .Where(l => l.Values.Count >= 2).ToList();
        }
    }

    public sealed record WeakestSkill(ProgressSkill Skill, int Score, int FlatFor);

    /// The skill with the lowest score in the latest report (the first in the rubric's order on a tie).
    public WeakestSkill? Weakest
    {
        get
        {
            if (Latest is not { } latest) return null;
            ProgressRadarPoint? low = null;
            foreach (var point in Radar)
            {
                if (low is null || point.Score < low.Score) low = point;
            }
            if (low is null) return null;
            var flat = 0;
            for (var i = Reports.Count - 1; i >= 0; i--)
            {
                if (!Reports[i].Scores.TryGetValue(low.Skill.Id, out var score)) continue;
                if (score != low.Score) break;
                flat++;
            }
            return new WeakestSkill(low.Skill, low.Score, flat);
        }
    }

    /// "Flat for 4 reports." when it hasn't moved; else null.
    public string? WeakestNote => Weakest is { FlatFor: >= 2 } weakest ? $"Flat for {weakest.FlatFor} reports." : null;

    public sealed record Improved(ProgressSkill Skill, int From, int To, DateTimeOffset Since)
    {
        public int Change => To - From;
    }

    /// The skill that rose most from the radar's dashed report to the latest; null when none rose.
    public Improved? MostImproved
    {
        get
        {
            if (Latest is not { } latest || Compared is not { } compared) return null;
            Improved? best = null;
            foreach (var skill in Skills)
            {
                if (!latest.Scores.TryGetValue(skill.Id, out var now) || !compared.Scores.TryGetValue(skill.Id, out var then) || now <= then) continue;
                if (best is null || now - then > best.Change) best = new Improved(skill, then, now, compared.Date);
            }
            return best;
        }
    }

    /// The last `VerdictCount` verdicts, oldest first.
    public List<ProgressReport> Verdicts => Reports.Where(r => r.Overall is not null).TakeLast(VerdictCount).ToList();

    /// "Lean hire in the last 2." when the latest verdicts agree; else "Last: Lean hire."; null with none.
    public string? VerdictNote
    {
        get
        {
            var verdicts = Verdicts;
            if (verdicts.LastOrDefault()?.Overall is not { } last) return null;
            var step = VerdictScale.Step(last);
            var same = 0;
            for (var i = verdicts.Count - 1; i >= 0 && verdicts[i].Overall is { } o && VerdictScale.Step(o) == step; i--) same++;
            var name = VerdictScale.Names[step];
            return same >= 2 ? $"{name} in the last {same}." : $"Last: {name}.";
        }
    }

    /// The header's line: "5 interviews · 14 Nov – 8 Dec".
    public string Summary
    {
        get
        {
            if (Reports.Count == 0) return "No interviews yet";
            var count = $"{Reports.Count} interview{(Reports.Count == 1 ? "" : "s")}";
            var from = Day(Reports[0].Date);
            var to = Day(Reports[^1].Date);
            return from == to ? $"{count} · {to}" : $"{count} · {from} – {to}";
        }
    }

    /// "14 Nov": the short day the page names dates by.
    public static string Day(DateTimeOffset date) => date.ToLocalTime().ToString("d MMM", CultureInfo.InvariantCulture);

    /// Every tab that has a report, in the tabs' order: History's interview reports by track, and Codebase Interviews' reports on 5.
    public static List<ProgressData> Load(IEnumerable<SessionHistoryEntry> history, SessionStore store)
    {
        var byTrack = new Dictionary<ProgressTrack, List<ProgressReport>>();
        foreach (var entry in history)
        {
            if (ProgressTrackWords.Of(entry) is { } track)
            {
                Report? report;
                try { report = store.Load(entry.Id).Report; } catch { report = null; }
                if (report is null) continue;
                var scores = new Dictionary<string, int>();
                foreach (var d in report.Dimensions) scores.TryAdd(RawEnum.Of(d.Dimension), d.Score);
                Add(track, new ProgressReport(entry.Id, entry.Date, scores, report.Overall));
            }
            else if (entry.Practice?.CodebaseInterview == true)
            {
                // An old Codebase report is on 4 and has no verdict: it isn't comparable, so it stays off the tab.
                if (new SessionDirectory(entry.Directory).ReadCodebaseReport() is not { } report || report.MaxScore != MaxScore) continue;
                var scores = new Dictionary<string, int>();
                foreach (var d in report.Dimensions)
                {
                    if (d.Score is { } score) scores.TryAdd(RawEnum.Of(d.Dimension), score);
                }
                if (scores.Count == 0) continue;
                Add(ProgressTrack.Codebase, new ProgressReport(entry.Id, entry.Date, scores, report.Overall));
            }
        }
        return Enum.GetValues<ProgressTrack>()
            .Where(t => byTrack.TryGetValue(t, out var reports) && reports.Count > 0)
            .Select(t => new ProgressData(t, byTrack[t].OrderBy(r => r.Date).ToList())).ToList();

        void Add(ProgressTrack track, ProgressReport report)
        {
            if (!byTrack.TryGetValue(track, out var list)) byTrack[track] = list = [];
            list.Add(report);
        }
    }
}

#if !OG_PURE
public sealed partial class AppModel
{
    /// `ProgressData.Load` off the UI thread, History read again from disk.
    public async Task<List<ProgressData>> ProgressTabs()
    {
        var store = Store;
        return await Task.Run(() => ProgressData.Load(store.History(), store));
    }
}
#endif
