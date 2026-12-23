A directed graph has `n` nodes, numbered from 0 to `n - 1`. Node `i` has an arrow to each node listed in `graph[i]`.

A route starts at a node and keeps following arrows. It ends when it reaches a node with no arrows out.

A node is safe when every route that starts there must end. If some route from it can go on for ever, the node is not safe.

<figure data-figure="question"></figure>

Return all the safe nodes in ascending order. If no node is safe, return an empty list.

## Constraints

- `n == graph.length`
- `1 <= n <= 10^4`
- `0 <= graph[i].length <= n`
- `0 <= graph[i][j] <= n - 1`
- Each `graph[i]` is in strictly increasing order, so no arrow is repeated.
- A node may have an arrow to itself.
- The total number of arrows is between `1` and `4 * 10^4`.
