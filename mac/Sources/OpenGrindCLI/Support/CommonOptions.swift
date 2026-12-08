import ArgumentParser
import Foundation
import OpenGrindCore
import OpenGrindDossier
import OpenGrindLLM
import OpenGrindSession

/// Where OpenGrind's files are: `--data-dir`, else `~/Library/Application Support/OpenGrind`.
struct DataOptions: ParsableArguments {
    @Option(name: .customLong("data-dir"), help: ArgumentHelp(
        "OpenGrind's data directory (settings, problems, sessions, models).",
        discussion: "Defaults to ~/Library/Application Support/OpenGrind, the app's own.", valueName: "dir"))
    var dataDirectory: String?

    @Option(name: .customLong("catalog-dir"), help: ArgumentHelp(
        "A built catalog folder (what jobs/build/build.py writes) to read questions from, to try a change before it is published.",
        valueName: "dir"))
    var catalogDirectory: String?

    var paths: OpenGrindPaths {
        let catalog = catalogDirectory.map { URL(fileURLWithPath: ($0 as NSString).expandingTildeInPath, isDirectory: true) }
        guard let dataDirectory else {
            var standard = OpenGrindPaths.standard
            standard.localCatalog = catalog
            return standard
        }
        return OpenGrindPaths(root: URL(fileURLWithPath: (dataDirectory as NSString).expandingTildeInPath, isDirectory: true), localCatalog: catalog)
    }

    /// The saved settings, or the defaults. Unlike the app, a corrupt file is reported and left
    /// alone: a command-line tool shouldn't rename the user's files.
    func loadSettings() -> OpenGrindSettings {
        do {
            return try SettingsStore(paths: paths).load()
        } catch {
            Terminal.warn("\(describe(error)) Using the default settings.")
            return OpenGrindSettings()
        }
    }

    /// The catalog's questions from the built folder `--catalog-dir` names.
    func catalog() -> ProblemCatalog {
        ProblemCatalog(paths: paths)
    }

    /// The board's data for a session on question `id`, as the terminal interview and the simulator
    /// look it up: the `board` key of the question's page in the catalog this tool reads, or nil when the page has none.
    func boardData(id: String) -> BoardData? {
        paths.problemLibrary().boardData(id: id)
    }

    /// A question's dossier, from a built catalog folder (`--catalog-dir`). The app reads catalog.db; this
    /// tool reads the folder `jobs/build` makes, so what it is run on is what a change was built from.
    func dossier(id: String, in catalog: ProblemCatalog) async throws -> ProblemDossier {
        try catalog.dossier(id: id)
    }
}

extension ModelProvider: ExpressibleByArgument {
    public init?(argument: String) { self.init(name: argument) }

    public static var allValueStrings: [String] { allCases.map { $0 == .lmStudio ? "lmstudio" : $0.rawValue } }
}

/// Which provider and model answer each role, overriding the saved settings for one run. `--provider` sets every role; the per-role flags then override it.
struct ProviderOptions: ParsableArguments {
    @Option(help: ArgumentHelp(
        "Who answers every role: anthropic, gemini, openai, openrouter, groq, ollama, lmstudio or custom (local is custom). Default: the saved settings.",
        discussion: "A role moved to another provider takes the model it last used there, else the recommended one.",
        valueName: "provider"))
    var provider: ModelProvider?

    @Option(name: .customLong("talker-provider"), help: ArgumentHelp("The talker's provider.", valueName: "provider"))
    var talkerProvider: ModelProvider?
    @Option(name: .customLong("thinker-provider"), help: ArgumentHelp("The thinker's provider.", valueName: "provider"))
    var thinkerProvider: ModelProvider?
    @Option(name: .customLong("report-provider"), help: ArgumentHelp("The report writer's provider.", valueName: "provider"))
    var reportProvider: ModelProvider?
    @Option(name: .customLong("teacher-provider"), help: ArgumentHelp("Learn's teacher's provider (it talks in a --learn session).", valueName: "provider"))
    var teacherProvider: ModelProvider?

    @Option(name: .customLong("talker-model"), help: ArgumentHelp("The talker's model id.", valueName: "id"))
    var talkerModel: String?
    @Option(name: .customLong("thinker-model"), help: ArgumentHelp("The thinker's model id.", valueName: "id"))
    var thinkerModel: String?
    @Option(name: .customLong("report-model"), help: ArgumentHelp("The report writer's model id.", valueName: "id"))
    var reportModel: String?
    @Option(name: .customLong("teacher-model"), help: ArgumentHelp(
        "Learn's teacher's model id, e.g. claude-haiku-5-5 to compare it with the default Sonnet.", valueName: "id"))
    var teacherModel: String?

    @Option(name: .customLong("drawer-provider"), help: ArgumentHelp("The board drawer's provider. Default: the thinker's.", valueName: "provider"))
    var drawerProvider: ModelProvider?
    @Option(name: .customLong("drawer-model"), help: ArgumentHelp("The board drawer's model id. Default: the thinker's.", valueName: "id"))
    var drawerModel: String?

    @Option(name: .customLong("assistant-provider"), help: ArgumentHelp("The Codebase assistant's provider.", valueName: "provider"))
    var assistantProvider: ModelProvider?
    @Option(name: .customLong("assistant-model"), help: ArgumentHelp("The Codebase assistant's model id.", valueName: "id"))
    var assistantModel: String?

    @Option(name: .customLong("local-url"), help: ArgumentHelp(
        "The API root, including /v1, of the server you run (custom, ollama or lmstudio) for the roles on it.", valueName: "url"))
    var localURL: String?

    @Option(name: .customLong("local-model"), help: ArgumentHelp(
        "The model every role on a server you run asks for, e.g. mlx-community/Qwen3-4B-Instruct-2507-4bit.", valueName: "name"))
    var localModel: String?

    @Option(name: .customLong("local-roles"), parsing: .upToNextOption, help: ArgumentHelp(
        "Roles on the custom server (talker thinker report); with --provider local the rest use Claude. Default: all.",
        valueName: "role"))
    var localRoles: [String] = []

    @Flag(name: .customLong("server-json"), help: ArgumentHelp(
        "Trust a server you run with response_format instead of also putting the JSON schema in the prompt.",
        discussion: "mlx_lm.server ignores response_format, so by default the schema goes into the prompt too."))
    var trustServerJSON = false

    private func override(_ role: ModelRole) -> (ModelProvider?, String?) {
        switch role {
        case .talker: (talkerProvider, talkerModel)
        case .thinker: (thinkerProvider, thinkerModel)
        case .report: (reportProvider, reportModel)
        case .teacher: (teacherProvider, teacherModel)
        case .assistant: (assistantProvider, assistantModel)
        }
    }

    /// The settings with this run's provider choices laid over them.
    func apply(to settings: inout OpenGrindSettings) throws {
        if let provider {
            for role in ModelRole.allCases { settings.models.switchProvider(of: role, to: provider) }
        }
        if !localRoles.isEmpty {
            let roles = try localRoles.flatMap { $0.split(separator: ",") }.map { name in
                guard let role = ModelRole(rawValue: name.trimmingCharacters(in: .whitespaces).lowercased()) else {
                    throw ValidationError("Unknown role \"\(name)\". Roles: talker, thinker, report, teacher.")
                }
                return role
            }
            for role in ModelRole.allCases {
                if roles.contains(role) {
                    settings.models.switchProvider(of: role, to: .custom)
                } else if settings.models[role].provider == .custom {
                    settings.models.switchProvider(of: role, to: .anthropic)
                }
            }
        }
        for role in ModelRole.allCases {
            let (provider, model) = override(role)
            if let provider { settings.models.switchProvider(of: role, to: provider) }
            if let model {
                settings.models[role].model = model
            } else if let localModel, settings.models[role].provider.usesConfiguredServer {
                settings.models[role].model = localModel
            }
        }
        // The drawer has no role of its own: left alone it follows the thinker, whatever the flags above did to it.
        if let provider, settings.models.drawer != nil, drawerProvider == nil { settings.models.setDrawer(provider: provider) }
        settings.models.setDrawer(provider: drawerProvider, model: drawerModel)
        if let localURL {
            let used = Set(ModelRole.allCases.map { settings.models[$0].provider }.filter(\.usesConfiguredServer))
            for provider in used.isEmpty ? [.custom] : used { settings.provider.setBaseURLText(localURL, for: provider) }
        }
        // A server you run gets the schema in the prompt unless the settings say not to.
        if trustServerJSON { settings.provider.localSchemaInPrompt = false }
    }

    /// The models for every role, built the way an interview builds them (keys read once, a
    /// local server sampled and given the schema as the settings say), each wrapped so its
    /// calls are recorded.
    /// With `plan`, the roles the plan fills go through its server, as in the app.
    func makeModels(settings: OpenGrindSettings, keys: APIKeyStore, activity: ModelActivity, plan: PlanAccess? = nil) throws -> (ChatModels, raw: ChatModels) {
        let raw = try ChatModelFactory(settings: settings, keys: keys, plan: plan).makeModels()
        func wrap(_ model: any ChatModel, _ role: ModelRole) -> any ChatModel {
            InstrumentedChatModel(inner: model, activity: activity, modelName: settings.models[role].model)
        }
        // `mapped` keeps the unwrapped talker client for cache priming, which isn't a talker turn.
        var models = raw.mapped { role, model in wrap(model, role) }
        if let drawer = raw.drawer { models.drawer = InstrumentedChatModel(inner: drawer, activity: activity, modelName: settings.models.drawerChoice.model) }
        return (models, raw)
    }

    /// One more model for a role the factory doesn't know (the simulated candidate), configured
    /// as the factory configures a role on the same provider. Pass settings that `apply(to:)`
    /// has already updated.
    func makeExtraModel(_ choice: RoleModel, settings: OpenGrindSettings, keys: APIKeyStore, activity: ModelActivity) throws
        -> any ChatModel
    {
        do {
            let client = try ChatModelFactory(settings: settings, keys: keys).makeExtraModel(choice, name: "candidate")
            return InstrumentedChatModel(inner: client, activity: activity, modelName: choice.model)
        } catch let error as ChatModelFactoryError {
            throw ValidationError(error.localizedDescription)
        }
    }

    /// "gemini gemini-3.8-flash (medium)", for run headers.
    static func describe(_ choice: RoleModel) -> String {
        if let route = choice.plan { return "plan \(route.format.rawValue) \(choice.model) (\(choice.effort.rawValue))" }
        return "\(choice.provider.rawValue) \(choice.model) (\(choice.effort.rawValue))"
    }
}

/// The API keys a command uses: the environment first, as always. With `OPENGRIND_NO_KEYCHAIN=1` nothing else is read, so an
/// unattended run can never stop on a Keychain prompt.
enum CLIKeys {
    static func store(environment: [String: String] = ProcessInfo.processInfo.environment) -> APIKeyStore {
        APIKeyStore.forCommandLine(environment: environment)
    }
}

/// Finds a problem: a catalog id, a search, or a dossier file.
enum ProblemLocator {
    /// What a card or story page says about itself, beyond what the rooms decode.
    private struct TalkPage: Decodable {
        var domain: String?
        var topics: CatalogQuestion.Topics?
    }

    /// `talk`: a card or story question is wanted too (help only), read from its page as the app's rooms read it.
    static func dossier(problem: String?, dossierPath: String?, data: DataOptions, talk: Bool = false) async throws -> ProblemDossier {
        if let dossierPath {
            let url = URL(fileURLWithPath: (dossierPath as NSString).expandingTildeInPath)
            return try DossierJSON.decodeDossier(Data(contentsOf: url))
        }
        let catalog = data.catalog()
        guard let problem else {
            throw ValidationError("Choose a problem with --problem <id> or --dossier <file>.")
        }
        let wanted = problem.lowercased().trimmingCharacters(in: CharacterSet(charactersIn: "#"))
        // A system design or Build question isn't in the DSA listing.
        if let design = try? catalog.dossier(id: wanted), design.isDesign || design.isBuild { return design }
        // Cards and story questions aren't in the question listing; their pages are read as the rooms read them.
        if talk, let file = data.paths.problemLibrary().catalogFile(id: wanted),
           let page = try? JSONDecoder().decode(TalkPage.self, from: Data(contentsOf: file)) {
            let rooms = RoomsCatalog(library: data.paths.problemLibrary())
            let topics = page.topics?.all ?? []
            switch page.domain {
            case "fundamentals": return .card(try rooms.card(id: wanted), topics: topics)
            case "behavioural": return .story(try rooms.story(id: wanted), topics: topics)
            default: break
            }
        }
        let entry = catalog.entries.first { $0.id == wanted }
            ?? catalog.entries(matching: ProblemFilter(search: problem)).first
        guard let entry else {
            let known = catalog.entries.map(\.id).joined(separator: ", ")
            throw ValidationError("No problem \"\(problem)\" in the library\(known.isEmpty ? " (it is empty)" : ": \(known)").")
        }
        return try await data.dossier(id: entry.id, in: catalog)
    }
}

extension CodeLanguage: ExpressibleByArgument {}
extension Strictness: ExpressibleByArgument {}
extension CandidatePersona: ExpressibleByArgument {}
extension Difficulty: ExpressibleByArgument {}
