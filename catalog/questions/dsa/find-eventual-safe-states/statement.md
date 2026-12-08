A directed graph has `n` nodes, numbered from 0 to `n - 1`. Node `i` has an arrow to each node listed in `graph[i]`, and each of these lists is in strictly increasing order.

A node is safe when every route that starts there and keeps following arrows must come to an end, which means it stops at a node with no arrows out. If some route can go round forever, the node is not safe.

Return the list of all safe nodes, in ascending order.

## Constraints

- `n == graph.length`
- `1 <= n <= 10^4`
- `0 <= graph[i].length <= n`
- `0 <= graph[i][j] <= n - 1`
- `graph[i]` is sorted in strictly increasing order.
- The graph may contain self-loops.
- The total number of arrows is between `1` and `4 * 10^4`.
