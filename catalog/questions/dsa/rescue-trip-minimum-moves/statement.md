A rescuer stands on a city grid with `height` rows and `width` columns. Rows and columns are numbered from 0, so a cell is (row, column), with row at most `height - 1` and column at most `width - 1`.

A safe tower stands at (`tower_row`, `tower_col`). The rescuer starts at (`start_row`, `start_col`). Trapped person `i` stands at (`people_row[i]`, `people_col[i]`).

The rescuer can carry only one person at a time. Each trip walks to one trapped person and brings them back to the tower. The first trip starts at the start cell, and every later trip starts at the tower. Moves go one cell up, down, left or right, and there are no walls, so the shortest walk between two cells is their Manhattan distance.

Return the least total distance the rescuer must walk to bring everyone to the tower.

## Constraints

- `1 <= height, width <= 1000`
- `1 <= N <= 100000`, where `N` is the number of trapped people and `len(people_row) = len(people_col) = N`
- `height * width >= N + 2`
- Every cell lies inside the grid, and the start, the tower and all `N` people stand on different cells.
