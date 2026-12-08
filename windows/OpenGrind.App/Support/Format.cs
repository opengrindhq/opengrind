using System.Globalization;
using System.Text.RegularExpressions;
using OpenGrind.Core;

namespace OpenGrind.App;

/// Text formatting shared by the screens. Pure functions, so the rules are unit-tested.
public static partial class Format
{
    /// "4:05", or "1:02:09" past an hour: a timer's reading.
    public static string Clock(double seconds)
    {
        var total = Math.Max(0, (int)Math.Floor(seconds));
        int hours = total / 3600, minutes = total % 3600 / 60, secs = total % 60;
        return hours > 0 ? $"{hours}:{minutes:00}:{secs:00}" : $"{minutes}:{secs:00}";
    }

    /// "12 min", "1 h 5 min", "40 s": a duration in words for reports and History.
    public static string Duration(double seconds)
    {
        var total = Math.Max(0, (int)Math.Round(seconds, MidpointRounding.AwayFromZero));
        if (total < 60) return $"{total} s";
        var minutes = total / 60;
        if (minutes < 60) return $"{minutes} min";
        var rest = minutes % 60;
        return rest == 0 ? $"{minutes / 60} h" : $"{minutes / 60} h {rest} min";
    }

    /// "340 ms", or "1.25 s" from a second.
    public static string Latency(double seconds) =>
        seconds < 1 ? $"{(int)Math.Round(seconds * 1000, MidpointRounding.AwayFromZero)} ms" : string.Format(CultureInfo.InvariantCulture, "{0:0.00} s", seconds);

    /// "1 topic", "3 topics", "1,204 questions": a count and its noun, singular for exactly one. `plural` is for nouns that don't just
    /// take an s ("1 company", "2 companies").
    public static string Count(int n, string singular, string? plural = null) =>
        $"{n.ToString("N0", CultureInfo.InvariantCulture)} {(n == 1 ? singular : plural ?? singular + "s")}";

    public static string DifficultyWord(Difficulty difficulty) => difficulty switch { Difficulty.Easy => "Easy", Difficulty.Medium => "Medium", _ => "Hard" };

    /// "29 Oct 2026, 18:30".
    public static string DateTime(DateTimeOffset date) => date.ToLocalTime().ToString("d MMM yyyy, HH:mm", CultureInfo.InvariantCulture);

    /// "38 of 45 min": time used against the time booked, in whole minutes (at least 1).
    public static string MinutesUsed(double elapsed, double planned) =>
        $"{Math.Max(1, (int)Math.Round(elapsed / 60, MidpointRounding.AwayFromZero))} of {(int)planned} min";

    /// A constraint as maths: "1 <= `prices.length` <= 10^5" → "1 ≤ prices.length ≤ 10⁵".
    public static string Constraint(string text)
    {
        var superscripts = new Dictionary<char, char>
        {
            ['0'] = '⁰', ['1'] = '¹', ['2'] = '²', ['3'] = '³', ['4'] = '⁴', ['5'] = '⁵', ['6'] = '⁶', ['7'] = '⁷', ['8'] = '⁸', ['9'] = '⁹', ['-'] = '⁻',
        };
        var out_ = text.Replace("`", "").Replace("<=", "≤").Replace(">=", "≥").Replace("!=", "≠");
        return Power().Replace(out_, m => new string([.. m.Groups[1].Value.Where(superscripts.ContainsKey).Select(c => superscripts[c])]));
    }

    [GeneratedRegex(@"\^(-?\d+)")]
    private static partial Regex Power();
}

public static partial class Format
{
    public static string Strictness(Strictness strictness) => strictness switch
    {
        OpenGrind.Core.Strictness.Supportive => "Supportive",
        OpenGrind.Core.Strictness.Standard => "Standard",
        _ => "Demanding",
    };

    public static string Mode(IOMode mode) => mode switch
    {
        IOMode.Voice => "Voice",
        IOMode.TextInVoiceOut => "Text in, voice out",
        IOMode.Text => "Text",
        _ => "Voice in, text out",
    };

    public static string ModeDetail(IOMode mode, string interviewer = "the interviewer") => mode switch
    {
        IOMode.Voice => "Talk both ways",
        IOMode.TextInVoiceOut => $"You type, {interviewer} speaks",
        IOMode.Text => "Type both ways",
        _ => $"You talk, {interviewer} writes",
    };

    public static string StrictnessDetail(Strictness strictness) => strictness switch
    {
        OpenGrind.Core.Strictness.Supportive => "Warm, offers a hint when you stall.",
        OpenGrind.Core.Strictness.Standard => "Neutral and fair. Nudges once if you stall, then waits.",
        _ => "Brisk, pushes on edge cases and complexity.",
    };

    public static string Teaching(TeachingStyle style) => style switch
    {
        TeachingStyle.Walkthrough => "Walkthrough",
        _ => "Socratic",
    };

    /// The setup's note under the teaching control, from the learner's side.
    public static string TeachingDetail(TeachingStyle style, string teacher = "Sam") => style switch
    {
        TeachingStyle.Walkthrough => $"{teacher} explains the solution step by step; stop {teacher} any time to ask.",
        _ => $"{teacher} asks and you work each step out.",
    };

    public static string Effort(Effort effort) => effort switch
    {
        OpenGrind.Core.Effort.Low => "Low",
        OpenGrind.Core.Effort.Medium => "Medium",
        OpenGrind.Core.Effort.High => "High",
        OpenGrind.Core.Effort.Xhigh => "Extra high",
        _ => "Max",
    };

    /// "9.6 s", "1:24": an audio clip's length.
    public static string ClipLength(double seconds)
    {
        if (seconds < 60) return $"{seconds.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)} s";
        var total = (int)Math.Round(seconds);
        return $"{total / 60}:{total % 60:00}";
    }

    /// Dollars with enough precision for small amounts: "$0.042", "$1.37".
    public static string Cost(double usd) =>
        usd < 0.1 ? string.Format(CultureInfo.InvariantCulture, "${0:0.000}", usd) : string.Format(CultureInfo.InvariantCulture, "${0:0.00}", usd);

    /// "1,234" token counts.
    public static string Tokens(int count) => count.ToString("N0", CultureInfo.InvariantCulture);

    public static string ModeSymbol(IOMode mode) => mode switch
    {
        IOMode.Voice => "waveform",
        IOMode.TextInVoiceOut => "speaker.wave.2",
        IOMode.Text => "keyboard",
        _ => "text.bubble",
    };

    public static string EndReason(EndReason? reason) => reason switch
    {
        OpenGrind.Core.EndReason.Completed => "The interviewer closed the interview",
        OpenGrind.Core.EndReason.TimeUp => "Time ran out",
        OpenGrind.Core.EndReason.UserEnded => "Ended early",
        OpenGrind.Core.EndReason.Error => "Stopped by an error",
        _ => "Interrupted",
    };

    public static string RubricDimension(RubricDimension dimension) => dimension switch
    {
        OpenGrind.Core.RubricDimension.ProblemSolving => "Problem solving",
        OpenGrind.Core.RubricDimension.Coding => "Coding",
        OpenGrind.Core.RubricDimension.Communication => "Communication",
        OpenGrind.Core.RubricDimension.Testing => "Testing",
        OpenGrind.Core.RubricDimension.Complexity => "Complexity analysis",
        OpenGrind.Core.RubricDimension.Requirements => "Requirements",
        OpenGrind.Core.RubricDimension.Estimation => "Estimation and API",
        OpenGrind.Core.RubricDimension.Architecture => "High-level design",
        OpenGrind.Core.RubricDimension.DeepDive => "Deep dives",
        OpenGrind.Core.RubricDimension.Tradeoffs => "Trade-offs",
        OpenGrind.Core.RubricDimension.Modelling => "Modelling",
        OpenGrind.Core.RubricDimension.Extensibility => "Extensibility",
        OpenGrind.Core.RubricDimension.Correctness => "Correctness",
        OpenGrind.Core.RubricDimension.CodeQuality => "Code quality",
        OpenGrind.Core.RubricDimension.Framing => "Problem framing",
        OpenGrind.Core.RubricDimension.DataAndFeatures => "Data and features",
        OpenGrind.Core.RubricDimension.ModelChoice => "Model choice",
        OpenGrind.Core.RubricDimension.Evaluation => "Evaluation",
        _ => "Serving and monitoring",
    };

    public static string Route(OutputRoute route) => route switch
    {
        OutputRoute.Speakers => "Speakers",
        OutputRoute.Headphones => "Headphones",
        _ => "Unknown output",
    };

    /// "Tuesday 27 October 2026 at 9:40 PM": the report's eyebrow.
    public static string LongDateTime(DateTimeOffset date) =>
        date.ToLocalTime().ToString("dddd d MMMM yyyy 'at' h:mm tt", CultureInfo.InvariantCulture);

    /// A kept practice in a line: "With AI · step 2 of 3 · 14 min in · kept 2 hours ago".
    public static string KeptLine(CodebaseFormat format, OpenGrind.Session.CodebaseResume resume, DateTimeOffset? now = null) =>
        string.Join(" · ", format.Title, $"step {Math.Min(resume.Step, resume.Steps)} of {resume.Steps}", $"{Duration(resume.Seconds)} in",
            $"kept {KeptAgo(resume.UpdatedAt, now ?? DateTimeOffset.UtcNow)}");

    /// "just now", "5 minutes ago", "2 hours ago", "yesterday", "3 days ago".
    public static string KeptAgo(DateTimeOffset date, DateTimeOffset now)
    {
        var seconds = Math.Max(0, (now - date).TotalSeconds);
        int minutes = (int)(seconds / 60), hours = (int)(seconds / 3600), days = (int)(seconds / 86_400);
        if (minutes < 1) return "just now";
        if (hours < 1) return minutes == 1 ? "a minute ago" : $"{minutes} minutes ago";
        if (days < 1) return hours == 1 ? "an hour ago" : $"{hours} hours ago";
        return days == 1 ? "yesterday" : $"{days} days ago";
    }
}
