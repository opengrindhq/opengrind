There are `n` cities, numbered from 0 to `n - 1`, and `n - 1` roads between them. If you ignore directions, the roads join all the cities and form no loops.

Every road is one-way. The road `[a, b]` can only be driven from city `a` to city `b`.

City 0 is the capital. You may turn a road around, so that `[a, b]` runs from `b` to `a`. Turn some roads around so that every city can reach city 0, driving only in the directions the roads allow.

<figure data-figure="question"></figure>

Return the fewest roads you need to turn around. If every city can already reach city 0, return 0.

## Constraints

- `2 <= n <= 5 * 10^4`
- `connections.length == n - 1`
- `connections[i].length == 2`
- `0 <= connections[i][0], connections[i][1] <= n - 1`
- `connections[i][0] != connections[i][1]`
