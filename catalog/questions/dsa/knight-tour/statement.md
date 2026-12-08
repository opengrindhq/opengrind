A knight stands on a board with `n` rows and `m` columns. Rows are indexed from 0 to `n - 1` and columns from 0 to `m - 1`, so `(i, j)` names the square in row `i`, column `j`.

A knight jump goes from `(r1, c1)` to `(r2, c2)` when the row gap and column gap are 1 and 2 in some order. Every jump has to stay on the board.

The knight begins at `(0, 0)`. Find a sequence of jumps that lands on every square exactly once. Label each square with its place in the sequence: the start is 1, and each later square gets one more than the label of the square the knight jumped from, so the labels run 1, 2, 3, up to `n * m`.

Return the labels as `n` rows of `m` values. Any valid sequence is accepted. If no such sequence starts from `(0, 0)`, return `n` rows of `m` values all equal to -1.

## Constraints

- `1 <= n <= 8`
- `1 <= m <= 8`