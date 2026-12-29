You are given a tree of `n` nodes, numbered from `0` to `n - 1`. `coins[i]` is `1` if node `i` holds a coin, and `0` if it doesn't. Each pair `[u, v]` in `edges` joins nodes `u` and `v`, and you can cross it in either direction.

Start at any node. Each move crosses one edge, and you may cross an edge more than once. Visit every node that holds a coin; a coin on the node you start from counts as visited. You may stop at any node.

<figure data-figure="question"></figure>

Return the fewest moves needed. If no node holds a coin, return `0`.

## Constraints

- `2 <= coins.length <= 10^5`
- `coins[i]` is `0` or `1`
- `edges.length` is `coins.length - 1`
- Every edge joins two different nodes from `0` to `coins.length - 1`, and the edges form a tree
