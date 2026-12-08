You get a grid with `n` rows and `m` columns. Each cell holds 1 (open) or 0 (blocked). You also get a source cell `(sx, sy)` and a destination cell `(dx, dy)`, where the first number of each pair is the row and the second is the column.

Find the length of the longest simple path from the source to the destination. A move goes from a cell to one of its four neighbours (up, down, left or right) that is open. A simple path never visits the same cell twice. The length is the number of moves.

Return -1 if no such path exists. That includes the case where the source or the destination is blocked.

## Constraints

- `1 <= n, m <= 12` and `n + m <= 12`, where `n` is the number of rows and `m` the number of columns
- every cell is 0 or 1
- `0 <= sx, dx <= n - 1` and `0 <= sy, dy <= m - 1`
- the source and the destination are different cells
