You are given a list of bus routes. Bus `i` serves the stops in `routes[i]`. It goes round them forever, so from any of its stops you can ride it to any other.

You are standing at the stop `source` and want to reach the stop `target`. You can only travel by bus. At any stop, you can change to another bus that serves it.

<figure data-figure="question"></figure>

Boarding a bus counts as one ride, however many stops you stay on for. Return the fewest rides needed to get from `source` to `target`.

- If `source` and `target` are the same stop, return `0`.
- If there is no way to get there, return `-1`. This includes a `source` or `target` that no bus serves.

## Constraints

- `1 <= routes.length <= 500`
- `1 <= routes[i].length <= 10^5`
- `sum(routes[i].length) <= 10^5`
- `0 <= routes[i][j] < 10^6`
- No stop is listed twice on the same bus.
- `0 <= source, target < 10^6`
