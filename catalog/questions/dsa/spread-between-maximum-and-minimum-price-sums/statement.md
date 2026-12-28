A tree has `n` nodes, numbered from `0` to `n - 1`. It has `n - 1` undirected edges, given in any order. An edge `[a, b]` joins nodes `a` and `b`. Node `i` has a price, `price[i]`.

Choose one node as the root. Look at every path that starts at the root and ends at any node. The root alone is also a path. A path's price sum is the total price of the nodes on it, both ends included.

The spread of a root is the largest price sum over its paths minus the smallest.

Return the largest spread over all choices of root.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`
- `edges.length == n - 1`
- `edges[i].length == 2`
- `0 <= edges[i][0], edges[i][1] <= n - 1`
- The edges form a valid tree. A tree with one node has an empty list.
- `price.length == n`
- `1 <= price[i] <= 10^5`
