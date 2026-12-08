A tree has `n` nodes, numbered from `0` to `n - 1`. It has `n - 1` roads, and every road has a direction: `edges[i] = [u, v]` is a road that goes from `u` to `v`. If the directions are ignored, the roads join all nodes together with no cycles.

Turning a road around changes it from `u` to `v` into a road from `v` to `u`.

For each node `i`, find the fewest roads that must be turned around so that, starting at `i`, you can reach every other node by following the roads in their directions. Return a list where entry `i` is the answer for node `i`.

## Constraints

- `2 <= n <= 10^5`
- `edges.length == n - 1`
- `edges[i].length == 2`
- `0 <= edges[i][0], edges[i][1] < n`
- `edges[i][0] != edges[i][1]`
- Ignoring directions, the roads form a tree.
