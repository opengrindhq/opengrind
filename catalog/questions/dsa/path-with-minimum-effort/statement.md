You are given `heights`, a grid of integers. The cell in row `r` and column `c` has height `heights[r][c]`.

A route starts at the top-left cell and ends at the bottom-right cell. Each step goes up, down, left or right to a neighbouring cell. The size of a step is the absolute difference between the two heights.

The effort of a route is the size of its largest step.

<figure data-figure="question"></figure>

Return the smallest effort any route can have. If the grid has a single cell, the route has no steps and its effort is 0.

## Constraints

- `1 <= rows, columns <= 100`
- `1 <= heights[r][c] <= 10^6`
