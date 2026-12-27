A directed graph has `n` nodes, numbered `0` to `n - 1`. Each edge runs one way, from one node to another, and has a cost. The cost of a route is the sum of the costs of its edges.

Build a class named `Graph`:

- `Graph(n, edges)` creates the graph with `n` nodes and the given edges. Each edge is `[from, to, cost]`.
- `add_edge(edge)` adds one edge `[from, to, cost]`. The graph has no edge from `from` to `to` before this call.
- `shortest_path(node1, node2)` returns the lowest cost of a route from `node1` to `node2`, or `-1` if there is no route. A node reaches itself at cost `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 100`
- `0 <= edges.length <= n * (n - 1)`
- `edges[i].length == 3`, and each `edge` given to `add_edge` has length `3`
- `0 <= from, to, node1, node2 <= n - 1`
- `1 <= cost <= 10^6`
- The graph never has a repeated edge or an edge from a node to itself.
- At most 100 calls are made to `add_edge`.
- At most 100 calls are made to `shortest_path`.
