"""changed.py --kinds: which checker of the other kinds runs in full, and on which questions, for a set of changed paths."""
import sys
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import changed  # noqa: E402


class KindsTest(unittest.TestCase):
    def test_a_question_changed_is_checked_alone(self):
        got = changed.kinds(["catalog/questions/codebase/trace-explorer/codebase.yaml", "catalog/questions/system-design/lld/lld-2048/statement.md"])
        self.assertEqual(got, {"system-design": ["lld-2048"], "build": ["lld-2048"], "codebase": ["trace-explorer"], "apps": []})

    def test_an_app_task_goes_to_the_apps_check(self):
        got = changed.kinds(["catalog/questions/codebase/depot-picking/question.yaml"])
        self.assertEqual((got["codebase"], got["apps"]), ([], ["depot-picking"]))

    def test_an_app_changed_checks_every_app_and_task(self):
        self.assertEqual(changed.kinds(["catalog/apps/depot/app.yaml"])["apps"], "all")

    def test_a_checker_changed_checks_its_kind_and_those_that_import_it(self):
        got = changed.kinds(["jobs/verify/runner.py"])
        self.assertEqual(got["system-design"], [])
        self.assertEqual({got[k] for k in ("build", "codebase", "apps")}, {"all"})

    def test_what_every_kind_reads_checks_everything(self):
        self.assertEqual(set(changed.kinds(["formats/figure.schema.json"]).values()), {"all"})

    def test_a_question_since_deleted_is_left_out(self):
        self.assertEqual(changed.kinds(["catalog/questions/codebase/no-such-question/question.yaml"])["codebase"], [])

    def test_nothing_changed_checks_nothing(self):
        self.assertEqual(changed.kinds([]), {"system-design": [], "build": [], "codebase": [], "apps": []})


if __name__ == "__main__":
    unittest.main()
