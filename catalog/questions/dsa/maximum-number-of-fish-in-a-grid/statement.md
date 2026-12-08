You are given an `m x n` grid where each cell `grid[r][c]` represents either land or water:
- `grid[r][c] = 0` represents land.
- `grid[r][c] > 0` represents water containing `grid[r][c]` fish.

A fisher can begin at any water cell. From their current cell, the fisher can:
- Catch all fish at that cell.
- Move to any adjacent water cell (sharing an edge horizontally or vertically).

The fisher can repeat these actions as many times as desired. Once fish at a cell are caught, the fisher can still pass through that cell.

Return the most fish that can be netted by picking an optimal starting cell, or `0` if the grid contains no water.

## Constraints

- `m == grid.length`
- `n == grid[i].length`
- `1 <= m, n <= 10`
- `0 <= grid[i][j] <= 10`
