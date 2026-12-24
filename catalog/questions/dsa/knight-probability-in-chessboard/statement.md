A knight stands on an `n` by `n` chessboard, on the square at `row` and `column`. Rows and columns count from 0, so the top-left square is `(0, 0)`.

The knight makes `k` jumps, one after another. A jump goes two squares in one direction, then one square to the side, so there are always eight to pick from. The knight picks one of the eight at random, each with the same chance, even if that jump leaves the board.

<figure data-figure="question"></figure>

Once the knight is off the board, it is gone and never comes back.

Return the probability that the knight is still on the board after `k` jumps. An answer within `0.00001` of the exact one is accepted.

## Constraints

- `1 <= n <= 25`
- `0 <= k <= 100`
- `0 <= row, column <= n - 1`
