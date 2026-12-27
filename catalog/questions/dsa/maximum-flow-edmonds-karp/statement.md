A network has `n` nodes, numbered 0 to `n - 1`. `capacity[i][j]` is the most units that can go straight from node `i` to node `j`. If it is 0, there is no link from `i` to `j`. Two nodes may have a link each way.

Units start at the source and end at the sink. They move only along links, in the link's direction. No other node can keep units or make new ones: whatever reaches it must leave again.

Return the largest number of units that can get from the source to the sink. If none can, return 0.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 100`, and `capacity` is `n` by `n`
- `0 <= capacity[i][j] <= 10^4`, all integers
- `capacity[i][i] = 0` for every node `i`
- `0 <= source < n`, `0 <= sink < n`, and `source != sink`
