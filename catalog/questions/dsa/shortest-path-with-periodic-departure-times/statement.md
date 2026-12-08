There are `n` junctions numbered 0 to `n - 1`, joined by roads. Each road in `edges` is `[u, v, w]`: it joins junctions `u` and `v` in both directions, and it takes `w` time to cross.

Each junction `i` has a period `periods[i]`. A vehicle at junction `i` may only leave it at a time that is a multiple of `periods[i]`: times 0, `periods[i]`, `2 * periods[i]`, and so on. If the vehicle arrives at a time that is not a multiple, it waits until the next multiple. If it arrives exactly on a multiple, it leaves at once.

The vehicle starts at junction `src` at time 0 and must reach junction `des`. Return the earliest time it can arrive at `des`, or -1 if `des` cannot be reached. If `src` equals `des`, the answer is 0.

## Constraints

- `2 <= n <= 100000`
- `0 <= edges.length <= 200000`
- Each road is `[u, v, w]` with `0 <= u, v < n`, `u != v`, and `1 <= w <= 10000`
- There is at most one road between any two junctions.
- `1 <= periods[i] <= 10000`, one for each junction
- `0 <= src < n` and `0 <= des < n`
