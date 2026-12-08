There are `n` cities labelled 0 through n - 1, joined by `n - 1` roads. Ignoring direction, the roads connect every city and never form a loop.

Each road has a direction. The road `[a, b]` runs from city `a` to city `b`, and it can only be travelled in that direction.

City 0 is the capital. Everyone needs to be able to reach it. Turn some roads around, so that every city can reach city 0 by travelling along roads in their current direction.

Return the fewest roads that have to be turned around.

## Constraints

- `2 <= n <= 5 * 10^4`
- `connections.length == n - 1`
- `connections[i].length == 2`
- `0 <= connections[i][0], connections[i][1] <= n - 1`
- `connections[i][0] != connections[i][1]`
