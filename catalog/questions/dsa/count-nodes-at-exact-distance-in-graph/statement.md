A graph has `n` nodes, numbered 1 to `n`. Each pair `[u, v]` in `edges` joins two nodes, and you can cross an edge both ways. The same edge may be listed more than once, and an edge may join a node to itself.

The distance between two nodes is the fewest edges you must cross to get from one to the other. A node is at distance 0 from itself.

Each query is a pair `[S, T]`. Count the nodes whose distance from node `S` is exactly `T`. A node you can't reach from `S` is never counted.

Return the counts in the same order as `queries`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 3000`
- `1 <= len(edges) <= 10000`
- `1 <= u, v <= n` for every edge
- `1 <= len(queries) <= 100`
- `1 <= S <= n` for every query
- `0 <= T <= n` for every query
