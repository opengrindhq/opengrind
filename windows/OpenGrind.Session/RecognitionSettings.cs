using System.Text.Json;
using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Session;

/// How the candidate's speech is recognised (Settings → Voice).
public sealed record RecognitionSettings
{
    /// The recogniser that transcribes each finished turn: the text the interviewer reads.
    /// Partials always come from Parakeet EOU, whatever this says.
    public TurnRecognizer Model { get; set; } = TurnRecognizer.Recommended;
    /// Words the user wants recognised: names, libraries, terms the recogniser gets wrong.
    /// Sent to the recogniser ahead of the problem's vocabulary (`SpeechVocabulary.terms`).
    /// Kept clean by whoever writes it (`SpeechVocabulary.parseDictionary`).
    public List<string> Dictionary { get; set; } = [];

    public RecognitionSettings() { }

    /// Swift's synthesized `==`: the dictionary by content.
    public bool Equals(RecognitionSettings? other) => other is not null && Model == other.Model && Dictionary.SequenceEqual(other.Dictionary);
    public override int GetHashCode() => HashCode.Combine(Model, Dictionary.Count);
}

/// The recognisers Settings → Voice offers for the turn re-decode. The interview
/// bench's numbers behind the choice show in Advanced (docs/mac/modules/audio.md § The interview
/// bench). Parakeet TDT Bark 3.0, Nemotron streaming, Apple's dictation model and CTC boosting
/// were measured too and aren't offered: worse on every count, with nothing to trade for it.
///
/// Decoded leniently: a name this build doesn't know (a later build's choice, or one dropped)
/// reads as the recommendation instead of failing the whole settings file.
[JsonConverter(typeof(TurnRecognizerCoding))]
public enum TurnRecognizer
{
    [JsonStringEnumMemberName("parakeet-tdt-v2")] ParakeetV2,
    [JsonStringEnumMemberName("parakeet-tdt-v3")] ParakeetV3,
    [JsonStringEnumMemberName("parakeet-ultra")] ParakeetUltra,
    [JsonStringEnumMemberName("apple-speech")] Apple,
}

/// `TurnRecognizer`'s decoding: anything but a known name (a number, null, an object) is the recommendation.
public sealed class TurnRecognizerCoding : JsonConverter<TurnRecognizer>
{
    public override bool HandleNull => true;

    public override TurnRecognizer Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var raw = reader.TokenType == JsonTokenType.String ? reader.GetString() : null;
        reader.Skip();
        return RawEnum.Parse<TurnRecognizer>(raw) ?? TurnRecognizer.Recommended;
    }

    public override void Write(Utf8JsonWriter writer, TurnRecognizer value, JsonSerializerOptions options) =>
        writer.WriteStringValue(RawEnum.Of(value));
}

/// The interview bench, 30 Oct 2026: 114 lines a candidate says in seven synthetic voices
/// (three Indian English), release build, M5 Pro. Swift's nested `TurnRecognizer.Bench`.
public sealed record TurnRecognizerBench(
    /// Corpus word error rate.
    double WordErrors,
    /// Complexities, techniques, identifiers and numbers recognised.
    double KeyTerms,
    /// Re-decoding a 5 s turn.
    TimeSpan FiveSecondTurn);

public static class TurnRecognizerExtensions
{
    extension(TurnRecognizer)
    {
        public static TurnRecognizer Recommended => TurnRecognizer.ParakeetV2;
    }

    extension(TurnRecognizer recognizer)
    {
        public string Id => RawEnum.Of(recognizer);

        /// What can stand in when this one can't run, in order: the other Parakeet models, best on
        /// the bench first. Never Apple's: at almost three times the word errors it would be a
        /// downgrade the candidate couldn't see.
        public List<TurnRecognizer> StandIns =>
            new[] { TurnRecognizer.ParakeetV2, TurnRecognizer.ParakeetUltra, TurnRecognizer.ParakeetV3 }.Where(r => r != recognizer).ToList();

        public string DisplayName => recognizer switch
        {
            TurnRecognizer.ParakeetV2 => "Parakeet TDT v2",
            TurnRecognizer.ParakeetV3 => "Parakeet TDT v3",
            TurnRecognizer.ParakeetUltra => "Parakeet Ultra",
            TurnRecognizer.Apple => "Apple on-device",
            _ => throw new ArgumentOutOfRangeException(nameof(recognizer)),
        };

        /// What tells one from another when choosing, in plain words. The bench's figures are in Advanced.
        public string Summary => recognizer switch
        {
            TurnRecognizer.ParakeetV2 => "English only.",
            TurnRecognizer.ParakeetV3 => "Multilingual.",
            TurnRecognizer.ParakeetUltra => "Multilingual. The largest download.",
            TurnRecognizer.Apple => "Much less accurate: mishears many code terms.",
            _ => throw new ArgumentOutOfRangeException(nameof(recognizer)),
        };

        public TurnRecognizerBench Bench => recognizer switch
        {
            TurnRecognizer.ParakeetV2 => new(0.040, 0.907, TimeSpan.FromMilliseconds(43)),
            TurnRecognizer.ParakeetV3 => new(0.043, 0.899, TimeSpan.FromMilliseconds(44)),
            TurnRecognizer.ParakeetUltra => new(0.040, 0.904, TimeSpan.FromMilliseconds(45)),
            TurnRecognizer.Apple => new(0.109, 0.704, TimeSpan.FromMilliseconds(96)),
            _ => throw new ArgumentOutOfRangeException(nameof(recognizer)),
        };

        /// Why it can't run now, as the end of a sentence that starts with its name.
        internal string UnavailableReason => recognizer == TurnRecognizer.Apple ? "isn't installed on this PC" : "isn't downloaded";
    }
}

/// The recogniser an interview will transcribe turns with, and whether it stands in for the
/// one in Settings.
public sealed record RecognizerChoice
{
    /// The one Settings asked for.
    public TurnRecognizer Requested { get; set; }
    /// The one that will run; null when none can.
    public TurnRecognizer? Recognizer { get; set; }

    public RecognizerChoice(TurnRecognizer requested, TurnRecognizer? recognizer)
    {
        Requested = requested;
        Recognizer = recognizer;
    }

    public bool IsFallback => Recognizer != Requested;

    /// Why `recognizer` isn't the requested one, for a notice; null when it is.
    public string? FallbackReason
    {
        get
        {
            if (!IsFallback) return null;
            if (Recognizer is not { } recognizer)
            {
                return $"{Requested.DisplayName} {Requested.UnavailableReason}, and no other recogniser is downloaded.";
            }
            return $"{Requested.DisplayName} {Requested.UnavailableReason}, so {recognizer.DisplayName} transcribes your turns. "
                + (Requested == TurnRecognizer.Apple ? "Install it in Settings → Voice." : "Download it in Settings → Voice.");
        }
    }

    /// The model to download when none can run: the requested one's, or v2's for Apple's.
    public ModelManager.Model? MissingModel =>
        Recognizer is null ? Requested.Model ?? TurnRecognizer.Recommended.Model : null;

    /// `requested` if it can run, else the first of its stand-ins that can.
    public static RecognizerChoice Resolve(TurnRecognizer requested, Func<TurnRecognizer, bool> canRun)
    {
        TurnRecognizer? recognizer = new[] { requested }.Concat(requested.StandIns).Where(canRun).Select(r => (TurnRecognizer?)r).FirstOrDefault();
        return new RecognizerChoice(requested, recognizer);
    }
}
