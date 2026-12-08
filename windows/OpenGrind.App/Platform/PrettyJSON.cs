using System.Globalization;
using System.Text;
using OpenGrind.Core;

namespace OpenGrind.App;

/// JSON as Swift's `JSONEncoder` writes it with `[.prettyPrinted, .sortedKeys, .withoutEscapingSlashes]`: two-space indents, `"key" : value`, keys in
/// byte order. The dossier sheet's Copy all writes the file with it. (The session project has the same writer for its own files, which the app can't reach.)
public static class PrettyJSON
{
    public static string Of(byte[] json)
    {
        var sb = new StringBuilder();
        Write(sb, JSONValue.Parse(json), 0);
        return sb.ToString();
    }

    private static void Write(StringBuilder sb, JSONValue value, int depth)
    {
        switch (value)
        {
            case JSONValue.Null: sb.Append("null"); break;
            case JSONValue.Bool b: sb.Append(b.Value ? "true" : "false"); break;
            case JSONValue.Int i: sb.Append(i.Value.ToString(CultureInfo.InvariantCulture)); break;
            case JSONValue.Double d: sb.Append(d.Value.ToString("R", CultureInfo.InvariantCulture).Replace("E", "e")); break;
            case JSONValue.String s: WriteString(sb, s.Value); break;
            case JSONValue.Array a when a.Value.Count == 0: sb.Append("[]"); break;
            case JSONValue.Array a:
                sb.Append("[\n");
                for (var k = 0; k < a.Value.Count; k++)
                {
                    if (k > 0) sb.Append(",\n");
                    sb.Append(' ', 2 * (depth + 1));
                    Write(sb, a.Value[k], depth + 1);
                }
                sb.Append('\n').Append(' ', 2 * depth).Append(']');
                break;
            case JSONValue.Object o when o.Value.Count == 0: sb.Append("{}"); break;
            case JSONValue.Object o:
                sb.Append("{\n");
                var first = true;
                foreach (var key in o.Value.Keys.Order(StringComparer.Ordinal))
                {
                    if (!first) sb.Append(",\n");
                    first = false;
                    sb.Append(' ', 2 * (depth + 1));
                    WriteString(sb, key);
                    sb.Append(" : ");
                    Write(sb, o.Value[key], depth + 1);
                }
                sb.Append('\n').Append(' ', 2 * depth).Append('}');
                break;
        }
    }

    private static void WriteString(StringBuilder sb, string text)
    {
        sb.Append('"');
        foreach (var c in text)
        {
            switch (c)
            {
                case '"': sb.Append("\\\""); break;
                case '\\': sb.Append("\\\\"); break;
                case '\n': sb.Append("\\n"); break;
                case '\r': sb.Append("\\r"); break;
                case '\t': sb.Append("\\t"); break;
                case '\b': sb.Append("\\b"); break;
                case '\f': sb.Append("\\f"); break;
                default:
                    if (c < 0x20) sb.Append("\\u00").Append(((int)c).ToString("x2", CultureInfo.InvariantCulture));
                    else sb.Append(c);
                    break;
            }
        }
        sb.Append('"');
    }
}
