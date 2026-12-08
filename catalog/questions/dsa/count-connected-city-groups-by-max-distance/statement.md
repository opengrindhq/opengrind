Cities are numbered from `1` to `n`. Roads join pairs of cities so that the roads form a tree: any two cities are linked by exactly one route of roads. You get `edges`, where each `[u, v]` is a road between cities `u` and `v`.

A connected group is a set of cities that can reach each other using only roads whose both ends are inside the set. The distance between two cities is the number of roads on the route between them. The spread of a group is the largest distance between any two of its cities.

For each `d` from `1` to `n - 1`, count the connected groups whose spread is exactly `d`. A group of one city has spread 0, so it never counts.

Return a list of `n - 1` counts. The entry at position `d`, counting from 1, is the number of connected groups with spread `d`.

## Constraints

- `2 <= n <= 15`
- `edges.length == n - 1`
- `edges[i].length == 2`
- `1 <= edges[i][0], edges[i][1] <= n`
- No road joins a city to itself, and no road is listed twice.
- The roads form a tree.
