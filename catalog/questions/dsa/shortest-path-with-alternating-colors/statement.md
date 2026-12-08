A directed graph has `n` nodes, numbered from `0` to `n - 1`. Every edge is either red or blue. The graph may have parallel edges (two edges between the same pair of nodes) and self-loops (an edge from a node back to itself).

You get two lists. `red_edges` holds the red edges and `blue_edges` holds the blue ones. Each edge is a pair `[from, to]` and can only be followed in its own direction.

A walk starts at node `0`. It is valid only when its edges alternate in color: red, blue, red and so on, or blue, red, blue and so on. A walk may pass through the same node more than once.

For each node `x`, find the fewest edges in any valid walk from node `0` to `x`. Node `0` is reached in `0` edges. If no valid walk reaches `x`, its answer is `-1`.

Return the `n` answers in order, as a list.

## Constraints

- `1 <= n <= 100`
- `0 <= red_edges.length, blue_edges.length <= 400`
- every edge is a pair of node numbers from `0` to `n - 1`
