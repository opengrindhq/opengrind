You are given a directed graph with `n` nodes, numbered from 0 to `n - 1`. Edge `i` goes from `sources[i]` to `targets[i]`. The same pair can appear more than once, and a node can have an edge to itself.

Two nodes belong to the same group when each one can reach the other by following edges in their direction. Every node is in exactly one group. A group is cyclic when it has at least two nodes, or when its only node has an edge to itself.

Return the number of nodes in the largest cyclic group. If no group is cyclic, return 0.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 100000`
- `0 <= sources.length == targets.length <= 200000`
- `0 <= sources[i], targets[i] < n`
