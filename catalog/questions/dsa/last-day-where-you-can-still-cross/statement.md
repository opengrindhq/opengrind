A grid has `row` rows and `col` columns. At the start every cell is dry. Rows are numbered from 1 at the top to `row` at the bottom, and columns from 1 on the left to `col` on the right.

Cells flood one per day. `cells[i] = [r, c]` means the cell in row `r` and column `c` floods on day `i + 1`, and it stays flooded from then on. Every cell of the grid appears in `cells` exactly once.

A walk crosses the grid when it starts on a dry cell in the top row, ends on a dry cell in the bottom row, and moves one step at a time, up, down, left or right, through dry cells only.

Return the last day on which a crossing still exists, where day 0 means that no cell has flooded yet. A crossing always exists on day 0.

## Constraints

- `2 <= row` and `2 <= col`
- `row * col <= 2 * 10^4`
- `cells.length == row * col`
- `1 <= cells[i][0] <= row` and `1 <= cells[i][1] <= col`
