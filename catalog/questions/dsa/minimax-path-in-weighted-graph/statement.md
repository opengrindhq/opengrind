You are given an undirected weighted graph with `n` vertices, numbered from `0` to `n - 1`. Each edge is `[a, b, w]`: it joins vertices `a` and `b`, and its weight is `w`. Two vertices may be joined by more than one edge, and an edge may join a vertex to itself.

A path from `source` to `target` is a sequence of edges that joins them. The score of a path is the largest weight among its edges.

Return the smallest score that any path from `source` to `target` can have. If no path joins them, return `-1`.

## Constraints

- `2 <= n <= 100000`
- `0 <= edges.length <= 200000`
- each edge has exactly 3 values, `[a, b, w]`, with `0 <= a, b < n` and `0 <= w <= 10^9`
- `0 <= source < n`, `0 <= target < n`, and `source != target`
