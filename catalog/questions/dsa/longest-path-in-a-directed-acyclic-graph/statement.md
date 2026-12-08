You are given a directed graph with `vertices` vertices, numbered from 0 to `vertices - 1`. Each edge `[x, y]` goes one way, from vertex `x` to vertex `y`. The same edge may appear more than once. The graph has no cycles, so you can never leave a vertex and come back to it by following edges.

You are also given a source vertex. The distance from the source to a vertex is the number of edges on the longest route that starts at the source and ends at that vertex. The source is at distance 0 from itself. Only vertices the source can reach by following edges count.

Return the largest distance from the source to any vertex it can reach.

## Constraints

- `1 <= vertices <= 1000`
- `0 <= edges.length <= 3000`
- Each edge has exactly two values, `[x, y]`, with `0 <= x, y <= vertices - 1` and `x != y`
- The graph has no cycles
- `0 <= source <= vertices - 1`
