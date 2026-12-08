namespace OpenGrind.Session;

/// How well you knew a card.
public enum CardMark { Knew, Partly, Not }

public static class CardMarkExtensions
{
    extension(CardMark mark)
    {
        public string Title => mark switch
        {
            CardMark.Knew => "Knew it",
            CardMark.Partly => "Partly",
            _ => "Didn't know",
        };

        /// `rawValue`: the word user.db keeps.
        public string RawValue => mark switch
        {
            CardMark.Knew => "knew",
            CardMark.Partly => "partly",
            _ => "not",
        };
    }

    extension(CardMark)
    {
        /// `CardMark(rawValue:)`.
        public static CardMark? FromRawValue(string? raw) => raw switch
        {
            "knew" => CardMark.Knew,
            "partly" => CardMark.Partly,
            "not" => CardMark.Not,
            _ => null,
        };
    }
}

public sealed record CardMarkRecord(string QuestionID, CardMark Mark, DateTimeOffset At, int Seen = 1);

/// Where card marks live. The data layer's `UserStore` keeps them in user.db (`UserRoomsStorage`); tests use `RoomsMemoryStore`.
public interface ICardMarkStoring
{
    Dictionary<string, CardMarkRecord> AllMarks();

    /// Sets the latest mark for the card and counts one more time seen.
    void SetMark(CardMark mark, string questionID, DateTimeOffset at);
}
