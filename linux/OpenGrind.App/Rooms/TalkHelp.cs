namespace OpenGrind.App;

/// Help on a card or a story: minimal Milestone 3 bridge record (full Ask Sam card/story talk help lands in Milestone 4).
public abstract record TalkPlace
{
    private TalkPlace() { }
    public sealed record Card(string Id) : TalkPlace;
    public sealed record Story(string Id) : TalkPlace;
}
