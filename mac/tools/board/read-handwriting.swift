// Prototype: reads handwriting from Excalidraw freedraw strokes on this Mac, with Vision.
// Nothing leaves the machine. Input: a JSON array of Excalidraw elements (only "freedraw" ones
// are used). Strokes that lie close together are one piece of writing; each is drawn black on
// white and read on its own.
//   swift read-handwriting.swift scene.json [out-dir-for-pngs]
import AppKit
import Foundation
import Vision

struct Stroke { var points: [CGPoint]; var bounds: CGRect }

let args = CommandLine.arguments
let data = try Data(contentsOf: URL(fileURLWithPath: args[1]))
let elements = try JSONSerialization.jsonObject(with: data) as! [[String: Any]]
let outDir = args.count > 2 ? URL(fileURLWithPath: args[2]) : nil

var strokes: [Stroke] = []
for e in elements where e["type"] as? String == "freedraw" && (e["isDeleted"] as? Bool) != true {
    let x = e["x"] as! Double, y = e["y"] as! Double
    let pts = (e["points"] as! [[Double]]).map { CGPoint(x: x + $0[0], y: y + $0[1]) }
    guard let first = pts.first else { continue }
    let b = pts.reduce(CGRect(origin: first, size: .zero)) { $0.union(CGRect(origin: $1, size: .zero)) }
    strokes.append(Stroke(points: pts, bounds: b))
}

// Letters of one word sit a few pixels apart; separate notes sit much further.
var groups: [[Stroke]] = []
for s in strokes {
    let near = groups.indices.filter { i in groups[i].contains { $0.bounds.insetBy(dx: -30, dy: -20).intersects(s.bounds) } }
    var merged = [s]
    for i in near.reversed() { merged += groups.remove(at: i) }
    groups.append(merged)
}

for (n, group) in groups.enumerated() {
    let bounds = group.dropFirst().reduce(group[0].bounds) { $0.union($1.bounds) }
    let scale = max(1, 120 / max(bounds.height, 1))  // Vision reads small writing badly
    let pad = 20.0
    let size = CGSize(width: bounds.width * scale + 2 * pad, height: bounds.height * scale + 2 * pad)
    let rep = NSBitmapImageRep(bitmapDataPlanes: nil, pixelsWide: Int(size.width), pixelsHigh: Int(size.height),
                               bitsPerSample: 8, samplesPerPixel: 4, hasAlpha: true, isPlanar: false,
                               colorSpaceName: .deviceRGB, bytesPerRow: 0, bitsPerPixel: 0)!
    NSGraphicsContext.saveGraphicsState()
    let ctx = NSGraphicsContext(bitmapImageRep: rep)!
    NSGraphicsContext.current = ctx
    let cg = ctx.cgContext
    cg.setFillColor(.white); cg.fill(CGRect(origin: .zero, size: size))
    cg.setStrokeColor(.black); cg.setLineWidth(max(3, scale * 2)); cg.setLineCap(.round); cg.setLineJoin(.round)
    for s in group {
        // Excalidraw's y grows downward; the bitmap's grows upward.
        let mapped = s.points.map { CGPoint(x: ($0.x - bounds.minX) * scale + pad, y: size.height - (($0.y - bounds.minY) * scale + pad)) }
        if mapped.count == 1 { cg.fillEllipse(in: CGRect(x: mapped[0].x - 2, y: mapped[0].y - 2, width: 4, height: 4)); continue }
        cg.addLines(between: mapped); cg.strokePath()
    }
    NSGraphicsContext.restoreGraphicsState()
    let image = rep.cgImage!
    if let outDir { try rep.representation(using: .png, properties: [:])!.write(to: outDir.appendingPathComponent("hw-\(n).png")) }

    let request = VNRecognizeTextRequest()
    request.recognitionLevel = .accurate
    request.usesLanguageCorrection = true
    request.recognitionLanguages = ["en-US"]
    try VNImageRequestHandler(cgImage: image).perform([request])
    let lines = (request.results ?? []).compactMap { $0.topCandidates(1).first }
    let text = lines.map(\.string).joined(separator: " / ")
    let confidence = lines.map(\.confidence).min() ?? 0
    print(String(format: "group %d at (%.0f, %.0f) %.0f×%.0f, %d strokes: %@ (confidence %.2f)",
                 n, bounds.minX, bounds.minY, bounds.width, bounds.height, group.count,
                 text.isEmpty ? "<nothing read>" : "\"\(text)\"", confidence))
}
