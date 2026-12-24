A rooted tree has `n` nodes, labelled from 0 to `n - 1`. Node 0 is the root. You are given `parent`, where `parent[i]` is the parent of node `i`, and `parent[0]` is -1. A parent's label can be bigger or smaller than its child's.

The k-th ancestor of a node is the node you reach by climbing `k` links from it toward the root. So its first ancestor is its parent.

<figure data-figure="question"></figure>

Build a class `TreeAncestor` with these two operations:

- `TreeAncestor(n, parent)` sets up the tree.
- `get_kth_ancestor(node, k)` returns the k-th ancestor of `node`, or -1 if the climb would pass the root.

The tree never changes after it is set up. Many questions are then asked about it, so each one should be answered quickly.

## Constraints

- `1 <= k <= n <= 5 * 10^4`
- `parent.length == n`
- `parent[0] == -1`
- `0 <= parent[i] < n` for every other node `i`, and every node leads up to the root.
- `0 <= node < n`
- `get_kth_ancestor` is called at most `5 * 10^4` times.
