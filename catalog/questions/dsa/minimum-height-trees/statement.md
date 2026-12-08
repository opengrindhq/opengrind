A tree is a connected set of nodes joined by links, with no cycles. Between any two nodes there is exactly one path.

The tree has `n` nodes, labelled from `0` to `n - 1`. You are given `edges`, where `edges[i] = [a, b]` is a link between nodes `a` and `b`. There are `n - 1` links in all.

Any node can be chosen as the root. The height of the tree with that root is the number of links on the longest path from the root down to a leaf. A root that gives the smallest possible height is a best root.

Return every best root. The answer can be in any order.

## Constraints

- `1 <= n <= 2 * 10^4`
- `edges.length == n - 1`
- `0 <= a, b < n` for every link `[a, b]`
- `a != b`
- The given links form a tree, with no link repeated.
