import Foundation
import OpenGrindCore
import OpenGrindRunner

/// Which languages can run code on this Mac, for onboarding, the setup screen's language picker
/// and Settings. Detection is the runner's (`LocalCodeRunner.detection()`); this adds what to
/// show for a language that is missing, or that this Mac didn't answer about in time.
struct ToolchainReport: Equatable {
    struct Row: Equatable, Identifiable {
        var language: CodeLanguage
        /// Nil when missing or not checked.
        var toolchain: Toolchain?
        /// The look for it didn't answer in time (a busy Mac): not known to be missing, and looked for again.
        var unchecked = false
        var id: CodeLanguage { language }
        var isInstalled: Bool { toolchain != nil }
        var isMissing: Bool { toolchain == nil && !unchecked }
        /// "Python 3.14.7", "Couldn't check just now", or "Not found".
        var detail: String { toolchain?.version ?? (unchecked ? "Couldn't check just now" : "Not found") }
        /// A Terminal command that installs it; none for a language that may well be there.
        var installCommand: String? { isMissing ? ToolchainReport.installCommand(for: language) : nil }
    }

    var rows: [Row]

    init(toolchains: [Toolchain], unchecked: Set<CodeLanguage> = []) {
        rows = CodeLanguage.programming.map { language in
            let toolchain = toolchains.first { $0.language == language }
            return Row(language: language, toolchain: toolchain, unchecked: toolchain == nil && unchecked.contains(language))
        }
    }

    init(_ detection: ToolchainDetection) {
        self.init(toolchains: detection.toolchains, unchecked: detection.unchecked)
    }

    var installed: [CodeLanguage] { rows.filter(\.isInstalled).map(\.language) }
    var missing: [CodeLanguage] { rows.filter(\.isMissing).map(\.language) }
    /// Installed, or not known to be missing: what a picker offers and a run may try (the run looks again).
    var runnable: [CodeLanguage] { rows.filter { !$0.isMissing }.map(\.language) }
    var isComplete: Bool { !rows.contains(where: \.unchecked) }

    /// The same advice the runner gives in a failed run's message (`LocalCodeRunner`), as a
    /// command alone so it can be copied.
    static func installCommand(for language: CodeLanguage) -> String {
        switch language {
        case .python: "brew install python"
        case .cpp: "xcode-select --install"
        case .java: "brew install openjdk"
        case .javascript: "brew install node"
        case .sql: ""
        }
    }
}
