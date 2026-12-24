A grid holds integers, none of them negative. You start in the top-left cell and must reach the bottom-right cell. Each move goes one cell right or one cell down.

A route's total is the sum of the values in its cells, counting both the start and the finish. Return the smallest total of any route. In a grid of one cell, that is the cell's own value.

<figure data-figure="question"></figure>

## Constraints

- `1 <= rows <= 200`
- `1 <= cols <= 200`
- `0 <= grid[r][c] <= 200`
