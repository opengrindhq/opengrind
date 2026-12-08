import SwiftUI

/// What a design's section shows: your board, the question's reference figure, or both behind a "Yours | Reference" toggle.
enum DesignBoardSides: Equatable {
    case yours, reference, both

    /// nil when there is neither: the top is then laid out as a coding report's.
    static func of(board: Bool, reference: Bool) -> DesignBoardSides? {
        switch (board, reference) {
        case (true, true): .both
        case (true, false): .yours
        case (false, true): .reference
        case (false, false): nil
        }
    }

    /// The block's name: "Your design" (or "Your classes" for Build) for your board, "Reference" for the reference alone.
    static func title(_ shown: DesignBoardPair.Side, build: Bool) -> String {
        shown == .reference ? "Reference" : build ? "Your classes" : "Your design"
    }
}

/// A Design or Build interview's board across its report, under the verdict, the radar and where to focus: your final board, and
/// when the question's chapter has the reference figure (`ReferenceFigure`), a "Yours | Reference" toggle beside the name to see it
/// instead. With no board of yours the reference stands alone, labelled Reference. Each picture's frame is as tall as the picture at
/// the page's width, never more than `maxHeight`. A click on the reference opens it larger (`expand`).
///
///     DesignBoardPair(board: document.boardImage, reference: svg, build: document.format == .build) { expanded = $0 }
struct DesignBoardPair: View {
    let board: Data?
    let reference: String?
    var build = false
    var expand: (ExpandedFigure) -> Void = { _ in }
    @State private var shown = Side.yours
    @State private var width: CGFloat = 0
    @Environment(\.colorScheme) private var colorScheme

    enum Side: String, CaseIterable, Identifiable {
        case yours = "Yours", reference = "Reference"
        var id: String { rawValue }
    }

    /// The tallest a picture's frame is, its margin included: a wide page doesn't blow a board up into a screenful.
    static let maxHeight: CGFloat = 360

    /// A figure's height over its width, from its SVG's `viewBox`; nil when it has none.
    static func aspect(svg: String) -> CGFloat? {
        guard let range = svg.range(of: #"viewBox\s*=\s*["']([^"']+)["']"#, options: .regularExpression) else { return nil }
        let inside = svg[range].split(whereSeparator: { $0 == "\"" || $0 == "'" }).dropFirst().first ?? ""
        let numbers = inside.split(whereSeparator: { $0 == " " || $0 == "," }).compactMap { Double($0) }
        guard numbers.count == 4, numbers[2] > 0, numbers[3] > 0 else { return nil }
        return CGFloat(numbers[3] / numbers[2])
    }

    /// The reference's frame at this width: the figure's own shape, its margin added, never more than `maxHeight`.
    static func referenceHeight(width: CGFloat, aspect: CGFloat?) -> CGFloat {
        guard let aspect, width > 0 else { return maxHeight }
        return min(maxHeight, (width - 24) * aspect + 24)
    }

    var body: some View {
        if let sides = DesignBoardSides.of(board: board != nil, reference: reference != nil) {
            let side: Side = sides == .reference ? .reference : sides == .yours ? .yours : shown
            VStack(alignment: .leading, spacing: 10) {
                HStack(spacing: 14) {
                    SectionLabel(DesignBoardSides.title(side, build: build))
                    if sides == .both {
                        ChoiceTrack(options: Side.allCases, selection: $shown, title: \.rawValue, compact: true)
                            .help("Your board at the end, or the reference design from the question's solution")
                    }
                }
                Group {
                    if side == .yours, let board {
                        BoardPicture(png: board, label: build ? "Your classes at the end" : "Your design at the end", maxHeight: Self.maxHeight,
                                     fills: true)
                    } else if let reference {
                        referenceView(reference)
                    }
                }
                .frame(maxWidth: .infinity, alignment: .leading)
            }
            .onGeometryChange(for: CGFloat.self) { $0.size.width } action: { width = $0 }
        }
    }

    private func referenceView(_ svg: String) -> some View {
        let shape = RoundedRectangle(cornerRadius: 10, style: .continuous)
        return SystemDesignPageView(html: SystemDesignChapter.figurePage(svg), dark: colorScheme == .dark)
            // The page is a picture here: the report's scroll and a click to open it larger go past it.
            .allowsHitTesting(false)
            .frame(maxWidth: .infinity)
            .frame(height: Self.referenceHeight(width: width, aspect: Self.aspect(svg: svg)))
            .background(Palette.raised, in: shape)
            .overlay(shape.strokeBorder(Palette.line2, lineWidth: 1))
            .contentShape(shape)
            .onTapGesture { expand(ExpandedFigure(svg: svg, caption: "Reference design")) }
            .help("Open the reference larger")
            .accessibilityElement()
            .accessibilityLabel("The reference design")
            .accessibilityAddTraits(.isButton)
            .accessibilityAction { expand(ExpandedFigure(svg: svg, caption: "Reference design")) }
    }
}
