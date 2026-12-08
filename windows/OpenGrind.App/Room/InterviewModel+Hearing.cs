using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Push-to-talk and what the ears made of the room, for the dock and the debug drawer.
public sealed partial class InterviewModel
{
    /// The key held to talk, when this interview listens only while it is held.
    public TalkKey? TalkKey
    {
        get
        {
            if (IsDemo && PreviewTalk is { } preview) return preview.Key;
            return UsesMicrophone ? State.TalkKey : null;
        }
    }

    /// The talk key or the hold button is down.
    public bool IsTalkHeld
    {
        get
        {
            if (IsDemo && PreviewTalk is { } preview) return preview.Held;
            return State.IsTalkHeld;
        }
    }

    /// The key or the dock's button went down or up. Ignored without push-to-talk, and while muted the session ignores it too (mute wins).
    public void SetTalkHeld(bool held)
    {
        if (!IsLive || TalkKey is null) return;
        talkQueue?.Writer.TryWrite(held);
    }

    public RoomMeasurement? RoomMeasurement
    {
        get
        {
            if (IsDemo && PreviewHearing is { } preview) return preview.Room;
            return Snapshot.Room;
        }
    }

    public List<DroppedFragment> DroppedFragments
    {
        get
        {
            if (IsDemo && PreviewHearing is { } preview) return preview.Dropped;
            return Snapshot.DroppedFragments;
        }
    }
}
