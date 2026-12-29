There are `n` cities, numbered from 1 to `n`. Each road `[a, b, t]` joins two different cities `a` and `b`. Going along it takes `t` time in either direction.

Find a walk that uses every road at least once, visits every city, and ends in the city where it started. It may start in any city. It may use a road more than once, and each use takes `t` again.

Return the least total time such a walk can take, or -1 if there is no such walk.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 16`
- `0 <= roads.length <= 120`
- `roads[i] = [a, b, t]` with `1 <= a, b <= n` and `a != b`
- `1 <= t <= 1000`
- No two roads join the same pair of cities.
