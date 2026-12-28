A rescuer stands in a city drawn as a grid of `height` rows and `width` columns. Rows and columns are numbered from 0, and a cell is written (row, column).

A safe tower stands at (`tower_row`, `tower_col`). The rescuer starts at (`start_row`, `start_col`). Trapped person `i` stands at (`people_row[i]`, `people_col[i]`).

The rescuer brings people to the tower one at a time, in any order. Each trip walks to one person and takes them to the tower. The first trip begins at the start cell, and every later trip begins at the tower.

A step moves one cell up, down, left or right. Nothing blocks the way, so the shortest walk between two cells is the difference of their rows plus the difference of their columns (the Manhattan distance).

<figure data-figure="question"></figure>

Return the fewest steps the rescuer must walk to bring everyone to the tower.

## Constraints

- `1 <= height, width <= 1000`
- `1 <= N <= 100000`, where `N` is the number of trapped people and `len(people_row) = len(people_col) = N`
- `height * width >= N + 2`
- Every cell lies inside the grid, and the start, the tower and all `N` people stand on different cells.
