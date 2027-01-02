A tree has `n` nodes, numbered from `0` to `n - 1`. They are joined by `n - 1` one-way roads: `edges[i] = [u, v]` is a road that goes from `u` to `v`. If the directions are ignored, the roads join all the nodes together with no cycles.

Turning a road around changes it from `u` to `v` into a road from `v` to `u`.

<figure data-figure="question"></figure>

For each node `i`, find the fewest roads that must be turned around so that you can start at `i` and reach every other node by following the roads in their directions. Each node is a separate case, always counted from the roads as given.

Return a list where entry `i` is the answer for node `i`.

## Constraints

- `2 <= n <= 10^5`
- `edges.length == n - 1`
- `edges[i].length == 2`
- `0 <= edges[i][0], edges[i][1] < n`
- `edges[i][0] != edges[i][1]`
- Ignoring directions, the roads form a tree.
