A grid has `N` rows and `M` columns, both counted from 0. A cell with value 0 is burning at second 0. A cell with value 1 is safe at second 0.

Every second, the fire spreads from each burning cell to the cells directly above, below, left and right of it. It never spreads diagonally, and a burning cell stays on fire.

A person starts in row `X`, column `Y`, on a safe cell. Every second they must step to the cell directly above, below, left or right. They can't step into a burning cell. If a cell catches fire at second `d`, the person can enter it at second `t` only when `t` is less than `d`.

The person gets out by reaching an **escape cell**: a cell on the edge of the grid that is not a corner. A corner cell is in the first or last row, and also in the first or last column. So in a grid of one row or one column, only the two end cells are corners. A 1 by 1 grid is a single corner.

Return the fewest seconds the person needs to reach an escape cell. If they start on one, return 0. If they can't reach any, return -1.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= N <= 400` and `1 <= M <= 400`
- Every cell is 0 or 1, and `grid[X][Y]` is 1
- `0 <= X < N` and `0 <= Y < M`
- The grid may have no burning cell at all
