You get an `m x n` grid of integers. You start in the top-left cell and must reach the bottom-right cell. Each move takes you one cell right or one cell down.

Multiplying together every number on a path, both end cells included, gives that path's product.

Look at the product of every path. Return the largest one, taken modulo `10^9 + 7`. Apply the modulo only after the largest product is found. If even the largest product is negative, return `-1`.

## Constraints

- `1 <= m, n <= 15`, where `m` is the number of rows and `n` is the number of columns
- `-4 <= grid[i][j] <= 4`
