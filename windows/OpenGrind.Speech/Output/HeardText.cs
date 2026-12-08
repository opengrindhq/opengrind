using System.Globalization;

namespace OpenGrind.Speech;

/// What the candidate has heard of a line, estimated from how far playback has got through each text chunk's audio. Within a chunk,
/// words are assumed to take time in proportion to their length in letters and digits (plus one for the gap after each word), spread over
/// the chunk's speech span (the audio minus leading and trailing silence). A word counts as heard once playback is past its middle: a
/// word cut in half was still understood. The Mac's `HeardText`, line for line.
public static class HeardText
{
    public sealed record Chunk(
        string Text,
        /// Offset (samples) of the first and last audible sample in this chunk's audio.
        int SpeechStart, int SpeechEnd,
        /// Samples of this chunk played so far.
        int HeardSamples,
        /// The chunk's audio is complete (synthesis finished).
        bool Complete,
        /// Sample rate, for estimating unfinished chunks.
        double SampleRate,
        /// The chunk's audio has a sound in it (`SpeechStart` means something).
        bool Audible = true,
        /// Synthesis failed: the audio, if any, stops partway through the words.
        bool Failed = false,
        /// The pace the audio plays at (`LocalSpeechOutput.Configuration.SpeakingRate`), for estimating unfinished chunks.
        double Speed = 1);

    /// Typical speaking pace of the TTS voices, used to guess the length of a chunk whose audio is still being synthesised.
    public const double SecondsPerCharacter = 0.065;

    public static string Estimate(IReadOnlyList<Chunk> chunks)
    {
        var heard = new List<string>();
        foreach (var chunk in chunks)
        {
            // Nothing in it to hear (synthesis failed, or rendered silence). Skip it: stopping here hid every sentence that played after it.
            if (chunk.Complete && !chunk.Audible) continue;
            if (chunk.HeardSamples <= 0) break;
            var words = chunk.Text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            var allPlayed = chunk.Complete && chunk.HeardSamples >= chunk.SpeechEnd;
            if (allPlayed && !chunk.Failed)
            {
                heard.AddRange(words);
                continue;
            }
            heard.AddRange(HeardWords(words, chunk));
            // A failed chunk's audio ran out partway through its words; the rest never comes.
            if (!allPlayed) break;
        }
        return string.Join(" ", heard);
    }

    public static List<string> HeardWords(string[] words, Chunk chunk)
    {
        var weights = words.Select(w => (double)(w.Count(c => char.IsLetter(c) || char.IsNumber(c)) + 1)).ToArray();
        var total = weights.Sum();
        if (total <= 0) return [];
        double end = chunk.SpeechEnd;
        if (!chunk.Complete || chunk.Failed)
        {
            var characters = new StringInfo(chunk.Text).LengthInTextElements;
            end = Math.Max(end, chunk.SpeechStart + characters * SecondsPerCharacter / chunk.Speed * chunk.SampleRate);
        }
        double start = chunk.SpeechStart;
        var span = Math.Max(1, end - start);
        var output = new List<string>();
        var before = 0.0;
        for (var i = 0; i < words.Length; i++)
        {
            var middle = start + (before + weights[i] / 2) / total * span;
            if (chunk.HeardSamples < middle) break;
            output.Add(words[i]);
            before += weights[i];
        }
        return output;
    }
}

/// Where each line's audio sits on the player's timeline. Every buffer is scheduled at an explicit sample time, after whatever is already
/// scheduled and never earlier than `lead` samples past the render position (so it is never in the past). The played position then maps
/// back to (line, chunk, offset) exactly, including any gaps where synthesis fell behind playback.
public sealed class PlaybackTimeline
{
    public sealed record Segment(int Chunk, long Start, int Count, int OffsetInChunk);

    private readonly List<Segment> segments = [];
    public long NextFree { get; private set; }

    /// `after`: where the previous line's audio ends; lines never overlap.
    public PlaybackTimeline(long after = 0) => NextFree = after;

    /// Reserves `count` samples for `chunk`; returns where they start. A chunk's first samples start at least `gap` samples after what is
    /// already scheduled (a pause between sentences).
    public long Reserve(int count, int chunk, long renderPosition, long lead, long gap = 0)
    {
        var ofChunk = segments.Where(s => s.Chunk == chunk).ToList();
        var after = ofChunk.Count == 0 && segments.Count > 0 ? NextFree + gap : NextFree;
        var start = Math.Max(after, renderPosition + lead);
        var offset = ofChunk.Sum(s => s.Count);
        segments.Add(new Segment(chunk, start, count, offset));
        NextFree = start + count;
        return start;
    }

    /// Samples of `chunk` played by `position`.
    public int Heard(int chunk, long position) =>
        segments.Where(s => s.Chunk == chunk).Sum(s => (int)Math.Max(0, Math.Min(s.Count, position - s.Start)));

    /// Where sample `offset` of `chunk`'s audio sits on the timeline, once it is scheduled.
    public long? PositionOf(int offset, int chunk)
    {
        foreach (var s in segments)
            if (s.Chunk == chunk && offset - s.OffsetInChunk >= 0 && offset - s.OffsetInChunk < s.Count) return s.Start + (offset - s.OffsetInChunk);
        return null;
    }

    public long? EndSample => segments.Count == 0 ? null : segments[^1].Start + segments[^1].Count;
}
