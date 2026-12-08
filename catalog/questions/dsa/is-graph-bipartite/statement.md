A network has `n` nodes, numbered from `0` to `n - 1`. `graph[u]` lists the nodes that node `u` is linked to. Links are two-way: whenever `v` appears in `graph[u]`, the reverse also holds. The network may fall apart into pieces with no links between them.

Decide whether the nodes can be split into two groups so that every link joins a node in one group to a node in the other. Return `true` if they can, and `false` if they cannot.

## Constraints

- `graph.length == n`
- `1 <= n <= 100`
- Each `graph[u]` lists at most `n - 1` nodes, and each one is a number from `0` to `n - 1`.
- No node is linked to itself, and no node is listed twice in the same `graph[u]`.
- Every link is listed from both of its ends.
