"""Tests for the prompt check. Run: python -m unittest discover -s jobs/check-prompts -p 'test_*.py'

A small made-up catalog stands in for the real one: forty filler questions that share ordinary words, and two that have
names of their own (a question about shelves of jars, and one about a lighthouse). Each test writes one prompt and
expects the check to name exactly what is wrong in it, so a rule that stops working stops the tests.
"""
import json, sys, tempfile, textwrap, unittest
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import check_prompts as cp  # noqa: E402

FILLER = "Given a list of values, return the total. Each value is a number. Keep a running total and check the list. A strong answer says why."


def write(root, rel, text):
    path = root / rel
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(textwrap.dedent(text) if isinstance(text, str) else json.dumps(text))


def make_catalog(root):
    for i in range(40):
        q = f"catalog/questions/dsa/filler-{i}"
        write(root, f"{q}/question.yaml", f"id: filler-{i}\ntitle: Filler {i}\ntopics: {{primary: arrays/scanning}}\n"
                                          f"signature: {{name: total, params: [{{name: values, type: list<int>}}]}}\n")
        write(root, f"{q}/statement.md", FILLER + (" Find the window." if i < 30 else ""))
        write(root, f"{q}/tests/examples.json", [{"id": "example-1", "args": {"values": [1]}, "expected": 1}])
    jars = "catalog/questions/dsa/shelf-of-jars"
    write(root, f"{jars}/question.yaml", """\
        id: shelf-of-jars
        title: Shelf of Jars
        technique: "stack the lids by height"
        topics: {primary: two-pointers/opposite-ends}
        signature: {name: tallest_stack, params: [{name: lids, type: list<int>}, {name: values, type: list<int>}]}
        """)
    write(root, f"{jars}/statement.md", "Jars stand on a shelf. Each jar has a lid. Find the tallest stack of lids using two pointers.")
    write(root, f"{jars}/solutions/solutions.yaml", "approaches:\n  - {id: lid-by-lid-scan, name: Scan each lid}\n")
    write(root, f"{jars}/interview.yaml", "vocabulary: [jar, lid, shelf, pickle]\n")
    write(root, f"{jars}/tests/examples.json", [{"id": "example-1", "args": {"lids": [3, 1]}, "expected": 3}])
    write(root, f"{jars}/tests/hidden.json", [{"id": "one-shelf", "args": {"lids": [1]}, "expected": 1}])
    light = "catalog/questions/system-design/hld/hld-lighthouse"
    write(root, f"{light}/question.yaml", "id: hld-lighthouse\ntitle: Lighthouse Beacon\ntrack: hld\n")
    write(root, f"{light}/solution.yaml", "estimation:\n  assumptions:\n    - {id: beams_per_night, value: 3}\n")
    write(root, f"{light}/statement.md", "Design the beacon of a lighthouse that sends beams.")
    write(root, f"{light}/figures.yaml", "figures:\n  - id: beam\n    picture:\n      sketch:\n        parts:\n"
                                         "          - {id: lamp_room, name: 'who keeps the lamp lit'}\n")
    write(root, "catalog/taxonomy.yaml", """\
        categories:
          - id: dsa
            tracks:
              - id: arrays
                name: Arrays
                topics: {scanning: Linear scan}
              - id: two-pointers
                name: Two Pointers
                topics: {opposite-ends: From opposite ends}
          - id: system-design
            tracks:
              - {id: hld, name: High level design}
        """)
    write(root, "formats/cues.json", {"verbs": {"point": {"pattern": "point <where>"}, "show": {"pattern": "show <name> as <view>"}},
                                      "views": {"row": {}, "grid": {}}, "about": "A cue such as [BOARD point F:2] names its figure.",
                                      "good": ["[BOARD point lids:3]"]})
    write(root, "formats/sheet.json", {"session": {"means": {"F": "a figure", "W": "an address", "VALS": "values"}}})
    write(root, "formats/figure.json", {"numbers": {"token": r"(?<![A-Za-z0-9_.])[0-9]+(?![A-Za-z0-9_])", "skip": r"O\((?:1|[^()0-9]+)\)"},
                                        "limits": "A title holds at most 32 characters."})


class PromptCheck(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.dir = tempfile.TemporaryDirectory()
        cls.root = Path(cls.dir.name)
        make_catalog(cls.root)
        cls.catalog = cp.Catalog(cls.root)

    @classmethod
    def tearDownClass(cls):
        cls.dir.cleanup()

    def found(self, text, where=cp.PROMPTS + "/x.md"):
        for p in (self.root / cp.PROMPTS).glob("*"):
            p.unlink()
        for p in (self.root / cp.BENCH).glob("*"):
            p.unlink()
        for rel in cp.SWIFT + cp.GRAMMAR_SWIFT:
            (self.root / rel).unlink(missing_ok=True)
        write(self.root, where, text)
        return [(rule, term) for file, _, rule, term, _ in cp.violations(self.root, self.catalog) if file == where]

    def test_a_template_of_form_and_slots_passes(self):
        self.assertEqual(self.found("You teach {{PROBLEM}} in {{LANGUAGE}}. Keep a running total of the values in a list.\n"
                                    "[BOARD show F as row] then [BOARD point F:W] while you talk.\n"), [])

    def test_a_joined_solution_id_is_a_name_and_the_same_words_spaced_are_not(self):
        self.assertEqual(self.found("Prefer lid-by-lid-scan here.\n"), [("name", "lid by lid scan")])
        self.assertEqual(self.found("Go lid by lid, then scan.\n"), [])

    def test_a_title_and_a_technique_are_names(self):
        self.assertEqual(self.found("As in Shelf of Jars, stack the lids by height.\n"),
                         [("name", "shelf of jars"), ("name", "stack the lids by height")])

    def test_an_estimate_id_in_a_placeholder_is_a_name(self):
        self.assertEqual(self.found("Bind it as {{beams_per_night}}.\n"), [("name", "beams per night")])

    def test_a_sketch_parts_name_is_plain_words_and_its_id_is_a_name(self):
        self.assertEqual(self.found("Say who keeps the lamp lit.\n"), [])
        self.assertEqual(self.found("Point at {{lamp_room}}.\n"), [("name", "lamp room")])

    def test_one_word_counts_alone_only_where_a_name_stands(self):
        self.assertEqual(self.found("The lids go first.\n"), [])
        self.assertEqual(self.found('Call the figure "lids".\n'), [("name", "lids")])
        self.assertEqual(self.found("Read {{in.values}} there.\n"), [], "a word most questions use is no one question's name")

    def test_a_name_in_a_cue_is_a_cue_name_and_the_formats_words_are_not(self):
        self.assertEqual(self.found("[BOARD show lids as row] [BOARD point F:2]\n"), [("cue-name", "lids"), ("digit", "2")])

    def test_three_names_of_one_question_on_one_line_are_a_cluster(self):
        self.assertEqual(self.found("Put the pickle jar back on the shelf.\n"),
                         [("cluster", "pickle"), ("cluster", "jar"), ("cluster", "shelf")])
        self.assertEqual(self.found("Put the pickle back.\nThe jar is here.\nA shelf.\n"), [])

    def test_a_test_id_counts_only_in_a_cluster(self):
        self.assertEqual(self.found("Try one-shelf now.\n"), [])

    def test_a_topic_name_that_most_of_its_writers_are_filed_under(self):
        self.assertEqual(self.found("Use two pointers.\n"), [("topic", "two pointers")])
        self.assertEqual(self.found("Do a linear scan.\n"), [], "no folder writes it, so it is not that topic's own name")

    def test_a_proper_noun_and_every_spelling_of_it(self):
        self.assertEqual(self.found('Point at it: "your Kennel class", or kennel.py.\n'),
                         [("proper-noun", "kennel"), ("proper-noun", "kennel")])

    def test_a_capital_at_the_start_of_a_sentence_a_quotation_or_a_label_is_not_a_proper_noun(self):
        self.assertEqual(self.found('Kennel aside. Say "Okay." Score it Strong Hire.\n'), [])

    def test_digits_count_in_a_template_but_not_big_o(self):
        self.assertEqual(self.found("Point at line 12. It runs in O(1).\n"), [("digit", "12")])

    def test_a_schemas_names_are_the_ones_the_database_reads(self):
        sql = 'CREATE TABLE crew (member_id INTEGER PRIMARY KEY, "crew code" TEXT,\n  joined TEXT NOT NULL,\n  UNIQUE (joined));\nCREATE TABLE IF NOT EXISTS pay (amount REAL);'
        self.assertEqual(cp.table_names(sql), ["crew", "member_id", "crew code", "joined", "pay", "amount"])
        self.assertEqual(cp.table_names("CREATE TABLE ("), [])

    def test_the_number_rule_is_the_formats_token_with_or_without_a_skip(self):
        with tempfile.TemporaryDirectory() as folder:
            root = Path(folder)
            write(root, "formats/figure.json", {"numbers": {"token": r"(?<![\w.,])\d+(?:[.,]\d+)*"}})
            number, skip = cp.number_rule(root)
            self.assertEqual(number.findall(skip.sub(" ", "p99 and v2 stay names, 250ms and O(1) hold numbers")), ["250", "1"])
            write(root, "formats/figure.json", {"numbers": {"rule": "no token here"}})
            with self.assertRaises(KeyError):
                cp.number_rule(root)

    def test_a_formats_description_may_state_a_limit_but_its_example_may_not_name_a_question(self):
        found = [(f, rule, term) for f, _, rule, term, _ in cp.violations(self.root, self.catalog) if f.startswith("formats/")]
        self.assertIn(("formats/cues.json", "cue-name", "lids"), found)
        self.assertIn(("formats/cues.json", "digit", "3"), found)
        self.assertNotIn(("formats/figure.json", "digit", "32"), found)

    def test_a_verbs_form_written_outside_a_cue_is_grammar(self):
        self.assertEqual(self.found("point W W moves the laser.\n"), [("grammar", "point W")])
        self.assertEqual(self.found("show [as VIEW] puts it up, or show | point.\n"), [("grammar", "show ["), ("grammar", "show |")])

    def test_a_form_in_angle_brackets_is_grammar(self):
        self.assertEqual(self.found("Use show <figure>:<group> for it.\n"), [("grammar", "show <f")])

    def test_code_that_writes_per_turn_words_is_held_to_the_grammar_rule_alone(self):
        where = cp.GRAMMAR_SWIFT[0]
        swift = 'let a = "Say point W W here, at line 12."\nlet b = "As in Shelf of Jars."\n'
        self.assertEqual(self.found(swift, where), [("grammar", "point W")])

    def test_a_meta_name_defined_by_hand_is_grammar(self):
        self.assertEqual(self.found("VALS are values with spaces between. P is a parameter.\n"), [("grammar", "VALS are"), ("grammar", "P is")])

    def test_an_address_or_values_rule_in_the_sheets_shorthand_is_grammar(self):
        self.assertEqual(self.found("A cell is R/C, an edge FROM>TO, and a / starts the next row.\n"),
                         [("grammar", "R/C"), ("grammar", "FROM>TO"), ("grammar", "a / starts")])

    def test_the_grammar_inside_a_cue_and_the_verbs_as_words_pass(self):
        self.assertEqual(self.found("Good: take [BOARD point F:W] this one; point at it, show the table, put [END] first.\n"), [])

    def test_a_format_may_state_the_grammar(self):
        found = [(f, rule) for f, _, rule, _, _ in cp.violations(self.root, self.catalog) if f.startswith("formats/")]
        self.assertNotIn(("formats/sheet.json", "grammar"), found)

    def test_an_outside_site(self):
        self.assertEqual(self.found("See example.com for more.\n"), [("outside-site", "example.com")])

    def test_swift_literals_with_interpolations_as_slots(self):
        swift = textwrap.dedent('''\
            // "a comment about Shelf of Jars is not a prompt"
            let key = "LANGUAGE"
            let note = "Speak \\(config.language) and draw \\(names.joined(separator: ", "))."
            let block = """
                Say the lid-by-lid-scan aloud.
                """
            ''')
        self.assertEqual(self.found(swift, cp.SWIFT[0]), [("name", "lid by lid scan")])

    def test_a_bench_prompt_slot_is_skipped(self):
        self.assertEqual(self.found("REQUEST: {request}\nNames: {library}\n", cp.BENCH + "/drawer.txt"), [])

    def test_the_baseline_only_shrinks(self):
        base = {"a.md": {"name: x": 2}}
        self.assertEqual(cp.compare({"a.md": {"name: x": 2}}, base), ([], []))
        new, gone = cp.compare({"a.md": {"name: x": 3}}, base)
        self.assertTrue(new and not gone)
        new, gone = cp.compare({"a.md": {"name: x": 1}}, base)
        self.assertTrue(gone and not new)
        new, gone = cp.compare({"b.md": {"digit: 7": 1}}, base)
        self.assertTrue(new and gone)
        self.assertEqual(cp.compare({"b.md": {"name: x": 2}}, base), ([], []), "text that moves to another file is not new")


if __name__ == "__main__":
    unittest.main()
