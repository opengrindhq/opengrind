A square dungeon has `n` rows and `n` columns of rooms. `fruits[i][j]` is the amount of fruit in the room at row `i`, column `j`.

Three children start in three corners: top-left, top-right and bottom-left. Each child takes exactly `n - 1` steps, stays inside the grid, and must finish in the bottom-right room. The steps they may take differ:

- **From the top-left:** one row down, one column right, or both at once.
- **From the top-right:** always one row down. In the same step the child may also shift one column left or right.
- **From the bottom-left:** always one column right. In the same step the child may also shift one row up or down.

A child collects all the fruit in every room it enters, its starting room included. If more than one child enters a room, its fruit counts only once.

The picture shows the first example and where each child starts.

<figure data-figure="question"></figure>

Return the most fruit the three children can collect together.

## Constraints

- `2 <= n == fruits.length == fruits[i].length <= 1000`
- `0 <= fruits[i][j] <= 1000`
