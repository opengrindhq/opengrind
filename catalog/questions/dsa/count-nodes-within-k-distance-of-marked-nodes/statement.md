A tree has `n` nodes, numbered from 0 to `n - 1`. Each row `[u, v]` of `edges` joins nodes `u` and `v`, in both directions. The nodes in the list `marked` are marked.

The distance between two nodes is the number of edges on the path between them. A node is at distance 0 from itself.

<figure data-figure="question"></figure>

Return how many nodes are at a distance less than `k` from every marked node. A marked node counts too, if it is less than `k` from all the other marked nodes.

## Constraints

- `2 <= n <= 10^5`
- `edges` has `n - 1` rows, each row `[u, v]` with `0 <= u, v < n`, and the rows form a tree
- `1 <= k <= 10^5`
- `1 <= len(marked) <= n`
- the marked nodes are distinct, in any order, and each is between 0 and `n - 1`
