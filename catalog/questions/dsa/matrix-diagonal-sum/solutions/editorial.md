## Check every cell

Visit each cell `(r, c)`. It lies on the first diagonal when `r == c`, and on the second when `r + c == n - 1`. Add it when either holds. A cell that passes both tests is still added once, because each cell is visited once. This takes O(n²) time and O(1) space. At the limit that is 10,000 cells, which is quick, so it is a fine first answer.

## Walk both diagonals

Row `i` holds one cell on the first diagonal, column `i`, and one on the second, column `n - 1 - i`. Add both for every row. Those are the only cells that count.

The two cells in a row are the same cell only when `i == n - 1 - i`. That happens once, in the middle row of an odd-sized grid. That cell was added twice, so subtract it once at the end. O(n) time, O(1) space.

On the second example, `mat = [[3, 0, 1], [0, 5, 0], [2, 0, 7]]` with `n = 3`:

| Row `i` | `mat[i][i]` | `mat[i][n-1-i]` | Added |
|---|---|---|---|
| 0 | 3 | 1 | 4 |
| 1 | 5 | 5 | 10 |
| 2 | 7 | 2 | 9 |

The rows add to 4 + 10 + 9 = 23. The middle cell, 5, was counted twice, so subtract it: 23 − 5 = 18.
