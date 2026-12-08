// Ported in part: `HearingSettings` sets what the Mac sets and takes the picture, but doesn't scroll Settings down to Hearing you or open the Key
// list: Windows' autoplay has no scrolling or dropdown helpers yet (`scrollFront`, `openList`).
using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

/// The tour's push-to-talk and hearing pictures. The demo interview is typed and has no ears, so the room is drawn as a voice interview would
/// show them (`PreviewTalk`, `PreviewHearing`); nothing opens the microphone.
public static partial class DemoAutoplay
{
    /// The dock with Hold to talk, idle and held, and the debug drawer's Hearing tab. Call with the room previewing voice mode.
    public static async Task HearingRoom(InterviewModel room)
    {
        room.PreviewTalk = (TalkKey.RightOption, false);
        Step("dock: hold to talk on, key up");
        await Snap("room-voice-hold-to-talk");
        room.PreviewTalk = (TalkKey.RightOption, true);
        Step("dock: hold to talk, key held");
        await Snap("room-voice-talking");
        room.PreviewTalk = null;

        room.PreviewHearing = (SampleRoom, SampleDropped);
        room.ShowDebugDrawer = true;
        Step("debug drawer on Hearing");
        await Pause(1);
        await Snap("room-debug-hearing");
        room.ShowDebugDrawer = false;
        room.PreviewHearing = null;
        await Pause(0.5);
    }

    /// Settings → Voice with Hold to talk on so the key choice shows.
    public static async Task HearingSettings(AppModel app)
    {
        var saved = app.Settings.Hearing with { };
        app.UpdateSettings(p =>
        {
            p.Hearing.HoldToTalk = true;
            p.Hearing.Room = RoomSensitivity.Noisy;
        });
        Step("Settings → Voice: hold to talk on, noisy room");
        await Pause(1);
        await Snap("settings-voice-hearing");
        app.UpdateSettings(p => p.Hearing = saved);
        await Pause(0.5);
    }

    /// What a quiet room measured like on the noise bench (room at −62 dBFS).
    public static readonly RoomMeasurement SampleRoom = new(
        RoomMeasurement.OutcomeType.Measured, seconds: 2.0, floorDB: -64.7f, noiseDB: -58.8f, peakVoice: 0.41f, marginDB: 10, thresholdDB: -54.7f);

    /// Two fragments the bench's noises became, as the filter logged them.
    public static readonly List<DroppedFragment> SampleDropped =
    [
        new(at: 312, text: "Mm.", reason: "1 word, 0.14 s voiced, voice 0.28",
            evidence: new SpeechEvidence(speechSeconds: 0.26, voicedSeconds: 0.14, peakVoice: 0.56f, meanVoice: 0.28f, peakAboveFloorDB: 19,
                                         recognizerConfidence: 0.66f, streamingHeard: false)),
        new(at: 405, text: "Okay.", reason: "1 word, 0.08 s voiced, voice 0.74, recogniser 0.54",
            evidence: new SpeechEvidence(speechSeconds: 0.18, voicedSeconds: 0.08, peakVoice: 0.85f, meanVoice: 0.74f, peakAboveFloorDB: 31,
                                         recognizerConfidence: 0.54f, streamingHeard: false)),
    ];
}
