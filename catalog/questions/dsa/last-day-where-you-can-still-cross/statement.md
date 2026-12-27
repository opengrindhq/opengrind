A grid has `row` rows and `col` columns. Rows are numbered from 1 at the top, and columns from 1 on the left. At the start, on day 0, every cell is dry.

One cell floods each day. `cells[i] = [r, c]` means that the cell in row `r` and column `c` floods on day `i + 1`. It stays flooded from then on. Every cell of the grid appears in `cells` exactly once.

You can cross the grid if there is a walk that starts on any cell of the top row and ends on any cell of the bottom row. Each step goes one cell up, down, left or right, and every cell on the walk must be dry.

Return the last day on which you can still cross, counting that day's flood. If you can't cross even after day 1, return 0.

<figure data-figure="question"></figure>

## Constraints

- `2 <= row` and `2 <= col`
- `row * col <= 2 * 10^4`
- `cells.length == row * col`
- `1 <= cells[i][0] <= row` and `1 <= cells[i][1] <= col`
