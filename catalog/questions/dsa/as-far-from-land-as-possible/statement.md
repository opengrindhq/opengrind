A square grid has `n` rows and `n` columns. Each cell is `1` for land or `0` for water.

The distance between two cells is the number of rows between them plus the number of columns between them. This is called the Manhattan distance.

Every water cell has a distance to its nearest land cell. Return the largest of these distances.

If the grid has no land cells, or no water cells, return `-1`.

<figure data-figure="question"></figure>

## Constraints

- `n` is the number of rows, and each row has `n` values, with `1 <= n <= 100`
- every value is `0` or `1`
