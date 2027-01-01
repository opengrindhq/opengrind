A grid has `m` rows and `n` columns, and every cell holds `0` or `1`. A route starts at the top-left cell and ends at the bottom-right cell. Each step moves one cell right or one cell down. Every cell on the route must hold `1`.

You may flip at most one cell: change a `0` to a `1`, or a `1` to a `0`. You may not flip the top-left cell or the bottom-right cell.

Return `true` if you can leave the grid with no route. Otherwise return `false`. If the grid has no route to begin with, return `true`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 1000`
- `1 <= m * n <= 10^5`
- Every cell holds `0` or `1`.
- The top-left and bottom-right cells both hold `1`. In a grid of one cell, they are the same cell.
