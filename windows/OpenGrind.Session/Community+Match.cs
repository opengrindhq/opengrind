using System.Globalization;
using System.Text.Json;

namespace OpenGrind.Session;

/// `POST /v1/match` (formats/api.yaml): which catalog questions a person's rough description means, picked by the API from a shortlist the app
/// found in its own catalog. Live, never through the outbox: on any error the box falls back to its own search.
public interface IQuestionMatching
{
    Task<CommunityClient.MatchResult> Match(CommunityClient.MatchRequest request, string session);
}

public sealed partial record CommunityClient : IQuestionMatching
{
    public sealed record MatchRequest
    {
        public sealed record Candidate(string Id, string Title, string? Summary);

        public string Text { get; init; }
        public List<Candidate> Shortlist { get; init; }

        /// The limits the API holds the request to: at most 300 UTF-16 units of text, at most 30 candidates, each summary cut to 200.
        /// The server counts UTF-16 units, so the cuts do too, never splitting a character.
        public const int TextLimit = 300;
        public const int ShortlistLimit = 30;
        public const int SummaryLimit = 200;

        public MatchRequest(string text, List<Candidate> shortlist)
        {
            Text = PrefixUTF16(text.Trim(), TextLimit);
            Shortlist = [.. shortlist.Take(ShortlistLimit).Select(candidate => candidate with
            {
                Id = PrefixUTF16(candidate.Id, 120),
                Title = PrefixUTF16(candidate.Title, 200),
                Summary = candidate.Summary is { } summary && PrefixUTF16(summary, SummaryLimit) is { Length: > 0 } cut ? cut : null,
            })];
        }

        /// The longest start of `text` that is at most `limit` UTF-16 units, whole characters only.
        public static string PrefixUTF16(string text, int limit)
        {
            if (text.Length <= limit) return text;
            var units = 0;
            var enumerator = StringInfo.GetTextElementEnumerator(text);
            while (enumerator.MoveNext())
            {
                var element = enumerator.GetTextElement();
                if (units + element.Length > limit) break;
                units += element.Length;
            }
            return text[..units];
        }
    }

    public sealed record MatchResult
    {
        public sealed record Pick(string Id, string Confidence);

        public List<Pick> Picks { get; init; } = [];
        public bool Cached { get; init; }

        public MatchResult() { }

        public MatchResult(List<Pick> picks, bool cached = false)
        {
            Picks = picks;
            Cached = cached;
        }
    }

    /// A 429 or 503 from the matcher: wait `RetryAfter`, or with none, ask no more this session.
    public sealed class MatchBusy(int status, TimeSpan? retryAfter) : Exception($"The matcher is busy ({status}).")
    {
        public int Status { get; } = status;
        public TimeSpan? RetryAfter { get; } = retryAfter;

        /// Retry-After in seconds, or as an HTTP date.
        public static TimeSpan? Seconds(string? header, DateTimeOffset? now = null)
        {
            if (header?.Trim() is not { Length: > 0 } value) return null;
            if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var seconds)) return TimeSpan.FromSeconds(Math.Max(0, seconds));
            if (DateTimeOffset.TryParseExact(value, "r", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var date))
            {
                var wait = date - (now ?? DateTimeOffset.UtcNow);
                return wait < TimeSpan.Zero ? TimeSpan.Zero : wait;
            }
            return null;
        }
    }

    public async Task<MatchResult> Match(MatchRequest request, string session)
    {
        using var message = BuildRequest("POST", "v1/match", JsonSerializer.Serialize(request, SessionJson.Default.MatchRequest), session);
        var answer = await Perform(message).ConfigureAwait(false);
        if (answer.Status is 429 or 503)
        {
            var header = answer.Headers.RetryAfter is { } retry ? retry.Delta is { } delta ? ((int)delta.TotalSeconds).ToString(CultureInfo.InvariantCulture)
                : retry.Date?.ToString("r", CultureInfo.InvariantCulture) : null;
            throw new MatchBusy(answer.Status, MatchBusy.Seconds(header));
        }
        if (answer.Status is < 200 or >= 300)
            throw new CommunityError.Server(answer.Status, ErrorMessage(answer.Body) ?? $"OpenGrind answered {answer.Status}.");
        return JsonSerializer.Deserialize(answer.Body, SessionJson.Default.MatchResult) ?? throw new JsonException("The answer was null.");
    }
}
