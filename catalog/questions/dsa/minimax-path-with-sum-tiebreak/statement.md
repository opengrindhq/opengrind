You are given an undirected graph with `n` nodes, numbered from `0` to `n - 1`. Each entry `[u, v, w]` in `edges` is an edge between nodes `u` and `v` with weight `w`. Two nodes may be joined by more than one edge.

Find a path from `source` to `destination` whose largest edge weight is as small as possible. If several paths tie on that, choose one with the smallest total weight, the sum of its edge weights.

<figure data-figure="question"></figure>

Return a list with these items, in order:

1. the largest edge weight on your path
2. the total weight of your path
3. every node on the path, from `source` to `destination`

If no path joins the two nodes, return an empty list. If several paths tie on both numbers, any of them is accepted.

## Constraints

- `2 <= n <= 100000`
- `0 <= len(edges) <= 200000`
- Each edge is `[u, v, w]` with `0 <= u, v < n`, `u != v`, and `0 <= w <= 10000`
- `0 <= source < n`, `0 <= destination < n`, `source != destination`
