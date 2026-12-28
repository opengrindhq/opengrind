A grid holds integers, and some can be negative. You start in the top-left cell and must reach the bottom-right cell. Each move goes one cell right or one cell down.

A path's product is all the numbers in its cells multiplied together, counting both the start and the finish. Find the largest product of any path.

If the largest product is negative, return `-1`. Otherwise return it modulo `10^9 + 7`. Apply the modulo only once, to the largest product itself. A largest product of zero is not negative, so return `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 15`, where `m` is the number of rows and `n` is the number of columns
- `-4 <= grid[i][j] <= 4`
