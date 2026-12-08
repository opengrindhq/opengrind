## Pattern

Shortest path on a directed graph with edge weights restricted to 0 and 1 (0-1 BFS).

## Key insight

Represent each cell as a graph vertex. Following a cell's natural arrow costs 0, whereas modifying the arrow to face any other neighbor costs 1. Because edge weights are only 0 and 1, a deque can replace a priority queue: zero-weight transitions go to the front, and one-weight transitions go to the back.

## Questions that lead there

1. What are the vertices, directed edges, and edge costs when framing this grid as a graph?
2. If edge costs are strictly 0 and 1, does standard FIFO BFS guarantee visiting cells in order of increasing cost?
3. What data structure allows inserting elements at the head (cost + 0) or the tail (cost + 1) in constant time?
4. Can an optimal path move upward or to the left?

## Traps

- **Standard FIFO BFS on weighted edges.** Appending all neighbors to the back of a queue explores by hop count rather than cost, missing zero-cost longer routes. Let them run `trap-fewer-hops-higher-cost`.
- **Assuming paths only go right and down.** Formulating as a 2D dynamic programming grid ignores loops and upward or backward maneuvers. Let them run `trap-requires-left-up`.

## Prerequisites

- Graph modeling on 2D matrices.
- Breadth-first search and double-ended queue operations.
