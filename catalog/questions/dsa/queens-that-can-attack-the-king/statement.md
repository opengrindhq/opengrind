Picture an 8 by 8 chessboard. Rows and columns are numbered from 0 to 7, and a square is written as `[x, y]`.

Several black queens and one white king stand on the board, each on its own square. A queen can move any number of squares along a row, a column or a diagonal. A queen can attack the king directly when nothing stands between the two of them on that line.

Return the squares of the queens that can attack the king directly. The answer may come in any order.

## Constraints

- `1 <= queens.length <= 63`
- `king.length == 2` and `queens[i].length == 2`
- `0 <= x, y < 8` for every square
- All squares are different, and no queen stands on the king's square.
