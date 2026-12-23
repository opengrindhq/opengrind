## Try every move, recursively

One early change shifts every letter after it, so you can't compare the words place by place. `flaw` and `lawn` differ at every place, yet two changes are enough: remove `f`, then add `n`.

Read both words from the front. If the two first letters are the same, keep that letter and move on in both words. If they differ, one change is needed, and there are three:

- **Remove** the letter of `word1`, and move on in `word1` only.
- **Add** the letter `word2` wants, and move on in `word2` only.
- **Swap** one for the other, and move on in both.

We can't tell which is best, so we try all three. Each leaves the same question on shorter endings of the words. The answer is one change plus the smallest of the three. When one word runs out, each letter left in the other costs one change.

The picture below turns `an` into `nan`. Each box is one call, and each line names the move that made it. Watch for the two orange boxes marked `1, 2`.

<figure data-figure="every-move"></figure>

Every move is tried where the letters differ, and keeping a match never loses, so this is correct. But the same endings are solved again and again. With words of `n` and `m` letters, the time grows up to O(3^(n + m)). The space is O(n + m), for the calls still open.

## Fill a table of prefixes

Only the positions in the two words matter, not the moves that led there. So there are few different questions, and each needs solving once.

Fill in a table of beginnings, also called prefixes. The cell in row `i` and column `j` is the fewest changes from the first `i` letters of `word1` to the first `j` letters of `word2`. Now the move fixes the last letters, `a` and `b`:

- If `a` and `b` are the same, keep the letter. Copy the cell one up and one left.
- If they differ, take the smallest of three cells, plus one. The cell above removes `a`. The cell to the left adds `b`. The cell one up and one left swaps `a` for `b`.

Row 0 is an empty beginning of `word1`, so it counts the letters to add: 0, 1, 2 and so on. Column 0 counts the letters to remove.

The picture below fills the table for `flag` and `lap`, one cell a step. Watch the blue cells: they are the cheapest ways in. Two blue cells mean a tie, and either move will do. A green cell is a match, which costs nothing. The last cell turns green too: it is the answer.

<figure data-figure="table"></figure>

This is dynamic programming, and the count is often called the Levenshtein distance.

### Why each cell is right

When the letters differ, a remove, an add or a swap must fix the end, and we weigh all three. When they match, keeping them never loses. Neighbouring cells differ by at most one, so a side cell plus one change can't beat the free copy.

### The traps

A swap is one change, not a remove and an add. Counting it as two gives 2 for `abc` and `abd`, but the answer is 1.

Leaving row 0 at zero makes added letters free. Then an empty word turns into `abc` for 0 changes, but the answer is 3.

### The cost

There are (n + 1) × (m + 1) cells, and each reads at most three others. That is O(n · m) time and O(n · m) space.

## Keep two rows

Each cell reads the row above it and the cell to its left. So keep only the row above and the row being filled.

The picture below fills the same table a whole row at a time. Watch the crossed-out rows: nothing reads them again.

<figure data-figure="two-rows"></figure>

Start each new row with its first cell, `i`, the letters to remove.

The code also makes the shorter word the columns, swapping the two words if needed. That is safe, because every change can be undone by one change: an add by a remove, and a swap by a swap. So the count is the same in both directions.

The time is still O(n · m). The space is O(min(n, m)), for two rows as long as the shorter word.
