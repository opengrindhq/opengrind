"""A Build question written as a story: its checks, its page, the chapters and the rooms' dossier made from it, on the small
question in fixtures/story."""
import json
import shutil
import sys
import tempfile
import unittest
from pathlib import Path

import jsonschema
import yaml

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import lld_build  # noqa: E402
import lld_story  # noqa: E402
import question_figures as qf  # noqa: E402
import story  # noqa: E402
import system_design as sd  # noqa: E402

FIXTURE = HERE / "fixtures/story/lld-tiny-coats"
ROOT = HERE.parents[1]


def blueprint(folder):
    b = lld_build.blueprint(folder)
    return lld_build.story_blueprint(folder, b, lld_build.projects(folder, b["signature"]["name"]))


class BuildStoryChecks(unittest.TestCase):
    def setUp(self):
        self.tmp = Path(tempfile.mkdtemp()) / "lld" / FIXTURE.name
        shutil.copytree(FIXTURE, self.tmp)

    def tearDown(self):
        shutil.rmtree(self.tmp.parents[1])

    def edit(self, name, old, new):
        path = self.tmp / name
        text = path.read_text()
        self.assertIn(old, text, f"{name} holds no {old!r}")
        path.write_text(text.replace(old, new, 1))

    def refused(self, needle):
        found = story.problems(self.tmp, "lld", blueprint(self.tmp))
        self.assertTrue(any(needle in p for p in found), f"no problem says {needle!r}: {found}")

    def test_the_fixture_passes_every_build_check(self):
        self.assertEqual(lld_build.check(self.tmp, *lld_build.load_schemas()), [])

    def test_the_chapters_files_cant_stay(self):
        (self.tmp / "chapter.html").write_text("")
        self.refused("chapter.html: a question written as a story keeps no chapter.html")

    def test_every_stage_has_a_step_in_the_blueprints_order(self):
        self.edit("outline.yaml", "    stage: fees\n", "")
        self.refused("no step takes stage fees")
        self.edit("outline.yaml", "    stage: coats\n", "    stage: fees\n")
        self.refused("out of build.yaml's order")

    def test_every_twist_is_answered(self):
        self.edit("outline.yaml", ", twist: two-desks}", "}")
        self.refused("answers twist two-desks")

    def test_a_stage_and_a_format_are_real(self):
        self.edit("outline.yaml", "    stage: fees\n", "    stage: refunds\n")
        self.refused("stage refunds is no stage")
        self.edit("build.yaml", "formats: [classic, machine-coding, implementation]", "formats: [classic, implementation]")
        self.refused("machine-coding is no format of build.yaml")

    def test_code_is_in_the_reference(self):
        self.edit("solution.md", "{{code: Rack.hang}}", "{{code: Rack.weigh}}")
        self.refused("{{code: Rack.weigh}}: Rack.weigh: Rack has no method weigh")

    def test_a_java_block_has_its_twin(self):
        self.edit("solution.md", "```python\ndef leave(self, guest):\n    with self._lock:\n        return self._rack.hang(guest)\n```\n", "")
        self.refused("code in java with no twin")

    def test_the_time_plan_is_machine_codings(self):
        self.edit("outline.yaml", ", formats: [machine-coding]}", "}")
        self.refused("{{timeplan}} goes in a go_deeper section whose formats are [machine-coding]")

    def test_the_map_is_the_class_diagram_and_its_groups_are_steps(self):
        self.edit("figures.yaml", "{id: collect, role", "{id: back, role")
        self.refused("figures.yaml classes group back: the growing map's groups are named by the step")

    def test_an_entity_is_a_class_of_the_reference(self):
        self.edit("interview.yaml", "class: Rack,", "class: Shelf,")
        self.refused("entities: Shelf is not a class of the Java reference")

    def test_a_joined_name_is_in_the_code_or_on_the_page(self):
        self.edit("lesson.yaml", "The front asks a fee rule", "The PriceBook asks a fee rule")
        self.refused("PriceBook is neither a class of the reference nor a name solution.md uses")

    def test_a_wrong_road_says_what_breaks_it(self):
        self.edit("interview.yaml", ", ask: 'Which lines change?'", "")
        self.refused("wrong_roads[0]: needs case")

    def test_a_held_back_word_waits_for_its_stage(self):
        self.edit("interview.yaml", "'What does a new price change?'", "'Why a strategy pattern?'")
        self.assertEqual(story.problems(self.tmp, "lld", blueprint(self.tmp)), [])   # its stage is open by then
        self.edit("interview.yaml", "'Why not a list in the front class?'", "'Why no strategy pattern?'")
        self.refused("probes[0].first: says 'strategy pattern'")

    def test_a_held_back_word_is_not_read_from_the_start(self):
        self.edit("statement.md", "Design the classes", "Use the strategy pattern. Design the classes")
        self.refused("'strategy pattern' is in what the candidate reads from the start")

    def test_a_hint_names_no_later_word(self):
        self.edit("build.yaml", "say: The theatre wants to charge for coats", "say: A strategy pattern to charge for coats")
        self.edit("practice.yaml", "Look at the hooks.", "A strategy pattern.")
        self.refused("practice.yaml full hints[1]: names 'strategy pattern'")


class BuildStoryPage(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.blueprint = blueprint(FIXTURE)
        cls.story, chapter, _ = story.build(FIXTURE, {}, cls.blueprint)
        cls.chapter = lld_story.chapter(cls.story, chapter["steps"], cls.blueprint.b, lld_build.topics())
        cls.dossier = lld_story.dossier(story.load(FIXTURE)["outline"], cls.story, cls.blueprint, qf.figures(FIXTURE))
        cls.sections = {s["id"]: s for s in cls.story["sections"]}

    def test_the_story_matches_its_schema(self):
        validator = jsonschema.Draft202012Validator(json.loads((ROOT / "formats/story.schema.json").read_text()))
        self.assertEqual([e.message for e in validator.iter_errors(self.story)], [])
        self.assertNotIn("{{", json.dumps(self.story))

    def test_the_map_beside_the_page_has_no_members(self):
        self.assertEqual((self.story["map"]["figure"], self.story["map"]["stages"]), ("classes-map", ["rack", "fees"]))
        self.assertEqual([self.sections[i]["map"] for i in ("rack", "collect", "fees", "final")], ["rack", "rack", "fees", "fees"])
        self.assertNotIn("hang(guest)", self.story["map"]["html"])
        self.assertIn("hang(guest)", self.sections["final"]["html"])   # the map placed is the whole class diagram

    def test_code_is_the_references_in_both_languages(self):
        html = self.sections["rack"]["html"]
        self.assertIn('<pre class="code" data-lang="java"><code>// The lowest free hook, or -1.\nint hang(String guest) {', html)
        self.assertIn('<pre class="code" data-lang="python"><code>def hang(self, guest):', html)
        twin = self.sections["two-desks"]["html"]
        self.assertEqual((twin.count('data-lang="java"'), twin.count('data-lang="python"')), (1, 1))

    def test_each_format_has_its_parts(self):
        self.assertEqual(list(self.chapter), ["classic", "machine-coding", "implementation"])
        parts = {fmt: [p["part"] for p in v["parts"]] for fmt, v in self.chapter.items()}
        self.assertEqual(parts["classic"], ["checks", "question", "scope", "rack", "collect", "fees", "final", "interview", "recap", "two-desks"])
        self.assertEqual(parts["machine-coding"], parts["classic"] + ["plan"])
        self.assertEqual(self.sections["plan"]["formats"], ["machine-coding"])
        self.assertIn('aria-label="Time plan', self.sections["plan"]["html"])
        rack = self.chapter["classic"]["parts"][3]
        self.assertIn('data-figure="classes-map"', rack["html"])   # the map beside a step
        self.assertNotIn("<h2>", rack["html"])

    def test_the_rooms_dossier_comes_from_the_storys_files(self):
        d = self.dossier
        self.assertEqual([q["question"] for q in d["followUps"]], ["Two desks take coats at once. What breaks?"])
        self.assertEqual([q.get("stage") for q in d["deepDives"]], [None, "fees"])
        self.assertEqual([(a["id"], a.get("strong", False)) for a in d["approaches"]], [("rack", False), ("collect", False), ("fees", True)])
        self.assertEqual((d["neverReveal"], d["safeWords"]), (["strategy pattern"], [{"for": "strategy pattern", "say": "a rule of its own"}]))
        self.assertEqual([h["when"] for h in d["hints"][::3]], ["Every hook is taken and one more guest comes.", "Asha collects her coat, then Dev leaves his."])
        wrong = d["wrongApproaches"][0]
        self.assertEqual((wrong["counterexample"], wrong["probe"], wrong["figures"]), ("The theatre charges by the hour.", "Which lines change?", ["classes-map:rack"]))
        self.assertIn("Senior: Names the rule early", next(r for r in d["rubric"] if r["dimension"] == "extensibility")["strong"])

    def test_the_lesson_keeps_its_written_steps(self):
        steps = self.dossier["teaching"]["lesson"]
        self.assertEqual([s["figures"] for s in steps], [["question", "classes-map:rack"], ["classes-map:collect"], ["classes-map:fees"]])
        first = steps[0]["story"]
        self.assertEqual((first["title"], first["map"], first["exit"]), ("One rack owns the hooks", "classes-map:rack", "Why does the rack find the hook, and not the front?"))
        self.assertEqual(first["beats"][0], {"say": "A rack holds the hooks and the coats on them.", "board": "classes-map:rack", "note": "Rack owns hooks"})
        self.assertEqual(steps[2]["story"]["term"]["name"], "strategy pattern")
        taken = [s.get("stage") for s in story.load(FIXTURE)["outline"]["steps"]]
        self.assertEqual([s["story"].get("stage") for s in steps], taken)
        self.assertEqual(self.dossier["teaching"]["recap"][0]["board"], "classes-map")

    def test_the_chapter_reads_as_plain_text(self):
        text = sd.reference_text({"steps": self.chapter["implementation"]["parts"]})
        self.assertIn("## Step 1: One rack owns the hooks", text)
        self.assertIn("int hang(String guest) {", text)


class OnlyBuilds(unittest.TestCase):
    def test_a_system_design_story_has_no_reference_code(self):
        tmp = Path(tempfile.mkdtemp()) / "hld-tiny-counts"
        self.addCleanup(shutil.rmtree, tmp.parent)
        shutil.copytree(HERE / "fixtures/story/hld-tiny-counts", tmp)
        page, outline = tmp / "solution.md", yaml.safe_load((tmp / "outline.yaml").read_text())
        page.write_text(page.read_text().replace("Start with one table.", "Start with one table.\n\n{{code: Store.add}}"))
        outline["steps"][0]["stage"] = "counts"
        (tmp / "outline.yaml").write_text(yaml.safe_dump(outline))
        found = " ".join(story.problems(tmp))
        self.assertIn("only a Build question has code of its reference", found)
        self.assertIn("one-table: stage is a Build question's", found)


if __name__ == "__main__":
    unittest.main()
