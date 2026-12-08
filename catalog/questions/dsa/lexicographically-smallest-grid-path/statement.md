You are given an `N` by `M` table of cells. Rows run from 0 to `N - 1` and columns from 0 to `M - 1`. `grid[r][c]` is 1 when the cell in row `r` and column `c` is walled off, and 0 when it is open. The top-left cell is always open.

A route must start in the top-left cell and finish in the bottom-right cell. Each step moves one cell to the east or one cell to the south, and a route may never enter a walled cell.

Write a route as the list of cells it passes through, in order from start to finish, with each cell given as a `[row, column]` pair. Compare two routes cell by cell. A cell is smaller than another when its row is smaller, or when the rows match and its column is smaller. At the first position where two routes differ, the route with the smaller cell comes first.

Return the route that comes first. If no route exists, return `[[-1, -1]]`.

## Constraints

- `1 <= N, M <= 400`
- Each `grid[r][c]` is 0 or 1
- `grid[0][0]` is 0
