A rat starts in the top-left cell of a square grid with `n` rows and `n` columns. It wants to reach the bottom-right cell. Each cell holds `1` (open) or `0` (blocked).

The rat moves one cell at a time, in four directions:

- `U` (up)
- `D` (down)
- `L` (left)
- `R` (right)

It can only step into open cells. A route ends when the rat reaches the bottom-right cell.

Return every route from the top-left cell to the bottom-right cell. A route is the string of moves taken, such as `DDRR`. No route may visit the same cell twice. Return the routes in any order. If there is no route, return an empty list. If the top-left cell is blocked, there is no route.

## Constraints

- `2 <= n <= 5`
- Each value in `grid` is `0` or `1`.
- `grid` has `n` rows, and each row has `n` values.
