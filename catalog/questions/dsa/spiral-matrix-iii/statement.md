A grid has `rows` rows and `cols` columns, both numbered from 0. Rows are numbered from the top, columns from the left.

You start on the cell in row `r_start` and column `c_start`, which is always inside the grid. From there you walk a clockwise spiral, one cell at a time: one step east, one south, two west, two north, three east, three south, and so on.

The walk doesn't stop at the grid's edge. It goes on outside the grid, and may come back in later. Every cell of the grid is reached in the end.

Return every cell of the grid as a `[row, column]` pair, in the order the walk reaches it. The starting cell comes first.

The picture below shows the second example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= rows, cols <= 100`
- `0 <= r_start < rows`
- `0 <= c_start < cols`
