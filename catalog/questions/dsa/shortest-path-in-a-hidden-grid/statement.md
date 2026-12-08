You stand on an empty cell of a hidden grid. Each cell is either empty or a wall. Rows count from the top and columns from the left. You cannot see the grid. You know only where you start, and you can ask the object `master` three things:

- `can_move(d)` returns true when the cell next to you in direction `d` is empty and inside the grid. The directions are `"U"` (up, toward row 0), `"D"` (down), `"L"` (left) and `"R"` (right).
- `move(d)` steps into that neighbouring cell and returns 1. If that cell is a wall, it returns -1 and you stay where you are.
- `is_target()` returns true when you stand on the target cell.

The method names are `canMove`, `move` and `isTarget` in Java, C++ and JavaScript.

Write a function that returns the fewest moves needed to get from the start cell to the target cell. Each move goes to one of the four neighbours. If the target cannot be reached, return -1. If the start is the target, return 0.

## Constraints

- The grid has at least one row and one column, and at most 500 of each.
- Each cell is an empty cell or a wall.
- The start and the target are empty cells, and the target is a single cell.
- `master` is called at most 2000000 times in total, counting `can_move`, `move` and `is_target`.
