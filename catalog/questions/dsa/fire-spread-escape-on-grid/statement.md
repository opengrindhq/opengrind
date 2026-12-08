A grid has `N` rows and `M` columns. The cell in row `r` and column `c` is `grid[r][c]`, counting from 0. A value of 0 means the cell is burning at time 0. A value of 1 means the cell is safe.

Every second, fire spreads from each burning cell to the cells directly above, below, left and right of it. A cell that already burns stays on fire. Fire never spreads diagonally.

A person starts at cell `(X, Y)`, which is always safe. In each second the person must step to one cell directly above, below, left or right. The person may only step into a cell that is not burning at that moment. A cell that catches fire at second `d` burns from second `d` onward, so the person can enter it at second `t` only when `t` is less than `d`.

An escape cell is a cell on the outer edge of the grid that is not a corner cell. A corner cell lies in the first or last row and also in the first or last column. In a grid with one row or one column, only the two end cells are corners, and a 1 by 1 grid has a single corner cell. Find the least number of seconds the person needs to reach an escape cell. If the person starts on an escape cell, the answer is 0. If no escape cell can be reached, return -1.

## Constraints

- `1 <= N <= 400` and `1 <= M <= 400`
- Every cell is 0 or 1, and `grid[X][Y]` is 1
- `0 <= X < N` and `0 <= Y < M`
