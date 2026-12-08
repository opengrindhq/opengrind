A directed graph has `n` nodes, labelled `0` to `n - 1`. It has no cycles, so once a route leaves a node it can never come back to it. `graph[i]` lists every node that node `i` has an arrow to.

A route starts at node `0`, follows the arrows one step at a time, and ends at node `n - 1`. Return every route as a list of the node labels it visits, in order, starting with `0` and ending with `n - 1`. The routes may come back in any order. If there is no route, return an empty list.

## Constraints

- `n == graph.length`
- `2 <= n <= 15`
- `0 <= graph[i][j] < n`
- No node has an arrow to itself, and no node lists the same target twice.
- The graph has no cycles.
