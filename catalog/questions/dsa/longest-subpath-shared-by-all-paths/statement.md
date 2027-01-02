There are `n` cities, numbered from `0` to `n - 1`. Each friend travels one route. `paths[i]` lists the cities friend `i` visits, in order.

A run is a group of cities that stand next to each other on a route, kept in the same order. Find the longest run that is on every friend's route. It may start at a different place on each route.

Return its length, as a number of cities. If no city is on every route, return `0`.

<figure data-figure="question"></figure>

A route may visit a city more than once, but never twice in a row.

## Constraints

- `1 <= n <= 10^5`
- `2 <= paths.length <= 10^5`
- `1 <= paths[i].length`
- The lengths of all routes add up to at most `10^5`.
- `0 <= paths[i][j] < n`
- The same city never appears twice in a row in `paths[i]`.
