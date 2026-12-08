You have a grid `grid` of 0s and 1s with `m` rows, and every row has `n` cells. You may flip any cell, changing a 0 to a 1 or a 1 to a 0. Each flip counts as one.

The goal has two parts. Every row must read the same from left to right as from right to left. Every column must read the same from top to bottom as from bottom to top. Also, the total number of 1s in the grid must be a multiple of 4.

Return the fewest flips that reach the goal.

## Constraints

- `1 <= m * n <= 2 * 10^5`
- `m == grid.length`
- `n == grid[i].length`
- `0 <= grid[i][j] <= 1`
