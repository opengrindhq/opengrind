## Walk from A for every row

Each row starts at a different letter, and rows share letters. `C` ends row 2 and also starts row 3. So one letter that only moves forward through the whole triangle can't work.

The simplest fix is to go back to `A` for every row. Row `i` starts at the `i`-th letter, so `i - 1` letters come before it. Walk along the alphabet, skip those `i - 1`, then keep the next `i`.

The picture below does this for `n = 4`. Watch the crossed cells on the left: those are steps that add nothing to the answer.

<figure data-figure="walk-from-a"></figure>

**Cost.** Row `i` walks `(i - 1) + i` letters. Over all rows that adds up to exactly `n * n`, so the time is O(n^2). The returned rows take O(n^2) space. For `n = 13` we walk 169 letters to keep 91. The code is correct, but nearly half the steps are wasted.

## Start each row at its own letter

**The insight.** We skip letters only to find where the row starts, and the row number already says that. Number the letters from 0, so `A` is at position 0. Then row `i` starts at position `i - 1`.

In code, a letter is stored as a number, and `A` to `Z` have numbers in a row. So the letter at any position is the code of `A` plus that position. We can jump straight to it.

Use one loop for the rows and another inside it for the letters. The inner loop counts `k` from 0 to `i - 1`, and letter `k` of the row is at position `(i - 1) + k`. This shape is called a nested loop.

The picture below makes three rows one letter at a time. Watch the start of each row turn blue before any letter is taken.

<figure data-figure="letter-by-letter"></figure>

Here are the four rows from before, made with the jump. The blue cells are the same, and nothing is crossed out.

<figure data-figure="jump-to-start"></figure>

**Why it is correct.** The first letter is at `i - 1`, which is the `i`-th letter when we count from 0. Each later letter is one position further, so there are no gaps. The inner loop runs `i` times, so the row has `i` letters. When `n` is 0 the outer loop never runs, and the list stays empty.

**The trap: carrying on from the row above.** It is tempting to keep one position and never move it back. The picture below runs that on `n = 3`, the test `three-rows`.

<figure data-figure="keep-counting"></figure>

Rows 1 and 2 come out right, so a check with `n = 2` misses it. Row 3 gives `DEF` instead of `CDE`.

**Why `n` stops at 13.** The last letter of row `i` is at position `(i - 1) + (i - 1)`. In row 13 that is 24, which is `Y`. Row 14 would end at position 26, one past `Z`.

**Cost.** We write each letter of the answer once. The rows hold `1 + 2 + ... + n` letters, which is `n * (n + 1) / 2`. So the time is O(n^2), and so is the space for the returned rows. That is the same order as the walk, with no wasted steps. The answer itself is that long, so no method can have a better order.
