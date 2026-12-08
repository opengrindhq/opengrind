import FluidAudio
import Foundation
import Testing
@testable import OpenGrindAudio

/// `isDownloaded` must be false for a model whose download was cut short.
@Suite struct ModelFilesTests {
    /// Empty folders standing in for FluidAudio's two cache roots.
    struct Layout {
        let root = FileManager.default.temporaryDirectory.appendingPathComponent("opengrind-modelfiles-\(UUID().uuidString)")
        var support: URL { root.appendingPathComponent("support") }
        var ttsCache: URL { root.appendingPathComponent("tts") }

        func requirements(_ model: ModelManager.Model) -> [ModelFiles.Requirement] {
            ModelFiles.requirements(for: model, streamingChunk: .ms160, support: support, ttsCache: ttsCache)
        }

        func isDownloaded(_ model: ModelManager.Model) -> Bool { ModelFiles.isComplete(requirements(model)) }

        /// Writes every file `model` needs, as a finished download would.
        func install(_ model: ModelManager.Model) throws {
            for requirement in requirements(model) {
                for name in requirement.names where !requirement.names.contains(where: { $0.hasPrefix(name + "/") }) {
                    let url = requirement.directory.appendingPathComponent(name)
                    if name.hasSuffix(".mlmodelc") {
                        for file in ["coremldata.bin", "model.mil", "weights/weight.bin"] {
                            try touch(url.appendingPathComponent(file))
                        }
                    } else {
                        try touch(url)
                    }
                }
            }
        }

        func touch(_ url: URL) throws {
            try FileManager.default.createDirectory(at: url.deletingLastPathComponent(), withIntermediateDirectories: true)
            try Data([1]).write(to: url)
        }

        func remove() { try? FileManager.default.removeItem(at: root) }
    }

    @Test func nothingOnDiskIsNotDownloaded() {
        let layout = Layout()
        defer { layout.remove() }
        for model in ModelManager.Model.allCases { #expect(!layout.isDownloaded(model), "\(model)") }
    }

    @Test func everyModelIsDownloadedOnceItsFilesAreThere() throws {
        let layout = Layout()
        defer { layout.remove() }
        for model in ModelManager.Model.allCases {
            try layout.install(model)
            #expect(layout.isDownloaded(model), "\(model)")
        }
    }

    @Test func aMissingFileMeansNotDownloaded() throws {
        for model in ModelManager.Model.allCases {
            let layout = Layout()
            defer { layout.remove() }
            try layout.install(model)
            for requirement in layout.requirements(model) {
                for name in requirement.names {
                    let url = requirement.directory.appendingPathComponent(name)
                    let hidden = url.appendingPathExtension("hidden")
                    try FileManager.default.moveItem(at: url, to: hidden)
                    #expect(!layout.isDownloaded(model), "\(model) without \(name)")
                    try FileManager.default.moveItem(at: hidden, to: url)
                }
            }
            #expect(layout.isDownloaded(model), "\(model) restored")
        }
    }

    @Test func aBundleCutShortIsNotDownloaded() throws {
        let layout = Layout()
        defer { layout.remove() }
        try layout.install(.vad)
        let bundle = layout.requirements(.vad)[0].directory.appendingPathComponent(ModelNames.VAD.sileroVadFile)
        let weights = bundle.appendingPathComponent("weights/weight.bin")
        // Mid-weights: the staging file is there, the finished one isn't.
        try FileManager.default.moveItem(at: weights, to: weights.appendingPathExtension("partial"))
        #expect(!layout.isDownloaded(.vad))
        // A stray staging file in an otherwise whole bundle also fails it.
        try FileManager.default.moveItem(at: weights.appendingPathExtension("partial"), to: weights)
        #expect(layout.isDownloaded(.vad))
        try layout.touch(bundle.appendingPathComponent("analytics/coremldata.bin.partial"))
        #expect(!layout.isDownloaded(.vad))
    }

    @Test func aBundleFolderAloneIsNotEnough() throws {
        let layout = Layout()
        defer { layout.remove() }
        let bundle = layout.requirements(.vad)[0].directory.appendingPathComponent(ModelNames.VAD.sileroVadFile)
        try FileManager.default.createDirectory(at: bundle, withIntermediateDirectories: true)
        #expect(!layout.isDownloaded(.vad))
    }
}
