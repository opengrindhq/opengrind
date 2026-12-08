## Try every square

For each top-left corner and each side length, check every cell of that square. If they are all 1, count it, and try the next size up. The check is cheap for small squares, but big squares are rechecked cell by cell again and again. For an m by n grid the time is O(m n min(m,n)^3). The space is O(1). That is far too slow for 300 by 300.

## Count the squares that end at each cell

Let `best[r][c]` be the side of the largest all-1 square whose bottom-right corner is at row `r`, column `c`. A square of side `k` ends at `(r, c)` exactly when `best[r][c]` is at least `k`. So the number of squares ending at that cell is `best[r][c]`, and the answer is the sum over all cells.

To work out `best[r][c]` for a 1-cell, look at the cell above, the cell to its left and the cell diagonally above-left. A square of side `k` ending at `(r, c)` needs a square of side `k - 1` ending at each of those three. So `best[r][c]` is one more than their smallest value. The time is O(m n) and the space is O(m n).

Walk through example 1, `matrix = [[1,1,1],[1,1,1]]`. In row 0 each cell gets `best = 1`, a sum of 3. In row 1, column 0 gets 1. Column 1 gets `1 + min(1, 1, 1) = 2`. Column 2 gets `1 + min(1, 2, 1) = 2`. Row 1 adds 1 + 2 + 2 = 5. The total is 3 + 5 = 8.
