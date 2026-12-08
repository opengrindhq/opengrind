You are given a grid of positive whole numbers with `m` rows and `n` columns.

A cornered path is a walk through adjacent cells. It goes straight in one direction, up, down, left or right, then turns once and goes straight in a direction at right angles to the first. A path may also be a single cell or one straight line, which has no turn. It never visits a cell twice.

The product of a path is the product of its cell values. A product ends in one zero for each factor of 10 it has, so it has as many trailing zeros as the smaller of its counts of factor 2 and factor 5.

Return the most trailing zeros that the product of any cornered path in the grid can have.

## Constraints

- `1 <= m, n <= 10^5`
- `1 <= m * n <= 10^5`
- `1 <= grid[i][j] <= 1000`
