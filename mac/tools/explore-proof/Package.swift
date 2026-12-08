// swift-tools-version: 6.0
import PackageDescription

// A throwaway proof, not part of the app's package.
let package = Package(
    name: "explore-proof",
    platforms: [.macOS("26.0")],
    targets: [
        .executableTarget(name: "explore-proof", path: "Sources/explore-proof",
                          swiftSettings: [.swiftLanguageMode(.v5)])
    ]
)
