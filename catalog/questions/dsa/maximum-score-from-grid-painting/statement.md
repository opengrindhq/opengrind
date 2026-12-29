You are given a square grid of non-negative integers. `grid[i][j]` is the number in row `i` and column `j`, counted from 0 at the top left.

Every cell starts white. In one move you pick a cell `(i, j)` and paint column `j` black from the top row down to row `i`, including row `i`. You may make any number of moves, or none.

After the moves, a white cell scores its number if the cell directly to its left or directly to its right is black. It scores once, even if both are black. Black cells above or below don't count.

Return the largest total score you can reach.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 100`, where the grid is `n` by `n`: `grid.length == n` and `grid[i].length == n`
- `0 <= grid[i][j] <= 10^9`
