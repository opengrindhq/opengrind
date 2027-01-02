You are given a grid with `N` rows and `M` columns. `grid[r][c]` is 1 when the cell in row `r` and column `c` is a wall, and 0 when it is open. Rows and columns are numbered from 0. The top-left cell is always open.

A route starts in the top-left cell and ends in the bottom-right cell. Each step moves one cell right or one cell down. A route never enters a wall.

Write a route as the list of cells it passes through, in order, including the first and the last. Each cell is a `[row, column]` pair.

To compare two routes, find the first position where their cells differ. The route with the smaller cell there comes first. A cell is smaller when its row is smaller, or when the rows are equal and its column is smaller.

<figure data-figure="question"></figure>

Return the route that comes first. If there is no route, return `[[-1, -1]]`. The bottom-right cell may itself be a wall, and then there is no route.

## Constraints

- `1 <= N, M <= 400`
- Each `grid[r][c]` is 0 or 1
- `grid[0][0]` is 0
