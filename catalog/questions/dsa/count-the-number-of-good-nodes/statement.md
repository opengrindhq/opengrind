Nodes are numbered from `0` to `n - 1`, and they form a tree with node `0` as its root. The tree is given as `edges`: each pair `[a, b]` is a link between nodes `a` and `b`, with no direction. Since a tree on `n` nodes has `n - 1` links, `n` is one more than the number of pairs in `edges`.

Picture the tree hanging down from its root. Each node's branch holds that node and every node below it. A node is good when all of its child branches hold the same number of nodes. A node with no children is good too.

Return how many nodes of the tree are good.

## Constraints

- `2 <= n <= 10^5`, where `n` is one more than the number of pairs in `edges`
- `edges[i]` has exactly two entries, `[a, b]`
- `0 <= a, b < n`
- `edges` describes a valid tree on `n` nodes
