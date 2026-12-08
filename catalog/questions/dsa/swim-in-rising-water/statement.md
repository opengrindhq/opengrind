You are given an `n x n` grid of whole numbers. The number in cell `(r, c)` is that cell's height.

Water rises over time: at time `t` the water everywhere is `t` deep. You can move from one cell to a side-by-side neighbour (up, down, left or right) at time `t` only when both cells have a height of `t` or less. Moving inside the grid takes no time, and you may wait as long as you like.

You start at the top-left cell `(0, 0)`. Return the least time at which you can reach the bottom-right cell `(n - 1, n - 1)`.

## Constraints

- `n == grid.length`
- `n == grid[i].length`
- `1 <= n <= 50`
- `0 <= grid[i][j] < n^2`
- Each value in `grid` is different.
