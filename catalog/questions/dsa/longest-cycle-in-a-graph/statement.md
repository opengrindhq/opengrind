You are given a directed graph with `n` nodes, numbered from `0` to `n - 1`. Each node has at most one edge leaving it.

The graph is given as a list `edges`. The edge from node `i` goes to node `edges[i]`. If `edges[i]` is `-1`, no edge leaves node `i`.

A cycle is a route that starts at a node, follows edges, and comes back to that node without passing any node twice. Nodes that only lead into a cycle are not part of it. The graph may be in several separate pieces.

Return the number of edges in the longest cycle. If there is no cycle, return `-1`.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `n == edges.length`
- `2 <= n <= 10^5`
- `-1 <= edges[i] <= n - 1`
- `edges[i] != i`
