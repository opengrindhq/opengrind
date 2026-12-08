A climber stands on a grid with `rows` rows and `cols` columns. Row 0 is the top row and column 0 is the leftmost column. Each cell is free, written `.`, or blocked, written `#`.

The climber starts at the cell (`start_row`, `start_col`) and wants to reach the cell (`end_row`, `end_col`). Both are free cells.

The climber has a climbing ability `k`, and can move in two ways:

- Step to a free cell directly above, below, left or right. Steps cost nothing.
- Jump straight up by `d` cells, where `1 <= d <= k`. The cell landed on must be free. The cells passed over can be free or blocked, so the climber can jump over `#` cells. Jumps never go down or sideways.

Return the smallest `k` that lets the climber reach the end cell, or -1 if no `k` does. If the start and the end are the same cell, return 0.

## Constraints

- `1 <= rows <= 60` and `1 <= cols <= 60`, where `rows` and `cols` are the grid's height and width.
- The start and the end are free cells inside the grid.
