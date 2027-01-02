You get a grid `grid` with `m` rows and `n` columns. Each cell holds 0 when it is empty or 1 when it is occupied.

You also get a stamp that is `stamp_height` cells tall and `stamp_width` cells wide. You may place as many copies of it as you like, under these rules:
- Every copy lies completely inside the grid.
- Copies are never rotated.
- No copy covers an occupied cell.
- Copies may overlap each other.

Return `true` if every empty cell can be covered by at least one copy, and `false` otherwise. A grid with no empty cells needs no copies, so its answer is `true`.

The picture below shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 10^5`
- `1 <= m * n <= 2 * 10^5`
- Each `grid[r][c]` is 0 or 1.
- `1 <= stamp_height, stamp_width <= 10^5`
