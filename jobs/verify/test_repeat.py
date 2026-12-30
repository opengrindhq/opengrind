"""The repeat check's own rules, on questions of the catalog."""
import time
import unittest

import repeat


class Checkers(unittest.TestCase):
    def answers(self, checker, compare="checker"):
        test = {"id": "t", "args": {"head": [1]}, "expected": [1]}
        return repeat.accepts({"compare": {"mode": compare}, "checker": checker, "runs_own": self.runs_own}, test, [1], None)

    def test_an_answer_the_other_questions_checker_cant_read_is_not_accepted(self):
        self.runs_own = True
        self.assertFalse(self.answers(lambda args, expected, actual: list(actual) == expected))

    def test_a_checker_that_fails_on_its_own_questions_answers_says_nothing(self):
        self.runs_own = False
        with self.assertRaises(TypeError):
            self.answers(lambda args, expected, actual: list(actual) == expected)

    def test_a_cycle_finder_that_answers_none_is_compared_with_a_question_that_has_a_checker(self):
        new, old = map(repeat.load_dsa, ("linked-list-cycle-ii", "remove-zero-sum-consecutive-nodes-from-linked-list"))
        self.assertEqual(repeat.same_dsa(new, old)[0], "different")


class Loops(unittest.TestCase):
    def question(self, name, body, expected):
        return {"id": name, "dir": repeat.CAT, "limit": 1, "compare": {"mode": "exact"}, "checker": None, "runs_own": True,
                "code": f"def {name}(n):\n    {body}\n",
                "sig": {"kind": "function", "name": name, "params": [{"name": "n", "type": "int"}], "returns": "int"},
                "tests": [{"id": "t", "args": {"n": 3}, "expected": expected}]}

    def both(self, a, b):
        return repeat.both_pass(a, b, (0,), [0], b["tests"], a["tests"])

    def test_a_wrong_answer_settles_it_without_waiting_for_a_solution_that_loops(self):
        loops, answers = self.question("loops", "while True: pass", 1), self.question("answers", "return 2", 2)
        loops["limit"] = answers["limit"] = 60
        started = time.monotonic()
        self.assertEqual(self.both(loops, answers), (False, "t"))
        self.assertLess(time.monotonic() - started, 30)

    def test_a_slow_answer_isnt_a_wrong_one(self):
        slow = self.question("slow", "import time; time.sleep(1.5); return 2", 2)
        self.assertEqual(self.both(slow, self.question("fast", "return 2", 2)), (True, None))


if __name__ == "__main__":
    unittest.main()
