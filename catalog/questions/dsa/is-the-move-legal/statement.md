An eight by eight board is given as a grid of one-character cells. A cell is free when it holds `.`. A white stone is `W` and a black stone is `B`.

You place a stone of `color` on the free cell at row `r_move`, column `c_move`. The move is legal when the new stone becomes one end of a straight line that runs across, down, or diagonally. The line has the new stone's color at both ends, and one or more stones of the other color between them. No cell on the line may be free.

Return `true` if the move is legal, and `false` otherwise.

## Constraints

- `board` has 8 rows, and each row has 8 cells.
- Each cell of `board` is `.`, `W` or `B`.
- `0 <= r_move, c_move < 8`
- `board[r_move][c_move]` is `.`
- `color` is `W` or `B`
