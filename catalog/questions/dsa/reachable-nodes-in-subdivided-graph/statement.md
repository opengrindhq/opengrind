You are given an undirected graph with `n` nodes, numbered from `0` to `n - 1`. Each edge is written as `[u, v, cnt]`.

Every edge is then stretched into a chain. `cnt` new nodes are placed along the edge between `u` and `v`, so crossing it takes `cnt + 1` steps. With `cnt = 0`, the edge stays as it is and takes one step.

You start at node `0`. A node is reachable if you can get to it in at most `max_moves` steps.

Return how many nodes are reachable, original and new ones together. Node `0` always counts.

<figure data-figure="question"></figure>

The graph may have no edges, and some nodes may have no route from node `0`.

## Constraints

- `1 <= n <= 3000`
- `0 <= edges.length <= min(n * (n - 1) / 2, 10^4)`
- `edges[i].length == 3`
- `0 <= u < v < n` for each edge `[u, v, cnt]`
- No two edges join the same pair of nodes.
- `0 <= cnt <= 10^4`
- `0 <= max_moves <= 10^9`
