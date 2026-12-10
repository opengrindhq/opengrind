using Avalonia.Controls;
using OpenGrind.Session;

namespace OpenGrind.App;

/// Settings -> Voice -> Hearing you: room sensitivity and push-to-talk.
public static class HearingSection
{
    public static SettingsSection Make(AppModel app, Action rebuild)
    {
        var hearing = app.Settings.Hearing;
        var interviewer = app.Settings.Interview.InterviewerName;
        var explanation = SettingsRows.Label("Room", hearing.Room.Explanation);
        var words = (TextBlock)explanation.Children[1];
        var room = ChoiceTrack.Make(Enum.GetValues<RoomSensitivity>(), hearing.Room, value =>
        {
            app.UpdateSettings(p => p.Hearing.Room = value);
            words.Text = value.Explanation;
        }, r => r.DisplayName);
        var rows = new List<Control>
        {
            SettingsRows.Labeled(explanation, room),
            SettingsRows.Toggle("Hold to talk",
                $"{interviewer} hears you only while you hold a key or the button in the room's dock; letting go hands over the turn. Voice interviews only.",
                hearing.HoldToTalk, on => { app.UpdateSettings(p => p.Hearing.HoldToTalk = on); rebuild(); }),
        };
        if (hearing.HoldToTalk)
        {
            TalkKey[] keys = hearing.TalkKey == TalkKey.Function ? [TalkKey.RightOption, TalkKey.RightCommand, TalkKey.Function] : [TalkKey.RightOption, TalkKey.RightCommand];
            rows.Add(SettingsRows.Labeled(SettingsRows.Label("Key", KeyNote(hearing.TalkKey)),
                MenuPicker.Make("Key", hearing.TalkKey, keys, k => k.DisplayName, key => { app.UpdateSettings(p => p.Hearing.TalkKey = key); rebuild(); })));
        }
        return new SettingsSection("Hearing you", rows,
            SettingsSection.FooterText($"Each voice interview also listens to the room for a moment before {interviewer} speaks and sets its threshold from it."));
    }

    private static string KeyNote(TalkKey key) => key switch
    {
        TalkKey.Function => "A Linux keyboard has no fn key to report, so this one does nothing here. Choose Right Alt or Right Ctrl.",
        _ => "Held on its own it types nothing in the editor. Ctrl+M still mutes.",
    };
}
