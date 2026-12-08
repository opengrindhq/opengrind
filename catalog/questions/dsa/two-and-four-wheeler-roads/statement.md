Cities are numbered from 1 to `n`. Roads join pairs of cities. Each road can be walked in both directions and has one of three types:

- Type 1: only two-wheeled vehicles can use it.
- Type 2: only four-wheeled vehicles can use it.
- Type 3: both kinds of vehicle can use it.

Each road is given as `[x, y, z]`, meaning it joins cities `x` and `y` and has type `z`. No pair of cities is joined by more than one road.

Remove as many roads as you can, so that for each kind of vehicle, every city can reach every other city using only the roads that kind can use. Type 3 roads count for both kinds.

Return the largest number of roads you can remove. If it is impossible for every city to reach every other city for both kinds of vehicle, return `-1`.

## Constraints

- `2 <= n <= 1000`
- `1 <= len(roads) <= min(100000, n * (n - 1) / 2)`
- Each road is `[x, y, z]` with `1 <= x, y <= n`, `x != y`, and `1 <= z <= 3`
- No pair of cities appears in two roads
