A graph has `V` nodes, numbered from `0` to `V - 1`. Node `i` has an arrow to each node listed in `adj[i]`, so `V` is the length of `adj`.

A cycle is a walk along one or more arrows that ends at the node where it started.

Return `true` if the graph contains a cycle, and `false` if it doesn't.

The picture shows the fourth example.

<figure data-figure="question"></figure>

An arrow from a node to itself is a cycle. The graph can be in separate parts, and the same arrow can be listed more than once.

## Constraints

- `1 <= V <= 10^4`
- The total number of arrows is between `1` and `10^4`.
- Each entry in `adj[i]` is a node number from `0` to `V - 1`.
