There are `n` cities numbered from 1 to `n`, joined by roads. Each road joins two different cities, and no two roads join the same pair of cities. Road `[a, b, t]` joins cities `a` and `b`, and taking it in either direction costs `t` time.

Find a walk that starts in some city, uses every road at least once, visits every city, and ends in the city where it started. A road may be used more than once, and each use costs its time. Return the least total time of such a walk, or -1 if no such walk exists.

## Constraints

- `2 <= n <= 16`
- `0 <= roads.length <= 120`
- `roads[i] = [a, b, t]` with `1 <= a, b <= n` and `a != b`
- `1 <= t <= 1000`
- No two roads join the same pair of cities.
