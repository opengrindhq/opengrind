## Fill cells with what fits

Many matrices meet the totals, so we only need one. Visit the cells in order, row by row. Each cell can hold at most the smaller of two numbers: what its row still needs, and what its column still needs. Put that amount in the cell, then take it off both numbers.

Why does this always work? After a cell is filled, either its row or its column is complete, because the cell took the smaller amount. A complete row or column never needs another cell. Both sides of the problem start with the same total, and each fill takes the same amount from a row and a column, so the remaining row total and the remaining column total always match. When the last cell is filled, every row and column has reached its total.

On the example `row_sum = [4, 2]` and `col_sum = [3, 3]`:

| Cell | Row needs | Column needs | Put | Row left | Column left |
|---|---|---|---|---|---|
| (0, 0) | 4 | 3 | 3 | 1 | 0 |
| (0, 1) | 1 | 3 | 1 | 0 | 2 |
| (1, 0) | 2 | 0 | 0 | 2 | 0 |
| (1, 1) | 2 | 2 | 2 | 0 | 0 |

The result is `[[3, 1], [0, 2]]`.

The grid has R × C cells, and each one is visited once, so the time is O(R × C). The grid itself takes O(R × C) space.
