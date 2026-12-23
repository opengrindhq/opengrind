## Build the answer from a table of shared letters

Holding both strings is easy: write one after the other. Making it short is the hard part. A letter saves space only when one copy serves both words, and you can't see at once which letters those are.

A natural first try reads both words from the front. When the letters match, write one. When they differ, write both. The picture below runs that on `cat` and `ants`. Watch for the red letter.

<figure data-figure="write-both"></figure>

The answer it builds holds both words, but it is too long. So on a mismatch, write only one of the two letters. Which one? Trying both every time is correct, but the choices double at each mismatch. That takes up to O(2^(n + m)) time.

### Count what can be shared

`cat` and `ants` have 7 letters. If two of them serve both words, 5 are enough. So the more letters the words share in order, the shorter the answer.

Ask that for what is left of each word, not only for the whole words. Let `shared[i][j]` be the most letters that `str1` from letter `i` on and `str2` from letter `j` on can share in order.

- If the two letters are the same, share them. The cell is 1 plus the cell one down and one right.
- If they differ, pass one of them by. The cell is the larger of the cell below and the cell to the right.
- If either word has run out, nothing can be shared, so the cell is 0.

Every cell reads only cells below it or to its right. So fill the table from the bottom right corner back to the top left. Watch the blue cells, which each new cell reads.

<figure data-figure="table"></figure>

Solving each pair of endings once and keeping the answers is called dynamic programming. This table is the one for the longest common subsequence: the most letters two strings share in order.

### Write the answer

Now read the words from the front again, with the table to guide each choice. When the letters match, write one and move on in both words. When they differ, look at the cell below and the cell to the right. Write the letter that leaves more to share. The picture below starts at the top left cell. The tinted cells are the path it takes.

<figure data-figure="walk"></figure>

When the two cells are equal, either letter is fine. The code picks the one from `str1`. On `ab` and `ba` that gives `aba`. Picking the other would give `bab`, which is just as short.

### Why it is the shortest

An answer of length `n + m - k` needs `k` letters that serve both words. Those `k` letters appear in order in both. So no answer can save more than `shared[0][0]` letters. The walk saves exactly that many, because no move ever gives up sharing the table still promises.

### The traps

- Joining the words where the end of one meets the start of the other misses letters shared elsewhere. On `abc` and `xbc` that gives six letters. The answer has four.
- When one word runs out, the other may still have letters. Add them, or `pqr` and `pqrs` lose the `s`.

### The cost

The table has `(n + 1) × (m + 1)` cells, and each takes constant work. The walk writes at most `n + m` letters. So this is O(n · m) time and O(n · m) space. At 1,000 letters each, that is about a million cells.
