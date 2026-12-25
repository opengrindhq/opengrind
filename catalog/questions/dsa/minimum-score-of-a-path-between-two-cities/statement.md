There are `n` cities, numbered from 1 to `n`. Each road `[a, b, length]` joins cities `a` and `b`, and you can drive it both ways.

A route starts at one city and follows roads to another. It may use the same road more than once, and it may pass through any city more than once, including the first and the last.

The score of a route is the length of its shortest road.

<figure data-figure="question"></figure>

Return the smallest score that a route from city 1 to city `n` can have. There is always at least one such route. Some cities may have no roads, or may be cut off from city 1.

## Constraints

- `2 <= n <= 10^5`
- `1 <= roads.length <= 10^5`
- `roads[i].length == 3`
- `1 <= a, b <= n` and `a != b` for each road `[a, b, length]`
- `1 <= length <= 10^4`
- No two roads join the same pair of cities.
- At least one route joins city 1 and city `n`.
