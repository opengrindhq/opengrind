You are given an eight by eight board as a grid of characters. `W` is a white stone, `B` is a black stone, and `.` is a free cell. Rows and columns are numbered from 0.

You place a new stone of `color` on the free cell at row `r_move`, column `c_move`. The move is legal when the new stone is one end of a line like this:

- The line runs straight across, down or diagonally, in either direction.
- The other end is a stone of the same color as the new one.
- Between the two ends there is at least one cell, and every cell between holds a stone of the other color.

<figure data-figure="question"></figure>

Return `true` if the move makes at least one such line, and `false` otherwise.

## Constraints

- `board` has 8 rows, and each row has 8 cells.
- Each cell of `board` is `.`, `W` or `B`.
- `0 <= r_move, c_move < 8`
- `board[r_move][c_move]` is `.`
- `color` is `W` or `B`
