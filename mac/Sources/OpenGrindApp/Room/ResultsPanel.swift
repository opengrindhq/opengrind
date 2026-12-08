import SwiftUI

/// Under the code in every coding room: the cases and a run's results (and, in the interview room, the debug drawer) in one panel,
/// its header the tabs. A handle row on top drags its height, kept in the defaults and shared by every room
/// (`RoomDefaults.outputHeightKey`); a double-click on it puts the height back. The header's maximise button gives the panel all the
/// height the code can spare and back; the chevron folds the panel to its header and opens it again, as ⌘J does
/// (`outputCollapsedKey`). The code keeps its share whatever the height (`ResultsPanelLayout.clamp`).
struct ResultsPanel<Header: View, Details: View>: View {
    /// The height the code's area and this whole panel share (`ResultsPanelLayout.clamp`).
    let available: CGFloat
    /// What the area above keeps (`ResultsPanelLayout.kept`).
    var kept = ResultsPanelLayout.editorLeast
    /// Something under the header: without it the panel is its header alone and nothing folds.
    let hasDetails: Bool
    /// The details scroll in the panel; false for a view that scrolls itself (the debug drawer).
    var scrolls = true
    /// The Accepted moment: the header's soft green, and whether its one glow plays.
    var glow: (shown: Bool, animates: Bool) = (false, false)
    @ViewBuilder let header: () -> Header
    @ViewBuilder let details: () -> Details
    @AppStorage(RoomDefaults.outputHeightKey) private var storedHeight = ResultsPanelLayout.standard
    @AppStorage(RoomDefaults.outputCollapsedKey) private var collapsed = false
    @State private var dragFrom: Double?
    @State private var live: Double?
    /// The panel has all the height the code can spare, until the person drags it or presses the button again.
    @State private var maximised = false
    /// The handle and header, measured.
    @State private var chrome: Double = 45

    private func clamped(_ value: Double) -> Double {
        ResultsPanelLayout.clamp(value, available: Double(available), chrome: chrome, kept: kept)
    }
    private var height: CGFloat { CGFloat(clamped(live ?? (maximised ? .infinity : storedHeight))) }
    private var open: Bool { hasDetails && !collapsed }

    var body: some View {
        VStack(spacing: 0) {
            VStack(spacing: 0) {
                ResultsPanelHandle(enabled: hasDetails) { offset in
                    if dragFrom == nil {
                        dragFrom = collapsed ? ResultsPanelLayout.least : Double(height)
                        collapsed = false
                        maximised = false
                    }
                    live = clamped((dragFrom ?? 0) - offset)
                } ended: {
                    if let live { storedHeight = live }
                    live = nil
                    dragFrom = nil
                } reset: {
                    withAnimation(.spring(duration: 0.3, bounce: 0.05)) {
                        storedHeight = ResultsPanelLayout.standard
                        collapsed = false
                        maximised = false
                    }
                }
                HStack(spacing: 6) {
                    header()
                        .frame(maxWidth: .infinity, alignment: .leading)
                    if hasDetails {
                        Button {
                            withAnimation(.spring(duration: 0.3, bounce: 0.05)) {
                                maximised = collapsed || !maximised
                                collapsed = false
                            }
                        } label: {
                            Image(systemName: maximised && !collapsed ? "arrow.down.right.and.arrow.up.left" : "arrow.up.left.and.arrow.down.right")
                                .font(.ui(10.5, .semibold))
                                .foregroundStyle(Palette.label3)
                                .frame(width: 24, height: 24)
                                .contentShape(Rectangle())
                        }
                        .buttonStyle(.plain)
                        .help(maximised && !collapsed ? "Give the code its height back" : "Give the panel all the height the code can spare")
                        .accessibilityLabel(maximised && !collapsed ? "Restore the panel" : "Maximise the panel")
                        Button {
                            withAnimation(.spring(duration: 0.3, bounce: 0.05)) { collapsed.toggle() }
                        } label: {
                            Image(systemName: "chevron.down")
                                .font(.ui(11, .semibold))
                                .rotationEffect(.degrees(collapsed ? 180 : 0))
                                .foregroundStyle(Palette.label3)
                                .frame(width: 24, height: 24)
                                .contentShape(Rectangle())
                        }
                        .buttonStyle(.plain)
                        .help(collapsed ? "Show the panel (⌘J)" : "Fold the panel to its tabs (⌘J)")
                        .accessibilityLabel(collapsed ? "Show the results" : "Hide the results")
                    }
                }
                .padding(.leading, 16)
                .padding(.trailing, 8)
                .background { if glow.shown { SolveGlow(animates: glow.animates) } }
            }
            .onGeometryChange(for: Double.self) { Double($0.size.height) } action: { chrome = $0 }
            if open {
                Hairline()
                Group {
                    if scrolls {
                        ScrollView {
                            details()
                                .frame(maxWidth: .infinity, alignment: .leading)
                        }
                    } else {
                        details()
                    }
                }
                .frame(height: height)
                .transition(.opacity)
            }
        }
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(Palette.sunken)
    }
}

/// The row between the code and its results, as a handle: a hairline, a short grip that brightens under the pointer and while held,
/// the row-resize cursor, a double-click to reset. The twin of the room's `ColumnHandle`, turned on its side.
struct ResultsPanelHandle: View {
    var enabled = true
    let changed: (Double) -> Void
    let ended: () -> Void
    let reset: () -> Void
    @State private var hovering = false
    @State private var dragging = false

    var body: some View {
        Rectangle()
            .fill(Color.clear)
            .frame(height: 9)
            .frame(maxWidth: .infinity)
            .overlay(alignment: .top) { Hairline() }
            .overlay {
                if enabled {
                    Capsule()
                        .fill(dragging ? AnyShapeStyle(Palette.brandGradient) : AnyShapeStyle(hovering ? Palette.label3 : Palette.line2))
                        .frame(width: dragging ? 44 : 30, height: dragging || hovering ? 3 : 2)
                        .animation(.easeOut(duration: 0.15), value: hovering)
                        .animation(.easeOut(duration: 0.15), value: dragging)
                }
            }
            .contentShape(Rectangle())
            .pointerStyle(enabled ? PointerStyle.rowResize : nil)
            .onHover { hovering = enabled && $0 }
            .onTapGesture(count: 2) { if enabled { reset() } }
            .gesture(
                DragGesture(minimumDistance: 1, coordinateSpace: .global)
                    .onChanged { value in
                        guard enabled else { return }
                        dragging = true
                        var transaction = Transaction()
                        transaction.disablesAnimations = true
                        withTransaction(transaction) { changed(Double(value.translation.height)) }
                    }
                    .onEnded { _ in
                        guard enabled else { return }
                        dragging = false
                        ended()
                    }
            )
            .help(enabled ? "Drag to resize the results. Double-click to reset." : "")
            .accessibilityElement()
            .accessibilityLabel("Results divider")
            .accessibilityHint("Double-click to reset the height")
    }
}
