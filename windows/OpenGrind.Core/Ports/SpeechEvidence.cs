using System.Globalization;
using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// How voice-like the audio of a turn was, up to the pause it was analysed at. These are the signals that tell a word from a
/// noise the recogniser turned into one (`NoiseFilter`; docs/mac/modules/audio.md § Noise that became words).
public sealed record SpeechEvidence
{
    /// Seconds the energy gate called speech (the turn's stretches, start to pause).
    [JsonRequired] public double SpeechSeconds { get; set; }
    /// Seconds Silero called speech: its windows at or above the speech threshold, times the spacing between windows.
    [JsonRequired] public double VoicedSeconds { get; set; }
    /// Highest Silero probability over the turn's speech.
    [JsonRequired] public float PeakVoice { get; set; }
    /// Mean Silero probability over the windows that overlap the turn's speech.
    [JsonRequired] public float MeanVoice { get; set; }
    /// The loudest 20 ms frame of the turn's speech, in dB above the tracked noise floor.
    [JsonRequired, JsonPropertyName("peakAboveFloorDB")] public float PeakAboveFloorDB { get; set; }
    /// The recogniser's mean token confidence for the turn (0…1); null when it gives none.
    public float? RecognizerConfidence { get; set; }
    /// The streaming recogniser put out any text for the turn.
    [JsonRequired] public bool StreamingHeard { get; set; }

    public SpeechEvidence(
        double speechSeconds, double voicedSeconds, float peakVoice, float meanVoice, float peakAboveFloorDB,
        float? recognizerConfidence = null, bool streamingHeard = true)
    {
        SpeechSeconds = speechSeconds; VoicedSeconds = voicedSeconds; PeakVoice = peakVoice;
        MeanVoice = meanVoice; PeakAboveFloorDB = peakAboveFloorDB;
        RecognizerConfidence = recognizerConfidence; StreamingHeard = streamingHeard;
    }

    /// One line for logs and the debug drawer: "0.18 s voiced of 0.42 s · voice 0.61 (peak 0.93) · +14 dB · recogniser 0.48".
    [JsonIgnore]
    public string Summary
    {
        get
        {
            var c = CultureInfo.InvariantCulture;
            var parts = new List<string>
            {
                string.Format(c, "{0:F2} s voiced of {1:F2} s", VoicedSeconds, SpeechSeconds),
                string.Format(c, "voice {0:F2} (peak {1:F2})", MeanVoice, PeakVoice),
                string.Format(c, "+{0:F0} dB", PeakAboveFloorDB),
            };
            if (RecognizerConfidence is { } confidence) parts.Add(string.Format(c, "recogniser {0:F2}", confidence));
            if (!StreamingHeard) parts.Add("no partials");
            return string.Join(" · ", parts);
        }
    }
}

/// The room's background noise, measured over the first seconds of listening, before the interviewer speaks; the energy gate's
/// floor and margin start from it.
public sealed record RoomMeasurement
{
    [JsonConverter(typeof(RawEnum<OutcomeType>))]
    public enum OutcomeType
    {
        /// Measured; the gate uses it.
        Measured,
        /// Someone spoke while it was measuring: the defaults stand.
        SpeechHeard,
        /// The interviewer started before enough was heard: the defaults stand.
        TooShort,
    }

    [JsonRequired] public OutcomeType Outcome { get; set; }
    /// Seconds of audio measured.
    [JsonRequired] public double Seconds { get; set; }
    /// Quiet frames: the 10th percentile of 20 ms frame levels, dBFS.
    [JsonRequired, JsonPropertyName("floorDB")] public float FloorDB { get; set; }
    /// Loud frames: the 95th percentile, dBFS.
    [JsonRequired, JsonPropertyName("noiseDB")] public float NoiseDB { get; set; }
    /// Highest Silero probability heard while measuring.
    [JsonRequired] public float PeakVoice { get; set; }
    /// The margin above the floor the energy gate now uses, dB.
    [JsonRequired, JsonPropertyName("marginDB")] public float MarginDB { get; set; }
    /// The level a frame must now exceed to count as loud, dBFS.
    [JsonRequired, JsonPropertyName("thresholdDB")] public float ThresholdDB { get; set; }

    public RoomMeasurement(OutcomeType outcome, double seconds, float floorDB, float noiseDB, float peakVoice, float marginDB, float thresholdDB)
    {
        Outcome = outcome; Seconds = seconds; FloorDB = floorDB; NoiseDB = noiseDB;
        PeakVoice = peakVoice; MarginDB = marginDB; ThresholdDB = thresholdDB;
    }

    /// One line for logs and the debug drawer.
    [JsonIgnore]
    public string Summary
    {
        get
        {
            var c = CultureInfo.InvariantCulture;
            return Outcome switch
            {
                OutcomeType.Measured => string.Format(c,
                    "{0:F1} s measured: floor {1:F0} dBFS, noise up to {2:F0} dBFS; gate {3:F0} dB above the floor (opens at {4:F0} dBFS)",
                    Seconds, FloorDB, NoiseDB, MarginDB, ThresholdDB),
                OutcomeType.SpeechHeard => string.Format(c,
                    "Speech heard after {0:F1} s of measuring (voice {1:F2}): the default gate stands ({2:F0} dB margin)",
                    Seconds, PeakVoice, MarginDB),
                _ => string.Format(c,
                    "Only {0:F1} s measured before the interviewer spoke: the default gate stands ({1:F0} dB margin)", Seconds, MarginDB),
            };
        }
    }
}
