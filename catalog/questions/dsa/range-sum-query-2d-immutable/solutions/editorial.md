## Add up the cells on every query

The constructor just keeps the grid. Each query adds up every cell in its rectangle. This is simple and correct, but a rectangle of 200 by 200 cells costs 40,000 additions, and 10,000 such queries cost 400 million. Time is O(m · n) per query, and the extra space is the grid itself.

## Precompute running totals from the top-left corner

Build a table `sums` one row and one column larger than the grid. `sums[r][c]` holds the total of every cell above row `r` and left of column `c`. The extra row and column are zeros, so the top and left edges need no special case. Each entry follows from three entries already filled: add the cell, add the entry above, add the entry to the left, and take away the corner counted twice.

A query asks for the rectangle from `(row1, col1)` to `(row2, col2)`. Take the total up to the bottom-right corner, subtract the strip above the rectangle and the strip to its left, and add back the top-left corner, which the two strips both removed.

Walk through the 3 by 4 grid from example one. The table entries that matter are:

| Entry | Meaning | Value |
|---|---|---|
| `sums[3][4]` | every cell | 78 |
| `sums[1][4]` | row 0 | 10 |
| `sums[3][2]` | columns 0 and 1 | 33 |
| `sums[1][2]` | row 0, columns 0 and 1 | 3 |

For the query from `(1, 2)` to `(2, 3)`: 78 − 10 − 33 + 3 = 38.

Building the table takes O(m · n) time and space, once. Each query takes four lookups and a few additions, so each query is O(1).
