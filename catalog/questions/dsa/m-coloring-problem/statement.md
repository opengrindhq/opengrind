Given `n` vertices numbered 0 to n-1, an undirected graph as `edges`, and a number of colors `m`, decide whether every vertex can get one of the `m` colors so that no two vertices joined by an edge share a color.

Return `true` if such a coloring exists and `false` otherwise. You do not need to return the coloring itself.

Each entry of `edges` is `[a, b]`, joining two different vertices. The order of the two ends does not matter. No pair appears twice.

## Constraints

- `1 <= n <= 20`
- `0 <= edges.length <= n(n-1)/2`
- `1 <= m <= n`
- Each edge is `[a, b]` with `0 <= a, b < n` and `a != b`.
- No edge appears twice.
