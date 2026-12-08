A grid has `N` rows and `M` columns of cells. Each cell is either usable, written `1`, or blocked, written `0`.

You start at the top-left cell, `(0, 0)`, and want to reach the cell at row `X`, column `Y`. Rows and columns are counted from 0.

From a cell you can step up, down, left or right into a usable cell. A vertical step, up or down, costs 1. A horizontal step, left or right, costs 0. You can't step outside the grid or onto a blocked cell.

Implement `min_cost_to_reach(grid, x, y)`, where `grid` is the list of rows. Return the least total cost of a route from `(0, 0)` to `(X, Y)`. Return -1 if the start cell is blocked, the destination is blocked, or no route exists. If the destination is the start cell, the cost is 0.

## Constraints

- `1 <= N <= 300`
- `1 <= M <= 300`, and every row has `M` values
- every value is 0 or 1
- `0 <= X < N` and `0 <= Y < M`
