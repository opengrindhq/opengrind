Build a referee for tic-tac-toe played on a square board with `n` rows and `n` columns. Rows and columns are numbered from 0. Two players, `1` and `2`, take turns placing marks, and each call says which player moved.

A player wins by filling `n` cells in one row, one column, or one of the two long diagonals. Once someone has won, no further moves are made.

Implement the `TicTacToe` class:

- `move(row, col, player)` places a mark for `player` at `(row, col)`. The move is always legal: the cell is empty and the game is still running. It returns:
  - `0` if nobody has won after this move,
  - `1` if player 1 has just won,
  - `2` if player 2 has just won.

## Constraints

- `2 <= n <= 100`
- `player` is `1` or `2`.
- `0 <= row, col < n`
- No cell is given twice.
- At most `n * n` calls to `move`.
