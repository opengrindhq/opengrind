A tree has `n` nodes, numbered 0 to `n - 1`. `edges` lists its `n - 1` edges as pairs `[u, v]`. Each edge joins its two nodes in both directions.

For each start node `i`, mark node `i` at time 0 and leave every other node unmarked. Time then moves in steps, and a marked node stays marked. Each node is marked at the first time its rule is met:
- An odd-numbered node is marked at time `x` if some neighbour of it was marked at time `x - 1`.
- An even-numbered node is marked at time `x` if some neighbour of it was marked at time `x - 2`.

Return `times`, where `times[i]` is the time at which the last node is marked when `i` is the start. Each start is worked out on its own.

## Constraints

- `2 <= n <= 10^5`, where `n` is the number of nodes
- `edges.length == n - 1`
- `edges[i].length == 2`
- `0 <= edges[i][0], edges[i][1] <= n - 1`
- `edges` describes a valid tree
