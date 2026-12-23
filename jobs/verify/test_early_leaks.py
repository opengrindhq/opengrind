"""The early-leak check: its word lists are the Mac app's, and each rule finds what the app's catalog tests find."""
import re
import sys
import unittest
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import early_leaks as el  # noqa: E402

MAC = HERE.parents[1] / "mac/Sources"


def question(**over):
    return {"title": "Two Bowls", "phrases": ["hash set"], "hints": [], "statement": "Find the bowl.", "constraints": [], "examples": [],
            "figures": [], "interview": {}, "wrong": [], **over}


def rules(**over):
    return [rule for rule, _ in el.problems(question(**over))]


def swift_list(path, name):
    """The strings of a Swift list, from its name to the bracket that closes it on a line of its own."""
    block = (MAC / path).read_text().split(f"static let {name}")[1].split("\n    ]")[0]
    return re.findall(r'"([^"]+)"', block.split("= [", 1)[1])


class SameAsTheApp(unittest.TestCase):
    def test_the_technique_words(self):
        self.assertEqual(el.TECHNIQUE_WORDS, swift_list("OpenGrindDossier/DossierInvariants.swift", "figureTechniqueWords"))

    def test_the_ignored_words(self):
        self.assertEqual(el.IGNORED, set(swift_list("OpenGrindCore/Text/LeakWords.swift", "ignored")))

    def test_the_abbreviations(self):
        flat = [w for short, long in el.ABBREVIATIONS.items() for w in (short, *long)]
        self.assertEqual(flat, swift_list("OpenGrindCore/Text/LeakWords.swift", "abbreviations"))

    def test_the_names_said_whole(self):
        block = (MAC / "OpenGrindCore/Text/SpokenTextNormalizer.swift").read_text().split("static let keepAsIs")[1].split("]")[0]
        self.assertEqual(el.KEPT, set(re.findall(r'"([^"]+)"', block)))


class Heard(unittest.TestCase):
    def same(self, a, b):
        self.assertEqual(el.heard(a), el.heard(b))

    def test_forms_of_a_word_meet(self):
        self.same("memoisation", "memoized")
        self.same("swapping the pointers", "swap pointer")
        self.same("queries", "query")
        self.same("HAVING", "have")

    def test_words_that_only_look_alike_stay_apart(self):
        self.assertNotEqual(el.heard("top key"), el.heard("top k"))
        self.assertEqual(el.heard("string class adding"), ["string", "class", "add"])

    def test_names_short_forms_numbers_and_articles(self):
        self.same("MinPriorityQueue", "min priority queue")
        self.same("max_so_far", "the maximum so far")
        self.same("node.next", "node dot next")
        self.same("DP", "dynamic programming")
        self.same("the order of your loops", "order of loops")
        self.same("21 coins", "twenty-one coins")
        self.same("Kadane’s", "Kadane")


class Rules(unittest.TestCase):
    def test_a_clean_question_passes(self):
        self.assertEqual(rules(interview={"followUps": [{"question": "What if it doesn't fit in memory?"}]}), [])

    def test_a_follow_up_a_probe_and_a_say_hold_no_phrase(self):
        self.assertEqual(rules(interview={"followUps": [{"question": "Why does your hash set work?"}]}), ["spoken"])
        wrong = {"id": "w", "probe": "Do two hash sets help?", "say": "Try 1, 1 in a HashSet."}
        self.assertEqual(rules(wrong=[wrong]), ["spoken", "spoken"])

    def test_an_answer_may_repeat_what_its_question_said(self):
        answer = "A hash set is fine."
        self.assertEqual(rules(interview={"clarifications": [{"question": "May I use a hash set?", "answer": answer}]}), [])
        self.assertEqual(rules(interview={"clarifications": [{"question": "What may I use?", "answer": answer}]}), ["spoken"])

    def test_what_the_candidate_sees_holds_no_phrase(self):
        self.assertEqual(rules(phrases=["HAVING"], statement="Two bowls have the same name."), ["seen"])
        self.assertEqual(rules(phrases=["HAVING COUNT"], statement="Two bowls have the same name."), [])
        self.assertEqual(rules(examples=["nums = [1]\n1\nThe hash set holds 1."], constraints=["one hash set"]), ["seen", "seen"])

    def test_a_figure_names_no_technique_the_question_does_not(self):
        fig = ("question", "The bowls.", "A table of bowls.", [])
        self.assertEqual(rules(figures=[fig]), ["figure"])
        self.assertEqual(rules(figures=[fig], statement="The table has bowls."), [])
        self.assertEqual(rules(figures=[("question", "The bowls.", "The tables of bowls.", [])]), [])
        self.assertEqual(rules(figures=[("question", "The bowls.", "", ["stack"])]), ["figure", "figure"])

    def test_a_trigger_and_the_notes_count_no_minutes(self):
        self.assertEqual(rules(hints=[{"level": 1, "when": "after five minutes"}], interview={"interviewerNotes": "Wait. Give it a minute."}), ["pace", "pace"])


class Files(unittest.TestCase):
    def test_a_statement_is_read_as_its_page_shows_it(self):
        text = 'Find it.\n\n<figure data-figure="question"></figure>\n\n## Constraints\n\n- `1 <= n`\n- One bowl.\n\n## Notes\n\n- not one\n'
        self.assertEqual(el.split_statement(text), ("Find it.", ["`1 <= n`", "One bowl."]))

    def test_real_questions_of_both_kinds_load(self):
        dsa = el.load(el.ROOT / "catalog/questions/dsa/two-sum")
        self.assertIn("nums = [", dsa["examples"][0])
        self.assertEqual([f[0] for f in dsa["figures"]], ["question"])
        sql = el.load(el.ROOT / "catalog/questions/sql/sql-combine-two-tables")
        self.assertIn("CREATE TABLE", sql["statement"])
        self.assertIn(" | ", sql["examples"][0])


if __name__ == "__main__":
    unittest.main()
