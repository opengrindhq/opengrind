## Traverse from each node individually

A direct method starts a breadth-first or depth-first search from each node `u in [0, n - 1]` to count the number of nodes `R(u)` reachable from `u`. The number of nodes unreachable from `u` is `n - R(u)`. Summing `n - R(u)` across all nodes counts every unreachable pair twice (once as `(u, v)` and once as `(v, u)`), so dividing the sum by 2 gives the total unreachable pairs.

Running a separate traversal from each of the `n` nodes explores up to `n + m` vertices and edges per search, resulting in `O(n(n + m))` time. With `n = 10^5`, this quadratic search times out. Auxiliary space is `O(n + m)` for the graph and visited structures.

## Find connected component sizes

Two vertices are unreachable from each other if and only if they belong to different connected components. Once we decompose the graph into its connected components, any vertex in a component of size `s` cannot reach any vertex outside that component.

Rather than checking pairs individually, we find all component sizes `s_1, s_2, ..., s_k` in a single traversal pass. We can track the total pairs by maintaining `remaining = n` (nodes left to process). For each component of size `s`:
- Subtract `s` from `remaining`.
- Each of the `s` nodes in this component forms an unreachable pair with each of the `remaining` nodes, contributing `s * remaining` pairs.

Walkthrough on `n = 4, edges = [[0, 1], [2, 3]]`:
- Initialize `remaining = 4, unreachable = 0`.
- Start at node 0: traversal visits {0, 1}, so `s = 2`.
  - Update `remaining = 4 - 2 = 2`.
  - Add `2 * 2 = 4` unreachable pairs: `(0, 2), (0, 3), (1, 2), (1, 3)`.
- Start at node 2: traversal visits {2, 3}, so `s = 2`.
  - Update `remaining = 2 - 2 = 0`.
  - Add `2 * 0 = 0` pairs.
- Total unreachable pairs is 4.

Every vertex and edge is visited a constant number of times, yielding `O(n + m)` time and `O(n + m)` space.
