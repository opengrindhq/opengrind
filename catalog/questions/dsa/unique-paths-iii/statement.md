You are given a grid of integers with `m` rows and `n` columns. Each cell holds one of four values:

- `1` is the start. There is exactly one.
- `2` is the finish. There is exactly one.
- `0` is an empty cell.
- `-1` is a blocked cell. A walk can't enter it.

A walk begins on the start and ends on the finish. Each move goes to the cell directly above, below, left or right, never diagonal and never off the grid. The walk must visit every cell that is not blocked exactly once, counting the start and the finish.

Return the number of different walks that do this. If there are none, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 20`
- `1 <= m * n <= 20`
- each cell is `-1`, `0`, `1` or `2`
- there is exactly one start cell and exactly one finish cell
