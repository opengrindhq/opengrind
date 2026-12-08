You have an undirected graph of `n` nodes, labelled `0` to `n - 1`. It is connected. `graph[i]` lists the nodes joined to node `i` by an edge.

Find the length of the shortest walk that touches every node. A walk may begin and end at any node, may pass through a node again, and may cross an edge again. Its length is the number of edges it crosses. Return that length.

## Constraints

- `n == graph.length`
- `1 <= n <= 12`
- `0 <= graph[i].length < n`
- `graph[i]` never contains `i`.
- If `b` is in `graph[a]`, then `a` is in `graph[b]`.
- The graph is connected.
