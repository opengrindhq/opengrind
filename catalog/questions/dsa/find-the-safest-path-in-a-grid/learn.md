## Pattern

Multi-source breadth-first search followed by maximum bottleneck path search (modified Dijkstra or binary search with BFS).

## Key insight

Computing thief distances independently for every cell is quadratic in thieves and grid size. Initializing a queue with all thieves at distance 0 solves all shortest clearances in a single O(n^2) breadth-first search. From there, the problem reduces to finding a path that maximizes the smallest cell value along it.

## Questions that lead there

1. How do you find the distance from one cell to the nearest thief in a grid?
2. If there are 1,000 thieves, how can you find the nearest thief distance for all cells without running 1,000 separate searches?
3. What is the safeness factor if the starting cell (0, 0) already contains a thief?
4. If you know all cell clearances, how can you test if a path with safeness factor at least d exists?
5. How can Dijkstra's algorithm be adapted to maximize the minimum visited value rather than minimizing a sum?

## Traps

- **Ignoring a thief at the start position.** If (0, 0) has a thief, the clearance is immediately 0, failing `thief-at-start`.
- **Ignoring a thief at the destination.** Forgetting that (n - 1, n - 1) must be included in the path calculation fails `thief-at-end`.
- **Only moving right and down.** The safest route may have to step up or left to get around thieves, so a grid DP over right and down moves fails `needs-backtrack`.
- **Single cell grid.** A 1x1 grid containing a thief must return 0, failing `single-cell-thief`.

## Prerequisites

- Multi-source breadth-first search.
- Priority queue and Dijkstra's algorithm or binary search on monotonic predicates.
