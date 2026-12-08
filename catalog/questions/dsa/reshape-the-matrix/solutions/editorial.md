## Walk the cells once, placing each in the new grid

First count the cells. The original has `m * n` and the new grid must have `r * c`. If those differ, the reshape is impossible, so return the original.

Otherwise, number the original cells in reading order, from 0 to `m * n - 1`. Cell number `k` sits at row `k // n` and column `k % n` of the original. In the new grid, the same cell goes to row `k // c` and column `k % c`. Copy each cell across.

Walk through `mat = [[1, 2], [3, 4], [5, 6]]` with `r = 2` and `c = 3`. There are six cells on each side:

| Number k | Original cell | Value | New position |
|---|---|---|---|
| 0 | row 0, column 0 | 1 | row 0, column 0 |
| 1 | row 0, column 1 | 2 | row 0, column 1 |
| 2 | row 1, column 0 | 3 | row 0, column 2 |
| 3 | row 1, column 1 | 4 | row 1, column 0 |
| 4 | row 2, column 0 | 5 | row 1, column 1 |
| 5 | row 2, column 1 | 6 | row 1, column 2 |

The new grid is `[[1, 2, 3], [4, 5, 6]]`.

The loop visits each cell once, so the time is O(m * n). The new grid takes O(r * c) space.
