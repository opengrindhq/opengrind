You are given a tree with `n` nodes, numbered from `0` to `n - 1`. Node `0` is the root. Each pair `[a, b]` in `edges` links nodes `a` and `b`. The pairs come in any order, and either end of a pair can be listed first.

Every node except the root has a parent: the next node on its way to the root. A node's children are the nodes whose parent it is.

Return how many nodes have more children than their parent has. An equal number doesn't count. The root has no parent, so it is never counted.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 5000`
- `edges` has `n - 1` pairs, each `[a, b]` with `0 <= a, b <= n - 1`
- The pairs form a tree: every node can be reached from node `0`
