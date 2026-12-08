A directed graph has `n` nodes numbered from `0` to `n - 1`. Each edge `[u, v, w]` goes from node `u` to node `v` and has weight `w`. Parallel edges between the same pair of nodes are allowed, and an edge may loop from a node back to itself.

A path is a chain of edges where each edge begins where the previous one ended. Its product is the result of multiplying every edge weight along it.

Given a source node `src` and a destination node `dest`, return the smallest product among all paths from `src` to `dest`. When no path exists, return `-1`.

## Constraints

- `2 <= n <= 100000`
- `0 <= edges.length <= 200000`
- `0 <= src < n` and `0 <= dest < n`, with `src != dest`
- Each edge has `0 <= u < n`, `0 <= v < n` and `1 <= w <= 9`.
- The tests only use inputs whose smallest product, when it exists, is below `2^53`.