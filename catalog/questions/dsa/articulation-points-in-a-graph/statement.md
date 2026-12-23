An undirected graph has `n` vertices, numbered `0` to `n - 1`. Each entry `[a, b]` in `edges` joins vertices `a` and `b`, both ways. A piece is a connected component: a group of vertices that can all reach each other, with no edge to any vertex outside it.

Removing a vertex also removes every edge that touches it. Find every vertex whose removal leaves the graph in more pieces than it had before. Such a vertex is called an articulation point, or a cut point.

Return these vertices in ascending order. If there are none, return `[-1]`.

- The graph may start in several pieces.
- An edge may join a vertex to itself, and two vertices may be joined by more than one edge.
- A vertex alone in its piece never qualifies, because removing it leaves fewer pieces.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^4`
- `1 <= edges.length <= 10^4`
- `0 <= a, b <= n - 1` for each edge
