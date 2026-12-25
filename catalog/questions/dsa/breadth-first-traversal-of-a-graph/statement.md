You are given a directed graph with `n` vertices, numbered `0` to `n - 1`, as an adjacency list `adj`. The list `adj[u]` names the vertices that `u` has an edge to. It may be empty, may name a vertex more than once, and may name `u` itself.

Do a breadth-first traversal from vertex `0`. Visit `0` first, then every vertex one edge away, then every vertex two edges away, and so on.

The order within one distance is fixed too. Go through the visited vertices in the order they were visited, and read each one's list from left to right. A vertex is visited the first time it is reached, and never again.

Return the visited vertices in that order. A vertex that cannot be reached from `0` does not appear.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`
- every entry of `adj` is an integer from `0` to `n - 1`
- the lists hold at most `2 * 10^5` entries in total
