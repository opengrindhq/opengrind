A chessboard has 50 columns and 50 rows. A cell is named by its column `x` and its row `y`, both from `0` to `49`. A knight stands on one cell and pawns stand on other cells. You get the knight's cell as `kx` and `ky`, and `positions`, where each `[x, y]` is a pawn's cell.

Two players, Ada and Ben, take turns, and Ada goes first. On a turn, the player picks any pawn still on the board and captures it. The knight moves to that pawn by the fewest knight moves possible from the knight's current cell. The knight may pass over other pawns without taking them. Only the picked pawn is removed.

The game ends when no pawns are left. Ada wants the total number of knight moves made by both players to be as large as possible. Ben wants that total to be as small as possible. Return the total that Ada can secure when both players play their best.

## Constraints

- `0 <= kx, ky <= 49`
- `1 <= positions.length <= 15`
- `positions[i].length == 2`
- `0 <= positions[i][0], positions[i][1] <= 49`
- All `positions[i]` are different.
- No pawn stands on the knight's starting cell.
