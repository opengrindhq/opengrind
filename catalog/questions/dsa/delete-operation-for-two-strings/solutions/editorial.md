## Try every choice

At each step the two words are at some positions. If the letters there match, keeping both costs nothing, so take that step. If they differ, one letter has to go: delete it from the first word or from the second, and try both. Keep the smaller count.

This is correct, but each mismatch doubles the number of paths. With 500 letters in each word, the search never finishes. Time grows exponentially; the stack holds at most one call per letter, O(n + m) space.

## Fill a table of tail answers

Instead of repeating the same tails again and again, store the answer for every pair of tails. Let `steps[i][j]` be the deletions needed to make `word1` from position `i` equal to `word2` from position `j`.

- If one tail is empty, the other tail must be deleted letter by letter.
- If the letters at `i` and `j` match, the answer is `steps[i+1][j+1]`.
- Otherwise the answer is one step plus the smaller of `steps[i+1][j]` and `steps[i][j+1]`.

Fill the table from the ends, so each cell's neighbours are ready. The answer is `steps[0][0]`. Time is O(n·m), and so is the space.

On `aab` and `ba`, the table ends up as this, with rows for positions in `aab` and columns for positions in `ba`:

| | 0 (b) | 1 (a) | 2 (empty) |
|---|---|---|---|
| 0 (a) | 3 | 2 | 3 |
| 1 (a) | 2 | 1 | 2 |
| 2 (b) | 1 | 2 | 1 |
| 3 (empty) | 2 | 1 | 0 |

The cell at (1, 1) matches `a` with `a`, so it copies (2, 2), which is 1. The top-left cell mismatches, so it is 1 plus the smaller neighbour, which is 2: the answer is 3.
