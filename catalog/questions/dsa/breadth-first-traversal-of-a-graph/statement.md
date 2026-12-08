You are given a directed graph with `n` vertices, numbered `0` to `n - 1`. It is given as an adjacency list `adj`: `adj[u]` lists the vertices that `u` has an edge to, in the order they appear in the list. A list may repeat a vertex, and a vertex may have an edge to itself.

Do a breadth-first traversal from vertex `0`: visit `0` first, then every vertex it points to, then every vertex those point to, and so on, one distance at a time. The order is fixed like this: vertices are visited in the order they are first reached, where the vertices are examined in visiting order and each list is read from left to right. A vertex is visited only once, the first time it is reached.

Return the visited vertices in that order. Only vertices reachable from `0` appear.

## Constraints

- `1 <= n <= 10^5`
- every entry of `adj` is a whole number from `0` to `n - 1`
- the lists hold at most `2 * 10^5` entries in total
