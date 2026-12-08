You are given a tree with `n` nodes, numbered from `0` to `n - 1`. Node `0` is the root. The tree comes as `edges`: each pair `[a, b]` links nodes `a` and `b`. The pairs come in no particular order, and either end of a pair can be listed first.

Root the tree at node `0`. Every node other than the root has a parent, the next node up on its way to the root. A node's children are the nodes whose parent it is.

Return how many nodes have more children than their parent has. The root has no parent, so it is never counted.

## Constraints

- `1 <= n <= 5000`
- `edges` has `n - 1` pairs, each `[a, b]` with `0 <= a, b <= n - 1`
- The pairs form a tree: every node can be reached from node `0`
