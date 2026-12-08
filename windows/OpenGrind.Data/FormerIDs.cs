using System.Text;
using System.Text.Json;

namespace OpenGrind.Data;

/// A question merged into another keeps its old id as a former id (`question_former`). Progress under the old id moves to the kept one.
public sealed partial class UserStore
{
    /// Re-points everything user.db keeps under a former id to the question that stayed, in one transaction. Safe to run again: a
    /// second run finds nothing to change. When both ids have progress, every attempt is kept and the better status wins; a list
    /// holding both ends with one item.
    public int Repoint(Dictionary<string, string> former)
    {
        if (!CanWrite || Database is not { } db || former.Count == 0) return 0;
        var touched = 0;
        db.Transaction(() => touched = Repoint(former, db));
        return touched;
    }

    /// The same inside a transaction that is already open: an upgrade runs it as its last step (`UserStoreConfig.AfterSteps`).
    public static int Repoint(Dictionary<string, string> former, SQLiteDatabase db)
    {
        var map = Resolve(former);
        var touched = 0;
        foreach (var oldID in map.Keys.Order(StringComparer.Ordinal))
        {
            if (map[oldID] is var kept && kept == oldID) continue;
            touched += Move(oldID, kept, db);
        }
        return touched;
    }

    /// Follows old -> kept -> kept's own new id to the end, and drops loops.
    public static Dictionary<string, string> Resolve(Dictionary<string, string> former)
    {
        var result = new Dictionary<string, string>();
        foreach (var (start, first) in former)
        {
            var seen = new HashSet<string> { start };
            var current = first;
            while (former.TryGetValue(current, out var next) && !seen.Contains(current))
            {
                seen.Add(current);
                current = next;
            }
            if (current != start) result[start] = current;
        }
        return result;
    }

    private static int Move(string oldID, string kept, SQLiteDatabase db)
    {
        var touched = 0;
        SQLValue[] args = [new SQLValue.Text(kept), new SQLValue.Text(oldID)];
        // mark: one row per question; the better status wins, the later time breaks a tie.
        if (db.Query("SELECT status, at FROM mark WHERE question_id = ?", new SQLValue.Text(oldID)).FirstOrDefault() is { } old)
        {
            if (db.Query("SELECT status, at FROM mark WHERE question_id = ?", new SQLValue.Text(kept)).FirstOrDefault() is { } keep)
            {
                if (MarkBeats(old, keep))
                    db.Execute("UPDATE mark SET status = ?, at = ? WHERE question_id = ?", old[0], old[1], new SQLValue.Text(kept));
                db.Execute("DELETE FROM mark WHERE question_id = ?", new SQLValue.Text(oldID));
            }
            else
            {
                db.Execute("UPDATE mark SET question_id = ? WHERE question_id = ?", args);
            }
            touched += 1;
        }
        // question_status: the higher status, the later solve.
        if (db.Query("SELECT status, last_solved FROM question_status WHERE question_id = ?", new SQLValue.Text(oldID)).FirstOrDefault() is { } oldStatus)
        {
            if (db.Query("SELECT status, last_solved FROM question_status WHERE question_id = ?", new SQLValue.Text(kept)).FirstOrDefault() is { } keepStatus)
            {
                var status = Math.Max(oldStatus[0].IntValue ?? 0, keepStatus[0].IntValue ?? 0);
                var solved = new[] { oldStatus[1].TextValue, keepStatus[1].TextValue }.OfType<string>().Max(StringComparer.Ordinal);
                db.Execute("UPDATE question_status SET status = ?, last_solved = ? WHERE question_id = ?", SQLValue.I(status), SQLValue.T(solved), new SQLValue.Text(kept));
                db.Execute("DELETE FROM question_status WHERE question_id = ?", new SQLValue.Text(oldID));
            }
            else
            {
                db.Execute("UPDATE question_status SET question_id = ? WHERE question_id = ?", args);
            }
            touched += 1;
        }
        db.Execute("UPDATE attempt SET question_id = ? WHERE question_id = ?", args);
        touched += db.Changes;
        // A list that holds both ends with one item, the earlier one.
        db.Execute("UPDATE my_list_item SET question_id = ? WHERE question_id = ?", args);
        touched += db.Changes;
        db.Execute("""
            DELETE FROM my_list_item WHERE question_id = ? AND pos > (
              SELECT MIN(pos) FROM my_list_item AS other WHERE other.list_id = my_list_item.list_id AND other.question_id = my_list_item.question_id)
            """, new SQLValue.Text(kept));
        // "I was asked this too": one per question, company and month.
        db.Execute("UPDATE OR IGNORE my_tap SET question_id = ? WHERE question_id = ?", args);
        db.Execute("DELETE FROM my_tap WHERE question_id = ?", new SQLValue.Text(oldID));
        // A flag about the old id is still about the question that stayed.
        db.Execute("UPDATE my_flag SET question_id = ? WHERE question_id = ?", args);
        touched += db.Changes;
        // JSON the app keeps: the share draft (`id`), your posts and the writes waiting in the outbox (`question_id`).
        foreach (var (table, key, fields) in new[] { ("draft", "id", new[] { "id" }), ("my_post", "client_id", ["question_id"]), ("outbox", "id", ["question_id", "id"]) })
        {
            var bodies = db.Query($"SELECT {key}, body FROM {table} WHERE instr(body, ?) > 0", new SQLValue.Text($"\"{oldID}\""));
            foreach (var row in bodies)
            {
                if (row[1].TextValue is not { } text || Rewrite(text, fields.ToHashSet(), oldID, kept) is not { } rewritten || rewritten == text) continue;
                db.Execute($"UPDATE {table} SET body = ? WHERE {key} = ?", new SQLValue.Text(rewritten), row[0]);
                touched += 1;
            }
        }
        // A write waiting to retry holds back later writes with the same target: its target follows the question.
        db.Execute("UPDATE outbox SET target = ? WHERE target = ?", args);
        var escaped = oldID.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
        db.Execute("UPDATE outbox SET target = replace(target, ?, ?) WHERE target LIKE ? ESCAPE '\\'",
            new SQLValue.Text(":" + oldID), new SQLValue.Text(":" + kept), new SQLValue.Text("%:" + escaped));
        return touched;
    }

    /// `json` with every string under one of `fields` that equals `from` replaced by `to`; null if it isn't JSON. Written back with
    /// sorted keys and slashes escaped, as `JSONSerialization` writes it on the Mac.
    internal static string? Rewrite(string json, HashSet<string> fields, string from, string to)
    {
        JsonDocument document;
        try { document = JsonDocument.Parse(json); } catch { return null; }
        using (document)
        {
            var output = new StringBuilder();
            Write(document.RootElement, null, output, fields, from, to);
            return output.ToString();
        }
    }

    private static void Write(JsonElement value, string? key, StringBuilder output, HashSet<string> fields, string from, string to)
    {
        switch (value.ValueKind)
        {
            case JsonValueKind.Object:
                output.Append('{');
                var first = true;
                // The last of a repeated key wins, as in a dictionary.
                var members = new Dictionary<string, JsonElement>();
                foreach (var property in value.EnumerateObject()) members[property.Name] = property.Value;
                foreach (var (name, inner) in members.OrderBy(p => p.Key, StringComparer.Ordinal))
                {
                    if (!first) output.Append(',');
                    first = false;
                    WriteString(name, output);
                    output.Append(':');
                    if (fields.Contains(name) && inner.ValueKind == JsonValueKind.String && inner.GetString() == from) WriteString(to, output);
                    else Write(inner, name, output, fields, from, to);
                }
                output.Append('}');
                break;
            case JsonValueKind.Array:
                output.Append('[');
                var index = 0;
                foreach (var item in value.EnumerateArray())
                {
                    if (index++ > 0) output.Append(',');
                    Write(item, null, output, fields, from, to);
                }
                output.Append(']');
                break;
            case JsonValueKind.String: WriteString(value.GetString()!, output); break;
            case JsonValueKind.True: output.Append("true"); break;
            case JsonValueKind.False: output.Append("false"); break;
            case JsonValueKind.Null: output.Append("null"); break;
            default: output.Append(value.GetRawText()); break;
        }
        _ = key;
    }

    private static void WriteString(string text, StringBuilder output)
    {
        output.Append('"');
        foreach (var ch in text)
        {
            switch (ch)
            {
                case '"': output.Append("\\\""); break;
                case '\\': output.Append("\\\\"); break;
                case '/': output.Append("\\/"); break;
                case '\n': output.Append("\\n"); break;
                case '\r': output.Append("\\r"); break;
                case '\t': output.Append("\\t"); break;
                case '\b': output.Append("\\b"); break;
                case '\f': output.Append("\\f"); break;
                default:
                    if (ch < 0x20) output.Append($"\\u{(int)ch:x4}"); else output.Append(ch);
                    break;
            }
        }
        output.Append('"');
    }

    private static bool MarkBeats(List<SQLValue> a, List<SQLValue> b)
    {
        var rank = new Dictionary<string, int> { ["none"] = 0, ["attempted"] = 1, ["solvedWithHelp"] = 2, ["solved"] = 3 };
        int ra = rank.GetValueOrDefault(a[0].TextValue ?? ""), rb = rank.GetValueOrDefault(b[0].TextValue ?? "");
        if (ra != rb) return ra > rb;
        return string.CompareOrdinal(a[1].TextValue ?? "", b[1].TextValue ?? "") > 0;
    }
}
