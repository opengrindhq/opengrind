import OpenGrindDossier
import SwiftUI

/// One step of a solution read a step at a time: a system design chapter's phase, or a part of a Build chapter.
struct ChapterStep: Identifiable, Equatable {
    var number: Int
    var title: String
    /// What the number says under the pointer.
    var help: String
    /// What the full window's list says under the title: "3 hints", "O(n) time · best", "0–5 min".
    var detail: String?
    /// What its badge says where that isn't its number: a story's step number, or "" for a section that isn't a step (a dot).
    var badge: String?
    /// Over it in the list, where a part of the solution starts ("Go deeper").
    var heading: String?
    var id: Int { number }

    /// Its badge: "Q" for the question, its number, or what `badge` says.
    var mark: String { badge ?? (number == 0 ? "Q" : "\(number)") }
}

extension SystemDesignChapterHTML {
    /// The five phases, as the step bar names them.
    var readerSteps: [ChapterStep] {
        steps.map { ChapterStep(number: $0.step, title: $0.title, help: "\($0.title) · \($0.minutes)", detail: $0.minutes) }
    }
}

/// The foot of the question: "Draw it first, then compare." with Show solution, and Ask Sam where the question
/// has a teacher to call in. Either may be left out; with neither there is no foot.
struct ChapterShowSolutionFooter: View {
    let line: String
    var disabled = false
    var help: (() -> Void)?
    var show: (() -> Void)?

    var body: some View {
        VStack(spacing: 0) {
            Hairline()
            HStack(spacing: 12) {
                Text(line).font(.ui(12.5)).foregroundStyle(Palette.label2)
                Spacer()
                if let help {
                    AskTeacherButton(action: help)
                }
                if let show {
                    Button("Show solution", action: show)
                        .buttonStyle(.opengrind(.secondary, .medium))
                        .disabled(disabled)
                }
            }
            .padding(.horizontal, 20)
            .frame(height: 54)
        }
    }
}
