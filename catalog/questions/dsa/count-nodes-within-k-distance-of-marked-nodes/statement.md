A tree has `n` nodes numbered from 0 to `n - 1`. It is connected, undirected and has no cycles, so there is exactly one path between any two nodes. Some of the nodes are marked.

The distance between two nodes is the number of edges on the path between them. A marked node is at distance 0 from itself.

Given the number of nodes `n`, the list of edges, an integer `k` and the list of marked nodes, return how many nodes are at a distance less than `k` from every marked node. Count each node once, whether or not it is marked.

## Constraints

- `2 <= n <= 10^5`
- `edges` has `n - 1` rows, each row `[u, v]` with `0 <= u, v < n`, and the rows form a tree
- `1 <= k <= 10^5`
- `1 <= len(marked) <= n`
- the marked nodes are distinct and each is between 0 and `n - 1`
