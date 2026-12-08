## Add up every block

For each cell, look at the cells in its block that lie inside the grid, and add their values. The block is at most `(2k + 1)` by `(2k + 1)` cells, and there is one for every cell of the grid. That is O(m × n × k²) time and O(1) extra space. It is correct, but neighbouring blocks share almost all of their cells, so the same values are added again and again.

## Running totals along each row

Keep, for each row, the running total of its values. The part of a block in one row is then a single subtraction: the total up to its right edge minus the total up to its left edge. A block spans up to `2k + 1` rows, so each cell needs about `k` subtractions: O(m × n × k) time and O(m × n) space.

## Running totals over the whole grid

Build a table `P` with one extra row and column of zeros, where `P[r][c]` is the sum of every value from the top-left corner down to row `r - 1` and column `c - 1`. A block from rows `r1` to `r2` and columns `c1` to `c2` is then

`P[r2 + 1][c2 + 1] - P[r1][c2 + 1] - P[r2 + 1][c1] + P[r1][c1]`

The first term covers the whole rectangle from the corner, the two subtractions remove the strips above and to the left, and the last term adds back the corner that was removed twice. The block limits are clipped to the grid first, so the rectangle never reaches past the edge.

On the second example, `mat = [[7, 1, 5], [2, 9, 3]]` with `k = 1`, the table's corner entries are `P[1][1] = 7`, `P[2][2] = 19` and `P[2][3] = 27`. For cell `(0, 0)` the block is rows 0 to 1 and columns 0 to 1. With `r1 = 0`, `r2 = 1`, `c1 = 0` and `c2 = 1`, the formula gives `P[2][2] - P[0][2] - P[2][0] + P[0][0] = 19`, which matches the direct sum.

Building the table takes O(m × n) time and space, and each cell then takes constant time: O(m × n) overall.
