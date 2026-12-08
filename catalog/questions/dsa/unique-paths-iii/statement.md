You are given a grid of integers with `m` rows and `n` columns. Each cell holds one of these values:

- `1`: the start. There is exactly one start cell.
- `2`: the finish. There is exactly one finish cell.
- `0`: an empty cell that a walk may enter.
- `-1`: a blocked cell that no walk may enter.

A walk moves one cell at a time to a neighbouring cell, either up, down, left or right. It begins on the start cell and ends on the finish cell. Every cell that is not blocked must be visited exactly once by the walk, and the finish cell is the last one it reaches.

Return the number of walks that satisfy these rules.

## Constraints

- `1 <= m, n <= 20`
- `1 <= m * n <= 20`
- each cell is `-1`, `0`, `1` or `2`
- there is exactly one start cell and exactly one finish cell
