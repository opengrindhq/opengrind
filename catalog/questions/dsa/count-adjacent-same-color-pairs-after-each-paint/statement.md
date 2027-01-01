You get `n` cells in a row, numbered from 0. Every cell starts uncolored, which is shown as 0. You also get a list of queries. A query `[index, color]` paints the cell at `index` with `color`, replacing whatever color it had. It may be the color the cell already has.

After each query, count the pairs of neighbouring cells that have the same color. A pair counts only when both of its cells are colored, so two uncolored cells never count.

<figure data-figure="question"></figure>

Return the count after every query, in the order the queries come.

## Constraints

- `1 <= n <= 10^5`
- `1 <= queries.length <= 10^5`
- `queries[i].length == 2`
- `0 <= index < n`
- `1 <= color <= 10^5`
