You are given a tree with `n` nodes, numbered from `0` to `n - 1`. Some nodes hold a coin: `coins[i]` is `1` if node `i` holds a coin and `0` if it does not. The tree is given by `edges`, where each pair `[u, v]` is a path between nodes `u` and `v`.

You may start at any node. Each move walks along one edge and costs one operation. Visit every node that holds a coin. You do not have to end where you started.

Return the fewest operations needed to visit every coin node.

## Constraints

- `2 <= coins.length <= 10^5`
- `coins[i]` is `0` or `1`
- `edges.length` is `coins.length - 1`
- Every edge joins two different nodes from `0` to `coins.length - 1`, and the edges form a tree
