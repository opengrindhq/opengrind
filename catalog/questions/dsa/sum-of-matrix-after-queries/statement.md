You have a grid with `n` rows and `n` columns. Every cell starts at 0. Rows and columns are numbered from 0.

You also get a list of `queries`. Each query is `[kind, index, value]`:

- If `kind` is `0`, set every cell in row `index` to `value`.
- If `kind` is `1`, set every cell in column `index` to `value`.

<figure data-figure="question"></figure>

Apply the queries in order. A later query overwrites whatever its cells held before. The same row or column can be set more than once.

Return the sum of all the cells after the last query.

## Constraints

- `1 <= n <= 10^4`
- `1 <= queries.length <= 5 * 10^4`
- `queries[i].length == 3`
- `0 <= kind <= 1`
- `0 <= index < n`
- `0 <= value <= 10^5`
