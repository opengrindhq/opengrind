You are given a tree with `n` nodes numbered from 0 to n - 1, as an adjacency list `adj`. `adj[i]` lists the nodes joined to node `i` by an edge. You are also given an integer `k`.

Decide whether some set of edges can be removed so that the tree breaks into exactly `k` connected components, all with the same number of nodes. Return true if it can, and false if it cannot.

## Constraints
- `1 <= k <= n`
- `1 <= n <= 10^5`
- `adj` describes a tree: every edge appears in both endpoints' lists, and every node can be reached from node 0.
