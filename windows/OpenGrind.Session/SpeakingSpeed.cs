using System.Globalization;
using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Session;

/// How fast the interviewer speaks (Settings → Voice → Interview speaking speed). The pitch never changes. Lessons don't use it: they
/// have their own control in the room (`LessonSpeed`).
[JsonConverter(typeof(RawEnum<SpeakingSpeed>))]
public enum SpeakingSpeed { Slower, Normal, Faster }

public static class SpeakingSpeedExtensions
{
    extension(SpeakingSpeed speed)
    {
        public string Id => RawEnum.Of(speed);

        public string DisplayName => speed switch
        {
            SpeakingSpeed.Slower => "Slower",
            SpeakingSpeed.Normal => "Normal",
            SpeakingSpeed.Faster => "Faster",
            _ => throw new ArgumentOutOfRangeException(nameof(speed)),
        };

        /// The pace as a multiple of the voice engine's own.
        public double Rate => speed switch
        {
            SpeakingSpeed.Slower => 0.85,
            SpeakingSpeed.Normal => 1,
            SpeakingSpeed.Faster => 1.15,
            _ => throw new ArgumentOutOfRangeException(nameof(speed)),
        };
    }
}

/// A lesson's speed, as a video player's: 1× is the tuned lesson pace, and the learner slides it in the room while the lesson runs,
/// heard within a fraction of a second. Everything that paces a lesson scales with it: the voice (`SpeakingPace.Lesson`) and the
/// teacher's beats between stretches (`SilenceSettings.LessonSpeed`).
public static class LessonSpeed
{
    public const double Slowest = 0.75;
    public const double Fastest = 2.0;
    /// The slider's smallest move.
    public const double Step = 0.05;
    /// What the keys move it by, landing on whole quarters.
    public const double Stride = 0.25;

    /// `speed` within the range, on the slider's steps: a hand-edited settings file can hold anything.
    public static double Nearest(double speed)
    {
        if (!double.IsFinite(speed)) return 1;
        // Whole hundredths, so 1.15 is 1.15 and not 1.1500000000000001.
        var snapped = Math.Round(Math.Round(speed / Step, MidpointRounding.AwayFromZero) * Step * 100, MidpointRounding.AwayFromZero) / 100;
        return Math.Min(Fastest, Math.Max(Slowest, snapped));
    }

    /// The next whole quarter faster, or the fastest.
    public static double Faster(double than) => Nearest(Math.Floor(Nearest(than) / Stride + 1e-9) * Stride + Stride);

    /// The next whole quarter slower, or the slowest.
    public static double Slower(double than) => Nearest(Math.Ceiling(Nearest(than) / Stride - 1e-9) * Stride - Stride);

    /// "1×", "1.25×", "0.75×".
    public static string Label(double speed)
    {
        var text = speed.ToString("0.00", CultureInfo.InvariantCulture).TrimEnd('0').TrimEnd('.');
        return text + "×";
    }
}

/// How a session's voice is paced: the speaking speed, and the pause between sentences.
public sealed record SpeakingPace
{
    /// A multiple of the voice engine's own pace.
    public double Rate { get; init; }
    /// Extra silence between the sentences of one line, in seconds.
    public double SentencePause { get; init; }

    public SpeakingPace(double rate = 1, double sentencePause = 0)
    {
        Rate = rate;
        SentencePause = sentencePause;
    }

    /// A lesson at `speed` (`LessonSpeed`): at 1× the voice at `LessonRate` of its own pace with `LessonSentencePause` between
    /// sentences; faster or slower, the rate scales with the speed and the pause against it.
    public static SpeakingPace Lesson(double speed) => new(LessonRate * speed, LessonSentencePause / speed);

    /// An interview at the chosen speed, with no added pause, as an interviewer would speak.
    public static SpeakingPace Interview(SpeakingSpeed speed) => new(speed.Rate);

    /// The pace a session of `purpose` starts at: Learn at the lesson speed last chosen in a room, anything else at the interview
    /// speaking speed.
    public static SpeakingPace Of(OpenGrindSettings settings, SessionPurpose purpose) =>
        purpose == SessionPurpose.Learn ? Lesson(LessonSpeed.Nearest(settings.LessonSpeed)) : Interview(settings.SpeakingSpeed);

    /// A lesson's pace at 1×: the voice's own. PocketTTS speaks lesson lines at about 197 words a minute; with the pauses they come to
    /// about 185 (docs/mac/modules/audio.md § Speaking speed).
    public const double LessonRate = 1.0;
    public const double LessonSentencePause = 0.32;
}
