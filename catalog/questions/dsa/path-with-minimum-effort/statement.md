You are given `heights`, a grid with some rows and some columns. The cell in row `r` and column `c` has height `heights[r][c]`.

You start in the top-left cell and want to reach the bottom-right cell. Each move goes up, down, left or right into a neighbouring cell that is inside the grid.

The effort of a route is the largest absolute difference in height between any two neighbouring cells that the route steps between. A route that makes no step, because the grid has a single cell, has effort 0.

Report the least effort that any walk running from the top-left corner to the bottom-right corner can achieve.

## Constraints

- `1 <= rows, columns <= 100`
- `1 <= heights[r][c] <= 10^6`
