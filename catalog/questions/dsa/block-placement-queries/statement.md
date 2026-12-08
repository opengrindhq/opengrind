An endless number line starts at 0 and runs in the positive direction. Obstacles appear on it one at a time, and between those changes you may ask whether a block still fits.

You get a 2D array `queries`. Each query is one of two kinds:

- `[1, x]` puts an obstacle at position `x`. No obstacle is at `x` yet when this query runs.
- `[2, x, sz]` asks whether a block of length `sz` fits in the range from 0 to `x`. The block must lie entirely inside that range. It may not contain an obstacle strictly inside it, but it may touch an obstacle at either end. Obstacles beyond `x` do not matter for this query. Only check the block: do not place it, so later queries see the same obstacles.

Return a boolean list with one answer for each query of the second kind, in the order those queries appear.

## Constraints

- `1 <= queries.length <= 15 * 10^4`
- `2 <= queries[i].length <= 3`
- `1 <= queries[i][0] <= 2`
- `1 <= x, sz <= min(5 * 10^4, 3 * queries.length)`
- For a query of the first kind, no obstacle is at `x` when the query is asked.
- There is at least one query of the second kind.
