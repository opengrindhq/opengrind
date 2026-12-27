A chessboard has 8 rows and 8 columns, each numbered from 0 to 7. The square `[x, y]` is in row `x`, column `y`.

One white king and one or more black queens stand on the board, each on its own square. A queen moves any number of squares along a row, a column or a diagonal. It can attack the king when the king is on such a line and no other queen stands between them.

<figure data-figure="question"></figure>

You get the queens' squares in `queens` and the king's square in `king`. Return the squares of the queens that can attack the king, in any order. If none can, return an empty list.

## Constraints

- `1 <= queens.length <= 63`
- `king.length == 2` and `queens[i].length == 2`
- `0 <= x, y < 8` for every square
- All squares are different, and no queen stands on the king's square.
