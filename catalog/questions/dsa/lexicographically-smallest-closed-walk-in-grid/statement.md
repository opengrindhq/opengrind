You have a grid with N rows and M columns. Each cell is free (0) or an obstacle (1). Rows and columns count from 0.

A walker starts on the free cell at row `start_row`, column `start_col`. Each step is one of four letters, and moves the walker to a neighboring cell:

- D: one row down
- L: one column left
- R: one column right
- U: one row up

A step can't leave the grid or enter an obstacle. The walker may pass over the same cell many times.

Return the lexicographically smallest string of exactly `k` letters that describes a walk of `k` steps from the start that ends back on the start. Letters compare by ASCII code, which puts D first, then L, then R, then U. If no such walk exists, return an empty string.

## Constraints

- `1 <= N <= 20` and `1 <= M <= 20`
- each grid value is 0 or 1, and `grid[start_row][start_col]` is 0
- `0 <= start_row < N` and `0 <= start_col < M`
- `1 <= k <= 1000`
