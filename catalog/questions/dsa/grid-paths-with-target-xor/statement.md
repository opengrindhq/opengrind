You are given a grid of whole numbers with `m` rows and `n` columns, and a whole number `k`.

A path starts at the top-left cell and ends at the bottom-right cell. Each move goes one cell right or one cell down. The value of a path is the XOR of every number on it, including the first and the last cell. XOR compares numbers in binary: a digit of the result is 1 when exactly one of the two numbers has a 1 there.

<figure data-figure="question"></figure>

Count the paths whose value equals `k`. The count can be very large, so return it modulo `10^9 + 7`.

## Constraints

- `1 <= m, n <= 300`
- `0 <= grid[i][j] < 16`
- `0 <= k < 16`
