import Foundation
import OpenGrindCore

/// What the Django and Node runners write: the report's first three fields.
struct AppHarnessReport: Codable, Sendable {
    var compiled: Bool
    var compileErrors: [AppReport.CompileError]
    var tests: [AppReport.TestResult]
}
