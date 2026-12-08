You are given an `m x n` grid of non-negative whole numbers. The value in cell `(r, c)` is the earliest second at which you may stand on that cell. You can be on the cell at second `t` only when `t >= grid[r][c]`.

You start on the top-left cell at second 0. Every second you must step to a neighbouring cell (up, down, left or right). You can't stay where you are.

Return the earliest second at which you can stand on the bottom-right cell. If you can never get there, return `-1`.

## Constraints

- `2 <= m, n <= 1000`
- `4 <= m * n <= 10^5`
- `0 <= grid[i][j] <= 10^5`
- `grid[0][0] == 0`
