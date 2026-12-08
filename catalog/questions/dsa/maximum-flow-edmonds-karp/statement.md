A network has `n` nodes, numbered 0 to `n - 1`. `capacity[i][j]` is the most units that can pass directly from node `i` to node `j`. A value of 0 means there is no direct link from `i` to `j`.

Units travel only along links, in the direction of the link. A node other than the source and the sink can't keep units: whatever reaches it must leave again. Units start at the source and stop when they reach the sink.

Return the largest number of units that can reach the sink from the source.

## Constraints

- `2 <= n <= 100`, and `capacity` is `n` by `n`
- `0 <= capacity[i][j] <= 10^4`
- `capacity[i][i] = 0` for every node `i`
- `0 <= source < n`, `0 <= sink < n`, and `source != sink`
