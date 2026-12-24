A directed graph has `n` nodes, labelled `0` to `n - 1`. `graph[i]` lists every node that node `i` has an arrow to, in no particular order. The graph has no cycles: once a route leaves a node, it can never come back to it.

A route starts at node `0`, follows the arrows one at a time, and ends at node `n - 1`. Return every route, as the list of nodes it visits in order, with `0` first and `n - 1` last.

The routes may come back in any order. If there is no route, return an empty list.

The picture below shows the fourth example and its two routes.

<figure data-figure="question"></figure>

## Constraints

- `n == graph.length`
- `2 <= n <= 15`
- `0 <= graph[i][j] < n`
- No node has an arrow to itself, and no node lists the same target twice.
- The graph has no cycles.
