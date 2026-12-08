using System.Text;
using System.Text.Json.Serialization.Metadata;
using OpenGrind.Core;

namespace OpenGrind.Dossier;

/// Reading and writing dossier files.
///
/// Files are meant to be read and edited by people and agents, and diffed in git, so the
/// output is deterministic and laid out for reading: keys in the order the model declares
/// them (`id`, `title`, … rather than alphabetical), objects indented, and arrays that hold
/// no objects kept on one line, so a test reads `"args": [[2, 7, 11, 15], 9]`.
/// `JSONEncoder` alone can't do this: without `.sortedKeys` its key order changes from run
/// to run, and with `.prettyPrinted` every number of a large test gets its own line.
public static class DossierJSON
{
    public static byte[] Encode(ProblemDossier dossier) => Encoding.UTF8.GetBytes(Format(dossier));

    public static byte[] Encode(DossierDraft draft) => Encoding.UTF8.GetBytes(Format(draft));

    /// Decodes a dossier file. `JSONValue.Decode` reads the tests' arguments and answers
    /// from one pass (docs/mac/modules/dossier.md § Loading speed).
    public static ProblemDossier DecodeDossier(byte[] data) => DossierJson.Read<ProblemDossier>(data);

    /// Decodes a draft file, the same way as a dossier.
    public static DossierDraft DecodeDraft(byte[] data) => DossierJson.Read<DossierDraft>(data);

    /// Compact, key-sorted JSON on one line, for prompts.
    internal static string Compact<T>(T value) => JSONValue.SortedCompactText(value, (JsonTypeInfo<T>)DossierJson.Reading.GetTypeInfo(typeof(T)));

    internal static string Format<T>(T value)
    {
        var parser = new Parser(Encoding.UTF8.GetBytes(Compact(value)));
        var node = parser.ParseValue();
        var output = new StringBuilder();
        Write(node, "", output);
        return output.Append('\n').ToString();
    }

    /// Declaration order of every key in the dossier model, flattened. A key shared by two
    /// types sits where it reads well in both: `followUps` (the dossier and the time plan),
    /// and `title` (the dossier and its `source`), which is why `source`'s `site`, `number`
    /// and `slug` are listed before `title`; the dossier has no keys of those names, so its
    /// own order is unaffected. A key missing from the list sorts after every listed one,
    /// alphabetically, which is how `source` once came out as title, number, site, slug.
    internal static readonly Dictionary<string, int> KeyOrder = MakeKeyOrder();

    private static Dictionary<string, int> MakeKeyOrder()
    {
        string[] keys =
        [
            "id", "schemaVersion", "site", "number", "slug", "title", "url",
            "difficulty", "topics", "statement", "examples", "constraints", "figures",
            "signature", "compare", "clarifications", "solutionLadder", "wrongApproaches", "hints", "tests",
            "intro", "clarify", "approach", "coding", "testing", "followUps", "wrapUp", "timePlan",
            "rubric", "neverReveal", "vocabulary", "interviewerNotes", "provenance", "source", "companies", "editorial",
            "company", "recency", "frequency",
            "input", "output", "explanation", "svg", "caption", "alt",
            "kind", "function", "design", "className", "constructor", "methods", "name", "params", "type", "returns",
            "inPlaceArgument", "mode", "tolerance", "pythonChecker",
            "question", "answer", "volunteer", "goodAnswer",
            "idea", "timeComplexity", "spaceComplexity", "optimal", "keyInsight", "referencePython", "commonBugs", "referenceCode",
            "whyWrong", "counterexample", "probe", "level", "text", "when",
            "args", "expected", "category", "visible", "note", "dimension", "strong", "weak",
            "dossier", "largeTests", "wrongApproachChecks", "generatorPython",
            "wrongApproachId", "counterexampleTestId", "naivePython",
        ];
        var order = new Dictionary<string, int>();
        for (var i = 0; i < keys.Length; i++) order.TryAdd(keys[i], i);
        return order;
    }

    // MARK: - Layout

    /// A parsed JSON value that keeps scalars and keys as their original text, so the
    /// formatter never re-encodes a string or a number.
    private abstract record Node
    {
        public sealed record Scalar(string Text) : Node;
        public sealed record Array(List<Node> Items) : Node;
        public sealed record Object(List<(string Key, Node Value)> Fields) : Node;

        public bool ContainsObject => this switch
        {
            Scalar => false,
            Object => true,
            Array a => a.Items.Any(i => i.ContainsObject),
            _ => false,
        };
    }

    private static void Write(Node node, string indent, StringBuilder output)
    {
        switch (node)
        {
            case Node.Scalar s:
                output.Append(s.Text);
                break;
            case Node.Array { Items.Count: 0 }:
                output.Append("[]");
                break;
            case Node.Array a when !node.ContainsObject:
                output.Append('[');
                for (var index = 0; index < a.Items.Count; index++)
                {
                    if (index > 0) output.Append(", ");
                    Write(a.Items[index], indent, output);
                }
                output.Append(']');
                break;
            case Node.Array a:
                output.Append("[\n");
                for (var index = 0; index < a.Items.Count; index++)
                {
                    output.Append(indent).Append("  ");
                    Write(a.Items[index], indent + "  ", output);
                    output.Append(index < a.Items.Count - 1 ? ",\n" : "\n");
                }
                output.Append(indent).Append(']');
                break;
            case Node.Object { Fields.Count: 0 }:
                output.Append("{}");
                break;
            case Node.Object o:
                var ordered = o.Fields.Select((field, offset) => (field, offset))
                    .OrderBy(x => KeyOrder.GetValueOrDefault(Unquoted(x.field.Key), int.MaxValue)).ThenBy(x => x.offset)
                    .Select(x => x.field).ToList();
                output.Append("{\n");
                for (var index = 0; index < ordered.Count; index++)
                {
                    output.Append(indent).Append("  ").Append(ordered[index].Key).Append(": ");
                    Write(ordered[index].Value, indent + "  ", output);
                    output.Append(index < ordered.Count - 1 ? ",\n" : "\n");
                }
                output.Append(indent).Append('}');
                break;
        }
    }

    private static string Unquoted(string key) => key.Length >= 2 ? key[1..^1] : "";

    // MARK: - Parsing

    public sealed class FormatError(int offset) : Exception($"Malformed JSON at byte {offset}")
    {
        public int Offset { get; } = offset;
    }

    /// Parses the compact output of `JSONEncoder`, keeping token text verbatim.
    private sealed class Parser(byte[] bytes)
    {
        private int index;

        public Node ParseValue()
        {
            if (index >= bytes.Length) throw new FormatError(index);
            return bytes[index] switch
            {
                (byte)'{' => ParseObject(),
                (byte)'[' => ParseArray(),
                (byte)'"' => new Node.Scalar(ParseString()),
                _ => new Node.Scalar(ParseBareToken()),
            };
        }

        private Node ParseObject()
        {
            index++;
            var fields = new List<(string Key, Node Value)>();
            if (Peek() == (byte)'}') { index++; return new Node.Object(fields); }
            while (true)
            {
                var key = ParseString();
                Expect(':');
                fields.Add((key, ParseValue()));
                if (Peek() == (byte)',') { index++; continue; }
                Expect('}');
                return new Node.Object(fields);
            }
        }

        private Node ParseArray()
        {
            index++;
            var items = new List<Node>();
            if (Peek() == (byte)']') { index++; return new Node.Array(items); }
            while (true)
            {
                items.Add(ParseValue());
                if (Peek() == (byte)',') { index++; continue; }
                Expect(']');
                return new Node.Array(items);
            }
        }

        private string ParseString()
        {
            if (index >= bytes.Length || bytes[index] != (byte)'"') throw new FormatError(index);
            var start = index;
            index++;
            while (index < bytes.Length)
            {
                switch (bytes[index])
                {
                    case (byte)'\\':
                        index += 2;
                        break;
                    case (byte)'"':
                        index++;
                        return Encoding.UTF8.GetString(bytes, start, index - start);
                    default:
                        index++;
                        break;
                }
            }
            throw new FormatError(start);
        }

        private string ParseBareToken()
        {
            var start = index;
            while (index < bytes.Length && bytes[index] != (byte)',' && bytes[index] != (byte)']' && bytes[index] != (byte)'}') index++;
            return Encoding.UTF8.GetString(bytes, start, index - start);
        }

        private byte Peek()
        {
            if (index >= bytes.Length) throw new FormatError(index);
            return bytes[index];
        }

        private void Expect(char character)
        {
            if (Peek() != (byte)character) throw new FormatError(index);
            index++;
        }
    }
}
