A directed network has `n` nodes labelled `0` through `n - 1`. Each link runs from one node to another and has a price. A route's price is the total of its link prices. A node reaches itself at price `0`.

Build a class named `Graph`:

- `Graph(n, edges)` creates the network with `n` nodes and the links in `edges`. Each link is `[from, to, cost]`.
- `add_edge(edge)` adds one link `[from, to, cost]`. Before this call there is no link from `from` to `to`.
- `shortest_path(node1, node2)` gives the cheapest price of a route from `node1` to `node2`, and `-1` when no route can get there.

## Constraints

- `1 <= n <= 100`
- `0 <= edges.length <= n * (n - 1)`
- `edges[i].length == 3`, and each `edge` given to `add_edge` has length `3`
- `0 <= from, to, node1, node2 <= n - 1`
- `1 <= cost <= 10^6`
- The graph never has a repeated edge or a self-loop.
- At most 100 calls are made to `add_edge`.
- At most 100 calls are made to `shortest_path`.
