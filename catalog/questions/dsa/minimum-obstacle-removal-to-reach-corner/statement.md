A map is a grid of `m` rows and `n` columns. Each cell is open ground, written `0`, or a wall, written `1`.

You start in the top-left cell and want to reach the bottom-right cell. Each move takes you one cell up, down, left or right, and you can't leave the grid. Stepping onto open ground is free. To step onto a wall, you must knock it down first.

Return the fewest walls you must knock down to reach the bottom-right cell.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 10^5`
- `2 <= m * n <= 10^5`
- Every cell is `0` or `1`
- The top-left and bottom-right cells are `0`
