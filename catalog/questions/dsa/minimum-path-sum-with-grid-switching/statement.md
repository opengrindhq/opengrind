You have two grids, `grid1` and `grid2`, of the same size. Each cell holds what it costs to step onto it.

A path starts at the top-left cell of `grid1` and pays for that cell. Each move goes one cell right or one cell down in the grid you are in, and pays the new cell's cost in that grid.

While standing on a cell, you may switch to the same cell of the other grid. A switch costs `switch_cost`, and you do not pay for the cell again. You may switch any number of times, on any cell.

The path ends at the bottom-right cell of either grid. Return the smallest total cost of any such path.

<figure data-figure="question"></figure>

## Constraints

- `1 <= rows, cols <= 200`
- `grid1` and `grid2` have the same size
- `0 <= grid1[r][c], grid2[r][c] <= 10^4`
- `0 <= switch_cost <= 10^4`
