You stand on a cell of a hidden grid. Each cell is either open or a wall. You can't see the grid, and you aren't told its size or where in it you stand.

You get an object, `master`, with three methods:

- `can_move(d)` returns true if the next cell in direction `d` is inside the grid and open. The directions are `"U"`, `"D"`, `"L"` and `"R"`, for up, down, left and right.
- `move(d)` steps into that cell and returns 1. If the cell is a wall or outside the grid, it returns -1 and you stay where you are.
- `is_target()` returns true when you stand on the target cell.

In Java, C++ and JavaScript the names are `canMove`, `move` and `isTarget`.

Return the fewest moves needed to get from the start cell to the target cell. The moves you make to explore don't count toward the answer. If the start is the target, return 0. If the target can't be reached, return -1.

<figure data-figure="question"></figure>

## Constraints

- The grid has 1 to 500 rows and 1 to 500 columns.
- The start and the target are open cells. There is exactly one target.
- You may make at most 2,000,000 calls in total, counting `can_move`, `move` and `is_target`.
