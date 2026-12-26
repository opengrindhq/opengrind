You are given an `m x n` grid of whole numbers. The number in a cell is the second it opens. You can be on cell `(r, c)` at second `t` only if `t >= grid[r][c]`. Once open, a cell stays open.

You start on the top-left cell `(0, 0)` at second 0. Every second you must move to the cell directly above, below, left or right. You can't stay where you are, but you can go back to cells you have already been on.

Return the earliest second at which you can be on the bottom-right cell `(m - 1, n - 1)`. If you can never get there, return `-1`.

<figure data-figure="question"></figure>

## Constraints

- `2 <= m, n <= 1000`
- `4 <= m * n <= 10^5`
- `0 <= grid[r][c] <= 10^5`
- `grid[0][0] == 0`
