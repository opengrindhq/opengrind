using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using OpenGrind.Core;

namespace OpenGrind.Session;

/// Every type OpenGrind.Session reads or writes as JSON, for source generation (Native AOT). The settings are those of Swift's
/// synthesized `Codable`, as in the Core's `CoreJson` (docs/two-apps.md).
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true,
    NumberHandling = JsonNumberHandling.Strict,
    AllowTrailingCommas = true)]
[JsonSerializable(typeof(OpenGrindSettings))]
[JsonSerializable(typeof(HomeFile))]
[JsonSerializable(typeof(PlanRoles))]
[JsonSerializable(typeof(Card))]
[JsonSerializable(typeof(StoryQuestion))]
// Plan
[JsonSerializable(typeof(PlanRoleModel))]
[JsonSerializable(typeof(PlanState))]
[JsonSerializable(typeof(PlanState.PackType))]
[JsonSerializable(typeof(PlanState.EstimatesType))]
// Community
[JsonSerializable(typeof(CommunityClient.Account))]
[JsonSerializable(typeof(CommunityClient.AccountState))]
[JsonSerializable(typeof(CommunityClient.SignInReply))]
[JsonSerializable(typeof(CommunityClient.DeviceCode))]
[JsonSerializable(typeof(CommunityClient.NewQuestionFlag))]
[JsonSerializable(typeof(List<CommunityClient.PostState>))]
[JsonSerializable(typeof(List<CommunityClient.FlagState>))]
[JsonSerializable(typeof(CommunityClient.MatchRequest))]
[JsonSerializable(typeof(CommunityClient.MatchResult))]
// Question flags
[JsonSerializable(typeof(LocalQuestionFlag))]
[JsonSerializable(typeof(List<LocalQuestionFlag>))]
[JsonSerializable(typeof(Dictionary<string, string>))]
// The session store
[JsonSerializable(typeof(SessionRecord))]
[JsonSerializable(typeof(SessionOutcome))]
[JsonSerializable(typeof(PracticeOutcome))]
[JsonSerializable(typeof(CostSummary))]
[JsonSerializable(typeof(LatencySummary))]
[JsonSerializable(typeof(List<TranscriptEntry>))]
[JsonSerializable(typeof(BuildDraftState))]
[JsonSerializable(typeof(CodebaseResume))]
// The developer call
[JsonSerializable(typeof(DevCall.Job))]
[JsonSerializable(typeof(DevCall.Entry), TypeInfoPropertyName = "DevCallEntry")]
[JsonSerializable(typeof(DevCall.Result), TypeInfoPropertyName = "DevCallResult")]
internal sealed partial class SessionJson : JsonSerializerContext;

/// JSON as Swift's `JSONEncoder` writes it with `[.prettyPrinted, .sortedKeys, .withoutEscapingSlashes]`: two-space indents,
/// `"key" : value`, keys in byte order, only quotes, backslashes and control characters escaped, so the settings file reads the same
/// from either app.
internal static class SwiftJSON
{
    /// `escapeSlashes`: as an encoder without `.withoutEscapingSlashes` writes, `/` as `\/`.
    public static byte[] PrettySorted(byte[] json, bool escapeSlashes = false)
    {
        var sb = new StringBuilder();
        Write(sb, JSONValue.Parse(json), 0, escapeSlashes);
        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    private static void Write(StringBuilder sb, JSONValue value, int depth, bool escapeSlashes = false)
    {
        switch (value)
        {
            case JSONValue.Null: sb.Append("null"); break;
            case JSONValue.Bool b: sb.Append(b.Value ? "true" : "false"); break;
            case JSONValue.Int i: sb.Append(i.Value.ToString(CultureInfo.InvariantCulture)); break;
            case JSONValue.Double d: sb.Append(Number(d.Value)); break;
            case JSONValue.String s: WriteString(sb, s.Value, escapeSlashes); break;
            case JSONValue.Array a:
                sb.Append("[\n");
                for (var k = 0; k < a.Value.Count; k++)
                {
                    if (k > 0) sb.Append(",\n");
                    Indent(sb, depth + 1);
                    Write(sb, a.Value[k], depth + 1, escapeSlashes);
                }
                sb.Append('\n');
                Indent(sb, depth);
                sb.Append(']');
                break;
            case JSONValue.Object o:
                sb.Append("{\n");
                var first = true;
                foreach (var key in o.Value.Keys.Order(StringComparer.Ordinal))
                {
                    if (!first) sb.Append(",\n");
                    first = false;
                    Indent(sb, depth + 1);
                    WriteString(sb, key, escapeSlashes);
                    sb.Append(" : ");
                    Write(sb, o.Value[key], depth + 1, escapeSlashes);
                }
                sb.Append('\n');
                Indent(sb, depth);
                sb.Append('}');
                break;
        }
    }

    private static void Indent(StringBuilder sb, int depth) => sb.Append(' ', 2 * depth);

    /// The shortest digits that read back, with Swift's lower-case exponent.
    private static string Number(double d) => d.ToString("R", CultureInfo.InvariantCulture).Replace("E", "e");

    private static void WriteString(StringBuilder sb, string text, bool escapeSlashes = false)
    {
        sb.Append('"');
        foreach (var c in text)
        {
            switch (c)
            {
                case '/' when escapeSlashes: sb.Append("\\/"); break;
                case '"': sb.Append("\\\""); break;
                case '\\': sb.Append("\\\\"); break;
                case '\n': sb.Append("\\n"); break;
                case '\r': sb.Append("\\r"); break;
                case '\t': sb.Append("\\t"); break;
                case '\b': sb.Append("\\b"); break;
                case '\f': sb.Append("\\f"); break;
                default:
                    if (c < 0x20) sb.Append("\\u00").Append(((int)c).ToString("x2", CultureInfo.InvariantCulture));
                    else sb.Append(c);
                    break;
            }
        }
        sb.Append('"');
    }
}

/// `Data.write(to:options: .atomic)`: written beside the file, then moved over it.
internal static class AtomicFile
{
    public static void Write(string path, byte[] bytes)
    {
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        File.WriteAllBytes(temporary, bytes);
        try { File.Move(temporary, path, overwrite: true); }
        catch
        {
            try { File.Delete(temporary); } catch { }
            throw;
        }
    }
}

/// `ModelFailure` as the Mac's synthesized `Codable` struct writes it: its five fields. On Windows it is an `Exception`, whose own
/// members must not reach a file.
internal sealed record ModelFailureFields(ChatRequest.PurposeType Purpose, ModelFailureKind Kind, string ProviderName, string Model, string Detail)
{
    public static ModelFailureFields? Of(ModelFailure? failure) =>
        failure is null ? null : new(failure.Purpose, failure.Kind, failure.ProviderName, failure.Model, failure.Detail);

    public ModelFailure ToFailure() => new(Purpose, Kind, ProviderName, Model, Detail);
}
