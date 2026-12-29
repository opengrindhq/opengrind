You are given an undirected graph with `n` vertices, numbered from 0 to `n - 1`, and a list of roads. Each road `roads[i] = [x, y, w]` joins vertices `x` and `y` and has weight `w`. The graph is connected: every vertex can be reached from every other.

A closed walk starts at a vertex, follows one or more roads, and ends back where it started. It may pass through a vertex more than once, but it may not use any road more than once. So going along a road and straight back is not allowed. The walk's weight is the sum of the weights of its roads.

Return the smallest weight of any closed walk. If there is no closed walk, return `-1`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 1000`
- `0 <= roads.length <= 1000`
- `0 <= x, y < n` and `x != y` for every road
- `1 <= w <= 1000` for every road
- The graph is connected
- At most one road joins any pair of vertices
