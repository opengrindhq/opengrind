A 3x3 game of tic-tac-toe is in progress. Each cell of `board` is `X`, `O`, or `_` for empty. X moves next, then the players take turns, and both play perfectly from here on.

The game ends when a player completes a line of three (a row, a column or a diagonal), or when the board is full. Its score is counted for X:

- `1` if X completes a line
- `0` for a draw, a full board with no line
- `-1` if O completes a line

How soon a win comes makes no difference: winning now and winning later both score `1`.

<figure data-figure="question"></figure>

Find X's best move, the one with the highest score X can be sure of. If several moves share it, choose the smallest row, then the smallest column.

Return `[score, row, column]`: that score, and the row and column of the move, counted from 0 at the top left.

## Constraints

- `board` has exactly 3 strings, each exactly 3 characters long.
- Each character is `X`, `O`, or `_` (empty).
- The number of `X` equals the number of `O`.
- At least one cell is empty, and no line of three is already complete.
