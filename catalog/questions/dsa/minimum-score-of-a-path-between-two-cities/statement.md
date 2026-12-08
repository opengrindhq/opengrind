There are `n` cities, numbered from 1 to `n`. Some pairs of cities are joined by two-way roads. Each road `[a, b, length]` joins cities `a` and `b` and has a positive length.

A route is any sequence of roads that starts at one city and ends at another. A route may repeat roads and may pass through any city as often as it likes.

The score of a route is the length of its shortest road.

Return the smallest score that any route from city 1 to city `n` can have. The input guarantees that at least one route joins city 1 and city `n`. Some cities may not be joined to any road at all, or to the rest of the map.

## Constraints

- `2 <= n <= 10^5`
- `1 <= roads.length <= 10^5`
- `roads[i].length == 3`
- `1 <= a, b <= n` and `a != b` for each road `[a, b, length]`
- `1 <= length <= 10^4`
- No two roads join the same pair of cities.
- At least one route joins city 1 and city `n`.
