There are `n` cities, numbered from 0 to `n - 1`. Each of `m` friends travels a route, given by `paths[i]`: the cities they visit, in order. A route may visit the same city more than once, but the same city never appears twice in a row.

A subpath of a route is a run of consecutive cities taken from that route. Find the longest run that appears, in the same order and with the same cities, inside every friend's route.

Return the length of that longest run, or 0 if no city is on every route.

## Constraints

- `1 <= n <= 10^5`
- `2 <= m == paths.length <= 10^5`
- `1 <= paths[i].length`
- The sum of `paths[i].length` over all friends is at most `10^5`.
- `0 <= paths[i][j] < n`
- The same city is never listed twice in a row in `paths[i]`.
