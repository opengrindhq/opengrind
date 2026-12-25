There is a tree with `n` nodes, labelled from `0` to `n - 1`: every node is connected to every other, and there are no cycles. Each entry of `edges` is a pair `[a, b]`, an edge that joins nodes `a` and `b`. You can walk along an edge in both directions.

The nodes listed in `restricted` are blocked. You may never step onto a blocked node, not even to pass through it. Node 0 is never blocked.

Return the number of nodes you can reach from node 0, counting node 0 itself.

<figure data-figure="question"></figure>

In the picture, which shows the fourth example, nodes 2 and 5 are blocked.

## Constraints

- `2 <= n <= 10^5`
- `edges.length == n - 1`
- `edges[i].length == 2`
- `0 <= a, b < n` and `a != b` for each edge `[a, b]`
- The edges form a tree.
- `1 <= restricted.length < n`
- `1 <= restricted[i] < n`
- All the values in `restricted` are different.
