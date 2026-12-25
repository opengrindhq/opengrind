A map is a grid of cells, `is_water`. A `1` is a water cell and a `0` is a land cell. Give every cell a height so that:

- every height is a whole number, zero or more;
- every water cell has height zero;
- two cells that share a side (up, down, left or right) differ in height by at most one.

Choose the heights so that the tallest cell on the map is as tall as possible. Return the grid of heights. If several grids work, return any of them.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 1000`, where the map has `m` rows and `n` columns
- Each cell is `0` (land) or `1` (water)
- There is at least one water cell
