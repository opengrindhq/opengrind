You are given a square grid of non-negative numbers. `grid[i][j]` is the number in row `i` and column `j`, where rows and columns are counted from 0 at the top and at the left.

All cells start white. One move picks any cell `(i, j)` and paints black every cell in column `j` from the top row down to row `i`, including row `i`. You may make any number of moves, in any order.

After the moves, a white cell scores its number when a black cell sits directly to its left or directly to its right. Black cells above or below it do not count. Each white cell scores at most once.

Return the largest total score you can reach.

## Constraints

- `1 <= n <= 100`, and the grid is `n` by `n`: `grid.length == n` and `grid[i].length == n`
- `0 <= grid[i][j] <= 10^9`
