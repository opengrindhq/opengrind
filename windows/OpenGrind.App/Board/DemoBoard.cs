using System.Text.Json.Nodes;

namespace OpenGrind.App;

/// The demo's whiteboard: an array with its indices and a small tree, as a candidate might sketch them, so the snapshot tour has a drawing to
/// photograph. Hand-made elements; Excalidraw's `restore` fills in everything left out (seeds aside, which keep the strokes the same in every
/// picture). Never sent to a model: the demo's are scripted.
public static class DemoBoard
{
    public static readonly string Scene = Build();

    private static string Build()
    {
        var elements = new JsonArray();
        var seed = 1_000;
        JsonObject Base(string id, string type, double x, double y, double width, double height)
        {
            seed += 1;
            return new JsonObject
            {
                ["id"] = id, ["type"] = type, ["x"] = x, ["y"] = y, ["width"] = width, ["height"] = height, ["strokeColor"] = "#1e1e1e",
                ["backgroundColor"] = "transparent", ["strokeWidth"] = 2, ["roughness"] = 1, ["seed"] = seed, ["version"] = 1,
            };
        }
        void Text(string id, string text, double x, double y, double size)
        {
            var element = Base(id, "text", x, y, size * 0.6 * new System.Globalization.StringInfo(text).LengthInTextElements, size * 1.25);
            element["text"] = text;
            element["originalText"] = text;
            element["fontSize"] = size;
            element["fontFamily"] = 5;  // Excalifont, the hand-drawn one
            element["textAlign"] = "left";
            element["verticalAlign"] = "top";
            elements.Add((JsonNode)(element));
        }
        JsonArray Points(params double[][] points) => new([.. points.Select(p => (JsonNode)new JsonArray(p[0], p[1]))]);

        // nums = [7, 1, 5, 3, 6, 4], with its indices, and two pointers under it.
        int[] values = [7, 1, 5, 3, 6, 4];
        Text("label", "nums", 0, -44, 24);
        for (var index = 0; index < values.Length; index++)
        {
            double x = index * 60;
            elements.Add((JsonNode)(Base($"cell{index}", "rectangle", x, 0, 60, 60)));
            Text($"value{index}", $"{values[index]}", x + 23, 14, 28);
            Text($"index{index}", $"{index}", x + 26, 68, 16);
        }
        foreach (var (name, index) in new[] { ("i", 1), ("j", 4) })
        {
            double x = index * 60 + 30;
            var arrow = Base($"pointer-{name}", "arrow", x, 150, 0, 52);
            arrow["points"] = Points([0, 0], [0, -52]);
            arrow["endArrowhead"] = "arrow";
            elements.Add((JsonNode)(arrow));
            Text($"pointer-{name}-label", name, x - 5, 154, 24);
        }

        // A binary search tree: 5 → 3, 8; 3 → 1, 4.
        (string, int, double, double)[] nodes = [("root", 5, 520, 0), ("left", 3, 450, 100), ("right", 8, 590, 100), ("leftleft", 1, 400, 200), ("leftright", 4, 500, 200)];
        foreach (var (id, value, x, y) in nodes)
        {
            elements.Add((JsonNode)(Base($"node-{id}", "ellipse", x, y, 52, 52)));
            Text($"node-{id}-value", $"{value}", x + 19, y + 12, 24);
        }
        (string, double, double, double, double)[] edges =
            [("root-left", 532, 48, -40, 54), ("root-right", 560, 48, 40, 54), ("left-leftleft", 460, 148, -28, 54), ("left-leftright", 490, 148, 28, 54)];
        foreach (var (id, x, y, dx, dy) in edges)
        {
            var arrow = Base($"edge-{id}", "arrow", x, y, Math.Abs(dx), dy);
            arrow["points"] = Points([0, 0], [dx, dy]);
            arrow["endArrowhead"] = "arrow";
            elements.Add((JsonNode)(arrow));
        }

        var scene = new JsonObject
        {
            ["appState"] = new JsonObject(), ["elements"] = elements, ["files"] = new JsonObject(), ["source"] = "opengrind-demo", ["type"] = "excalidraw",
            ["version"] = 2,
        };
        return scene.ToJsonString();
    }
}
