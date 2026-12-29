A tree has `n` nodes numbered from `0` to `n - 1`, and node `0` is the root. The list `edges` holds its `n - 1` edges, where `[a, b]` joins nodes `a` and `b`. Node `i` holds `coins[i]` coins.

You must collect every node. A node can be collected only after its parent. For each node, choose one of two ways, using the coins still in it at that moment:

- **First way:** score its coins minus `k`. This can be negative.
- **Second way:** score half its coins, rounded down. Then the coins in every node below it, all the way to the leaves, are halved and rounded down.

Return the largest total score you can get.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^5`, where `n` is the length of `coins`
- `edges.length == n - 1`, and each edge has two different nodes, in either order
- `0 <= coins[i] <= 10^4`
- `0 <= k <= 10^4`
- The edges form a tree.
