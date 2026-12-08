import Foundation
import OpenGrindCore

/// Where the tests a person added to a coding question are kept between visits (`custom_test` in user.db), a question to a list.
public protocol CustomTestStoring: Sendable {
    func customTests(question: String) throws -> [CustomTest]
    /// Keeps `tests` as the question's; an empty list forgets them.
    func saveCustomTests(_ tests: [CustomTest], question: String, at: Date) throws
}
