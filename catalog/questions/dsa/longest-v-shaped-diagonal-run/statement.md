You are given a grid with `n` rows and `m` columns. Every cell holds `0`, `1` or `2`.

A step moves to a cell diagonally next to the current one: down-right, down-left, up-left or up-right.

A V-shaped run is a path of cells that starts on a cell holding `1` and moves in one diagonal direction. It may turn once, by 90 degrees clockwise, and then keep going in the new direction. It may also go straight and never turn. Clockwise here means the direction changes in this order: down-right, then down-left, then up-left, then up-right, and back to down-right.

The values on the path must follow a pattern. The first cell holds `1`. Every cell after it holds `2`, then `0`, then `2`, then `0`, and so on. The run may stop at any cell. The cell where the run turns belongs to both legs, and the pattern continues straight through it.

Return the number of cells in the longest V-shaped run. A single cell holding `1` counts as a run of length 1. If the grid has no `1`, return 0.

## Constraints

- `1 <= n, m <= 500`
- `n` is the number of rows and `m` is the number of columns of `grid`.
- Each `grid[i][j]` is `0`, `1` or `2`.
