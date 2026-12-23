## Recurse on the two ends

You can insert any letter at any position, so there are far too many insertions to try blindly. The two end letters cut the choices down.

In a palindrome, every letter has an equal partner on the other side. If the ends of `s` match, they are partners already, and only the piece between them needs work.

If the ends differ, one of them needs an inserted partner. Copy the first letter to the end, or copy the last letter to the front. The picture below shows both. Watch the blue piece, which is what each way leaves to fix.

<figure data-figure="two-partners"></figure>

Each way costs one insertion and leaves a piece one letter shorter. We can't tell which piece is cheaper, so solve both the same way and keep the smaller answer. A piece with one letter, or none, needs 0.

The next picture runs this on the fourth example. Watch for a piece that turns up twice.

<figure data-figure="every-choice"></figure>

This is correct, but every mismatch makes two calls. With no equal letters, each extra letter doubles the work, so the time is O(2^n). Each waiting call holds its own piece, up to `n` pieces of up to `n` letters, so the space is O(n²).

## Fill a table of costs for every piece

A string of 500 letters has only about 125,000 pieces. The recursion is slow because it solves the same ones again and again. So solve each piece once and write its answer down.

Use a table, where `cost[i][j]` is the fewest insertions for the piece from position `i` to position `j`.

- A piece with one letter, or none, needs 0.
- If the ends match, copy the cell one down and one left. That is the piece between them.
- If the ends differ, take 1 plus the smaller of two cells. The cell below is the piece without its first letter. The cell to the left is the piece without its last.

Every cell reads only the row below it and the cell to its left. So the code fills the bottom row first, and each row from left to right.

The picture below fills the table for the second example, one cell a step. Watch the blue cell, where each value comes from.

<figure data-figure="table"></figure>

The top right cell is the whole string, so it is the answer. Filling a table for every stretch of a string like this is called interval dynamic programming.

### Why pairing matching ends is safe

Suppose we ignore the match and insert a copy of the first letter at the end. The last letter then needs some other partner further in. Instead, pair the two ends with each other, and give that other partner the inserted copy. The count is no higher, so pairing the ends never loses.

When the ends differ, they can't be partners. So one of them has to face an inserted letter, and the two cells cover both cases.

### The traps

Always giving the partner to the left end pays too much. On `aab` it inserts a partner for each `a` and returns 2. One `b` at the front is enough: `baab`.

Keeping the longest palindrome of neighbouring letters misses gaps. In `abxa` no two neighbours form a palindrome, so it keeps one letter and returns 3. But `a`, `b` and `a` can all stay, and only the `x` needs a partner. The answer is 1.

### The cost

There are about n²/2 pieces, and each cell reads at most three others. The time is O(n²). The table has `n` rows of `n` cells, so the space is O(n²).
