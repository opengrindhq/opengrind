A network has `n` nodes, numbered from `0` to `n - 1`. `graph[u]` lists the nodes linked to node `u`. Links go both ways: if `v` is in `graph[u]`, then `u` is in `graph[v]`.

Return `true` if the nodes can be split into two groups so that every link joins a node in one group to a node in the other. Otherwise return `false`.

The picture shows the first example.

<figure data-figure="question"></figure>

The network may be in several pieces, with no links between them. A node may have no links at all, and a group may be empty.

## Constraints

- `graph.length == n`
- `1 <= n <= 100`
- Each `graph[u]` lists at most `n - 1` nodes, each a number from `0` to `n - 1`.
- No node is linked to itself, and no node is listed twice in the same `graph[u]`.
