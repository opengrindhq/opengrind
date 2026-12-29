A chessboard has rows and columns numbered from 1 to 8. Three pieces stand on it: a white rook, a white bishop and a black queen.

- The rook is on row `a`, column `b`.
- The bishop is on row `c`, column `d`.
- The queen is on row `e`, column `f`.

Only the white pieces move, one piece at a time. The queen stays where she is.

- The rook moves any number of squares along its row or column.
- The bishop moves any number of squares along a diagonal.
- Neither can jump over another piece.

A white piece captures the queen by moving onto her square. That counts as a move.

<figure data-figure="question"></figure>

Return the fewest moves the white pieces need to capture the queen.

## Constraints

- `1 <= a, b, c, d, e, f <= 8`
- No two of the three pieces share a square.
