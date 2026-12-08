You are given a weighted undirected graph with `n` nodes, numbered from `0` to `n - 1`. Each entry `[u, v, w]` in `edges` is an edge that joins nodes `u` and `v` with weight `w`. Two nodes may be joined by more than one edge.

Find a path from `source` to `destination` whose largest edge weight is as small as possible. If several paths share that smallest largest weight, choose the one whose total weight, the sum of its edge weights, is as small as possible.

Return a list. Its first item is the largest edge weight on your chosen path. Its second item is that path's total weight. The rest of the list is the nodes on the path in order, starting with `source` and ending with `destination`. If no path joins `source` and `destination`, return an empty list. If several paths meet both rules, any of them is accepted.

## Constraints

- `2 <= n <= 100000`
- `0 <= len(edges) <= 200000`
- Each edge is `[u, v, w]` with `0 <= u, v < n`, `u != v`, and `0 <= w <= 10000`
- `0 <= source < n`, `0 <= destination < n`, `source != destination`
