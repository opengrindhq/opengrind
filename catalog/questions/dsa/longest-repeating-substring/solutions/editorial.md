## Compare every substring

Go through the lengths from longest to shortest. For each length, collect every piece of that length in a set. The first length that gives a piece already in the set is the answer. Overlapping pieces are fine, because they start at different positions.

There are about `n` squared pieces, and each can be `n` letters long, so this is O(n^3) time and O(n^2) space. That is fine for strings of 2000 letters, but the work grows fast, so the table is the one to aim for.

## Table of start pairs

Pick two starts, `i` and `j`, with `i < j`. Let the match length be how many letters from `i` and from `j` agree, one after another. If the letters at `i` and `j` differ, the match is 0. If they agree, the match is one more than the match for the pair `i + 1` and `j + 1`.

So go through the starts from the end of the string toward the front. Keep one row for the current start and one for the start after it. Each entry is built from one entry in the row before, and the largest entry seen is the answer.

On the first example, `cabcabca`, the pair of starts 0 and 3 matches for `cabca`, 5 letters. No other pair matches longer, so the answer is 5. The two copies overlap, and that is allowed.

Each pair is visited once, so the work is O(n^2) time, with two rows of length `n`, so O(n) space.
