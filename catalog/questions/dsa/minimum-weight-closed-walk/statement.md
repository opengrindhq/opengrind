You are given an undirected graph with `n` vertices, numbered from 0 to `n - 1`, and a list of roads. Each road `roads[i] = [x, y, w]` joins vertices `x` and `y` and has weight `w`. The graph is connected.

A closed walk starts at some vertex, follows roads one after another, and ends back at its starting vertex. It may pass through vertices more than once, but it may not use any single road more than once. Its total weight is the sum of the weights of the roads it uses.

Return the least total weight of a closed walk that uses at least one road. If no such walk exists, return `-1`.

## Constraints

- `1 <= n <= 1000`
- `0 <= roads.length <= 1000`, and the graph is connected
- `0 <= x, y < n` and `x != y` for every road
- `1 <= w <= 1000` for every road
- At most one road joins any pair of vertices
