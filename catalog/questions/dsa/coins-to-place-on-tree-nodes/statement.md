You are given a tree of `n` nodes, numbered from 0 to `n - 1`, with node 0 as the root. Each entry `[a, b]` of `edges` is a link between nodes `a` and `b`, in either order. Node `i` has the integer cost `cost[i]`, which can be negative. Several nodes may have the same cost.

The subtree of a node is the node itself together with every node below it.

Give each node a number of coins, decided by its subtree:

- If the subtree has fewer than 3 nodes, the node gets 1 coin.
- Otherwise, pick 3 different nodes of the subtree so that the product of their costs is as large as possible. The node gets that product as its coins, or 0 coins if the product is negative.

<figure data-figure="question"></figure>

Return a list `coins` of length `n`, where `coins[i]` is the number of coins node `i` gets.

## Constraints

- `2 <= n <= 2 * 10^4`
- `edges.length == n - 1`
- `edges[i].length == 2`
- `0 <= edges[i][0], edges[i][1] < n`
- `cost.length == n`
- `-10^4 <= cost[i] <= 10^4`
- The edges form a tree.
