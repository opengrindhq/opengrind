import sys
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import check_waits  # noqa: E402


def rules(text):
    return [rule for _, _, rule, _ in check_waits.findings(Path("T.swift"), text)]


class Waits(unittest.TestCase):
    def test_a_sleep_before_a_check_is_found_and_a_marked_quiet_one_is_not(self):
        self.assertEqual(rules("try await Task.sleep(for: .milliseconds(200))\n#expect(room.isOpen)\n"), ["sleep"])
        self.assertEqual(rules("try await Task.sleep(for: .milliseconds(200))  // quiet: no room opens\n#expect(room == nil)\n"), [])
        self.assertEqual(rules("// quiet: no second post\ntry await Task.sleep(for: .milliseconds(100))\n#expect(posts == 1)\n"), [])
        self.assertEqual(rules("try await Task.sleep(for: .milliseconds(30))\ncall.cancel()\n"), [], "no check follows")

    def test_a_short_time_limit_or_deadline_is_found(self):
        self.assertEqual(rules("@Test(.timeLimit(.minutes(1)))\n"), ["timelimit"])
        self.assertEqual(rules("@Test(.timeLimit(.minutes(5)))\n"), ["timelimit"])
        self.assertEqual(rules("@Test(.timeLimit(.minutes(10)))\n"), [])
        self.assertEqual(rules("let deadline = ContinuousClock.now + .seconds(4)\n"), ["deadline"])
        self.assertEqual(rules("let deadline = Date().addingTimeInterval(4)\n"), ["deadline"])
        self.assertEqual(rules("let deadline = ContinuousClock.now + hangLimit\n"), [])
        self.assertEqual(rules("let watch = Watch(deadline: .now + .milliseconds(200))\n"), [], "the code's own deadline, not a wait")

    def test_a_loop_that_sleeps_is_found_unless_bounded_by_the_hang_limit(self):
        self.assertEqual(rules("for _ in 0..<400 where n < 1 { try? await Task.sleep(for: .milliseconds(10)) }\n"), ["poll"])
        self.assertEqual(rules("while !done {\n    step()\n    try await Task.sleep(for: .milliseconds(5))\n}\n"), ["poll"])
        self.assertEqual(rules("let deadline = ContinuousClock.now + hangLimit\nwhile !done, ContinuousClock.now < deadline { try await Task.sleep(for: .milliseconds(5)) }\n"), [])
        self.assertEqual(rules("while !busy { await Task.yield() }\napp.go()\n"), [], "a sleep after the loop is not in it")

    def test_a_short_elapsed_check_is_found(self):
        self.assertEqual(rules("#expect(ContinuousClock.now - started < .seconds(5))\n"), ["elapsed"])
        self.assertEqual(rules("#expect(ContinuousClock.now - started < .seconds(60), \"not the hour\")\n"), [])

    def test_a_wait_with_its_own_short_deadline_is_found(self):
        self.assertEqual(rules("try await eventually(timeout: .seconds(10)) { done }\n"), ["waitlimit"])
        self.assertEqual(rules("_ = await log.waitFor(timeout: .milliseconds(500)) { $0.isEmpty }\n"), ["waitlimit"])
        self.assertEqual(rules("session.setCodeSource(timeout: .milliseconds(100)) { nil }\n"), [], "the code's own limit")

    def test_a_fixed_settle_before_a_check_is_found(self):
        self.assertEqual(rules("await settle()\n#expect(count == 2)\n"), ["sleep"])
        self.assertEqual(rules("try await page.settleAfterAsyncWork()\nlet h = page.height\n#expect(h > 900)\n"), ["sleep"])
        self.assertEqual(rules("await settle(30)  // quiet: no second request\n#expect(count == 1)\n"), [])
        self.assertEqual(rules("try await hosted.settle(until: \"rows\") { rows > 3 }\n#expect(rows > 3)\n"), [])

    def test_a_sleep_a_few_statements_before_a_check_is_found(self):
        self.assertEqual(rules("try? await Task.sleep(for: .milliseconds(400))\n// a comment\nlet kinds = events.map(\\.kind)\n#expect(kinds.isEmpty)\n"), ["sleep"])

    def test_a_short_ceiling_on_a_measured_number_is_found(self):
        self.assertEqual(rules("#expect(seconds < 3.5)\n"), ["elapsed"])
        self.assertEqual(rules("#expect(perCall < 0.05, \"fast\")\n"), ["elapsed"])
        self.assertEqual(rules("withinBudget(perCall < 0.05, \"fast\")\n"), [])
        self.assertEqual(rules("#expect(seconds < 60)\n"), [])

    def test_waits_marker_lets_a_real_case_through(self):
        self.assertEqual(rules("while x { try await Task.sleep(for: .milliseconds(5)) }  // waits: a fake device at real speed\n"), [])

    def test_the_repository_passes(self):
        self.assertEqual(check_waits.main(["check_waits.py"]), 0)


if __name__ == "__main__":
    unittest.main()
