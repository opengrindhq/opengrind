You have an `n` by `n` grid, with every cell starting at 0. Rows and columns are numbered from 0.

You also get a list `queries`. Each query `[r1, c1, r2, c2]` names a rectangle by two of its cells. Its top-left corner is at row `r1`, column `c1`. Its bottom-right corner is at row `r2`, column `c2`. Both corners are part of the rectangle, so it can be a single cell. For each query, add 1 to every cell of its rectangle. Rectangles can overlap, and the same query can come more than once.

Return the grid after all the queries, as a list of `n` rows with `n` integers each.

The picture below shows the third example before any query.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 500`
- `1 <= queries.length <= 10^4`
- `0 <= r1 <= r2 < n`
- `0 <= c1 <= c2 < n`
