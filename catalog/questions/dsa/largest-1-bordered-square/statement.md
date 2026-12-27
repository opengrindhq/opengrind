You get a `grid` of `0`s and `1`s. Choose a square block of cells that lies inside the grid. The block is bordered when every cell on its edge holds `1`: its top row, its bottom row, its left column and its right column. The cells inside the edge may hold anything. A single cell is a square too, so a lone `1` is bordered.

The picture shows the grid of the first example. Below it are a block that is bordered and one that isn't.

<figure data-figure="question"></figure>

Return the number of cells in the largest bordered square, counting the cells inside its edge. If the grid holds no `1`, return `0`.

## Constraints

- `1 <= grid.length <= 100`
- `1 <= grid[0].length <= 100`
- Every row has `grid[0].length` cells.
- `grid[i][j]` is `0` or `1`.
