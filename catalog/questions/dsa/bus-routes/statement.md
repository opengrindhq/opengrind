Each bus repeats the same loop of stops forever. Bus `i` serves the stops in `routes[i]`, and no stop is listed twice on one bus.

You are waiting at stop `source` and want to reach stop `target`. You are not on a bus at the start, and buses are the only way to travel. You can change buses at any stop for free.

Each ride on one bus counts as one, however many stops you pass on it. Return the fewest rides needed to get from `source` to `target`. If the two stops are the same, return `0`. If there is no way to get there, return `-1`.

## Constraints

- `1 <= routes.length <= 500`
- `1 <= routes[i].length <= 10^5`
- `sum(routes[i].length) <= 10^5`
- `0 <= routes[i][j] < 10^6`
- `0 <= source, target < 10^6`
