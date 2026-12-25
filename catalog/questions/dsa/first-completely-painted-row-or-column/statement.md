You are given a list `arr` and a grid `mat` with `m` rows and `n` columns. The list and the grid each contain every number from 1 to `m * n` exactly once.

Go through `arr` from its first value to its last. For each value, find its cell in `mat` and paint that cell. A row is fully painted once all `n` of its cells are painted. A column is fully painted once all `m` of its cells are painted.

Return the smallest index in `arr` at which some row or some column is fully painted. Indexes start at 0. There is always an answer, because the whole list paints the whole grid.

The picture shows the second example, with the first value and its cell in purple.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m` and `1 <= n`
- `m * n <= 10^5`
- `arr.length == m * n`
- Each number from 1 to `m * n` appears exactly once in `arr` and exactly once in `mat`.
