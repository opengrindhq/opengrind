#!/usr/bin/env python3
"""Tests for paid.py with a fake app: nothing here sends a request or reads a key.

  python3 -m pytest mac/tools/board-bench/test_paid.py     (or run this file)
"""
import json
import sys
import tempfile
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import paid  # noqa: E402

NEEDS_RUN = {"id": "result", "form": "grid", "title": "what comes out", "refuse": "needs-run"}


LOST = object()   # a scripted reply that was paid for and not saved


class FakeApp:
    """Answers like `opengrind dev call`: a fixed worst case, scripted replies (None for a failed call), and a ledger it
    keeps itself, where a failed call is charged its worst case and a call over the cap it is given is refused."""

    def __init__(self, worst, replies, cost=0.01, ledger=0.0):
        self.worst_usd, self.replies, self.cost, self.sent, self.ledger = worst, list(replies), cost, [], ledger
        self.caps = []

    def worst(self, job_path):
        job = json.loads(Path(job_path).read_text())
        return {"worstCaseUSD": self.worst_usd, "worstOutputTokens": job["maxTokens"], "spentUSD": self.ledger}

    def call(self, job_path, out_path, cap):
        cap = min(cap, getattr(self, "cap", cap))   # as App.call: never above the command's own --cap
        self.caps.append(cap)
        if self.ledger + self.worst_usd > cap + 1e-9:
            return None, "Refused: over the cap. Nothing was sent.", 0.0
        job = json.loads(Path(job_path).read_text())
        self.sent.append(job)
        text = self.replies.pop(0)
        if text is LOST:   # paid for, and the reply could not be written
            self.ledger += self.cost
            self.lost = {"job": str(job_path), "error": "not saved"}
            return None, "Reply not saved: not saved", 0.2
        if text is None:
            self.ledger += self.worst_usd
            return None, "The call failed: transport", 0.2
        self.ledger += self.cost
        return {"text": text, "stopReason": "endTurn", "usage": {"inputTokens": 10, "outputTokens": 20, "cacheReadTokens": 0, "cacheWriteTokens": 0},
                "costUSD": self.cost, "firstTokenSeconds": 0.1, "totalSeconds": 0.2}, None, 0.2


class PaidTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.work = Path(tempfile.mkdtemp(prefix="paid-test-"))
        cls.settings = paid.app_settings()
        cls.draw = paid.dev_draw()
        cls.chosen = paid.picks(cls.draw)
        cls.jobs = paid.prepare(cls.work, cls.settings, cls.chosen, None, ("drawer",))["drawer"]

    def test_settings_are_read_from_the_app(self):
        s = self.settings
        self.assertEqual(s["drawer"]["model"], s["lesson"]["model"], "the drawer runs on a lesson's voice model")
        self.assertEqual(s["drawer"]["thinking"], "off")
        self.assertGreater(s["lesson"]["maxTokens"], s["interview"]["maxTokens"])

    def test_picks_follow_the_rule(self):
        self.assertEqual(len(self.chosen["drawer"]), 15)
        self.assertEqual(sum(1 for _, Q in self.chosen["drawer"] if Q.has["tests"]), 10)
        self.assertEqual(len(self.chosen["lesson"]), 6)
        self.assertEqual(len(self.chosen["interview"]), 6)
        self.assertFalse({q["id"] for q, _ in self.chosen["lesson"]} & {q["id"] for q, _ in self.chosen["interview"]})
        self.assertEqual(len(self.jobs), 30)

    def test_the_api_schema_keeps_only_what_the_api_takes(self):
        schema, removed = paid.api_schema()
        text = json.dumps(schema)
        for word in ("minLength", "maxLength", "minimum", "maximum", "pattern", "description"):
            self.assertNotIn(f'"{word}"', text.replace('"properties"', ""))
        self.assertTrue(removed)

        def objects(node):
            if isinstance(node, dict):
                if node.get("type") == "object" or "properties" in node:
                    yield node
                for k, v in node.items():
                    if k == "properties":
                        for x in v.values():
                            yield from objects(x)
                    elif k == "$defs":
                        for x in v.values():
                            yield from objects(x)
                    else:
                        yield from objects(v)
            elif isinstance(node, list):
                for v in node:
                    yield from objects(v)
        self.assertTrue(all(o.get("additionalProperties") is False for o in objects(schema)))

    def test_a_job_is_the_drawer_call(self):
        job = self.jobs[0]["job"]
        self.assertEqual(job["maxTokens"], self.settings["drawer"]["maxTokens"])
        self.assertTrue(job["cacheSystem"])
        self.assertTrue(job["user"].startswith("Draw: "))

    def test_plain_output_is_the_default_and_sends_no_schema(self):
        job = self.jobs[0]["job"]
        self.assertNotIn("schema", job)
        self.assertTrue(job["id"].startswith("drawer/plain/"))
        q, Q = self.chosen["drawer"][0]
        request = paid.drawer_requests(q, Q)[0][1]
        self.assertEqual(job["system"], paid.sheet.drawer_prompt(Q, "lesson", request=request, said="none", library=paid.sheet.load_library()),
                         "the instruction is sheet.py's: template, session sheet and outline")
        self.assertIn(paid.sheet.outline_text(paid.sheet.refused_fields("lesson", Q.context())).strip()[:200], job["system"])

    def test_schema_output_stays_behind_the_option(self):
        work = Path(tempfile.mkdtemp(prefix="paid-schema-"))
        jobs = paid.prepare(work, self.settings, self.chosen, None, ("drawer",), drawer_output="schema")["drawer"]
        self.assertEqual(len(jobs), len(self.jobs))
        self.assertTrue(all("schema" in j["job"] and j["job"]["id"].startswith("drawer/schema/") for j in jobs))
        self.assertEqual(jobs[0]["job"]["system"], self.jobs[0]["job"]["system"], "only the schema differs")

    def test_a_plain_reply_is_checked_and_a_needs_run_is_counted_not_retried(self):
        app = FakeApp(0.01, [json.dumps(NEEDS_RUN), "Here it is: {}"] + [json.dumps(NEEDS_RUN)])
        results, _ = paid.run_drawer(self.jobs[:2], app, self.work, budget=1.0, limit=None)
        self.assertEqual(len(app.sent), 3, "the needs-run answer goes once; the prose one goes back once")
        self.assertEqual(results[0]["first"], "needs-run")
        self.assertNotIn("retry", results[0])
        self.assertEqual(results[1]["first"], "refused")
        self.assertEqual(results[1]["first_problems"][0][0], "bad-format")
        self.assertNotIn("schema", app.sent[2])
        self.assertEqual(paid.summarize_drawer(results)["needs_run"], 2)

    def test_the_schema_per_form_is_one_form_and_smaller(self):
        full, _ = paid.api_schema()
        sizes = paid.schema_sizes()
        forms = full["$defs"]["drawn"]["properties"]["form"]["enum"]
        self.assertEqual(sorted(sizes["by_form"]), sorted(forms))
        self.assertEqual(len(forms), 8)
        for form in forms:
            cut = paid.form_schema(full, form)
            drawn = cut["$defs"]["drawn"]["properties"]
            self.assertEqual(drawn["form"], {"enum": [form]})
            self.assertFalse(set(forms) - {form} & set(drawn))
            self.assertIn(form, drawn)
            for ref in set(__import__("re").findall(r'"#/\$defs/([^"]+)"', json.dumps(cut))):
                self.assertIn(ref, cut["$defs"], "every reference still resolves")
            self.assertLess(sizes["by_form"][form]["characters"], sizes["full"]["characters"])
            self.assertLessEqual(sizes["by_form"][form]["distinct_properties"], sizes["full"]["distinct_properties"])
        # A one-form reply the drawer could give is valid against its cut.
        import jsonschema
        jsonschema.validate(NEEDS_RUN, paid.form_schema(full, "grid"))
        with self.assertRaises(jsonschema.ValidationError):
            jsonschema.validate(dict(NEEDS_RUN, form="tree"), paid.form_schema(full, "grid"))

    def test_a_refused_reply_is_sent_back_once_with_its_refusal(self):
        app = FakeApp(0.01, ["{not json", json.dumps(NEEDS_RUN)])
        results, spent = paid.run_drawer(self.jobs[:1], app, self.work, budget=1.0, limit=None)
        self.assertEqual(len(app.sent), 2)
        retry = app.sent[1]
        self.assertEqual([m["role"] for m in retry["messages"]], ["user", "assistant", "user"])
        self.assertEqual(json.loads(retry["messages"][2]["text"])["code"], "bad-format")
        self.assertEqual(results[0]["first"], "refused")
        self.assertEqual(results[0]["retry"]["verdict"], "needs-run")
        self.assertAlmostEqual(spent, 0.02)

    def test_the_budget_stops_a_call_whose_worst_case_would_pass_it(self):
        app = FakeApp(0.6, [json.dumps(NEEDS_RUN)] * 4)
        results, spent = paid.run_drawer(self.jobs[:3], app, self.work, budget=1.0, limit=None)
        # 0.01 spent after the first; a second at 0.6 worst still fits (0.61); a third would pass 1.0 only at worst
        # case after two real costs of 0.01, so it runs too: the rule counts what was spent, not what was feared.
        self.assertEqual(len(app.sent), 3)
        app = FakeApp(0.6, [json.dumps(NEEDS_RUN)] * 4, cost=0.5)
        results, spent = paid.run_drawer(self.jobs[:3], app, self.work, budget=1.0, limit=None)
        self.assertEqual(len(app.sent), 1, "after 0.5 spent, a call that could cost 0.6 is not sent")
        self.assertEqual([r.get("skipped") for r in results[1:]], ["budget", "budget"])

    def test_spend_is_read_from_the_ledger_so_failed_calls_count_at_their_worst(self):
        app = FakeApp(0.3, [None, json.dumps(NEEDS_RUN), None, None, json.dumps(NEEDS_RUN)], ledger=0.5)
        results, spent = paid.run_drawer(self.jobs[:5], app, self.work, budget=1.0, limit=None)
        # The run's cap is what the ledger held at its start plus its budget, passed to every call.
        self.assertTrue(all(abs(c - 1.5) < 1e-9 for c in app.caps))
        # failed (0.3), sent (0.01), failed (0.3), failed: two failures in a row stop the run.
        self.assertEqual(len(app.sent), 4)
        self.assertAlmostEqual(spent, 0.3 + 0.01 + 0.3 + 0.3)
        self.assertLessEqual(app.ledger, 1.5 + 1e-9)

    def test_the_command_refuses_what_the_script_would_let_through(self):
        app = FakeApp(0.4, [json.dumps(NEEDS_RUN)] * 3, cost=0.2)
        app.cap = 0.5
        results, _ = paid.run_voice([dict(self.jobs[0], room="lesson", arm="a", moment=0, session="")] * 3, app, self.work,
                                    budget=10, limit=None)
        self.assertEqual(len(app.sent), 1, "a call whose worst case passes the cap it is sent with never goes out")

    def test_a_moment_s_three_arms_go_together_or_not_at_all(self):
        items = [dict(self.jobs[0], room="lesson", arm=arm, moment=m, session="") for m in (0, 1) for arm in "abc"]
        app = FakeApp(0.1, [json.dumps(NEEDS_RUN)] * 6, cost=0.1)
        results, _ = paid.run_voice(items, app, self.work, budget=0.45, limit=None)
        self.assertEqual([(r["moment"], r["arm"]) for r in results], [(0, "a"), (0, "b"), (0, "c")])
        rows, total, fits = paid.plan(items, FakeApp(0.1, []), budget=0.45, retries=False, grouped=True)
        self.assertEqual([r["fits_at_worst"] for r in rows], [True] * 3 + [False] * 3)

    def test_no_command_but_the_paid_call_can_find_a_key(self):
        env = paid.keyless_env()
        self.assertEqual(env["OPENGRIND_NO_KEYCHAIN"], "1")
        self.assertFalse([k for k in env if k.endswith("_API_KEY") or k.startswith("ANTHROPIC_")])

    def test_arm_b_takes_out_whole_exchanges_and_keeps_rules_with_numbers(self):
        folder = Path(tempfile.mkdtemp(prefix="paid-prompts-"))
        (folder / "voice.md").write_text("\n".join([
            "# Rules",
            "",
            "- User turns are the learner's words, plus events: [ran the tests: 5/7 passed].",
            "- Hints after about 5 minutes stuck.",
            "Draw with a tag such as [BOARD note \"a line\"] when it helps. Keep replies short.",
            "",
            "# Examples",
            "",
            "Learner proposes a first idea.",
            "Good: What does that give on a small input?",
            "Learner: \"The same.\"",
            "Bad: That is wrong.",
            "",
            "Learner: \"Can you show me?\"",
            "Good: Sure.",
            "",
            "# The problem",
            "",
            "{{DOSSIER}}",
        ]))
        rendered = (folder / "voice.md").read_text().replace("{{DOSSIER}}", "the question's own text")
        stripped, hits = paid.strip_examples(rendered, paid.removals(flags={}, prompts=folder))
        self.assertTrue(paid.only_deletions(rendered, stripped))
        for kept in ("[ran the tests: 5/7 passed]", "Hints after about 5 minutes stuck.", "Keep replies short.",
                     "# The problem", "the question's own text"):
            self.assertIn(kept, stripped)
        for gone in ("Learner proposes", "Good:", "Bad:", "[BOARD", "# Examples"):
            self.assertNotIn(gone, stripped)

    def test_limit_counts_calls(self):
        app = FakeApp(0.01, [json.dumps(NEEDS_RUN)] * 5)
        paid.run_drawer(self.jobs[:5], app, self.work, budget=1.0, limit=2)
        self.assertEqual(len(app.sent), 2)

    def test_the_plan_reserves_each_retry(self):
        app = FakeApp(0.1, [])
        rows, total, fits = paid.plan(self.jobs[:4], app, budget=0.45, retries=True)
        self.assertAlmostEqual(total, 0.8)
        self.assertEqual([r["fits_at_worst"] for r in rows], [True, True, False, False])
        self.assertEqual(app.sent, [])

    def test_moments_become_turns_by_rule(self):
        q = self.chosen["lesson"][0][0]
        kinds = {m["kind"]: paid.turn_for(m) for m in q["moments"]}
        self.assertIsNone(kinds["opening"], "the voice opens")
        wrong = next(m for m in q["moments"] if m["kind"] == "wrong")
        self.assertIn(wrong["idea"].strip(), paid.turn_for(wrong))


    def test_the_run_stops_at_the_first_paid_reply_that_was_not_saved(self):
        app = FakeApp(0.01, [json.dumps(NEEDS_RUN), LOST, json.dumps(NEEDS_RUN), json.dumps(NEEDS_RUN)])
        results, _ = paid.run_drawer(self.jobs[:4], app, self.work, budget=1.0, limit=None)
        self.assertEqual(len(app.sent), 2, "nothing more is sent once a paid reply is lost")
        self.assertTrue(paid.lost(app))
        items = [dict(self.jobs[0], room="lesson", arm=arm, moment=m, session="") for m in (0, 1) for arm in "abc"]
        app = FakeApp(0.01, [json.dumps(NEEDS_RUN), LOST] + [json.dumps(NEEDS_RUN)] * 4)
        paid.run_voice(items, app, self.work, budget=1.0, limit=None)
        self.assertEqual(len(app.sent), 2)


def fake_opengrind(folder, body):
    """An `opengrind` stand-in for App.call: a script given `body`, Python run with the parsed --out path as `out`."""
    path = folder / "fake opengrind"
    path.write_text(f"#!{sys.executable}\nimport sys, json, pathlib\nout = pathlib.Path(sys.argv[sys.argv.index('--out') + 1])\n{body}\n")
    path.chmod(0o755)
    return path


class AppCallTests(unittest.TestCase):
    """App.call against a stand-in command, in folders whose paths have spaces."""

    REPLY = json.dumps({"text": "hi", "usage": {}, "costUSD": 0.01, "stopReason": "endTurn"})

    def setUp(self):
        self.root = Path(tempfile.mkdtemp(prefix="paid app ")) / "Application Support"
        self.root.mkdir()
        self.job = self.root / "job.json"
        self.job.write_text("{}")

    def test_the_reply_folder_is_made_before_the_call(self):
        # Writes to --out without making its folder, as a careless command would.
        app = paid.App(fake_opengrind(self.root, f"out.write_text({self.REPLY!r})"), 2.5)
        out = self.root / "paid runs" / "replies" / "voice" / "q one" / "lesson" / "0-opening" / "a.json"
        reply, err, _ = app.call(self.job, out, 1.0)
        self.assertIsNone(err)
        self.assertEqual(reply["text"], "hi")
        self.assertIsNone(app.lost)

    def test_a_reply_the_command_could_not_save_stops_the_run(self):
        app = paid.App(fake_opengrind(self.root, "print('kept at x', file=sys.stderr); sys.exit(4)"), 2.5)
        reply, err, _ = app.call(self.job, self.root / "r" / "a.json", 1.0)
        self.assertIsNone(reply)
        self.assertTrue(paid.lost(app) and "kept at x" in app.lost["error"])

    def test_a_success_with_no_readable_reply_stops_the_run(self):
        app = paid.App(fake_opengrind(self.root, "pass"), 2.5)
        reply, err, _ = app.call(self.job, self.root / "r" / "a.json", 1.0)
        self.assertIsNone(reply)
        self.assertTrue(paid.lost(app))

    def test_an_ordinary_failure_is_not_a_lost_reply(self):
        app = paid.App(fake_opengrind(self.root, "print('The call failed: 400', file=sys.stderr); sys.exit(3)"), 2.5)
        reply, err, _ = app.call(self.job, self.root / "r" / "a.json", 1.0)
        self.assertIsNone(reply)
        self.assertFalse(paid.lost(app))


if __name__ == "__main__":
    unittest.main()
