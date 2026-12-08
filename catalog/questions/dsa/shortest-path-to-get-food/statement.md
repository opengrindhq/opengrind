A map is a grid with `m` rows and `n` columns. Every cell holds one of four characters:

- `*` marks your start. There is exactly one.
- `#` marks a food cell.
- `O` is an open cell you can walk through.
- `X` is an obstacle you cannot enter.

From a cell you may move up, down, left or right, onto a neighbouring cell that is not an obstacle. You cannot move diagonally.

Return the fewest moves needed to reach any food cell, or `-1` if no food can be reached.

## Constraints

- `1 <= m, n <= 200`
- Every cell is `*`, `#`, `O` or `X`.
- The grid contains exactly one `*`.
