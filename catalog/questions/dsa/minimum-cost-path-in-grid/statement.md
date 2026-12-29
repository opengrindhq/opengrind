You are given `grid`, a list of rows. `grid[r][c]` is the cost of the cell in row `r` and column `c`, an integer that is never negative.

You start in the top-left cell and must reach the bottom-right cell. Each move goes up, down, left or right to a neighbouring cell, never outside the grid.

A path pays the cost of every cell it visits, including the start and the end. The picture shows one path through the first example and what it costs.

<figure data-figure="question"></figure>

Return the least total cost of any path from the top-left cell to the bottom-right cell. If the grid is a single cell, that is the cell's own cost.

## Constraints

- `grid` has `rows` rows, and every row has `cols` cells
- `1 <= rows <= 300`
- `1 <= cols <= 300`
- `0 <= grid[r][c] <= 1000`
