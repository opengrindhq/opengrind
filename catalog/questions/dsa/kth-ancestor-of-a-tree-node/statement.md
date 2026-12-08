A rooted tree has `n` nodes, labelled from `0` to `n - 1`. Node 0 is the root. You are given `parent`, where `parent[i]` is the parent of node `i`, and `parent[0]` is -1. The parent array describes a valid tree.

The k-th ancestor of a node is the node you reach by climbing k steps from it toward the root. The first ancestor of a node is its parent. Climbing past the root gives no answer.

Build a class `TreeAncestor` with these two operations:

- `TreeAncestor(n, parent)` sets up the tree.
- `get_kth_ancestor(node, k)` returns the k-th ancestor of `node`, or -1 when climbing k steps would go past the root.

Many queries will be asked after the tree is set up, so each query should be answered quickly.

## Constraints

- `1 <= k <= n <= 5 * 10^4`
- `parent.length == n`
- `parent[0] == -1`
- `0 <= parent[i] < n` for all `0 < i < n`
- `0 <= node < n`
- There are at most `5 * 10^4` queries.
