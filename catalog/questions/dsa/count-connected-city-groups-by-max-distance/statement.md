There are `n` cities, numbered from `1` to `n`. Each `[u, v]` in `edges` is a road between cities `u` and `v`. The roads form a tree: exactly one route joins any two cities.

A group is a set of cities. It is connected when you can travel between any two of its cities without leaving the group.

The distance between two cities is the number of roads on the route between them. The spread of a group is the largest distance between any two of its cities.

<figure data-figure="question"></figure>

For each `d` from `1` to `n - 1`, count the connected groups whose spread is exactly `d`. Return the `n - 1` counts in a list, with the count for `d = 1` first. When no group has spread `d`, its count is `0`.

A group of one city has spread `0`, so it is never counted.

## Constraints

- `2 <= n <= 15`
- `edges.length == n - 1`
- `edges[i].length == 2`
- `1 <= edges[i][0], edges[i][1] <= n`
- No road joins a city to itself, and no road is listed twice.
- The roads form a tree.
