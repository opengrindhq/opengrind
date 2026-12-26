A grid has `N` rows and `M` columns. Each cell is usable, written `1`, or blocked, written `0`.

You start at the top-left cell, row 0 and column 0. You want to reach the destination, the cell at row `x`, column `y`. Rows and columns are counted from 0.

Each step takes you one cell up, down, left or right, onto a usable cell inside the grid. A step up or down costs 1. A sideways step, left or right, is free.

Return the least total cost of a route from the start to the destination. If the start is the destination and it is usable, the cost is 0. Return -1 if there is no route, or if the start or the destination is blocked.

<figure data-figure="question"></figure>

## Constraints

- `1 <= N <= 300`
- `1 <= M <= 300`, and every row has `M` values
- Every value is `0` or `1`
- `0 <= x < N` and `0 <= y < M`
