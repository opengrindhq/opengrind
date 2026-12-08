A chessboard has rows and columns numbered from 1 to 8. Three pieces stand on it: a white rook, a white bishop and a black queen.

The rook is on row `a`, column `b`. The bishop is on row `c`, column `d`. The queen is on row `e`, column `f`.

Only the white pieces move. The queen stays where she is. A white piece captures her by moving onto her square, and that move counts as one move. A rook moves any distance along its row or column. A bishop moves any distance along a diagonal. Neither piece can jump over another piece, and the other white piece and the queen both count as pieces.

Return the fewest moves the white pieces need to capture the queen.

## Constraints

- `1 <= a, b, c, d, e, f <= 8`
- No two of the three pieces share a square.
