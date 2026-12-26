A directed graph has `n` nodes, numbered from `0` to `n - 1`. Each edge `[u, v, w]` goes one way, from node `u` to node `v`, and has weight `w`. Several edges may join the same two nodes, and an edge may lead from a node back to itself.

A path is a chain of edges where each edge begins at the node where the one before it ended. Its product is all its edge weights multiplied together.

Return the smallest product of any path from the source node `src` to the destination node `dest`. If there is no such path, return `-1`.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 100000`
- `0 <= edges.length <= 200000`
- `0 <= src < n` and `0 <= dest < n`, with `src != dest`
- Each edge has `0 <= u < n`, `0 <= v < n` and `1 <= w <= 9`.
- When a path exists, the smallest product is below `2^53`.
