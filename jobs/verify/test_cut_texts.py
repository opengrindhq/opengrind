import unittest

from cut_texts import cut


class CutTexts(unittest.TestCase):
    def test_a_text_cut_at_a_hash(self):
        self.assertEqual(cut("a:\n  - post in #launch now\n"), [(2, "post in", "#launch now")])

    def test_quotes_blocks_and_comments_are_fine(self):
        self.assertEqual(cut('a: "post in #launch"\nb: >\n  post in #launch\nc: two words  # a comment\nd: C# code\n'), [])


if __name__ == "__main__":
    unittest.main()
