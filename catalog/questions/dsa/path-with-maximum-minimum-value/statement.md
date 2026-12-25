A grid has `m` rows and `n` columns. Each cell holds an integer, and values may repeat.

A route starts at the top-left cell and ends at the bottom-right cell. Each step moves up, down, left or right to a neighbouring cell. A route may use a cell more than once.

The score of a route is the smallest value on it. The first and last cells count too.

<figure data-figure="question"></figure>

Return the highest score any route can have. If the grid has a single cell, the score is that cell's value.

## Constraints

- `1 <= m, n <= 100`
- `0 <= grid[i][j] <= 10^9`
