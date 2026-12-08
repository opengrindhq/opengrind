A city has `n` intersections, numbered from 0 to `n - 1`. Some pairs of intersections are joined by a two-way road, and each road takes a whole number of minutes to drive. You can reach any intersection from any other one, and no two intersections are joined by more than one road.

You are given `n` and a list `roads`, where `roads[i] = [u, v, time]` means a road joins intersections `u` and `v` and takes `time` minutes.

You start at intersection 0 and want to reach intersection `n - 1` in the least possible time. A route is a sequence of roads from 0 to `n - 1` that never visits the same intersection twice. Count the routes that take the least possible time, and return that count modulo `10^9 + 7`.

If `n` is 1, you are already at the destination, so the answer is 1.

## Constraints

- `1 <= n <= 200`
- `n - 1 <= roads.length <= n * (n - 1) / 2`
- `roads[i].length == 3`
- `0 <= u, v <= n - 1` for each road
- `1 <= time <= 10^9`
- `u != v` for each road
- There is at most one road between any two intersections.
- You can reach any intersection from any other one.
