## Pattern

One depth-first walk that records entry order and how far back each part of the walk can reach, then one check per vertex.

## Key insight

A vertex matters when one of the parts hanging below it cannot get back above it. Each part can report the earliest point it reaches, so the test is one comparison per child.

## Questions that lead there

1. If you removed one vertex, when would the graph fall into more pieces?
2. In a triangle, can you remove a corner without cutting anything off? What does that say about the number of edges at a vertex?
3. Walk the graph and note when each vertex is reached. For a child of some vertex, how far back can the child's part reach?
4. If that reach stops at the vertex itself or below it, what happens when the vertex goes?
5. What is different about the vertex where the walk starts? What decides it?

## Traps

- **Counting edges.** Ask whether a corner of a triangle matters. Let them run `triangle`.
- **Forgetting the start vertex.** Ask what happens to the centre of a star. Let them run `star`.
- **Calling the ends of bridges cut points.** Ask whether removing an end of a path splits anything. Let them run `path-three`.
- **Counting loops and lone vertices.** Ask what a vertex alone in its component does to the count. Let them run `loops-only`.

## Prerequisites

- Depth-first search on a graph, with entry order.
- Connected components, and what removing a vertex does to them.
