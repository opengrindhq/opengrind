You get an integer `n` and a list of `queries`. Each query has the form `[kind, index, value]`.

The grid is `n` by `n` and starts with every cell at 0. Apply the queries in order:

- If `kind` is `0`, set every cell in row `index` to `value`.
- If `kind` is `1`, set every cell in column `index` to `value`.

A later query overwrites whatever an earlier query wrote in the cells it covers.

Return the sum of all the cells after every query has been applied.

## Constraints

- `1 <= n <= 10^4`
- `1 <= queries.length <= 5 * 10^4`
- `queries[i].length == 3`
- `0 <= kind <= 1`
- `0 <= index < n`
- `0 <= value <= 10^5`
