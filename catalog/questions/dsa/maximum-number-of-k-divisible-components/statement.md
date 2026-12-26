You are given a tree of `n` nodes, numbered from `0` to `n - 1`. Each `edges[i] = [a, b]` joins nodes `a` and `b`, and node `i` holds the value `values[i]`.

You may cut any of the edges, or none. The nodes that are still joined form a piece, and a piece is worth the sum of its nodes' values.

A split is good when every piece is worth a multiple of `k`. Zero counts as a multiple of `k`.

Return the largest number of pieces a good split can have. The values of the whole tree add up to a multiple of `k`, so cutting nothing is always a good split with one piece.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 3 * 10^4`
- `edges.length == n - 1`
- `edges[i].length == 2`
- `0 <= edges[i][0], edges[i][1] < n`
- `values.length == n`
- `0 <= values[i] <= 10^9`
- `1 <= k <= 10^9`
- The sum of `values` is divisible by `k`.
- The edges form a tree.
