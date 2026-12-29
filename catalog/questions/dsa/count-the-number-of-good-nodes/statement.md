You are given a tree of `n` nodes, numbered from `0` to `n - 1`. Node `0` is its root. The tree comes as `edges`: each pair `[a, b]` is a link between nodes `a` and `b`. Either end of a link may be listed first, and the pairs are in no particular order.

Picture the tree hanging down from its root. Each child of a node starts a child branch: that child and every node below it.

A node is good when all of its child branches hold the same number of nodes. Only the number counts, not the shape. A node with one child is good, and so is a node with none.

Return how many nodes of the tree are good.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^5`, where `n` is one more than the number of pairs in `edges`
- `edges[i]` has exactly two entries, `[a, b]`
- `0 <= a, b < n`
- `edges` describes a valid tree on `n` nodes
