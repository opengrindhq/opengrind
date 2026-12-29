You are given a grid with `n` rows and `m` columns. Every cell holds `0`, `1` or `2`.

A V-shaped run is a path that starts on a cell holding `1` and moves diagonally, one cell at a time. It keeps one direction, and it may turn once, by 90 degrees clockwise. After the turn it keeps the new direction. A run that never turns counts too.

Clockwise means the direction changes in this order: down-right, down-left, up-left, up-right, and back to down-right. The picture shows a grid, a turn that is allowed and one that is not.

<figure data-figure="question"></figure>

The values on the path must read `1`, then `2`, `0`, `2`, `0` and so on. The run may stop at any cell. The cell where it turns belongs to both legs but is counted once, and the pattern carries on through it.

Return the number of cells in the longest V-shaped run. A single `1` is a run of length 1. If the grid has no `1`, return 0.

## Constraints

- `1 <= n, m <= 500`
- `n` is the number of rows and `m` is the number of columns of `grid`.
- Each `grid[i][j]` is `0`, `1` or `2`.
