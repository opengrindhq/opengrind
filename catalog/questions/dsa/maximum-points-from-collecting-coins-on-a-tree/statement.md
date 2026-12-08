A tree has `n` nodes numbered from `0` to `n - 1`, and node `0` is the root. `edges` lists the `n - 1` tree edges, where `[a, b]` joins nodes `a` and `b`. Node `i` holds `coins[i]` coins.

You must collect every coin in the tree. A node can be collected only after its parent has been collected, so you work from the root downward. Each node is collected in one of two ways:

- First way: take its coins and score `coins[i] - k` points. The score can be negative.
- Second way: take its coins and score `floor(coins[i] / 2)` points. Then the coins left in every node of its subtree, which is the node and all nodes below it, are halved and rounded down.

A node's score uses the coins that are still there when it is collected. Return the most points you can score in total.

## Constraints

- `2 <= n <= 10^5`
- `edges.length == n - 1`, and the edges connect all `n` nodes into one tree
- `0 <= coins[i] <= 10^4`
- `0 <= k <= 10^4`
