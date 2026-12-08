## Pairwise distance scan and priority search

Finding the safest route can be framed as a maximum bottleneck path problem once every cell's distance to the nearest thief is known. A straightforward approach iterates over every cell `(r, c)` and computes `min(|r - tr| + |c - tc|)` across all `k` thieves. With distances ready, a priority queue (similar to Dijkstra's algorithm) finds the path that maximizes the minimum clearance.

However, calculating distances cell-by-cell takes O(k * n²) time. For an `n = 400` grid with about 5,000 thieves, that is roughly 8 * 10^8 distance computations.

## Multi-source BFS with modified Dijkstra

We can compute all thief distances at once using multi-source breadth-first search:
1. Initialize a queue with all cells containing a thief, assigning each a distance of 0.
2. Expand outward level by level. Unvisited neighbors receive `current_dist + 1`. This fills the clearance matrix in O(n²) time.
3. If `(0, 0)` or `(n - 1, n - 1)` contains a thief, return 0 immediately.
4. Use a max-priority queue storing `(path_safeness, r, c)` starting with `(dist[0][0], 0, 0)`. Pop the state with the greatest safeness. When visiting neighbor `(nr, nc)`, its new safeness is `min(path_safeness, dist[nr][nc])`. When `(n - 1, n - 1)` is popped, return its safeness.

Consider `grid = [[0, 1], [0, 0]]`:
- The thief at `[0, 1]` seeds the BFS.
- Clearances: `dist[0][0] = 1`, `dist[0][1] = 0`, `dist[1][0] = 2`, `dist[1][1] = 1`.
- Starting at `(0, 0)` with clearance 1, moving to `(1, 0)` maintains clearance `min(1, 2) = 1`.
- Moving to destination `(1, 1)` yields `min(1, 1) = 1`.

The multi-source BFS takes O(n²) time and the priority queue takes O(n² log n) time, giving O(n² log n) time and O(n²) space.
