You are given a grid of `m` rows and `n` columns. Each cell holds one character:

- `*` is where you start. There is exactly one.
- `#` is food. There may be several food cells, or none.
- `O` is an open cell.
- `X` is an obstacle. You cannot enter it.

Each move takes you one cell up, down, left or right. You cannot move diagonally or leave the grid.

<figure data-figure="question"></figure>

Return the fewest moves from the start to any food cell. If you can't reach any food, return `-1`.

## Constraints

- `m == grid.length`
- `n == grid[i].length`
- `1 <= m, n <= 200`
- `grid[i][j]` is `*`, `#`, `O` or `X`.
- The grid holds exactly one `*`.
