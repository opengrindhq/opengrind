import Foundation

/// The demo's whiteboard: an array with its indices and a small tree, as a candidate might sketch
/// them, so the snapshot tour has a drawing to photograph. Hand-made elements; Excalidraw's
/// `restore` fills in everything left out (seeds aside, which keep the strokes the same in every
/// picture). Never sent to a model: the demo's are scripted.
enum DemoBoard {
    static let scene: String = {
        var elements: [[String: Any]] = []
        var seed = 1_000
        func base(_ id: String, _ type: String, x: Double, y: Double, width: Double, height: Double) -> [String: Any] {
            seed += 1
            return ["id": id, "type": type, "x": x, "y": y, "width": width, "height": height, "strokeColor": "#1e1e1e",
                    "backgroundColor": "transparent", "strokeWidth": 2, "roughness": 1, "seed": seed, "version": 1]
        }
        func text(_ id: String, _ string: String, x: Double, y: Double, size: Double) {
            var element = base(id, "text", x: x, y: y, width: size * 0.6 * Double(string.count), height: size * 1.25)
            element["text"] = string
            element["originalText"] = string
            element["fontSize"] = size
            element["fontFamily"] = 5  // Excalifont, the hand-drawn one
            element["textAlign"] = "left"
            element["verticalAlign"] = "top"
            elements.append(element)
        }

        // nums = [7, 1, 5, 3, 6, 4], with its indices, and two pointers under it.
        let values = [7, 1, 5, 3, 6, 4]
        text("label", "nums", x: 0, y: -44, size: 24)
        for (index, value) in values.enumerated() {
            let x = Double(index) * 60
            elements.append(base("cell\(index)", "rectangle", x: x, y: 0, width: 60, height: 60))
            text("value\(index)", "\(value)", x: x + 23, y: 14, size: 28)
            text("index\(index)", "\(index)", x: x + 26, y: 68, size: 16)
        }
        for (name, index) in [("i", 1), ("j", 4)] {
            let x = Double(index) * 60 + 30
            var arrow = base("pointer-\(name)", "arrow", x: x, y: 150, width: 0, height: 52)
            arrow["points"] = [[0, 0], [0, -52]]
            arrow["endArrowhead"] = "arrow"
            elements.append(arrow)
            text("pointer-\(name)-label", name, x: x - 5, y: 154, size: 24)
        }

        // A binary search tree: 5 → 3, 8; 3 → 1, 4.
        let nodes: [(String, Int, Double, Double)] = [("root", 5, 520, 0), ("left", 3, 450, 100), ("right", 8, 590, 100),
                                                     ("leftleft", 1, 400, 200), ("leftright", 4, 500, 200)]
        for (id, value, x, y) in nodes {
            elements.append(base("node-\(id)", "ellipse", x: x, y: y, width: 52, height: 52))
            text("node-\(id)-value", "\(value)", x: x + 19, y: y + 12, size: 24)
        }
        let edges: [(String, Double, Double, Double, Double)] = [
            ("root-left", 532, 48, -40, 54), ("root-right", 560, 48, 40, 54),
            ("left-leftleft", 460, 148, -28, 54), ("left-leftright", 490, 148, 28, 54),
        ]
        for (id, x, y, dx, dy) in edges {
            var arrow = base("edge-\(id)", "arrow", x: x, y: y, width: abs(dx), height: dy)
            arrow["points"] = [[0, 0], [dx, dy]]
            arrow["endArrowhead"] = "arrow"
            elements.append(arrow)
        }

        let scene: [String: Any] = ["type": "excalidraw", "version": 2, "source": "opengrind-demo", "elements": elements, "appState": [:], "files": [:]]
        let data = (try? JSONSerialization.data(withJSONObject: scene, options: [.sortedKeys])) ?? Data()
        return String(decoding: data, as: UTF8.self)
    }()
}
