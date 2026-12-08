## Pattern

One depth-first walk that records when each vertex is first reached, and how far back each subtree can reach.

## Key insight

An edge is a bridge when nothing on its far side can get back to the near side without using that edge. Each subtree can report the earliest point it reaches, so the test is a single comparison per edge.

## Questions that lead there

1. If you removed one edge, what would have to be true for the graph to stay connected?
2. Is a path of two edges between the same pair of vertices a way back? What does that say about the edge's index?
3. Walk from vertex 0. When you reach a vertex, what is the earliest point you could get back to from its subtree?
4. If that earliest point is above the parent, what does that tell you about the edge to the parent?
5. What happens to a child whose earliest point equals the parent's point? Is there a cycle?

## Traps

- **Skipping the parent by vertex.** Ask what happens when the same pair is joined twice. Let them run `parallel-trap`.
- **Calling every edge in a cycle a bridge.** Ask whether the edge that closes a square can be cut. Let them run `square-cycle`.
- **Looking only at dead ends.** Ask whether two busy triangles can be joined by a bridge. Let them run `two-triangles`.

## Prerequisites

- Depth-first search on a graph, with entry order.
- Adjacency lists and the difference between tree edges and back edges.
