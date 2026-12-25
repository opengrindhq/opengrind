A directed acyclic graph has `n` nodes, numbered `0` to `n - 1`, and no path leads from a node back to itself. Each entry `[from, to]` in `edges` is a one-way link from node `from` to node `to`. The links come in any order.

Node `u` is an ancestor of node `v` when a path of one or more links leads from `u` to `v`.

Return a list with one entry for each node. Entry `i` lists every ancestor of node `i` in ascending order. A node with no ancestors gets an empty list.

The picture shows the third example, with each link drawn as an arrow.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 1000`
- `0 <= edges.length <= min(2000, n * (n - 1) / 2)`
- `edges[i].length == 2`
- `0 <= from, to <= n - 1`
- `from != to`
- No link appears twice.
- The graph has no cycles.
