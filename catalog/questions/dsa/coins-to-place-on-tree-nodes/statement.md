You get an undirected tree with `n` nodes, numbered from `0` to `n - 1`. The tree is rooted at node `0`. `edges` lists the `n - 1` tree edges as pairs `[a, b]`, and `cost[i]` is the value of node `i`.

The subtree of a node is that node together with every node below it, when the tree is rooted at `0`.

Each node gets coins based on its subtree:

- If the subtree has fewer than 3 nodes, the node gets 1 coin.
- Otherwise the node gets the largest product of the costs of 3 different nodes in its subtree. If that largest product is negative, the node gets 0 coins.

Return a list `coins` of length `n`, where `coins[i]` is the number of coins at node `i`.

## Constraints

- `2 <= n <= 2 * 10^4`
- `edges.length == n - 1`
- `edges[i].length == 2`
- `0 <= edges[i][0], edges[i][1] < n`
- `cost.length == n`
- `1 <= absolute value of cost[i] <= 10^4`
- The edges form a tree.
