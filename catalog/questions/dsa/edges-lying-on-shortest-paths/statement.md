You are given an undirected weighted graph with `n` nodes, numbered from `0` to `n - 1`. Each entry `[a, b, w]` of `edges` is an edge between nodes `a` and `b` with weight `w`. It can be crossed in either direction.

A route's total is the sum of its edges' weights. The shortest routes from node `0` to node `n - 1` are those with the smallest total. Several routes can tie.

Return a list of booleans, one for each edge, in the order of `edges`. An entry is `true` when at least one shortest route uses that edge, and `false` otherwise.

<figure data-figure="question"></figure>

The graph may not be connected. If no route joins node `0` to node `n - 1`, every entry is `false`.

## Constraints

- `2 <= n <= 5 * 10^4`
- `edges.length` is at least `1` and at most `min(5 * 10^4, n * (n - 1) / 2)`.
- Each edge has `0 <= a, b < n` and `a != b`.
- `1 <= w <= 10^5`
- No two edges join the same pair of nodes.
