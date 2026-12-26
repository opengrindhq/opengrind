A graph has `n` nodes, numbered from `0` to `n - 1`. You are given `edges`, where each row `[u, v]` is a link between nodes `u` and `v`. Links go both ways. A node may have no links.

Two different nodes are unreachable from each other when you can't walk from one to the other along links.

Return the number of unreachable pairs. The order inside a pair doesn't matter: nodes `0` and `2` make one pair, not two.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`
- `0 <= edges.length <= 2 * 10^5`
- Each row is `[u, v]` with `0 <= u, v < n` and `u != v`.
- No link is listed twice.
