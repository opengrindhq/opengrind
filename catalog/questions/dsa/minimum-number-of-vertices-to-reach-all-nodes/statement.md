A set of links joins nodes numbered `0` to `n - 1`. Each link goes one way, from one node to another. The links never loop back, so following links from any node always ends.

Pick a set of starting nodes. A node is reached if it is a starting node, or if you can get to it by following links from one. Find the smallest set of starting nodes that reaches every node.

Return the starting nodes in any order. There is only one smallest set, so the answer is fixed up to order.

## Constraints

- `2 <= n <= 10^5`
- `1 <= edges.length <= 10^5`
- `edges[i].length == 2`
- `0 <= edges[i][0], edges[i][1] < n`
- No link appears twice, and following links never returns to the node you started from.
