A game is played on a grid with two rows and `n` columns. Cell `(r, c)` holds `grid[r][c]` points.

Two robots enter at the top-left cell, and each must finish at the bottom-right cell. A robot can move one cell right or one cell down at a time.

The first robot makes its trip first and collects every point on the cells it visits; those cells are emptied to 0. Then the second robot makes its trip the same way, collecting whatever points remain on its cells. Their routes may overlap.

The first robot picks its route so that the second robot collects as few points as possible. The second robot picks its route to collect as many points as it can. Both play perfectly.

Return the number of points the second robot collects.

## Constraints

- `grid.length == 2`
- `1 <= n <= 5 * 10^4`, where `n` is the length of each row
- `1 <= grid[r][c] <= 10^5`
