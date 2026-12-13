using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using OpenGrind.Core;

namespace OpenGrind.Dossier;

/// Every type the Dossier reads as JSON, for source generation, with the settings `CoreJson` has (Swift's synthesized `Codable`).
/// The Core's types inside them are found here too; a Core converter that looks a type up (`BuildChapter.Coding`) finds it in
/// `CoreJson` through `Reading`.
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true,
    NumberHandling = JsonNumberHandling.Strict,
    // No serialize fast path: it writes a Core type with this context's own metadata and never asks the Core's.
    GenerationMode = JsonSourceGenerationMode.Metadata,
    AllowTrailingCommas = true,
    MaxDepth = 1024)]
[JsonSerializable(typeof(CatalogQuestion))]
[JsonSerializable(typeof(CatalogQuestion.Approach), TypeInfoPropertyName = "CatalogQuestionApproach")]
[JsonSerializable(typeof(List<CatalogQuestion.Approach>), TypeInfoPropertyName = "CatalogQuestionApproaches")]
[JsonSerializable(typeof(CatalogQuestion.BuildDossierProbe))]
[JsonSerializable(typeof(CatalogIndex))]
[JsonSerializable(typeof(CatalogTopics))]
[JsonSerializable(typeof(CatalogCompanies))]
[JsonSerializable(typeof(SystemDesignIndex))]
[JsonSerializable(typeof(SystemDesignQuestion))]
[JsonSerializable(typeof(SystemDesignStory))]
[JsonSerializable(typeof(SystemDesignStory.Section), TypeInfoPropertyName = "SystemDesignStorySection")]
[JsonSerializable(typeof(List<SystemDesignStory.Section>), TypeInfoPropertyName = "SystemDesignStorySections")]
[JsonSerializable(typeof(SystemDesignStory.Section.KindType), TypeInfoPropertyName = "SystemDesignStorySectionKind")]
[JsonSerializable(typeof(SystemDesignStory.Section.Figure), TypeInfoPropertyName = "SystemDesignStoryFigure")]
[JsonSerializable(typeof(List<SystemDesignStory.Section.Figure>), TypeInfoPropertyName = "SystemDesignStoryFigures")]
[JsonSerializable(typeof(SystemDesignStory.MapType), TypeInfoPropertyName = "SystemDesignStoryMap")]
[JsonSerializable(typeof(SystemDesignStory.LevelsType), TypeInfoPropertyName = "SystemDesignStoryLevels")]
[JsonSerializable(typeof(SystemDesignStory.Check), TypeInfoPropertyName = "SystemDesignStoryCheck")]
[JsonSerializable(typeof(List<SystemDesignStory.Check>), TypeInfoPropertyName = "SystemDesignStoryChecks")]
[JsonSerializable(typeof(FollowUp), TypeInfoPropertyName = "DossierFollowUp")]
[JsonSerializable(typeof(List<FollowUp>), TypeInfoPropertyName = "DossierFollowUps")]
[JsonSerializable(typeof(OpenGrind.Core.ValueType.KindType), TypeInfoPropertyName = "ValueTypeKind")]
[JsonSerializable(typeof(VerificationReport.TestOutcome.KindType), TypeInfoPropertyName = "VerificationReportTestOutcomeKind")]
[JsonSerializable(typeof(VerificationReport.WrongApproachOutcome.KindType), TypeInfoPropertyName = "VerificationReportWrongApproachOutcomeKind")]
[JsonSerializable(typeof(CodebasePage.Page), TypeInfoPropertyName = "CodebasePageBody")]
[JsonSerializable(typeof(CodebasePage.Page.BodyType), TypeInfoPropertyName = "CodebasePageBodyType")]
[JsonSerializable(typeof(CodebasePage.Page.StartType), TypeInfoPropertyName = "CodebasePageStartType")]
[JsonSerializable(typeof(CodebasePage.Page.TestsType), TypeInfoPropertyName = "CodebasePageTestsType")]
[JsonSerializable(typeof(CodebasePage.TestType), TypeInfoPropertyName = "CodebasePageTest")]
[JsonSerializable(typeof(List<CodebasePage.TestType>), TypeInfoPropertyName = "CodebasePageTests")]
[JsonSerializable(typeof(CodebasePage.File), TypeInfoPropertyName = "CodebasePageFile")]
[JsonSerializable(typeof(CodebasePage.AppPage), TypeInfoPropertyName = "CodebaseAppPageBody")]
[JsonSerializable(typeof(CodebasePage.AppPage.BodyType), TypeInfoPropertyName = "CodebaseAppPageBodyType")]
[JsonSerializable(typeof(CodebasePage.AppPage.StartType), TypeInfoPropertyName = "CodebaseAppPageStartType")]
[JsonSerializable(typeof(CodebasePage.AppPage.TestsType), TypeInfoPropertyName = "CodebaseAppPageTestsType")]
[JsonSerializable(typeof(CodebasePage.AppProbe), TypeInfoPropertyName = "CodebaseAppProbe")]
[JsonSerializable(typeof(CodebaseHiddenFiles))]
[JsonSerializable(typeof(CodebaseHiddenFiles.Test), TypeInfoPropertyName = "CodebaseHiddenFilesTest")]
[JsonSerializable(typeof(List<CodebaseHiddenFiles.Test>), TypeInfoPropertyName = "CodebaseHiddenFilesTests")]
[JsonSerializable(typeof(Dictionary<string, CodebasePage.AppPage.StartType>), TypeInfoPropertyName = "CodebaseAppPageStarts")]
[JsonSerializable(typeof(LibraryBoardPage))]
[JsonSerializable(typeof(DossierDraft))]
[JsonSerializable(typeof(LargeTestSpec))]
[JsonSerializable(typeof(WrongApproachCheck))]
[JsonSerializable(typeof(VerificationReport))]
[JsonSerializable(typeof(VerificationReport.Issue), TypeInfoPropertyName = "VerificationReportIssue")]
[JsonSerializable(typeof(VerificationReport.TestOutcome), TypeInfoPropertyName = "VerificationReportTestOutcome")]
[JsonSerializable(typeof(VerificationReport.ReferenceOutcome), TypeInfoPropertyName = "VerificationReportReferenceOutcome")]
[JsonSerializable(typeof(VerificationReport.WrongApproachOutcome), TypeInfoPropertyName = "VerificationReportWrongApproachOutcome")]
[JsonSerializable(typeof(SystemDesignDossier.Approach), TypeInfoPropertyName = "SystemDesignDossierApproach")]
[JsonSerializable(typeof(List<SystemDesignDossier.Approach>), TypeInfoPropertyName = "SystemDesignDossierApproaches")]
internal sealed partial class DossierJson : JsonSerializerContext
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

    /// Decodes `T` as Swift's `JSONDecoder` does; errors are `JsonException`s.
    internal static T Read<T>(byte[] data) => Core.JSONValue.Decode((JsonTypeInfo<T>)Reading.GetTypeInfo(typeof(T)), data);
}
