You are given `n` nodes on a straight line. Node `i` sits at position `positions[i]`. Two nodes are connected directly when the distance between their positions is at most `threshold`. Connection also passes along a chain: if node `a` is connected to node `b`, and `b` is connected to node `c`, then `a` and `c` are connected, even when they are far apart.

You are also given `queries`. Each query is a pair of node indices `[a, b]`. For each query, return true if nodes `a` and `b` are connected, and false otherwise. Every node is connected to itself.

Return one answer per query, in the same order as the queries.

## Constraints

- `2 <= positions.length <= 10^5`
- `0 <= positions[i] <= 10^9`
- `0 <= threshold <= 10^9`
- `1 <= queries.length <= 10^5`
- Each query has two elements, `a` and `b`, with `0 <= a, b < positions.length`
