You are given an `n` by `n` grid `board` that holds only 0s and 1s.

In one move, you may swap any two rows, or swap any two columns. They don't have to be next to each other.

A chessboard is a grid in which no two cells that touch side to side or top to bottom hold the same value. Either value may sit in the top-left corner.

<figure data-figure="question"></figure>

Return the fewest moves needed to turn `board` into a chessboard. If no moves can do it, return `-1`.

## Constraints

- `n == board.length`
- `n == board[i].length`
- `2 <= n <= 30`
- Each `board[i][j]` is `0` or `1`.
