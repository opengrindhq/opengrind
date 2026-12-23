A rat is in the top-left cell of a square maze. It wants to reach the bottom-right cell.

The maze is `grid`, with `n` rows and `n` columns. A `1` is an open cell and a `0` is a blocked cell. The rat moves one cell at a time: `U` (up), `D` (down), `L` (left) or `R` (right). It can only stand on open cells.

Return every route from the top-left cell to the bottom-right cell that visits no cell twice. Write a route as its moves in order, such as `DDRR`. A route ends when it reaches the bottom-right cell.

<figure data-figure="question"></figure>

Return the routes in any order. If there is no route, return an empty list. There is none when the top-left or the bottom-right cell is blocked.

## Constraints

- `2 <= n <= 5`
- `grid` has `n` rows and `n` columns.
- Each value in `grid` is `0` or `1`.
