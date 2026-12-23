import sys
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import budget_suites  # noqa: E402


class Suites(unittest.TestCase):
    def test_a_call_belongs_to_the_type_it_sits_in_not_the_file(self):
        text = ("struct HomeArtTests {\n    @Test func a() {}\n}\n\n@Suite struct HomeArtCostTests {\n    @Test func b() {\n"
                "        withinBudget(x < 1, \"x\")\n    }\n}\n")
        owners = budget_suites.enclosing_types(text)
        self.assertEqual(owners[6], "HomeArtCostTests")
        self.assertEqual(owners[1], "HomeArtTests")
        self.assertIsNone(owners[3])

    def test_an_extension_and_a_brace_in_a_string_are_read_right(self):
        text = 'extension ComparatorTests {\n    func f() { let s = "{"; withinBudget(t < 2, "t") }\n}\nstruct Other {}\n'
        owners = budget_suites.enclosing_types(text)
        self.assertEqual(owners[1], "ComparatorTests")
        self.assertEqual(owners[3], "Other")

    def test_the_repository_has_its_budget_suites_by_their_own_names(self):
        suites = budget_suites.budget_suites(Path(__file__).resolve().parents[2])
        self.assertIn("OpenGrindAppTests.SheetOpeningTests/", suites)
        self.assertIn("OpenGrindRunnerTests.ComparatorTests/", suites)
        self.assertNotIn("OpenGrindRunnerTests.CompareModeTests/", suites, "a file's name, not a suite")


if __name__ == "__main__":
    unittest.main()
