A square grid has `n` rows and `n` columns. Each cell holds `1` for land or `0` for water.

The distance between two cells is the Manhattan distance: the number of rows between them plus the number of columns between them.

For every water cell, take its distance to the nearest land cell. Find the water cell where that distance is largest, and return the distance.

If the grid has no land cells, or no water cells, return `-1`.

## Constraints

- `n` is the number of rows, and each row has `n` values, with `1 <= n <= 100`
- every value is `0` or `1`
