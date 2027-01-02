You have a grid with N rows and M columns. Each cell is free (0) or an obstacle (1). Rows and columns count from 0.

A walk starts on the free cell at row `start_row`, column `start_col`. Each step is one of four letters and moves to a neighboring cell:

- D: one row down
- L: one column left
- R: one column right
- U: one row up

A step can't leave the grid or enter an obstacle. The walk may visit the same cell many times, the start included.

<figure data-figure="question"></figure>

Return the lexicographically smallest string of exactly `k` letters whose walk ends back on the start. Of two strings of equal length, the smaller one has the smaller letter at the first place they differ, and the letters in order are D, L, R, U.

If there is no such walk, return an empty string.

## Constraints

- `1 <= N <= 20` and `1 <= M <= 20`
- each grid value is 0 or 1, and `grid[start_row][start_col]` is 0
- `0 <= start_row < N` and `0 <= start_col < M`
- `1 <= k <= 1000`
