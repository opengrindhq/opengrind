You have an `n` by `n` grid, with every cell starting at 0. Rows and columns are numbered from 0.

You get a list `queries`. Each query is `[r1, c1, r2, c2]`, and for it you add 1 to every cell of the rectangle whose top-left corner is at row `r1`, column `c1` and whose bottom-right corner is at row `r2`, column `c2`. Both corner cells are part of the rectangle.

Apply every query, then return the grid. Return it as a list of rows, each row a list of `n` integers.

## Constraints

- `1 <= n <= 500`
- `1 <= queries.length <= 10^4`
- `0 <= r1 <= r2 < n`
- `0 <= c1 <= c2 < n`
