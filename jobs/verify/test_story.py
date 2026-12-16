"""The story checks, build and readability list, on the small question in fixtures/story."""
import json
import shutil
import sys
import tempfile
import unittest
from pathlib import Path

import jsonschema

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import readability  # noqa: E402
import story  # noqa: E402
import story_markdown as md  # noqa: E402

FIXTURE = HERE / "fixtures/story/hld-tiny-counts"
ROOT = HERE.parents[1]


class Story(unittest.TestCase):
    def setUp(self):
        self.tmp = Path(tempfile.mkdtemp()) / FIXTURE.name
        shutil.copytree(FIXTURE, self.tmp)

    def tearDown(self):
        shutil.rmtree(self.tmp.parent)

    def edit(self, name, old, new):
        path = self.tmp / name
        text = path.read_text()
        self.assertIn(old, text, f"{name} holds no {old!r}")
        path.write_text(text.replace(old, new, 1))

    def refused(self, needle):
        found = story.problems(self.tmp)
        self.assertTrue(any(needle in p for p in found), f"no problem says {needle!r}: {found}")

    def test_the_fixture_passes(self):
        self.assertEqual(story.problems(FIXTURE), [])

    def test_the_fixtures_built_pages_keep_no_unfilled_name(self):
        self.assertEqual(story.problems(FIXTURE, built=True), [])

    def test_the_build_matches_the_contract(self):
        built, chapter, numbers = story.build(FIXTURE, {})
        validator = jsonschema.Draft202012Validator(json.loads((ROOT / "formats/story.schema.json").read_text()))
        self.assertEqual([e.message for e in validator.iter_errors(built)], [])
        kinds = [s["kind"] for s in built["sections"]]
        self.assertEqual(kinds[:4], ["question", "scope", "numbers", "step"])
        self.assertEqual(kinds[-2:], ["go-deeper", "deeper"])
        step = next(s for s in built["sections"] if s["id"] == "batch")
        self.assertEqual(step["map"], "batch")
        self.assertIn('<div class="after-think">', step["html"])
        self.assertIn("200,000 views/s", step["html"])
        self.assertIn("Figure 2", step["html"])
        self.assertNotIn("{{", json.dumps(built))
        self.assertEqual(len(chapter["steps"]), len(built["sections"]))
        self.assertIn('data-figure="diagram"', chapter["steps"][3]["html"])   # the map beside a step

    def test_the_map_shows_the_latest_stage_so_far(self):
        diagram = {"reveal": [{"id": "one-table"}, {"id": "read-cache"}]}
        outline = {"steps": [{"id": "one-table"}, {"id": "batch"}, {"id": "read-cache"}]}
        self.assertEqual(story.map_stage(diagram, outline, "batch"), "one-table")
        self.assertEqual(story.map_stage(diagram, outline, "final"), "read-cache")

    def test_headings_follow_the_outline(self):
        self.edit("solution.md", "## Step 2: Add up views in memory {#batch}", "## Step 2: Add up views {#batch}")
        self.refused("wanted `## Step 2: Add up views in memory {#batch}`")

    def test_a_step_has_one_think_first(self):
        self.edit("solution.md", "> Think first: How do we write less often?\n", "")
        self.refused("holds one `> Think first:` line, and this one holds 0")

    def test_a_number_must_exist(self):
        self.edit("solution.md", "At peak, {{peak_views}} arrive.", "At peak, {{peak_views}} arrive, {{nope}}.")
        self.refused("{{nope}} is no number")

    def test_a_step_shows_its_numbers(self):
        self.edit("solution.md", "and one database takes {{db_writes}}", "and one database takes less")
        self.refused("the outline lists db_writes for this step")

    def test_a_typed_number_is_refused(self):
        self.edit("solution.md", "The page reads a cache instead.", "The page reads a cache instead of 200K views/s.")
        self.refused("'200K views/s' is typed")

    def list_all_numbers(self):
        """The fixture with the line, and a how on each sum."""
        self.edit("solution.md", "At peak, {{peak_views}} arrive.\n", "At peak, {{peak_views}} arrive.\n\n{{all-numbers}}\n")
        self.edit("numbers.yaml", "formula: peak_views / servers,", "formula: peak_views / servers, how: 'the views, shared out over {{servers}}',")
        self.edit("numbers.yaml", "formula: servers,", "formula: servers, how: one write from each server, aside: true,")

    def test_all_the_numbers(self):
        self.list_all_numbers()
        self.assertEqual(story.problems(self.tmp), [])
        built, _, _ = story.build(self.tmp, {})
        numbers = next(s for s in built["sections"] if s["id"] == "numbers")["html"]
        self.assertTrue(numbers.endswith("</details>"), numbers)
        self.assertIn('<details class="all-numbers"><summary>All the numbers</summary><h3>What we assume</h3>', numbers)
        self.assertIn("<tr><td>Web servers</td><td>20 servers</td></tr>", numbers)
        self.assertIn("<tr><td>Views a second on one server</td><td>the views, shared out over 20 servers</td><td>10,000 views/s</td></tr>", numbers)
        self.assertIn("<td>one write from each server</td><td>20 writes/s</td>", numbers)   # aside, and listed
        self.assertNotIn("how", json.dumps(built["numbers"]))

    def test_a_listed_sum_says_how(self):
        self.list_all_numbers()
        self.edit("numbers.yaml", ", how: one write from each server", "")
        self.refused("numbers.yaml sums: batched_writes has no how")

    def test_how_is_a_text(self):
        self.list_all_numbers()
        self.edit("numbers.yaml", "{{servers}}", "{{nope}}")
        self.refused("sums.per_server.how: {{nope}} is no number")

    def test_all_the_numbers_is_the_last_line_of_numbers(self):
        self.edit("solution.md", "A count per page, a minute behind at most.\n", "A count per page, a minute behind at most.\n\n{{all-numbers}}\n")
        self.refused("{{all-numbers}} is one line, the last of numbers")

    def test_every_outline_picture_is_placed(self):
        self.edit("solution.md", "{{figure: write-load}}\n", "")
        self.refused("write-load is never placed")

    def test_a_placed_group_exists(self):
        self.edit("solution.md", "{{figure: map@read-cache}}", "{{figure: map@nowhere}}")
        self.refused("nowhere is no step of the outline")

    def test_a_term_is_not_said_before_its_step(self):
        self.edit("solution.md", "A count per page, a minute behind at most.", "A count per page, with batching.")
        self.refused("says 'batching' before batch")

    def test_a_held_back_term_stays_out_of_the_interview(self):
        self.edit("interview.yaml", "Design a counter", "Design a batching counter")
        self.refused("says 'batching', which terms.yaml holds back")

    def test_a_story_without_a_room_file_is_refused(self):
        for name in ("lesson.yaml", "interview.yaml", "practice.yaml"):
            with self.subTest(name):
                kept = (self.tmp / name).read_text()
                (self.tmp / name).unlink()
                self.refused(f"{name} is missing")
                (self.tmp / name).write_text(kept)

    def test_the_lesson_has_every_step(self):
        self.edit("lesson.yaml", "  - step: read-cache", "  - step: batch")
        self.refused("lesson.yaml steps: one for each outline step")

    def test_the_interview_reaches_every_step(self):
        self.edit("interview.yaml", "steps: [batch, read-cache]", "steps: [batch]")
        self.refused("no phase reaches read-cache")

    def test_no_raw_html(self):
        self.edit("solution.md", "Start with one table.", "Start with <b>one</b> table.")
        self.refused("no HTML in solution.md")

    def test_only_pattern_links(self):
        self.edit("solution.md", "Start with one table.", "Start with [one table](pattern:tables) or [two](/elsewhere).")
        self.refused("a link goes to a pattern page")

    def test_chapter_files_cant_stay(self):
        (self.tmp / "chapter.html").write_text("<section step=\"1\"></section>")
        self.refused("keeps no chapter.html")

    def test_every_figure_says_its_look(self):
        self.edit("figures.yaml", "- id: write-load\n  look: clean\n", "- id: write-load\n")
        self.refused("figures.yaml write-load: a story's figure says its look")

    def test_every_figure_is_shown(self):
        self.edit("figures.yaml", "- id: flow-view", "- id: unused\n  look: clean\n  form: chart\n  title: Nothing\n  reveal:\n  - {id: r, role: answer}\n  chart:\n    x: {kind: category}\n    y: {scale: linear}\n    series:\n    - id: bars\n      kind: bars\n      points:\n      - {label: One, value: '{{db_writes}}'}\n- id: flow-view")
        self.refused("figures.yaml unused: never shown")


class Markdown(unittest.TestCase):
    def test_blocks(self):
        sections, problems = md.parse("## A {#a}\n\nOne line\ncarries on.\n\n- an item\n  carried on\n- two\n\n| x | y |\n|---|---|\n| 1 | 2 |\n")
        self.assertEqual(problems, [])
        kinds = [b["kind"] for b in sections[0]["blocks"]]
        self.assertEqual(kinds, ["p", "ul", "table"])
        self.assertEqual(sections[0]["blocks"][0]["text"], "One line carries on.")
        self.assertEqual(sections[0]["blocks"][1]["items"][0], "an item carried on")

    def test_refused(self):
        _, problems = md.parse("## A {#a}\n\n# Big\n\n> a quote\n\n```\ncode\n```\n\n- one\n  - nested\n")
        self.assertEqual(len(problems), 4, problems)

    def test_inline(self):
        got = md.inline("**bold**, *it*, `x<y`, {{n}}, {{fig:f}} and [p](pattern:heap)", {"n": "2M"}, lambda f: 3)
        self.assertEqual(got, '<strong>bold</strong>, <em>it</em>, <code>x&lt;y</code>, 2M, Figure 3 and '
                              '<a class="pattern" data-pattern="heap" href="/patterns/heap">p</a>')


class Readability(unittest.TestCase):
    def test_lists_what_reads_hard(self):
        tmp = Path(tempfile.mkdtemp()) / FIXTURE.name
        shutil.copytree(FIXTURE, tmp)
        try:
            self.assertEqual(readability.report(tmp), [])
            path = tmp / "solution.md"
            long = "We keep " + " ".join(["one more word"] * 11) + " here."
            path.write_text(path.read_text().replace("Start with one table.", f"{long} It's worth noting this — robustly. "
                                                     "The minute candidate merge stage runs."))
            lines = "\n".join(readability.report(tmp))
            for needle in ("sentences over 30 words", "'it's worth noting'", "an em dash", "nouns stacked: 'minute candidate merge stage'"):
                self.assertIn(needle, lines)
        finally:
            shutil.rmtree(tmp.parent)


if __name__ == "__main__":
    unittest.main()
