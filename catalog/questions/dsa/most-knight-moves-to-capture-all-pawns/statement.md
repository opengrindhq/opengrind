A chessboard has 50 columns and 50 rows. A cell is named by its column `x` and its row `y`, both from `0` to `49`. A knight starts at `(kx, ky)`, and each `[x, y]` in `positions` is the cell of a pawn.

Ada and Ben take turns, and Ada goes first. On a turn, the player picks any pawn still on the board, and the knight captures it. The knight goes from its current cell to that pawn in the fewest knight moves possible, and stays there. It may pass over other pawns on the way without capturing them.

The game ends when no pawns are left. Ada wants the total number of knight moves, over both players' turns, to be as large as possible. Ben wants it to be as small as possible. Return the total when both play their best.

A knight move goes two cells along a row or a column and one cell to the side, and must land on the board.

<figure data-figure="question"></figure>

## Constraints

- `0 <= kx, ky <= 49`
- `1 <= positions.length <= 15`
- `positions[i].length == 2`
- `0 <= positions[i][0], positions[i][1] <= 49`
- All `positions[i]` are different.
- No pawn stands on the knight's starting cell.
