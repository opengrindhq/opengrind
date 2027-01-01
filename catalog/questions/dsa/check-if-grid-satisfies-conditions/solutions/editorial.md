## Compare every pair of cells in each column

The two rules pull in different directions: one wants equal cells, the other wants different ones. So take them one at a time.

If each cell equals the one below it, the whole column holds a single value. The plainest way to test that is to compare every two cells in the column. For the other rule, compare each cell with the one to its right.

The picture below does this on the first example, one column at a time. Watch the orange pairs in the lists under the grid.

<figure data-figure="every-pair"></figure>

It is correct, because both rules are tested for every cell. But the orange pairs are wasted. If the top cell equals the middle one, and the middle equals the bottom, then the top must equal the bottom.

A column of `m` cells has m × (m − 1) / 2 pairs, so the time is O(m² n). It stores only a few positions and values, so the space is O(1).

## Check each cell against its neighbours

The rules themselves only mention two cells: the one directly below and the one directly to the right. So each cell needs at most two comparisons. The column takes care of itself, because equality passes down from one cell to the next.

The picture below walks the same grid, row by row. Watch the edges. The last column skips the right-hand rule, and the bottom row skips the rule about the cell below.

<figure data-figure="walk"></figure>

Each cell skips only the neighbour it doesn't have. It still checks the other one. A loop that stops one row and one column early, to stay inside the grid, loses those checks.

The next picture shows why the last column still matters. In the middle row, its 1 has nothing to the right, but the 2 below it breaks a rule.

<figure data-figure="column-breaks"></figure>

A row of `n` cells has n − 1 side-by-side pairs. It is easy to stop one short, as the wrong loop below does on a single row.

<figure data-figure="one-pair-short"></figure>

### Why it's correct

Take any two cells that touch. Either one is above the other, or one is to the left of the other. The upper or left cell makes that comparison when its turn comes, so every pair is checked exactly once.

If a pair breaks its rule, `false` is right at once. If none does, both rules hold for every cell, and `true` is right.

### Neighbours, not the whole row

The right-hand rule compares a cell with the next one only. The row 3, 5, 3 is fine, because the two 3s don't touch. Asking for a row with no repeats rejects the first example, which should pass.

### Cost

There are m × n cells, with at most two comparisons each, so the time is O(m n). On the largest grid, 10 by 10, a valid grid takes 90 comparisons downwards and 90 to the right. Comparing every pair in each column takes 450 downwards. Only the cell and its neighbours are held, so the extra space is O(1).
