A 3x3 tic-tac-toe game is in progress. Each cell is `X`, `O`, or `_` for empty. It is X's turn, and both players play perfectly from here on.

Play goes on until someone completes a line of three (a row, a column or a diagonal), or the board fills up. Scores are from X's side: a win for X is 1, a draw is 0, and a win for O is -1.

Choose the move for X that gives the best score. Return the score X can force, and that move's row and column, counted from 0 at the top left. If several moves give the best score, prefer the smallest row, then the smallest column.

Return `[score, row, column]`.

## Constraints

- `board` has exactly 3 strings, each exactly 3 characters long.
- Each character is `X`, `O`, or `_` (empty).
- The number of `X` equals the number of `O`.
- At least one cell is empty, and no line of three is already complete.
