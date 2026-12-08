## Iterative grid relaxation

We can view the grid as a directed graph where each cell `(r, c)` has four outgoing edges to its adjacent neighbors. Moving in the direction indicated by `grid[r][c]` costs 0, while moving to any other neighboring cell requires modifying the arrow, which costs 1.

A straightforward shortest-path approach is Bellman-Ford style relaxation. Maintain a distance array initialized to infinity, with `dist[0][0] = 0`. In each round, iterate over all cells and try to relax each of their four neighbors. Repeat until a full pass makes no improvements.

In the worst case, establishing the shortest path may take up to `m * n` passes. With `m * n` cells and four edges per cell, this approach runs in `O((m * n)^2)` time and `O(m * n)` space. On a grid with one long winding free route, the number of passes is close to that worst case, so it is too slow at the limits (`m, n <= 100`). 0-1 BFS is asymptotically faster.

## 0-1 Breadth-First Search

Because all edge weights are exclusively 0 or 1, we can find the shortest path in linear time using 0-1 BFS with a double-ended queue.

A standard BFS explores nodes in non-decreasing order of distance only when all edges have identical positive weights. With edge weights 0 and 1, we maintain this non-decreasing distance property by pushing:
- 0-weight edges (following the current arrow) to the **front** of the deque.
- 1-weight edges (modifying the arrow) to the **back** of the deque.

Walkthrough on `grid = [[3, 2], [2, 1]]`:
- Initialize `dist` with infinity, `dist[0][0] = 0`, deque: `[(0, 0)]`.
- Pop `(0, 0)`. Its arrow is 3 (down), pointing to `(1, 0)`. The cost to `(1, 0)` is `0 + 0 = 0`, so push `(1, 0)` to the front. Modifying to point right `(0, 1)` costs `0 + 1 = 1`, pushed to the back.
- Pop `(1, 0)`. Its cost is 0. Its arrow is 2 (left, out of bounds). Modifying to point right `(1, 1)` gives cost `0 + 1 = 1`, pushed to the back.
- Pop `(0, 1)` with cost 1. Target `(1, 1)` already has distance 1.
- Pop `(1, 1)` with cost 1. Target reached with minimum cost 1.

Each cell is pushed to the deque with its optimal distance at most twice, yielding `O(m * n)` time and `O(m * n)` space.
