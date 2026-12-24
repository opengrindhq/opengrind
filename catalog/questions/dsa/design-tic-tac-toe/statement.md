Build a referee for tic-tac-toe on a square board with `n` rows and `n` columns, both numbered from 0. The players are `1` and `2`.

A player wins by holding all `n` cells of one row, one column, or one of the two diagonals that run from corner to corner.

Implement the class `TicTacToe`:

- `TicTacToe(n)` starts with an empty board.
- `move(row, col, player)` puts `player`'s mark at `(row, col)`. It returns `player` if this move wins the game, and `0` if nobody has won yet.

Every move is legal: the cell is empty, and nobody has won before it. Either player may start, and the same player may move twice in a row.

The picture shows the first example's board after its last move.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 100`
- `0 <= row, col < n`
- `player` is `1` or `2`.
- There are at most `n * n` calls to `move`.
