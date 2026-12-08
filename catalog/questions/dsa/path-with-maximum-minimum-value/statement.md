A grid has `m` rows and `n` columns. Every cell holds a whole number.

A route starts at the top-left cell and ends at the bottom-right cell. Each step moves to a neighbouring cell up, down, left or right. A route may pass back over cells it has already visited.

The score of a route is the smallest value among the cells it visits, including both end cells.

Return the highest score that any route can reach.

## Constraints

- `1 <= m, n <= 100`
- `0 <= grid[i][j] <= 10^9`
