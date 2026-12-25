A grid has two rows and `n` columns. The cell in row `r` and column `c` holds `grid[r][c]` points.

<figure data-figure="question"></figure>

Two robots cross the grid, one after the other. Each starts at the top-left cell and finishes at the bottom-right cell. A robot moves one cell right or one cell down at a time.

- The first robot collects the points of every cell on its route, start and finish included. Those cells then hold 0.
- The second robot then crosses, and collects what is left on its own route. The two routes may share cells.

The first robot picks the route that leaves the second robot as few points as possible. The second robot picks the route that collects as many as it can.

Return the number of points the second robot collects.

## Constraints

- `grid.length == 2`
- `1 <= n <= 5 * 10^4`, where `n` is the length of each row
- `1 <= grid[r][c] <= 10^5`
