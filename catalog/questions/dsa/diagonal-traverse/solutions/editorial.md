## Sort every cell by its diagonal and direction

Give each cell a key. The first part is its diagonal number, which is its row plus its column. The second part orders cells inside that diagonal: use the row on odd diagonals, and the negated row on even ones, so that even diagonals are read from the bottom up. Sort all the cells by that key and read out their values.

This is correct and simple to write. Sorting `m * n` cells costs O(mn log(mn)) time and O(mn) space. It is fast enough for this task, but it does more work than the order needs.

## Walk each diagonal once in its own direction

The cells of diagonal `d` are the cells with row plus column equal to `d`. Their rows run over one unbroken range. The top of the range is `max(0, d - (n - 1))` and the bottom is `min(m - 1, d)`, so the matrix's edges clip the diagonal at both ends.

For each `d` from `0` to `m + n - 2`, take that range. On an odd diagonal, read rows from the top up to the bottom. On an even diagonal, read rows from the bottom up to the top. Each read is `mat[row][d - row]`.

On the first example, `mat = [[1, 4, 7], [2, 5, 8]]` has `m = 2` and `n = 3`:

| d | Rows read | Cells read | Values |
|---|---|---|---|
| 0 | 0 | (0,0) | 1 |
| 1 (odd) | 0 to 1 | (0,1), (1,0) | 4, 2 |
| 2 (even) | 1 down to 0 | (1,1), (0,2) | 5, 7 |
| 3 (odd) | 1 | (1,2) | 8 |

The answer is `[1, 4, 2, 5, 7, 8]`.

Every cell is read once, so this is O(mn) time, and it uses only the output list.
