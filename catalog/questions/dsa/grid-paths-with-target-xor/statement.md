You are given a grid of whole numbers with `m` rows and `n` columns, and a whole number `k`.

Count the paths from the top-left cell to the bottom-right cell. Each move goes one cell to the right or one cell down, so a path never visits a cell twice. The value of a path is the XOR of every number on it, including the first and the last cell. XOR is the bitwise exclusive-or operation.

Return how many paths have a value equal to `k`. The answer can be very large, so return it modulo `10^9 + 7`.

## Constraints

- `1 <= m <= 300`
- `1 <= n <= 300`
- `0 <= grid[r][c] < 16`
- `0 <= k < 16`
