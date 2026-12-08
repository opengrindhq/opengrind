Picture a grid with `rows` rows and `cols` columns. Rows are numbered from the top and columns from the left, both starting at 0.

You stand on the cell in row `r_start` and column `c_start`, facing east. From there you walk a clockwise spiral, one cell at a time: one step east, a turn to the right, one step south, a turn to the right, two steps west, a turn to the right, two steps north, and so on. Each pair of legs is longer by one step than the pair before it.

The walk does not stop at the grid's edge. Steps that land outside the grid still count as steps, and the walk may come back into the grid later. Every cell of the grid is reached eventually.

Return every cell of the grid as a `[row, column]` pair, in the order the walk first reaches it. The starting cell comes first. Stop once all `rows * cols` cells have been reached.

## Constraints

- `1 <= rows, cols <= 100`
- `0 <= r_start < rows`
- `0 <= c_start < cols`
