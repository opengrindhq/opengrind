You are given a tree of `n` nodes, numbered from `0` to `n - 1`. `adj[i]` lists the nodes joined to node `i` by an edge. You are also given an integer `k`.

You may remove any of the edges, or none. The nodes that are still joined to each other form a component.

Return `true` if you can end up with exactly `k` components that all have the same number of nodes. Otherwise, return `false`.

<figure data-figure="question"></figure>

## Constraints

- `n == adj.length`
- `1 <= n <= 10^5`
- `1 <= k <= n`
- `adj` describes a tree. Every edge appears in the lists of both its nodes, and every node can be reached from node `0`.
