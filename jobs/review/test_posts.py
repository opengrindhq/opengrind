"""The review of posts on the community database: the rules, and the statements that publish or refuse, run on a database made by the Worker's migrations.
Run: python -m unittest discover -s jobs/review -p 'test_*.py'
"""
import json, sqlite3, sys, types, unittest
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import posts  # noqa: E402

ROOT = HERE.parents[1]


def database():
    db = sqlite3.connect(":memory:")
    db.row_factory = sqlite3.Row
    for migration in sorted((ROOT / "server/migrations").glob("*.sql")):
        db.executescript(migration.read_text())
    db.execute("INSERT INTO users (github_hash) VALUES ('h')")
    return db


def add(db, n, notes=None, status="held"):
    db.execute("INSERT INTO posts (client_id, user_id, company_id, interviewed_on, notes, status) VALUES (?, 1, 'acme', '2026-10', ?, ?)", (f"00000000-0000-4000-8000-{n:012d}", notes, status))
    db.execute("INSERT INTO post_rounds VALUES (?, 1, 'loop', 'dsa', 45, NULL)", (n,))
    db.execute("INSERT INTO post_questions VALUES (?, 1, 0, 'two-sum', NULL, NULL)", (n,))
    return dict(db.execute("SELECT * FROM posts WHERE id = ?", (n,)).fetchone())


class Rules(unittest.TestCase):
    def test_a_post_of_only_picked_questions_is_published_unread(self):
        db = database()
        post = add(db, 1)
        self.assertEqual(posts.by_rule(post, [], {}, False, set())["decision"], "approve")
        self.assertIsNone(posts.by_rule(post, [], {}, True, set()))   # a flag asks for a read

    def test_a_post_repeating_another_is_refused_and_its_text_is_remembered(self):
        db = database()
        text = "I was asked to design a cache and then to talk about every trade-off in it."
        seen = set()
        first = add(db, 1, notes=text)
        self.assertIsNone(posts.by_rule(first, [], {}, False, seen))
        self.assertEqual(posts.by_rule(add(db, 2, notes=text), [], {}, False, seen)["decision"], "reject")

    def test_what_the_reviewer_reads_has_the_rounds_questions_and_flags(self):
        db = database()
        post = add(db, 1, notes="Bring a pen.")
        rounds = [dict(r) for r in db.execute("SELECT * FROM post_rounds")]
        asked = {1: [{"question_id": "two-sum", "title": None, "description": None, "variant": "sorted input"}]}
        text = posts.describe(post, rounds, asked, [{"reason": "Looks copied."}], {"two-sum": "Two Sum"})
        for part in ("Company: acme", "Round 1 (dsa, 45 min)", "Asked: Two Sum (twist: sorted input)", "For the next person: Bring a pen.", "Looks copied."):
            self.assertIn(part, text)


class Statements(unittest.TestCase):
    def test_publishing_and_refusing_are_statuses_the_publisher_sees(self):
        db = database()
        a, b = add(db, 1), add(db, 2)
        db.execute("UPDATE posts SET updated_at = '2020-01-01 00:00:00'")
        a, b = dict(db.execute("SELECT * FROM posts WHERE id = 1").fetchone()), dict(db.execute("SELECT * FROM posts WHERE id = 2").fetchone())
        db.execute(posts.publish(a))
        db.executescript(posts.refuse(b, "Take out the interviewer's name and share it again."))
        rows = {r["id"]: r for r in db.execute("SELECT * FROM posts")}
        self.assertEqual((rows[1]["status"], rows[1]["reason"]), ("live", None))
        self.assertEqual((rows[2]["status"], rows[2]["reason"]), ("hidden", "Take out the interviewer's name and share it again."))
        self.assertTrue(all(r["updated_at"] > "2020-01-01 00:00:00" and r["reviewed_at"] for r in rows.values()))

    def test_a_post_changed_while_it_was_being_read_is_left_as_it_is_now(self):
        db = database()
        post = add(db, 1)
        db.execute("UPDATE posts SET status = 'removed', updated_at = '2026-11-08 09:00:00' WHERE id = 1")   # its author removed it meanwhile
        db.execute(posts.publish(post))
        db.executescript(posts.refuse(post, "No."))
        self.assertEqual(db.execute("SELECT status FROM posts").fetchone()[0], "removed")

    def test_refusing_a_post_rejects_the_questions_it_asked_for(self):
        db = database()
        post = add(db, 1)
        db.execute("INSERT INTO question_requests (id, client_key, user_id, title) VALUES (1, 'k', 1, 'Design a pastebin')")
        db.execute("INSERT INTO post_questions VALUES (1, 2, 0, NULL, 1, NULL)")
        db.executescript(posts.refuse(post, "No."))
        self.assertEqual(db.execute("SELECT status FROM question_requests").fetchone()[0], "rejected")

    def test_a_reason_with_a_quote_is_safe_and_a_blank_one_gets_words(self):
        db = database()
        post = add(db, 1)
        db.executescript(posts.refuse(post, "It's a copy'); DROP TABLE posts; --"))
        self.assertIn("DROP TABLE", db.execute("SELECT reason FROM posts").fetchone()[0])
        db.execute("UPDATE posts SET status = 'held', updated_at = '2026-11-09 00:00:00'")
        db.executescript(posts.refuse(dict(db.execute("SELECT * FROM posts").fetchone()), ""))
        self.assertEqual(db.execute("SELECT reason FROM posts").fetchone()[0], "This post can't be published.")

    def test_a_flag_after_the_last_read_brings_a_post_back_and_one_before_it_does_not(self):
        db = database()
        post = add(db, 1, status="live")
        db.execute("INSERT INTO post_flags (post_id, user_id, reason, created_at) VALUES (1, 1, 'x', '2026-11-01 10:00:00')")
        asked = posts.FLAGGED
        self.assertEqual(len(db.execute(asked).fetchall()), 1)
        db.execute("UPDATE posts SET reviewed_at = '2026-11-02 00:00:00'")
        self.assertEqual(db.execute(asked).fetchall(), [])

    def test_a_post_the_review_refused_is_not_read_again_for_a_flag_but_one_the_readers_hid_is(self):
        db = database()
        add(db, 1, status="hidden")
        db.execute("UPDATE posts SET reason = 'Take out the name.', reviewed_at = '2026-11-01 00:00:00'")
        db.execute("INSERT INTO post_flags (post_id, user_id, created_at) VALUES (1, 1, '2026-11-02 10:00:00')")
        self.assertEqual(db.execute(posts.FLAGGED).fetchall(), [])
        db.execute("UPDATE posts SET reason = 'Reported by readers; waiting to be read again.'")
        self.assertEqual(len(db.execute(posts.FLAGGED).fetchall()), 1)


QUESTIONS = [("lru-cache", "LRU Cache", "Keep a fixed number of entries and drop the one used longest ago."),
             ("number-of-islands", "Number of Islands", "Count the groups of connected land cells in a grid of land and water."),
             ("two-sum", "Two Sum", "Find two numbers in a list that add up to a target.")]


def catalog(path=":memory:"):
    """A catalog.db made from the format file, with a few questions in it."""
    db = sqlite3.connect(path)
    db.executescript((ROOT / "formats/catalog.sql").read_text())
    for rid, (qid, title, summary) in enumerate(QUESTIONS, 1):
        db.execute("INSERT INTO question (rid, id, category_id, track_id, topic_id, title, summary, difficulty, answer, status, modes) VALUES (?, ?, 'dsa', 't', 'p', ?, ?, 2, 'code', 'live', 1)",
                   (rid, qid, title, summary))
    db.execute("INSERT INTO question_fts(question_fts) VALUES ('rebuild')")
    db.commit()
    return db


class FakeClient:
    """Stands in for the Anthropic client: answers with the picks it is given, and keeps the requests. No key, no network."""
    def __init__(self, picks=None, error=None):
        self.picks, self.error, self.requests = picks or [], error, []
        self.messages = self

    def create(self, **request):
        self.requests.append(request)
        if self.error:
            raise self.error
        return types.SimpleNamespace(stop_reason="end_turn", content=[types.SimpleNamespace(type="text", text=json.dumps({"picks": self.picks}))])


def held_with_request(db, title="Count islands on a grid that wraps around", description=None):
    """A held post with one picked question and one "new" one; returns the post and what the review reads of its questions."""
    post = add(db, 1)
    db.execute("INSERT INTO question_requests (id, client_key, user_id, title, description) VALUES (1, 'k', 1, ?, ?)", (title, description))
    db.execute("INSERT INTO post_questions VALUES (1, 1, 1, NULL, 1, NULL)")
    asked = {}
    for row in db.execute("""SELECT q.post_id, q.pos, q.question_id, q.variant, q.request_id, r.status, r.title, r.description
                             FROM post_questions q LEFT JOIN question_requests r ON r.id = q.request_id ORDER BY q.pos, q.seq"""):
        asked.setdefault(row["pos"], []).append(dict(row))
    return post, asked


class Matching(unittest.TestCase):
    def test_the_shortlist_takes_every_word_as_optional_so_a_description_still_finds_its_question(self):
        found = posts.shortlist(catalog(), "count the groups on a grid that wraps around")
        self.assertEqual(found[0]["id"], "number-of-islands")
        self.assertEqual(set(found[0]), {"id", "title", "summary"})
        self.assertEqual(posts.shortlist(catalog(), "the and for"), [])   # only words too common to find anything
        self.assertLessEqual(len(posts.shortlist(catalog(), "cache grid list", limit=2)), 2)

    def test_the_model_is_asked_in_the_shape_the_app_uses_and_its_ids_are_cut_to_the_shortlist(self):
        short = posts.shortlist(catalog(), "islands in a grid")
        client = FakeClient([{"id": "number-of-islands", "confidence": "high"}, {"id": "invented", "confidence": "high"}, {"id": "number-of-islands", "confidence": "low"}])
        picks = posts.pick(client, "islands in a grid", short)
        self.assertEqual(picks, [{"id": "number-of-islands", "confidence": "high"}])
        request = client.requests[0]
        self.assertEqual((request["model"], request["max_tokens"], request["thinking"]), ("claude-haiku-5-5", 256, {"type": "disabled"}))
        self.assertEqual(request["output_config"]["effort"], "low")
        self.assertEqual(request["output_config"]["format"]["type"], "json_schema")
        for banned in ("temperature", "top_p", "top_k"):
            self.assertNotIn(banned, request)
        content = request["messages"][0]["content"]
        self.assertLess(content.index("number-of-islands | Number of Islands"), content.index("islands in a grid\n</text>"))

    def test_a_high_confidence_pick_puts_the_question_on_the_post_and_marks_the_request_merged(self):
        db = database()
        post, asked = held_with_request(db)
        client = FakeClient([{"id": "number-of-islands", "confidence": "high"}])
        statements = posts.matches(client, catalog(), post, asked)
        db.executescript("\n".join(statements))
        self.assertEqual([tuple(r) for r in db.execute("SELECT question_id, request_id FROM post_questions WHERE seq = 1")], [("number-of-islands", None)])
        self.assertEqual([tuple(r) for r in db.execute("SELECT status, merged_into FROM question_requests")], [("merged", "number-of-islands")])
        # The post goes live as before, and the question is one the Publisher counts like any other.
        db.execute(posts.publish(post))
        self.assertEqual(db.execute("SELECT status FROM posts").fetchone()[0], "live")

    def test_anything_less_than_high_leaves_the_request_pending(self):
        for picks in ([{"id": "number-of-islands", "confidence": "medium"}], [{"id": "number-of-islands", "confidence": "low"}], [{"id": "invented", "confidence": "high"}], []):
            db = database()
            post, asked = held_with_request(db)
            db.executescript("\n".join(posts.matches(FakeClient(picks), catalog(), post, asked)))
            self.assertEqual(db.execute("SELECT status FROM question_requests").fetchone()[0], "pending", picks)
            self.assertEqual(db.execute("SELECT question_id, request_id FROM post_questions WHERE seq = 1").fetchone()[1], 1, picks)

    def test_a_failed_call_a_question_with_no_candidates_and_a_question_the_post_already_has_leave_it_pending(self):
        import anthropic
        db = database()
        post, asked = held_with_request(db)
        down = FakeClient(error=anthropic.APIConnectionError(request=None))
        self.assertEqual(posts.matches(down, catalog(), post, asked), [])
        post, asked = held_with_request(database(), title="qqq zzz")   # no word of it is in the catalog
        quiet = FakeClient([{"id": "number-of-islands", "confidence": "high"}])
        self.assertEqual(posts.matches(quiet, catalog(), post, asked), [])
        self.assertEqual(quiet.requests, [], "no shortlist, no call")
        post, asked = held_with_request(database())
        asked[1][0]["question_id"] = "number-of-islands"   # the picked question is the one it would match
        self.assertEqual(posts.matches(FakeClient([{"id": "number-of-islands", "confidence": "high"}]), catalog(), post, asked), [])

    def test_a_broken_catalog_leaves_the_requests_pending_and_never_stops_the_run(self):
        db = database()
        post, asked = held_with_request(db)
        broken = sqlite3.connect(":memory:")   # no question_fts: the lookup raises
        self.assertEqual(posts.safe_matches(FakeClient([{"id": "number-of-islands", "confidence": "high"}]), broken, post, asked), [])
        self.assertEqual(posts.safe_matches(FakeClient(error=RuntimeError("boom")), catalog(), post, asked), [])
        self.assertEqual(db.execute("SELECT status FROM question_requests").fetchone()[0], "pending")

    def test_a_post_changed_while_it_was_read_is_not_touched(self):
        db = database()
        post, asked = held_with_request(db)
        statements = posts.matches(FakeClient([{"id": "number-of-islands", "confidence": "high"}]), catalog(), post, asked)
        db.execute("UPDATE posts SET status = 'removed', updated_at = '2026-11-08 09:00:00'")
        db.executescript("\n".join(statements))
        self.assertEqual(db.execute("SELECT status FROM question_requests").fetchone()[0], "pending")

    def test_a_request_another_post_also_asks_for_stays_pending_until_every_post_has_its_match(self):
        db = database()
        post, asked = held_with_request(db)
        add(db, 2)
        db.execute("INSERT INTO post_questions VALUES (2, 1, 1, NULL, 1, NULL)")
        db.executescript("\n".join(posts.matches(FakeClient([{"id": "number-of-islands", "confidence": "high"}]), catalog(), post, asked)))
        self.assertEqual(db.execute("SELECT status FROM question_requests").fetchone()[0], "pending")

    def test_this_machines_catalog_is_the_publishers_unless_told_otherwise(self):
        import os, tempfile
        folder = Path(tempfile.mkdtemp())
        file = folder / "catalog.db"
        catalog(file).close()
        os.environ["OPENGRIND_CATALOG_DB"] = str(file)
        try:
            self.assertIsNotNone(posts.open_catalog())
            os.environ["OPENGRIND_CATALOG_DB"] = str(folder / "none.db")
            self.assertIsNone(posts.open_catalog())
        finally:
            del os.environ["OPENGRIND_CATALOG_DB"]


if __name__ == "__main__":
    unittest.main()
