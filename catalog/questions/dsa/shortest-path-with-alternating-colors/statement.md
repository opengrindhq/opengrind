A directed graph has `n` nodes, numbered from `0` to `n - 1`. Every edge is red or blue. Two lists give the edges: `red_edges` and `blue_edges`. Each edge is a pair `[from, to]` and can only be followed in that direction.

A walk starts at node `0` and follows edges one after another. It is valid when the colors alternate: no two edges in a row have the same color. The first edge may be either color. A walk may use a node or an edge more than once.

For each node, find the fewest edges in any valid walk from node `0` to it. The answer for node `0` is `0`. If no valid walk reaches a node, its answer is `-1`.

Return a list of the `n` answers, where position `x` holds the answer for node `x`.

The picture shows the fourth example.

<figure data-figure="question"></figure>

There may be several edges between the same two nodes, of the same color or of different colors. An edge may also lead from a node to itself.

## Constraints

- `1 <= n <= 100`
- `0 <= red_edges.length, blue_edges.length <= 400`
- `0 <= from, to < n` for every edge
