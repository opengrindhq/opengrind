You are given an `n` by `n` grid `board` that holds only 0s and 1s.

In one move, you may exchange the places of two rows, or the places of two columns.

A chessboard is a grid in which no two cells that touch side to side or top to bottom hold the same value. Either value may sit in the top-left corner.

Return the fewest moves needed to turn `board` into a chessboard. If no sequence of moves can do it, return `-1`.

## Constraints

- `n == board.length`
- `n == board[i].length`
- `2 <= n <= 30`
- Each `board[i][j]` is `0` or `1`.
