"""The wording check: "whole number" is for values of zero or more only."""
import sys
import unittest
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import wording  # noqa: E402


def statement(text, *constraints):
    return text + "\n\n## Constraints\n\n" + "\n".join(f"- {c}" for c in constraints) + "\n"


class WholeNumbersBelowZero(unittest.TestCase):
    def test_values_that_go_negative_are_not_whole_numbers(self):
        s = statement("Given a list of whole numbers `nums`, find a triple that sums to zero.", "`-10^5 <= nums[i] <= 10^5`")
        self.assertEqual(wording.whole_numbers_below_zero(s), ["whole numbers"])

    def test_an_article_is_part_of_the_phrase(self):
        s = statement("Take a whole number `k` and an array.", "`-100 <= k <= 100`")
        self.assertEqual(wording.whole_numbers_below_zero(s), ["a whole number"])

    def test_a_bound_written_in_words_counts(self):
        s = statement("Every entry is a whole number.", "Every entry is from negative 100 to 100.")
        self.assertEqual(wording.whole_numbers_below_zero(s), ["a whole number"])

    def test_nothing_below_zero_leaves_the_word_alone(self):
        s = statement("Given a list of whole numbers `nums`.", "`0 <= nums[i] <= 10^5`", "`1 <= n <= 2^31 - 1`")
        self.assertEqual(wording.whole_numbers_below_zero(s), [])

    def test_integer_is_the_right_word(self):
        s = statement("Given a list of integers `nums`.", "`-10^5 <= nums[i] <= 10^5`")
        self.assertEqual(wording.whole_numbers_below_zero(s), [])

    def test_a_word_that_already_says_which_numbers(self):
        s = statement("Given a list of integers and a positive whole number `k`, or a non-negative whole number.", "`-10^5 <= nums[i] <= 10^5`")
        self.assertEqual(wording.whole_numbers_below_zero(s), [])

    def test_a_count_or_an_exponent_is_zero_or_more_by_its_words(self):
        s = statement("A number is a power of two when it is 2 raised to a whole number of zero or more. A shift may be a whole number of laps, or 2 raised to a whole-number power.",
                      "`-2^31 <= n <= 2^31 - 1`")
        self.assertEqual(wording.whole_numbers_below_zero(s), [])

    def test_a_minus_inside_a_bound_is_not_below_zero(self):
        s = statement("Given a whole number `n`.", "`1 <= n <= 2^31 - 1`", "`n - 1` is the last index")
        self.assertEqual(wording.whole_numbers_below_zero(s), [])


if __name__ == "__main__":
    unittest.main()
