You are given a tree with `n` nodes, numbered from `0` to `n - 1`. It has `n - 1` undirected edges. An edge `[a, b]` joins nodes `a` and `b`. The edges come in any order.

The distance between two nodes is the number of edges on the path between them.

Return a list of `n` integers. Entry `i` is the sum of the distances from node `i` to every other node.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 3 * 10^4`
- `edges.length == n - 1`
- `edges[i].length == 2`
- `0 <= edges[i][0], edges[i][1] < n`
- `edges[i][0] != edges[i][1]`
- The edges form a valid tree. A tree with one node has an empty list.
