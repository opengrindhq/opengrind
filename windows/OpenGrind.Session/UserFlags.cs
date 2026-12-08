using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using OpenGrind.Core;
using OpenGrind.Data;

namespace OpenGrind.Session;

/// Question flags in user.db: the record in `my_flag`, and while the server hasn't got it, the request in the outbox with the person's note.
/// The note is kept nowhere else, and is deleted from the outbox when the flag is sent.
public sealed class UserFlagStore(UserStore user)
{
    public UserStore User { get; } = user;

    public List<LocalQuestionFlag> Load()
    {
        if (User.Database is not { } db) return [];
        var flags = new List<LocalQuestionFlag>();
        const string Sql = "SELECT f.client_id, f.question_id, f.kind, f.test_id, f.status, f.reason, f.at, f.updated_at, o.body "
            + "FROM my_flag f LEFT JOIN outbox o ON o.id = f.client_id AND o.kind = 'flagQuestion' ORDER BY f.at, f.client_id";
        try { db.ForEachRow(Sql, row => flags.Add(Flag(row))); }
        catch (SQLiteError) { }
        return flags;
    }

    private static LocalQuestionFlag Flag(SQLRow row)
    {
        string? note = null;
        if (row.OptionalText(8) is { } body)
        {
            try
            {
                if (JSONValue.Parse(Encoding.UTF8.GetBytes(body)) is JSONValue.Object json) note = json["note"]?.StringValue;
            }
            catch (JsonException) { }
        }
        var at = UserTime.Date(row.Text(6)) ?? DateTimeOffset.UtcNow;
        var updated = row.OptionalText(7) is { } text ? UserTime.Date(text) ?? at : at;
        return new LocalQuestionFlag(
            row.Text(0), row.Text(1), row.Text(2), row.OptionalText(3), note, row.Text(4), row.OptionalText(5), at, updated);
    }

    /// Writes the flags as given: one that is gone from the list is gone from the tables.
    public void Save(List<LocalQuestionFlag> flags)
    {
        if (!User.CanWrite || User.Database is not { } db) throw new UserProgressError.SavingPaused();
        db.Transaction(() => Write(flags, db));
    }

    internal static void Write(List<LocalQuestionFlag> flags, SQLiteDatabase db)
    {
        var keep = flags.Select(f => f.ClientID).ToHashSet();
        foreach (var row in db.Query("SELECT client_id FROM my_flag"))
        {
            if (row[0].TextValue is not { } id || keep.Contains(id)) continue;
            db.Execute("DELETE FROM my_flag WHERE client_id = ?", SQLValue.T(id));
            db.Execute("DELETE FROM outbox WHERE id = ? AND kind = 'flagQuestion'", SQLValue.T(id));
        }
        foreach (var flag in flags)
        {
            db.Execute("""
                INSERT INTO my_flag (client_id, question_id, kind, test_id, status, reason, at, updated_at) VALUES (?, ?, ?, ?, ?, ?, ?, ?)
                ON CONFLICT(client_id) DO UPDATE SET question_id = excluded.question_id, kind = excluded.kind, test_id = excluded.test_id,
                  status = excluded.status, reason = excluded.reason, updated_at = excluded.updated_at
                """,
                SQLValue.T(flag.ClientID), SQLValue.T(flag.QuestionID), SQLValue.T(flag.Kind), SQLValue.T(flag.TestID), SQLValue.T(flag.Status),
                SQLValue.T(flag.Reason), SQLValue.T(UserTime.String(flag.At)), SQLValue.T(UserTime.String(flag.UpdatedAt)));
            if (flag.IsUnsent || flag.Note is not null)
            {
                // tries and next_at belong to whoever sends; only the words change here.
                db.Execute("""
                    INSERT INTO outbox (id, kind, target, body) VALUES (?, 'flagQuestion', ?, ?)
                    ON CONFLICT(id) DO UPDATE SET body = excluded.body, target = excluded.target
                    """, SQLValue.T(flag.ClientID), SQLValue.T(flag.QuestionID), SQLValue.T(Body(flag)));
            }
            else
            {
                db.Execute("DELETE FROM outbox WHERE id = ? AND kind = 'flagQuestion'", SQLValue.T(flag.ClientID));
            }
        }
    }

    /// The request as `JSONSerialization` writes it with `.sortedKeys`: the keys below are in that order already.
    private static string Body(LocalQuestionFlag flag)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }))
        {
            writer.WriteStartObject();
            writer.WriteString("client_id", flag.ClientID);
            writer.WriteString("kind", flag.Kind);
            if (flag.Note is { } note) writer.WriteString("note", note);
            writer.WriteString("question_id", flag.QuestionID);
            if (flag.TestID is { } test) writer.WriteString("test_id", test);
            writer.WriteEndObject();
        }
        return Encoding.UTF8.GetString(stream.ToArray());
    }
}
