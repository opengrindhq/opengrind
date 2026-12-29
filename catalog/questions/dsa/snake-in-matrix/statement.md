A square grid has `n` rows and `n` columns of cells. The cells are numbered row by row from `0`, so the cell in row `r` and column `c` has the number `r * n + c`. Rows and columns also count from `0`. A snake starts in cell `0`, the top-left cell.

<figure data-figure="question"></figure>

The list `commands` gives the snake's moves in order. Each move is `"UP"`, `"DOWN"`, `"LEFT"` or `"RIGHT"`, and it moves the snake one cell in that direction. Every move stays inside the grid.

Return the number of the cell the snake is in after all of its moves.

## Constraints

- `2 <= n <= 10`
- `1 <= commands.length <= 100`
- Each command is `"UP"`, `"DOWN"`, `"LEFT"` or `"RIGHT"`.
- The snake never leaves the grid.
