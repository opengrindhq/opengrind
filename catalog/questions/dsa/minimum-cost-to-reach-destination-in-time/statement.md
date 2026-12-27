There are `n` cities, numbered from `0` to `n - 1`. Roads run in both directions. Road `[x, y, t]` joins cities `x` and `y` and takes `t` minutes to drive. Two cities may be joined by several roads with different times.

City `j` has a toll, `passing_fees[j]`. You pay it each time you enter the city. The start counts too, so you pay the toll of city `0` before you leave it. You may pass through a city or use a road more than once.

You start in city `0` at minute `0`. You cannot wait anywhere. You want to reach city `n - 1` at minute `max_time` or earlier.

<figure data-figure="question"></figure>

Return the least total toll for a trip that does this, or `-1` if no such trip exists.

## Constraints

- `1 <= max_time <= 1000`
- `2 <= n <= 1000`, and `passing_fees` has exactly `n` entries
- `n - 1 <= len(edges) <= 1000`
- Every road is `[x, y, t]` with `0 <= x, y <= n - 1` and `x != y`
- `1 <= t <= 1000`
- `1 <= passing_fees[j] <= 1000`
