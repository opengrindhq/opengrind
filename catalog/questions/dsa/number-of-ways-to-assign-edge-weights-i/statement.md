You are given a tree with `n` nodes, numbered 1 to `n`. Its `n - 1` undirected edges are listed in `edges`, where each `[u, v]` joins nodes `u` and `v`. Node 1 is the root.

Each edge gets a weight of either 1 or 2. Find a node that is farthest from node 1 by number of edges. If several nodes tie, any of them will do, because they all have the same count. Look at the edges on the path from node 1 down to that node.

Return the number of ways to choose a weight of 1 or 2 for each of those edges so that their total weight is odd. The other edges do not matter. Return the count modulo `1000000007`.

## Constraints

- `2 <= n <= 10^5`
- `edges.length == n - 1`
- `1 <= u, v <= n` and `u != v` for every edge `[u, v]`
- The edges form a tree: every node can be reached from node 1.
