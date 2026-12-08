import AppKit
import OpenGrindSession
import SwiftUI

/// "Get the OpenGrind plan": the two offers with their prices, then "Finish paying in your browser" while the payment company's page
/// is open, then "You're on the monthly plan" once the purchase is seen. Paying happens in the browser; the sheet looks again when the
/// app comes back to the front, and on Check now. It opens over whatever was open and returns to it.
struct PlanBuySheet: View {
    @Bindable var app: AppModel
    let request: PlanBuyRequest
    @State private var stage: Stage = .choose
    /// The plan as it was when paying began, to tell the purchase from what was there.
    @State private var before: PlanState?

    enum Stage: Equatable { case choose, paying(PlanCheckoutKind), done(PlanCheckoutKind) }

    var body: some View {
        VStack(alignment: .leading, spacing: 0) {
            switch stage {
            case .choose: choose
            case .paying(let kind): paying(kind)
            case .done(let kind): done(kind)
            }
        }
        .padding(22)
        .frame(width: stage == .choose ? 560 : 500, alignment: .leading)
        .fixedSize(horizontal: false, vertical: true)
        .background(Palette.panel)
        .onAppear {
            // A tour's sample opens on the stage it pictures, and pays for nothing.
            switch SampleAccount.takeStage(app) {
            case "paying":
                before = app.plan
                stage = .paying(.monthly)
                return
            case "done":
                stage = .done(.monthly)
                return
            default: break
            }
            if let kind = request.kind { pay(kind) }
        }
        .onReceive(NotificationCenter.default.publisher(for: NSApplication.didBecomeActiveNotification)) { _ in
            Task { await check() }
        }
    }

    // MARK: - Stages

    private var choose: some View {
        VStack(alignment: .leading, spacing: 0) {
            HStack(spacing: 12) {
                BrandGlyph()
                Text("Get the OpenGrind plan")
                    .display(18, .bold)
                    .foregroundStyle(Palette.label)
            }
            PlanChoiceTiles(buttons: .buy) { pay($0) }
                .fixedSize(horizontal: false, vertical: true)
                .padding(.top, 16)
            Text(PlanOffer.includedLine)
                .font(.ui(11.5))
                .foregroundStyle(Palette.label3)
                .fixedSize(horizontal: false, vertical: true)
                .padding(.top, 12)
            HStack {
                Spacer()
                Button("Cancel") { app.planBuy = nil }
                    .buttonStyle(.opengrind(.secondary, .medium))
                    .keyboardShortcut(.cancelAction)
            }
            .padding(.top, 16)
        }
    }

    private func paying(_ kind: PlanCheckoutKind) -> some View {
        VStack(alignment: .leading, spacing: 0) {
            HStack(alignment: .top, spacing: 12) {
                Image(systemName: "creditcard")
                    .font(.ui(16))
                    .foregroundStyle(Palette.accentText)
                    .frame(width: 40, height: 40)
                    .background(Palette.accentTint, in: RoundedRectangle(cornerRadius: 11, style: .continuous))
                VStack(alignment: .leading, spacing: 4) {
                    Text("Finish paying in your browser")
                        .display(17, .bold)
                        .foregroundStyle(Palette.label)
                    HStack(spacing: 6) {
                        ProgressView().controlSize(.mini)
                        Text("We'll pick it up here as soon as it's done.")
                            .font(.ui(12))
                            .foregroundStyle(Palette.label2)
                    }
                }
            }
            if let problem = app.planProblem {
                Text(problem)
                    .font(.ui(12))
                    .foregroundStyle(Palette.warning)
                    .fixedSize(horizontal: false, vertical: true)
                    .padding(.top, 10)
                    .padding(.leading, 52)
            }
            HStack(spacing: 8) {
                Button("Cancel") { app.planBuy = nil }
                    .buttonStyle(.opengrind(.ghost, .medium))
                    .keyboardShortcut(.cancelAction)
                    .fixedSize()
                Spacer(minLength: 12)
                PlanPageButton(app: app, title: "Open the payment page again", kind: .secondary, size: .medium,
                               page: kind == .monthly ? .getMonthly : .buyPack, external: true) {
                    Task { await app.openCheckout(kind) }
                }
                Button("Check now") { Task { await check() } }
                    .buttonStyle(.opengrind(.primary, .medium))
                    .keyboardShortcut(.defaultAction)
                    .disabled(app.isPlanBusy)
                    .fixedSize()
            }
            .padding(.top, 20)
        }
    }

    private func done(_ kind: PlanCheckoutKind) -> some View {
        let words = PlanWords.boughtWords(kind, plan: app.plan)
        return VStack(alignment: .leading, spacing: 0) {
            HStack(spacing: 12) {
                Image(systemName: "checkmark")
                    .font(.ui(16, .bold))
                    .foregroundStyle(Palette.positive)
                    .frame(width: 40, height: 40)
                    .background(Palette.positiveFill, in: RoundedRectangle(cornerRadius: 11, style: .continuous))
                Text(words.title)
                    .display(17, .bold)
                    .foregroundStyle(Palette.label)
            }
            VStack(alignment: .leading, spacing: 6) {
                PlanBar(fraction: words.fraction)
                Text(words.bar)
                    .font(.ui(11.5))
                    .foregroundStyle(Palette.label3)
            }
            .padding(.top, 16)
            .padding(.leading, 52)
            HStack(spacing: 8) {
                Spacer()
                Button("Done") { app.planBuy = nil }
                    .buttonStyle(.opengrind(.secondary, .medium))
                    .keyboardShortcut(.cancelAction)
                Button("Start learning") { startLearning() }
                    .buttonStyle(.opengrind(.primary, .medium))
                    .keyboardShortcut(.defaultAction)
            }
            .padding(.top, 20)
        }
    }

    // MARK: - Doing

    /// Opens the payment page for `kind` and waits for it here.
    private func pay(_ kind: PlanCheckoutKind) {
        before = app.plan
        stage = .paying(kind)
        Task { await app.openCheckout(kind) }
    }

    /// Asks for the plan again; once it shows what was bought, says so.
    private func check() async {
        guard case .paying(let kind) = stage else { return }
        await app.refreshPlan()
        if PlanWords.showsPurchase(kind, before: before, now: app.plan) {
            app.settleChoice(onPlan: true)
            stage = .done(kind)
        }
    }

    /// Back to where the sheet was opened: over a start sheet that is still there, else to the questions to pick one.
    private func startLearning() {
        app.planBuy = nil
        if app.setup == nil, app.canStartSomethingNew { app.go(.explore) }
    }
}
