You are given an undirected graph with `n` vertices, numbered from 0 to `n - 1`, and a list of `edges`. Edge `[a, b]` joins vertices `a` and `b` in both directions. No edge joins a vertex to itself, and no pair of vertices is joined twice.

You are also given a `start` vertex and a `target` vertex. Walk the graph from `start`, which counts as visited. Each time you stand on a vertex, move to its first neighbour you have not visited yet. When a vertex has no unvisited neighbour left, step back to the vertex you came from and try its next neighbour. Stop as soon as you stand on `target`.

A vertex's neighbours are listed in the order their edges appear in `edges`: for edge `[a, b]`, `b` goes after the earlier neighbours of `a`, and `a` goes after the earlier neighbours of `b`.

<figure data-figure="question"></figure>

Return the route you were standing on, from `start` to `target`, listed in reverse: the first value is `target` and the last value is `start`. If `start` equals `target`, return `[start]`. If `target` cannot be reached from `start`, return an empty list.

## Constraints

- `1 <= n <= 1000`
- `0 <= edges.length <= n * (n - 1) / 2`
- For every edge `[a, b]`: `0 <= a, b <= n - 1` and `a != b`
- `0 <= start, target <= n - 1`
