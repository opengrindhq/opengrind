"""Tests for a Build dossier. Run: python -m unittest discover -s jobs/verify -p 'test_*.py'

fixtures/build-dossier is a parking lot in the chapter format, with its dossier, blueprint and reference: it must pass,
and each test breaks one thing and expects the check to name it.
"""
import copy, json, sys, unittest
from pathlib import Path

import yaml

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import lld_build  # noqa: E402

Q = HERE / "fixtures/build-dossier"
SCHEMA = json.loads((lld_build.CAT / "schema/build-dossier.schema.json").read_text())


class BuildDossierTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.b = lld_build.blueprint(Q)
        cls.dossier = lld_build.load_dossier(Q)
        cls.statement = (Q / "statement.md").read_text()
        cls.langs = lld_build.projects(Q, cls.b["signature"]["name"])
        cls.chapter = lld_build.chapter_html(Q)

    def problems(self, dossier=None, chapter="same"):
        return lld_build.dossier_problems(dossier or self.dossier, self.b, self.statement, self.langs,
                                          self.chapter if chapter == "same" else chapter, SCHEMA)

    def broken(self, change):
        d = copy.deepcopy(self.dossier)
        change(d)
        return " | ".join(self.problems(d))

    def test_the_pilot_passes(self):
        self.assertEqual(self.problems(), [])

    def test_it_needs_a_chapter(self):
        self.assertIn("needs chapter.html", " ".join(self.problems(chapter=None)))

    def test_an_entity_must_be_a_class_of_the_reference(self):
        self.assertIn("SpotAllocator is not a class", self.broken(lambda d: d["entities"][0].update({"class": "SpotAllocator"})))

    def test_a_joined_name_must_be_in_the_code_or_the_chapter(self):
        found = self.broken(lambda d: d["approaches"][0].update({"idea": "A FeeEngine does it all."}))
        self.assertIn("FeeEngine is neither a class of the reference nor a name the chapter uses", found)

    def test_a_tag_must_name_a_real_stage_or_twist(self):
        self.assertIn("stage refunds is not a stage", self.broken(lambda d: d["deepDives"][0].update({"stage": "refunds"})))
        self.assertIn("twist valet is not a twist", self.broken(lambda d: d["followUps"][0].update({"twist": "valet"})))

    def test_a_clarification_is_not_a_requirement_again(self):
        ask = self.b["requirements"][0]["ask"]
        self.assertIn("is a requirement's own question", self.broken(lambda d: d["clarifications"].append({"question": ask, "answer": "Yes, always."})))

    def test_held_back_words_are_not_what_they_read_from_the_start(self):
        self.assertIn("'parking lot' is in what the candidate reads", self.broken(lambda d: d["neverReveal"].append("parking lot")))

    def test_a_held_back_word_is_not_said_before_it_opens(self):
        found = self.broken(lambda d: d["wrongApproaches"][0].update({"counterexample": "Motorcycles arrive and share a small spot."}))
        self.assertIn("wrongApproaches.vehicle-hierarchy.counterexample: says the held-back 'motorcycle'", found)
        found = self.broken(lambda d: d["deepDives"][0].update({"question": "Where would a charger go?"}))
        self.assertIn("deepDives.0.question: says the held-back 'charger'", found)
        found = self.broken(lambda d: d["clarifications"][0].update({"answer": "Lower case; electric is a flag."}))
        self.assertIn("clarifications.0: says the held-back 'electric'", found)

    def test_a_hint_never_names_a_later_stage(self):
        self.assertIn("hints.1: names 'charger'", self.broken(lambda d: d["hints"][0].update({"text": "What if a spot had a charger?"})))

    def test_a_later_stages_question_and_a_hint_may_use_a_pattern_word(self):
        self.assertTrue(any("charger" in q["question"].lower() for q in self.dossier["deepDives"] if q.get("stage") == "chargers"))
        self.assertEqual(self.broken(lambda d: d["hints"][-1].update({"text": d["hints"][-1]["text"] + " A strategy, in other words."})), "")

    def test_a_later_stages_word_may_be_held_back(self):
        self.assertIn("charger", self.dossier["neverReveal"])

    def test_one_rubric_row_per_dimension(self):
        self.assertIn("rubric: one row for each", self.broken(lambda d: d["rubric"][1].update({"dimension": "modelling"})))

    def test_exactly_one_strong_approach(self):
        self.assertIn("exactly one is marked strong", self.broken(lambda d: d["approaches"][0].update({"strong": True})))

    def test_no_outside_names(self):
        self.assertIn("outside site", self.broken(lambda d: d.update({"interviewerNotes": d["interviewerNotes"] + " See example.com for more."})))


if __name__ == "__main__":
    unittest.main()
