A directed graph has `n` vertices, numbered from `0` to `n - 1`. Edge `i` goes from `edges[i][0]` to `edges[i][1]`.

Two vertices belong to the same strongly connected component when each one can reach the other by following edges in their direction. Every vertex belongs to exactly one component. A vertex that no other vertex can reach back to forms a component of its own.

Return the number of strongly connected components.

## Constraints

- `1 <= n <= 5000`
- `0 <= edges.length <= 10^5`
- `0 <= edges[i][0], edges[i][1] <= n - 1`
- Self-loops and repeated edges may appear.
