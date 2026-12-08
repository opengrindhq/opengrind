// Ported in part: everything but `TalkKey.keyCode` (the Mac's hardware key codes; the Windows app maps its own keys). The talk keys'
// names say Windows' keys.
using System.Text.Json;
using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Session;

/// Settings → Voice → Hearing you: how hard the ears listen, and push-to-talk.
///
/// Lenient like `TurnRecognizer`: a value a later build added must not fail the file (`Coding`).
[JsonConverter(typeof(Coding))]
public sealed record HearingSettings
{
    /// How much it takes for a sound to count as you speaking.
    public RoomSensitivity Room { get; set; } = RoomSensitivity.Normal;
    /// The microphone counts speech only while the talk key (or the room's hold button) is held.
    /// Voice mode only.
    public bool HoldToTalk { get; set; } = false;
    public TalkKey TalkKey { get; set; } = TalkKey.RightOption;

    public HearingSettings() { }

    /// Each field that doesn't read takes its default alone.
    public sealed class Coding : JsonConverter<HearingSettings>
    {
        public override HearingSettings Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.StartObject) throw new JsonException("HearingSettings: expected an object");
            var settings = new HearingSettings();
            while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
            {
                var key = reader.GetString();
                reader.Read();
                switch (key)
                {
                    case "room" when reader.TokenType == JsonTokenType.String:
                        settings.Room = RawEnum.Parse<RoomSensitivity>(reader.GetString()) ?? RoomSensitivity.Normal;
                        break;
                    case "holdToTalk" when reader.TokenType is JsonTokenType.True or JsonTokenType.False:
                        settings.HoldToTalk = reader.GetBoolean();
                        break;
                    case "talkKey" when reader.TokenType == JsonTokenType.String:
                        settings.TalkKey = RawEnum.Parse<TalkKey>(reader.GetString()) ?? TalkKey.RightOption;
                        break;
                    default:
                        reader.Skip();
                        break;
                }
            }
            return settings;
        }

        public override void Write(Utf8JsonWriter writer, HearingSettings value, JsonSerializerOptions options)
        {
            writer.WriteStartObject();
            writer.WriteString("room", RawEnum.Of(value.Room));
            writer.WriteBoolean("holdToTalk", value.HoldToTalk);
            writer.WriteString("talkKey", RawEnum.Of(value.TalkKey));
            writer.WriteEndObject();
        }
    }
}

/// Quiet room · Normal · Noisy room. The table and the reasons for each number are in
/// docs/mac/modules/audio.md § Room sensitivity; the room measured at the start of each interview
/// moves the energy gate further (`RoomMeasurementConfiguration`).
[JsonConverter(typeof(RawEnum<RoomSensitivity>))]
public enum RoomSensitivity { Quiet, Normal, Noisy }

public static class RoomSensitivityExtensions
{
    extension(RoomSensitivity room)
    {
        public string Id => RawEnum.Of(room);

        public string DisplayName => room switch
        {
            RoomSensitivity.Quiet => "Quiet room",
            RoomSensitivity.Normal => "Normal",
            RoomSensitivity.Noisy => "Noisy room",
            _ => throw new ArgumentOutOfRangeException(nameof(room)),
        };

        /// The one line Settings shows under the choice.
        public string Explanation => room switch
        {
            RoomSensitivity.Quiet => "Hears a soft voice and the shortest answers. For a quiet room and a close microphone.",
            RoomSensitivity.Normal => "Ignores typing, a chair or a breath, and still hears a plain “yes”.",
            RoomSensitivity.Noisy => "For a fan, a café or other voices nearby: speak up, and a stray word or two won't count.",
            _ => throw new ArgumentOutOfRangeException(nameof(room)),
        };

        /// The ears' thresholds for this room.
        public SpeechInputConfiguration InputConfiguration
        {
            get
            {
                var c = new SpeechInputConfiguration();
                switch (room)
                {
                    case RoomSensitivity.Quiet:
                        c.VoiceActivity.MarginDB = 8;
                        c.VoiceActivity.VadOnlyThreshold = 0.8f;
                        break;
                    case RoomSensitivity.Normal:
                        break;
                    case RoomSensitivity.Noisy:
                        c.VoiceActivity.MarginDB = 14;
                        c.VoiceActivity.SpeechThreshold = 0.6f;
                        c.VoiceActivity.VadOnlyThreshold = 0.92f;
                        c.VoiceActivity.OnsetFrames = 4;
                        c.VoiceActivity.EvidenceFrames = 4;
                        break;
                }
                return c;
            }
        }

        /// The engine's noise filter for this room (a new one, as Swift's `inout` value).
        public void Apply(ref NoiseFilter filter)
        {
            filter = new NoiseFilter();
            switch (room)
            {
                case RoomSensitivity.Quiet:
                    filter.MinVoicedSeconds = 0.2;
                    break;
                case RoomSensitivity.Normal:
                    break;
                case RoomSensitivity.Noisy:
                    // Steady noise drags Silero's mean down for real words too (a plain "Right." under
                    // a fan averaged 0.53), so the voice counts for less here; the gate does the work.
                    filter.StrongVoice = 0.7f;
                    break;
            }
        }
    }
}

/// The key held to talk. All are modifier keys: held alone they type nothing into the editor
/// or the reply field (docs/mac/modules/app.md § Push-to-talk). The raw values are the Mac's names, shared by the settings file.
[JsonConverter(typeof(RawEnum<TalkKey>))]
public enum TalkKey { RightOption, RightCommand, Function }

public static class TalkKeyExtensions
{
    extension(TalkKey key)
    {
        public string Id => RawEnum.Of(key);

        public string DisplayName => key switch
        {
            TalkKey.RightOption => "Right Alt",
            TalkKey.RightCommand => "Right Ctrl",
            TalkKey.Function => "fn / 🌐",
            _ => throw new ArgumentOutOfRangeException(nameof(key)),
        };

        /// What the room's hint shows.
        public string Symbol => key switch
        {
            TalkKey.RightOption => "right Alt",
            TalkKey.RightCommand => "right Ctrl",
            TalkKey.Function => "fn",
            _ => throw new ArgumentOutOfRangeException(nameof(key)),
        };
    }
}
