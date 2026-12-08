import SwiftUI

/// The timings every loading state shares.
enum LoadingTiming {
    /// How long a load runs before its placeholder shows: a fast Mac never sees one flash.
    static let appearsAfter: Double = 0.3
    /// One pass of the skeleton's sweep.
    static let sweep: Double = 1.4
    /// One breath of the loading orb.
    static let breath: Double = 2.2

    /// The sweep's place across the skeleton at `time`, -1 (out to the left) to 1 (out to the right), eased in and out.
    static func sweepPhase(at time: Double) -> Double {
        let t = time.truncatingRemainder(dividingBy: sweep) / sweep
        let eased = t < 0.5 ? 2 * t * t : 1 - pow(-2 * t + 2, 2) / 2
        return eased * 2 - 1
    }

    /// How far into a breath the orb is at `time`: 0 (breathed out) to 1 (breathed in) and back, eased.
    static func breathLevel(at time: Double) -> Double {
        let t = time.truncatingRemainder(dividingBy: breath) / breath
        return 0.5 - 0.5 * cos(2 * .pi * t)
    }
}

/// What a page or panel shows while what fills it is still being read: grey bars shaped like what is coming, with a soft sweep of
/// the colour theme's accent across them. It shows only after `LoadingTiming.appearsAfter`, and lays out where the content will,
/// so the content takes its place without a jump. Reduce Motion keeps the tint and stops the sweep.
struct LoadingSkeleton: View {
    enum Shape: Equatable {
        /// A page's title, its tags, then paragraphs: a question, a story, a post.
        case page
        /// Paragraphs alone, in a panel under a header that is already there: a statement, a solution, a brief.
        case text
        /// A page's title, then rows: a list, Companies, the feed, History.
        case rows
        /// A page's title, then a row of cards and a line of chips: Home, Lists.
        case cards
        /// A page's title, tabs, then a table's rows: Explore.
        case table
    }

    let shape: Shape
    /// Page margins round the bars, for a skeleton that stands in for a whole page.
    var inset = true
    var delay = LoadingTiming.appearsAfter

    @State private var shown = false
    @Environment(\.accessibilityReduceMotion) private var reduceMotion
    @Environment(\.colorScheme) private var colorScheme

    var body: some View {
        bars
            .foregroundStyle(Palette.fillStrong)
            .overlay { sweep.mask { bars } }
            .padding(.horizontal, inset ? Metrics.pageMargin : 0)
            .padding(.top, inset ? Metrics.pageTop : 0)
            .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
            .clipped()
            .opacity(shown ? 1 : 0)
            .task {
                if delay > 0 { try? await Task.sleep(for: .seconds(delay)) }
                guard !Task.isCancelled else { return }
                withAnimation(.easeOut(duration: 0.25)) { shown = true }
            }
            .allowsHitTesting(false)
            .accessibilityElement()
            .accessibilityLabel("Loading")
    }

    /// The accent's light passing over the bars, or with Reduce Motion a still tint.
    @ViewBuilder private var sweep: some View {
        let light = Palette.accent.opacity(colorScheme == .dark ? 0.24 : 0.16)
        if reduceMotion {
            Rectangle().fill(Palette.accentTint)
        } else {
            TimelineView(.animation(minimumInterval: 1.0 / 30)) { context in
                let phase = LoadingTiming.sweepPhase(at: context.date.timeIntervalSinceReferenceDate)
                GeometryReader { geometry in
                    let band = max(geometry.size.width * 0.45, 160)
                    LinearGradient(colors: [light.opacity(0), light, light.opacity(0)], startPoint: .leading, endPoint: .trailing)
                        .frame(width: band)
                        .offset(x: (geometry.size.width + band) * (phase + 1) / 2 - band)
                }
            }
        }
    }

    @ViewBuilder private var bars: some View {
        switch shape {
        case .page:
            VStack(alignment: .leading, spacing: 0) {
                titleBar(width: 0.46)
                pills.padding(.top, 14)
                paragraphs.padding(.top, 30)
            }
        case .text:
            paragraphs
        case .rows:
            VStack(alignment: .leading, spacing: 0) {
                Bar(height: 26).frame(width: 150)
                VStack(spacing: 0) { ForEach(0..<9, id: \.self) { row($0) } }.padding(.top, 26)
            }
        case .cards:
            // Home's shape: a large tile beside two rows of three, the chips under them, a band and a line.
            VStack(alignment: .leading, spacing: 0) {
                Bar(height: 26).frame(width: 110)
                Bar(height: 14).frame(width: 340).padding(.top, 26)
                GeometryReader { geometry in
                    HStack(spacing: 14) {
                        Tile().frame(width: (geometry.size.width - 14) * 0.34)
                        VStack(spacing: 14) {
                            ForEach(0..<2, id: \.self) { _ in HStack(spacing: 14) { ForEach(0..<3, id: \.self) { _ in Tile() } } }
                        }
                    }
                }
                .frame(minHeight: 240, maxHeight: .infinity)
                .padding(.top, 14)
                HStack(spacing: 8) { ForEach([56.0, 44, 50, 62, 70, 58], id: \.self) { Capsule().frame(width: $0, height: 26) } }.padding(.top, 16)
                RoundedRectangle(cornerRadius: 12, style: .continuous).frame(height: 78).padding(.top, 22)
                Bar(height: 12).frame(width: 420).padding(.top, 24)
            }
            .padding(.bottom, Metrics.pageMargin)
        case .table:
            VStack(alignment: .leading, spacing: 0) {
                Bar(height: 26).frame(width: 130)
                HStack(spacing: 18) { ForEach([64.0, 88, 72, 110, 80], id: \.self) { Bar(height: 12).frame(width: $0) } }.padding(.top, 20)
                VStack(spacing: 0) { ForEach(0..<12, id: \.self) { tableRow($0) } }.padding(.top, 26)
            }
        }
    }

    private func titleBar(width: CGFloat) -> some View {
        GeometryReader { geometry in Bar(height: 24).frame(width: min(geometry.size.width * width, 420)) }.frame(height: 24)
    }

    private var pills: some View {
        HStack(spacing: 8) { ForEach([64.0, 88, 76], id: \.self) { Capsule().frame(width: $0, height: 20) } }
    }

    /// Lines of text in paragraphs, the last line of each shorter.
    private var paragraphs: some View {
        VStack(alignment: .leading, spacing: 22) {
            ForEach([[1.0, 0.96, 0.92, 0.58], [1.0, 0.9, 0.72], [0.98, 0.94, 0.97, 0.4]], id: \.self) { lines in
                VStack(alignment: .leading, spacing: 10) {
                    ForEach(Array(lines.enumerated()), id: \.offset) { _, fraction in
                        GeometryReader { geometry in Bar(height: 11).frame(width: min(geometry.size.width, Metrics.readingWidth) * fraction) }
                            .frame(height: 11)
                    }
                }
            }
        }
    }

    /// A list's row: a mark, a title and a line under it, and a short value at the end.
    private func row(_ index: Int) -> some View {
        HStack(spacing: 12) {
            RoundedRectangle(cornerRadius: 7, style: .continuous).frame(width: 28, height: 28)
            VStack(alignment: .leading, spacing: 7) {
                Bar(height: 11).frame(width: [220.0, 180, 250, 200][index % 4])
                Bar(height: 9).frame(width: [120.0, 150, 100, 136][index % 4])
            }
            Spacer(minLength: 12)
            Bar(height: 10).frame(width: 52)
        }
        .frame(height: 56)
    }

    /// A table's row: a number, a title, a difficulty and a short value.
    private func tableRow(_ index: Int) -> some View {
        HStack(spacing: 16) {
            Bar(height: 10).frame(width: 30)
            Bar(height: 11).frame(width: [260.0, 200, 300, 230, 180][index % 5])
            Spacer(minLength: 12)
            Capsule().frame(width: 54, height: 18)
            Bar(height: 10).frame(width: 64)
        }
        .frame(height: 38)
    }
}

/// A card's place.
private struct Tile: View {
    var body: some View { RoundedRectangle(cornerRadius: 12, style: .continuous) }
}

/// One placeholder bar: rounded to half its height, so a line of text reads as one.
private struct Bar: View {
    let height: CGFloat
    var body: some View { RoundedRectangle(cornerRadius: height / 2, style: .continuous).frame(height: height) }
}
