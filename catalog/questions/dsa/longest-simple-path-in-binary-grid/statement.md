You are given a grid with `n` rows and `m` columns. Each cell is `1` (open) or `0` (blocked). You are also given a source cell `(sx, sy)` and a destination cell `(dx, dy)`. The first number of each pair is the row and the second is the column, both counted from 0.

A move goes from a cell to an open cell directly above, below, left or right of it. A simple path visits no cell twice. It starts on the source and ends on the destination.

Return the number of moves in the longest simple path. If there is none, return `-1`. That includes the case where the source or the destination is blocked.

<figure data-figure="question"></figure>

## Constraints

- `n >= 1`, `m >= 1` and `n + m <= 12`
- each cell is `0` or `1`
- `0 <= sx, dx < n`
- `0 <= sy, dy < m`
- the source and the destination are different cells
