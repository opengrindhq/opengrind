You are given a connected, undirected graph of `n` nodes, labelled `0` to `n - 1`. `graph[i]` lists the nodes joined to node `i` by an edge.

A walk moves from node to node along edges. It may start and end at any node, and it may use a node or an edge more than once. Its length is the number of edges it crosses, counting an edge each time.

<figure data-figure="question"></figure>

Return the length of the shortest walk that visits every node. If the graph has one node, the answer is `0`.

## Constraints

- `n == graph.length`
- `1 <= n <= 12`
- `0 <= graph[i].length < n`
- `graph[i]` never contains `i` and has no repeats.
- If `b` is in `graph[a]`, then `a` is in `graph[b]`.
- The graph is connected.
