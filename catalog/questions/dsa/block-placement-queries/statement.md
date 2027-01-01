A number line starts at 0 and runs to the right without end. Obstacles appear on it one at a time. In between, you ask whether a block still fits.

You are given `queries`, a list of queries in order. Each is one of two kinds:

- `[1, x]` puts an obstacle at position `x`. No obstacle is there yet.
- `[2, x, sz]` asks whether a block of length `sz` fits in the range from 0 to `x`. The block must lie entirely inside that range. No obstacle may be strictly inside the block, but it may touch one at either end. The block is not placed, so it does not affect later queries.

Return a list with `true` or `false` for each query of the second kind, in the order they appear.

<figure data-figure="question"></figure>

## Constraints

- `1 <= queries.length <= 15 * 10^4`
- Each query is `[1, x]` or `[2, x, sz]`.
- `1 <= x, sz <= min(5 * 10^4, 3 * queries.length)`
- There is at least one query of the second kind.
