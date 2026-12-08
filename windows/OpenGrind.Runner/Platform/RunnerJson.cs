using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using OpenGrind.Core;

namespace OpenGrind.Runner;

/// Every type the Runner reads or writes as JSON, for source generation, with the settings `CoreJson` has (Swift's synthesized
/// `Codable`). The Core's types inside them are found in `CoreJson` through `Reading`.
[JsonSourceGenerationOptions(
    GenerationMode = JsonSourceGenerationMode.Metadata,
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true,
    NumberHandling = JsonNumberHandling.Strict,
    AllowTrailingCommas = true,
    MaxDepth = 1024)]
[JsonSerializable(typeof(HarnessSpec))]
[JsonSerializable(typeof(HarnessRecord))]
[JsonSerializable(typeof(ResultsLog.Header), TypeInfoPropertyName = "ResultsLogHeader")]
[JsonSerializable(typeof(List<CustomChecker.Case>), TypeInfoPropertyName = "CustomCheckerCases")]
[JsonSerializable(typeof(List<CustomChecker.RawVerdict>), TypeInfoPropertyName = "CustomCheckerVerdicts")]
[JsonSerializable(typeof(List<TraceRecorder.Spec>), TypeInfoPropertyName = "TraceRecorderSpecs")]
[JsonSerializable(typeof(TraceRecorder.Spec), TypeInfoPropertyName = "TraceRecorderSpec")]
[JsonSerializable(typeof(List<TraceRecorder.Answer>), TypeInfoPropertyName = "TraceRecorderAnswers")]
[JsonSerializable(typeof(TraceRecorder.Answer), TypeInfoPropertyName = "TraceRecorderAnswer")]
[JsonSerializable(typeof(TraceRecorder.CppSpec), TypeInfoPropertyName = "TraceRecorderCppSpec")]
[JsonSerializable(typeof(JavaRecordSpec))]
[JsonSerializable(typeof(JavaRecorderCache.RecorderSpec), TypeInfoPropertyName = "JavaRecorderSpec")]
[JsonSerializable(typeof(Toolchain))]
[JsonSerializable(typeof(List<Toolchain>))]
[JsonSerializable(typeof(Stacks.Manifest), TypeInfoPropertyName = "StacksManifest")]
[JsonSerializable(typeof(Stack.LimitsType), TypeInfoPropertyName = "StackLimits")]
[JsonSerializable(typeof(Stack.Package), TypeInfoPropertyName = "StackPackage")]
[JsonSerializable(typeof(AppReport.OutcomeType), TypeInfoPropertyName = "AppReportOutcome")]
[JsonSerializable(typeof(AppHarnessReport))]
[JsonSerializable(typeof(AppReport))]
internal sealed partial class RunnerJson : JsonSerializerContext
{
    /// This context first, then the Core's.
    internal static JsonSerializerOptions Reading => reading.Value;
    private static readonly Lazy<JsonSerializerOptions> reading = new(MakeOptions);

    private static JsonSerializerOptions MakeOptions()
    {
        var options = new JsonSerializerOptions(Default.Options) { TypeInfoResolver = JsonTypeInfoResolver.Combine(Default, CoreJson.Default) };
        options.MakeReadOnly();
        return options;
    }

    /// `JSONEncoder().encode(value)` as text.
    internal static string Encode<T>(T value) =>
        System.Text.Encoding.UTF8.GetString(JsonSerializer.SerializeToUtf8Bytes(value, Reading.GetTypeInfo<T>()));
}

internal static class RunnerJsonExtensions
{
    extension(JsonSerializerOptions options)
    {
        public JsonTypeInfo<T> GetTypeInfo<T>() => (JsonTypeInfo<T>)options.GetTypeInfo(typeof(T));
    }
}
