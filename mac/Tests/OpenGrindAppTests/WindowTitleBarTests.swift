import AppKit
import SwiftUI
import Testing
@testable import OpenGrindApp

struct WindowTitleBarTests {
    @Test(arguments: [
        ("Maximize", false, TitleBarAction.zoom),
        ("Fill", false, .zoom),
        ("Minimize", false, .minimize),
        ("None", false, .nothing),
        // The older setting counts only when the current one was never set.
        ("Maximize", true, .zoom),
    ] as [(String, Bool, TitleBarAction)])
    func theSystemSettingDecides(action: String, legacy: Bool, expected: TitleBarAction) {
        #expect(TitleBarAction.chosen(action: action, legacyMinimize: legacy) == expected)
    }

    @Test func nobodyChoseMeansZoomUnlessTheOldSettingSaidMinimize() {
        #expect(TitleBarAction.chosen(action: nil, legacyMinimize: false) == .zoom)
        #expect(TitleBarAction.chosen(action: nil, legacyMinimize: true) == .minimize)
    }

    @Test func fullScreenDoesNothing() {
        #expect(TitleBarAction.zoom.applies(to: [.titled, .fullScreen]) == .nothing)
        #expect(TitleBarAction.minimize.applies(to: [.titled, .fullScreen]) == .nothing)
        #expect(TitleBarAction.zoom.applies(to: [.titled]) == .zoom)
    }

    /// Every top row is drawn with `titleBarRow`, which puts the title bar's space behind it. A row given the toolbar's height
    /// some other way would have no title bar, as every page's row had until 18 Nov.
    @Test func everyTopRowIsATitleBar() throws {
        let sources = URL(fileURLWithPath: #filePath).deletingLastPathComponent().appending(path: "../../Sources/OpenGrindApp").standardized
        let files = FileManager.default.enumerator(at: sources, includingPropertiesForKeys: nil)?.compactMap { $0 as? URL }.filter { $0.pathExtension == "swift" } ?? []
        #expect(files.count > 100)
        // The toolbar's height anywhere in a one-line `.frame(` call, one level of brackets inside it allowed.
        let rowHeight = #"\.frame\(([^()\n]|\([^()\n]*\))*Metrics\.toolbarHeight"#
        #expect(".frame(width: max(a, b), height: Metrics.toolbarHeight)".range(of: rowHeight, options: .regularExpression) != nil)
        #expect(".frame(height: 30).padding(.top, Metrics.toolbarHeight)".range(of: rowHeight, options: .regularExpression) == nil)
        for file in files where file.lastPathComponent != "WindowTitleBar.swift" {
            let text = try String(contentsOf: file, encoding: .utf8)
            #expect(text.range(of: rowHeight, options: .regularExpression) == nil,
                    "\(file.lastPathComponent) sets a top row's height without titleBarRow")
        }
    }

    /// The state is set by posting what AppKit posts: a test never puts a window in real full screen.
    @MainActor @Test func aRoomsTopRowSlidesIntoFullScreenAndNotOut() {
        final class Seen: @unchecked Sendable { var animated: [Bool] = [] }
        struct Probe: View {
            let seen: Seen
            @Environment(\.windowIsFullScreen) private var isFullScreen
            var body: some View {
                Color.clear.frame(width: isFullScreen ? 10 : 20, height: 10)
                    .transaction { seen.animated.append($0.animation != nil) }
            }
        }
        let seen = Seen()
        let hosted = Hosted(Probe(seen: seen).modifier(WindowTopRow()), width: 200, height: 60)
        seen.animated = []
        NotificationCenter.default.post(name: NSWindow.didEnterFullScreenNotification, object: hosted.view.window)
        hosted.settle()
        #expect(seen.animated.contains(true), "going in")
        seen.animated = []
        NotificationCenter.default.post(name: NSWindow.willExitFullScreenNotification, object: hosted.view.window)
        hosted.settle()
        // Coming out it moves without a slide: animating it mid-transition grew the window and crashed the app.
        #expect(!seen.animated.contains(true), "coming out")
    }

    /// Where a room's top row starts (its Back): past the traffic lights in a window, and with no room kept for them in full screen.
    @MainActor @Test func aRoomsTopRowKeepsNoRoomForLightsThatAreGone() throws {
        func titleStart(fullScreen: Bool) throws -> CGFloat {
            let hosted = Hosted(
                RoomTopRow {
                    BackLink(title: "Two Sum", shortcut: "⌘[", compresses: true) {}
                } centre: {
                    EmptyView()
                } trailing: {
                    EmptyView()
                }
                    .environment(\.windowIsFullScreen, fullScreen),
                width: 1100, height: 52)
            let rep = try #require(hosted.view.bitmapImageRepForCachingDisplay(in: hosted.view.bounds))
            hosted.view.cacheDisplay(in: hosted.view.bounds, to: rep)
            let scale = CGFloat(rep.pixelsWide) / hosted.view.bounds.width
            let inked = (0..<rep.pixelsWide).first { x in
                (0..<rep.pixelsHigh).contains { y in (rep.colorAt(x: x, y: y)?.alphaComponent ?? 0) > 0.2 }
            }
            return CGFloat(try #require(inked)) / scale
        }
        let windowed = try titleStart(fullScreen: false)
        let fullScreen = try titleStart(fullScreen: true)
        #expect(abs(windowed - fullScreen - (Metrics.topRowLeading(fullScreen: false) - Metrics.topRowLeading(fullScreen: true))) < 1)
        #expect(windowed >= Metrics.topRowLeading(fullScreen: false))
    }

    /// The problem's toggle sits before Back, and Back keeps a gap from it so the two read as two controls.
    @MainActor @Test func backStartsPastTheProblemToggle() throws {
        func backStart(fullScreen: Bool) throws -> CGFloat {
            let hosted = Hosted(
                RoomTopRow(leadingToggle: true) {
                    BackLink(title: "Two Sum", shortcut: "⌘[", compresses: true) {}
                } centre: {
                    EmptyView()
                } trailing: {
                    EmptyView()
                }
                    .environment(\.windowIsFullScreen, fullScreen),
                width: 1100, height: 52)
            let rep = try #require(hosted.view.bitmapImageRepForCachingDisplay(in: hosted.view.bounds))
            hosted.view.cacheDisplay(in: hosted.view.bounds, to: rep)
            let scale = CGFloat(rep.pixelsWide) / hosted.view.bounds.width
            let inked = (0..<rep.pixelsWide).first { x in
                (0..<rep.pixelsHigh).contains { y in (rep.colorAt(x: x, y: y)?.alphaComponent ?? 0) > 0.2 }
            }
            return CGFloat(try #require(inked)) / scale
        }
        #expect(try backStart(fullScreen: true) >= Metrics.fullScreenRowInset + 28 + 12)
        #expect(try backStart(fullScreen: false) >= Metrics.topRowLeading(fullScreen: false) + 12)
    }

    @Test func theTrailingReserveCountsTheTogglesThere() {
        #expect(Metrics.roomTrailingReserve(toggles: 0) == 12)
        #expect(Metrics.roomTrailingReserve(toggles: 1) == 56)
        #expect(Metrics.roomTrailingReserve(toggles: 2) == 88)
    }

    /// Back stands alone at a room's top left, as a page's does: no room name after it to read as a breadcrumb.
    @MainActor @Test func aRoomsBackHasNothingBesideIt() throws {
        let hosted = Hosted(
            RoomTopRow {
                BackLink(title: "Two Sum", shortcut: "⌘[", compresses: true) {}
            } centre: {
                EmptyView()
            } trailing: {
                EmptyView()
            },
            width: 1100, height: 52)
        let rep = try #require(hosted.view.bitmapImageRepForCachingDisplay(in: hosted.view.bounds))
        hosted.view.cacheDisplay(in: hosted.view.bounds, to: rep)
        let scale = CGFloat(rep.pixelsWide) / hosted.view.bounds.width
        let lastInked = (0..<rep.pixelsWide).last { x in
            (0..<rep.pixelsHigh).contains { y in (rep.colorAt(x: x, y: y)?.alphaComponent ?? 0) > 0.2 }
        }
        let end = CGFloat(try #require(lastInked)) / scale
        #expect(end < Metrics.topRowLeading(fullScreen: false) + 100, "ink ends at \(end): only \"‹ Two Sum\" is drawn")
    }
}
