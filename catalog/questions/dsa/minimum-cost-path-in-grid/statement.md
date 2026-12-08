You are given a grid with `rows` rows and `cols` columns, where each cell holds a non-negative integer cost. The grid is a list of rows, so `grid[r][c]` is the cost of the cell in row `r` and column `c`.

You start in the top-left cell and must reach the bottom-right cell. From any cell you may move up, down, left or right to a neighbouring cell, but never outside the grid. A path pays the cost of every cell it visits, including the start and the end.

Return the least total cost of any path from the top-left cell to the bottom-right cell.

## Constraints

- `1 <= rows <= 300`
- `1 <= cols <= 300`
- `0 <= grid[r][c] <= 1000`
