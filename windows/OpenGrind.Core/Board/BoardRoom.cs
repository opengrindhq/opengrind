using System.Text.Json.Serialization;

namespace OpenGrind.Core;

/// Where a board session is: a lesson, a debrief, help or an interview (`formats/cues.json` rights.rooms). A debrief
/// has a lesson's rights and limits; help has a lesson's, with what `formats/cues.json` reading.help holds back.
[JsonConverter(typeof(RawEnum<BoardRoom>))]
public enum BoardRoom { Lesson, Debrief, Help, Interview }

public static class BoardRoomExtensions
{
    extension(BoardRoom room)
    {
        /// The key of `formats/cues.json` tag.most and tag.points: a debrief and help count as a lesson.
        public string LimitsKey => room == BoardRoom.Interview ? "interview" : "lesson";

        /// The room the board page is opened in (`formats/board.schema.json` pageRoom): help is performed as a lesson.
        public BoardRoom PageRoom => room == BoardRoom.Help ? BoardRoom.Lesson : room;
    }
}

/// What a question has, which decides the rights with the room (`formats/cues.json` rights.has).
public sealed record BoardHas
{
    [JsonRequired] public bool Tests { get; set; }
    [JsonRequired] public bool Estimates { get; set; }
    [JsonRequired] public bool Figures { get; set; }
    [JsonRequired] public bool Stages { get; set; }

    public BoardHas(bool tests = false, bool estimates = false, bool figures = false, bool stages = false)
    {
        Tests = tests; Estimates = estimates; Figures = figures; Stages = stages;
    }
}
