You are given an `n x n` grid. The number in each cell is that cell's height.

Water rises over the grid. At time `t` it is `t` deep everywhere, and every cell of height `t` or less is open. You can only be in open cells, the start included. From one open cell you can move to another directly above, below, left or right of it. Moving takes no time, and you may wait as long as you like.

You start at the top-left cell `(0, 0)`. Return the least time at which you can reach the bottom-right cell `(n - 1, n - 1)`.

<figure data-figure="question"></figure>

## Constraints

- `n == grid.length`
- `n == grid[i].length`
- `1 <= n <= 50`
- `0 <= grid[i][j] < n^2`
- Each value in `grid` is different.
