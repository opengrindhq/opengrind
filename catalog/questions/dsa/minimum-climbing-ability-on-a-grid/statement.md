A climber stands on a grid of cells. Row 0 is the top row and column 0 is the leftmost column. Each cell is free, written `.`, or blocked, written `#`.

The climber starts at the cell (`start_row`, `start_col`) and wants to reach the cell (`end_row`, `end_col`). They can make any number of moves, of two kinds:

- **Step** to a free cell directly above, below, left or right.
- **Jump** straight up by `d` cells, where `1 <= d <= k`. The cell landed on must be free. The cells passed over can be free or blocked. Jumps never go down or sideways.

The integer `k`, 0 or more, is the climber's ability. With `k = 0` they can only step.

The picture shows the grid of the fourth example.

<figure data-figure="question"></figure>

Return the smallest `k` that lets the climber reach the end cell, or -1 if no `k` does. If the start and the end are the same cell, return 0.

## Constraints

- `1 <= rows <= 60` and `1 <= cols <= 60`, where `rows` and `cols` are the grid's height and width.
- The start and the end are free cells inside the grid.
