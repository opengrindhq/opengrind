## Copy each cell to its flipped position

The transpose swaps the row and the column of every cell. A cell at row `i`, column `j` of an `m` by `n` grid moves to row `j`, column `i` of an `n` by `m` grid. So make an empty grid with `n` rows and `m` columns, and copy every cell across.

Walk through `[[1, 0, -1], [0, 2, 3]]`, which has 2 rows and 3 columns:

| Original cell | Value | New position |
|---|---|---|
| row 0, column 0 | 1 | row 0, column 0 |
| row 0, column 1 | 0 | row 1, column 0 |
| row 0, column 2 | -1 | row 2, column 0 |
| row 1, column 0 | 0 | row 0, column 1 |
| row 1, column 1 | 2 | row 1, column 1 |
| row 1, column 2 | 3 | row 2, column 1 |

The new grid is `[[1, 0], [0, 2], [-1, 3]]`, with 3 rows and 2 columns.

Every cell is copied once, so the time is O(m * n). The new grid holds the same number of cells, so the space is O(m * n) as well.
