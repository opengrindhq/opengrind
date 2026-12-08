Picture a graph whose `n` nodes are numbered 1 through `n`, where every connection works both ways. One hub node is linked to all the others, and there are no links beyond those. A graph shaped this way has exactly `n - 1` connections.

You receive `edges`, a list in which each `[u, v]` is a connection between nodes `u` and `v`. The connections form a hub shape like that. Return the number of the hub node.

## Constraints

- `3 <= n <= 10^5`
- `edges.length == n - 1`
- `edges[i].length == 2`
- `1 <= u, v <= n` and `u != v` for each edge
- The edges form a valid star graph.
